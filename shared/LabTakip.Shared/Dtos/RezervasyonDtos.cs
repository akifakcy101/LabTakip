namespace LabTakip.Shared.Dtos;

public class RezervasyonDto
{
    public int Id { get; set; }
    public int EkipmanId { get; set; }
    public string EkipmanAdi { get; set; } = "";
    public string LaboratuvarAdi { get; set; } = "";
    public int KullaniciId { get; set; }
    public string KullaniciAdSoyad { get; set; } = "";
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public RezervasyonDurum Durum { get; set; }
}

public class RezervasyonOlusturIstegi
{
    public int EkipmanId { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
}

public class DoluSaatDto
{
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public RezervasyonDurum Durum { get; set; }
}
