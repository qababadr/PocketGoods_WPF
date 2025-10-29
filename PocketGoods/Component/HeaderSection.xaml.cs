using AuthenticationFeature.Presentation.Component.Auth;
using AuthenticationFeature.Presentation.Component.Auth.Login;
using AuthenticationFeature.Presentation.Component.Auth.Register;
using AuthenticationFeature.Presentation.Component.Auth.Toolbar;
using Core.DI.Container;
using Core.Domain.Model;
using Core.Util.Extension;
using CoreUI.Component.Snackbar;
using CoreUI.Local;
using CoreUI.Util;
using PocketGoods.Main;
using PocketGoods.OnBoarding;
using PocketGoods.Util;
using ProductFeature.Presentation.Component;
using ProductFeature.Presentation.Screen;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Login = AuthenticationFeature.Presentation.Component.Auth.Login;
using Register = AuthenticationFeature.Presentation.Component.Auth.Register;

namespace PocketGoods.Component;

/// <summary>
/// Interaction logic for HeaderSection.xaml
/// </summary>
public partial class HeaderSection : UserControl
{
    public Toolbar? Toolbar { get; private set; }

    public SearchInput? SearchTextField { get; private set; }

    public event EventHandler? SearchClear;
    public event EventHandler<string>? SearchClick;
    public event EventHandler? LogoClick;
    public event EventHandler<ProductPreview>? SuggestedProductSelected;
    public event EventHandler? WishlistManagerClick;

    private readonly ToolbarViewModel? _toolbarViewModel;
    private readonly AuthViewModel? _authViewModel;
    private readonly LoginFormViewModel? _loginFormViewModel;
    private readonly RegisterFormViewModel? _registerFormViewModel;
    private readonly ProductViewModel? _productViewModel;
    private readonly MainViewModel? _mainViewModel;
    private readonly SnackbarController? _snackbarController;

    public HeaderSection()
    {
        _toolbarViewModel = AppContainer
            .Shared
            .Resolve<ToolbarViewModel>();

        _authViewModel = AppContainer
            .Shared
            .Resolve<AuthViewModel>();

        _loginFormViewModel = AppContainer
            .Shared
            .Resolve<LoginFormViewModel>();

        _registerFormViewModel = AppContainer
            .Shared
            .Resolve<RegisterFormViewModel>();

        _productViewModel = AppContainer
            .Shared
            .Resolve<ProductViewModel>();

        _mainViewModel = AppContainer
            .Shared
            .Resolve<MainViewModel>();

        _snackbarController = AppContainer
            .Shared
            .Resolve<SnackbarController>();

        InitializeComponent();
        InitializeLoginFormActions();
        InitializeRegisterFormActions();
        InitializAuthViewModelActions();
    }

    public void CloseAuthWindow()
    {
        if (Toolbar == null)
            return;

        Toolbar.CloseAuthAccessDialog();
    }

    private void OnLogoClick(object sender, MouseButtonEventArgs e)
    {
        LogoClick?.Invoke(this, e);
    }

    private void OnSearch(object sender, string query)
    {
        SearchClick?.Invoke(this, query);
    }
    private void OnSearchClear(object sender, EventArgs e)
    {
        SearchClear?.Invoke(this, e);
    }

    private void OnSuggestedProductSelected(object sender, ProductPreview productPreview)
    {
        SuggestedProductSelected?.Invoke(this, productPreview);
    }

    private void OnSearchTextFieldLoaded(object sender, RoutedEventArgs e)
    {
        SearchTextField = sender as SearchInput;

        if (SearchTextField != null)
            SearchTextField.DataContext = _productViewModel;
    }

    private void OnToolbarLoaded(object sender, System.Windows.RoutedEventArgs e)
    {
        Toolbar = sender as Toolbar;
        InitializeToolbarBindings();
    }

    private void InitializeToolbarBindings()
    {
        if (Toolbar == null
            || _toolbarViewModel == null
            || _authViewModel == null
            || _mainViewModel == null
            || _registerFormViewModel == null
            || _loginFormViewModel == null
        ) return;

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.IsDarkThemeProperty,
            source: _mainViewModel,
            sourcePropName: "State.IsDarkTheme",
            mode: BindingMode.TwoWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.CurrentFormProperty,
            source: _toolbarViewModel,
            sourcePropName: nameof(_toolbarViewModel.FormType),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.AuthenticatedUserProperty,
            source: _authViewModel,
            sourcePropName: nameof(_authViewModel.AuthenticatedUser),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.SwitchThemeCommandProperty,
            source: _mainViewModel,
            sourcePropName: nameof(_mainViewModel.SwitchThemeCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.DialogTitleProperty,
            source: _toolbarViewModel,
            sourcePropName: nameof(_toolbarViewModel.DialogTitle),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.RegisterStateProperty,
            source: _registerFormViewModel,
            sourcePropName: nameof(_registerFormViewModel.State),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.LoginNowCommandProperty,
            source: _toolbarViewModel,
            sourcePropName: nameof(_toolbarViewModel.LoginNowCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.RegisterCommandProperty,
            source: _registerFormViewModel,
            sourcePropName: nameof(_registerFormViewModel.RegisterCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.LogoutCommandProperty,
            source: _authViewModel,
            sourcePropName: nameof(_authViewModel.LogoutCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.FullNameProperty,
            source: _registerFormViewModel,
            sourcePropName: nameof(_registerFormViewModel.FirstAndLastName),
            mode: BindingMode.TwoWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.EmailProperty,
            source: _registerFormViewModel,
            sourcePropName: nameof(_registerFormViewModel.Email),
            mode: BindingMode.TwoWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.PasswordProperty,
            source: _registerFormViewModel,
            sourcePropName: nameof(_registerFormViewModel.Password),
            mode: BindingMode.TwoWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.PasswordConfirmationProperty,
            source: _registerFormViewModel,
            sourcePropName: nameof(_registerFormViewModel.ConfirmPassword),
            mode: BindingMode.TwoWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.LoginStateProperty,
            source: _loginFormViewModel,
            sourcePropName: nameof(_loginFormViewModel.State),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.RegisterNowCommandProperty,
            source: _toolbarViewModel,
            sourcePropName: nameof(_toolbarViewModel.RegisterNowCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.LoginCommandProperty,
            source: _loginFormViewModel,
            sourcePropName: nameof(_loginFormViewModel.LoginCommand),
            mode: BindingMode.OneWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.LoginEmailProperty,
            source: _loginFormViewModel,
            sourcePropName: nameof(_loginFormViewModel.Email),
            mode: BindingMode.TwoWay
        );

        BindingMaker.Bind(
            target: Toolbar,
            targetProp: Toolbar.LoginPasswordProperty,
            source: _loginFormViewModel,
            sourcePropName: nameof(_loginFormViewModel.Password),
            mode: BindingMode.TwoWay
        );

        Toolbar.ShouldValidateLoginForm = true;
        Toolbar.ShouldValidateRegisterForm = true;

        Toolbar.ToggleLoginPasswordVisible += OnToggleLoginPasswordVisible;
        Toolbar.ToggleRegisterPasswordVisible += OnToggleRegisterPasswordVisible;
        Toolbar.ToggleRegisterConfirmPasswordVisible += OnToggleRegisterConfirmPasswordVisible;

        Toolbar.OnRegisterEvent += OnRegisterEvent;
        Toolbar.AuthAccessClosed += AuthAccessClosed;
        Toolbar.WishlistClick += WishlistManagerClick;
        Toolbar.UserMenuClick += UserMenuClick;
    }

    private void InitializeLoginFormActions()
    {
        if (_loginFormViewModel == null)
            return;

        _loginFormViewModel.OnLoginError += OnLoginError;
        _loginFormViewModel.OnLoggedIn += OnLoggedIn;
        _loginFormViewModel.ErrorsChanged += UpdateLoginFormErrorMessages;
    }

    private void UpdateLoginFormErrorMessages(object? sender, DataErrorsChangedEventArgs e)
    {
        if (_loginFormViewModel == null || Toolbar == null)
            return;

        Dispatcher.Invoke(() =>
        {
            switch (e.PropertyName)
            {
                case nameof(_loginFormViewModel.Email):
                    Toolbar.LoginEmailErrorMessage = _loginFormViewModel.GetValidationErrorMessage(
                        nameof(_loginFormViewModel.Email)
                    );
                    break;

                case nameof(_loginFormViewModel.Password):
                    Toolbar.LoginPasswordErrorMessage =
                        _loginFormViewModel.GetValidationErrorMessage(
                            nameof(_loginFormViewModel.Password));
                    break;
            }
        });
    }

    private void OnLoggedIn(User user)
    {
        if (_loginFormViewModel == null
            || _snackbarController == null
            || _authViewModel == null
            || _mainViewModel == null) return;

        _loginFormViewModel
            .OnEvent(new Login.SetAlert("", false));

        CloseAuthWindow();

        _authViewModel
            .OnEvent(new SetAuthenticatedUser(user));

        _mainViewModel
            .OnEvent(new OnSetUserId(user.Id));

        _snackbarController?.TryShowSnackbar(
            SnackbarSeverity.Success,
            string.Format(StringResource.TxtLoggedIn, user.Name)
        );
    }

    private void OnLoginError(Exception? exception)
    {
        if (_loginFormViewModel == null || exception == null)
            return;

        _loginFormViewModel
            .OnEvent(new Login.SetAlert(exception.Message, true));
    }

    private void InitializAuthViewModelActions()
    {
        if (_authViewModel == null)
            return;

        _authViewModel.OnLogOutError += OnLogOutError;
        _authViewModel.OnLoggedOutSuccess += OnLoggedOutSuccess;
    }

    private void InitializeRegisterFormActions()
    {
        if (_registerFormViewModel == null)
            return;

        _registerFormViewModel.OnRegisterFail += OnRegisterFail;
        _registerFormViewModel.OnRegistered += OnRegistered;
        _registerFormViewModel.ErrorsChanged += UpdateRegisterFormErrorMessages;
    }

    private void UpdateRegisterFormErrorMessages(object? sender, DataErrorsChangedEventArgs e)
    {
        if (_registerFormViewModel == null || Toolbar == null)
            return;

        Dispatcher.Invoke(() =>
        {
            switch (e.PropertyName)
            {
                case nameof(_registerFormViewModel.FirstAndLastName):
                    Toolbar.FullNameError = _registerFormViewModel.GetValidationErrorMessage(
                        nameof(_registerFormViewModel.FirstAndLastName));
                    break;

                case nameof(_registerFormViewModel.Email):
                    Toolbar.EmailError = _registerFormViewModel.GetValidationErrorMessage(
                        nameof(_registerFormViewModel.Email));
                    break;

                case nameof(_registerFormViewModel.Password):
                    Toolbar.PasswordError = _registerFormViewModel.GetValidationErrorMessage(
                        nameof(_registerFormViewModel.Password));
                    break;

                case nameof(_registerFormViewModel.ConfirmPassword):
                    Toolbar.PasswordConfirmationError =
                        _registerFormViewModel.GetValidationErrorMessage(
                            nameof(_registerFormViewModel.ConfirmPassword));
                    break;
            }
        });
    }

    private void OnRegistered(string message)
    {
        if (_registerFormViewModel == null)
            return;

        _registerFormViewModel
            .OnEvent(new Register.SetAlert(
                string.Format(
                    StringResource.TxtRegistered,
                    _registerFormViewModel.FirstAndLastName
                ),
                true,
                RegisterAlertType.Success
            ));
    }

    private void OnRegisterFail(Exception exception)
    {
        if (_registerFormViewModel == null)
            return;

        _registerFormViewModel
            .OnEvent(new Register.SetAlert(
                string.Format(
                    StringResource.ErrRegistration,
                    _registerFormViewModel.FirstAndLastName
                ),
                true,
                RegisterAlertType.Error
            ));
    }

    private void OnLoggedOutSuccess()
    {
        if (_mainViewModel == null)
            return;

        _mainViewModel
            .OnEvent(new OnSetUserId(null));

        _snackbarController?.TryShowSnackbar(
            SnackbarSeverity.Success,
            StringResource.TxtLoggedOut
        );
    }

    private void OnLogOutError()
    {
        _snackbarController?.TryShowSnackbar(
            SnackbarSeverity.Error,
            StringResource.ErrLoggedOut
        );
    }

    private void OnToggleRegisterConfirmPasswordVisible(object? sender, EventArgs e)
    {
        if (_registerFormViewModel == null)
            return;

        _registerFormViewModel
            .OnEvent(new ToggleConfirmPasswordVisible());
    }

    private void OnToggleRegisterPasswordVisible(object? sender, EventArgs e)
    {
        if (_registerFormViewModel == null)
            return;

        _registerFormViewModel
            .OnEvent(new Register.TogglePasswordVisible());
    }

    private void OnToggleLoginPasswordVisible(object? sender, EventArgs e)
    {
        if (_loginFormViewModel == null)
            return;

        _loginFormViewModel
            .OnEvent(new Login.TogglePasswordVisible());
    }

    private void UserMenuClick(object? sender, EventArgs e)
    {
        if (_authViewModel == null)
            return;

        _authViewModel
            .OnEvent(new OnRefreshUserData(OnRefreshFailed: () =>
            {
                _snackbarController.TryShowSnackbar(
                    SnackbarSeverity.Error,
                    StringResource.ErrFetchingData
                );
            }));
    }

    private void AuthAccessClosed(object? sender, EventArgs e)
    {
        if (_loginFormViewModel == null || _registerFormViewModel == null)
            return;

        _loginFormViewModel
            .OnEvent(new ResetTextFields());

        _registerFormViewModel
            .OnEvent(new OnResetTextFields());
    }

    private void OnRegisterEvent(object? sender, RegisterFormEvent registerEvent)
    {
        if (_registerFormViewModel == null)
            return;

        _registerFormViewModel
            .OnEvent(registerEvent);
    }
}
