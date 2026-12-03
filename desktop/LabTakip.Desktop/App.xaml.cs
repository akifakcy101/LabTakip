using System.Net.Http;
using System.Windows;
using LabTakip.Desktop.Services;
using LabTakip.Desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LabTakip.Desktop;

public partial class App : Application
{
    private const string ApiTabanAdresi = "http://localhost:5050";

    private ServiceProvider? _servisSaglayici;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var servisler = new ServiceCollection();

        servisler.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(ApiTabanAdresi),
            Timeout = TimeSpan.FromSeconds(30)
        });

        // Gercek sunucuya geciste yalnizca asagidaki iki satirdan birini acip digerini kapatin.
        servisler.AddSingleton<IApiIstemcisi, SahteApiIstemcisi>();
        // servisler.AddSingleton<IApiIstemcisi, ApiIstemcisi>();

        servisler.AddSingleton<IDiyalogServisi, WpfDiyalogServisi>();
        servisler.AddSingleton<IExcelServisi, ExcelServisi>();

        servisler.AddSingleton<GirisViewModel>();
        servisler.AddSingleton<MainViewModel>();

        servisler.AddTransient<EkipmanListesiViewModel>();
        servisler.AddTransient<RezervasyonTakvimiViewModel>();
        servisler.AddTransient<ArizaListesiViewModel>();
        servisler.AddTransient<BakimListesiViewModel>();
        servisler.AddTransient<RaporViewModel>();
        servisler.AddTransient<KullaniciYonetimiViewModel>();

        _servisSaglayici = servisler.BuildServiceProvider();

        var anaPencere = new MainWindow
        {
            DataContext = _servisSaglayici.GetRequiredService<MainViewModel>()
        };

        MainWindow = anaPencere;
        anaPencere.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _servisSaglayici?.Dispose();
        base.OnExit(e);
    }
}
