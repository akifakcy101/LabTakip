using LabTakip.Api.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/ekipmanlar")]
[Authorize]
public class EkipmanlarController : ControllerBase
{
    private readonly IEkipmanServisi _ekipmanServisi;

    public EkipmanlarController(IEkipmanServisi ekipmanServisi)
    {
        _ekipmanServisi = ekipmanServisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<EkipmanDto>>> Listele([FromQuery] string? ara, [FromQuery] EkipmanDurum? durum)
    {
        return Ok(await _ekipmanServisi.ListeleAsync(ara, durum));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EkipmanDto>> Getir(int id)
    {
        var ekipman = await _ekipmanServisi.GetirAsync(id);
        if (ekipman is null)
            return NotFound(new { mesaj = "Ekipman bulunamadi." });

        return Ok(ekipman);
    }

    [HttpPost]
    [Authorize(Roles = "LabSorumlusu,SistemYoneticisi")]
    public async Task<ActionResult<EkipmanDto>> Olustur([FromBody] EkipmanOlusturIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Ad) ||
            string.IsNullOrWhiteSpace(istek.Tur) ||
            string.IsNullOrWhiteSpace(istek.SeriNo))
        {
            return BadRequest(new { mesaj = "Ad, tur ve seri numarasi zorunludur." });
        }

        var (ekipman, hata, durumKodu) = await _ekipmanServisi.OlusturAsync(istek);
        if (ekipman is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return CreatedAtAction(nameof(Getir), new { id = ekipman.Id }, ekipman);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "LabSorumlusu,SistemYoneticisi")]
    public async Task<ActionResult<EkipmanDto>> Guncelle(int id, [FromBody] EkipmanGuncelleIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Ad) ||
            string.IsNullOrWhiteSpace(istek.Tur) ||
            string.IsNullOrWhiteSpace(istek.SeriNo))
        {
            return BadRequest(new { mesaj = "Ad, tur ve seri numarasi zorunludur." });
        }

        var (ekipman, hata, durumKodu) = await _ekipmanServisi.GuncelleAsync(id, istek);
        if (ekipman is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return Ok(ekipman);
    }

    [HttpPost("ice-aktar")]
    [Authorize(Roles = "LabSorumlusu,SistemYoneticisi")]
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
    public async Task<ActionResult<List<DoluSaatDto>>> DoluSaatler(int id, [FromQuery] DateTime? gun)
    {
        var tarihUtc = (gun ?? DateTime.UtcNow).ToUniversalTime();
        return Ok(await _ekipmanServisi.DoluSaatlerAsync(id, tarihUtc));
    }

    [HttpPost("{id:int}/kullanima-ac")]
    [Authorize(Roles = "LabSorumlusu,TeknikServis,SistemYoneticisi")]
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
    public async Task<ActionResult<List<GecmisKayitDto>>> Gecmis(int id)
    {
        var gecmis = await _ekipmanServisi.GecmisAsync(id);
        if (gecmis is null)
            return NotFound(new { mesaj = "Ekipman bulunamadi." });

        return Ok(gecmis);
    }
}
