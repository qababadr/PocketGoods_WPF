using CoreUI.PreviewHost.Common;
using System.Windows;

namespace CoreUI.PreviewHost.Preview;

/// <summary>
/// Interaction logic for PaginationPreview.xaml
/// </summary>
public partial class PaginationPreview : Window
{
    public PaginationPreview()
    {
        InitializeComponent();
        DataContext = new CoreUIPreviewViewModel();
    }
}
