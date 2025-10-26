using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AuthenticationFeature.Presentation.Component.Auth.Register;

/// <summary>
/// Interaction logic for RegisterForm.xaml
/// </summary>
public partial class RegisterForm : UserControl
{
    public RegisterFormState State
    {
        get { return (RegisterFormState)GetValue(StateProperty); }
        set { SetValue(StateProperty, value); }
    }

    // Using a DependencyProperty as the backing store for State.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(RegisterFormState),
        typeof(RegisterForm),
        new PropertyMetadata(RegisterFormState.Empty)
    );

    public ICommand LoginNowCommand
    {
        get { return (ICommand)GetValue(LoginNowCommandProperty); }
        set { SetValue(LoginNowCommandProperty, value); }
    }
    public static readonly DependencyProperty LoginNowCommandProperty = DependencyProperty.Register(
        nameof(LoginNowCommand),
        typeof(ICommand),
        typeof(RegisterForm)
    );

    public ICommand RegisterCommand
    {
        get { return (ICommand)GetValue(RegisterCommandProperty); }
        set { SetValue(RegisterCommandProperty, value); }
    }
    public static readonly DependencyProperty RegisterCommandProperty = DependencyProperty.Register(
        nameof(RegisterCommand),
        typeof(ICommand),
        typeof(RegisterForm)
    );

    public string FullName
    {
        get { return (string)GetValue(FullNameProperty); }
        set { SetValue(FullNameProperty, value); }
    }

    // Using a DependencyProperty as the backing store for FullName.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty FullNameProperty = DependencyProperty.Register(
        nameof(FullName),
        typeof(string),
        typeof(RegisterForm),
        new FrameworkPropertyMetadata(
            default(string),
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
        )
    );

    public string? FullNameError
    {
        get { return (string?)GetValue(FullNameErrorProperty); }
        set { SetValue(FullNameErrorProperty, value); }
    }

    // Using a DependencyProperty as the backing store for FullNameError.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty FullNameErrorProperty = DependencyProperty.Register(
        nameof(FullNameError),
        typeof(string),
        typeof(RegisterForm),
        null
    );

    public string Email
    {
        get => (string)GetValue(EmailProperty);
        set => SetValue(EmailProperty, value);
    }
    public static readonly DependencyProperty EmailProperty = DependencyProperty.Register(
        nameof(Email),
        typeof(string),
        typeof(RegisterForm),
        new FrameworkPropertyMetadata(
            default(string),
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
        )
    );

    public string? EmailError
    {
        get { return (string?)GetValue(EmailErrorProperty); }
        set { SetValue(EmailErrorProperty, value); }
    }

    // Using a DependencyProperty as the backing store for EmailError.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty EmailErrorProperty = DependencyProperty.Register(
        "EmailError",
        typeof(string),
        typeof(RegisterForm),
        new PropertyMetadata(null)
    );

    public string Password
    {
        get => (string)GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }
    public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register(
        nameof(Password),
        typeof(string),
        typeof(RegisterForm),
        new FrameworkPropertyMetadata(
            default(string),
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
        )
    );

    public string? PasswordError
    {
        get { return (string?)GetValue(PasswordErrorProperty); }
        set { SetValue(PasswordErrorProperty, value); }
    }

    // Using a DependencyProperty as the backing store for PasswordError.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty PasswordErrorProperty = DependencyProperty.Register(
        "PasswordError",
        typeof(string),
        typeof(RegisterForm),
        new PropertyMetadata(null)
    );

    public string PasswordConfirmation
    {
        get { return (string)GetValue(PasswordConfirmationProperty); }
        set { SetValue(PasswordConfirmationProperty, value); }
    }

    // Using a DependencyProperty as the backing store for PasswordConfirmation.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty PasswordConfirmationProperty =
        DependencyProperty.Register(
            nameof(PasswordConfirmation),
            typeof(string),
            typeof(RegisterForm),
            new FrameworkPropertyMetadata(
                default(string),
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
            )
        );

    public string? PasswordConfirmationError
    {
        get { return (string?)GetValue(PasswordConfirmationErrorProperty); }
        set { SetValue(PasswordConfirmationErrorProperty, value); }
    }

    // Using a DependencyProperty as the backing store for PasswordConfirmationError.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty PasswordConfirmationErrorProperty =
        DependencyProperty.Register(
            "PasswordConfirmationError",
            typeof(string),
            typeof(RegisterForm),
            new PropertyMetadata(null)
        );



    public bool ShouldValidate
    {
        get { return (bool)GetValue(ShouldValidateProperty); }
        set { SetValue(ShouldValidateProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ShouldValidate.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ShouldValidateProperty =
        DependencyProperty.Register("ShouldValidate", typeof(bool), typeof(RegisterForm), new PropertyMetadata(false));

    public event EventHandler? TogglePasswordVisible;

    public event EventHandler? ToggleConfirmPasswordVisible;

    public event EventHandler? CloseClick;

    public RegisterForm()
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

    private void OnToggleConfirmPasswordVisible(object sender, MouseButtonEventArgs e)
    {
        ToggleConfirmPasswordVisible?.Invoke(this, e);
    }
}
