using CoreUI.PreviewHost.Common;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace CoreUI.PreviewHost.Preview;

/// <summary>
/// Interaction logic for HeaderPreview.xaml
/// </summary>
public partial class HeaderPreview : Window
{
    private double? _originalWidth;

    public HeaderPreview()
    {
        InitializeComponent();
        DataContext = new CoreUIPreviewViewModel();
    }

    private void Header_LogoClick(object sender, MouseButtonEventArgs e)
    {
        MessageBox.Show(
            "Logo clicked!",
            "Header Preview",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }

    private void SVGImage_MouseDown(object sender, MouseButtonEventArgs e)
    {
        MessageBox.Show(
            "SVG Image clicked! performing search now...!",
            "Header Preview",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }

    private void TextField_HasFocusChanged(object sender, bool hasFocus)
    {
        if (sender is FrameworkElement element)
        {
            _originalWidth = double.IsNaN(element.Width)
                || element.Width == 0
                ? element.ActualWidth
                : element.Width;

            double targetWidth = hasFocus
                ? _originalWidth.Value + 150 : _originalWidth.Value;

            var animation = new DoubleAnimation
            {
                To = targetWidth,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            element.BeginAnimation(FrameworkElement.WidthProperty, animation);
        }
    }
}
