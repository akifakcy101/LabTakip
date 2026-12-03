using System.Windows.Controls;

namespace LabTakip.Desktop.Views;

/// <summary>
/// Is mantigi yok. Panel acilinca odagi kendine alir ki Esc ile kapanabilsin.
/// </summary>
public partial class BakimFormView : UserControl
{
    public BakimFormView()
    {
        InitializeComponent();
        Loaded += (_, _) => Focus();
    }
}
