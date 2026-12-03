using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.ViewModels;

public partial class GirisViewModel : ObservableObject
{
    private readonly IApiIstemcisi _api;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GirisCommand))]
    private string _eposta = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GirisCommand))]
    private string _parola = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GirisCommand))]
    private bool _mesgul;

    [ObservableProperty]
    private string? _hataMesaji;

    public event Action<GirisCevabi>? GirisBasarili;

    public GirisViewModel(IApiIstemcisi api)
    {
        _api = api;
    }

    private bool GirisYapabilir() =>
        !Mesgul
        && !string.IsNullOrWhiteSpace(Eposta)
        && !string.IsNullOrWhiteSpace(Parola);

    [RelayCommand(CanExecute = nameof(GirisYapabilir))]
    private async Task GirisAsync()
    {
        HataMesaji = null;
        Mesgul = true;

        try
        {
            var yanit = await _api.GirisYapAsync(Eposta, Parola);
            if (!YetkiliRolMu(yanit.Kullanici.Rol))
            {
                _api.CikisYap();
                HataMesaji = "Bu uygulamayı kullanma yetkiniz yok.";
                return;
            }

            Parola = string.Empty;
            GirisBasarili?.Invoke(yanit);
        }
        catch (ApiHatasiException ex) when (ex.DurumKodu == 401)
        {
            HataMesaji = "E-posta veya parola hatalı.";
        }
        catch (ApiHatasiException ex)
        {
            HataMesaji = ex.KullaniciMesaji;
        }
        catch (HttpRequestException)
        {
            HataMesaji = "Sunucuya bağlanılamadı.";
        }
        catch (Exception ex)
        {
            HataMesaji = $"Giriş sırasında hata oluştu: {ex.Message}";
        }
        finally
        {
            Mesgul = false;
        }
    }

    private static bool YetkiliRolMu(Rol rol) =>
        rol is Rol.LabSorumlusu or Rol.TeknikServis or Rol.SistemYoneticisi;
}
