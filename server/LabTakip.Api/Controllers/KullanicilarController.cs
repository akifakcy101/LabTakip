using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/kullanicilar")]
public class KullanicilarController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<KullaniciDto>> Listele()
    {
        return Ok(new List<KullaniciDto>
        {
            new() { Id = 1, AdSoyad = "Emre Sekizsu", OkulNo = "221180001", Eposta = "emre@gazi.edu.tr", Rol = Rol.Ogrenci, Aktif = true },
            new() { Id = 2, AdSoyad = "Akif Akcay", OkulNo = null, Eposta = "akif@gazi.edu.tr", Rol = Rol.LabSorumlusu, Aktif = true },
            new() { Id = 3, AdSoyad = "Yavuz Selim Kibiroglu", OkulNo = null, Eposta = "yavuz@gazi.edu.tr", Rol = Rol.TeknikServis, Aktif = true }
        });
    }

    [HttpPost]
    public ActionResult<KullaniciDto> Olustur([FromBody] KullaniciOlusturIstegi istek)
    {
        return CreatedAtAction(nameof(Listele), new KullaniciDto
        {
            Id = 4,
            AdSoyad = istek.AdSoyad,
            OkulNo = istek.OkulNo,
            Eposta = istek.Eposta,
            Rol = istek.Rol,
            Aktif = true
        });
    }

    [HttpPut("{id:int}")]
    public ActionResult<KullaniciDto> Guncelle(int id, [FromBody] KullaniciGuncelleIstegi istek)
    {
        return Ok(new KullaniciDto
        {
            Id = id,
            AdSoyad = "Ornek Kullanici",
            Eposta = "kullanici@gazi.edu.tr",
            Rol = istek.Rol,
            Aktif = istek.Aktif
        });
    }
}
