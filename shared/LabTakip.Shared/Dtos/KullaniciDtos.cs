namespace LabTakip.Shared.Dtos;

public class KullaniciDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string? OkulNo { get; set; }
    public string Eposta { get; set; } = "";
    public Rol Rol { get; set; }
    public bool Aktif { get; set; }
}

public class KullaniciOlusturIstegi
{
    public string AdSoyad { get; set; } = "";
    public string? OkulNo { get; set; }
    public string Eposta { get; set; } = "";
    public string GeciciParola { get; set; } = "";
    public Rol Rol { get; set; }
}

public class KullaniciGuncelleIstegi
{
    public Rol Rol { get; set; }
    public bool Aktif { get; set; }
}
