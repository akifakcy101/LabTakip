using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace LabTakip.Desktop.Converters;

/// <summary>
/// Durum veya oncelik degerine gore renk verir (Styles.xaml'deki fircalar).
/// Kullanim: Foreground="{Binding Durum, Converter={StaticResource DurumRenk}}"
/// Renk tek basina anlam tasimaz; durum her zaman yaziyla da gosterilir.
/// </summary>
public sealed class DurumRenkConverter : IValueConverter
{
    private static readonly Dictionary<string, string> FircaAnahtarlari = new()
    {
        // Yesil: sorun yok / tamamlandi
        ["Kullanilabilir"] = "DurumKullanilabilirFirca",
        ["Cozuldu"] = "DurumKullanilabilirFirca",
        ["Tamamlandi"] = "DurumKullanilabilirFirca",
        ["TeslimAlindi"] = "DurumKullanilabilirFirca",

        // Kirmizi: arizali / acil
        ["Arizali"] = "DurumArizaliFirca",
        ["Kritik"] = "DurumArizaliFirca",
        ["Acik"] = "DurumArizaliFirca",

        // Turuncu: islemde
        ["Bakimda"] = "DurumBakimdaFirca",
        ["Orta"] = "DurumBakimdaFirca",
        ["Inceleniyor"] = "DurumBakimdaFirca",
        ["Devam"] = "DurumBakimdaFirca",

        // Mavi: planli / aktif
        ["Planlandi"] = "VurguFirca",
        ["Aktif"] = "VurguFirca",

        // Gri: pasif
        ["KullanimDisi"] = "DurumKullanimDisiFirca",
        ["Dusuk"] = "DurumKullanimDisiFirca",
        ["IadeEdildi"] = "DurumKullanimDisiFirca",
        ["IptalEdildi"] = "DurumKullanimDisiFirca",

        // Ekipman gecmisindeki kayit turu
        ["Ariza"] = "DurumArizaliFirca",
        ["Bakim"] = "VurguFirca"
    };

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var anahtar = value is not null
                      && FircaAnahtarlari.TryGetValue(value.ToString() ?? string.Empty, out var bulunan)
            ? bulunan
            : "YaziFirca";

        return Application.Current?.TryFindResource(anahtar) as Brush ?? Brushes.Black;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}
