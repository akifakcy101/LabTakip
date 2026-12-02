using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;

namespace LabTakip.Desktop.ViewModels;

public partial class EkipmanListesiViewModel : SayfaViewModel
{
    private readonly IApiIstemcisi _api;
    private readonly IDiyalogServisi _diyalog;
    private readonly IExcelServisi _excel;

    public ObservableCollection<EkipmanSatiri> Ekipmanlar { get; } = new();
    public ObservableCollection<string> IceAktarmaHatalari { get; } = new();

    public IReadOnlyList<EkipmanDurum> Durumlar { get; } = Enum.GetValues<EkipmanDurum>();

    [ObservableProperty]
    private string _aramaMetni = string.Empty;

    [ObservableProperty]
    private EkipmanDurum? _seciliDurum;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DuzenleCommand))]
    [NotifyCanExecuteChangedFor(nameof(GecmisGosterCommand))]
    private EkipmanSatiri? _seciliEkipman;

    [ObservableProperty]
    private EkipmanFormViewModel? _form;

    [ObservableProperty]
    private EkipmanGecmisiViewModel? _gecmis;

    public EkipmanListesiViewModel(
        IApiIstemcisi api,
        IDiyalogServisi diyalog,
        IExcelServisi excel)
    {
        _api = api;
        _diyalog = diyalog;
        _excel = excel;

        _ = VerileriYukleAsync();
    }

    partial void OnSeciliDurumChanged(EkipmanDurum? value)
    {
        _ = VerileriYukleAsync();
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        AraCommand.NotifyCanExecuteChanged();
        YeniEkleCommand.NotifyCanExecuteChanged();
        DuzenleCommand.NotifyCanExecuteChanged();
        GecmisGosterCommand.NotifyCanExecuteChanged();
        IceAktarCommand.NotifyCanExecuteChanged();
    }

    protected override async Task VerileriYukleAsync()
    {
        await CalistirAsync(async () =>
        {
            var liste = await _api.EkipmanlariGetirAsync(AramaMetni, SeciliDurum);
            Ekipmanlar.Clear();
            foreach (var dto in liste)
            {
                Ekipmanlar.Add(new EkipmanSatiri(
                    dto.Id,
                    dto.LaboratuvarId,
                    dto.Ad,
                    dto.Tur,
                    dto.SeriNo,
                    dto.LaboratuvarAdi,
                    dto.Durum,
                    dto.Aciklama));
            }
        });
    }

    private bool EkipmanSeciliMi() => SeciliEkipman is not null && !Mesgul;
    private bool MesgulDegil() => !Mesgul;

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private Task AraAsync() => VerileriYukleAsync();

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private async Task YeniEkleAsync()
    {
        Gecmis = null;
        await CalistirAsync(async () =>
        {
            var lablar = await LaboratuvarSecenekleriniGetirAsync();
            Form = new EkipmanFormViewModel(_api, lablar, null, FormKapatildi);
        });
    }

    [RelayCommand(CanExecute = nameof(EkipmanSeciliMi))]
    private async Task DuzenleAsync()
    {
        if (SeciliEkipman is null)
        {
            return;
        }

        Gecmis = null;
        var secili = SeciliEkipman;
        await CalistirAsync(async () =>
        {
            var lablar = await LaboratuvarSecenekleriniGetirAsync();
            Form = new EkipmanFormViewModel(_api, lablar, secili, FormKapatildi);
        });
    }

    [RelayCommand(CanExecute = nameof(EkipmanSeciliMi))]
    private void GecmisGoster()
    {
        if (SeciliEkipman is null)
        {
            return;
        }

        Form = null;
        Gecmis = new EkipmanGecmisiViewModel(_api, SeciliEkipman.Id, SeciliEkipman.Ad, () => Gecmis = null);
    }

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private async Task IceAktarAsync()
    {
        var dosyaYolu = _diyalog.DosyaSec("Excel Dosyaları (*.xlsx)|*.xlsx|Tüm Dosyalar (*.*)|*.*");
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            return;
        }

        await CalistirAsync(async () =>
        {
            IceAktarmaHatalari.Clear();
            var satirlar = await _excel.EkipmanExcelOkuAsync(dosyaYolu);
            if (satirlar.Count == 0)
            {
                BilgiMesaji = "Seçilen Excel dosyasında aktarılacak satır bulunamadı.";
                return;
            }

            var sonuc = await _api.EkipmanlariIceAktarAsync(satirlar);
            foreach (var hata in sonuc.Hatalar)
            {
                IceAktarmaHatalari.Add(hata);
            }

            BilgiMesaji = sonuc.Hatalar.Count > 0
                ? $"{sonuc.EklenenSayisi} ekipman eklendi, {sonuc.Hatalar.Count} satır atlandı."
                : $"{sonuc.EklenenSayisi} ekipman eklendi.";

            var liste = await _api.EkipmanlariGetirAsync(AramaMetni, SeciliDurum);
            Ekipmanlar.Clear();
            foreach (var dto in liste)
            {
                Ekipmanlar.Add(new EkipmanSatiri(
                    dto.Id,
                    dto.LaboratuvarId,
                    dto.Ad,
                    dto.Tur,
                    dto.SeriNo,
                    dto.LaboratuvarAdi,
                    dto.Durum,
                    dto.Aciklama));
            }
        }, bilgiyiTemizle: true);
    }

    private async Task<IReadOnlyList<LaboratuvarSecenegi>> LaboratuvarSecenekleriniGetirAsync()
    {
        var lablar = await _api.LaboratuvarlariGetirAsync();
        return lablar.Select(l => new LaboratuvarSecenegi(l.Id, l.Ad, l.Konum)).ToList();
    }

    private void FormKapatildi(bool kaydedildi)
    {
        Form = null;
        if (kaydedildi)
        {
            BilgiMesaji = "Ekipman kaydedildi.";
            _ = VerileriYukleAsync();
        }
    }
}
