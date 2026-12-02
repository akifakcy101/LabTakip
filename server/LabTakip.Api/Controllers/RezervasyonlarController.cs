using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/rezervasyonlar")]
public class RezervasyonlarController : ControllerBase
{
    [HttpGet("benim")]
    public ActionResult<List<RezervasyonDto>> Benim()
    {
        var bugun = DateTime.UtcNow.Date;
        return Ok(new List<RezervasyonDto>
        {
            new()
            {
                Id = 1,
                EkipmanId = 1,
                EkipmanAdi = "Dijital Osiloskop",
                LaboratuvarAdi = "Elektronik ve Olcum Lab",
                KullaniciId = 1,
                KullaniciAdSoyad = "Emre Sekizsu",
                Baslangic = DateTime.SpecifyKind(bugun.AddHours(10), DateTimeKind.Utc),
                Bitis = DateTime.SpecifyKind(bugun.AddHours(12), DateTimeKind.Utc),
                Durum = RezervasyonDurum.Aktif
            }
        });
    }

    [HttpGet]
    public ActionResult<List<RezervasyonDto>> Listele([FromQuery] DateTime? tarih)
    {
        var gun = (tarih ?? DateTime.UtcNow).Date;
        return Ok(new List<RezervasyonDto>
        {
            new()
            {
                Id = 1,
                EkipmanId = 1,
                EkipmanAdi = "Dijital Osiloskop",
                LaboratuvarAdi = "Elektronik ve Olcum Lab",
                KullaniciId = 1,
                KullaniciAdSoyad = "Emre Sekizsu",
                Baslangic = DateTime.SpecifyKind(gun.AddHours(10), DateTimeKind.Utc),
                Bitis = DateTime.SpecifyKind(gun.AddHours(12), DateTimeKind.Utc),
                Durum = RezervasyonDurum.Aktif
            }
        });
    }

    [HttpPost]
    public ActionResult<RezervasyonDto> Olustur([FromBody] RezervasyonOlusturIstegi istek)
    {
        return CreatedAtAction(nameof(Benim), new RezervasyonDto
        {
            Id = 15,
            EkipmanId = istek.EkipmanId,
            EkipmanAdi = "Dijital Osiloskop",
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            KullaniciId = 1,
            KullaniciAdSoyad = "Emre Sekizsu",
            Baslangic = istek.Baslangic,
            Bitis = istek.Bitis,
            Durum = RezervasyonDurum.Aktif
        });
    }

    [HttpPost("{id:int}/iptal")]
    public ActionResult<RezervasyonDto> Iptal(int id)
    {
        return Ok(new RezervasyonDto
        {
            Id = id,
            EkipmanId = 1,
            EkipmanAdi = "Dijital Osiloskop",
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            KullaniciId = 1,
            KullaniciAdSoyad = "Emre Sekizsu",
            Baslangic = DateTime.UtcNow.AddHours(2),
            Bitis = DateTime.UtcNow.AddHours(4),
            Durum = RezervasyonDurum.IptalEdildi
        });
    }

    [HttpPost("{id:int}/teslim-al")]
    public ActionResult<RezervasyonDto> TeslimAl(int id)
    {
        return Ok(new RezervasyonDto
        {
            Id = id,
            EkipmanId = 1,
            EkipmanAdi = "Dijital Osiloskop",
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            KullaniciId = 1,
            KullaniciAdSoyad = "Emre Sekizsu",
            Baslangic = DateTime.UtcNow,
            Bitis = DateTime.UtcNow.AddHours(2),
            Durum = RezervasyonDurum.TeslimAlindi
        });
    }

    [HttpPost("{id:int}/iade")]
    public ActionResult<RezervasyonDto> Iade(int id)
    {
        return Ok(new RezervasyonDto
        {
            Id = id,
            EkipmanId = 1,
            EkipmanAdi = "Dijital Osiloskop",
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            KullaniciId = 1,
            KullaniciAdSoyad = "Emre Sekizsu",
            Baslangic = DateTime.UtcNow.AddHours(-2),
            Bitis = DateTime.UtcNow,
            Durum = RezervasyonDurum.IadeEdildi
        });
    }
}
