using Core.Domain.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ProductFeature.Presentation.Screen;

/// <summary>
/// Interaction logic for ProductsFragment.xaml
/// </summary>
public partial class ProductsFragment : UserControl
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
        typeof(ProductsFragment),
        new PropertyMetadata(ProductState.Empty)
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
            typeof(ProductsFragment),
            new PropertyMetadata(null)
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
            typeof(ProductsFragment)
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
            typeof(ProductsFragment)
        );

    public event EventHandler<long>? LearnMoreClick;

    public ProductsFragment()
    {
        InitializeComponent();
    }

    private void OnLearMoreClick(object sender, long productId)
    {
        LearnMoreClick?.Invoke(this, productId);
    }
}
