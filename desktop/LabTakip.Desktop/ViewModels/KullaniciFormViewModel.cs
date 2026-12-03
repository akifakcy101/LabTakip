using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.ViewModels;

public partial class KullaniciFormViewModel : FormViewModel
{
    private readonly IApiIstemcisi _api;
    private readonly Action<bool> _kapatildi;

    public IReadOnlyList<Rol> Roller { get; } = Enum.GetValues<Rol>();

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    private string _adSoyad = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(KullaniciFormViewModel), nameof(OkulNoDogrula))]
    private string? _okulNo;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    private string _eposta = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Geçici parola zorunludur.")]
    [MinLength(8, ErrorMessage = "Geçici parola en az 8 karakter olmalıdır.")]
    private string _geciciParola = string.Empty;

    [ObservableProperty]
    private Rol _rol = Rol.Ogrenci;

    public KullaniciFormViewModel(IApiIstemcisi api, Action<bool> kapatildi)
    {
        _api = api;
        _kapatildi = kapatildi;
    }

    partial void OnRolChanged(Rol value)
    {
        ValidateProperty(OkulNo, nameof(OkulNo));
    }

    public static ValidationResult? OkulNoDogrula(string? okulNo, ValidationContext context)
    {
        if (context.ObjectInstance is KullaniciFormViewModel vm
            && vm.Rol == Rol.Ogrenci
            && string.IsNullOrWhiteSpace(okulNo))
        {
            return new ValidationResult("Öğrenci rolü için okul numarası zorunludur.");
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
        await _api.KullaniciOlusturAsync(new KullaniciOlusturIstegi
        {
            AdSoyad = AdSoyad,
            OkulNo = OkulNo,
            Eposta = Eposta,
            GeciciParola = GeciciParola,
            Rol = Rol
        });

        _kapatildi(true);
    });

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private void Iptal() => _kapatildi(false);
}
