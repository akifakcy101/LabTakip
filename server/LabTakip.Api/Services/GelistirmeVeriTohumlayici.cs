using LabTakip.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Services;

/// <summary>
/// Gelistirme ortaminda veritabani bossa ornek kullanici, laboratuvar, ekipman,
/// rezervasyon, ariza ve bakim verilerini olusturur.
/// </summary>
public static class GelistirmeVeriTohumlayici
{
    private const string OrtakParola = "LabTakip123!";

    public static async Task TohumlaAsync(IServiceProvider servisler)
    {
        using var kapsam = servisler.CreateScope();
        var db = kapsam.ServiceProvider.GetRequiredService<LabTakipDbContext>();

        await db.Database.MigrateAsync();

        if (await db.Kullanicilar.AnyAsync())
            return;

        var hasher = new PasswordHasher<Kullanici>();

        Kullanici KullaniciOlustur(string adSoyad, string eposta, Rol rol, string? okulNo = null)
        {
            var k = new Kullanici
            {
                AdSoyad = adSoyad,
                OkulNo = okulNo,
                Eposta = eposta,
                Rol = rol,
                Aktif = true
            };
            k.ParolaHash = hasher.HashPassword(k, OrtakParola);
            return k;
        }

        var admin = KullaniciOlustur("Sistem Yoneticisi", "admin@labtakip.local", Rol.SistemYoneticisi);
        var sorumlu = KullaniciOlustur("Lab Sorumlusu", "sorumlu@labtakip.local", Rol.LabSorumlusu);
        var teknik1 = KullaniciOlustur("Teknik Servis 1", "teknik1@labtakip.local", Rol.TeknikServis);
        var teknik2 = KullaniciOlustur("Teknik Servis 2", "teknik2@labtakip.local", Rol.TeknikServis);
        var akademisyen = KullaniciOlustur("Ornek Akademisyen", "akademisyen@labtakip.local", Rol.Akademisyen);
        var ogrenci1 = KullaniciOlustur("Ornek Ogrenci 1", "ogrenci1@labtakip.local", Rol.Ogrenci, "20230001");
        var ogrenci2 = KullaniciOlustur("Ornek Ogrenci 2", "ogrenci2@labtakip.local", Rol.Ogrenci, "20230002");
        var ogrenci3 = KullaniciOlustur("Ornek Ogrenci 3", "ogrenci3@labtakip.local", Rol.Ogrenci, "20230003");

        db.Kullanicilar.AddRange(admin, sorumlu, teknik1, teknik2, akademisyen, ogrenci1, ogrenci2, ogrenci3);
        await db.SaveChangesAsync();

        var lab = new Laboratuvar
        {
            Ad = "Elektronik Lab 1",
            Konum = "B Blok Kat 2",
            SorumluId = sorumlu.Id
        };
        db.Laboratuvarlar.Add(lab);
        await db.SaveChangesAsync();

        // 20 ekipman: 16 Kullanilabilir, 2 Arizali, 1 Bakimda, 1 KullanimDisi
        var ekipmanlar = new List<Ekipman>
        {
            new() { LaboratuvarId = lab.Id, Ad = "Osiloskop Tektronix TBS1052B", Tur = "Osiloskop", SeriNo = "TEK-001", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "50 MHz 2 kanalli dijital osiloskop" },
            new() { LaboratuvarId = lab.Id, Ad = "Sinyal Jeneratoru Rigol DG1022", Tur = "Sinyal Ureteci", SeriNo = "RIG-002", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "25 MHz cift kanalli fonksiyon jeneratoru" },
            new() { LaboratuvarId = lab.Id, Ad = "Guc Kaynagi Korad KA3005D", Tur = "Guc Kaynagi", SeriNo = "KOR-003", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "0-30V 5A ayarlanabilir DC guc kaynagi" },
            new() { LaboratuvarId = lab.Id, Ad = "Multimetre Fluke 87V", Tur = "Multimetre", SeriNo = "FLU-004", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "Endustriyel True-RMS multimetre" },
            new() { LaboratuvarId = lab.Id, Ad = "Lojik Analizor Saleae Logic Pro 8", Tur = "Lojik Analizor", SeriNo = "SAL-005", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "8 kanalli USB lojik analizor" },
            new() { LaboratuvarId = lab.Id, Ad = "Spektrum Analizoru Rigol DSA815", Tur = "Spektrum Analizoru", SeriNo = "RIG-006", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "9 kHz - 1.5 GHz spektrum analizoru" },
            new() { LaboratuvarId = lab.Id, Ad = "Lehim Istasyonu Hakko FX-888D", Tur = "Lehim Istasyonu", SeriNo = "HAK-007", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "Dijital sicaklik kontrollu lehim istasyonu" },
            new() { LaboratuvarId = lab.Id, Ad = "Sicak Hava Istasyonu Atten ST-862D", Tur = "Lehim Istasyonu", SeriNo = "ATT-008", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "SMD sokum ve lehimleme istasyonu" },
            new() { LaboratuvarId = lab.Id, Ad = "LCR Metre Keysight U1733C", Tur = "LCR Metre", SeriNo = "KEY-009", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "El tipi LCR olcum cihazi" },
            new() { LaboratuvarId = lab.Id, Ad = "Osiloskop Keysight DSOX1204G", Tur = "Osiloskop", SeriNo = "KEY-010", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "70 MHz 4 kanalli osiloskop" },
            new() { LaboratuvarId = lab.Id, Ad = "Termal Kamera FLIR E5-XT", Tur = "Termal Kamera", SeriNo = "FLI-011", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "PCB termal analiz kamerasi" },
            new() { LaboratuvarId = lab.Id, Ad = "3B Yazici Prusa MK4", Tur = "3B Yazici", SeriNo = "PRU-012", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "Prototip kutu uretimi icin FDM yazici" },
            new() { LaboratuvarId = lab.Id, Ad = "FPGA Gelistirme Kiti Xilinx Basys 3", Tur = "Gelistirme Kiti", SeriNo = "XIL-013", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "Artix-7 FPGA egitim karti" },
            new() { LaboratuvarId = lab.Id, Ad = "STM32 Nucleo-F446RE Seti", Tur = "Gelistirme Kiti", SeriNo = "STM-014", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "ARM Cortex-M4 gelistirme seti" },
            new() { LaboratuvarId = lab.Id, Ad = "Guc Kaynagi Rigol DP832", Tur = "Guc Kaynagi", SeriNo = "RIG-015", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "3 kanalli programlanabilir DC guc kaynagi" },
            new() { LaboratuvarId = lab.Id, Ad = "Masaustu Multimetre Keithley DMM6500", Tur = "Multimetre", SeriNo = "KEI-016", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "6.5 haneli masaustu multimetre" },
            new() { LaboratuvarId = lab.Id, Ad = "Osiloskop Siglent SDS1104X-E", Tur = "Osiloskop", SeriNo = "SIG-017", Durum = EkipmanDurum.Arizali, Aciklama = "CH2 giris konnektoru arizali" },
            new() { LaboratuvarId = lab.Id, Ad = "Sinyal Jeneratoru Tektronix AFG1022", Tur = "Sinyal Ureteci", SeriNo = "TEK-018", Durum = EkipmanDurum.Arizali, Aciklama = "Ekran arka aydinlatma arizasi" },
            new() { LaboratuvarId = lab.Id, Ad = "CNC PCB Kazima Makinesi LPKF S63", Tur = "PCB Kazima", SeriNo = "LPK-019", Durum = EkipmanDurum.Bakimda, Aciklama = "Yillik kalibrasyon ve mil bakimi" },
            new() { LaboratuvarId = lab.Id, Ad = "Reflow Firin T-962A", Tur = "Reflow Firin", SeriNo = "REF-020", Durum = EkipmanDurum.KullanimDisi, Aciklama = "Yedek parca bekleniyor, gecici kullanim disi" }
        };
        db.Ekipmanlar.AddRange(ekipmanlar);
        await db.SaveChangesAsync();

        var bugun = DateTime.UtcNow.Date;

        // 15 rezervasyon (tum tarihler UTC): gecmis, bugun (10-11 ve 11-12 bitisik dahil), gelecek
        var rezervasyonlar = new List<Rezervasyon>
        {
            // Gecmis - IadeEdildi (4)
            new() { EkipmanId = ekipmanlar[1].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddDays(-10).AddHours(9), Bitis = bugun.AddDays(-10).AddHours(11), Durum = RezervasyonDurum.IadeEdildi },
            new() { EkipmanId = ekipmanlar[2].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddDays(-8).AddHours(13), Bitis = bugun.AddDays(-8).AddHours(16), Durum = RezervasyonDurum.IadeEdildi },
            new() { EkipmanId = ekipmanlar[3].Id, KullaniciId = akademisyen.Id, Baslangic = bugun.AddDays(-5).AddHours(10), Bitis = bugun.AddDays(-5).AddHours(12), Durum = RezervasyonDurum.IadeEdildi },
            new() { EkipmanId = ekipmanlar[4].Id, KullaniciId = ogrenci3.Id, Baslangic = bugun.AddDays(-2).AddHours(14), Bitis = bugun.AddDays(-2).AddHours(17), Durum = RezervasyonDurum.IadeEdildi },

            // Gecmis - IptalEdildi (1)
            new() { EkipmanId = ekipmanlar[5].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddDays(-6).AddHours(9), Bitis = bugun.AddDays(-6).AddHours(11), Durum = RezervasyonDurum.IptalEdildi },

            // Bugun - ayni ekipmana (ekipmanlar[0]) bitisik saatler: 10-11 TeslimAlindi ve 11-12 Aktif
            new() { EkipmanId = ekipmanlar[0].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddHours(10), Bitis = bugun.AddHours(11), Durum = RezervasyonDurum.TeslimAlindi },
            new() { EkipmanId = ekipmanlar[0].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddHours(11), Bitis = bugun.AddHours(12), Durum = RezervasyonDurum.Aktif },

            // Bugun - diger cihazlarda TeslimAlindi (1), IadeEdildi (1), Aktif (1)
            new() { EkipmanId = ekipmanlar[6].Id, KullaniciId = ogrenci3.Id, Baslangic = bugun.AddHours(8), Bitis = bugun.AddHours(10), Durum = RezervasyonDurum.IadeEdildi },
            new() { EkipmanId = ekipmanlar[7].Id, KullaniciId = akademisyen.Id, Baslangic = bugun.AddHours(12), Bitis = bugun.AddHours(15), Durum = RezervasyonDurum.TeslimAlindi },
            new() { EkipmanId = ekipmanlar[8].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddHours(15), Bitis = bugun.AddHours(17), Durum = RezervasyonDurum.Aktif },

            // Gelecek - Aktif (4, yalnizca Kullanilabilir cihazlara) ve IptalEdildi (1)
            new() { EkipmanId = ekipmanlar[9].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddDays(1).AddHours(9), Bitis = bugun.AddDays(1).AddHours(11), Durum = RezervasyonDurum.Aktif },
            new() { EkipmanId = ekipmanlar[10].Id, KullaniciId = akademisyen.Id, Baslangic = bugun.AddDays(2).AddHours(13), Bitis = bugun.AddDays(2).AddHours(16), Durum = RezervasyonDurum.Aktif },
            new() { EkipmanId = ekipmanlar[11].Id, KullaniciId = ogrenci3.Id, Baslangic = bugun.AddDays(3).AddHours(10), Bitis = bugun.AddDays(3).AddHours(12), Durum = RezervasyonDurum.Aktif },
            new() { EkipmanId = ekipmanlar[12].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddDays(5).AddHours(14), Bitis = bugun.AddDays(5).AddHours(16), Durum = RezervasyonDurum.Aktif },
            new() { EkipmanId = ekipmanlar[13].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddDays(4).AddHours(9), Bitis = bugun.AddDays(4).AddHours(11), Durum = RezervasyonDurum.IptalEdildi }
        };
        db.Rezervasyonlar.AddRange(rezervasyonlar);
        await db.SaveChangesAsync();

        // 3 ariza kaydi: farkli oncelik (Kritik, Orta, Dusuk) ve durumlarda (Acik, Inceleniyor, Cozuldu)
        var arizaKritik = new ArizaKaydi
        {
            EkipmanId = ekipmanlar[16].Id,
            BildirenId = ogrenci1.Id,
            Aciklama = "CH2 BNC konnektorunde temassizlik var, sinyal okunmuyor.",
            Oncelik = ArizaOncelik.Kritik,
            Durum = ArizaDurum.Acik,
            BildirimTarihi = bugun.AddDays(-2).AddHours(11)
        };
        var arizaOrta = new ArizaKaydi
        {
            EkipmanId = ekipmanlar[17].Id,
            BildirenId = akademisyen.Id,
            Aciklama = "LCD ekran arka aydinlatmasi acilmiyor.",
            Oncelik = ArizaOncelik.Orta,
            Durum = ArizaDurum.Inceleniyor,
            BildirimTarihi = bugun.AddDays(-1).AddHours(14)
        };
        var arizaDusuk = new ArizaKaydi
        {
            EkipmanId = ekipmanlar[0].Id,
            BildirenId = ogrenci3.Id,
            Aciklama = "Prob kalibrasyon sinyali zayif geldi, prob degistirildi.",
            Oncelik = ArizaOncelik.Dusuk,
            Durum = ArizaDurum.Cozuldu,
            BildirimTarihi = bugun.AddDays(-8).AddHours(9)
        };
        db.ArizaKayitlari.AddRange(arizaKritik, arizaOrta, arizaDusuk);
        await db.SaveChangesAsync();

        // 2 bakim kaydi: biri arizaya bagli (ArizaKaydiId dolu), biri rutin
        var bakimlar = new List<BakimKaydi>
        {
            new()
            {
                EkipmanId = ekipmanlar[17].Id,
                ArizaKaydiId = arizaOrta.Id,
                YapanId = teknik1.Id,
                PlanlananTarih = bugun.AddDays(1).AddHours(10),
                Durum = BakimDurum.Planlandi,
                Not = "Ekran arka aydinlatma surucu karti degisimi planlandi."
            },
            new()
            {
                EkipmanId = ekipmanlar[18].Id,
                ArizaKaydiId = null,
                YapanId = teknik2.Id,
                PlanlananTarih = bugun.AddHours(9),
                Durum = BakimDurum.Devam,
                Not = "Rutin yillik eksen kalibrasyonu ve mil bakimi."
            }
        };
        db.BakimKayitlari.AddRange(bakimlar);
        await db.SaveChangesAsync();
    }
}
