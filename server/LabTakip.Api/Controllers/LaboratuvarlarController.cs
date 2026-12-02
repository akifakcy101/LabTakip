using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/laboratuvarlar")]
public class LaboratuvarlarController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<LaboratuvarDto>> Listele()
    {
        return Ok(new List<LaboratuvarDto>
        {
            new() { Id = 1, Ad = "Elektronik ve Olcum Lab", Konum = "Muhendislik Fak. B-204", SorumluId = 2, SorumluAdSoyad = "Akif Akcay" },
            new() { Id = 2, Ad = "Mikroislemciler Lab", Konum = "Muhendislik Fak. B-208", SorumluId = 2, SorumluAdSoyad = "Akif Akcay" }
        });
    }
}
