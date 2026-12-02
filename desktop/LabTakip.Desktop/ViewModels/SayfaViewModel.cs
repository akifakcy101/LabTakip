using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;

namespace LabTakip.Desktop.ViewModels;

public abstract partial class SayfaViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _mesgul;

    [ObservableProperty]
    private string? _hataMesaji;

    [ObservableProperty]
    private string? _bilgiMesaji;

    [RelayCommand(CanExecute = nameof(Yenilenebilir))]
    private Task YenileAsync() => VerileriYukleAsync();

    private bool Yenilenebilir() => !Mesgul;

    protected abstract Task VerileriYukleAsync();

    protected virtual void MesgulDegisti(bool mesgul)
    {
    }

    partial void OnMesgulChanged(bool value)
    {
        YenileCommand.NotifyCanExecuteChanged();
        MesgulDegisti(value);
    }

    protected async Task CalistirAsync(Func<Task> islem, bool bilgiyiTemizle = false)
    {
        if (Mesgul)
        {
            return;
        }

        HataMesaji = null;
        if (bilgiyiTemizle)
        {
            BilgiMesaji = null;
        }

        Mesgul = true;
        try
        {
            await islem();
        }
        catch (ApiHatasiException ex) when (ex.DurumKodu == 401)
        {
            // 401 durumunda OturumSonlandi olayi ana pencereyi giris ekranina dondurur.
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
            HataMesaji = $"Beklenmeyen bir hata oluştu: {ex.Message}";
        }
        finally
        {
            Mesgul = false;
        }
    }
}
