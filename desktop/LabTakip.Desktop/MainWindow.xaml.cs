using System.ComponentModel;
using System.Windows;
using LabTakip.Desktop.ViewModels;

namespace LabTakip.Desktop;

/// <summary>
/// Is mantigi yok. Yalnizca her yeni oturumda sol menudeki secimi
/// "Ekipmanlar"a geri alir (giris sonrasi ilk acilan sayfa odur).
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += (_, e) =>
        {
            if (e.OldValue is INotifyPropertyChanged eski)
            {
                eski.PropertyChanged -= ViewModel_PropertyChanged;
            }

            if (e.NewValue is INotifyPropertyChanged yeni)
            {
                yeni.PropertyChanged += ViewModel_PropertyChanged;
            }
        };
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.OturumAcik)
            && sender is MainViewModel { OturumAcik: true })
        {
            EkipmanlarMenusu.IsChecked = true;
        }
    }
}
