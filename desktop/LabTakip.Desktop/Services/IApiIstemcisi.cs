using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.Services;

public interface IApiIstemcisi
{
    string? Token { get; }
    KullaniciDto? AktifKullanici { get; }

    event Action<string?>? OturumSonlandi;

    Task<GirisCevabi> GirisYapAsync(string eposta, string parola, CancellationToken ct = default);
    void CikisYap();

    Task<IReadOnlyList<LaboratuvarDto>> LaboratuvarlariGetirAsync(CancellationToken ct = default);

    Task<IReadOnlyList<EkipmanDto>> EkipmanlariGetirAsync(
        string? ara = null,
        EkipmanDurum? durum = null,
        CancellationToken ct = default);

    Task<EkipmanDto> EkipmanEkleAsync(EkipmanOlusturIstegi istek, CancellationToken ct = default);
    Task<EkipmanDto> EkipmanGuncelleAsync(int id, EkipmanGuncelleIstegi istek, CancellationToken ct = default);
    Task<IReadOnlyList<GecmisKayitDto>> EkipmanGecmisiGetirAsync(int ekipmanId, CancellationToken ct = default);
    Task<IceAktarCevabi> EkipmanlariIceAktarAsync(
        IReadOnlyList<EkipmanOlusturIstegi> satirlar,
        CancellationToken ct = default);
    Task<EkipmanDto> EkipmaniKullanimaAcAsync(int ekipmanId, CancellationToken ct = default);

    Task<IReadOnlyList<ArizaDto>> ArizalariGetirAsync(
        ArizaDurum? durum = null,
        ArizaOncelik? oncelik = null,
        CancellationToken ct = default);
    Task<ArizaDto> ArizaGuncelleAsync(int id, ArizaGuncelleIstegi istek, CancellationToken ct = default);

    Task<IReadOnlyList<BakimDto>> BakimlariGetirAsync(CancellationToken ct = default);
    Task<BakimDto> BakimOlusturAsync(BakimOlusturIstegi istek, CancellationToken ct = default);
    Task<BakimDto> BakimGuncelleAsync(int id, BakimGuncelleIstegi istek, CancellationToken ct = default);

    Task<IReadOnlyList<RezervasyonDto>> RezervasyonlariGetirAsync(DateTime gunYerel, CancellationToken ct = default);
    Task<RezervasyonDto> RezervasyonIptalEtAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<KullaniciDto>> KullanicilariGetirAsync(string? ara = null, CancellationToken ct = default);
    Task<IReadOnlyList<KullaniciDto>> TeknisyenleriGetirAsync(CancellationToken ct = default);
    Task<KullaniciDto> KullaniciOlusturAsync(KullaniciOlusturIstegi istek, CancellationToken ct = default);
    Task<KullaniciDto> KullaniciGuncelleAsync(int id, KullaniciGuncelleIstegi istek, CancellationToken ct = default);

    Task<KullanimRaporuDto> KullanimRaporuGetirAsync(
        DateTime baslangicUtc,
        DateTime bitisUtc,
        CancellationToken ct = default);
}
