using AuthenticationFeature.Presentation.Component.Auth.Register;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Util.Api;
using Core.Util.Mock;
using CoreUI.Local;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Features.PreviewHost.Common;

public partial class RegisterFormPreviewViewModel() : ObservableValidator
{
    [ObservableProperty]
    [Required(ErrorMessage = "first and last name are required")]
    [NotifyDataErrorInfo]
    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
    private string firstAndLastName = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Email is required")]
    [NotifyDataErrorInfo]
    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
    private string email = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Password is required")]
    [NotifyDataErrorInfo]
    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
    private string password = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Password confirmation is required")]
    [NotifyDataErrorInfo]
    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
    private string passwordConfirmation = string.Empty;

    [ObservableProperty]
    private RegisterFormState state = RegisterFormState.Empty;

    private bool CanRegister => !HasErrors;

    public Action<string>? OnRegistered;

    public Action<Exception>? OnRegisterError;

    public void OnEvent(RegisterFormEvent e)
    {
        switch (e)
        {
            case TogglePasswordVisible:
                State = State with
                {
                    IsPasswordVisible = !State.IsPasswordVisible
                };
                break;

            case ToggleConfirmPasswordVisible:
                State = State with
                {
                    IsConfirmPasswordVisible = !State.IsConfirmPasswordVisible
                };
                break;

            case SetAlert setAlert:
                State = State with
                {
                    AlertVisible = setAlert.Visible,
                    AlertText = setAlert.Message,
                    AlertType = setAlert.AlertType
                };
                break;

            case OnReset:
                Reset();
                break;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRegister))]
    private async Task OnRegister()
    {
        ValidateAllProperties();
        if (!HasErrors)
        {
            await Task.Delay(1500);

            if (!Email.Equals(MockData.CORRECT_EMAIL))
            {
                OnRegistered?.Invoke("Registered");

                FirstAndLastName = string.Empty;
                Email = string.Empty;
                Password = string.Empty;
                PasswordConfirmation = string.Empty;
            }
            else
            {
                OnRegisterError?.Invoke(new ApiException(StringResource.ErrRegistration));
            }
        }
    }

    [RelayCommand]
    private static void OnLoginNow()
    {
        Debug.Print("Switching form to login");
    }

    private void Reset()
    {
        State = RegisterFormState.Empty;
    }
}
