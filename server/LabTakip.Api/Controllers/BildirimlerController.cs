using System.Security.Claims;
using LabTakip.Api.Data;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/bildirimler")]
[Authorize]
public class BildirimlerController : ControllerBase
{
    private readonly LabTakipDbContext _db;

    public BildirimlerController(LabTakipDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<BildirimDto>>> Listele()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        var liste = await _db.Bildirimler
            .AsNoTracking()
            .Where(b => b.KullaniciId == kullaniciId)
            .OrderByDescending(b => b.Tarih)
            .Select(b => new BildirimDto
            {
                Id = b.Id,
                Baslik = b.Baslik,
                Icerik = b.Icerik,
                Okundu = b.Okundu,
                Tarih = b.Tarih
            })
            .ToListAsync();

        return Ok(liste);
    }

    [HttpPost("{id:int}/okundu")]
    public async Task<ActionResult<BildirimDto>> OkunduIsaretle(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        var bildirim = await _db.Bildirimler
            .FirstOrDefaultAsync(b => b.Id == id && b.KullaniciId == kullaniciId);

        if (bildirim is null)
            return NotFound(new { mesaj = "Bildirim bulunamadi." });

        bildirim.Okundu = true;
        await _db.SaveChangesAsync();

        return Ok(new BildirimDto
        {
            Id = bildirim.Id,
            Baslik = bildirim.Baslik,
            Icerik = bildirim.Icerik,
            Okundu = bildirim.Okundu,
            Tarih = bildirim.Tarih
        });
    }

    [HttpPost("/api/cihaz-token")]
    public async Task<IActionResult> CihazTokenKaydet([FromBody] CihazTokenIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.Token))
            return BadRequest(new { mesaj = "Token zorunludur." });

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            return Unauthorized();

        var tokenMetin = istek.Token.Trim();
        var mevcut = await _db.CihazTokenlari.FirstOrDefaultAsync(t => t.Token == tokenMetin);

        if (mevcut is not null)
        {
            mevcut.KullaniciId = kullaniciId;
        }
        else
        {
            _db.CihazTokenlari.Add(new CihazToken
            {
                KullaniciId = kullaniciId,
                Token = tokenMetin
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { mesaj = "Cihaz token kaydedildi." });
    }
}
