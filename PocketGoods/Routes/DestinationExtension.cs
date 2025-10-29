namespace PocketGoods.Routes;

public static class DestinationExtension
{
    public static Destination ToDestination(this string route)
    {
        if (route.Contains(new HomeScreenDestination().Route,
            StringComparison.OrdinalIgnoreCase))
            return new HomeScreenDestination();

        if (route.Contains(
                new WishlistManagerScreenDestination().Route,
                StringComparison.OrdinalIgnoreCase
            )
        )
            return new WishlistManagerScreenDestination();

        if (route.Contains(
                new ProductSearchResultScreenDestination().Route,
                StringComparison.OrdinalIgnoreCase
            )
        )
            return new ProductSearchResultScreenDestination();

        if (route.Contains(
                new UnAuthorizedScreenDestination().Route,
                StringComparison.OrdinalIgnoreCase
            )
        )
            return new UnAuthorizedScreenDestination();

        if (route.StartsWith("product_detail_screen/", StringComparison.OrdinalIgnoreCase)
            && long.TryParse(route.Split('/').Last(), out var productId))
            return new ProductDetailScreenDestination(productId);

        throw new ArgumentException(
            $"Unrecognized route: {route}",
            nameof(route)
        );
    }

}
