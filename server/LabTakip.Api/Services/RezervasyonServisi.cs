using LabTakip.Api.Data;
using LabTakip.Shared.Dtos;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace LabTakip.Api.Services;

public interface IRezervasyonServisi
{
    Task<List<RezervasyonDto>> KullaniciRezervasyonlariAsync(int kullaniciId);
    Task<List<RezervasyonDto>> TumRezervasyonlarAsync(DateTime? tarihUtc);
    Task<(RezervasyonDto? Rezervasyon, string? Hata, int DurumKodu)> OlusturAsync(int kullaniciId, RezervasyonOlusturIstegi istek);
    Task<(RezervasyonDto? Rezervasyon, string? Hata, int DurumKodu)> IptalEtAsync(int rezervasyonId, int istekYapanId, bool personelMi);
    Task<(RezervasyonDto? Rezervasyon, string? Hata, int DurumKodu)> TeslimAlAsync(int rezervasyonId, int istekYapanId);
    Task<(RezervasyonDto? Rezervasyon, string? Hata, int DurumKodu)> IadeEtAsync(int rezervasyonId, int istekYapanId);
}

public class RezervasyonServisi : IRezervasyonServisi
{
    private readonly LabTakipDbContext _db;

    public RezervasyonServisi(LabTakipDbContext db)
    {
        _db = db;
    }

    public async Task<List<RezervasyonDto>> KullaniciRezervasyonlariAsync(int kullaniciId)
    {
        return await _db.Rezervasyonlar
            .AsNoTracking()
            .Include(r => r.Ekipman).ThenInclude(e => e.Laboratuvar)
            .Include(r => r.Kullanici)
            .Where(r => r.KullaniciId == kullaniciId)
            .OrderByDescending(r => r.Baslangic)
            .Select(r => RezervasyonDtoDonustur(r))
            .ToListAsync();
    }

    public async Task<List<RezervasyonDto>> TumRezervasyonlarAsync(DateTime? tarihUtc)
    {
        var sorgu = _db.Rezervasyonlar
            .AsNoTracking()
            .Include(r => r.Ekipman).ThenInclude(e => e.Laboratuvar)
            .Include(r => r.Kullanici)
            .AsQueryable();

        if (tarihUtc.HasValue)
        {
            var gunBas = DateTime.SpecifyKind(tarihUtc.Value.Date, DateTimeKind.Utc);
            var gunBit = gunBas.AddDays(1);
            sorgu = sorgu.Where(r => r.Baslangic < gunBit && r.Bitis > gunBas);
        }

        return await sorgu
            .OrderBy(r => r.Baslangic)
            .Select(r => RezervasyonDtoDonustur(r))
            .ToListAsync();
    }

    public async Task<(RezervasyonDto? Rezervasyon, string? Hata, int DurumKodu)> OlusturAsync(
        int kullaniciId,
        RezervasyonOlusturIstegi istek)
    {
        var baslangic = istek.Baslangic.ToUniversalTime();
        var bitis = istek.Bitis.ToUniversalTime();

        if (baslangic >= bitis)
            return (null, "Baslangic zamani bitis zamanindan once olmalidir.", 400);

        if (baslangic < DateTime.UtcNow)
            return (null, "Gecmis bir zamana rezervasyon yapilamaz.", 400);

        var ekipman = await _db.Ekipmanlar
            .Include(e => e.Laboratuvar)
            .FirstOrDefaultAsync(e => e.Id == istek.EkipmanId);

        if (ekipman is null)
            return (null, "Ekipman bulunamadi.", 404);

        if (ekipman.Durum != Data.EkipmanDurum.Kullanilabilir)
            return (null, $"Ekipman su anda rezerve edilemez (Durum: {ekipman.Durum}).", 409);

        var cakisiyor = await _db.Rezervasyonlar.AnyAsync(r =>
            r.EkipmanId == istek.EkipmanId &&
            (r.Durum == Data.RezervasyonDurum.Aktif || r.Durum == Data.RezervasyonDurum.TeslimAlindi) &&
            r.Baslangic < bitis &&
            r.Bitis > baslangic);

        if (cakisiyor)
            return (null, "Secilen zaman araliginda ekipman icin baska bir rezervasyon mevcut.", 409);

        var rezervasyon = new Rezervasyon
        {
            EkipmanId = istek.EkipmanId,
            KullaniciId = kullaniciId,
            Baslangic = baslangic,
            Bitis = bitis,
            Durum = Data.RezervasyonDurum.Aktif
        };

        _db.Rezervasyonlar.Add(rezervasyon);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23P01")
        {
            return (null, "Secilen zaman araliginda ekipman icin baska bir rezervasyon mevcut.", 409);
        }

        var kullanici = await _db.Kullanicilar.AsNoTracking().FirstAsync(k => k.Id == kullaniciId);
        rezervasyon.Ekipman = ekipman;
        rezervasyon.Kullanici = kullanici;

        return (RezervasyonDtoDonustur(rezervasyon), null, 201);
    }

    public async Task<(RezervasyonDto? Rezervasyon, string? Hata, int DurumKodu)> IptalEtAsync(
        int rezervasyonId,
        int istekYapanId,
        bool personelMi)
    {
        var rezervasyon = await _db.Rezervasyonlar
            .Include(r => r.Ekipman).ThenInclude(e => e.Laboratuvar)
            .Include(r => r.Kullanici)
            .FirstOrDefaultAsync(r => r.Id == rezervasyonId);

        if (rezervasyon is null)
            return (null, "Rezervasyon bulunamadi.", 404);

        if (!personelMi && rezervasyon.KullaniciId != istekYapanId)
            return (null, "Bu rezervasyonu iptal etme yetkiniz yok.", 403);

        if (rezervasyon.Durum != Data.RezervasyonDurum.Aktif)
            return (null, "Yalnizca aktif rezervasyonlar iptal edilebilir.", 400);

        rezervasyon.Durum = Data.RezervasyonDurum.IptalEdildi;
        await _db.SaveChangesAsync();

        return (RezervasyonDtoDonustur(rezervasyon), null, 200);
    }

    public async Task<(RezervasyonDto? Rezervasyon, string? Hata, int DurumKodu)> TeslimAlAsync(
        int rezervasyonId,
        int istekYapanId)
    {
        var rezervasyon = await _db.Rezervasyonlar
            .Include(r => r.Ekipman).ThenInclude(e => e.Laboratuvar)
            .Include(r => r.Kullanici)
            .FirstOrDefaultAsync(r => r.Id == rezervasyonId);

        if (rezervasyon is null)
            return (null, "Rezervasyon bulunamadi.", 404);

        if (rezervasyon.KullaniciId != istekYapanId)
            return (null, "Yalnizca kendi rezervasyonunuzu teslim alabilirsiniz.", 403);

        if (rezervasyon.Durum != Data.RezervasyonDurum.Aktif)
            return (null, "Yalnizca aktif rezervasyonlar teslim alinabilir.", 400);

        rezervasyon.Durum = Data.RezervasyonDurum.TeslimAlindi;
        await _db.SaveChangesAsync();

        return (RezervasyonDtoDonustur(rezervasyon), null, 200);
    }

    public async Task<(RezervasyonDto? Rezervasyon, string? Hata, int DurumKodu)> IadeEtAsync(
        int rezervasyonId,
        int istekYapanId)
    {
        var rezervasyon = await _db.Rezervasyonlar
            .Include(r => r.Ekipman).ThenInclude(e => e.Laboratuvar)
            .Include(r => r.Kullanici)
            .FirstOrDefaultAsync(r => r.Id == rezervasyonId);

        if (rezervasyon is null)
            return (null, "Rezervasyon bulunamadi.", 404);

        if (rezervasyon.KullaniciId != istekYapanId)
            return (null, "Yalnizca kendi rezervasyonunuzu iade edebilirsiniz.", 403);

        if (rezervasyon.Durum != Data.RezervasyonDurum.TeslimAlindi)
            return (null, "Yalnizca teslim alinan cihazlar iade edilebilir.", 400);

        rezervasyon.Durum = Data.RezervasyonDurum.IadeEdildi;
        await _db.SaveChangesAsync();

        return (RezervasyonDtoDonustur(rezervasyon), null, 200);
    }

    private static RezervasyonDto RezervasyonDtoDonustur(Rezervasyon r) => new()
    {
        Id = r.Id,
        EkipmanId = r.EkipmanId,
        EkipmanAdi = r.Ekipman?.Ad ?? "",
        LaboratuvarAdi = r.Ekipman?.Laboratuvar?.Ad ?? "",
        KullaniciId = r.KullaniciId,
        KullaniciAdSoyad = r.Kullanici?.AdSoyad ?? "",
        Baslangic = r.Baslangic,
        Bitis = r.Bitis,
        Durum = (LabTakip.Shared.RezervasyonDurum)(int)r.Durum
    };
}
