namespace LabTakip.Shared.Dtos;

public class BakimDto
{
    public int Id { get; set; }
    public int EkipmanId { get; set; }
    public string EkipmanAdi { get; set; } = "";
    public EkipmanDurum EkipmanDurum { get; set; }
    public int? ArizaKaydiId { get; set; }
    public int YapanId { get; set; }
    public string YapanAdSoyad { get; set; } = "";
    public DateTime PlanlananTarih { get; set; }
    public BakimDurum Durum { get; set; }
    public string? Not { get; set; }
}

public class BakimOlusturIstegi
{
    public int EkipmanId { get; set; }
    public int? ArizaKaydiId { get; set; }
    public int YapanId { get; set; }
    public DateTime PlanlananTarih { get; set; }
    public string? Not { get; set; }
}

public class BakimGuncelleIstegi
{
    public BakimDurum Durum { get; set; }
    public string? Not { get; set; }
}
