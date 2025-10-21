using Core.Data.Remote.DTO;
using Core.Util.Api;
using Core.Util.Miscellaneous;
using System.Net.Http;
using System.Text.Json;

namespace Core.Util.Mock;

public class ApiMockClientFactory
{
    public static List<WishlistItemDTO> CurrentWishlist { get; set; }
        = [.. MockData.UserDTO.Wishlist];

    public static HttpClient Create(Action<string>? logger = null)
    {
        var mockHandler = new MockHttpMessageHandler
        {
            HandlerFunc = async (request, cancellationToken) =>
            {
                var path = request.RequestUri?.AbsolutePath ?? "";

                var method = request.Method.Method;

                return path switch
                {
                    string p when p.Contains("/products") && method == "GET" =>
                        MockProductHttpMessageHandler.PaginateProducts(),

                    string p when p.Contains("/product/details") && method == "GET" =>
                        MockProductHttpMessageHandler.GetProductDetails(path: path),

                    string p when p.Contains("/product/search-suggestions") && method == "POST" =>
                        await MockProductHttpMessageHandler.GetSearchSuggestions(request, cancellationToken),

                    string p when p.Contains("/product/search") && method == "POST" =>
                        await MockProductHttpMessageHandler.SearchProducts(request, cancellationToken),

                    string p when p.Contains("/login") && method == "POST" =>
                        await MockAuthenticationHttpMessageHandler.Login(request, cancellationToken),

                    string p when p.Contains("/register") && method == "PUT" =>
                        await MockAuthenticationHttpMessageHandler.Register(request, cancellationToken),

                    string p when p.Contains("/logout") && method == "GET" =>
                        MockAuthenticationHttpMessageHandler.Logout(request),

                    string p when p.Contains("/user/is-authenticated") && method == "GET" =>
                        MockAuthenticationHttpMessageHandler.IsAuthenticated(request),

                    string p when p.Contains("/wishlist/toggle") && method == "GET" =>
                        MockWishlistHttpMessageHandler.ToggleWishlist(request),

                    string p when p.Contains("/wishlist/list") && method == "GET" =>
                        MockWishlistHttpMessageHandler.GetEntireWishlist(request),

                    _ => new HttpResponseMessage(System.Net.HttpStatusCode.BadRequest)
                };
            }
        };

        var loggerHandler = new ApiServiceLogger(logger)
        {
            InnerHandler = mockHandler
        };

        return new HttpClient(loggerHandler)
        {
            BaseAddress = new Uri(Constant.API_BASE_URL)
        };
    }

    internal static async Task<Dictionary<string, string>> ReadFormDataAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (request.Content == null)
            throw new InvalidOperationException("Request content is missing.");

        var json = await JsonDocument.ParseAsync(
            await request.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken
        );

        var root = json.RootElement;
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (root.ValueKind != JsonValueKind.Object)
            throw new InvalidOperationException("Expected JSON object.");

        foreach (var property in root.EnumerateObject())
        {
            dict[property.Name] = property.Value.GetString() ?? "";
        }
        return dict;
    }

    internal static string? ReadBearerToken(HttpRequestMessage request)
    {
        var authorizationHeader = request.Headers.Authorization;

        if (
           authorizationHeader == null
           || !authorizationHeader
           .Scheme
           .Equals("Bearer", StringComparison.OrdinalIgnoreCase)
       )
        {
            throw new InvalidOperationException(
                "Authorization header is missing or not a Bearer token."
            );
        }

        return authorizationHeader.Parameter;
    }
}
