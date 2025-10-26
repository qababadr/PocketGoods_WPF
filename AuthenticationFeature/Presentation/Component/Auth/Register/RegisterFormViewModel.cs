using AuthenticationFeature.Domain.UseCase;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoreUI.Local;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationFeature.Presentation.Component.Auth.Register;

public partial class RegisterFormViewModel(
    AuthenticationUseCases useCases
) : ObservableValidator
{
    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
    [
        Required(
            ErrorMessageResourceName = "FullNameValidationError",
            ErrorMessageResourceType = typeof(StringResource)
        ),
        DataType(DataType.Text)
    ]
    [MinLength(
        5,
        ErrorMessageResourceName = "FullNameValidationError",
        ErrorMessageResourceType = typeof(StringResource)
    )]
    [NotifyDataErrorInfo]
    [ObservableProperty]
    private string firstAndLastName = "";

    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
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

    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
    [Required(
        ErrorMessageResourceName = "RequiredPassword",
        ErrorMessageResourceType = typeof(StringResource)
    )]
    [RegularExpression(
        @"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[a-zA-Z]).{8,}$",
        ErrorMessageResourceName = "PasswordValidationError",
        ErrorMessageResourceType = typeof(StringResource)
    )]
    [NotifyDataErrorInfo]
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterCommand))]
    private string password = "";

    [Required(
        ErrorMessageResourceName = "ConfirmPasswordValidationError",
        ErrorMessageResourceType = typeof(StringResource)
    )]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword
    {
        get => confirmPassword;
        set
        {
            if (confirmPassword != value)
            {
                OnPasswordChanging(value);
                OnPasswordChanging(default, value);
                OnPropertyChanging(ConfirmPassword);
                confirmPassword = value;
                ValidateProperty(value, nameof(ConfirmPassword));
                OnPasswordChanged(value);
                OnPasswordChanged(default, value);
                OnPropertyChanged(ConfirmPassword);
                RegisterCommand.NotifyCanExecuteChanged();
            }
        }
    }
    private string confirmPassword = string.Empty;

    [ObservableProperty]
    private RegisterFormState state = RegisterFormState.Empty;

    public bool CanRegister => !HasErrors;

    public Action<string>? OnRegistered;

    public Action<Exception>? OnRegisterFail;

    public void OnEvent(RegisterFormEvent e)
    {
        switch (e)
        {
            case TogglePasswordVisible:
                State = State with { IsPasswordVisible = !State.IsPasswordVisible };
                break;

            case ToggleConfirmPasswordVisible:
                State = State with { IsConfirmPasswordVisible = !State.IsConfirmPasswordVisible };
                break;

            case SetAlert setAlert:
                State = State with
                {
                    AlertText = setAlert.Message,
                    AlertVisible = setAlert.Visible,
                    AlertType = setAlert.AlertType,
                };
                break;

            case OnReset:
                State = RegisterFormState.Empty;
                break;

            case OnResetTextFields:
                FirstAndLastName = string.Empty;
                Email = string.Empty;
                Password = string.Empty;
                ConfirmPassword = string.Empty;
                break;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRegister))]
    private async Task OnRegister()
    {
        ValidateAllProperties();
        State = State with
        {
            AlertVisible = false,
            AlertType = RegisterAlertType.Error,
            IsLoading = true
        };

        if (!HasErrors)
        {
            try
            {
                string message = await useCases.Register.Invoke(
                    FirstAndLastName,
                    Email,
                    Password,
                    ConfirmPassword
                );

                OnRegistered?.Invoke(message);
                OnEvent(new OnResetTextFields());
            }
            catch (Exception exp)
            {
                OnRegisterFail?.Invoke(exp);
            }
            finally
            {
                State = State with
                {
                    IsLoading = false,
                    AlertVisible = true
                };
            }
        }
    }
}
