using ClosedXML.Excel;
using LabTakip.Desktop.Models;

namespace LabTakip.Desktop.Services;

public sealed class ExcelServisi : IExcelServisi
{
    public Task<IReadOnlyList<IceAktarmaSatiriDto>> EkipmanExcelOkuAsync(
        string dosyaYolu,
        CancellationToken ct = default)
    {
        return Task.Run<IReadOnlyList<IceAktarmaSatiriDto>>(() =>
        {
            ct.ThrowIfCancellationRequested();

            using var kitap = new XLWorkbook(dosyaYolu);
            var sayfa = kitap.Worksheets.FirstOrDefault()
                ?? throw new InvalidOperationException("Excel dosyasında çalışma sayfası bulunamadı.");

            var sonSatir = sayfa.LastRowUsed()?.RowNumber() ?? 1;
            var satirlar = new List<IceAktarmaSatiriDto>();

            // 1. satır başlık kabul edilir.
            for (var r = 2; r <= sonSatir; r++)
            {
                ct.ThrowIfCancellationRequested();

                var ad = sayfa.Cell(r, 1).GetString().Trim();
                var tur = sayfa.Cell(r, 2).GetString().Trim();
                var seriNo = sayfa.Cell(r, 3).GetString().Trim();
                var labAdi = sayfa.Cell(r, 4).GetString().Trim();
                var aciklama = sayfa.Cell(r, 5).GetString().Trim();

                if (string.IsNullOrEmpty(ad)
                    && string.IsNullOrEmpty(tur)
                    && string.IsNullOrEmpty(seriNo)
                    && string.IsNullOrEmpty(labAdi)
                    && string.IsNullOrEmpty(aciklama))
                {
                    continue;
                }

                satirlar.Add(new IceAktarmaSatiriDto(
                    r,
                    ad,
                    tur,
                    seriNo,
                    labAdi,
                    string.IsNullOrEmpty(aciklama) ? null : aciklama));
            }

            return satirlar;
        }, ct);
    }

    public Task RaporExceleYazAsync(
        string dosyaYolu,
        DateTime baslangic,
        DateTime bitis,
        IReadOnlyList<RaporSatiri> satirlar,
        int toplamRezervasyon,
        int toplamAriza,
        CancellationToken ct = default)
    {
        return Task.Run(() =>
        {
            ct.ThrowIfCancellationRequested();

            using var kitap = new XLWorkbook();
            var sayfa = kitap.Worksheets.Add("Kullanım Raporu");

            sayfa.Cell(1, 1).Value = "LabTakip Ekipman Kullanım Raporu";
            sayfa.Cell(1, 1).Style.Font.Bold = true;
            sayfa.Cell(1, 1).Style.Font.FontSize = 14;

            sayfa.Cell(2, 1).Value = $"Tarih Aralığı: {baslangic:dd.MM.yyyy} - {bitis:dd.MM.yyyy}";

            string[] basliklar =
            [
                "Ekipman",
                "Laboratuvar",
                "Rezervasyon Sayısı",
                "Toplam Kullanım (Saat)",
                "Arıza Sayısı"
            ];

            for (var c = 0; c < basliklar.Length; c++)
            {
                var hucre = sayfa.Cell(4, c + 1);
                hucre.Value = basliklar[c];
                hucre.Style.Font.Bold = true;
                hucre.Style.Fill.BackgroundColor = XLColor.FromHtml("#ECE8DF");
            }

            var satir = 5;
            foreach (var veri in satirlar)
            {
                ct.ThrowIfCancellationRequested();

                sayfa.Cell(satir, 1).Value = veri.EkipmanAdi;
                sayfa.Cell(satir, 2).Value = veri.LaboratuvarAdi;
                sayfa.Cell(satir, 3).Value = veri.RezervasyonSayisi;
                sayfa.Cell(satir, 4).Value = Math.Round(veri.ToplamKullanimSaati, 2);
                sayfa.Cell(satir, 5).Value = veri.ArizaSayisi;
                satir++;
            }

            sayfa.Cell(satir + 1, 1).Value = "Toplam";
            sayfa.Cell(satir + 1, 1).Style.Font.Bold = true;
            sayfa.Cell(satir + 1, 3).Value = toplamRezervasyon;
            sayfa.Cell(satir + 1, 3).Style.Font.Bold = true;
            sayfa.Cell(satir + 1, 5).Value = toplamAriza;
            sayfa.Cell(satir + 1, 5).Style.Font.Bold = true;

            sayfa.Columns().AdjustToContents();
            kitap.SaveAs(dosyaYolu);
        }, ct);
    }
}
