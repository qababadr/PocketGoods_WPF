using Core.Domain.Model;
using System.Windows;
using System.Windows.Controls;

namespace WishlistFeature.Presentation.Component;

/// <summary>
/// Interaction logic for WishlistItemView.xaml
/// </summary>
public partial class WishlistItemView : UserControl
{
    public string DeleteButtonAID
    {
        get { return (string)GetValue(DeleteButtonAIDProperty); }
        set { SetValue(DeleteButtonAIDProperty, value); }
    }

    // Using a DependencyProperty as the backing store for DeleteButtonAID.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty DeleteButtonAIDProperty = DependencyProperty.Register(
        "DeleteButtonAID",
        typeof(string),
        typeof(WishlistItemView),
        new PropertyMetadata("DeleteButtonAID")
    );

    public WishlistItem WishlistItem
    {
        get => (WishlistItem)GetValue(WishlistItemProperty);
        set => SetValue(WishlistItemProperty, value);
    }

    public static readonly DependencyProperty WishlistItemProperty = DependencyProperty.Register(
        nameof(WishlistItem),
        typeof(WishlistItem),
        typeof(WishlistItemView),
        new PropertyMetadata(null)
    );

    public event EventHandler<long>? ProductClick;
    public event EventHandler<WishlistItem>? DeleteClick;

    public WishlistItemView()
    {
        InitializeComponent();
    }

    private void OnProductClick(object sender, RoutedEventArgs e)
    {
        ProductClick?.Invoke(this, WishlistItem.ProductId);
    }

    private void OnDeleteItemClick(object sender, RoutedEventArgs e)
    {
        DeleteClick?.Invoke(this, WishlistItem);
    }
}
