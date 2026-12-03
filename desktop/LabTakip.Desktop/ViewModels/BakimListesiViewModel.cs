using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.ViewModels;

public partial class BakimListesiViewModel : SayfaViewModel
{
    private readonly IApiIstemcisi _api;

    public ObservableCollection<BakimSatiri> Bakimlar { get; } = new();
    public IReadOnlyList<BakimDurum> DurumSecenekleri { get; } = Enum.GetValues<BakimDurum>();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(BakimGuncelleCommand))]
    [NotifyCanExecuteChangedFor(nameof(KullanimaAcCommand))]
    private BakimSatiri? _seciliBakim;

    [ObservableProperty]
    private BakimDurum _duzenlenenDurum;

    [ObservableProperty]
    private BakimFormViewModel? _form;

    public BakimListesiViewModel(IApiIstemcisi api)
    {
        _api = api;
        _ = VerileriYukleAsync();
    }

    partial void OnSeciliBakimChanged(BakimSatiri? value)
    {
        if (value is not null)
        {
            DuzenlenenDurum = value.Durum;
        }
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        YeniBakimCommand.NotifyCanExecuteChanged();
        BakimGuncelleCommand.NotifyCanExecuteChanged();
        KullanimaAcCommand.NotifyCanExecuteChanged();
    }

    protected override Task VerileriYukleAsync()
    {
        return CalistirAsync(async () =>
        {
            var seciliId = SeciliBakim?.Id;
            var liste = await _api.BakimlariGetirAsync();
            Bakimlar.Clear();
            foreach (var dto in liste)
            {
                Bakimlar.Add(DtoyuSatiraCevir(dto));
            }

            if (seciliId.HasValue)
            {
                SeciliBakim = Bakimlar.FirstOrDefault(b => b.Id == seciliId.Value);
            }
        });
    }

    private bool MesgulDegil() => !Mesgul;
    private bool BakimSeciliMi() => SeciliBakim is not null && !Mesgul;

    private bool KullanimaAcilabilirMi() =>
        SeciliBakim is not null
        && !Mesgul
        && SeciliBakim.EkipmanDurum is EkipmanDurum.Arizali or EkipmanDurum.Bakimda;

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private async Task YeniBakimAsync()
    {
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

            Form = new BakimFormViewModel(_api, ekipmanlar, teknisyenler, null, null, FormKapatildi);
        });
    }

    [RelayCommand(CanExecute = nameof(BakimSeciliMi))]
    private async Task BakimGuncelleAsync()
    {
        if (SeciliBakim is null)
        {
            return;
        }

        var seciliId = SeciliBakim.Id;
        var mevcutNot = SeciliBakim.Not;
        await CalistirAsync(async () =>
        {
            await _api.BakimGuncelleAsync(seciliId, new BakimGuncelleIstegi
            {
                Durum = DuzenlenenDurum,
                Not = mevcutNot
            });
            BilgiMesaji = "Bakım durumu güncellendi.";

            var liste = await _api.BakimlariGetirAsync();
            Bakimlar.Clear();
            foreach (var dto in liste)
            {
                Bakimlar.Add(DtoyuSatiraCevir(dto));
            }

            SeciliBakim = Bakimlar.FirstOrDefault(b => b.Id == seciliId);
        }, bilgiyiTemizle: true);
    }

    [RelayCommand(CanExecute = nameof(KullanimaAcilabilirMi))]
    private async Task KullanimaAcAsync()
    {
        if (SeciliBakim is null)
        {
            return;
        }

        var seciliId = SeciliBakim.Id;
        var ekipmanId = SeciliBakim.EkipmanId;
        await CalistirAsync(async () =>
        {
            await _api.EkipmaniKullanimaAcAsync(ekipmanId);
            BilgiMesaji = "Ekipman tekrar kullanıma açıldı.";

            var liste = await _api.BakimlariGetirAsync();
            Bakimlar.Clear();
            foreach (var dto in liste)
            {
                Bakimlar.Add(DtoyuSatiraCevir(dto));
            }

            SeciliBakim = Bakimlar.FirstOrDefault(b => b.Id == seciliId);
        }, bilgiyiTemizle: true);
    }

    private void FormKapatildi(bool kaydedildi)
    {
        Form = null;
        if (kaydedildi)
        {
            BilgiMesaji = "Bakım kaydı oluşturuldu.";
            _ = VerileriYukleAsync();
        }
    }

    private static BakimSatiri DtoyuSatiraCevir(BakimDto dto) =>
        new(
            dto.Id,
            dto.EkipmanId,
            dto.EkipmanAdi,
            dto.EkipmanDurum,
            dto.ArizaKaydiId,
            dto.YapanAdSoyad,
            TarihDonusturucu.YerelSaateCevir(dto.PlanlananTarih),
            dto.Durum,
            dto.Not);
}
