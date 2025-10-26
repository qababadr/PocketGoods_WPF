using AuthenticationFeature.Presentation.Component.Auth.Register;
using Core.Util.Extension;
using Features.PreviewHost.Common;
using System.ComponentModel;
using System.Windows;

namespace Features.PreviewHost.AuthenticationFeaturePreview;

/// <summary>
/// Interaction logic for RegisterFormPreview.xaml
/// </summary>
public partial class RegisterFormPreview : Window
{
    private readonly RegisterFormPreviewViewModel viewModel = new();

    public RegisterFormPreview()
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.ErrorsChanged += UpdateErrorMessage;
        viewModel.OnRegistered += OnRegistered;
        viewModel.OnRegisterError += OnRegisteredError;
    }

    private void OnRegisteredError(Exception exception)
    {
        viewModel.OnEvent(new SetAlert(exception.Message, true, RegisterAlertType.Error));
    }

    private void OnRegistered(string message)
    {
        viewModel.OnEvent(new SetAlert(message, true, RegisterAlertType.Success));
    }

    private void OnEvent(object sender, RegisterFormEvent e)
    {
        viewModel.OnEvent(e);
    }

    private void OnCloseClick(object sender, EventArgs e)
    {
        Preview.Close();
    }

    private void UpdateErrorMessage(object? sender, DataErrorsChangedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            switch (e.PropertyName)
            {
                case nameof(viewModel.FirstAndLastName):
                    RegisterForm.FullNameError = viewModel.GetValidationErrorMessage(
                        nameof(viewModel.FirstAndLastName)
                    );
                    break;

                case nameof(viewModel.Email):
                    RegisterForm.EmailError = viewModel.GetValidationErrorMessage(
                        nameof(viewModel.Email)
                    );
                    break;

                case nameof(viewModel.Password):
                    RegisterForm.PasswordError = viewModel.GetValidationErrorMessage(
                        nameof(viewModel.Password)
                    );
                    break;

                case nameof(viewModel.PasswordConfirmation):
                    RegisterForm.PasswordConfirmationError = viewModel.GetValidationErrorMessage(
                        nameof(viewModel.PasswordConfirmation)
                    );
                    break;
            }
        });
    }

    private void OnTogglePasswordVisible(object sender, EventArgs e)
    {
        viewModel.OnEvent(new TogglePasswordVisible());
    }

    private void OnToggleConfirmPasswordVisible(object sender, EventArgs e)
    {
        viewModel.OnEvent(new ToggleConfirmPasswordVisible());
    }
}
