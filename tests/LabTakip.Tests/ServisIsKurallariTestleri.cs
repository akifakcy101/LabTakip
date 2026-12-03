using LabTakip.Api.Controllers;
using LabTakip.Api.Data;
using LabTakip.Api.Services;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace LabTakip.Tests;

internal sealed class SahteBildirimServisi : IBildirimServisi
{
    public List<(List<int> KullaniciIds, string Baslik, string Icerik)> Gonderilenler { get; } = [];

    public Task GonderAsync(IEnumerable<int> kullaniciIds, string baslik, string icerik)
    {
        Gonderilenler.Add((kullaniciIds.ToList(), baslik, icerik));
        return Task.CompletedTask;
    }
}

public class ServisIsKurallariTestleri : IClassFixture<DbFixture>
{
    private readonly DbFixture _fx;
    public ServisIsKurallariTestleri(DbFixture fx) => _fx = fx;

    private static IConfiguration TestConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Anahtar"] = "LabTakipTestGizliAnahtari_EnAz32Karakter_2026!",
                ["Jwt:Veren"] = "LabTakip",
                ["Jwt:Hedef"] = "LabTakipKullanicilar"
            })
            .Build();

    private static async Task<(Kullanici ogrenci, Kullanici teknisyen, Laboratuvar lab, Ekipman ekipman)> OrtamKurAsync(
        LabTakipDbContext db,
        string parola = "Parola123!")
    {
        var id = Guid.NewGuid().ToString("N");
        var hasher = new PasswordHasher<Kullanici>();

        var ogrenci = new Kullanici
        {
            AdSoyad = "Test Ogrenci",
            OkulNo = id[..12],
            Eposta = $"ogr_{id}@labtakip.test",
            Rol = Rol.Ogrenci,
            Aktif = true
        };
        ogrenci.ParolaHash = hasher.HashPassword(ogrenci, parola);

        var teknisyen = new Kullanici
        {
            AdSoyad = "Test Teknisyen",
            Eposta = $"tek_{id}@labtakip.test",
            Rol = Rol.TeknikServis,
            Aktif = true
        };
        teknisyen.ParolaHash = hasher.HashPassword(teknisyen, parola);

        db.Kullanicilar.AddRange(ogrenci, teknisyen);
        await db.SaveChangesAsync();

        var lab = new Laboratuvar
        {
            Ad = $"Lab-{id[..6]}",
            Konum = "A Blok",
            SorumluId = teknisyen.Id
        };
        db.Laboratuvarlar.Add(lab);
        await db.SaveChangesAsync();

        var ekipman = new Ekipman
        {
            LaboratuvarId = lab.Id,
            Ad = "Test Osiloskop",
            Tur = "Osiloskop",
            SeriNo = $"SN-{id[..10]}",
            Durum = EkipmanDurum.Kullanilabilir
        };
        db.Ekipmanlar.Add(ekipman);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        return (ogrenci, teknisyen, lab, ekipman);
    }

    [Fact]
    public async Task Auth_dogru_parola_token_uretir_yanlis_reddeder()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (ogrenci, _, _, _) = await OrtamKurAsync(db, "Gizli123!");

        var auth = new AuthServisi(db, TestConfig());

        var basarili = await auth.GirisYapAsync(new GirisIstegi
        {
            Eposta = ogrenci.Eposta,
            Parola = "Gizli123!"
        });
        Assert.NotNull(basarili);
        Assert.False(string.IsNullOrWhiteSpace(basarili.Token));
        Assert.Equal(ogrenci.Eposta, basarili.Kullanici.Eposta);

        var hatali = await auth.GirisYapAsync(new GirisIstegi
        {
            Eposta = ogrenci.Eposta,
            Parola = "Yanlis!"
        });
        Assert.Null(hatali);
    }

    [Fact]
    public async Task Rezervasyon_olustur_cakismada_409_doner()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (ogrenci, _, _, ekipman) = await OrtamKurAsync(db);

        var servis = new RezervasyonServisi(db);
        var bas = DateTime.UtcNow.Date.AddDays(3).AddHours(10);
        var bit = bas.AddHours(2);

        var ilk = await servis.OlusturAsync(ogrenci.Id, new RezervasyonOlusturIstegi
        {
            EkipmanId = ekipman.Id,
            Baslangic = bas,
            Bitis = bit
        });
        Assert.Equal(201, ilk.DurumKodu);
        Assert.NotNull(ilk.Rezervasyon);

        var cakisan = await servis.OlusturAsync(ogrenci.Id, new RezervasyonOlusturIstegi
        {
            EkipmanId = ekipman.Id,
            Baslangic = bas.AddMinutes(30),
            Bitis = bit.AddMinutes(30)
        });
        Assert.Equal(409, cakisan.DurumKodu);
        Assert.Null(cakisan.Rezervasyon);
    }

    [Fact]
    public async Task Rezervasyon_gecmis_veya_ters_saatte_400_doner()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (ogrenci, _, _, ekipman) = await OrtamKurAsync(db);

        var servis = new RezervasyonServisi(db);
        var yarin = DateTime.UtcNow.Date.AddDays(1).AddHours(12);

        var tersSaat = await servis.OlusturAsync(ogrenci.Id, new RezervasyonOlusturIstegi
        {
            EkipmanId = ekipman.Id,
            Baslangic = yarin,
            Bitis = yarin.AddHours(-1)
        });
        Assert.Equal(400, tersSaat.DurumKodu);

        var gecmis = await servis.OlusturAsync(ogrenci.Id, new RezervasyonOlusturIstegi
        {
            EkipmanId = ekipman.Id,
            Baslangic = DateTime.UtcNow.AddHours(-2),
            Bitis = DateTime.UtcNow.AddHours(-1)
        });
        Assert.Equal(400, gecmis.DurumKodu);
    }

    [Fact]
    public async Task Rezervasyon_teslim_al_ve_iade_durum_gecisi_calisir()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (ogrenci, _, _, ekipman) = await OrtamKurAsync(db);

        var servis = new RezervasyonServisi(db);
        var bas = DateTime.UtcNow.Date.AddDays(2).AddHours(9);
        var olustur = await servis.OlusturAsync(ogrenci.Id, new RezervasyonOlusturIstegi
        {
            EkipmanId = ekipman.Id,
            Baslangic = bas,
            Bitis = bas.AddHours(1)
        });
        Assert.Equal(201, olustur.DurumKodu);

        var teslim = await servis.TeslimAlAsync(olustur.Rezervasyon!.Id, ogrenci.Id);
        Assert.Equal(200, teslim.DurumKodu);
        Assert.Equal(LabTakip.Shared.RezervasyonDurum.TeslimAlindi, teslim.Rezervasyon!.Durum);

        var iade = await servis.IadeEtAsync(olustur.Rezervasyon.Id, ogrenci.Id);
        Assert.Equal(200, iade.DurumKodu);
        Assert.Equal(LabTakip.Shared.RezervasyonDurum.IadeEdildi, iade.Rezervasyon!.Durum);
    }

    [Fact]
    public async Task Ariza_bildirimi_ekipmani_arizali_yapar_gelecek_rezervasyonu_iptal_eder_ve_bildirim_yazar()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        var (ogrenci, teknisyen, lab, ekipman) = await OrtamKurAsync(db);

        try
        {
            var rezervasyon = new Rezervasyon
            {
                EkipmanId = ekipman.Id,
                KullaniciId = ogrenci.Id,
                Baslangic = DateTime.UtcNow.AddDays(1),
                Bitis = DateTime.UtcNow.AddDays(1).AddHours(2),
                Durum = RezervasyonDurum.Aktif
            };
            db.Rezervasyonlar.Add(rezervasyon);
            await db.SaveChangesAsync();

            var bildirimServisi = new SahteBildirimServisi();
            var arizaServisi = new ArizaServisi(db, bildirimServisi, NullLogger<ArizaServisi>.Instance);

            var sonuc = await arizaServisi.BildirAsync(teknisyen.Id, new ArizaOlusturIstegi
            {
                EkipmanId = ekipman.Id,
                Aciklama = "Prob girisi arizali",
                Oncelik = LabTakip.Shared.ArizaOncelik.Kritik
            });

            Assert.Equal(201, sonuc.DurumKodu);
            Assert.NotNull(sonuc.Ariza);

            var guncelEkipman = await db.Ekipmanlar.AsNoTracking().FirstAsync(e => e.Id == ekipman.Id);
            Assert.Equal(EkipmanDurum.Arizali, guncelEkipman.Durum);

            var guncelRez = await db.Rezervasyonlar.AsNoTracking().FirstAsync(r => r.Id == rezervasyon.Id);
            Assert.Equal(RezervasyonDurum.IptalEdildi, guncelRez.Durum);

            var bildirim = await db.Bildirimler.AsNoTracking().FirstOrDefaultAsync(b => b.KullaniciId == ogrenci.Id);
            Assert.NotNull(bildirim);
            Assert.Single(bildirimServisi.Gonderilenler);
            Assert.Contains(ogrenci.Id, bildirimServisi.Gonderilenler[0].KullaniciIds);
        }
        finally
        {
            await db.Bildirimler.Where(b => b.KullaniciId == ogrenci.Id || b.KullaniciId == teknisyen.Id).ExecuteDeleteAsync();
            await db.ArizaKayitlari.Where(a => a.EkipmanId == ekipman.Id).ExecuteDeleteAsync();
            await db.Rezervasyonlar.Where(r => r.EkipmanId == ekipman.Id).ExecuteDeleteAsync();
            await db.Ekipmanlar.Where(e => e.Id == ekipman.Id).ExecuteDeleteAsync();
            await db.Laboratuvarlar.Where(l => l.Id == lab.Id).ExecuteDeleteAsync();
            await db.Kullanicilar.Where(k => k.Id == ogrenci.Id || k.Id == teknisyen.Id).ExecuteDeleteAsync();
        }
    }

    [Fact]
    public async Task Ekipman_kullanima_ac_durumu_kullanilabilir_yapar()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        var (ogrenci, teknisyen, lab, ekipman) = await OrtamKurAsync(db);

        try
        {
            ekipman.Durum = EkipmanDurum.Bakimda;
            await db.SaveChangesAsync();

            var bildirimServisi = new SahteBildirimServisi();
            var ekipmanServisi = new EkipmanServisi(db, bildirimServisi, NullLogger<EkipmanServisi>.Instance);

            var sonuc = await ekipmanServisi.KullanimaAcAsync(ekipman.Id);
            Assert.Equal(200, sonuc.DurumKodu);
            Assert.Equal(LabTakip.Shared.EkipmanDurum.Kullanilabilir, sonuc.Ekipman!.Durum);
        }
        finally
        {
            await db.Ekipmanlar.Where(e => e.Id == ekipman.Id).ExecuteDeleteAsync();
            await db.Laboratuvarlar.Where(l => l.Id == lab.Id).ExecuteDeleteAsync();
            await db.Kullanicilar.Where(k => k.Id == ogrenci.Id || k.Id == teknisyen.Id).ExecuteDeleteAsync();
        }
    }

    [Fact]
    public async Task Arizali_ekipmana_rezervasyon_reddedilir()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (ogrenci, _, _, ekipman) = await OrtamKurAsync(db);

        await db.Ekipmanlar
            .Where(e => e.Id == ekipman.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Durum, EkipmanDurum.Arizali));

        var servis = new RezervasyonServisi(db);
        var bas = DateTime.UtcNow.Date.AddDays(3).AddHours(14);
        var sonuc = await servis.OlusturAsync(ogrenci.Id, new RezervasyonOlusturIstegi
        {
            EkipmanId = ekipman.Id,
            Baslangic = bas,
            Bitis = bas.AddHours(2)
        });

        Assert.Equal(409, sonuc.DurumKodu);
        Assert.Null(sonuc.Rezervasyon);
    }

    [Fact]
    public async Task Kullanim_raporu_ekipman_basi_rezervasyon_ve_saat_hesabini_dogru_yapar()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (ogrenci, _, _, ekipman) = await OrtamKurAsync(db);

        var bugun = DateTime.UtcNow.Date;
        db.Rezervasyonlar.AddRange(
            new Rezervasyon
            {
                EkipmanId = ekipman.Id,
                KullaniciId = ogrenci.Id,
                Baslangic = bugun.AddDays(-2).AddHours(10),
                Bitis = bugun.AddDays(-2).AddHours(12),
                Durum = RezervasyonDurum.IadeEdildi
            },
            new Rezervasyon
            {
                EkipmanId = ekipman.Id,
                KullaniciId = ogrenci.Id,
                Baslangic = bugun.AddHours(14),
                Bitis = bugun.AddHours(17),
                Durum = RezervasyonDurum.TeslimAlindi
            },
            new Rezervasyon
            {
                EkipmanId = ekipman.Id,
                KullaniciId = ogrenci.Id,
                Baslangic = bugun.AddDays(-1).AddHours(9),
                Bitis = bugun.AddDays(-1).AddHours(11),
                Durum = RezervasyonDurum.IptalEdildi
            });
        await db.SaveChangesAsync();

        var controller = new RaporlarController(db);
        var bas = bugun.AddDays(-5);
        var bit = bugun.AddDays(1).AddTicks(-1);

        var sonuc = await controller.Kullanim(bas, bit);
        var ok = Assert.IsType<OkObjectResult>(sonuc.Result);
        var rapor = Assert.IsType<KullanimRaporuDto>(ok.Value);

        var satir = Assert.Single(rapor.Satirlar, s => s.EkipmanId == ekipman.Id);
        Assert.Equal(2, satir.RezervasyonSayisi);
        Assert.Equal(5.0, satir.ToplamKullanimSaati);
    }
}
