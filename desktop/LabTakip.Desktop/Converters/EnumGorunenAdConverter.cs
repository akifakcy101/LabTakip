using System.Globalization;
using System.Windows.Data;

namespace LabTakip.Desktop.Converters;

/// <summary>
/// Kod icindeki isimleri (Arizali, LabSorumlusu...) ekranda Turkce gosterir.
/// Enum'un hangi namespace'te oldugu onemli degil; ismine bakar.
/// Kullanim: Text="{Binding Durum, Converter={StaticResource EnumAd}}"
/// Deger null ise ConverterParameter yazilir (ornegin "Tumu").
/// </summary>
public sealed class EnumGorunenAdConverter : IValueConverter
{
    private static readonly Dictionary<string, string> Adlar = new()
    {
        // Ekipman durumu
        ["Kullanilabilir"] = "Kullanılabilir",
        ["Arizali"] = "Arızalı",
        ["Bakimda"] = "Bakımda",
        ["KullanimDisi"] = "Kullanım Dışı",

        // Rezervasyon durumu
        ["Aktif"] = "Aktif",
        ["TeslimAlindi"] = "Teslim Alındı",
        ["IadeEdildi"] = "İade Edildi",
        ["IptalEdildi"] = "İptal Edildi",

        // Ariza onceligi ve durumu
        ["Dusuk"] = "Düşük",
        ["Orta"] = "Orta",
        ["Kritik"] = "Kritik",
        ["Acik"] = "Açık",
        ["Inceleniyor"] = "İnceleniyor",
        ["Cozuldu"] = "Çözüldü",

        // Bakim durumu
        ["Planlandi"] = "Planlandı",
        ["Devam"] = "Devam Ediyor",
        ["Tamamlandi"] = "Tamamlandı",

        // Roller
        ["Ogrenci"] = "Öğrenci",
        ["Akademisyen"] = "Akademisyen",
        ["LabSorumlusu"] = "Lab Sorumlusu",
        ["TeknikServis"] = "Teknik Servis",
        ["SistemYoneticisi"] = "Sistem Yöneticisi",

        // Ekipman gecmisindeki kayit turu
        ["Ariza"] = "Arıza",
        ["Bakim"] = "Bakım"
    };

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
        {
            return parameter as string ?? string.Empty;
        }

        var ad = value.ToString() ?? string.Empty;
        return Adlar.TryGetValue(ad, out var gorunenAd) ? gorunenAd : ad;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}
