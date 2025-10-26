using Features.PreviewHost.Common;
using System.Windows;

namespace Features.PreviewHost.Preview.AuthenticationFeaturePreview;

/// <summary>
/// Interaction logic for UserMenuPreview.xaml
/// </summary>
public partial class UserMenuPreview : Window
{
    public UserMenuPreview()
    {
        InitializeComponent();
        DataContext = new PreviewViewModel();
    }
}
