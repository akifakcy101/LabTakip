using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using LabTakip.Api.Data;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace LabTakip.Api.Services;

public interface IBildirimServisi
{
    Task GonderAsync(IEnumerable<int> kullaniciIds, string baslik, string icerik);
}

public class BildirimServisi : IBildirimServisi
{
    private readonly LabTakipDbContext _db;
    private readonly IConfiguration _config;
    private readonly ILogger<BildirimServisi> _logger;
    private static bool _firebaseBaslatildi;
    private static readonly object _firebaseKilit = new();

    public BildirimServisi(
        LabTakipDbContext db,
        IConfiguration config,
        ILogger<BildirimServisi> logger)
    {
        _db = db;
        _config = config;
        _logger = logger;
        FirebaseBaslat();
    }

    public async Task GonderAsync(IEnumerable<int> kullaniciIds, string baslik, string icerik)
    {
        var benzersizIds = kullaniciIds.Distinct().ToList();
        if (benzersizIds.Count == 0)
            return;

        var kullanicilar = await _db.Kullanicilar
            .AsNoTracking()
            .Where(k => benzersizIds.Contains(k.Id) && k.Aktif)
            .Select(k => new { k.Id, k.Eposta })
            .ToListAsync();

        var tokenlar = await _db.CihazTokenlari
            .Where(t => benzersizIds.Contains(t.KullaniciId))
            .ToListAsync();

        // 1. E-posta (SMTP)
        foreach (var k in kullanicilar)
        {
            await EpostaGonderGuvenliAsync(k.Eposta, baslik, icerik);
        }

        // 2. FCM Push
        if (_firebaseBaslatildi && tokenlar.Count > 0)
        {
            var silinecekTokenlar = new List<CihazToken>();

            foreach (var t in tokenlar)
            {
                try
                {
                    var mesaj = new Message
                    {
                        Token = t.Token,
                        Notification = new Notification
                        {
                            Title = baslik,
                            Body = icerik
                        }
                    };
                    await FirebaseMessaging.DefaultInstance.SendAsync(mesaj);
                }
                catch (FirebaseMessagingException ex) when (
                    ex.MessagingErrorCode == MessagingErrorCode.Unregistered ||
                    ex.MessagingErrorCode == MessagingErrorCode.InvalidArgument)
                {
                    _logger.LogWarning("Gecersiz FCM token siliniyor: {TokenId}", t.Id);
                    silinecekTokenlar.Add(t);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "FCM bildirimi gonderilemedi (TokenId: {TokenId})", t.Id);
                }
            }

            if (silinecekTokenlar.Count > 0)
            {
                _db.CihazTokenlari.RemoveRange(silinecekTokenlar);
                await _db.SaveChangesAsync();
            }
        }
    }

    private async Task EpostaGonderGuvenliAsync(string aliciEposta, string konu, string icerik)
    {
        var host = _config["Smtp:Host"];
        var kullanici = _config["Smtp:Kullanici"];
        var parola = _config["Smtp:Parola"];
        var gonderen = _config["Smtp:Gonderen"] ?? kullanici;

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(kullanici) ||
            string.IsNullOrWhiteSpace(parola) ||
            string.IsNullOrWhiteSpace(gonderen))
        {
            _logger.LogInformation("SMTP ayarli degil; e-posta atlandi ({Alici}: {Konu})", aliciEposta, konu);
            return;
        }

        try
        {
            var port = int.TryParse(_config["Smtp:Port"], out var p) ? p : 587;
            var mesaj = new MimeMessage();
            mesaj.From.Add(MailboxAddress.Parse(gonderen));
            mesaj.To.Add(MailboxAddress.Parse(aliciEposta));
            mesaj.Subject = konu;
            mesaj.Body = new TextPart("plain") { Text = icerik };

            using var istemci = new SmtpClient();
            await istemci.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await istemci.AuthenticateAsync(kullanici, parola);
            await istemci.SendAsync(mesaj);
            await istemci.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "E-posta gonderilemedi ({Alici})", aliciEposta);
        }
    }

    private void FirebaseBaslat()
    {
        if (_firebaseBaslatildi)
            return;

        lock (_firebaseKilit)
        {
            if (_firebaseBaslatildi)
                return;

            var dosyaYolu = _config["Firebase:ServisHesabiDosyasi"];
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
            {
                _logger.LogInformation("Firebase servis hesabi dosyasi bulunamadi; FCM devre disi.");
                return;
            }

            if (FirebaseApp.DefaultInstance is null)
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile(dosyaYolu)
                });
            }

            _firebaseBaslatildi = true;
        }
    }
}
