using AuthenticationFeature.Domain.UseCase;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Domain.Model;
using Core.Util.Api;

namespace AuthenticationFeature.Presentation.Component.Auth;

public partial class AuthViewModel(
    AuthenticationUseCases useCases
) : ObservableValidator
{
    [ObservableProperty]
    private User? authenticatedUser = null;

    public Action? OnLoggedOutSuccess;
    public Action? OnLogOutError;
    public Action? OnUnAuthenticated;

    private IDisposable userDataSubscription = null!;


    public void OnEvent(AuthEvent e)
    {
        switch (e)
        {
            case OnRefreshUserData onRefresh:
                OnRefresh(onRefreshFailed: onRefresh.OnRefreshFailed);
                break;

            case SetAuthenticatedUser setUser:
                OnSetAuthenticatedUser(setUser.User);
                break;
        }
    }

    [RelayCommand]
    private async Task OnLogout()
    {
        if (AuthenticatedUser == null)
            return;

        try
        {
            await useCases
                .Logout
                .Invoke(AuthenticatedUser.Id);

            OnLoggedOutSuccess?.Invoke();

            AuthenticatedUser = null;

            userDataSubscription?.Dispose();
        }
        catch
        {
            OnLogOutError?.Invoke();
        }
    }

    private void OnSetAuthenticatedUser(User? user)
    {
        AuthenticatedUser = user;
    }

    private void OnRefresh(Action onRefreshFailed)
    {
        userDataSubscription = useCases
            .GetAuthenticatedUser
            .Invoke()
            .Subscribe(resource =>
            {
                switch (resource)
                {
                    case Resource<User?>.Success success:
                        OnSetAuthenticatedUser(success.Data);
                        break;

                    case Resource<User?>.Error error:
                        onRefreshFailed?.Invoke();
                        break;
                }
            },
            error =>
            {
                onRefreshFailed?.Invoke();
            });
    }

    partial void OnAuthenticatedUserChanged(User? oldValue, User? newValue)
    {
        if (newValue == null && oldValue != null)
            OnUnAuthenticated?.Invoke();
    }
}
