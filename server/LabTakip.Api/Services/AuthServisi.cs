using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LabTakip.Api.Data;
using LabTakip.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LabTakip.Api.Services;

public interface IAuthServisi
{
    Task<GirisCevabi?> GirisYapAsync(GirisIstegi istek);
    Task<KullaniciDto?> KullaniciGetirAsync(int kullaniciId);
}

public class AuthServisi : IAuthServisi
{
    private readonly LabTakipDbContext _db;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<Kullanici> _hasher = new();

    public AuthServisi(LabTakipDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<GirisCevabi?> GirisYapAsync(GirisIstegi istek)
    {
        var kullanici = await _db.Kullanicilar
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.Eposta == istek.Eposta);

        if (kullanici is null || !kullanici.Aktif)
            return null;

        var sonuc = _hasher.VerifyHashedPassword(kullanici, kullanici.ParolaHash, istek.Parola);
        if (sonuc == PasswordVerificationResult.Failed)
            return null;

        var bitis = DateTime.UtcNow.AddHours(8);
        var token = TokenUret(kullanici, bitis);

        return new GirisCevabi
        {
            Token = token,
            BitisTarihi = bitis,
            Kullanici = KullaniciDtoDonustur(kullanici)
        };
    }

    public async Task<KullaniciDto?> KullaniciGetirAsync(int kullaniciId)
    {
        var kullanici = await _db.Kullanicilar
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.Id == kullaniciId && k.Aktif);

        return kullanici is null ? null : KullaniciDtoDonustur(kullanici);
    }

    private string TokenUret(Kullanici kullanici, DateTime bitis)
    {
        var anahtar = _config["Jwt:Anahtar"]
            ?? "LabTakipGelistirmeIcinGeciciGizliAnahtar_EnAz32Karakter!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(anahtar));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new Claim(ClaimTypes.Email, kullanici.Eposta),
            new Claim(ClaimTypes.Role, kullanici.Rol.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Yayinci"] ?? "LabTakip.Api",
            audience: _config["Jwt:HedefKitle"] ?? "LabTakip.Istemciler",
            claims: claims,
            expires: bitis,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    internal static KullaniciDto KullaniciDtoDonustur(Kullanici k) => new()
    {
        Id = k.Id,
        AdSoyad = k.AdSoyad,
        OkulNo = k.OkulNo,
        Eposta = k.Eposta,
        Rol = (LabTakip.Shared.Rol)(int)k.Rol,
        Aktif = k.Aktif
    };
}
