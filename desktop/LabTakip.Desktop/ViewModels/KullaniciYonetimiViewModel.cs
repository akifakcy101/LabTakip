using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.ViewModels;

public partial class KullaniciYonetimiViewModel : SayfaViewModel
{
    private readonly IApiIstemcisi _api;

    public ObservableCollection<KullaniciSatiri> Kullanicilar { get; } = new();
    public IReadOnlyList<Rol> Roller { get; } = Enum.GetValues<Rol>();

    [ObservableProperty]
    private string _aramaMetni = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DegisiklikleriKaydetCommand))]
    private KullaniciSatiri? _seciliKullanici;

    [ObservableProperty]
    private Rol _duzenlenenRol;

    [ObservableProperty]
    private bool _duzenlenenAktif;

    [ObservableProperty]
    private KullaniciFormViewModel? _form;

    public KullaniciYonetimiViewModel(IApiIstemcisi api)
    {
        _api = api;
        _ = VerileriYukleAsync();
    }

    partial void OnAramaMetniChanged(string value)
    {
        _ = VerileriYukleAsync();
    }

    partial void OnSeciliKullaniciChanged(KullaniciSatiri? value)
    {
        if (value is not null)
        {
            DuzenlenenRol = value.Rol;
            DuzenlenenAktif = value.Aktif;
        }
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        AraCommand.NotifyCanExecuteChanged();
        YeniEkleCommand.NotifyCanExecuteChanged();
        DegisiklikleriKaydetCommand.NotifyCanExecuteChanged();
    }

    protected override Task VerileriYukleAsync()
    {
        return CalistirAsync(async () =>
        {
            var seciliId = SeciliKullanici?.Id;
            var liste = await _api.KullanicilariGetirAsync(AramaMetni);
            Kullanicilar.Clear();
            foreach (var dto in liste)
            {
                Kullanicilar.Add(new KullaniciSatiri(
                    dto.Id,
                    dto.AdSoyad,
                    dto.OkulNo,
                    dto.Eposta,
                    dto.Rol,
                    dto.Aktif));
            }

            if (seciliId.HasValue)
            {
                SeciliKullanici = Kullanicilar.FirstOrDefault(k => k.Id == seciliId.Value);
            }
        });
    }

    private bool MesgulDegil() => !Mesgul;
    private bool KullaniciSeciliMi() => SeciliKullanici is not null && !Mesgul;

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private Task AraAsync() => VerileriYukleAsync();

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private void YeniEkle()
    {
        Form = new KullaniciFormViewModel(_api, FormKapatildi);
    }

    [RelayCommand(CanExecute = nameof(KullaniciSeciliMi))]
    private async Task DegisiklikleriKaydetAsync()
    {
        if (SeciliKullanici is null)
        {
            return;
        }

        var seciliId = SeciliKullanici.Id;
        await CalistirAsync(async () =>
        {
            await _api.KullaniciGuncelleAsync(
                seciliId,
                new KullaniciGuncelleIstegi
                {
                    Rol = DuzenlenenRol,
                    Aktif = DuzenlenenAktif
                });

            BilgiMesaji = "Kullanıcı bilgileri güncellendi.";

            var liste = await _api.KullanicilariGetirAsync(AramaMetni);
            Kullanicilar.Clear();
            foreach (var dto in liste)
            {
                Kullanicilar.Add(new KullaniciSatiri(
                    dto.Id,
                    dto.AdSoyad,
                    dto.OkulNo,
                    dto.Eposta,
                    dto.Rol,
                    dto.Aktif));
            }

            SeciliKullanici = Kullanicilar.FirstOrDefault(k => k.Id == seciliId);
        }, bilgiyiTemizle: true);
    }

    private void FormKapatildi(bool kaydedildi)
    {
        Form = null;
        if (kaydedildi)
        {
            BilgiMesaji = "Yeni kullanıcı oluşturuldu.";
            _ = VerileriYukleAsync();
        }
    }
}
