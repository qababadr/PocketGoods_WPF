using AuthenticationFeature.Presentation.Component.Auth.Toolbar;
using Core.Domain.Model;
using CoreUI.Util;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Navigation;

namespace PocketGoods.Main;

/// <summary>
/// Interaction logic for Layout.xaml
/// </summary>
public partial class Layout : UserControl
{
    public NavigationService? NavigationService { get; private set; }

    public Toolbar? Toolbar { get; private set; }

    public event EventHandler? SearchClear;
    public event EventHandler<NavigationData<string>>? SearchClick;
    public event EventHandler? LogoClick;
    public event EventHandler<NavigationData<ProductPreview>>? SuggestedProductSelected;
    public event EventHandler? LayoutMounted;
    public event EventHandler? WishlistManagerClick;

    public Layout()
    {
        InitializeComponent();
        Loaded += OnLayoutLoaded;
    }
    public void CloseAuthWindow()
    {
        HeaderSection.CloseAuthWindow();
    }

    private void OnLayoutLoaded(object sender, RoutedEventArgs e)
    {
        NavigationService = MainFrame.NavigationService;
        LayoutMounted?.Invoke(this, e);
    }

    private void OnNavigating(object sender, NavigatingCancelEventArgs e)
    {
        var thicknessAnimation = new ThicknessAnimation
        {
            To = new Thickness(0, 0, 0, 0),
            Duration = TimeSpan.FromSeconds(0.3),
            DecelerationRatio = 0.7,
            EasingFunction = new CubicEase() { EasingMode = EasingMode.EaseIn },
        };

        var opacityAnimation = new DoubleAnimation
        {
            Duration = TimeSpan.FromSeconds(0.3),
            To = 1,
            EasingFunction = new CubicEase() { EasingMode = EasingMode.EaseIn },
        };

        if (e.NavigationMode == NavigationMode.New)
        {
            opacityAnimation.From = 0;
            thicknessAnimation.From = new Thickness(500, 0, 0, 0);
        }
        else if (e.NavigationMode == NavigationMode.Back)
        {
            opacityAnimation.From = 0;
            thicknessAnimation.From = new Thickness(0, 0, 500, 0);
        }

        var storyboard = new Storyboard();
        storyboard.Children.Add(opacityAnimation);
        storyboard.Children.Add(thicknessAnimation);

        ((Page)e.Content).BeginAnimation(OpacityProperty, opacityAnimation);
        ((Page)e.Content).BeginAnimation(MarginProperty, thicknessAnimation);
    }

    private void OnHeaderSectionLoaded(object sender, RoutedEventArgs e)
    {
        Toolbar = HeaderSection.Toolbar;
    }

    private void OnSearchClear(object sender, EventArgs e)
    {
        SearchClear?.Invoke(this, e);
    }

    private void OnSearch(object sender, string query)
    {
        SearchClick?.Invoke(this, new NavigationData<string>(query, MainFrame.NavigationService));
    }

    private void OnSuggestedProductSelected(object sender, ProductPreview productPreview)
    {
        SuggestedProductSelected?.Invoke(
            this,
            new NavigationData<ProductPreview>(productPreview, MainFrame.NavigationService)
        );
    }

    private void OnLogoClick(object sender, EventArgs e)
    {
        LogoClick?.Invoke(this, e);
    }

    private void OnWishlistManagerClick(object sender, EventArgs e)
    {
        WishlistManagerClick?.Invoke(this, e);
    }
}
