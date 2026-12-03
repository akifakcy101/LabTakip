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
    public static async Task TohumlaAsync(IServiceProvider servisler)
    {
        using var kapsam = servisler.CreateScope();
        var db = kapsam.ServiceProvider.GetRequiredService<LabTakipDbContext>();

        await db.Database.MigrateAsync();

        if (await db.Kullanicilar.AnyAsync())
            return;

        var hasher = new PasswordHasher<Kullanici>();

        Kullanici KullaniciOlustur(string adSoyad, string eposta, Rol rol, string parola, string? okulNo = null)
        {
            var k = new Kullanici
            {
                AdSoyad = adSoyad,
                OkulNo = okulNo,
                Eposta = eposta,
                Rol = rol,
                Aktif = true
            };
            k.ParolaHash = hasher.HashPassword(k, parola);
            return k;
        }

        var admin = KullaniciOlustur("Sistem Yoneticisi", "admin@labtakip.local", Rol.SistemYoneticisi, "Admin123!");
        var sorumlu = KullaniciOlustur("Dr. Ahmet Yilmaz", "sorumlu@labtakip.local", Rol.LabSorumlusu, "Sorumlu123!");
        var teknisyen = KullaniciOlustur("Mehmet Demir", "teknisyen@labtakip.local", Rol.TeknikServis, "Teknisyen123!");
        var akademisyen = KullaniciOlustur("Prof. Dr. Ayse Kaya", "akademisyen@labtakip.local", Rol.Akademisyen, "Akademisyen123!");
        var ogrenci1 = KullaniciOlustur("Zeynep Aydin", "ogrenci@labtakip.local", Rol.Ogrenci, "Ogrenci123!", "20230001");
        var ogrenci2 = KullaniciOlustur("Can Ozturk", "ogrenci2@labtakip.local", Rol.Ogrenci, "Ogrenci123!", "20230002");

        db.Kullanicilar.AddRange(admin, sorumlu, teknisyen, akademisyen, ogrenci1, ogrenci2);
        await db.SaveChangesAsync();

        var lab = new Laboratuvar
        {
            Ad = "Elektronik Lab 1",
            Konum = "B Blok Kat 2",
            SorumluId = sorumlu.Id
        };
        db.Laboratuvarlar.Add(lab);
        await db.SaveChangesAsync();

        var ekipmanlar = new List<Ekipman>
        {
            new() { LaboratuvarId = lab.Id, Ad = "Osiloskop Tektronix TBS1052B", Tur = "Osiloskop", SeriNo = "TEK-001", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "50 MHz 2 kanalli dijital osiloskop" },
            new() { LaboratuvarId = lab.Id, Ad = "Sinyal Jeneratoru Rigol DG1022", Tur = "Sinyal Jeneratoru", SeriNo = "RIG-002", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "25 MHz cift kanalli fonksiyon jeneratoru" },
            new() { LaboratuvarId = lab.Id, Ad = "Guc Kaynagi Korad KA3005D", Tur = "Guc Kaynagi", SeriNo = "KOR-003", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "0-30V 5A ayarlanabilir DC guc kaynagi" },
            new() { LaboratuvarId = lab.Id, Ad = "Multimetre Fluke 87V", Tur = "Multimetre", SeriNo = "FLU-004", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "Endustriyel True-RMS multimetre" },
            new() { LaboratuvarId = lab.Id, Ad = "Lojik Analizor Saleae Logic Pro 8", Tur = "Lojik Analizor", SeriNo = "SAL-005", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "8 kanalli USB lojik analizor" },
            new() { LaboratuvarId = lab.Id, Ad = "Spektrum Analizoru Rigol DSA815", Tur = "Spektrum Analizoru", SeriNo = "RIG-006", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "9 kHz - 1.5 GHz spektrum analizoru" },
            new() { LaboratuvarId = lab.Id, Ad = "Lehim Istasyonu Hakko FX-888D", Tur = "Lehim Istasyonu", SeriNo = "HAK-007", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "Dijital sicaklik kontrollu lehim istasyonu" },
            new() { LaboratuvarId = lab.Id, Ad = "Sicak Hava Istasyonu Atten ST-862D", Tur = "Sicak Hava Istasyonu", SeriNo = "ATT-008", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "SMD sokum ve lehimleme istasyonu" },
            new() { LaboratuvarId = lab.Id, Ad = "LCR Metre Keysight U1733C", Tur = "LCR Metre", SeriNo = "KEY-009", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "El tipi LCR olcum cihazi" },
            new() { LaboratuvarId = lab.Id, Ad = "Osiloskop Keysight DSOX1204G", Tur = "Osiloskop", SeriNo = "KEY-010", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "70 MHz 4 kanalli osiloskop" },
            new() { LaboratuvarId = lab.Id, Ad = "Termal Kamera FLIR E5-XT", Tur = "Termal Kamera", SeriNo = "FLI-011", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "PCB termal analiz kamerasi" },
            new() { LaboratuvarId = lab.Id, Ad = "3D Yazici Prusa MK4", Tur = "3D Yazici", SeriNo = "PRU-012", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "Prototip kutu uretimi icin FDM yazici" },
            new() { LaboratuvarId = lab.Id, Ad = "FPGA Gelistirme Kiti Xilinx Basys 3", Tur = "Gelistirme Kiti", SeriNo = "XIL-013", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "Artix-7 FPGA egitim karti" },
            new() { LaboratuvarId = lab.Id, Ad = "STM32 Nucleo-F446RE Seti", Tur = "Gelistirme Kiti", SeriNo = "STM-014", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "ARM Cortex-M4 gelistirme seti" },
            new() { LaboratuvarId = lab.Id, Ad = "Guc Kaynagi Rigol DP832", Tur = "Guc Kaynagi", SeriNo = "RIG-015", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "3 kanalli programlanabilir DC guc kaynagi" },
            new() { LaboratuvarId = lab.Id, Ad = "Masaustu Multimetre Keithley DMM6500", Tur = "Multimetre", SeriNo = "KEI-016", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "6.5 haneli masaustu multimetre" },
            new() { LaboratuvarId = lab.Id, Ad = "Osiloskop Siglent SDS1104X-E", Tur = "Osiloskop", SeriNo = "SIG-017", Durum = EkipmanDurum.Arizali, Aciklama = "CH2 giris konnektoru arizali" },
            new() { LaboratuvarId = lab.Id, Ad = "Sinyal Jeneratoru Tektronix AFG1022", Tur = "Sinyal Jeneratoru", SeriNo = "TEK-018", Durum = EkipmanDurum.Arizali, Aciklama = "Ekran arka aydinlatma arizasi" },
            new() { LaboratuvarId = lab.Id, Ad = "CNC PCB Kazima Makinesi LPKF S63", Tur = "PCB Kazima", SeriNo = "LPK-019", Durum = EkipmanDurum.Bakimda, Aciklama = "Yillik kalibrasyon ve mil bakimi" },
            new() { LaboratuvarId = lab.Id, Ad = "Reflow Firin T-962A", Tur = "Reflow Firin", SeriNo = "REF-020", Durum = EkipmanDurum.Bakimda, Aciklama = "Termokupl degisimi ve temizlik" }
        };
        db.Ekipmanlar.AddRange(ekipmanlar);
        await db.SaveChangesAsync();

        var bugun = DateTime.UtcNow.Date;

        // 15 rezervasyon: gecmis (6), bugun (4), gelecek (5)
        var rezervasyonlar = new List<Rezervasyon>
        {
            // Gecmis - IadeEdildi (4)
            new() { EkipmanId = ekipmanlar[0].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddDays(-10).AddHours(9), Bitis = bugun.AddDays(-10).AddHours(11), Durum = RezervasyonDurum.IadeEdildi },
            new() { EkipmanId = ekipmanlar[1].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddDays(-8).AddHours(13), Bitis = bugun.AddDays(-8).AddHours(16), Durum = RezervasyonDurum.IadeEdildi },
            new() { EkipmanId = ekipmanlar[2].Id, KullaniciId = akademisyen.Id, Baslangic = bugun.AddDays(-5).AddHours(10), Bitis = bugun.AddDays(-5).AddHours(12), Durum = RezervasyonDurum.IadeEdildi },
            new() { EkipmanId = ekipmanlar[3].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddDays(-2).AddHours(14), Bitis = bugun.AddDays(-2).AddHours(17), Durum = RezervasyonDurum.IadeEdildi },

            // Gecmis - IptalEdildi (2)
            new() { EkipmanId = ekipmanlar[4].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddDays(-6).AddHours(9), Bitis = bugun.AddDays(-6).AddHours(11), Durum = RezervasyonDurum.IptalEdildi },
            new() { EkipmanId = ekipmanlar[5].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddDays(-3).AddHours(15), Bitis = bugun.AddDays(-3).AddHours(17), Durum = RezervasyonDurum.IptalEdildi },

            // Bugun - IadeEdildi (1), TeslimAlindi (2), Aktif (1)
            new() { EkipmanId = ekipmanlar[6].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddHours(8), Bitis = bugun.AddHours(10), Durum = RezervasyonDurum.IadeEdildi },
            new() { EkipmanId = ekipmanlar[7].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddHours(10), Bitis = bugun.AddHours(13), Durum = RezervasyonDurum.TeslimAlindi },
            new() { EkipmanId = ekipmanlar[8].Id, KullaniciId = akademisyen.Id, Baslangic = bugun.AddHours(11), Bitis = bugun.AddHours(14), Durum = RezervasyonDurum.TeslimAlindi },
            new() { EkipmanId = ekipmanlar[9].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddHours(15), Bitis = bugun.AddHours(17), Durum = RezervasyonDurum.Aktif },

            // Gelecek - Aktif (4), IptalEdildi (1)
            new() { EkipmanId = ekipmanlar[10].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddDays(1).AddHours(9), Bitis = bugun.AddDays(1).AddHours(11), Durum = RezervasyonDurum.Aktif },
            new() { EkipmanId = ekipmanlar[11].Id, KullaniciId = akademisyen.Id, Baslangic = bugun.AddDays(2).AddHours(13), Bitis = bugun.AddDays(2).AddHours(16), Durum = RezervasyonDurum.Aktif },
            new() { EkipmanId = ekipmanlar[12].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddDays(3).AddHours(10), Bitis = bugun.AddDays(3).AddHours(12), Durum = RezervasyonDurum.Aktif },
            new() { EkipmanId = ekipmanlar[13].Id, KullaniciId = ogrenci2.Id, Baslangic = bugun.AddDays(5).AddHours(14), Bitis = bugun.AddDays(5).AddHours(16), Durum = RezervasyonDurum.Aktif },
            new() { EkipmanId = ekipmanlar[14].Id, KullaniciId = ogrenci1.Id, Baslangic = bugun.AddDays(4).AddHours(9), Bitis = bugun.AddDays(4).AddHours(11), Durum = RezervasyonDurum.IptalEdildi }
        };
        db.Rezervasyonlar.AddRange(rezervasyonlar);
        await db.SaveChangesAsync();

        // 3 ariza kaydi
        var arizalar = new List<ArizaKaydi>
        {
            new()
            {
                EkipmanId = ekipmanlar[16].Id,
                BildirenId = ogrenci1.Id,
                Aciklama = "CH2 BNC konnektorunde temassizlik var, sinyal okunmuyor.",
                Oncelik = ArizaOncelik.Kritik,
                Durum = ArizaDurum.Acik,
                BildirimTarihi = bugun.AddDays(-2).AddHours(11)
            },
            new()
            {
                EkipmanId = ekipmanlar[17].Id,
                BildirenId = akademisyen.Id,
                Aciklama = "LCD ekran arka aydinlatmasi acilmiyor.",
                Oncelik = ArizaOncelik.Orta,
                Durum = ArizaDurum.Inceleniyor,
                BildirimTarihi = bugun.AddDays(-1).AddHours(14)
            },
            new()
            {
                EkipmanId = ekipmanlar[0].Id,
                BildirenId = ogrenci2.Id,
                Aciklama = "Prob kalibrasyon sinyali zayif geldi, prob degistirildi.",
                Oncelik = ArizaOncelik.Dusuk,
                Durum = ArizaDurum.Cozuldu,
                BildirimTarihi = bugun.AddDays(-8).AddHours(9)
            }
        };
        db.ArizaKayitlari.AddRange(arizalar);
        await db.SaveChangesAsync();

        // 2 bakim kaydi
        var bakimlar = new List<BakimKaydi>
        {
            new()
            {
                EkipmanId = ekipmanlar[18].Id,
                YapanId = teknisyen.Id,
                PlanlananTarih = bugun.AddHours(9),
                Durum = BakimDurum.Devam,
                Not = "Yillik eksen kalibrasyonu ve motor yaglama islemi suruyor."
            },
            new()
            {
                EkipmanId = ekipmanlar[19].Id,
                YapanId = teknisyen.Id,
                PlanlananTarih = bugun.AddDays(2).AddHours(10),
                Durum = BakimDurum.Planlandi,
                Not = "Yeni termokupl parcasi bekleniyor."
            }
        };
        db.BakimKayitlari.AddRange(bakimlar);
        await db.SaveChangesAsync();
    }
}
