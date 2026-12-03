using LabTakip.Api.Data;
using LabTakip.Shared.Dtos;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Services;

public interface IEkipmanServisi
{
    Task<List<EkipmanDto>> ListeleAsync(string? ara, LabTakip.Shared.EkipmanDurum? durum);
    Task<EkipmanDto?> GetirAsync(int id);
    Task<(EkipmanDto? Ekipman, string? Hata, int DurumKodu)> OlusturAsync(EkipmanOlusturIstegi istek);
    Task<(EkipmanDto? Ekipman, string? Hata, int DurumKodu)> GuncelleAsync(int id, EkipmanGuncelleIstegi istek);
    Task<List<DoluSaatDto>> DoluSaatlerAsync(int ekipmanId, DateTime gunUtc);
    Task<List<GecmisKayitDto>?> GecmisAsync(int ekipmanId);
}

public class EkipmanServisi : IEkipmanServisi
{
    private readonly LabTakipDbContext _db;

    public EkipmanServisi(LabTakipDbContext db)
    {
        _db = db;
    }

    public async Task<List<EkipmanDto>> ListeleAsync(string? ara, LabTakip.Shared.EkipmanDurum? durum)
    {
        var sorgu = _db.Ekipmanlar
            .AsNoTracking()
            .Include(e => e.Laboratuvar)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(ara))
        {
            var aranan = ara.Trim().ToLower();
            sorgu = sorgu.Where(e =>
                e.Ad.ToLower().Contains(aranan) ||
                e.Tur.ToLower().Contains(aranan) ||
                e.SeriNo.ToLower().Contains(aranan));
        }

        if (durum.HasValue)
        {
            var dbDurum = (Data.EkipmanDurum)(int)durum.Value;
            sorgu = sorgu.Where(e => e.Durum == dbDurum);
        }

        return await sorgu
            .OrderBy(e => e.Ad)
            .Select(e => EkipmanDtoDonustur(e))
            .ToListAsync();
    }

    public async Task<EkipmanDto?> GetirAsync(int id)
    {
        var ekipman = await _db.Ekipmanlar
            .AsNoTracking()
            .Include(e => e.Laboratuvar)
            .FirstOrDefaultAsync(e => e.Id == id);

        return ekipman is null ? null : EkipmanDtoDonustur(ekipman);
    }

    public async Task<(EkipmanDto? Ekipman, string? Hata, int DurumKodu)> OlusturAsync(EkipmanOlusturIstegi istek)
    {
        var lab = await _db.Laboratuvarlar.FindAsync(istek.LaboratuvarId);
        if (lab is null)
            return (null, "Belirtilen laboratuvar bulunamadi.", 400);

        if (await _db.Ekipmanlar.AnyAsync(e => e.SeriNo == istek.SeriNo.Trim()))
            return (null, "Bu seri numarasi zaten kayitli.", 409);

        var ekipman = new Ekipman
        {
            LaboratuvarId = istek.LaboratuvarId,
            Ad = istek.Ad.Trim(),
            Tur = istek.Tur.Trim(),
            SeriNo = istek.SeriNo.Trim(),
            Durum = Data.EkipmanDurum.Kullanilabilir,
            Aciklama = string.IsNullOrWhiteSpace(istek.Aciklama) ? null : istek.Aciklama.Trim()
        };

        _db.Ekipmanlar.Add(ekipman);
        await _db.SaveChangesAsync();
        ekipman.Laboratuvar = lab;

        return (EkipmanDtoDonustur(ekipman), null, 201);
    }

    public async Task<(EkipmanDto? Ekipman, string? Hata, int DurumKodu)> GuncelleAsync(int id, EkipmanGuncelleIstegi istek)
    {
        var ekipman = await _db.Ekipmanlar.FindAsync(id);
        if (ekipman is null)
            return (null, "Ekipman bulunamadi.", 404);

        var lab = await _db.Laboratuvarlar.FindAsync(istek.LaboratuvarId);
        if (lab is null)
            return (null, "Belirtilen laboratuvar bulunamadi.", 400);

        var yeniSeriNo = istek.SeriNo.Trim();
        if (await _db.Ekipmanlar.AnyAsync(e => e.SeriNo == yeniSeriNo && e.Id != id))
            return (null, "Bu seri numarasi baska bir ekipmanda kayitli.", 409);

        ekipman.LaboratuvarId = istek.LaboratuvarId;
        ekipman.Ad = istek.Ad.Trim();
        ekipman.Tur = istek.Tur.Trim();
        ekipman.SeriNo = yeniSeriNo;
        ekipman.Durum = (Data.EkipmanDurum)(int)istek.Durum;
        ekipman.Aciklama = string.IsNullOrWhiteSpace(istek.Aciklama) ? null : istek.Aciklama.Trim();

        await _db.SaveChangesAsync();
        ekipman.Laboratuvar = lab;

        return (EkipmanDtoDonustur(ekipman), null, 200);
    }

    public async Task<List<DoluSaatDto>> DoluSaatlerAsync(int ekipmanId, DateTime gunUtc)
    {
        var gunBaslangic = DateTime.SpecifyKind(gunUtc.Date, DateTimeKind.Utc);
        var gunBitis = gunBaslangic.AddDays(1);

        return await _db.Rezervasyonlar
            .AsNoTracking()
            .Where(r => r.EkipmanId == ekipmanId
                && (r.Durum == Data.RezervasyonDurum.Aktif || r.Durum == Data.RezervasyonDurum.TeslimAlindi)
                && r.Baslangic < gunBitis
                && r.Bitis > gunBaslangic)
            .OrderBy(r => r.Baslangic)
            .Select(r => new DoluSaatDto
            {
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                Durum = (LabTakip.Shared.RezervasyonDurum)(int)r.Durum
            })
            .ToListAsync();
    }

    public async Task<List<GecmisKayitDto>?> GecmisAsync(int ekipmanId)
    {
        if (!await _db.Ekipmanlar.AnyAsync(e => e.Id == ekipmanId))
            return null;

        var arizalar = await _db.ArizaKayitlari
            .AsNoTracking()
            .Where(a => a.EkipmanId == ekipmanId)
            .Select(a => new GecmisKayitDto
            {
                Tarih = a.BildirimTarihi,
                Tur = "Ariza",
                Aciklama = a.Aciklama,
                Durum = a.Durum.ToString()
            })
            .ToListAsync();

        var bakimlar = await _db.BakimKayitlari
            .AsNoTracking()
            .Where(b => b.EkipmanId == ekipmanId)
            .Select(b => new GecmisKayitDto
            {
                Tarih = b.PlanlananTarih,
                Tur = "Bakim",
                Aciklama = b.Not ?? "Planli bakim",
                Durum = b.Durum.ToString()
            })
            .ToListAsync();

        return arizalar.Concat(bakimlar)
            .OrderByDescending(g => g.Tarih)
            .ToList();
    }

    private static EkipmanDto EkipmanDtoDonustur(Ekipman e) => new()
    {
        Id = e.Id,
        LaboratuvarId = e.LaboratuvarId,
        LaboratuvarAdi = e.Laboratuvar?.Ad ?? "",
        Ad = e.Ad,
        Tur = e.Tur,
        SeriNo = e.SeriNo,
        Durum = (LabTakip.Shared.EkipmanDurum)(int)e.Durum,
        Aciklama = e.Aciklama
    };
}
