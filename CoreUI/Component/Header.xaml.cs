using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for Header.xaml
/// </summary>
public partial class Header : UserControl
{

    public object Toolbar
    {
        get { return (object)GetValue(ToolbarProperty); }
        set { SetValue(ToolbarProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Toolbar.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ToolbarProperty =
        DependencyProperty.Register("Toolbar", typeof(object), typeof(Header));


    public object SearchInput
    {
        get { return (object)GetValue(SearchInputProperty); }
        set { SetValue(SearchInputProperty, value); }
    }

    // Using a DependencyProperty as the backing store for SearchInput.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty SearchInputProperty = DependencyProperty.Register(
        "SearchInput",
        typeof(object),
        typeof(Header)
    );

    public event MouseButtonEventHandler? LogoClick;

    public Header()
    {
        InitializeComponent();
    }

    private void OnLogoClick(object sender, MouseButtonEventArgs e)
    {
        LogoClick?.Invoke(this, e);
    }
}
