namespace LabTakip.Shared.Dtos;

public class EkipmanDto
{
    public int Id { get; set; }
    public int LaboratuvarId { get; set; }
    public string LaboratuvarAdi { get; set; } = "";
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "";
    public string SeriNo { get; set; } = "";
    public EkipmanDurum Durum { get; set; }
    public string? Aciklama { get; set; }
}

public class EkipmanOlusturIstegi
{
    public int LaboratuvarId { get; set; }
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "";
    public string SeriNo { get; set; } = "";
    public string? Aciklama { get; set; }
}

public class EkipmanGuncelleIstegi
{
    public int LaboratuvarId { get; set; }
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "";
    public string SeriNo { get; set; } = "";
    public EkipmanDurum Durum { get; set; }
    public string? Aciklama { get; set; }
}

public class IceAktarCevabi
{
    public int EklenenSayisi { get; set; }
    public int AtlananSayisi { get; set; }
    public string Mesaj { get; set; } = "";
}

public class GecmisKayitDto
{
    public DateTime Tarih { get; set; }
    public string Tur { get; set; } = ""; // "Ariza" veya "Bakim"
    public string Aciklama { get; set; } = "";
    public string Durum { get; set; } = "";
}
