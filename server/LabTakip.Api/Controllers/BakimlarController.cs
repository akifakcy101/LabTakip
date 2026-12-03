using LabTakip.Api.Services;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/bakimlar")]
[Authorize(Roles = "LabSorumlusu,TeknikServis,SistemYoneticisi")]
public class BakimlarController : ControllerBase
{
    private readonly IBakimServisi _bakimServisi;

    public BakimlarController(IBakimServisi bakimServisi)
    {
        _bakimServisi = bakimServisi;
    }

    [HttpPost]
    public async Task<ActionResult<BakimDto>> Planla([FromBody] BakimOlusturIstegi istek)
    {
        var (bakim, hata, durumKodu) = await _bakimServisi.PlanlaAsync(istek);
        if (bakim is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return Created(string.Empty, bakim);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BakimDto>> Guncelle(int id, [FromBody] BakimGuncelleIstegi istek)
    {
        var (bakim, hata, durumKodu) = await _bakimServisi.GuncelleAsync(id, istek);
        if (bakim is null)
            return StatusCode(durumKodu, new { mesaj = hata });

        return Ok(bakim);
    }
}
