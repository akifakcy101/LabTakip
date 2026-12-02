namespace LabTakip.Desktop.Models;

public sealed record GirisIstegiDto(string Eposta, string Parola);

public sealed record GirisYanitiDto(
    string Token,
    int KullaniciId,
    string AdSoyad,
    string Eposta,
    Rol Rol);

public sealed record LaboratuvarDto(int Id, string Ad, string Konum);

public sealed record EkipmanDto(
    int Id,
    int LaboratuvarId,
    string LaboratuvarAdi,
    string Ad,
    string Tur,
    string SeriNo,
    EkipmanDurum Durum,
    string? Aciklama);

public sealed record EkipmanKaydetIstegiDto(
    int LaboratuvarId,
    string Ad,
    string Tur,
    string SeriNo,
    EkipmanDurum Durum,
    string? Aciklama);

public sealed record EkipmanGecmisDto(
    DateTime TarihUtc,
    string Tur,
    string Aciklama,
    string Durum);

public sealed record IceAktarmaSatiriDto(
    int SatirNo,
    string Ad,
    string Tur,
    string SeriNo,
    string LaboratuvarAdi,
    string? Aciklama);

public sealed record IceAktarmaSonucuDto(
    int EklenenSayisi,
    IReadOnlyList<string> Hatalar);

public sealed record ArizaDto(
    int Id,
    int EkipmanId,
    string EkipmanAdi,
    string LaboratuvarAdi,
    string BildirenAdSoyad,
    string Aciklama,
    ArizaOncelik Oncelik,
    ArizaDurum Durum,
    DateTime BildirimTarihiUtc);

public sealed record ArizaGuncelleIstegiDto(
    ArizaDurum Durum,
    ArizaOncelik Oncelik);

public sealed record BakimDto(
    int Id,
    int EkipmanId,
    string EkipmanAdi,
    EkipmanDurum EkipmanDurum,
    int? ArizaKaydiId,
    int YapanId,
    string YapanAdSoyad,
    DateTime PlanlananTarihUtc,
    BakimDurum Durum,
    string? Not);

public sealed record BakimOlusturIstegiDto(
    int EkipmanId,
    int? ArizaKaydiId,
    int YapanId,
    DateTime PlanlananTarihUtc,
    string? Not);

public sealed record BakimGuncelleIstegiDto(BakimDurum Durum);

public sealed record RezervasyonDto(
    int Id,
    int EkipmanId,
    string EkipmanAdi,
    string LaboratuvarAdi,
    int KullaniciId,
    string KullaniciAdSoyad,
    DateTime BaslangicUtc,
    DateTime BitisUtc,
    RezervasyonDurum Durum);

public sealed record KullaniciDto(
    int Id,
    string AdSoyad,
    string? OkulNo,
    string Eposta,
    Rol Rol,
    bool Aktif);

public sealed record KullaniciOlusturIstegiDto(
    string AdSoyad,
    string? OkulNo,
    string Eposta,
    string GeciciParola,
    Rol Rol);

public sealed record KullaniciGuncelleIstegiDto(
    Rol Rol,
    bool Aktif);

public sealed record RaporSatiriDto(
    string EkipmanAdi,
    string LaboratuvarAdi,
    int RezervasyonSayisi,
    double ToplamKullanimSaati,
    int ArizaSayisi);

public sealed record KullanimRaporuDto(
    int ToplamRezervasyon,
    int ToplamAriza,
    IReadOnlyList<RaporSatiriDto> Satirlar);

public sealed class ApiHatasiException : Exception
{
    public int DurumKodu { get; }
    public string KullaniciMesaji { get; }

    public ApiHatasiException(int durumKodu, string kullaniciMesaji, Exception? innerException = null)
        : base(kullaniciMesaji, innerException)
    {
        DurumKodu = durumKodu;
        KullaniciMesaji = kullaniciMesaji;
    }
}
