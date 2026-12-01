namespace LabTakip.Api.Data;

public class Kullanici
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string? OkulNo { get; set; }          // personelde bos olabilir
    public string Eposta { get; set; } = "";
    public string ParolaHash { get; set; } = "";
    public Rol Rol { get; set; }
    public bool Aktif { get; set; } = true;

    public List<Rezervasyon> Rezervasyonlar { get; set; } = new();
    public List<Bildirim> Bildirimler { get; set; } = new();
    public List<CihazToken> CihazTokenlari { get; set; } = new();
}

public class Laboratuvar
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Konum { get; set; } = "";
    public int SorumluId { get; set; }
    public Kullanici Sorumlu { get; set; } = null!;
    public List<Ekipman> Ekipmanlar { get; set; } = new();
}

public class Ekipman
{
    public int Id { get; set; }
    public int LaboratuvarId { get; set; }
    public Laboratuvar Laboratuvar { get; set; } = null!;
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "";
    public string SeriNo { get; set; } = "";
    public EkipmanDurum Durum { get; set; } = EkipmanDurum.Kullanilabilir;
    public string? Aciklama { get; set; }

    public List<Rezervasyon> Rezervasyonlar { get; set; } = new();
    public List<ArizaKaydi> ArizaKayitlari { get; set; } = new();
    public List<BakimKaydi> BakimKayitlari { get; set; } = new();
}

public class Rezervasyon
{
    public int Id { get; set; }
    public int EkipmanId { get; set; }
    public Ekipman Ekipman { get; set; } = null!;
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
    public DateTime Baslangic { get; set; }      // her zaman UTC
    public DateTime Bitis { get; set; }          // her zaman UTC
    public RezervasyonDurum Durum { get; set; } = RezervasyonDurum.Aktif;
}

public class ArizaKaydi
{
    public int Id { get; set; }
    public int EkipmanId { get; set; }
    public Ekipman Ekipman { get; set; } = null!;
    public int BildirenId { get; set; }
    public Kullanici Bildiren { get; set; } = null!;
    public string Aciklama { get; set; } = "";
    public ArizaOncelik Oncelik { get; set; } = ArizaOncelik.Orta;
    public ArizaDurum Durum { get; set; } = ArizaDurum.Acik;
    public DateTime BildirimTarihi { get; set; }
}

public class BakimKaydi
{
    public int Id { get; set; }
    public int EkipmanId { get; set; }
    public Ekipman Ekipman { get; set; } = null!;
    public int? ArizaKaydiId { get; set; }
    public ArizaKaydi? ArizaKaydi { get; set; }
    public int YapanId { get; set; }
    public Kullanici Yapan { get; set; } = null!;
    public DateTime PlanlananTarih { get; set; }
    public BakimDurum Durum { get; set; } = BakimDurum.Planlandi;
    public string? Not { get; set; }
}

public class Bildirim
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
    public string Baslik { get; set; } = "";
    public string Icerik { get; set; } = "";
    public bool Okundu { get; set; }
    public DateTime Tarih { get; set; }
}

public class CihazToken
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
    public string Token { get; set; } = "";
}