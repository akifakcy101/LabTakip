using System.Text;
using ClosedXML.Excel;
using LabTakip.Desktop.Models;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.Services;

public sealed class ExcelServisi : IExcelServisi
{
    public Task<IReadOnlyList<ExcelEkipmanSatiri>> EkipmanExcelOkuAsync(
        string dosyaYolu,
        CancellationToken ct = default)
    {
        return Task.Run<IReadOnlyList<ExcelEkipmanSatiri>>(() =>
        {
            ct.ThrowIfCancellationRequested();

            using var kitap = new XLWorkbook(dosyaYolu);
            var sayfa = kitap.Worksheets.FirstOrDefault()
                ?? throw new InvalidOperationException("Excel dosyasında çalışma sayfası bulunamadı.");

            var sonSatir = sayfa.LastRowUsed()?.RowNumber() ?? 1;
            var satirlar = new List<ExcelEkipmanSatiri>();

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

                satirlar.Add(new ExcelEkipmanSatiri(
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

    public ExcelDogrulamaSonucu EkipmanSatirlariniDogrula(
        IReadOnlyList<ExcelEkipmanSatiri> satirlar,
        IReadOnlyList<LaboratuvarDto> laboratuvarlar,
        IReadOnlySet<string> mevcutSeriNolar)
    {
        var gecerliler = new List<EkipmanOlusturIstegi>();
        var hatalar = new List<string>();
        var gorulenSeriNolar = new HashSet<string>(mevcutSeriNolar, StringComparer.OrdinalIgnoreCase);

        foreach (var satir in satirlar)
        {
            if (string.IsNullOrWhiteSpace(satir.Ad))
            {
                hatalar.Add($"Satır {satir.SatirNo}: Ekipman adı boş");
                continue;
            }

            if (string.IsNullOrWhiteSpace(satir.Tur))
            {
                hatalar.Add($"Satır {satir.SatirNo}: Ekipman türü boş");
                continue;
            }

            if (string.IsNullOrWhiteSpace(satir.SeriNo))
            {
                hatalar.Add($"Satır {satir.SatirNo}: Seri no boş");
                continue;
            }

            var temizSeriNo = satir.SeriNo.Trim();
            if (!gorulenSeriNolar.Add(temizSeriNo))
            {
                hatalar.Add($"Satır {satir.SatirNo}: Seri no zaten kayıtlı ({temizSeriNo})");
                continue;
            }

            var labMetin = satir.LaboratuvarAdi.Trim();
            var lab = laboratuvarlar.FirstOrDefault(l =>
                string.Equals(l.Ad, labMetin, StringComparison.OrdinalIgnoreCase));

            if (lab is null && int.TryParse(labMetin, out var labId))
            {
                lab = laboratuvarlar.FirstOrDefault(l => l.Id == labId);
            }

            if (lab is null)
            {
                hatalar.Add($"Satır {satir.SatirNo}: Laboratuvar bulunamadı ({satir.LaboratuvarAdi})");
                continue;
            }

            gecerliler.Add(new EkipmanOlusturIstegi
            {
                LaboratuvarId = lab.Id,
                Ad = satir.Ad.Trim(),
                Tur = satir.Tur.Trim(),
                SeriNo = temizSeriNo,
                Aciklama = string.IsNullOrWhiteSpace(satir.Aciklama) ? null : satir.Aciklama.Trim()
            });
        }

        return new ExcelDogrulamaSonucu(gecerliler, hatalar);
    }

    public byte[] EkipmanCsvOlustur(IReadOnlyList<EkipmanOlusturIstegi> satirlar)
    {
        var sb = new StringBuilder();
        sb.AppendLine("LaboratuvarId;Ad;Tur;SeriNo;Aciklama");

        foreach (var s in satirlar)
        {
            sb.Append(s.LaboratuvarId);
            sb.Append(';');
            sb.Append(CsvAlaniTemizle(s.Ad));
            sb.Append(';');
            sb.Append(CsvAlaniTemizle(s.Tur));
            sb.Append(';');
            sb.Append(CsvAlaniTemizle(s.SeriNo));
            sb.Append(';');
            sb.AppendLine(CsvAlaniTemizle(s.Aciklama));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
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

    private static string CsvAlaniTemizle(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return string.Empty;
        }

        return deger
            .Replace(';', ' ')
            .Replace(',', ' ')
            .Replace('\r', ' ')
            .Replace('\n', ' ')
            .Trim();
    }
}
