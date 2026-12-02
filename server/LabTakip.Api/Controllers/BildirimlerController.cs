using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/bildirimler")]
public class BildirimlerController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<BildirimDto>> Listele()
    {
        return Ok(new List<BildirimDto>
        {
            new()
            {
                Id = 1,
                Baslik = "Rezervasyon Iptali",
                Icerik = "Rezerve ettiginiz bir cihaz arizali oldugu icin rezervasyonunuz iptal edildi.",
                Okundu = false,
                Tarih = DateTime.UtcNow.AddMinutes(-30)
            },
            new()
            {
                Id = 2,
                Baslik = "Cihaz Kullanima Acildi",
                Icerik = "Dijital Osiloskop bakimi tamamlandi ve kullanima acildi.",
                Okundu = true,
                Tarih = DateTime.UtcNow.AddDays(-1)
            }
        });
    }

    [HttpPost("{id:int}/okundu")]
    public ActionResult<BildirimDto> OkunduIsaretle(int id)
    {
        return Ok(new BildirimDto
        {
            Id = id,
            Baslik = "Rezervasyon Iptali",
            Icerik = "Rezerve ettiginiz bir cihaz arizali oldugu icin rezervasyonunuz iptal edildi.",
            Okundu = true,
            Tarih = DateTime.UtcNow.AddMinutes(-30)
        });
    }

    [HttpPost("/api/cihaz-token")]
    public IActionResult CihazTokenKaydet([FromBody] CihazTokenIstegi istek)
    {
        return Ok(new { mesaj = "Cihaz token kaydedildi." });
    }
}
