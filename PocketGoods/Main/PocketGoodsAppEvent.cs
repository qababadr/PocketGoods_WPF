using Core.Domain.Model;
using PocketGoods.Routes;

namespace PocketGoods.OnBoarding;

public abstract record PocketGoodsAppEvent;

public record OnLoadData(
    Action OnLoadApplicationSettingStarted,
    Action OnCheckingCredentialsStarted,
    Action<User?> OnAuthSuccess,
    Action<Exception?> OnAuthFailed,
    Action<bool>? OnThemeLoaded = null,
    Action<Destination>? OnLatestDetinationLoaded = null
) : PocketGoodsAppEvent;

public record AuthCheck(Action OnUnAuthenticated) : PocketGoodsAppEvent;
public record OnSetUserId(long? UserId) : PocketGoodsAppEvent;
public record OnSetCurrentDestination(Destination Destination) : PocketGoodsAppEvent;

