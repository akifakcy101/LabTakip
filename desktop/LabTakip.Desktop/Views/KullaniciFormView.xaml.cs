using System.Windows.Controls;

namespace LabTakip.Desktop.Views;

/// <summary>
/// Is mantigi yok. Panel acilinca imleci ilk alana koyar.
/// </summary>
public partial class KullaniciFormView : UserControl
{
    public KullaniciFormView()
    {
        InitializeComponent();
        Loaded += (_, _) => AdSoyadKutusu.Focus();
    }
}
