using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;

namespace LabTakip.Desktop.ViewModels;

public abstract partial class SayfaViewModel : ObservableObject
{
    private (Func<Task> Islem, bool BilgiyiTemizle)? _bekleyenIslem;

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
            // Mesgulken gelen yeni yukleme istegi atlanmaz; en son gelen saklanir.
            _bekleyenIslem = (islem, bilgiyiTemizle);
            return;
        }

        var mevcut = (Islem: islem, BilgiyiTemizle: bilgiyiTemizle);

        while (true)
        {
            HataMesaji = null;
            if (mevcut.BilgiyiTemizle)
            {
                BilgiMesaji = null;
            }

            var oturumDustu = false;
            Mesgul = true;
            try
            {
                await mevcut.Islem();
            }
            catch (ApiHatasiException ex) when (ex.DurumKodu == 401)
            {
                oturumDustu = true;
                _bekleyenIslem = null;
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

            if (oturumDustu || _bekleyenIslem is null)
            {
                break;
            }

            mevcut = _bekleyenIslem.Value;
            _bekleyenIslem = null;
        }
    }
}
