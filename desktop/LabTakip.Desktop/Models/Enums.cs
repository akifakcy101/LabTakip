namespace LabTakip.Desktop.Models;

public enum Rol
{
    Ogrenci,
    Akademisyen,
    LabSorumlusu,
    TeknikServis,
    SistemYoneticisi
}

public enum EkipmanDurum
{
    Kullanilabilir,
    Arizali,
    Bakimda,
    KullanimDisi
}

public enum RezervasyonDurum
{
    Aktif,
    TeslimAlindi,
    IadeEdildi,
    IptalEdildi
}

public enum ArizaOncelik
{
    Dusuk,
    Orta,
    Kritik
}

public enum ArizaDurum
{
    Acik,
    Inceleniyor,
    Cozuldu
}

public enum BakimDurum
{
    Planlandi,
    Devam,
    Tamamlandi
}
