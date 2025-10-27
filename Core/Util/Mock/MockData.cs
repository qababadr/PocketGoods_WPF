using Core.Data.Local.Database;
using Core.Data.Mapper;
using Core.Data.Remote.DTO;
using Core.Data.Remote.DTO.Pagination;
using Core.Domain.Model;
using Core.Util.Api;
using Core.Util.Miscellaneous;

namespace Core.Util.Mock;

public static class MockData
{
    public const string TOKEN = "28|zzpMGvjoMKDlu3PfJX7rLydMLNMtODuy3dOqjoqRea0ca3fe";
    public const string TOKEN_FILENAME = "mock_filename.bin";

    public const string CORRECT_EMAIL = "email@email.email";
    public const string CORRECT_PASSWORD = "Password@1";

    public const string PreviewImage
        = $"{Constant.HOST}/media/5/conversions/headphones-814055_1280image-by-stephanie-robertson-from-pixabay-thumbnail.jpg";

    public const string OriginalImage =
                                $"{Constant.HOST}/media/5/headphones-814055_1280image-by-stephanie-robertson-from-pixabay.jpg";

    public static string[] CarouselImages => SunGlassesProductResponse
        .Data
        .ToProduct()
        .OriginalUrls;

    public static UserDTO UserDTO = new()
    {
        Id = 6,
        Name = "badr qaba",
        Email = "backupbadr@gmail.com",
        EmailVerifiedAt = null,
        Wishlist =
        [
            new WishlistItemDTO
            {
                Id = 7,
                ProductId = 3,
                ProductDetail = new ProductDTO
                {
                    Id = 3,
                    Title = "Headphones",
                    Category = "Electronics",
                    Price = 129.99,
                    Quantity = 150,
                    Description = "Noise-cancelling over-ear headphones.",
                    Media =
                    [
                        new ImageDTO
                        {
                            UUID = "eebfe1cc-2891-4bec-91ce-74def6c7a98d",
                            Filename =
                                "headphones-814055_1280image-by-stephanie-robertson-from-pixabay.jpg",
                            Preview =
                                $"{Constant.HOST}/media/5/conversions/headphones-814055_1280image-by-stephanie-robertson-from-pixabay-thumbnail.jpg",
                            Original =
                                $"{Constant.HOST}/media/5/headphones-814055_1280image-by-stephanie-robertson-from-pixabay.jpg",
                        },
                        new ImageDTO
                        {
                            UUID = "d6c9ca2a-e300-4231-9278-70693694fce4",
                            Filename = "image-by-dmitrijs-bojarovs-from-pixabay.jpg",
                            Preview =
                                $"{Constant.HOST}/media/6/conversions/image-by-dmitrijs-bojarovs-from-pixabay-thumbnail.jpg",
                            Original =
                                $"{Constant.HOST}/media/6/image-by-dmitrijs-bojarovs-from-pixabay.jpg",
                        },
                    ],
                },
            },
            new WishlistItemDTO
            {
                Id = 12,
                ProductId = 1,
                ProductDetail = new ProductDTO
                {
                    Id = 1,
                    Title = "Sunglasses",
                    Category = "Accessories",
                    Price = 20.99,
                    Quantity = 100,
                    Description = "Stylish sunglasses for a sunny day.",
                    Media =
                    [
                        new ImageDTO
                        {
                            UUID = "9837ee14-758a-4052-97cd-83c9ee4c2fdc",
                            Filename =
                                "aviator-sunglasses-2592111_1280_image-by-sandeep-handa-from-pixabay.jpg",
                            Preview =
                                $"{Constant.HOST}/media/1/conversions/aviator-sunglasses-2592111_1280_image-by-sandeep-handa-from-pixabay-thumbnail.jpg",
                            Original =
                                $"{Constant.HOST}/media/1/aviator-sunglasses-2592111_1280_image-by-sandeep-handa-from-pixabay.jpg",
                        },
                        new ImageDTO
                        {
                            UUID = "48423fd0-5b18-4604-846f-3c9e72d19056",
                            Filename =
                                "sunglasses-178151_1280image-by-pawet-ludzinski-from-pixabay.jpg",
                            Preview =
                                $"{Constant.HOST}/media/2/conversions/sunglasses-178151_1280image-by-pawet-ludzinski-from-pixabay-thumbnail.jpg",
                            Original =
                                $"{Constant.HOST}/media/2/sunglasses-178151_1280image-by-pawet-ludzinski-from-pixabay.jpg",
                        },
                    ],
                },
            },
        ],
    };

    public static PaginationResponseDTO<ProductPreviewDTO> ProductsPaginationResponse = new PaginationResponseDTO<ProductPreviewDTO>
    {
        Data =
    [
        new ProductPreviewDTO
        {
            Id = 1,
            Title = "Sunglasses",
            Category = "Accessories",
            Price = 20.99,
            Thumbnail = $"{Constant.HOST}/media/1/conversions/aviator-sunglasses-2592111_1280_image-by-sandeep-handa-from-pixabay-thumbnail.jpg"
        },
        new ProductPreviewDTO
        {
            Id = 2,
            Title = "Parfum",
            Category = "Beauty",
            Price = 49.99,
            Thumbnail = $"{Constant.HOST}/media/3/conversions/fragonard-1007437_1280image-by-nathaly-durepaire-from-pixabay-thumbnail.jpg"
        },
        new ProductPreviewDTO
        {
            Id = 3,
            Title = "Headphones",
            Category = "Electronics",
            Price = 129.99,
            Thumbnail = $"{Constant.HOST}/media/5/conversions/headphones-814055_1280image-by-stephanie-robertson-from-pixabay-thumbnail.jpg"
        },
        new ProductPreviewDTO
        {
            Id = 4,
            Title = "Makeup",
            Category = "Beauty",
            Price = 19.99,
            Thumbnail = $"{Constant.HOST}/media/7/conversions/image-by-aerngaoey-from-pixabay-thumbnail.jpg"
        },
        new ProductPreviewDTO
        {
            Id = 5,
            Title = "Wrist Watch",
            Category = "Accessories",
            Price = 149.99,
            Thumbnail = $"{Constant.HOST}/media/9/conversions/image-by-emamul-andalib-from-pixabay-thumbnail.jpg"
        },
        new ProductPreviewDTO
        {
            Id = 6,
            Title = "Coffee",
            Category = "Grocery",
            Price = 9.99,
            Thumbnail = $"{Constant.HOST}/media/11/conversions/coffee-5568374-1280-thumbnail.jpg"
        },
        new ProductPreviewDTO
        {
            Id = 7,
            Title = "Lipstick",
            Category = "Beauty",
            Price = 24.99,
            Thumbnail = $"{Constant.HOST}/media/13/conversions/image-by-steve-jang-from-pixabay-thumbnail.jpg"
        },
        new ProductPreviewDTO
        {
            Id = 8,
            Title = "Microphone",
            Category = "Electronics",
            Price = 79.99,
            Thumbnail = $"{Constant.HOST}/media/15/conversions/image-by-la88au88ra-from-pixabay-thumbnail.jpg"
        },
        new ProductPreviewDTO
        {
            Id = 9,
            Title = "Washing Machine Liquid",
            Category = "Home",
            Price = 7.99,
            Thumbnail = $"{Constant.HOST}/media/17/conversions/image-by-martins2018-from-pixabay-thumbnail.jpg"
        }
    ],
        Links = new PaginationLinksDTO
        {
            First = $"{Constant.HOST}/api/products?page=1",
            Last = $"{Constant.HOST}/api/products?page=2",
            Next = $"{Constant.HOST}/api/products?page=2",
            Prev = null
        },
        Meta = new PaginationMetaDTO
        {
            CurrentPage = 1,
            From = 1,
            LastPage = 2,
            Path = $"{Constant.HOST}/api/products",
            PerPage = 9,
            To = 9,
            Total = 12
        }
    };

    public static WishlistItem WishlistItemPreview = UserDTO.Wishlist[1].ToWishlistItem();

    public static ApiResponse<List<ProductPreviewDTO>> SuggestedProducts(string query)
    {
        var filtered = ProductsPaginationResponse.Data
            .Where(p => p.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return new ApiResponse<List<ProductPreviewDTO>> { Data = filtered };
    }

    public static PaginationResponseDTO<ProductPreviewDTO> SearchPaginationResponse(string query)
    {
        var filtered = ProductsPaginationResponse.Data
            .Where(p => p.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        return new PaginationResponseDTO<ProductPreviewDTO>
        {
            Data = filtered,
            Links = ProductsPaginationResponse.Links,
            Meta = ProductsPaginationResponse.Meta with { Total = filtered.Length }
        };
    }


    public static readonly long InsertedWishlistItemId = 13;

    public static readonly AppSettings SavedAppSetting = new AppSettings
    {
        IsDarkMode = true,
        LatestRoute = "home"
    };

    public static ApiResponse<ProductDTO> SunGlassesProductResponse = new ApiResponse<ProductDTO>
    {
        Data = new ProductDTO
        {
            Id = 1,
            Title = "Sunglasses",
            Category = "Accessories",
            Price = 20.99,
            Quantity = 100,
            Description = "Stylish sunglasses for a sunny day.",
            Media =
       [
           new ImageDTO
            {
                UUID = "9837ee14-758a-4052-97cd-83c9ee4c2fdc",
                Filename = "aviator-sunglasses-2592111_1280_image-by-sandeep-handa-from-pixabay.jpg",
                Preview = $"{Constant.HOST}/media/1/conversions/aviator-sunglasses-2592111_1280_image-by-sandeep-handa-from-pixabay-thumbnail.jpg",
                Original = $"{Constant.HOST}/media/1/aviator-sunglasses-2592111_1280_image-by-sandeep-handa-from-pixabay.jpg"
            },
            new ImageDTO
            {
                UUID = "48423fd0-5b18-4604-846f-3c9e72d19056",
                Filename = "sunglasses-178151_1280image-by-pawet-ludzinski-from-pixabay.jpg",
                Preview = $"{Constant.HOST}/media/2/conversions/sunglasses-178151_1280image-by-pawet-ludzinski-from-pixabay-thumbnail.jpg",
                Original = $"{Constant.HOST}/media/2/sunglasses-178151_1280image-by-pawet-ludzinski-from-pixabay.jpg"
            }
       ]
        }
    };

    public static async Task SeedAppSettings(PocketGoodsDatabaseContext context)
    {
        await context
            .AppSettingsEntities
            .AddAsync(SavedAppSetting.ToAppSettingsEntity());

        await context.SaveChangesAsync();
    }

    public static async Task SeedUserData(PocketGoodsDatabaseContext context)
    {
        UserDTO userDTO = UserDTO;

        await context.UserEntities.AddAsync(userDTO.ToUserEntity());

        foreach (WishlistItemDTO item in userDTO.Wishlist)
        {
            ProductDTO? productDetail = item.ProductDetail;
            if (productDetail != null)
            {
                await context.ProductEntities.AddAsync(
                    productDetail.ToProductEntity()
                );

                foreach (ImageDTO imageDTO in productDetail.Media)
                {
                    await context.ImageEntities.AddAsync(
                        imageDTO.ToImageEntity(productId: productDetail.Id)
                    );
                }
            }
            await context.WishlistItemEntities.AddAsync(
                item.ToWishlistItemEntity(userId: userDTO.Id)
            );
        }

        await context.SaveChangesAsync();
    }

    public static ApiResponse<string?> RegisterResponse(
        string fullName,
        string email,
        string password,
        string passwordConfirmation
    )
    {
        var isValid = !string.IsNullOrWhiteSpace(fullName)
                      && !string.IsNullOrWhiteSpace(email)
                      && password == passwordConfirmation;

        return new ApiResponse<string?> { Data = isValid ? "Registered" : null };
    }

    public static ApiResponse<UserDTO?> AuthenticatedUserResponse(bool hasCorrectToken)
    {
        return new ApiResponse<UserDTO?> { Data = hasCorrectToken ? UserDTO : null };
    }

    public static ApiResponse<bool?> LogoutResponse(bool hasCorrectToken)
    {
        return new ApiResponse<bool?> { Data = hasCorrectToken ? true : null };
    }

    public static readonly ApiResponse<LoginResponseDTO> LoginResponse = new()
    {
        Data = new LoginResponseDTO
        {
            User = UserDTO,
            Token = TOKEN
        }
    };
}
