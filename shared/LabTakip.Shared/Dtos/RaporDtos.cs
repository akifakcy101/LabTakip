namespace LabTakip.Shared.Dtos;

public class KullanimRaporSatiriDto
{
    public int EkipmanId { get; set; }
    public string EkipmanAdi { get; set; } = "";
    public string LaboratuvarAdi { get; set; } = "";
    public int RezervasyonSayisi { get; set; }
    public double ToplamKullanimSaati { get; set; }
    public int ArizaSayisi { get; set; }
}

public class KullanimRaporuDto
{
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public int ToplamRezervasyon { get; set; }
    public int ToplamAriza { get; set; }
    public List<KullanimRaporSatiriDto> Satirlar { get; set; } = new();
}
