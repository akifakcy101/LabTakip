using LabTakip.Desktop.Models;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.Services;

public interface IExcelServisi
{
    Task<IReadOnlyList<ExcelEkipmanSatiri>> EkipmanExcelOkuAsync(
        string dosyaYolu,
        CancellationToken ct = default);

    ExcelDogrulamaSonucu EkipmanSatirlariniDogrula(
        IReadOnlyList<ExcelEkipmanSatiri> satirlar,
        IReadOnlyList<LaboratuvarDto> laboratuvarlar,
        IReadOnlySet<string> mevcutSeriNolar);

    byte[] EkipmanCsvOlustur(IReadOnlyList<EkipmanOlusturIstegi> satirlar);

    Task RaporExceleYazAsync(
        string dosyaYolu,
        DateTime baslangic,
        DateTime bitis,
        IReadOnlyList<RaporSatiri> satirlar,
        int toplamRezervasyon,
        int toplamAriza,
        CancellationToken ct = default);
}
