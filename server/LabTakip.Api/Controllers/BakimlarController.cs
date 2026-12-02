using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/bakimlar")]
public class BakimlarController : ControllerBase
{
    [HttpPost]
    public ActionResult<BakimDto> Planla([FromBody] BakimOlusturIstegi istek)
    {
        return Created(string.Empty, new BakimDto
        {
            Id = 3,
            EkipmanId = istek.EkipmanId,
            EkipmanAdi = "Sinyal Jeneratoru",
            EkipmanDurum = EkipmanDurum.Bakimda,
            ArizaKaydiId = istek.ArizaKaydiId,
            YapanId = istek.YapanId,
            YapanAdSoyad = "Yavuz Selim Kibiroglu",
            PlanlananTarih = istek.PlanlananTarih,
            Durum = BakimDurum.Planlandi,
            Not = istek.Not
        });
    }

    [HttpPut("{id:int}")]
    public ActionResult<BakimDto> Guncelle(int id, [FromBody] BakimGuncelleIstegi istek)
    {
        return Ok(new BakimDto
        {
            Id = id,
            EkipmanId = 2,
            EkipmanAdi = "Sinyal Jeneratoru",
            EkipmanDurum = EkipmanDurum.Bakimda,
            ArizaKaydiId = 1,
            YapanId = 3,
            YapanAdSoyad = "Yavuz Selim Kibiroglu",
            PlanlananTarih = DateTime.UtcNow.AddDays(1),
            Durum = istek.Durum,
            Not = istek.Not
        });
    }
}
