namespace LabTakip.Desktop.Models;

public sealed class ApiHatasiException : Exception
{
    public int DurumKodu { get; }
    public string KullaniciMesaji { get; }

    public ApiHatasiException(int durumKodu, string kullaniciMesaji, Exception? innerException = null)
        : base(kullaniciMesaji, innerException)
    {
        DurumKodu = durumKodu;
        KullaniciMesaji = kullaniciMesaji;
    }
}
