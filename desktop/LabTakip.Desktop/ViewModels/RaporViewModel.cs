using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;

namespace LabTakip.Desktop.ViewModels;

public partial class RaporViewModel : SayfaViewModel
{
    private readonly IApiIstemcisi _api;
    private readonly IDiyalogServisi _diyalog;
    private readonly IExcelServisi _excel;

    public ObservableCollection<RaporSatiri> Satirlar { get; } = new();

    [ObservableProperty]
    private DateTime _baslangic = DateTime.Today.AddDays(-30);

    [ObservableProperty]
    private DateTime _bitis = DateTime.Today;

    [ObservableProperty]
    private int _toplamRezervasyon;

    [ObservableProperty]
    private int _toplamAriza;

    public RaporViewModel(
        IApiIstemcisi api,
        IDiyalogServisi diyalog,
        IExcelServisi excel)
    {
        _api = api;
        _diyalog = diyalog;
        _excel = excel;

        Satirlar.CollectionChanged += (_, _) => ExceleAktarCommand.NotifyCanExecuteChanged();
        _ = VerileriYukleAsync();
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        RaporOlusturCommand.NotifyCanExecuteChanged();
        ExceleAktarCommand.NotifyCanExecuteChanged();
    }

    protected override Task VerileriYukleAsync()
    {
        return CalistirAsync(async () =>
        {
            if (Bitis.Date < Baslangic.Date)
            {
                HataMesaji = "Bitiş tarihi başlangıç tarihinden önce olamaz.";
                return;
            }

            var baslangicUtc = TarihDonusturucu.UtcSaateCevir(Baslangic.Date);
            var bitisUtc = TarihDonusturucu.UtcSaateCevir(Bitis.Date.AddDays(1).AddTicks(-1));

            var rapor = await _api.KullanimRaporuGetirAsync(baslangicUtc, bitisUtc);
            Satirlar.Clear();
            foreach (var satir in rapor.Satirlar)
            {
                Satirlar.Add(new RaporSatiri(
                    satir.EkipmanAdi,
                    satir.LaboratuvarAdi,
                    satir.RezervasyonSayisi,
                    satir.ToplamKullanimSaati,
                    satir.ArizaSayisi));
            }

            ToplamRezervasyon = rapor.ToplamRezervasyon;
            ToplamAriza = rapor.ToplamAriza;
        });
    }

    private bool MesgulDegil() => !Mesgul;
    private bool ExceleAktarilabilirMi() => Satirlar.Count > 0 && !Mesgul;

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private Task RaporOlusturAsync() => VerileriYukleAsync();

    [RelayCommand(CanExecute = nameof(ExceleAktarilabilirMi))]
    private async Task ExceleAktarAsync()
    {
        var varsayilanAd = $"LabTakip_Kullanim_Raporu_{Baslangic:yyyyMMdd}_{Bitis:yyyyMMdd}.xlsx";
        var dosyaYolu = _diyalog.KayitYeriSec(
            varsayilanAd,
            "Excel Dosyası (*.xlsx)|*.xlsx");

        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            return;
        }

        await CalistirAsync(async () =>
        {
            await _excel.RaporExceleYazAsync(
                dosyaYolu,
                Baslangic,
                Bitis,
                Satirlar.ToList(),
                ToplamRezervasyon,
                ToplamAriza);

            BilgiMesaji = $"Rapor kaydedildi: {dosyaYolu}";
        }, bilgiyiTemizle: true);
    }
}
