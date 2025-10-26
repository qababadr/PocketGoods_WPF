using AuthenticationFeature.Presentation.Auth;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Domain.Model;
using CoreUI.Local;
using CoreUI.Theme;

namespace Features.PreviewHost.Common;

public partial class ToolbarPreviewViewModel() : ObservableObject
{
    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private User? authenticatedUser = null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DialogTitle))]
    private FormType formType = FormType.Login;

    public string DialogTitle =>
        FormType == FormType.Login ? StringResource.TxtLogin : StringResource.TxtRegister;

    [RelayCommand]
    private void OnRegisterClick() => FormType = FormType.Register;

    [RelayCommand]
    private void OnLoginNowClick() => FormType = FormType.Login;

    public Action? OnLoggedOut;

    [RelayCommand]
    private void OnSwitchTheme()
    {
        var theme = ThemeSwitcher.GetCurrentTheme();

        switch (theme)
        {
            case ThemeDictionary.Light: ThemeSwitcher.ApplyDarkTheme(); break;
            case ThemeDictionary.Dark: ThemeSwitcher.ApplyLightTheme(); break;
        }

    }

    [RelayCommand]
    private async Task OnLogout()
    {
        await Task.Delay(1500);
        OnLoggedOut?.Invoke();
    }
}
