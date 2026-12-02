using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/arizalar")]
public class ArizalarController : ControllerBase
{
    [HttpPost]
    public ActionResult<ArizaDto> Bildir([FromBody] ArizaOlusturIstegi istek)
    {
        return CreatedAtAction(nameof(Listele), new ArizaDto
        {
            Id = 5,
            EkipmanId = istek.EkipmanId,
            EkipmanAdi = "Sinyal Jeneratoru",
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            BildirenId = 1,
            BildirenAdSoyad = "Emre Sekizsu",
            Aciklama = istek.Aciklama,
            Oncelik = istek.Oncelik,
            Durum = ArizaDurum.Acik,
            BildirimTarihi = DateTime.UtcNow
        });
    }

    [HttpGet]
    public ActionResult<List<ArizaDto>> Listele([FromQuery] ArizaDurum? durum)
    {
        var liste = new List<ArizaDto>
        {
            new()
            {
                Id = 1,
                EkipmanId = 2,
                EkipmanAdi = "Sinyal Jeneratoru",
                LaboratuvarAdi = "Elektronik ve Olcum Lab",
                BildirenId = 1,
                BildirenAdSoyad = "Emre Sekizsu",
                Aciklama = "Cikis probu sinyal vermiyor",
                Oncelik = ArizaOncelik.Kritik,
                Durum = ArizaDurum.Acik,
                BildirimTarihi = DateTime.UtcNow.AddHours(-3)
            }
        };

        if (durum.HasValue)
        {
            liste = liste.Where(a => a.Durum == durum.Value).ToList();
        }

        return Ok(liste);
    }

    [HttpPut("{id:int}")]
    public ActionResult<ArizaDto> Guncelle(int id, [FromBody] ArizaGuncelleIstegi istek)
    {
        return Ok(new ArizaDto
        {
            Id = id,
            EkipmanId = 2,
            EkipmanAdi = "Sinyal Jeneratoru",
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            BildirenId = 1,
            BildirenAdSoyad = "Emre Sekizsu",
            Aciklama = "Cikis probu sinyal vermiyor",
            Oncelik = istek.Oncelik,
            Durum = istek.Durum,
            BildirimTarihi = DateTime.UtcNow.AddHours(-3)
        });
    }
}
