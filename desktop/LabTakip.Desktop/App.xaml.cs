using System.Windows;
using LabTakip.Desktop.Services;
using LabTakip.Desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LabTakip.Desktop;

public partial class App : Application
{
    private ServiceProvider? _servisSaglayici;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var servisler = new ServiceCollection();

        // Gercek sunucuya geciste yalnizca asagidaki satir ApiIstemcisi ile degistirilir.
        servisler.AddSingleton<IApiIstemcisi, SahteApiIstemcisi>();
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
