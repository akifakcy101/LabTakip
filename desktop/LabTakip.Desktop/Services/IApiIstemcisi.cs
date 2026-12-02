using LabTakip.Desktop.Models;

namespace LabTakip.Desktop.Services;

public interface IApiIstemcisi
{
    string? Token { get; }
    GirisYanitiDto? AktifKullanici { get; }

    event Action<string?>? OturumSonlandi;

    Task<GirisYanitiDto> GirisYapAsync(string eposta, string parola, CancellationToken ct = default);
    void CikisYap();

    Task<IReadOnlyList<LaboratuvarDto>> LaboratuvarlariGetirAsync(CancellationToken ct = default);

    Task<IReadOnlyList<EkipmanDto>> EkipmanlariGetirAsync(
        string? ara = null,
        EkipmanDurum? durum = null,
        CancellationToken ct = default);

    Task<EkipmanDto> EkipmanEkleAsync(EkipmanKaydetIstegiDto istek, CancellationToken ct = default);
    Task<EkipmanDto> EkipmanGuncelleAsync(int id, EkipmanKaydetIstegiDto istek, CancellationToken ct = default);
    Task<IReadOnlyList<EkipmanGecmisDto>> EkipmanGecmisiGetirAsync(int ekipmanId, CancellationToken ct = default);
    Task<IceAktarmaSonucuDto> EkipmanlariIceAktarAsync(
        IReadOnlyList<IceAktarmaSatiriDto> satirlar,
        CancellationToken ct = default);
    Task EkipmaniKullanimaAcAsync(int ekipmanId, CancellationToken ct = default);

    Task<IReadOnlyList<ArizaDto>> ArizalariGetirAsync(
        ArizaDurum? durum = null,
        ArizaOncelik? oncelik = null,
        CancellationToken ct = default);
    Task<ArizaDto> ArizaGuncelleAsync(int id, ArizaGuncelleIstegiDto istek, CancellationToken ct = default);

    Task<IReadOnlyList<BakimDto>> BakimlariGetirAsync(CancellationToken ct = default);
    Task<BakimDto> BakimOlusturAsync(BakimOlusturIstegiDto istek, CancellationToken ct = default);
    Task<BakimDto> BakimGuncelleAsync(int id, BakimGuncelleIstegiDto istek, CancellationToken ct = default);

    Task<IReadOnlyList<RezervasyonDto>> RezervasyonlariGetirAsync(DateTime gunYerel, CancellationToken ct = default);
    Task RezervasyonIptalEtAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<KullaniciDto>> KullanicilariGetirAsync(string? ara = null, CancellationToken ct = default);
    Task<IReadOnlyList<KullaniciDto>> TeknisyenleriGetirAsync(CancellationToken ct = default);
    Task<KullaniciDto> KullaniciOlusturAsync(KullaniciOlusturIstegiDto istek, CancellationToken ct = default);
    Task<KullaniciDto> KullaniciGuncelleAsync(int id, KullaniciGuncelleIstegiDto istek, CancellationToken ct = default);

    Task<KullanimRaporuDto> KullanimRaporuGetirAsync(
        DateTime baslangicUtc,
        DateTime bitisUtc,
        CancellationToken ct = default);
}
