// Ignore Spelling: Snackbar

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CoreUI.Component.Snackbar;

/// <summary>
/// Interaction logic for SnackbarContent.xaml
/// </summary>
public partial class SnackbarContent : UserControl
{
    public SnackbarState State
    {
        get { return (SnackbarState)GetValue(StateProperty); }
        set { SetValue(StateProperty, value); }
    }

    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        "State",
        typeof(SnackbarState),
        typeof(SnackbarContent),
        new PropertyMetadata(SnackbarState.Empty)
    );

    public string AID
    {
        get { return (string)GetValue(AIDProperty); }
        set { SetValue(AIDProperty, value); }
    }

    // Using a DependencyProperty as the backing store for AID.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AIDProperty = DependencyProperty.Register(
        "AID",
        typeof(string),
        typeof(SnackbarContent),
        new PropertyMetadata("TextField")
    );

    public ICommand CloseCommand
    {
        get { return (ICommand)GetValue(CloseCommandProperty); }
        set { SetValue(CloseCommandProperty, value); }
    }
    public static readonly DependencyProperty CloseCommandProperty = DependencyProperty.Register(
        "CloseCommand",
        typeof(ICommand),
        typeof(SnackbarContent)
    );

    public SnackbarContent()
    {
        InitializeComponent();
    }
}
