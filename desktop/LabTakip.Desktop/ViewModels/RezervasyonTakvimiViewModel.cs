using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;
using LabTakip.Shared;

namespace LabTakip.Desktop.ViewModels;

public partial class RezervasyonTakvimiViewModel : SayfaViewModel
{
    private readonly IApiIstemcisi _api;
    private readonly IDiyalogServisi _diyalog;

    public ObservableCollection<RezervasyonSatiri> Rezervasyonlar { get; } = new();

    [ObservableProperty]
    private DateTime _seciliGun = DateTime.Today;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(IptalEtCommand))]
    private RezervasyonSatiri? _seciliRezervasyon;

    public RezervasyonTakvimiViewModel(IApiIstemcisi api, IDiyalogServisi diyalog)
    {
        _api = api;
        _diyalog = diyalog;
        _ = VerileriYukleAsync();
    }

    partial void OnSeciliGunChanged(DateTime value)
    {
        _ = VerileriYukleAsync();
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        OncekiGunCommand.NotifyCanExecuteChanged();
        SonrakiGunCommand.NotifyCanExecuteChanged();
        BugunCommand.NotifyCanExecuteChanged();
        IptalEtCommand.NotifyCanExecuteChanged();
    }

    protected override Task VerileriYukleAsync()
    {
        return CalistirAsync(async () =>
        {
            var liste = await _api.RezervasyonlariGetirAsync(SeciliGun);
            Rezervasyonlar.Clear();
            foreach (var dto in liste)
            {
                Rezervasyonlar.Add(new RezervasyonSatiri(
                    dto.Id,
                    dto.EkipmanId,
                    dto.EkipmanAdi,
                    dto.LaboratuvarAdi,
                    dto.KullaniciAdSoyad,
                    TarihDonusturucu.YerelSaateCevir(dto.Baslangic),
                    TarihDonusturucu.YerelSaateCevir(dto.Bitis),
                    dto.Durum));
            }
        });
    }

    private bool MesgulDegil() => !Mesgul;

    private bool IptalEdilebilirMi() =>
        SeciliRezervasyon is not null
        && SeciliRezervasyon.Durum == RezervasyonDurum.Aktif
        && !Mesgul;

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private void OncekiGun() => SeciliGun = SeciliGun.Date.AddDays(-1);

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private void SonrakiGun() => SeciliGun = SeciliGun.Date.AddDays(1);

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private void Bugun() => SeciliGun = DateTime.Today;

    [RelayCommand(CanExecute = nameof(IptalEdilebilirMi))]
    private async Task IptalEtAsync()
    {
        if (SeciliRezervasyon is null)
        {
            return;
        }

        var secili = SeciliRezervasyon;
        var onaylandi = await _diyalog.OnaySorAsync(
            "Rezervasyon İptali",
            $"{secili.KullaniciAdSoyad} kullanıcısının {secili.EkipmanAdi} rezervasyonu iptal edilsin mi?");

        if (!onaylandi)
        {
            return;
        }

        await CalistirAsync(async () =>
        {
            await _api.RezervasyonIptalEtAsync(secili.Id);
            BilgiMesaji = "Rezervasyon iptal edildi.";

            var liste = await _api.RezervasyonlariGetirAsync(SeciliGun);
            Rezervasyonlar.Clear();
            foreach (var dto in liste)
            {
                Rezervasyonlar.Add(new RezervasyonSatiri(
                    dto.Id,
                    dto.EkipmanId,
                    dto.EkipmanAdi,
                    dto.LaboratuvarAdi,
                    dto.KullaniciAdSoyad,
                    TarihDonusturucu.YerelSaateCevir(dto.Baslangic),
                    TarihDonusturucu.YerelSaateCevir(dto.Bitis),
                    dto.Durum));
            }
        }, bilgiyiTemizle: true);
    }
}
