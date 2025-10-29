using System.Windows;

namespace PocketGoods.SplashScreen;

/// <summary>
/// Interaction logic for SplashScreenWindow.xaml
/// </summary>
public partial class SplashScreenWindow : Window
{
    public string TextLoader
    {
        get { return (string)GetValue(TextLoaderProperty); }
        set { SetValue(TextLoaderProperty, value); }
    }
    public static readonly DependencyProperty TextLoaderProperty = DependencyProperty.Register(
        "TextLoader",
        typeof(string),
        typeof(SplashScreenWindow),
        new PropertyMetadata("Loading...")
    );
    public SplashScreenWindow()
    {
        InitializeComponent();
    }
}
