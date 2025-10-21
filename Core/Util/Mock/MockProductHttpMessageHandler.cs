using Core.Data.Remote.DTO;
using Core.Util.Api;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Core.Util.Mock;

internal static class MockProductHttpMessageHandler
{
    internal static HttpResponseMessage PaginateProducts()
    {
        var jsonResponse = JsonSerializer.Serialize(MockData.ProductsPaginationResponse);

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(jsonResponse, Encoding.UTF8)
        };

        response.Content.Headers.ContentType
            = new MediaTypeHeaderValue("application/json");

        return response;
    }

    internal static HttpResponseMessage GetProductDetails(string path)
    {
        if (!long.TryParse(path.Split('/').LastOrDefault() ?? "0", out long productId))
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }

        ProductDTO product = MockData.SunGlassesProductResponse.Data;

        HttpResponseMessage response;

        if (product.Id == productId)
        {
            ApiResponse<ProductDTO> apiResponse = new() { Data = product };
            response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(apiResponse),
                    Encoding.UTF8
                )
            };
        }
        else
        {
            ApiResponse<ProductDTO> apiResponse = new() { Data = ProductDTO.Empty };
            response = new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(apiResponse),
                    Encoding.UTF8
                )
            };
        }

        response.Content.Headers.ContentType
            = new MediaTypeHeaderValue("application/json");

        return response;
    }

    internal static async Task<HttpResponseMessage> GetSearchSuggestions(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            Dictionary<string, string> formData =
                await ApiMockClientFactory.ReadFormDataAsync(request, cancellationToken);

            string? searchQuery = formData.GetValueOrDefault("search_query");

            if (string.IsNullOrEmpty(searchQuery))
            {
                return new HttpResponseMessage(HttpStatusCode.FailedDependency);
            }

            var suggestedProducts = MockData.SuggestedProducts(searchQuery);

            var jsonResponse = JsonSerializer.Serialize(suggestedProducts);

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse, Encoding.UTF8),
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            return response;
        }
        catch
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }
    }

    internal static async Task<HttpResponseMessage> SearchProducts(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            Dictionary<string, string> formData = await ApiMockClientFactory.ReadFormDataAsync(
                request,
                cancellationToken
            );

            string? searchQuery = formData.GetValueOrDefault("search_query");

            if (string.IsNullOrEmpty(searchQuery))
            {
                return new HttpResponseMessage(HttpStatusCode.FailedDependency);
            }

            var products = MockData.SearchPaginationResponse(searchQuery);

            var jsonResponse = JsonSerializer.Serialize(products);

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse, Encoding.UTF8),
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            return response;
        }
        catch
        {

            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }
    }
}
