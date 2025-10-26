using Core.Domain.Model;
using CoreUI.Util;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ProductFeature.Presentation.Screen;

/// <summary>
/// Interaction logic for ProductDetailScreen.xaml
/// </summary>
public partial class ProductDetailScreen : Page
{
    public ProductState State
    {
        get { return (ProductState)GetValue(StateProperty); }
        set { SetValue(StateProperty, value); }
    }

    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        "State",
        typeof(ProductState),
        typeof(ProductDetailScreen),
        new PropertyMetadata(ProductState.Empty)
    );

    public ICommand ToggleWishlistCommand
    {
        get { return (ICommand)GetValue(ToggleWishlistCommandProperty); }
        set { SetValue(ToggleWishlistCommandProperty, value); }
    }

    public static readonly DependencyProperty ToggleWishlistCommandProperty =
        DependencyProperty.Register(
            "ToggleWishlistCommand",
            typeof(ICommand),
            typeof(ProductDetailScreen)
        );

    public object ToggleWishlistCommandParameter
    {
        get { return (object)GetValue(ToggleWishlistCommandParameterProperty); }
        set { SetValue(ToggleWishlistCommandParameterProperty, value); }
    }

    public static readonly DependencyProperty ToggleWishlistCommandParameterProperty =
        DependencyProperty.Register(
            "ToggleWishlistCommandParameter",
            typeof(object),
            typeof(ProductDetailScreen),
            new PropertyMetadata(null)
        );

    public User? AuthenticatedUser
    {
        get { return (User?)GetValue(AuthenticatedUserProperty); }
        set { SetValue(AuthenticatedUserProperty, value); }
    }

    // Using a DependencyProperty as the backing store for AuthenticatedUser.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AuthenticatedUserProperty =
        DependencyProperty.Register(
            "AuthenticatedUser",
            typeof(User),
            typeof(ProductDetailScreen),
            new PropertyMetadata(null)
        );

    public event EventHandler<long>? Mounted;

    public event EventHandler<NavigationData<string>>? BreadcrumbItemClickTriggered;



    public long ProductId
    {
        get { return (long)GetValue(ProductIdProperty); }
        set { SetValue(ProductIdProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ProductId.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ProductIdProperty =
        DependencyProperty.Register("ProductId", typeof(long), typeof(ProductDetailScreen), new PropertyMetadata(0L));



    public ProductDetailScreen(long productId)
    {
        InitializeComponent();
        Loaded += (s, e) => OnLoaded(productId);
    }

    private void OnLoaded(long productId)
    {
        ProductId = productId;
        Mounted?.Invoke(this, productId);
    }

    private void OnBreadcrumbItemClick(object sender, RoutedEventArgs e, string itemName)
    {
        BreadcrumbItemClickTriggered?.Invoke(
            this,
            new NavigationData<string>("Home", NavigationService)
        );
    }
}
