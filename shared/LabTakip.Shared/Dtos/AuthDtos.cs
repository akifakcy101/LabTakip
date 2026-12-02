namespace LabTakip.Shared.Dtos;

public class GirisIstegi
{
    public string Eposta { get; set; } = "";
    public string Parola { get; set; } = "";
}

public class GirisCevabi
{
    public string Token { get; set; } = "";
    public DateTime BitisTarihi { get; set; }
    public KullaniciDto Kullanici { get; set; } = new();
}
