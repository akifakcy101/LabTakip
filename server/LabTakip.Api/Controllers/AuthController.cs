using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("giris")]
    public ActionResult<GirisCevabi> Giris([FromBody] GirisIstegi istek)
    {
        return Ok(new GirisCevabi
        {
            Token = "ornek-jwt-token-faz1",
            BitisTarihi = DateTime.UtcNow.AddHours(8),
            Kullanici = new KullaniciDto
            {
                Id = 1,
                AdSoyad = "Emre Sekizsu",
                OkulNo = "221180001",
                Eposta = istek.Eposta,
                Rol = Rol.Ogrenci,
                Aktif = true
            }
        });
    }

    [HttpGet("ben")]
    public ActionResult<KullaniciDto> Ben()
    {
        return Ok(new KullaniciDto
        {
            Id = 1,
            AdSoyad = "Emre Sekizsu",
            OkulNo = "221180001",
            Eposta = "emre@gazi.edu.tr",
            Rol = Rol.Ogrenci,
            Aktif = true
        });
    }
}
