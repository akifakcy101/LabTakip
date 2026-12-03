using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using LabTakip.Desktop.ViewModels;

namespace LabTakip.Desktop.Views;

/// <summary>
/// Burada is mantigi yok. Yalnizca PasswordBox ile ViewModel arasinda
/// parola tasinir (PasswordBox guvenlik nedeniyle binding desteklemez)
/// ve ekran acilinca imlec e-posta kutusuna konur.
/// </summary>
public partial class GirisView : UserControl
{
    private GirisViewModel? _viewModel;

    public GirisView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => ViewModeliBagla();
        IsVisibleChanged += (_, _) => ImleciYerlestir();
    }

    private void ViewModeliBagla()
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
        }

        _viewModel = DataContext as GirisViewModel;

        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
        }
    }

    // Kullanici yazdikca parolayi ViewModel'e aktar.
    private void ParolaKutusu_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_viewModel is not null)
        {
            _viewModel.Parola = ParolaKutusu.Password;
        }
    }

    // ViewModel parolayi temizlerse (giris veya cikis sonrasi) kutuyu da temizle.
    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(GirisViewModel.Parola)
            && _viewModel is not null
            && string.IsNullOrEmpty(_viewModel.Parola)
            && ParolaKutusu.Password.Length > 0)
        {
            ParolaKutusu.Password = string.Empty;
        }
    }

    private void ImleciYerlestir()
    {
        if (!IsVisible)
        {
            return;
        }

        Dispatcher.InvokeAsync(() =>
        {
            if (string.IsNullOrEmpty(EpostaKutusu.Text))
            {
                EpostaKutusu.Focus();
            }
            else
            {
                ParolaKutusu.Focus();
            }
        });
    }
}
