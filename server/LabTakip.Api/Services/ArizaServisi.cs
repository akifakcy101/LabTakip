using LabTakip.Api.Data;
using LabTakip.Shared.Dtos;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Services;

public interface IArizaServisi
{
    Task<(ArizaDto? Ariza, string? Hata, int DurumKodu)> BildirAsync(int bildirenId, ArizaOlusturIstegi istek);
    Task<List<ArizaDto>> ListeleAsync(LabTakip.Shared.ArizaDurum? durum);
    Task<(ArizaDto? Ariza, string? Hata, int DurumKodu)> GuncelleAsync(int id, ArizaGuncelleIstegi istek);
}

public class ArizaServisi : IArizaServisi
{
    private readonly LabTakipDbContext _db;
    private readonly IBildirimServisi _bildirimServisi;
    private readonly ILogger<ArizaServisi> _logger;

    public ArizaServisi(
        LabTakipDbContext db,
        IBildirimServisi bildirimServisi,
        ILogger<ArizaServisi> logger)
    {
        _db = db;
        _bildirimServisi = bildirimServisi;
        _logger = logger;
    }

    public async Task<(ArizaDto? Ariza, string? Hata, int DurumKodu)> BildirAsync(
        int bildirenId,
        ArizaOlusturIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Aciklama))
            return (null, "Ariza aciklamasi zorunludur.", 400);

        var simdi = DateTime.UtcNow;
        var etkilenenKullaniciIds = new List<int>();
        ArizaKaydi arizaKaydi;
        Ekipman? ekipman;

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            ekipman = await _db.Ekipmanlar
                .Include(e => e.Laboratuvar)
                .FirstOrDefaultAsync(e => e.Id == istek.EkipmanId);

            if (ekipman is null)
                return (null, "Ekipman bulunamadi.", 404);

            arizaKaydi = new ArizaKaydi
            {
                EkipmanId = istek.EkipmanId,
                BildirenId = bildirenId,
                Aciklama = istek.Aciklama.Trim(),
                Oncelik = (Data.ArizaOncelik)(int)istek.Oncelik,
                Durum = Data.ArizaDurum.Acik,
                BildirimTarihi = simdi
            };
            _db.ArizaKayitlari.Add(arizaKaydi);

            ekipman.Durum = Data.EkipmanDurum.Arizali;

            var gelecekRezervasyonlar = await _db.Rezervasyonlar
                .Where(r => r.EkipmanId == istek.EkipmanId &&
                            r.Durum == Data.RezervasyonDurum.Aktif &&
                            r.Baslangic > simdi)
                .ToListAsync();

            foreach (var rez in gelecekRezervasyonlar)
            {
                rez.Durum = Data.RezervasyonDurum.IptalEdildi;
                etkilenenKullaniciIds.Add(rez.KullaniciId);
            }

            foreach (var kId in etkilenenKullaniciIds.Distinct())
            {
                _db.Bildirimler.Add(new Bildirim
                {
                    KullaniciId = kId,
                    Baslik = "Rezervasyon Iptali",
                    Icerik = "Rezerve ettiginiz bir cihaz arizali oldugu icin gelecekteki rezervasyonunuz iptal edildi.",
                    Okundu = false,
                    Tarih = simdi
                });
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Ariza bildirimi transaction sirasinda hata olustu.");
            throw;
        }

        // Transaction bittikten sonra push ve e-posta gonder (hata kayitlari geri almaz)
        if (etkilenenKullaniciIds.Count > 0)
        {
            try
            {
                await _bildirimServisi.GonderAsync(
                    etkilenenKullaniciIds,
                    "Rezervasyon Iptali",
                    "Rezerve ettiginiz bir cihaz arizali oldugu icin gelecekteki rezervasyonunuz iptal edildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ariza sonrasi bildirim gonderimi sirasinda hata olustu.");
            }
        }

        var bildiren = await _db.Kullanicilar.AsNoTracking().FirstAsync(k => k.Id == bildirenId);
        arizaKaydi.Ekipman = ekipman!;
        arizaKaydi.Bildiren = bildiren;

        return (ArizaDtoDonustur(arizaKaydi), null, 201);
    }

    public async Task<List<ArizaDto>> ListeleAsync(LabTakip.Shared.ArizaDurum? durum)
    {
        var sorgu = _db.ArizaKayitlari
            .AsNoTracking()
            .Include(a => a.Ekipman).ThenInclude(e => e.Laboratuvar)
            .Include(a => a.Bildiren)
            .AsQueryable();

        if (durum.HasValue)
        {
            var dbDurum = (Data.ArizaDurum)(int)durum.Value;
            sorgu = sorgu.Where(a => a.Durum == dbDurum);
        }

        return await sorgu
            .OrderByDescending(a => a.BildirimTarihi)
            .Select(a => ArizaDtoDonustur(a))
            .ToListAsync();
    }

    public async Task<(ArizaDto? Ariza, string? Hata, int DurumKodu)> GuncelleAsync(int id, ArizaGuncelleIstegi istek)
    {
        var ariza = await _db.ArizaKayitlari
            .Include(a => a.Ekipman).ThenInclude(e => e.Laboratuvar)
            .Include(a => a.Bildiren)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (ariza is null)
            return (null, "Ariza kaydi bulunamadi.", 404);

        ariza.Durum = (Data.ArizaDurum)(int)istek.Durum;
        ariza.Oncelik = (Data.ArizaOncelik)(int)istek.Oncelik;
        await _db.SaveChangesAsync();

        return (ArizaDtoDonustur(ariza), null, 200);
    }

    private static ArizaDto ArizaDtoDonustur(ArizaKaydi a) => new()
    {
        Id = a.Id,
        EkipmanId = a.EkipmanId,
        EkipmanAdi = a.Ekipman?.Ad ?? "",
        LaboratuvarAdi = a.Ekipman?.Laboratuvar?.Ad ?? "",
        BildirenId = a.BildirenId,
        BildirenAdSoyad = a.Bildiren?.AdSoyad ?? "",
        Aciklama = a.Aciklama,
        Oncelik = (LabTakip.Shared.ArizaOncelik)(int)a.Oncelik,
        Durum = (LabTakip.Shared.ArizaDurum)(int)a.Durum,
        BildirimTarihi = a.BildirimTarihi
    };
}
