using LabTakip.Desktop.Models;

namespace LabTakip.Desktop.Services;

public interface IExcelServisi
{
    Task<IReadOnlyList<IceAktarmaSatiriDto>> EkipmanExcelOkuAsync(string dosyaYolu, CancellationToken ct = default);

    Task RaporExceleYazAsync(
        string dosyaYolu,
        DateTime baslangic,
        DateTime bitis,
        IReadOnlyList<RaporSatiri> satirlar,
        int toplamRezervasyon,
        int toplamAriza,
        CancellationToken ct = default);
}
