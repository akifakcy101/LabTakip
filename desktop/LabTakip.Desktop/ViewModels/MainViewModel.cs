using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;

namespace LabTakip.Desktop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IApiIstemcisi _api;
    private readonly IServiceProvider _servisSaglayici;

    [ObservableProperty]
    private bool _oturumAcik;

    [ObservableProperty]
    private ObservableObject? _aktifSayfa;

    [ObservableProperty]
    private string _kullaniciAdSoyad = string.Empty;

    [ObservableProperty]
    private Rol _kullaniciRolu;

    [ObservableProperty]
    private bool _kullanicilarGorunur;

    public GirisViewModel Giris { get; }

    public MainViewModel(
        IApiIstemcisi api,
        GirisViewModel giris,
        IServiceProvider servisSaglayici)
    {
        _api = api;
        Giris = giris;
        _servisSaglayici = servisSaglayici;

        Giris.GirisBasarili += OnGirisBasarili;
        _api.OturumSonlandi += OnOturumSonlandi;
    }

    [RelayCommand]
    private void SayfaAc(string? sayfaAdi)
    {
        if (!OturumAcik || string.IsNullOrWhiteSpace(sayfaAdi))
        {
            return;
        }

        if (sayfaAdi == "Kullanicilar" && !KullanicilarGorunur)
        {
            return;
        }

        AktifSayfa = sayfaAdi switch
        {
            "Ekipmanlar" => _servisSaglayici.GetRequiredService<EkipmanListesiViewModel>(),
            "Rezervasyonlar" => _servisSaglayici.GetRequiredService<RezervasyonTakvimiViewModel>(),
            "Arizalar" => _servisSaglayici.GetRequiredService<ArizaListesiViewModel>(),
            "Bakimlar" => _servisSaglayici.GetRequiredService<BakimListesiViewModel>(),
            "Raporlar" => _servisSaglayici.GetRequiredService<RaporViewModel>(),
            "Kullanicilar" => _servisSaglayici.GetRequiredService<KullaniciYonetimiViewModel>(),
            _ => AktifSayfa
        };
    }

    [RelayCommand]
    private void Cikis()
    {
        _api.CikisYap();
        OturumuKapat(hataMesaji: null);
    }

    private void OnGirisBasarili(GirisCevabi yanit)
    {
        KullaniciAdSoyad = yanit.Kullanici.AdSoyad;
        KullaniciRolu = yanit.Kullanici.Rol;
        KullanicilarGorunur = yanit.Kullanici.Rol == Rol.SistemYoneticisi;
        OturumAcik = true;

        SayfaAc("Ekipmanlar");
    }

    private void OnOturumSonlandi(string? mesaj)
    {
        OturumuKapat(mesaj ?? "Oturumunuz sona erdi. Lütfen tekrar giriş yapın.");
    }

    private void OturumuKapat(string? hataMesaji)
    {
        OturumAcik = false;
        AktifSayfa = null;
        KullaniciAdSoyad = string.Empty;
        KullanicilarGorunur = false;
        Giris.Parola = string.Empty;
        Giris.HataMesaji = hataMesaji;
    }
}
