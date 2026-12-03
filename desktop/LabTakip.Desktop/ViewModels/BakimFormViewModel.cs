using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.ViewModels;

public partial class BakimFormViewModel : FormViewModel
{
    private readonly IApiIstemcisi _api;
    private readonly Action<bool> _kapatildi;

    public IReadOnlyList<EkipmanSatiri> Ekipmanlar { get; }
    public IReadOnlyList<KullaniciSecenegi> Teknisyenler { get; }
    public int? IlgiliArizaId { get; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Ekipman seçimi zorunludur.")]
    private EkipmanSatiri? _seciliEkipman;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Teknisyen seçimi zorunludur.")]
    private KullaniciSecenegi? _seciliTeknisyen;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Planlanan tarih zorunludur.")]
    [CustomValidation(typeof(BakimFormViewModel), nameof(PlanlananTarihDogrula))]
    private DateTime? _planlananTarih;

    [ObservableProperty]
    private string? _not;

    public BakimFormViewModel(
        IApiIstemcisi api,
        IReadOnlyList<EkipmanSatiri> ekipmanlar,
        IReadOnlyList<KullaniciSecenegi> teknisyenler,
        int? varsayilanEkipmanId,
        int? ilgiliArizaId,
        Action<bool> kapatildi)
    {
        _api = api;
        Ekipmanlar = ekipmanlar;
        Teknisyenler = teknisyenler;
        IlgiliArizaId = ilgiliArizaId;
        _kapatildi = kapatildi;

        SeciliEkipman = varsayilanEkipmanId.HasValue
            ? ekipmanlar.FirstOrDefault(e => e.Id == varsayilanEkipmanId.Value)
            : ekipmanlar.FirstOrDefault();
        SeciliTeknisyen = teknisyenler.FirstOrDefault();
        PlanlananTarih = DateTime.Today;
    }

    public static ValidationResult? PlanlananTarihDogrula(DateTime? tarih, ValidationContext _)
    {
        if (tarih.HasValue && tarih.Value.Date < DateTime.Today)
        {
            return new ValidationResult("Planlanan tarih bugünden önce olamaz.");
        }

        return ValidationResult.Success;
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        KaydetCommand.NotifyCanExecuteChanged();
        IptalCommand.NotifyCanExecuteChanged();
    }

    private bool MesgulDegil() => !Mesgul;

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private Task KaydetAsync() => KaydetGuvenliAsync(async () =>
    {
        var tarihUtc = TarihDonusturucu.UtcSaateCevir(PlanlananTarih!.Value);
        await _api.BakimOlusturAsync(new BakimOlusturIstegi
        {
            EkipmanId = SeciliEkipman!.Id,
            ArizaKaydiId = IlgiliArizaId,
            YapanId = SeciliTeknisyen!.Id,
            PlanlananTarih = tarihUtc,
            Not = Not
        });

        _kapatildi(true);
    });

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private void Iptal() => _kapatildi(false);
}
