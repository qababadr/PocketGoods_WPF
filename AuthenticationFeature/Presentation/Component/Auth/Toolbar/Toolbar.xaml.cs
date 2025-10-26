using AuthenticationFeature.Presentation.Auth;
using AuthenticationFeature.Presentation.Component.Auth.Login;
using AuthenticationFeature.Presentation.Component.Auth.Register;
using Core.Domain.Model;
using CoreUI.Util;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AuthenticationFeature.Presentation.Component.Auth.Toolbar;

/// <summary>
/// Interaction logic for Toolbar.xaml
/// </summary>
public partial class Toolbar : UserControl
{
    public bool IsDarkTheme
    {
        get { return (bool)GetValue(IsDarkThemeProperty); }
        set { SetValue(IsDarkThemeProperty, value); }
    }

    // Using a DependencyProperty as the backing store for IsDarkTheme.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsDarkThemeProperty = DependencyProperty.Register(
        "IsDarkTheme",
        typeof(bool),
        typeof(Toolbar),
        new PropertyMetadata(false)
    );

    public FormType CurrentForm
    {
        get { return (FormType)GetValue(CurrentFormProperty); }
        set { SetValue(CurrentFormProperty, value); }
    }

    // Using a DependencyProperty as the backing store for CurrentForm.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty CurrentFormProperty = DependencyProperty.Register(
        "CurrentForm",
        typeof(FormType),
        typeof(Toolbar),
        new PropertyMetadata(FormType.Login)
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
            typeof(Toolbar),
            new PropertyMetadata(null)
        );

    public ICommand SwitchThemeCommand
    {
        get { return (ICommand)GetValue(SwitchThemeCommandProperty); }
        set { SetValue(SwitchThemeCommandProperty, value); }
    }

    public static readonly DependencyProperty SwitchThemeCommandProperty =
        DependencyProperty.Register("SwitchThemeCommand", typeof(ICommand), typeof(Toolbar));

    public string DialogTitle
    {
        get { return (string)GetValue(DialogTitleProperty); }
        set { SetValue(DialogTitleProperty, value); }
    }

    // Using a DependencyProperty as the backing store for DialogTitle.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty DialogTitleProperty = DependencyProperty.Register(
        "DialogTitle",
        typeof(string),
        typeof(Toolbar),
        new PropertyMetadata(string.Empty)
    );

    public RegisterFormState RegisterState
    {
        get { return (RegisterFormState)GetValue(RegisterStateProperty); }
        set { SetValue(RegisterStateProperty, value); }
    }

    // Using a DependencyProperty as the backing store for State.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty RegisterStateProperty = DependencyProperty.Register(
        nameof(RegisterState),
        typeof(RegisterFormState),
        typeof(Toolbar),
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
        typeof(Toolbar)
    );

    public ICommand RegisterCommand
    {
        get { return (ICommand)GetValue(RegisterCommandProperty); }
        set { SetValue(RegisterCommandProperty, value); }
    }
    public static readonly DependencyProperty RegisterCommandProperty = DependencyProperty.Register(
        nameof(RegisterCommand),
        typeof(ICommand),
        typeof(Toolbar)
    );

    public ICommand LogoutCommand
    {
        get { return (ICommand)GetValue(LogoutCommandProperty); }
        set { SetValue(LogoutCommandProperty, value); }
    }

    // Using a DependencyProperty as the backing store for LogoutCommand.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty LogoutCommandProperty = DependencyProperty.Register(
        "LogoutCommand",
        typeof(ICommand),
        typeof(Toolbar)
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
        typeof(Toolbar),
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
        typeof(Toolbar),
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
        typeof(Toolbar),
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
        typeof(Toolbar),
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
        typeof(Toolbar),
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
        typeof(Toolbar),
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
            typeof(Toolbar),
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
            typeof(Toolbar),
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
        typeof(Toolbar),
        new PropertyMetadata(LoginFormState.Empty)
    );

    public ICommand RegisterNowCommand
    {
        get { return (ICommand)GetValue(RegisterNowCommandProperty); }
        set { SetValue(RegisterNowCommandProperty, value); }
    }
    public static readonly DependencyProperty RegisterNowCommandProperty =
        DependencyProperty.Register(nameof(RegisterNowCommand), typeof(ICommand), typeof(Toolbar));

    public ICommand LoginCommand
    {
        get { return (ICommand)GetValue(LoginCommandProperty); }
        set { SetValue(LoginCommandProperty, value); }
    }
    public static readonly DependencyProperty LoginCommandProperty = DependencyProperty.Register(
        nameof(LoginCommand),
        typeof(ICommand),
        typeof(Toolbar)
    );

    public string LoginEmail
    {
        get => (string)GetValue(LoginEmailProperty);
        set => SetValue(LoginEmailProperty, value);
    }
    public static readonly DependencyProperty LoginEmailProperty = DependencyProperty.Register(
        nameof(LoginEmail),
        typeof(string),
        typeof(Toolbar),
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
            typeof(Toolbar),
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
        typeof(Toolbar),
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
            typeof(Toolbar),
            new PropertyMetadata(null)
        );

    public bool ShouldValidateLoginForm
    {
        get { return (bool)GetValue(ShouldValidateLoginFormProperty); }
        set { SetValue(ShouldValidateLoginFormProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ShouldValidateLoginForm.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ShouldValidateLoginFormProperty =
        DependencyProperty.Register(
            "ShouldValidateLoginForm",
            typeof(bool),
            typeof(Toolbar),
            new PropertyMetadata(false)
        );

    public bool ShouldValidateRegisterForm
    {
        get { return (bool)GetValue(ShouldValidateRegisterFormProperty); }
        set { SetValue(ShouldValidateRegisterFormProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ShouldValidateRegisterForm.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ShouldValidateRegisterFormProperty =
        DependencyProperty.Register(
            "ShouldValidateRegisterForm",
            typeof(bool),
            typeof(Toolbar),
            new PropertyMetadata(false)
        );

    public event EventHandler? ToggleLoginPasswordVisible;
    public event EventHandler? ToggleRegisterPasswordVisible;
    public event EventHandler? ToggleRegisterConfirmPasswordVisible;
    public event EventHandler<RegisterFormEvent>? OnRegisterEvent;
    public event EventHandler? WishlistClick;
    public event EventHandler? UserMenuClick;
    public event EventHandler? AuthAccessClosed;

    private AuthAccess? _authAccess;

    public Toolbar()
    {
        InitializeComponent();
    }

    public void CloseAuthAccessDialog()
    {
        _authAccess?.Close();
    }

    private void OnWishlistClick(object sender, EventArgs e)
    {
        WishlistClick?.Invoke(this, e);
    }

    private void OnUserMenuClick(object sender, EventArgs e)
    {
        UserMenuClick?.Invoke(this, e);
    }

    private void LoginClick(object sender, RoutedEventArgs e)
    {
        _authAccess = new();

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.LoginStateProperty,
            this,
            LoginStateProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.LoginEmailProperty,
            this,
            LoginEmailProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.LoginEmailErrorMessageProperty,
            this,
            LoginEmailErrorMessageProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.LoginPasswordProperty,
            this,
            LoginPasswordProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.LoginPasswordErrorMessageProperty,
            this,
            LoginPasswordErrorMessageProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.LoginCommandProperty,
            this,
            LoginCommandProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.LoginNowCommandProperty,
            this,
            LoginNowCommandProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.RegisterStateProperty,
            this,
            RegisterStateProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.FullNameProperty,
            this,
            FullNameProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.FullNameErrorProperty,
            this,
            FullNameErrorProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.EmailProperty,
            this,
            EmailProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.EmailErrorProperty,
            this,
            EmailErrorProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.PasswordProperty,
            this,
            PasswordProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.PasswordErrorProperty,
            this,
            PasswordErrorProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.PasswordConfirmationProperty,
            this,
            PasswordConfirmationProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.PasswordConfirmationErrorProperty,
            this,
            PasswordConfirmationErrorProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.DialogTitleProperty,
            this,
            DialogTitleProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.RegisterCommandProperty,
            this,
            RegisterCommandProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.RegisterNowCommandProperty,
            this,
            RegisterNowCommandProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.CurrentFormProperty,
            this,
            CurrentFormProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.ShouldValidateLoginFormProperty,
            this,
            ShouldValidateLoginFormProperty
        );

        BindingMaker.Bind(
            _authAccess,
            AuthAccess.ShouldValidateRegisterFormProperty,
            this,
            ShouldValidateRegisterFormProperty
        );

        _authAccess.ToggleLoginPasswordVisible += ToggleLoginPasswordVisible;
        _authAccess.ToggleRegisterPasswordVisible += ToggleRegisterPasswordVisible;
        _authAccess.ToggleRegisterConfirmPasswordVisible += ToggleRegisterConfirmPasswordVisible;
        _authAccess.OnRegisterEvent += OnRegisterEvent;
        _authAccess.AuthAccessClosed += AuthAccessClosed;

        _authAccess.Show();
    }
}
