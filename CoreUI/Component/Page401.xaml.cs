using System.Windows;
using System.Windows.Controls;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for Page401.xaml
/// </summary>
public partial class Page401 : Page
{
    public event EventHandler? OnReturnHomeClick;
    public Page401()
    {
        InitializeComponent();
    }

    private void ReturnHomeClick(object sender, RoutedEventArgs e)
    {
        OnReturnHomeClick?.Invoke(this, e);
    }
}
