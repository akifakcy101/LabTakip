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
    Task<(EkipmanDto? Ekipman, string? Hata, int DurumKodu)> KullanimaAcAsync(int id);
    Task<(IceAktarCevabi? Sonuc, string? Hata, int DurumKodu)> IceAktarAsync(IFormFile? dosya);
    Task<List<DoluSaatDto>> DoluSaatlerAsync(int ekipmanId, DateTime gunUtc);
    Task<List<GecmisKayitDto>?> GecmisAsync(int ekipmanId);
}

public class EkipmanServisi : IEkipmanServisi
{
    private readonly LabTakipDbContext _db;
    private readonly IBildirimServisi _bildirimServisi;
    private readonly ILogger<EkipmanServisi> _logger;

    public EkipmanServisi(
        LabTakipDbContext db,
        IBildirimServisi bildirimServisi,
        ILogger<EkipmanServisi> logger)
    {
        _db = db;
        _bildirimServisi = bildirimServisi;
        _logger = logger;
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

    public async Task<(EkipmanDto? Ekipman, string? Hata, int DurumKodu)> KullanimaAcAsync(int id)
    {
        var ekipman = await _db.Ekipmanlar
            .Include(e => e.Laboratuvar)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (ekipman is null)
            return (null, "Ekipman bulunamadi.", 404);

        var simdi = DateTime.UtcNow;
        var ilgililerIds = new List<int>();

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            ekipman.Durum = Data.EkipmanDurum.Kullanilabilir;

            var acikArizalar = await _db.ArizaKayitlari
                .Where(a => a.EkipmanId == id && a.Durum != Data.ArizaDurum.Cozuldu)
                .ToListAsync();

            foreach (var ariza in acikArizalar)
            {
                ariza.Durum = Data.ArizaDurum.Cozuldu;
                ilgililerIds.Add(ariza.BildirenId);
            }

            var devamEdenBakimlar = await _db.BakimKayitlari
                .Where(b => b.EkipmanId == id && b.Durum != Data.BakimDurum.Tamamlandi)
                .ToListAsync();

            foreach (var bakim in devamEdenBakimlar)
            {
                bakim.Durum = Data.BakimDurum.Tamamlandi;
            }

            foreach (var kId in ilgililerIds.Distinct())
            {
                _db.Bildirimler.Add(new Bildirim
                {
                    KullaniciId = kId,
                    Baslik = "Cihaz Kullanima Acildi",
                    Icerik = "Bildirdiginiz bir cihazin onarimi tamamlandi ve yeniden kullanima acildi.",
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
            _logger.LogError(ex, "Ekipman kullanima acilirken hata olustu (Id: {EkipmanId})", id);
            throw;
        }

        if (ilgililerIds.Count > 0)
        {
            try
            {
                await _bildirimServisi.GonderAsync(
                    ilgililerIds,
                    "Cihaz Kullanima Acildi",
                    "Bildirdiginiz bir cihazin onarimi tamamlandi ve yeniden kullanima acildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanima acma bildirimi gonderilemedi (Id: {EkipmanId})", id);
            }
        }

        return (EkipmanDtoDonustur(ekipman), null, 200);
    }

    public async Task<(IceAktarCevabi? Sonuc, string? Hata, int DurumKodu)> IceAktarAsync(IFormFile? dosya)
    {
        if (dosya is null || dosya.Length == 0)
            return (null, "Lutfen gecerli bir dosya secin.", 400);

        var mevcutSeriNolar = await _db.Ekipmanlar
            .AsNoTracking()
            .Select(e => e.SeriNo)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase);

        var labIds = await _db.Laboratuvarlar
            .AsNoTracking()
            .Select(l => l.Id)
            .ToHashSetAsync();

        var eklenen = 0;
        var atlanan = 0;

        using var reader = new StreamReader(dosya.OpenReadStream());
        var ilkSatir = true;
        while (await reader.ReadLineAsync() is { } satir)
        {
            if (string.IsNullOrWhiteSpace(satir))
                continue;

            if (ilkSatir)
            {
                ilkSatir = false;
                if (satir.Contains("SeriNo", StringComparison.OrdinalIgnoreCase) ||
                    satir.Contains("Ad", StringComparison.OrdinalIgnoreCase))
                    continue;
            }

            var parcalar = satir.Split([';', ','], StringSplitOptions.TrimEntries);
            if (parcalar.Length < 4 ||
                !int.TryParse(parcalar[0], out var labId) ||
                !labIds.Contains(labId) ||
                string.IsNullOrWhiteSpace(parcalar[1]) ||
                string.IsNullOrWhiteSpace(parcalar[2]) ||
                string.IsNullOrWhiteSpace(parcalar[3]) ||
                mevcutSeriNolar.Contains(parcalar[3]))
            {
                atlanan++;
                continue;
            }

            var yeni = new Ekipman
            {
                LaboratuvarId = labId,
                Ad = parcalar[1],
                Tur = parcalar[2],
                SeriNo = parcalar[3],
                Durum = Data.EkipmanDurum.Kullanilabilir,
                Aciklama = parcalar.Length > 4 && !string.IsNullOrWhiteSpace(parcalar[4]) ? parcalar[4] : null
            };

            _db.Ekipmanlar.Add(yeni);
            mevcutSeriNolar.Add(parcalar[3]);
            eklenen++;
        }

        await _db.SaveChangesAsync();

        return (new IceAktarCevabi
        {
            EklenenSayisi = eklenen,
            AtlananSayisi = atlanan,
            Mesaj = $"{eklenen} ekipman eklendi, {atlanan} satir atlandi."
        }, null, 200);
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
