using LabTakip.Api.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace LabTakip.Tests;

public class DbFixture
{
    public DbContextOptions<LabTakipDbContext> Options { get; }

    public DbFixture()
    {
        var conn = Environment.GetEnvironmentVariable("LABTAKIP_TEST_CONN")
            ?? throw new InvalidOperationException("LABTAKIP_TEST_CONN ortam degiskeni tanimli degil.");
        Options = new DbContextOptionsBuilder<LabTakipDbContext>().UseNpgsql(conn).Options;

        using var db = new LabTakipDbContext(Options);
        db.Database.Migrate();   // Ilk migration + cakisma kisiti uygulanir
    }
}

public class RezervasyonKisitiTestleri : IClassFixture<DbFixture>
{
    private readonly DbFixture _fx;
    public RezervasyonKisitiTestleri(DbFixture fx) => _fx = fx;

    private static DateTime Saat(int saat) => new(2030, 1, 1, saat, 0, 0, DateTimeKind.Utc);

    private static async Task<(Ekipman ekipman, Kullanici kullanici)> TohumlaAsync(LabTakipDbContext db)
    {
        var id = Guid.NewGuid().ToString("N");
        var kullanici = new Kullanici
        {
            AdSoyad = "Test Kullanici", Eposta = $"{id}@labtakip.test",
            ParolaHash = "x", Rol = Rol.Ogrenci
        };
        var lab = new Laboratuvar { Ad = "Test Lab", Konum = "-", Sorumlu = kullanici };
        var ekipman = new Ekipman
        {
            Laboratuvar = lab, Ad = "Test Cihaz", Tur = "Test", SeriNo = id,
            Durum = EkipmanDurum.Kullanilabilir
        };
        db.Ekipmanlar.Add(ekipman);
        await db.SaveChangesAsync();
        return (ekipman, kullanici);
    }

    private static Rezervasyon Yeni(Ekipman e, Kullanici k, int bas, int bit,
        RezervasyonDurum durum = RezervasyonDurum.Aktif) => new()
    {
        EkipmanId = e.Id, KullaniciId = k.Id,
        Baslangic = Saat(bas), Bitis = Saat(bit), Durum = durum
    };

    [Fact]
    public async Task Cakisan_saat_reddedilir()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();   // sonunda geri alinir
        var (e, k) = await TohumlaAsync(db);

        db.Rezervasyonlar.Add(Yeni(e, k, 10, 11));
        await db.SaveChangesAsync();

        db.Rezervasyonlar.Add(Yeni(e, k, 10, 12));   // 10-11 ile cakisir
        var hata = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        var pg = Assert.IsType<PostgresException>(hata.InnerException);
        Assert.Equal(PostgresErrorCodes.ExclusionViolation, pg.SqlState);
    }

    [Fact]
    public async Task Bitisik_saat_kabul_edilir()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (e, k) = await TohumlaAsync(db);

        db.Rezervasyonlar.Add(Yeni(e, k, 10, 11));
        db.Rezervasyonlar.Add(Yeni(e, k, 11, 12));   // bitisik
        await db.SaveChangesAsync();                 // hata atmamali

        Assert.Equal(2, await db.Rezervasyonlar.CountAsync(r => r.EkipmanId == e.Id));
    }

    [Fact]
    public async Task Iptal_edilmis_rezervasyon_cakisma_sayilmaz()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (e, k) = await TohumlaAsync(db);

        db.Rezervasyonlar.Add(Yeni(e, k, 10, 11, RezervasyonDurum.IptalEdildi));
        db.Rezervasyonlar.Add(Yeni(e, k, 10, 11, RezervasyonDurum.Aktif));
        await db.SaveChangesAsync();                 // hata atmamali
    }

    [Fact]
    public async Task Farkli_ekipmanda_ayni_saat_kabul_edilir()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (e1, k) = await TohumlaAsync(db);
        var (e2, _) = await TohumlaAsync(db);

        db.Rezervasyonlar.Add(Yeni(e1, k, 10, 11));
        db.Rezervasyonlar.Add(Yeni(e2, k, 10, 11));
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Baslangic_bitisten_buyukse_reddedilir()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (e, k) = await TohumlaAsync(db);

        db.Rezervasyonlar.Add(Yeni(e, k, 12, 11));
        var hata = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        var pg = Assert.IsType<PostgresException>(hata.InnerException);
        Assert.Equal(PostgresErrorCodes.CheckViolation, pg.SqlState);
    }

    [Fact]
    public async Task Teslim_alinmis_rezervasyonla_cakisan_reddedilir()
    {
        await using var db = new LabTakipDbContext(_fx.Options);
        await using var tx = await db.Database.BeginTransactionAsync();
        var (e, k) = await TohumlaAsync(db);

        db.Rezervasyonlar.Add(Yeni(e, k, 10, 11, RezervasyonDurum.TeslimAlindi));
        await db.SaveChangesAsync();

        db.Rezervasyonlar.Add(Yeni(e, k, 10, 12, RezervasyonDurum.Aktif));
        var hata = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        var pg = Assert.IsType<PostgresException>(hata.InnerException);
        Assert.Equal(PostgresErrorCodes.ExclusionViolation, pg.SqlState);
    }
}