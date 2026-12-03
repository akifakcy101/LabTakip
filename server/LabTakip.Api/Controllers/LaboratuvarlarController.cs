using LabTakip.Api.Data;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/laboratuvarlar")]
[Authorize]
public class LaboratuvarlarController : ControllerBase
{
    private readonly LabTakipDbContext _db;

    public LaboratuvarlarController(LabTakipDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<LaboratuvarDto>>> Listele()
    {
        var liste = await _db.Laboratuvarlar
            .AsNoTracking()
            .Include(l => l.Sorumlu)
            .OrderBy(l => l.Ad)
            .Select(l => new LaboratuvarDto
            {
                Id = l.Id,
                Ad = l.Ad,
                Konum = l.Konum,
                SorumluId = l.SorumluId,
                SorumluAdSoyad = l.Sorumlu.AdSoyad
            })
            .ToListAsync();

        return Ok(liste);
    }
}
