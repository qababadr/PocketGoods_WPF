using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WishlistFeature.Presentation.Component;

/// <summary>
/// Interaction logic for DeleteWishlistItemDialogContent.xaml
/// </summary>
public partial class DeleteWishlistItemDialogContent : UserControl
{
    public string ProductTitle
    {
        get { return (string)GetValue(ProductTitleProperty); }
        set { SetValue(ProductTitleProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ProductTitle.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ProductTitleProperty = DependencyProperty.Register(
        "ProductTitle",
        typeof(string),
        typeof(DeleteWishlistItemDialogContent),
        new PropertyMetadata(string.Empty)
    );

    public ICommand DeleteCommand
    {
        get { return (ICommand)GetValue(DeleteCommandProperty); }
        set { SetValue(DeleteCommandProperty, value); }
    }

    // Using a DependencyProperty as the backing store for DeleteCommand.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty DeleteCommandProperty = DependencyProperty.Register(
        "DeleteCommand",
        typeof(ICommand),
        typeof(DeleteWishlistItemDialogContent)
    );

    public object DeleteCommandParameter
    {
        get { return (object)GetValue(DeleteCommandParameterProperty); }
        set { SetValue(DeleteCommandParameterProperty, value); }
    }

    // Using a DependencyProperty as the backing store for DeleteCommandParameter.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty DeleteCommandParameterProperty =
        DependencyProperty.Register(
            "DeleteCommandParameter",
            typeof(object),
            typeof(DeleteWishlistItemDialogContent),
            new PropertyMetadata(null)
        );

    public event EventHandler? CloseDialogClick;

    public DeleteWishlistItemDialogContent()
    {
        InitializeComponent();
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        CloseDialogClick?.Invoke(this, e);
    }
}
