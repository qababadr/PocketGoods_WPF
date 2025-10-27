using Core.Domain.Model;
using CoreUI.Util;
using System.Windows;
using System.Windows.Controls;

namespace WishlistFeature.Presentation.Screen;

/// <summary>
/// Interaction logic for WishlistManagerScreen.xaml
/// </summary>
public partial class WishlistManagerScreen : Page
{
    public WishlistManagerState State
    {
        get { return (WishlistManagerState)GetValue(StateProperty); }
        set { SetValue(StateProperty, value); }
    }

    // Using a DependencyProperty as the backing store for State.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        "State",
        typeof(WishlistManagerState),
        typeof(WishlistManagerScreen),
        new PropertyMetadata(WishlistManagerState.Empty)
    );

    public event EventHandler<string>? BreadcrumbItemClickTriggered;

    public event EventHandler<WishlistItem>? DeleteClick;

    public event EventHandler<NavigationData<long>>? ProductClick;

    public WishlistManagerScreen()
    {
        InitializeComponent();
    }

    private void OnBreadcrumbItemClick(object sender, RoutedEventArgs e, string itemName)
    {
        BreadcrumbItemClickTriggered?.Invoke(this, "Home");
    }

    private void OnDeleteItemClick(object sender, WishlistItem wishlistItem)
    {
        DeleteClick?.Invoke(this, wishlistItem);
    }

    private void OnProductClick(object sender, long productId)
    {
        ProductClick?.Invoke(this,
            new NavigationData<long>(productId, NavigationService)
        );
    }
}
