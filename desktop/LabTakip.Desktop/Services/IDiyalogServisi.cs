namespace LabTakip.Desktop.Services;

public interface IDiyalogServisi
{
    Task<bool> OnaySorAsync(string baslik, string mesaj);
    string? DosyaSec(string filtre);
    string? KayitYeriSec(string varsayilanDosyaAdi, string filtre);
}
