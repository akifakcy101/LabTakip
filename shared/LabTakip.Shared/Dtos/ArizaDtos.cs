namespace LabTakip.Shared.Dtos;

public class ArizaDto
{
    public int Id { get; set; }
    public int EkipmanId { get; set; }
    public string EkipmanAdi { get; set; } = "";
    public string LaboratuvarAdi { get; set; } = "";
    public int BildirenId { get; set; }
    public string BildirenAdSoyad { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public ArizaOncelik Oncelik { get; set; }
    public ArizaDurum Durum { get; set; }
    public DateTime BildirimTarihi { get; set; }
}

public class ArizaOlusturIstegi
{
    public int EkipmanId { get; set; }
    public string Aciklama { get; set; } = "";
    public ArizaOncelik Oncelik { get; set; } = ArizaOncelik.Orta;
}

public class ArizaGuncelleIstegi
{
    public ArizaDurum Durum { get; set; }
    public ArizaOncelik Oncelik { get; set; }
}
