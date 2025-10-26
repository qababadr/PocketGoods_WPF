using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AuthenticationFeature.Presentation.Component.Auth.Login;

/// <summary>
/// Interaction logic for LoginForm.xaml
/// </summary>
public partial class LoginForm : UserControl
{
    public LoginFormState State
    {
        get { return (LoginFormState)GetValue(StateProperty); }
        set { SetValue(StateProperty, value); }
    }

    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(LoginFormState),
        typeof(LoginForm),
        new PropertyMetadata(LoginFormState.Empty)
    );

    public ICommand RegisterNowCommand
    {
        get { return (ICommand)GetValue(RegisterNowCommandProperty); }
        set { SetValue(RegisterNowCommandProperty, value); }
    }
    public static readonly DependencyProperty RegisterNowCommandProperty =
        DependencyProperty.Register(
            nameof(RegisterNowCommand),
            typeof(ICommand),
            typeof(LoginForm)
        );

    public ICommand LoginCommand
    {
        get { return (ICommand)GetValue(LoginCommandProperty); }
        set { SetValue(LoginCommandProperty, value); }
    }
    public static readonly DependencyProperty LoginCommandProperty = DependencyProperty.Register(
        nameof(LoginCommand),
        typeof(ICommand),
        typeof(LoginForm)
    );

    public string Email
    {
        get => (string)GetValue(EmailProperty);
        set => SetValue(EmailProperty, value);
    }
    public static readonly DependencyProperty EmailProperty = DependencyProperty.Register(
        nameof(Email),
        typeof(string),
        typeof(LoginForm),
        new FrameworkPropertyMetadata(
            default(string),
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
        )
    );

    public string? EmailErrorMessage
    {
        get { return (string?)GetValue(EmailErrorMessageProperty); }
        set { SetValue(EmailErrorMessageProperty, value); }
    }

    // Using a DependencyProperty as the backing store for EmailErrorMessage.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty EmailErrorMessageProperty =
        DependencyProperty.Register(
            nameof(EmailErrorMessage),
            typeof(string),
            typeof(LoginForm),
            null
        );

    public string Password
    {
        get => (string)GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }
    public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register(
        nameof(Password),
        typeof(string),
        typeof(LoginForm),
        new FrameworkPropertyMetadata(
            default(string),
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
        )
    );

    public string? PasswordErrorMessage
    {
        get { return (string?)GetValue(PasswordErrorMessageProperty); }
        set { SetValue(PasswordErrorMessageProperty, value); }
    }

    // Using a DependencyProperty as the backing store for PasswordErrorMessage.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty PasswordErrorMessageProperty =
        DependencyProperty.Register(
            "PasswordErrorMessage",
            typeof(string),
            typeof(LoginForm),
            new PropertyMetadata(null)
        );

    public bool ShouldValidate
    {
        get { return (bool)GetValue(ShouldValidateProperty); }
        set { SetValue(ShouldValidateProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ShouldValidate.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ShouldValidateProperty =
        DependencyProperty.Register("ShouldValidate", typeof(bool), typeof(LoginForm), new PropertyMetadata(false));


    public event EventHandler? TogglePasswordVisible;

    public event EventHandler? CloseClick;

    public LoginForm()
    {
        InitializeComponent();
    }

    private void OnClose(object sender, RoutedEventArgs e)
    {
        CloseClick?.Invoke(this, e);
    }

    private void OnTogglePasswordVisible(object sender, MouseButtonEventArgs e)
    {
        TogglePasswordVisible?.Invoke(this, e);
    }
}
