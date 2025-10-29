namespace PocketGoods.Routes;

public abstract record Destination(string Route, bool IsPublic)
{
    public override string ToString() => Route;

    public static Destination? TryParse(string route)
    {
        try
        {
            return route.ToDestination();
        }
        catch
        {
            return null;
        }
    }

    public string? TryGetPathValue()
    {
        int index = Route.LastIndexOf('/');
        if (index >= 0 && index < Route.Length - 1)
        {
            return Route[(index + 1)..];
        }

        return null;
    }
}


public record HomeScreenDestination()
    : Destination(Route: "home_screen", IsPublic: true);

public record ProductDetailScreenDestination(long ProductId)
    : Destination(Route: $"product_detail_screen/{ProductId}", IsPublic: true);

public record WishlistManagerScreenDestination()
    : Destination(Route: "wishlist_manager_screen", IsPublic: false);

public record ProductSearchResultScreenDestination()
    : Destination(Route: "product_search_result_screen", IsPublic: true);

public record UnAuthorizedScreenDestination()
    : Destination(Route: "unauthorized_screen", IsPublic: true);