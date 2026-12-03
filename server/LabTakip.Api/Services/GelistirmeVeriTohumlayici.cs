using LabTakip.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Services;

/// <summary>
/// Gelistirme ortaminda veritabani bossa ornek kullanici, laboratuvar ve ekipman verilerini olusturur.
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

        var admin = new Kullanici
        {
            AdSoyad = "Sistem Yoneticisi",
            Eposta = "admin@labtakip.local",
            Rol = Rol.SistemYoneticisi,
            Aktif = true
        };
        admin.ParolaHash = hasher.HashPassword(admin, "Admin123!");

        var teknisyen = new Kullanici
        {
            AdSoyad = "Lab Teknisyeni",
            Eposta = "teknisyen@labtakip.local",
            Rol = Rol.TeknikServis,
            Aktif = true
        };
        teknisyen.ParolaHash = hasher.HashPassword(teknisyen, "Teknisyen123!");

        var ogrenci = new Kullanici
        {
            AdSoyad = "Ornek Ogrenci",
            OkulNo = "20230001",
            Eposta = "ogrenci@labtakip.local",
            Rol = Rol.Ogrenci,
            Aktif = true
        };
        ogrenci.ParolaHash = hasher.HashPassword(ogrenci, "Ogrenci123!");

        db.Kullanicilar.AddRange(admin, teknisyen, ogrenci);
        await db.SaveChangesAsync();

        var lab = new Laboratuvar
        {
            Ad = "Elektronik Lab 1",
            Konum = "B Blok Kat 2",
            SorumluId = teknisyen.Id
        };
        db.Laboratuvarlar.Add(lab);
        await db.SaveChangesAsync();

        db.Ekipmanlar.AddRange(
            new Ekipman
            {
                LaboratuvarId = lab.Id,
                Ad = "Osiloskop Tektronix TBS1052B",
                Tur = "Osiloskop",
                SeriNo = "TEK-001",
                Durum = EkipmanDurum.Kullanilabilir
            },
            new Ekipman
            {
                LaboratuvarId = lab.Id,
                Ad = "Sinyal Jeneratoru Rigol DG1022",
                Tur = "Sinyal Jeneratoru",
                SeriNo = "RIG-002",
                Durum = EkipmanDurum.Kullanilabilir
            });
        await db.SaveChangesAsync();
    }
}
