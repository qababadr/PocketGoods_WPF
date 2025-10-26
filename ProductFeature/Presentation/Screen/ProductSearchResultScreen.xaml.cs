using Core.Domain.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ProductFeature.Presentation.Screen;

/// <summary>
/// Interaction logic for ProductSearchResultScreen.xaml
/// </summary>
public partial class ProductSearchResultScreen : Page
{
    public ProductState State
    {
        get { return (ProductState)GetValue(StateProperty); }
        set { SetValue(StateProperty, value); }
    }

    // Using a DependencyProperty as the backing store for State.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        "State",
        typeof(ProductState),
        typeof(ProductSearchResultScreen),
        new PropertyMetadata(ProductState.Empty)
    );

    public User? AuthenticatedUser
    {
        get { return (User?)GetValue(AuthenticatedUserProperty); }
        set { SetValue(AuthenticatedUserProperty, value); }
    }

    // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AuthenticatedUserProperty =
        DependencyProperty.Register(
            "AuthenticatedUser",
            typeof(User),
            typeof(ProductSearchResultScreen),
            null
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
            typeof(ProductSearchResultScreen)
        );

    public ICommand PaginationTriggerCommand
    {
        get { return (ICommand)GetValue(PaginationTriggerCommandProperty); }
        set { SetValue(PaginationTriggerCommandProperty, value); }
    }
    public static readonly DependencyProperty PaginationTriggerCommandProperty =
        DependencyProperty.Register(
            "PaginationTriggerCommand",
            typeof(ICommand),
            typeof(ProductSearchResultScreen)
        );

    public event EventHandler<long>? LearnMoreClick;
    public event EventHandler<string>? Mounted;
    public event EventHandler<string>? BreadcrumbItemClickTriggered;

    public ProductSearchResultScreen(string searchQuery)
    {
        InitializeComponent();
        Loaded += (s, e) => OnLoaded(searchQuery);
    }

    private void OnLearMoreClick(object sender, long productId)
    {
        LearnMoreClick?.Invoke(this, productId);
    }

    private void OnLoaded(string searchQuery)
    {
        Mounted?.Invoke(this, searchQuery);
    }

    private void OnBreadcrumbItemClick(object sender, RoutedEventArgs e, string itemName)
    {
        BreadcrumbItemClickTriggered?.Invoke(this, "Home");
    }
}
