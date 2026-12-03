using System.Security.Claims;
using LabTakip.Api.Services;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/rezervasyonlar")]
[Authorize]
public class RezervasyonlarController : ControllerBase
{
    private readonly IRezervasyonServisi _rezervasyonServisi;

    public RezervasyonlarController(IRezervasyonServisi rezervasyonServisi)
    {
        _rezervasyonServisi = rezervasyonServisi;
    }

    [HttpGet("benim")]
    public async Task<ActionResult<List<RezervasyonDto>>> Benim()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        return Ok(await _rezervasyonServisi.KullaniciRezervasyonlariAsync(kullaniciId));
    }

    [HttpGet]
    [Authorize(Roles = "LabSorumlusu,TeknikServis,SistemYoneticisi")]
    public async Task<ActionResult<List<RezervasyonDto>>> Listele([FromQuery] DateTime? tarih)
    {
        var tarihUtc = tarih?.ToUniversalTime();
        return Ok(await _rezervasyonServisi.TumRezervasyonlarAsync(tarihUtc));
    }

    [HttpPost]
    public async Task<ActionResult<RezervasyonDto>> Olustur([FromBody] RezervasyonOlusturIstegi istek)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        var (rezervasyon, hata, durumKodu) = await _rezervasyonServisi.OlusturAsync(kullaniciId, istek);
        if (rezervasyon is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return CreatedAtAction(nameof(Benim), rezervasyon);
    }

    [HttpPost("{id:int}/iptal")]
    public async Task<ActionResult<RezervasyonDto>> Iptal(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        var personelMi = User.IsInRole("LabSorumlusu") ||
                         User.IsInRole("TeknikServis") ||
                         User.IsInRole("SistemYoneticisi");

        var (rezervasyon, hata, durumKodu) = await _rezervasyonServisi.IptalEtAsync(id, kullaniciId, personelMi);
        if (rezervasyon is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return Ok(rezervasyon);
    }

    [HttpPost("{id:int}/teslim-al")]
    public async Task<ActionResult<RezervasyonDto>> TeslimAl(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        var (rezervasyon, hata, durumKodu) = await _rezervasyonServisi.TeslimAlAsync(id, kullaniciId);
        if (rezervasyon is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return Ok(rezervasyon);
    }

    [HttpPost("{id:int}/iade")]
    public async Task<ActionResult<RezervasyonDto>> Iade(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        var (rezervasyon, hata, durumKodu) = await _rezervasyonServisi.IadeEtAsync(id, kullaniciId);
        if (rezervasyon is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return Ok(rezervasyon);
    }
}
