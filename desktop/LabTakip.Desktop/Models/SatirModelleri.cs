using LabTakip.Shared;

namespace LabTakip.Desktop.Models;

public sealed record EkipmanSatiri(
    int Id,
    int LaboratuvarId,
    string Ad,
    string Tur,
    string SeriNo,
    string LaboratuvarAdi,
    EkipmanDurum Durum,
    string? Aciklama);

public sealed record LaboratuvarSecenegi(
    int Id,
    string Ad,
    string Konum)
{
    public override string ToString() => Ad;
}

public sealed record GecmisSatiri(
    DateTime Tarih,
    string Tur,
    string Aciklama,
    string Durum);

public sealed record ArizaSatiri(
    int Id,
    int EkipmanId,
    string EkipmanAdi,
    string LaboratuvarAdi,
    string BildirenAdSoyad,
    string Aciklama,
    ArizaOncelik Oncelik,
    ArizaDurum Durum,
    DateTime BildirimTarihi);

public sealed record BakimSatiri(
    int Id,
    int EkipmanId,
    string EkipmanAdi,
    EkipmanDurum EkipmanDurum,
    int? ArizaKaydiId,
    string YapanAdSoyad,
    DateTime PlanlananTarih,
    BakimDurum Durum,
    string? Not);

public sealed record KullaniciSecenegi(
    int Id,
    string AdSoyad)
{
    public override string ToString() => AdSoyad;
}

public sealed record RezervasyonSatiri(
    int Id,
    int EkipmanId,
    string EkipmanAdi,
    string LaboratuvarAdi,
    string KullaniciAdSoyad,
    DateTime Baslangic,
    DateTime Bitis,
    RezervasyonDurum Durum);

public sealed record KullaniciSatiri(
    int Id,
    string AdSoyad,
    string? OkulNo,
    string Eposta,
    Rol Rol,
    bool Aktif);

public sealed record RaporSatiri(
    string EkipmanAdi,
    string LaboratuvarAdi,
    int RezervasyonSayisi,
    double ToplamKullanimSaati,
    int ArizaSayisi);
