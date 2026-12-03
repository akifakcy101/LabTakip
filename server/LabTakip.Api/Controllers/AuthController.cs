using System.Security.Claims;
using LabTakip.Api.Services;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthServisi _authServisi;

    public AuthController(IAuthServisi authServisi)
    {
        _authServisi = authServisi;
    }

    [HttpPost("giris")]
    [AllowAnonymous]
    public async Task<ActionResult<GirisCevabi>> Giris([FromBody] GirisIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Eposta) || string.IsNullOrWhiteSpace(istek.Parola))
            return BadRequest(new { mesaj = "E-posta ve parola zorunludur." });

        var cevap = await _authServisi.GirisYapAsync(istek);
        if (cevap is null)
            return Unauthorized(new { mesaj = "E-posta veya parola hatali." });

        return Ok(cevap);
    }

    [HttpGet("ben")]
    [Authorize]
    public async Task<ActionResult<KullaniciDto>> Ben()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idStr, out var kullaniciId))
            return Unauthorized();

        var kullanici = await _authServisi.KullaniciGetirAsync(kullaniciId);
        if (kullanici is null)
            return Unauthorized();

        return Ok(kullanici);
    }
}
