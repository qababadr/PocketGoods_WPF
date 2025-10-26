using AuthenticationFeature.Presentation.Component.Auth.Login;
using Core.Domain.Model;
using Core.Util.Extension;
using Features.PreviewHost.Common;
using System.Windows;

namespace Features.PreviewHost.Preview.AuthenticationFeaturePreview;

/// <summary>
/// Interaction logic for LoginFormPreview.xaml
/// </summary>
public partial class LoginFormPreview : Window
{
    private readonly LoginFormPreviewViewModel viewModel = new();
    public LoginFormPreview()
    {
        InitializeComponent();
        viewModel.OnLoggedIn += OnLoggedIn;
        DataContext = viewModel;
        viewModel.ErrorsChanged += (sender, e) =>
        {
            Dispatcher.Invoke(() =>
            {
                switch (e.PropertyName)
                {
                    case nameof(viewModel.Email):
                        LoginForm.EmailErrorMessage = viewModel.GetValidationErrorMessage(
                            nameof(viewModel.Email)
                        );
                        break;

                    case nameof(viewModel.Password):
                        LoginForm.PasswordErrorMessage = viewModel.GetValidationErrorMessage(
                            nameof(viewModel.Password)
                        );
                        break;
                }
            });
        };
    }

    private void OnLoggedIn(User user)
    {
        MessageBox.Show($"User {user.Name} has logged in");
    }

    private void OnCloseClick(object sender, EventArgs e)
    {
        Preview.Close();
    }

    private void OnTogglePasswordVisible(object sender, EventArgs e)
    {
        viewModel.OnLoginEvent(new TogglePasswordVisible());
    }
}
