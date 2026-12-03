using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.ViewModels;

public partial class ArizaListesiViewModel : SayfaViewModel
{
    private readonly IApiIstemcisi _api;
    private bool _filtreTemizleniyor;

    public ObservableCollection<ArizaSatiri> Arizalar { get; } = new();
    public IReadOnlyList<ArizaDurum> DurumSecenekleri { get; } = Enum.GetValues<ArizaDurum>();
    public IReadOnlyList<ArizaOncelik> OncelikSecenekleri { get; } = Enum.GetValues<ArizaOncelik>();

    [ObservableProperty]
    private ArizaDurum? _durumFiltresi;

    [ObservableProperty]
    private ArizaOncelik? _oncelikFiltresi;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ArizaGuncelleCommand))]
    [NotifyCanExecuteChangedFor(nameof(BakimPlanlaCommand))]
    private ArizaSatiri? _seciliAriza;

    [ObservableProperty]
    private ArizaDurum _duzenlenenDurum;

    [ObservableProperty]
    private ArizaOncelik _duzenlenenOncelik;

    [ObservableProperty]
    private BakimFormViewModel? _bakimFormu;

    public ArizaListesiViewModel(IApiIstemcisi api)
    {
        _api = api;
        _ = VerileriYukleAsync();
    }

    partial void OnDurumFiltresiChanged(ArizaDurum? value)
    {
        if (_filtreTemizleniyor)
        {
            return;
        }

        _ = VerileriYukleAsync();
    }

    partial void OnOncelikFiltresiChanged(ArizaOncelik? value)
    {
        if (_filtreTemizleniyor)
        {
            return;
        }

        _ = VerileriYukleAsync();
    }

    partial void OnSeciliArizaChanged(ArizaSatiri? value)
    {
        if (value is not null)
        {
            DuzenlenenDurum = value.Durum;
            DuzenlenenOncelik = value.Oncelik;
        }
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        FiltreyiTemizleCommand.NotifyCanExecuteChanged();
        ArizaGuncelleCommand.NotifyCanExecuteChanged();
        BakimPlanlaCommand.NotifyCanExecuteChanged();
    }

    protected override Task VerileriYukleAsync()
    {
        return CalistirAsync(async () =>
        {
            var seciliId = SeciliAriza?.Id;
            var liste = await _api.ArizalariGetirAsync(DurumFiltresi, OncelikFiltresi);
            Arizalar.Clear();
            foreach (var dto in liste)
            {
                Arizalar.Add(DtoyuSatiraCevir(dto));
            }

            if (seciliId.HasValue)
            {
                SeciliAriza = Arizalar.FirstOrDefault(a => a.Id == seciliId.Value);
            }
        });
    }

    private bool MesgulDegil() => !Mesgul;
    private bool ArizaSeciliMi() => SeciliAriza is not null && !Mesgul;

    private bool BakimPlanlanabilirMi() =>
        SeciliAriza is not null
        && SeciliAriza.Durum != ArizaDurum.Cozuldu
        && !Mesgul;

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private Task FiltreyiTemizleAsync()
    {
        _filtreTemizleniyor = true;
        try
        {
            DurumFiltresi = null;
            OncelikFiltresi = null;
        }
        finally
        {
            _filtreTemizleniyor = false;
        }

        return VerileriYukleAsync();
    }

    [RelayCommand(CanExecute = nameof(ArizaSeciliMi))]
    private async Task ArizaGuncelleAsync()
    {
        if (SeciliAriza is null)
        {
            return;
        }

        var seciliId = SeciliAriza.Id;
        await CalistirAsync(async () =>
        {
            await _api.ArizaGuncelleAsync(seciliId, new ArizaGuncelleIstegi
            {
                Durum = DuzenlenenDurum,
                Oncelik = DuzenlenenOncelik
            });
            BilgiMesaji = "Arıza kaydı güncellendi.";

            var liste = await _api.ArizalariGetirAsync(DurumFiltresi, OncelikFiltresi);
            Arizalar.Clear();
            foreach (var dto in liste)
            {
                Arizalar.Add(DtoyuSatiraCevir(dto));
            }

            SeciliAriza = Arizalar.FirstOrDefault(a => a.Id == seciliId);
        }, bilgiyiTemizle: true);
    }

    [RelayCommand(CanExecute = nameof(BakimPlanlanabilirMi))]
    private async Task BakimPlanlaAsync()
    {
        if (SeciliAriza is null)
        {
            return;
        }

        var ariza = SeciliAriza;
        await CalistirAsync(async () =>
        {
            var ekipmanlarTask = _api.EkipmanlariGetirAsync();
            var teknisyenlerTask = _api.TeknisyenleriGetirAsync();
            await Task.WhenAll(ekipmanlarTask, teknisyenlerTask);

            var ekipmanlar = (await ekipmanlarTask)
                .Select(e => new EkipmanSatiri(e.Id, e.LaboratuvarId, e.Ad, e.Tur, e.SeriNo, e.LaboratuvarAdi, e.Durum, e.Aciklama))
                .ToList();

            var teknisyenler = (await teknisyenlerTask)
                .Select(k => new KullaniciSecenegi(k.Id, k.AdSoyad))
                .ToList();

            BakimFormu = new BakimFormViewModel(
                _api,
                ekipmanlar,
                teknisyenler,
                ariza.EkipmanId,
                ariza.Id,
                BakimFormuKapatildi);
        });
    }

    private void BakimFormuKapatildi(bool kaydedildi)
    {
        BakimFormu = null;
        if (kaydedildi)
        {
            BilgiMesaji = "Bakım planlandı.";
            _ = VerileriYukleAsync();
        }
    }

    private static ArizaSatiri DtoyuSatiraCevir(ArizaDto dto) =>
        new(
            dto.Id,
            dto.EkipmanId,
            dto.EkipmanAdi,
            dto.LaboratuvarAdi,
            dto.BildirenAdSoyad,
            dto.Aciklama,
            dto.Oncelik,
            dto.Durum,
            TarihDonusturucu.YerelSaateCevir(dto.BildirimTarihi));
}
