namespace LabTakip.Shared.Dtos;

public class BildirimDto
{
    public int Id { get; set; }
    public string Baslik { get; set; } = "";
    public string Icerik { get; set; } = "";
    public bool Okundu { get; set; }
    public DateTime Tarih { get; set; }
}

public class CihazTokenIstegi
{
    public string Token { get; set; } = "";
}
