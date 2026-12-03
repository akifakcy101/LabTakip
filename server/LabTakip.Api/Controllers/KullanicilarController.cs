using LabTakip.Api.Data;
using LabTakip.Api.Services;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Controllers;

[ApiController]
[Route("api/kullanicilar")]
[Authorize(Roles = "SistemYoneticisi")]
public class KullanicilarController : ControllerBase
{
    private readonly LabTakipDbContext _db;
    private readonly PasswordHasher<Kullanici> _hasher = new();

    public KullanicilarController(LabTakipDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<KullaniciDto>>> Listele()
    {
        var liste = await _db.Kullanicilar
            .AsNoTracking()
            .OrderBy(k => k.AdSoyad)
            .Select(k => AuthServisi.KullaniciDtoDonustur(k))
            .ToListAsync();

        return Ok(liste);
    }

    [HttpPost]
    public async Task<ActionResult<KullaniciDto>> Olustur([FromBody] KullaniciOlusturIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.AdSoyad) ||
            string.IsNullOrWhiteSpace(istek.Eposta) ||
            string.IsNullOrWhiteSpace(istek.GeciciParola))
        {
            return BadRequest(new { mesaj = "Ad soyad, e-posta ve gecici parola zorunludur." });
        }

        if (await _db.Kullanicilar.AnyAsync(k => k.Eposta == istek.Eposta))
            return Conflict(new { mesaj = "Bu e-posta adresi zaten kayitli." });

        if (!string.IsNullOrWhiteSpace(istek.OkulNo) &&
            await _db.Kullanicilar.AnyAsync(k => k.OkulNo == istek.OkulNo))
        {
            return Conflict(new { mesaj = "Bu okul numarasi zaten kayitli." });
        }

        var kullanici = new Kullanici
        {
            AdSoyad = istek.AdSoyad.Trim(),
            OkulNo = string.IsNullOrWhiteSpace(istek.OkulNo) ? null : istek.OkulNo.Trim(),
            Eposta = istek.Eposta.Trim(),
            Rol = (Data.Rol)(int)istek.Rol,
            Aktif = true
        };
        kullanici.ParolaHash = _hasher.HashPassword(kullanici, istek.GeciciParola);

        _db.Kullanicilar.Add(kullanici);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Listele), AuthServisi.KullaniciDtoDonustur(kullanici));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<KullaniciDto>> Guncelle(int id, [FromBody] KullaniciGuncelleIstegi istek)
    {
        var kullanici = await _db.Kullanicilar.FindAsync(id);
        if (kullanici is null)
            return NotFound(new { mesaj = "Kullanici bulunamadi." });

        kullanici.Rol = (Data.Rol)(int)istek.Rol;
        kullanici.Aktif = istek.Aktif;
        await _db.SaveChangesAsync();

        return Ok(AuthServisi.KullaniciDtoDonustur(kullanici));
    }
}
