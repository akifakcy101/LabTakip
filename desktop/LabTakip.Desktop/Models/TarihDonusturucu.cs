namespace LabTakip.Desktop.Models;

public static class TarihDonusturucu
{
    public static DateTime YerelSaateCevir(DateTime utcTarih) =>
        utcTarih.Kind == DateTimeKind.Local
            ? utcTarih
            : DateTime.SpecifyKind(utcTarih, DateTimeKind.Utc).ToLocalTime();

    public static DateTime UtcSaateCevir(DateTime yerelTarih) =>
        yerelTarih.Kind == DateTimeKind.Utc
            ? yerelTarih
            : DateTime.SpecifyKind(yerelTarih, DateTimeKind.Local).ToUniversalTime();
}
