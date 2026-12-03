using LabTakip.Api.Data;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/raporlar")]
[Authorize(Roles = "LabSorumlusu,TeknikServis,SistemYoneticisi")]
public class RaporlarController : ControllerBase
{
    private readonly LabTakipDbContext _db;

    public RaporlarController(LabTakipDbContext db)
    {
        _db = db;
    }

    [HttpGet("kullanim")]
    public async Task<ActionResult<KullanimRaporuDto>> Kullanim(
        [FromQuery] DateTime? baslangic,
        [FromQuery] DateTime? bitis)
    {
        var bit = (bitis ?? DateTime.UtcNow).ToUniversalTime();
        var bas = (baslangic ?? bit.AddDays(-30)).ToUniversalTime();

        var ekipmanlar = await _db.Ekipmanlar
            .AsNoTracking()
            .Include(e => e.Laboratuvar)
            .OrderBy(e => e.Ad)
            .ToListAsync();

        var rezervasyonlar = await _db.Rezervasyonlar
            .AsNoTracking()
            .Where(r => r.Baslangic >= bas && r.Baslangic <= bit && r.Durum != Data.RezervasyonDurum.IptalEdildi)
            .ToListAsync();

        var arizalar = await _db.ArizaKayitlari
            .AsNoTracking()
            .Where(a => a.BildirimTarihi >= bas && a.BildirimTarihi <= bit)
            .ToListAsync();

        var satirlar = ekipmanlar.Select(e =>
        {
            var eRez = rezervasyonlar.Where(r => r.EkipmanId == e.Id).ToList();
            var eArizaSayisi = arizalar.Count(a => a.EkipmanId == e.Id);
            var toplamSaat = eRez.Sum(r => (r.Bitis - r.Baslangic).TotalHours);

            return new KullanimRaporSatiriDto
            {
                EkipmanId = e.Id,
                EkipmanAdi = e.Ad,
                LaboratuvarAdi = e.Laboratuvar?.Ad ?? "",
                RezervasyonSayisi = eRez.Count,
                ToplamKullanimSaati = Math.Round(toplamSaat, 2),
                ArizaSayisi = eArizaSayisi
            };
        }).ToList();

        return Ok(new KullanimRaporuDto
        {
            Baslangic = bas,
            Bitis = bit,
            ToplamRezervasyon = rezervasyonlar.Count,
            ToplamAriza = arizalar.Count,
            Satirlar = satirlar
        });
    }
}
