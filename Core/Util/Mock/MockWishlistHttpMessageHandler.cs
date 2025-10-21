using Core.Data.Remote.DTO;
using Core.Util.Api;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Core.Util.Mock;

internal static class MockWishlistHttpMessageHandler
{
    internal static HttpResponseMessage ToggleWishlist(HttpRequestMessage request)
    {
        string? lastSegment = request.RequestUri
            ?.Segments
            .LastOrDefault()
            ?.Trim('/');

        if (!long.TryParse(lastSegment, out long productId))
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }

        string? token = ApiMockClientFactory.ReadBearerToken(request);
        string jsonResponse;
        HttpStatusCode code;

        if (string.IsNullOrEmpty(token) || token != MockData.TOKEN)
        {
            jsonResponse = JsonSerializer.Serialize(
                new ApiResponse<WishlistItemDTO[]>() { Data = [] }
            );
            code = HttpStatusCode.Unauthorized;
        }
        else
        {
            List<WishlistItemDTO> wishlist = ApiMockClientFactory.CurrentWishlist;

            int index = wishlist.FindIndex(item => item.ProductId == productId);

            long wishlistItemId;
            ProductDTO? insertedProduct;

            if (index != -1)
            {
                wishlist.RemoveAt(index);
                wishlistItemId = -1;
                insertedProduct = null;
            }
            else
            {
                ProductDTO? productDTO = MockData
                    .UserDTO
                    .Wishlist
                    .FirstOrDefault(itemDTO
                        => itemDTO.ProductId == MockData.SunGlassesProductResponse.Data.Id
                    )?.ProductDetail;

                WishlistItemDTO newItem = new()
                {
                    Id = MockData.InsertedWishlistItemId,
                    ProductId = productId,
                    ProductDetail = productDTO
                };

                wishlist.Add(newItem);
                wishlistItemId = newItem.Id;
                insertedProduct = productDTO;
            }

            ApiMockClientFactory.CurrentWishlist = wishlist;

            jsonResponse = JsonSerializer.Serialize(
                new ApiResponse<WishlistResponseDTO>()
                {
                    Data = new WishlistResponseDTO
                    {
                        InWishlist = wishlistItemId != -1,
                        WishlistItemId = wishlistItemId,
                        Product = insertedProduct
                    }
                }
            );
            code = HttpStatusCode.OK;

            var response = new HttpResponseMessage(code)
            {
                Content = new StringContent(
                    jsonResponse,
                    Encoding.UTF8,
                    new MediaTypeHeaderValue("application/json")
                ),
            };
            return response;
        }
    }
    internal static HttpResponseMessage GetEntireWishlist(HttpRequestMessage request)
    {
        string? token = ApiMockClientFactory.ReadBearerToken(request);

        string jsonResponse;
        HttpStatusCode code;

        if (string.IsNullOrEmpty(token) || token != MockData.TOKEN)
        {
            jsonResponse = JsonSerializer.Serialize(
                new ApiResponse<WishlistItemDTO[]>() { Data = [] }
            );
            code = HttpStatusCode.Unauthorized;
        }
        else
        {
            jsonResponse = JsonSerializer.Serialize(
               new ApiResponse<WishlistItemDTO[]>()
               {
                   Data = [.. ApiMockClientFactory.CurrentWishlist],
               }
           );
            code = HttpStatusCode.OK;
        }
        var response = new HttpResponseMessage(code)
        {
            Content = new StringContent(
                jsonResponse,
                Encoding.UTF8,
                new MediaTypeHeaderValue("application/json")
            ),
        };
        return response;
    }
}
