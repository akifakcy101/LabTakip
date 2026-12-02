using System.Windows;
using Microsoft.Win32;

namespace LabTakip.Desktop.Services;

public sealed class WpfDiyalogServisi : IDiyalogServisi
{
    public Task<bool> OnaySorAsync(string baslik, string mesaj)
    {
        var sonuc = MessageBox.Show(mesaj, baslik, MessageBoxButton.YesNo, MessageBoxImage.Question);
        return Task.FromResult(sonuc == MessageBoxResult.Yes);
    }

    public string? DosyaSec(string filtre)
    {
        var diyalog = new OpenFileDialog
        {
            Filter = filtre,
            CheckFileExists = true
        };
        return diyalog.ShowDialog() == true ? diyalog.FileName : null;
    }

    public string? KayitYeriSec(string varsayilanDosyaAdi, string filtre)
    {
        var diyalog = new SaveFileDialog
        {
            FileName = varsayilanDosyaAdi,
            Filter = filtre
        };
        return diyalog.ShowDialog() == true ? diyalog.FileName : null;
    }
}
