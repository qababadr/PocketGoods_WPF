using AuthenticationFeature.Presentation.Component.Auth.Login;
using AuthenticationFeature.Presentation.Component.Auth.Register;
using Core.Domain.Model;
using Core.Util.Extension;
using CoreUI.Component.Snackbar;
using Features.PreviewHost.Common;
using System.ComponentModel;
using System.Windows;
using Login = AuthenticationFeature.Presentation.Component.Auth.Login;
using Register = AuthenticationFeature.Presentation.Component.Auth.Register;

namespace Features.PreviewHost.Preview.AuthenticationFeaturePreview;

/// <summary>
/// Interaction logic for ToolbarPreview.xaml
/// </summary>
/// 
public sealed class ToolbarDataContext
{
    public LoginFormPreviewViewModel LoginViewModel { get; }
    public RegisterFormPreviewViewModel RegisterViewModel { get; }
    public ToolbarPreviewViewModel ToolbarViewModel { get; }
    public SnackbarController SnackbarController { get; }

    public ToolbarDataContext(
        LoginFormPreviewViewModel loginFormViewModel,
        RegisterFormPreviewViewModel registerFormViewModel,
        ToolbarPreviewViewModel toolbarViewModel,
        SnackbarController snackbarController
    )
    {
        LoginViewModel = loginFormViewModel;
        RegisterViewModel = registerFormViewModel;
        ToolbarViewModel = toolbarViewModel;
        SnackbarController = snackbarController;
    }
}
public partial class ToolbarPreview : Window
{
    private readonly LoginFormPreviewViewModel loginViewModel = new();
    private readonly RegisterFormPreviewViewModel registerViewModel = new();
    private readonly ToolbarPreviewViewModel toolbarViewModel = new();
    private readonly SnackbarController? snackbarController;
    private readonly ToolbarDataContext dataContext;

    public ToolbarPreview()
    {
        InitializeComponent();
        loginViewModel.ErrorsChanged += UpdateLoginFormErrorMessages;
        loginViewModel.OnLoggedIn += OnLoggedIn;

        registerViewModel.ErrorsChanged += UpdateRegisterFormErrorMessages;
        registerViewModel.OnRegistered += OnRegistered;
        registerViewModel.OnRegisterError += OnRegisteredError;

        toolbarViewModel.OnLoggedOut += OnLoggedOut;

        dataContext = new ToolbarDataContext(
            loginViewModel,
            registerViewModel,
            toolbarViewModel,
            snackbarController
        );

        DataContext = dataContext;
    }

    private void OnRegisteredError(Exception exception)
    {
        registerViewModel.OnEvent(
            new AuthenticationFeature.Presentation.Component.Auth.Register.SetAlert(
                exception.Message,
                true,
                RegisterAlertType.Error
            )
        );
    }

    private void OnRegistered(string message)
    {
        registerViewModel.OnEvent(
            new AuthenticationFeature.Presentation.Component.Auth.Register.SetAlert(
                message,
                true,
                RegisterAlertType.Success
            )
        );
    }

    private void OnLoginEvent(object sender, LoginFormEvent e)
    {
        loginViewModel.OnLoginEvent(e);
    }

    private void OnRegisterEvent(object sender, RegisterFormEvent e)
    {
        registerViewModel.OnEvent(e);
    }

    private void UpdateLoginFormErrorMessages(object? sender, DataErrorsChangedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            switch (e.PropertyName)
            {
                case nameof(loginViewModel.Email):
                    PART_Toolbar.LoginEmailErrorMessage = loginViewModel.GetValidationErrorMessage(
                        nameof(loginViewModel.Email)
                    );
                    break;

                case nameof(loginViewModel.Password):
                    PART_Toolbar.LoginPasswordErrorMessage =
                        loginViewModel.GetValidationErrorMessage(nameof(loginViewModel.Password));
                    break;
            }
        });
    }

    private void UpdateRegisterFormErrorMessages(object? sender, DataErrorsChangedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            switch (e.PropertyName)
            {
                case nameof(registerViewModel.FirstAndLastName):
                    PART_Toolbar.FullNameError = registerViewModel.GetValidationErrorMessage(
                        nameof(registerViewModel.FirstAndLastName)
                    );
                    break;

                case nameof(registerViewModel.Email):
                    PART_Toolbar.EmailError = registerViewModel.GetValidationErrorMessage(
                        nameof(registerViewModel.Email)
                    );
                    break;

                case nameof(registerViewModel.Password):
                    PART_Toolbar.PasswordError = registerViewModel.GetValidationErrorMessage(
                        nameof(registerViewModel.Password)
                    );
                    break;

                case nameof(registerViewModel.PasswordConfirmation):
                    PART_Toolbar.PasswordConfirmationError =
                        registerViewModel.GetValidationErrorMessage(
                            nameof(registerViewModel.PasswordConfirmation)
                        );
                    break;
            }
        });
    }


    private void OnLoggedIn(User user)
    {
        toolbarViewModel.AuthenticatedUser = user;

        PART_Toolbar.CloseAuthAccessDialog();

        ShowSnackbar(
            SnackbarSeverity.Success,
            $"Welcome back {toolbarViewModel.AuthenticatedUser.Name}"
        );
    }

    private void OnLoggedOut()
    {
        toolbarViewModel.AuthenticatedUser = null;
        PART_Toolbar.CloseAuthAccessDialog();
        ShowSnackbar(SnackbarSeverity.Success, "You have been logged out successfully");
    }

    private void ShowSnackbar(SnackbarSeverity severity, string message)
    {
        snackbarController
            ?.SetSeverity(severity)
            .SetMessage(message)
            .Show(
                messageComponent: new SnackbarContent
                {
                    State = snackbarController.State,
                    CloseCommand = snackbarController.CloseCommand,
                },
                duration: SnackbarDuration.Short
            );
    }

    private void OnToggleLoginPasswordVisible(object sender, EventArgs e)
    {
        loginViewModel.OnLoginEvent(new Login.TogglePasswordVisible());
    }

    private void OnToggleRegisterPasswordVisible(object sender, EventArgs e)
    {
        registerViewModel.OnEvent(new Register.TogglePasswordVisible());
    }

    private void OnToggleRegisterConfirmPasswordVisible(object sender, EventArgs e)
    {
        registerViewModel.OnEvent(new Register.ToggleConfirmPasswordVisible());
    }
}
