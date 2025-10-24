using System.Windows.Controls;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for Page404.xaml
/// </summary>
public partial class Page404 : Page
{
    public event EventHandler? OnReturnHomeClick;
    public Page404()
    {
        InitializeComponent();
    }

    private void ReturnHomeClick(object sender, System.Windows.RoutedEventArgs e)
    {
        OnReturnHomeClick?.Invoke(this, e);
    }
}
