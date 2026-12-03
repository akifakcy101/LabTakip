using Microsoft.EntityFrameworkCore;

namespace LabTakip.Api.Data;

public class LabTakipDbContext : DbContext
{
    public LabTakipDbContext(DbContextOptions<LabTakipDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Laboratuvar> Laboratuvarlar => Set<Laboratuvar>();
    public DbSet<Ekipman> Ekipmanlar => Set<Ekipman>();
    public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();
    public DbSet<ArizaKaydi> ArizaKayitlari => Set<ArizaKaydi>();
    public DbSet<BakimKaydi> BakimKayitlari => Set<BakimKaydi>();
    public DbSet<Bildirim> Bildirimler => Set<Bildirim>();
    public DbSet<CihazToken> CihazTokenlari => Set<CihazToken>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Kullanici>(e =>
        {
            e.Property(x => x.AdSoyad).IsRequired().HasMaxLength(150);
            e.Property(x => x.OkulNo).HasMaxLength(20);
            e.Property(x => x.Eposta).IsRequired().HasMaxLength(200);
            e.Property(x => x.ParolaHash).IsRequired().HasMaxLength(500);
            e.Property(x => x.Rol).HasConversion<string>().HasMaxLength(30);
            e.HasIndex(x => x.Eposta).IsUnique();
            e.HasIndex(x => x.OkulNo).IsUnique();   // NULL degerler birbiriyle cakismaz
        });

        mb.Entity<Laboratuvar>(e =>
        {
            e.Property(x => x.Ad).IsRequired().HasMaxLength(150);
            e.Property(x => x.Konum).IsRequired().HasMaxLength(200);
            e.HasOne(x => x.Sorumlu).WithMany()
             .HasForeignKey(x => x.SorumluId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Ekipman>(e =>
        {
            e.Property(x => x.Ad).IsRequired().HasMaxLength(150);
            e.Property(x => x.Tur).IsRequired().HasMaxLength(100);
            e.Property(x => x.SeriNo).IsRequired().HasMaxLength(100);
            e.HasIndex(x => x.SeriNo).IsUnique();
            e.Property(x => x.Aciklama).HasMaxLength(1000);
            e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(30);
            e.HasOne(x => x.Laboratuvar).WithMany(l => l.Ekipmanlar)
             .HasForeignKey(x => x.LaboratuvarId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Rezervasyon>(e =>
        {
            e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(30);
            e.HasOne(x => x.Ekipman).WithMany(x => x.Rezervasyonlar)
             .HasForeignKey(x => x.EkipmanId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Kullanici).WithMany(x => x.Rezervasyonlar)
             .HasForeignKey(x => x.KullaniciId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<ArizaKaydi>(e =>
        {
            e.Property(x => x.Aciklama).IsRequired().HasMaxLength(1000);
            e.Property(x => x.Oncelik).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(30);
            e.HasOne(x => x.Ekipman).WithMany(x => x.ArizaKayitlari)
             .HasForeignKey(x => x.EkipmanId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Bildiren).WithMany()
             .HasForeignKey(x => x.BildirenId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<BakimKaydi>(e =>
        {
            e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Not).HasMaxLength(1000);
            e.HasOne(x => x.Ekipman).WithMany(x => x.BakimKayitlari)
             .HasForeignKey(x => x.EkipmanId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ArizaKaydi).WithMany()
             .HasForeignKey(x => x.ArizaKaydiId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Yapan).WithMany()
             .HasForeignKey(x => x.YapanId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Bildirim>(e =>
        {
            e.Property(x => x.Baslik).IsRequired().HasMaxLength(200);
            e.Property(x => x.Icerik).IsRequired().HasMaxLength(1000);
            e.HasOne(x => x.Kullanici).WithMany(x => x.Bildirimler)
             .HasForeignKey(x => x.KullaniciId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<CihazToken>(e =>
        {
            e.Property(x => x.Token).IsRequired().HasMaxLength(500);
            e.HasIndex(x => x.Token).IsUnique();
            e.HasOne(x => x.Kullanici).WithMany(x => x.CihazTokenlari)
             .HasForeignKey(x => x.KullaniciId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}