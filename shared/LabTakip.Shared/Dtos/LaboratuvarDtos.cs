namespace LabTakip.Shared.Dtos;

public class LaboratuvarDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Konum { get; set; } = "";
    public int SorumluId { get; set; }
    public string SorumluAdSoyad { get; set; } = "";
}
