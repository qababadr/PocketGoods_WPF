using AuthenticationFeature.Domain.UseCase;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Domain.Model;
using Core.Util.Api;
using CoreUI.Local;
using System.ComponentModel.DataAnnotations;
using System.Windows;

namespace AuthenticationFeature.Presentation.Component.Auth.Login;

public partial class LoginFormViewModel(
    AuthenticationUseCases useCases
) : ObservableValidator
{
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    [Required(
            ErrorMessageResourceName = "ErrEmailValidationError",
            ErrorMessageResourceType = typeof(StringResource)
     )]
    [RegularExpression(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            ErrorMessageResourceName = "BadFormatEmail",
            ErrorMessageResourceType = typeof(StringResource)
    )]
    [NotifyDataErrorInfo]
    [ObservableProperty]
    private string email = "";

    [Required(
        ErrorMessageResourceName = "RequiredPassword",
        ErrorMessageResourceType = typeof(StringResource)
    )]
    [NotifyDataErrorInfo]
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string password = "";

    [ObservableProperty]
    private LoginFormState state = LoginFormState.Empty;

    public bool CanLogin => !HasErrors;

    public Action<User>? OnLoggedIn;
    public Action<Exception?>? OnLoginError;

    private bool authSuccessTrigeredFlag = false;
    private bool authErrorTrigeredFlag = false;

    public void OnEvent(LoginFormEvent e)
    {
        switch (e)
        {
            case TogglePasswordVisible:
                State = State with { IsPasswordVisible = !State.IsPasswordVisible };
                break;

            case SetAlert setAlert:
                State = State with
                {
                    AlertText = setAlert.Message,
                    AlertVisible = setAlert.Visible,
                };
                break;

            case ResetTextFields:
                Email = string.Empty;
                Password = string.Empty;
                break;
        }
    }

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private void OnLogin()
    {
        ValidateAllProperties();

        State = State with { AlertVisible = false };

        if (!HasErrors)
        {
            useCases
                .Login
                .Invoke(Email, Password)
                .Subscribe(resource =>
                {
                    Application
                        .Current
                        .Dispatcher
                        .Invoke(() =>
                        {
                            switch (resource)
                            {
                                case Resource<User?>.Loading:
                                    State = State with { IsLoading = true };
                                    break;

                                case Resource<User?>.Success:
                                    State = State with { IsLoading = false };

                                    User? user = resource.Data;

                                    if (user != null && !authSuccessTrigeredFlag)
                                    {
                                        OnLoggedIn?.Invoke(user);
                                        authSuccessTrigeredFlag = true;
                                    }

                                    OnEvent(new ResetTextFields());
                                    break;

                                case Resource<User?>.Error:
                                    State = State with { IsLoading = false, AlertVisible = true };

                                    if (!authErrorTrigeredFlag)
                                    {
                                        OnLoginError?.Invoke(
                                            new Exception(StringResource.TxtWrongLoginCredentials)
                                        );
                                        authErrorTrigeredFlag = true;
                                    }

                                    break;

                                default:
                                    State = State with { IsLoading = false };
                                    break;
                            }
                        });
                });
        }

    }
}
