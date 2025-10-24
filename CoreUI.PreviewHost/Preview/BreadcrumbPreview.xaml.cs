using CoreUI.PreviewHost.Common;
using System.Windows;

namespace CoreUI.PreviewHost.Preview;

/// <summary>
/// Interaction logic for BreadcrumbPreview.xaml
/// </summary>
public partial class BreadcrumbPreview : Window
{
    public BreadcrumbPreview()
    {
        InitializeComponent();
        DataContext = new CoreUIPreviewViewModel();
    }
}
