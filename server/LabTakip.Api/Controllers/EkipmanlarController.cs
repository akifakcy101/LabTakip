using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/ekipmanlar")]
public class EkipmanlarController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<EkipmanDto>> Listele([FromQuery] string? ara, [FromQuery] EkipmanDurum? durum)
    {
        var liste = new List<EkipmanDto>
        {
            new() { Id = 1, LaboratuvarId = 1, LaboratuvarAdi = "Elektronik ve Olcum Lab", Ad = "Dijital Osiloskop", Tur = "Osiloskop", SeriNo = "OSC-1001", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "100 MHz 2 kanal" },
            new() { Id = 2, LaboratuvarId = 1, LaboratuvarAdi = "Elektronik ve Olcum Lab", Ad = "Sinyal Jeneratoru", Tur = "Jenerator", SeriNo = "SIG-2042", Durum = EkipmanDurum.Arizali, Aciklama = "Cikis probu arizali" },
            new() { Id = 3, LaboratuvarId = 2, LaboratuvarAdi = "Mikroislemciler Lab", Ad = "STM32 Gelistirme Kiti", Tur = "Gelistirme Kiti", SeriNo = "MCU-3015", Durum = EkipmanDurum.Bakimda, Aciklama = "Periyodik kontrol" }
        };

        if (!string.IsNullOrWhiteSpace(ara))
        {
            liste = liste.Where(e =>
                e.Ad.Contains(ara, StringComparison.OrdinalIgnoreCase) ||
                e.Tur.Contains(ara, StringComparison.OrdinalIgnoreCase) ||
                e.SeriNo.Contains(ara, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (durum.HasValue)
        {
            liste = liste.Where(e => e.Durum == durum.Value).ToList();
        }

        return Ok(liste);
    }

    [HttpGet("{id:int}")]
    public ActionResult<EkipmanDto> Getir(int id)
    {
        return Ok(new EkipmanDto
        {
            Id = id,
            LaboratuvarId = 1,
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            Ad = "Dijital Osiloskop",
            Tur = "Osiloskop",
            SeriNo = $"OSC-{1000 + id}",
            Durum = EkipmanDurum.Kullanilabilir,
            Aciklama = "100 MHz 2 kanal"
        });
    }

    [HttpPost]
    public ActionResult<EkipmanDto> Olustur([FromBody] EkipmanOlusturIstegi istek)
    {
        return CreatedAtAction(nameof(Getir), new { id = 10 }, new EkipmanDto
        {
            Id = 10,
            LaboratuvarId = istek.LaboratuvarId,
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            Ad = istek.Ad,
            Tur = istek.Tur,
            SeriNo = istek.SeriNo,
            Durum = EkipmanDurum.Kullanilabilir,
            Aciklama = istek.Aciklama
        });
    }

    [HttpPut("{id:int}")]
    public ActionResult<EkipmanDto> Guncelle(int id, [FromBody] EkipmanGuncelleIstegi istek)
    {
        return Ok(new EkipmanDto
        {
            Id = id,
            LaboratuvarId = istek.LaboratuvarId,
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            Ad = istek.Ad,
            Tur = istek.Tur,
            SeriNo = istek.SeriNo,
            Durum = istek.Durum,
            Aciklama = istek.Aciklama
        });
    }

    [HttpPost("ice-aktar")]
    public ActionResult<IceAktarCevabi> IceAktar(IFormFile? dosya)
    {
        return Ok(new IceAktarCevabi
        {
            EklenenSayisi = 5,
            AtlananSayisi = 0,
            Mesaj = "5 ekipman ornek olarak ice aktarildi."
        });
    }

    [HttpGet("{id:int}/rezervasyonlar")]
    public ActionResult<List<DoluSaatDto>> DoluSaatler(int id, [FromQuery] DateTime? gun)
    {
        var tarih = (gun ?? DateTime.UtcNow).Date;
        return Ok(new List<DoluSaatDto>
        {
            new() { Baslangic = DateTime.SpecifyKind(tarih.AddHours(10), DateTimeKind.Utc), Bitis = DateTime.SpecifyKind(tarih.AddHours(11), DateTimeKind.Utc), Durum = RezervasyonDurum.Aktif },
            new() { Baslangic = DateTime.SpecifyKind(tarih.AddHours(14), DateTimeKind.Utc), Bitis = DateTime.SpecifyKind(tarih.AddHours(16), DateTimeKind.Utc), Durum = RezervasyonDurum.TeslimAlindi }
        });
    }

    [HttpPost("{id:int}/kullanima-ac")]
    public ActionResult<EkipmanDto> KullanimaAc(int id)
    {
        return Ok(new EkipmanDto
        {
            Id = id,
            LaboratuvarId = 1,
            LaboratuvarAdi = "Elektronik ve Olcum Lab",
            Ad = "Dijital Osiloskop",
            Tur = "Osiloskop",
            SeriNo = $"OSC-{1000 + id}",
            Durum = EkipmanDurum.Kullanilabilir,
            Aciklama = "Onarim tamamlandi, kullanima acildi."
        });
    }

    [HttpGet("{id:int}/gecmis")]
    public ActionResult<List<GecmisKayitDto>> Gecmis(int id)
    {
        return Ok(new List<GecmisKayitDto>
        {
            new() { Tarih = DateTime.UtcNow.AddDays(-2), Tur = "Bakim", Aciklama = "Kalibrasyon yapildi", Durum = "Tamamlandi" },
            new() { Tarih = DateTime.UtcNow.AddDays(-5), Tur = "Ariza", Aciklama = "Guc kablosu temassizligi", Durum = "Cozuldu" }
        });
    }
}
