using System.Security.Claims;
using LabTakip.Api.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/arizalar")]
[Authorize]
public class ArizalarController : ControllerBase
{
    private readonly IArizaServisi _arizaServisi;

    public ArizalarController(IArizaServisi arizaServisi)
    {
        _arizaServisi = arizaServisi;
    }

    [HttpPost]
    public async Task<ActionResult<ArizaDto>> Bildir([FromBody] ArizaOlusturIstegi istek)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        var (ariza, hata, durumKodu) = await _arizaServisi.BildirAsync(kullaniciId, istek);
        if (ariza is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return CreatedAtAction(nameof(Listele), ariza);
    }

    [HttpGet]
    [Authorize(Roles = "LabSorumlusu,TeknikServis,SistemYoneticisi")]
    public async Task<ActionResult<List<ArizaDto>>> Listele([FromQuery] ArizaDurum? durum)
    {
        return Ok(await _arizaServisi.ListeleAsync(durum));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "LabSorumlusu,TeknikServis,SistemYoneticisi")]
    public async Task<ActionResult<ArizaDto>> Guncelle(int id, [FromBody] ArizaGuncelleIstegi istek)
    {
        var (ariza, hata, durumKodu) = await _arizaServisi.GuncelleAsync(id, istek);
        if (ariza is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return Ok(ariza);
    }
}
