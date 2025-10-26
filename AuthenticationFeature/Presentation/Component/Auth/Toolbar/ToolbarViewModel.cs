using AuthenticationFeature.Presentation.Auth;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoreUI.Local;

namespace AuthenticationFeature.Presentation.Component.Auth.Toolbar;

public partial class ToolbarViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DialogTitle))]
    private FormType formType = FormType.Login;


    public string DialogTitle =>
        FormType == FormType.Login ? StringResource.TxtLogin : StringResource.TxtRegister;

    [RelayCommand]
    private void OnRegisterNow()
        => FormType = FormType.Register;

    [RelayCommand]
    private void OnLoginNow()
        => FormType = FormType.Login;
}
