using AuthenticationFeature.Presentation.Component.Auth.Login;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Api;
using Core.Util.Mock;
using CoreUI.Local;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Reactive.Linq;
using System.Windows;


namespace Features.PreviewHost.Common;

public partial class LoginFormPreviewViewModel() : ObservableValidator
{
    [ObservableProperty]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Provide a valid email address")]
    [NotifyDataErrorInfo]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string email = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Password is required")]
    [NotifyDataErrorInfo]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string password = string.Empty;

    [ObservableProperty]
    private LoginFormState state = LoginFormState.Empty;

    private bool CanLogin => !HasErrors;

    public Action<User>? OnLoggedIn;

    public void OnLoginEvent(LoginFormEvent e)
    {
        switch (e)
        {
            case TogglePasswordVisible:
                State = State with { IsPasswordVisible = !State.IsPasswordVisible };
                break;

            case SetAlert setAlert:
                State = State with
                {
                    AlertVisible = setAlert.Visible,
                    AlertText = setAlert.Message,
                };
                break;

            default:
                break;
        }
    }

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private void OnLogin()
    {
        ValidateAllProperties();
        if (!HasErrors)
        {
            if (Email.Equals(MockData.CORRECT_EMAIL)
                && Password.Equals(MockData.CORRECT_PASSWORD))
            {
                var user = MockData.UserDTO.ToUser() with { Email = MockData.CORRECT_EMAIL };

                StreamHelper<User?>
                    .Stream(user)
                    .Subscribe(resource =>
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            switch (resource)
                            {
                                case Resource<User?>.Loading:
                                    State = State with { IsLoading = true };
                                    break;

                                case Resource<User?>.Success:
                                    State = State with { IsLoading = false };
                                    Email = string.Empty;
                                    Password = string.Empty;
                                    OnLoggedIn?.Invoke(user);
                                    break;

                                default:
                                    break;
                            }
                        });
                    });
            }
            else
            {
                State = State with
                {
                    AlertText = StringResource.TxtWrongLoginCredentials,
                    AlertVisible = true,
                };
            }
        }
    }

    [RelayCommand]
    private void OnRegisterNow()
    {
        Debug.Print("Switching to register form");
    }
}
