using AuthenticationFeature.Presentation.Auth;
using AuthenticationFeature.Presentation.Component.Auth.Login;
using AuthenticationFeature.Presentation.Component.Auth.Register;
using System.Windows;
using System.Windows.Input;

namespace AuthenticationFeature.Presentation.Component.Auth;

/// <summary>
/// Interaction logic for AuthAccess.xaml
/// </summary>
public partial class AuthAccess : Window
{
    public FormType CurrentForm
    {
        get { return (FormType)GetValue(CurrentFormProperty); }
        set { SetValue(CurrentFormProperty, value); }
    }

    // Using a DependencyProperty as the backing store for CurrentForm.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty CurrentFormProperty = DependencyProperty.Register(
        "CurrentForm",
        typeof(FormType),
        typeof(AuthAccess),
        new PropertyMetadata(FormType.Login)
    );

    public string DialogTitle
    {
        get { return (string)GetValue(DialogTitleProperty); }
        set { SetValue(DialogTitleProperty, value); }
    }

    // Using a DependencyProperty as the backing store for DialogTitle.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty DialogTitleProperty = DependencyProperty.Register(
        "DialogTitle",
        typeof(string),
        typeof(AuthAccess),
        new PropertyMetadata(string.Empty)
    );

    public RegisterFormState RegisterState
    {
        get { return (RegisterFormState)GetValue(RegisterStateProperty); }
        set { SetValue(RegisterStateProperty, value); }
    }

    // Using a DependencyProperty as the backing store for RegisterState.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty RegisterStateProperty = DependencyProperty.Register(
        nameof(RegisterState),
        typeof(RegisterFormState),
        typeof(AuthAccess),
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
        typeof(AuthAccess)
    );

    public ICommand RegisterCommand
    {
        get { return (ICommand)GetValue(RegisterCommandProperty); }
        set { SetValue(RegisterCommandProperty, value); }
    }
    public static readonly DependencyProperty RegisterCommandProperty = DependencyProperty.Register(
        nameof(RegisterCommand),
        typeof(ICommand),
        typeof(AuthAccess)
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
        typeof(AuthAccess),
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
        typeof(AuthAccess),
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
        typeof(AuthAccess),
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
        typeof(AuthAccess),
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
        typeof(AuthAccess),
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
        typeof(AuthAccess),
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
            typeof(AuthAccess),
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
            typeof(AuthAccess),
            new PropertyMetadata(null)
        );

    public LoginFormState LoginState
    {
        get { return (LoginFormState)GetValue(LoginStateProperty); }
        set { SetValue(LoginStateProperty, value); }
    }

    public static readonly DependencyProperty LoginStateProperty = DependencyProperty.Register(
        nameof(LoginState),
        typeof(LoginFormState),
        typeof(AuthAccess),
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
            typeof(AuthAccess)
        );

    public ICommand LoginCommand
    {
        get { return (ICommand)GetValue(LoginCommandProperty); }
        set { SetValue(LoginCommandProperty, value); }
    }
    public static readonly DependencyProperty LoginCommandProperty = DependencyProperty.Register(
        nameof(LoginCommand),
        typeof(ICommand),
        typeof(AuthAccess)
    );

    public string LoginEmail
    {
        get => (string)GetValue(LoginEmailProperty);
        set => SetValue(LoginEmailProperty, value);
    }
    public static readonly DependencyProperty LoginEmailProperty = DependencyProperty.Register(
        nameof(LoginEmail),
        typeof(string),
        typeof(AuthAccess),
        new FrameworkPropertyMetadata(
            default(string),
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
        )
    );

    public string? LoginEmailErrorMessage
    {
        get { return (string?)GetValue(LoginEmailErrorMessageProperty); }
        set { SetValue(LoginEmailErrorMessageProperty, value); }
    }

    // Using a DependencyProperty as the backing store for EmailErrorMessage.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty LoginEmailErrorMessageProperty =
        DependencyProperty.Register(
            nameof(LoginEmailErrorMessage),
            typeof(string),
            typeof(AuthAccess),
            null
        );

    public string LoginPassword
    {
        get => (string)GetValue(LoginPasswordProperty);
        set => SetValue(LoginPasswordProperty, value);
    }
    public static readonly DependencyProperty LoginPasswordProperty = DependencyProperty.Register(
        nameof(LoginPassword),
        typeof(string),
        typeof(AuthAccess),
        new FrameworkPropertyMetadata(
            default(string),
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
        )
    );

    public string? LoginPasswordErrorMessage
    {
        get { return (string?)GetValue(LoginPasswordErrorMessageProperty); }
        set { SetValue(LoginPasswordErrorMessageProperty, value); }
    }

    // Using a DependencyProperty as the backing store for PasswordErrorMessage.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty LoginPasswordErrorMessageProperty =
        DependencyProperty.Register(
            "LoginPasswordErrorMessage",
            typeof(string),
            typeof(AuthAccess),
            new PropertyMetadata(null)
        );



    public bool ShouldValidateLoginForm
    {
        get { return (bool)GetValue(ShouldValidateLoginFormProperty); }
        set { SetValue(ShouldValidateLoginFormProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ShouldValidateLoginForm.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ShouldValidateLoginFormProperty =
        DependencyProperty.Register("ShouldValidateLoginForm", typeof(bool), typeof(AuthAccess), new PropertyMetadata(false));


    public bool ShouldValidateRegisterForm
    {
        get { return (bool)GetValue(ShouldValidateRegisterFormProperty); }
        set { SetValue(ShouldValidateRegisterFormProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ShouldValidateRegisterForm.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ShouldValidateRegisterFormProperty =
        DependencyProperty.Register("ShouldValidateRegisterForm", typeof(bool), typeof(AuthAccess), new PropertyMetadata(false));

    public event EventHandler? ToggleLoginPasswordVisible;
    public event EventHandler? ToggleRegisterPasswordVisible;
    public event EventHandler? ToggleRegisterConfirmPasswordVisible;
    public event EventHandler<RegisterFormEvent>? OnRegisterEvent;
    public event EventHandler? AuthAccessClosed;

    public AuthAccess()
    {
        InitializeComponent();
    }

    public void CloseAuthAccessWindow()
    {
        AuthAccessWindow.Close();
    }

    private void OnRegisterFormEvent(object _, RegisterFormEvent e)
    {
        OnRegisterEvent?.Invoke(this, e);
    }

    private void OnCloseClick(object sender, EventArgs e)
    {
        CloseAuthAccessWindow();
    }

    private void CloseButtonClick(object sender, RoutedEventArgs e)
    {
        CloseAuthAccessWindow();
    }

    private void ColorZone_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }

    private void OnClosed(object sender, EventArgs e)
    {
        AuthAccessClosed?.Invoke(this, e);
    }

    private void OnToggleLoginPasswordVisible(object sender, EventArgs e)
    {
        ToggleLoginPasswordVisible?.Invoke(this, e);
    }

    private void OnTogglePasswordVisible(object sender, EventArgs e)
    {
        ToggleRegisterPasswordVisible?.Invoke(this, e);
    }

    private void OnToggleConfirmPasswordVisible(object sender, EventArgs e)
    {
        ToggleRegisterConfirmPasswordVisible?.Invoke(this, e);
    }
}
