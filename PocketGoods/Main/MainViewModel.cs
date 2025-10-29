using AuthenticationFeature.Domain.UseCase;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Domain.Model;
using Core.Util.Api;
using Core.Util.Dispatcher;
using CoreUI.Theme;
using PocketGoods.OnBoarding;
using PocketGoods.Routes;
using SettingsFeature.Domain.UseCase;
using System.Reactive.Linq;
using WishlistFeature.Domain.UseCase;

namespace PocketGoods.Main;

public partial class MainViewModel(
    AuthenticationUseCases authenticationUseCases,
    AppSettingsUseCases appSettingsUseCases,
    WishlistUseCases wishlistUseCases,
    IDispatcher dispatcher
) : ObservableObject
{
    [ObservableProperty]
    private long? userId = null;

    [ObservableProperty]
    private PocketGoodsAppState state = PocketGoodsAppState.Empty;

    private readonly AuthenticationUseCases authenticationUseCases = authenticationUseCases;
    private readonly AppSettingsUseCases appSettingsUseCases = appSettingsUseCases;
    private readonly WishlistUseCases wishlistUseCases = wishlistUseCases;
    private readonly IDispatcher dispatcher = dispatcher;

    private IDisposable settingsSubscription = null!;
    private IDisposable userDataSubscription = null!;

    private bool authSuccessTrigeredFlag = false;
    private bool authFailedTrigeredFlag = false;

    public Action? OnUnAuthenticated;
    public Action? OnProductAddedToWishlist;
    public Action? OnProductRemovedFromWishlist;

    public void OnEvent(PocketGoodsAppEvent e)
    {
        switch (e)
        {
            case OnLoadData loadData:
                OnLoadData(
                    loadData.OnLoadApplicationSettingStarted,
                    loadData.OnCheckingCredentialsStarted,
                    loadData.OnAuthSuccess,
                    loadData.OnAuthFailed,
                    loadData.OnThemeLoaded,
                    loadData.OnLatestDetinationLoaded
                );
                break;

            case AuthCheck authCheck:
                AuthCheck(authCheck.OnUnAuthenticated);
                break;

            case OnSetUserId onSetUserId:
                UserId = onSetUserId.UserId;
                break;

            case OnSetCurrentDestination onSetCurrentDestination:
                OnSetCurrentDestination(onSetCurrentDestination.Destination);
                break;
        }
    }

    private void OnSetCurrentDestination(Destination destination)
    {
        dispatcher.InvokeAsync(async () =>
        {
            try
            {
                await appSettingsUseCases
                .SaveApplicationSettings
                .Invoke(new AppSettings
                {
                    IsDarkMode = State.IsDarkTheme,
                    LatestRoute = destination.Route
                });
            }
            finally
            {
                State = State with
                {
                    LatestVisitedScreen = destination
                };
            }
        });
    }

    private void AuthCheck(Action onUnAuthenticated)
    {
        userDataSubscription = authenticationUseCases
            .GetAuthenticatedUser.Invoke()
            .Subscribe(resource =>
            {
                dispatcher.InvokeAsync(async () =>
                {
                    switch (resource)
                    {
                        case Resource<User?>.Error:
                            await authenticationUseCases.ClearCachedUser.Invoke();
                            onUnAuthenticated();
                            break;

                        default:
                            break;
                    }
                });
            });
    }

    private void OnLoadData(
        Action onLoadApplicationSettingStarted,
        Action onCheckingCredentialsStarted,
        Action<User?> onAuthSuccess,
        Action<Exception?> onAuthFailed,
        Action<bool>? onThemeLoaded = null,
        Action<Destination>? onLatestDetinationLoaded = null
    )
    {
        settingsSubscription?.Dispose();
        userDataSubscription?.Dispose();

        settingsSubscription = Observable
            .Defer(() =>
            {
                onLoadApplicationSettingStarted.Invoke();
                return appSettingsUseCases
                .GetApplicationSettings
                .Invoke();
            })
            .Subscribe(settings =>
            {
                var isDark = settings.IsDarkMode;
                var destination =
                    Destination.TryParse(settings.LatestRoute ?? "") ?? new HomeScreenDestination();

                onThemeLoaded?.Invoke(isDark);
                onLatestDetinationLoaded?.Invoke(destination);

                dispatcher.Invoke(() =>
                {
                    State = State with
                    {
                        IsDarkTheme = isDark,
                        LatestVisitedScreen = destination
                    };
                });
            });

        userDataSubscription = authenticationUseCases
            .GetAuthenticatedUser
            .Invoke()
            .Subscribe(resource =>
            {
                dispatcher.InvokeAsync(async () =>
                {
                    switch (resource)
                    {
                        case Resource<User?>.Loading:
                            onCheckingCredentialsStarted();
                            break;

                        case Resource<User?>.Success:
                            if (!authSuccessTrigeredFlag)
                            {
                                authSuccessTrigeredFlag = true;
                                onAuthSuccess(resource.Data);
                            }
                            UserId = resource.Data?.Id;
                            break;

                        case Resource<User?>.Error:
                            await authenticationUseCases
                            .ClearCachedUser
                            .Invoke();

                            if (!authFailedTrigeredFlag)
                            {
                                authFailedTrigeredFlag = true;
                                onAuthFailed(resource.Exception);
                            }
                            break;

                        default:
                            break;
                    }
                });
            });
    }

    [RelayCommand]
    private async Task OnToggleWishlist(long? productId)
    {
        if (productId == null)
            return;

        if (UserId == null)
        {
            OnUnAuthenticated?.Invoke();
            return;
        }

        try
        {
            long insertedWishlistItemId = await wishlistUseCases.ToggleWishlist.Invoke(
                productId.Value,
                UserId.Value
            );

            if (insertedWishlistItemId == -1)
                OnProductRemovedFromWishlist?.Invoke();

            else
                OnProductAddedToWishlist?.Invoke();
        }
        catch
        {
            OnUnAuthenticated?.Invoke();
        }
    }

    [RelayCommand]
    private async Task OnSwitchTheme()
    {
        try
        {
            ThemeDictionary theme = ThemeSwitcher.GetCurrentTheme();
            bool isDarkTheme = false;

            switch (theme)
            {
                case ThemeDictionary.Light:
                    ThemeSwitcher.ApplyDarkTheme();
                    isDarkTheme = true;
                    break;

                case ThemeDictionary.Dark:
                    ThemeSwitcher.ApplyLightTheme();
                    isDarkTheme = false;
                    break;
            }

            await appSettingsUseCases
                .SaveApplicationSettings
                .Invoke(
                new AppSettings
                {
                    IsDarkMode = isDarkTheme,
                    LatestRoute = State.LatestVisitedScreen.Route,
                }
            );

            State = State with { IsDarkTheme = isDarkTheme };
        }
        catch { }
    }

    ~MainViewModel()
    {
        settingsSubscription?.Dispose();
        userDataSubscription?.Dispose();
    }
}
