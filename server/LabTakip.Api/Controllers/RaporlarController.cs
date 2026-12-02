using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/raporlar")]
public class RaporlarController : ControllerBase
{
    [HttpGet("kullanim")]
    public ActionResult<KullanimRaporuDto> Kullanim([FromQuery] DateTime? baslangic, [FromQuery] DateTime? bitis)
    {
        var bas = baslangic ?? DateTime.UtcNow.AddDays(-30);
        var bit = bitis ?? DateTime.UtcNow;

        return Ok(new KullanimRaporuDto
        {
            Baslangic = bas,
            Bitis = bit,
            ToplamRezervasyon = 24,
            ToplamAriza = 3,
            Satirlar = new List<KullanimRaporSatiriDto>
            {
                new() { EkipmanId = 1, EkipmanAdi = "Dijital Osiloskop", LaboratuvarAdi = "Elektronik ve Olcum Lab", RezervasyonSayisi = 16, ToplamKullanimSaati = 32.5, ArizaSayisi = 1 },
                new() { EkipmanId = 2, EkipmanAdi = "Sinyal Jeneratoru", LaboratuvarAdi = "Elektronik ve Olcum Lab", RezervasyonSayisi = 8, ToplamKullanimSaati = 14.0, ArizaSayisi = 2 }
            }
        });
    }
}
