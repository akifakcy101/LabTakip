using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using LabTakip.Desktop.Models;

namespace LabTakip.Desktop.ViewModels;

public abstract partial class FormViewModel : ObservableValidator
{
    [ObservableProperty]
    private bool _mesgul;

    [ObservableProperty]
    private string? _hataMesaji;

    protected virtual void MesgulDegisti(bool mesgul)
    {
    }

    partial void OnMesgulChanged(bool value)
    {
        MesgulDegisti(value);
    }

    protected async Task KaydetGuvenliAsync(Func<Task> islem)
    {
        if (Mesgul)
        {
            return;
        }

        HataMesaji = null;
        ValidateAllProperties();
        if (HasErrors)
        {
            HataMesaji = "Lütfen zorunlu alanları geçerli şekilde doldurun.";
            return;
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
            HataMesaji = $"Kayıt sırasında bir hata oluştu: {ex.Message}";
        }
        finally
        {
            Mesgul = false;
        }
    }
}
