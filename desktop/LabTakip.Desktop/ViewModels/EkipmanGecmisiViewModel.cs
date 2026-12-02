using System.Collections.ObjectModel;
using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;

namespace LabTakip.Desktop.ViewModels;

public partial class EkipmanGecmisiViewModel : ObservableObject
{
    private readonly IApiIstemcisi _api;
    private readonly int _ekipmanId;
    private readonly Action _kapatildi;

    public string EkipmanAdi { get; }
    public ObservableCollection<GecmisSatiri> Kayitlar { get; } = new();

    [ObservableProperty]
    private bool _mesgul;

    [ObservableProperty]
    private string? _hataMesaji;

    public EkipmanGecmisiViewModel(
        IApiIstemcisi api,
        int ekipmanId,
        string ekipmanAdi,
        Action kapatildi)
    {
        _api = api;
        _ekipmanId = ekipmanId;
        EkipmanAdi = ekipmanAdi;
        _kapatildi = kapatildi;

        _ = YukleAsync();
    }

    private async Task YukleAsync()
    {
        HataMesaji = null;
        Mesgul = true;

        try
        {
            var gecmis = await _api.EkipmanGecmisiGetirAsync(_ekipmanId);
            Kayitlar.Clear();
            foreach (var kayit in gecmis.OrderByDescending(g => g.TarihUtc))
            {
                Kayitlar.Add(new GecmisSatiri(
                    TarihDonusturucu.YerelSaateCevir(kayit.TarihUtc),
                    kayit.Tur,
                    kayit.Aciklama,
                    kayit.Durum));
            }
        }
        catch (ApiHatasiException ex) when (ex.DurumKodu == 401)
        {
        }
        catch (ApiHatasiException ex)
        {
            HataMesaji = ex.KullaniciMesaji;
        }
        catch (HttpRequestException)
        {
            HataMesaji = "Sunucuya bağlanılamadı.";
        }
        finally
        {
            Mesgul = false;
        }
    }

    [RelayCommand]
    private void Kapat() => _kapatildi();
}
