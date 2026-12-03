using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LabTakip.Desktop.Converters;

/// <summary>
/// Deger "dolu" ise gosterir, "bos" ise gizler.
/// Bos sayilanlar: null, bos metin, false, 0, eleman sayisi 0 olan liste.
/// ConverterParameter=Ters verilirse tersini yapar (bos ise gosterir).
///
/// Ornekler:
///   Visibility="{Binding HataMesaji, Converter={StaticResource Gorunurluk}}"      hata varsa goster
///   Visibility="{Binding Form, Converter={StaticResource Gorunurluk}}"            panel acikken goster
///   Visibility="{Binding OturumAcik, Converter={StaticResource Gorunurluk}, ConverterParameter=Ters}"
/// </summary>
public sealed class GorunurlukConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var dolu = value switch
        {
            null => false,
            string metin => !string.IsNullOrWhiteSpace(metin),
            bool deger => deger,
            int sayi => sayi != 0,
            ICollection liste => liste.Count > 0,
            _ => true
        };

        if (string.Equals(parameter as string, "Ters", StringComparison.OrdinalIgnoreCase))
        {
            dolu = !dolu;
        }

        return dolu ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}
