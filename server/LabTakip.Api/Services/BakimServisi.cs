using LabTakip.Api.Data;
using LabTakip.Shared.Dtos;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Services;

public interface IBakimServisi
{
    Task<(BakimDto? Bakim, string? Hata, int DurumKodu)> PlanlaAsync(BakimOlusturIstegi istek);
    Task<(BakimDto? Bakim, string? Hata, int DurumKodu)> GuncelleAsync(int id, BakimGuncelleIstegi istek);
}

public class BakimServisi : IBakimServisi
{
    private readonly LabTakipDbContext _db;

    public BakimServisi(LabTakipDbContext db)
    {
        _db = db;
    }

    public async Task<(BakimDto? Bakim, string? Hata, int DurumKodu)> PlanlaAsync(BakimOlusturIstegi istek)
    {
        var ekipman = await _db.Ekipmanlar.FindAsync(istek.EkipmanId);
        if (ekipman is null)
            return (null, "Ekipman bulunamadi.", 404);

        var yapan = await _db.Kullanicilar.AsNoTracking().FirstOrDefaultAsync(k => k.Id == istek.YapanId && k.Aktif);
        if (yapan is null)
            return (null, "Secilen teknisyen veya sorumlu bulunamadi.", 400);

        if (istek.ArizaKaydiId.HasValue)
        {
            var ariza = await _db.ArizaKayitlari.FindAsync(istek.ArizaKaydiId.Value);
            if (ariza is null)
                return (null, "Belirtilen ariza kaydi bulunamadi.", 400);

            if (ariza.Durum == Data.ArizaDurum.Acik)
                ariza.Durum = Data.ArizaDurum.Inceleniyor;
        }

        var bakim = new BakimKaydi
        {
            EkipmanId = istek.EkipmanId,
            ArizaKaydiId = istek.ArizaKaydiId,
            YapanId = istek.YapanId,
            PlanlananTarih = istek.PlanlananTarih.ToUniversalTime(),
            Durum = Data.BakimDurum.Planlandi,
            Not = string.IsNullOrWhiteSpace(istek.Not) ? null : istek.Not.Trim()
        };

        ekipman.Durum = Data.EkipmanDurum.Bakimda;

        _db.BakimKayitlari.Add(bakim);
        await _db.SaveChangesAsync();

        bakim.Ekipman = ekipman;
        bakim.Yapan = yapan;

        return (BakimDtoDonustur(bakim), null, 201);
    }

    public async Task<(BakimDto? Bakim, string? Hata, int DurumKodu)> GuncelleAsync(int id, BakimGuncelleIstegi istek)
    {
        var bakim = await _db.BakimKayitlari
            .Include(b => b.Ekipman)
            .Include(b => b.Yapan)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bakim is null)
            return (null, "Bakim kaydi bulunamadi.", 404);

        bakim.Durum = (Data.BakimDurum)(int)istek.Durum;
        if (istek.Not is not null)
            bakim.Not = string.IsNullOrWhiteSpace(istek.Not) ? null : istek.Not.Trim();

        if (istek.Durum == LabTakip.Shared.BakimDurum.Devam)
            bakim.Ekipman.Durum = Data.EkipmanDurum.Bakimda;

        await _db.SaveChangesAsync();

        return (BakimDtoDonustur(bakim), null, 200);
    }

    private static BakimDto BakimDtoDonustur(BakimKaydi b) => new()
    {
        Id = b.Id,
        EkipmanId = b.EkipmanId,
        EkipmanAdi = b.Ekipman?.Ad ?? "",
        EkipmanDurum = b.Ekipman is null ? LabTakip.Shared.EkipmanDurum.Bakimda : (LabTakip.Shared.EkipmanDurum)(int)b.Ekipman.Durum,
        ArizaKaydiId = b.ArizaKaydiId,
        YapanId = b.YapanId,
        YapanAdSoyad = b.Yapan?.AdSoyad ?? "",
        PlanlananTarih = b.PlanlananTarih,
        Durum = (LabTakip.Shared.BakimDurum)(int)b.Durum,
        Not = b.Not
    };
}
