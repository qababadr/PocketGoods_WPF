using PocketGoods.Routes;

namespace PocketGoods.OnBoarding;

public record PocketGoodsAppState
{
    public bool IsPageLoading { get; init; } = true;
    public bool IsDarkTheme { get; init; } = false;
    public Destination LatestVisitedScreen { get; init; } = new HomeScreenDestination();
    public static PocketGoodsAppState Empty => new();
}
