using System.Windows;
using System.Windows.Controls;

namespace LabTakip.Desktop.Views;

/// <summary>
/// Is mantigi yok. Panel acilinca imleci ilk alana koyar.
/// </summary>
public partial class EkipmanFormView : UserControl
{
    public EkipmanFormView()
    {
        InitializeComponent();
        Loaded += (_, _) => AdKutusu.Focus();
    }
}
