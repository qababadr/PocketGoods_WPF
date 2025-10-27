using Core.Data.Local.Entity;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Api;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using WishlistFeature.Data.Repository;
using WishlistFeature.Domain.Repository;
using WishlistFeature.Domain.UseCase;
using Xunit.Abstractions;

namespace Features.Tests.WishlistFeatureTests.Domain.UseCase;

public class WishlistUseCasesTest : IntegrationTest, IDisposable
{
    private readonly WishlistUseCases useCases;

    public WishlistUseCasesTest(ITestOutputHelper output)
        : base(output)
    {
        IWishlistRepository repository = new WishlistRepositoryImpl(
            apiService: apiService,
            context: context,
            cryptoService: cryptoService
        );

        useCases = new WishlistUseCases(
            new GetEntireWishlistUseCase(repository),
            new ToggleWishlistUseCase(repository)
        );
    }

    public void Dispose()
    {
        ApiMockClientFactory.CurrentWishlist =
            [.. MockData.UserDTO.Wishlist];
    }

    [Fact]
    public async Task Test_toggleWishlist_useCase_should_remove_product_from_user_wishlist()
    {
        long productId = MockData.SunGlassesProductResponse.Data.Id;
        long userId = MockData.UserDTO.Id;

        await MockData.SeedUserData(context);

        UserEntity? cachedUser = await context
            .UserEntities.Include(u => u.Wishlist)
            .ThenInclude(wi => wi.Product)
            .ThenInclude(p => p.Media)
            .FirstOrDefaultAsync();

        if (cachedUser == null)
            Assert.Fail("Missing cached user");

        cryptoService.ProtectAndSave(
            data: MockData.TOKEN,
            fileName: MockData.TOKEN_FILENAME
        );

        bool productIdExist = cachedUser
            .Wishlist
            .Any(wi => wi.ProductId == productId);

        productIdExist.Should().BeTrue();

        long insertedId = await useCases
            .ToggleWishlist
            .Invoke(productId, userId);

        insertedId.Should().Be(-1);

        UserEntity? newCachedUserData = await context
            .UserEntities.Include(u => u.Wishlist)
            .ThenInclude(wi => wi.Product)
            .ThenInclude(p => p.Media)
            .FirstOrDefaultAsync();

        if (newCachedUserData == null)
            Assert.Fail("Missing cached user");

        bool inWishlist = newCachedUserData
            .Wishlist
            .Any(wi => wi.ProductId == productId);

        inWishlist.Should().BeFalse();
    }

    [Fact]
    public async Task Test_toggleWishlist_should_add_product_from_user_wishlist()
    {
        long productId = MockData.SunGlassesProductResponse.Data.Id;
        long userId = MockData.UserDTO.Id;

        await MockData.SeedUserData(context);

        UserEntity? cachedUser = await context
            .UserEntities.Where(u => u.Id == userId)
            .Include(u => u.Wishlist)
            .ThenInclude(wi => wi.Product)
            .ThenInclude(p => p.Media)
            .FirstOrDefaultAsync();

        if (cachedUser == null)
            Assert.Fail("Missing cached user");

        cryptoService.ProtectAndSave(data: MockData.TOKEN, fileName: MockData.TOKEN_FILENAME);

        bool productIdExist = cachedUser.Wishlist.Any(wi => wi.ProductId == productId);
        productIdExist.Should().BeTrue();

        long insertedId = await useCases
            .ToggleWishlist
            .Invoke(productId, userId);

        insertedId.Should().Be(-1);

        UserEntity? newCachedUserData = await context
            .UserEntities.Include(u => u.Wishlist)
            .ThenInclude(wi => wi.Product)
            .ThenInclude(p => p.Media)
            .FirstOrDefaultAsync();

        if (newCachedUserData == null)
            Assert.Fail("Missing cached user");

        bool inWishlist = newCachedUserData
            .Wishlist
            .Any(wi => wi.ProductId == productId);

        inWishlist.Should().BeFalse();

        insertedId = await useCases
            .ToggleWishlist
            .Invoke(productId, userId);

        insertedId.Should().Be(MockData.InsertedWishlistItemId);

        UserEntity? finalCachedUserData = await context
            .UserEntities.Where(u => u.Id == userId)
            .Include(u => u.Wishlist)
            .ThenInclude(wi => wi.Product)
            .ThenInclude(p => p.Media)
            .FirstOrDefaultAsync();

        if (finalCachedUserData == null)
            Assert.Fail("Missing cached user");

        inWishlist = finalCachedUserData
            .Wishlist
            .Any(wi => wi.ProductId == productId);

        inWishlist.Should().BeTrue();
    }

    [Fact]
    public async Task Test_toggleWishlist_should_throw_error_when_user_is_not_authenticated()
    {
        long productId = MockData.SunGlassesProductResponse.Data.Id;
        long userId = MockData.UserDTO.Id;

        await MockData.SeedUserData(context);

        UserEntity? cachedUser = await context
            .UserEntities.Where(u => u.Id == userId)
            .Include(u => u.Wishlist)
            .ThenInclude(wi => wi.Product)
            .ThenInclude(p => p.Media)
            .FirstOrDefaultAsync();

        if (cachedUser == null)
            Assert.Fail("Missing cached user");


        try
        {
            _ = await useCases
                .ToggleWishlist
                .Invoke(productId, userId);

            Assert.Fail("Expecting error but got success");
        }
        catch (Exception exp)
        {
            exp.Should().BeOfType<ApiException>();
            exp.Message.Should().Be("Invalid token");
        }
    }

    [Fact]
    public async Task Test_getEntireWishlist_should_get_the_entire_user_wishlist_with_images()
    {
        long userId = MockData.UserDTO.Id;

        cryptoService.ProtectAndSave(
            data: MockData.TOKEN,
            fileName: MockData.TOKEN_FILENAME
        );

        var results = new List<Resource<WishlistItem[]>>();

        WishlistItem[] correctUserData
            = [.. MockData.UserDTO.ToUser().Wishlist];

        await MockData.SeedUserData(context);

        UserEntity? cachedUser = await context
            .UserEntities.Where(u => u.Id == userId)
            .Include(u => u.Wishlist)
            .ThenInclude(wi => wi.Product)
            .ThenInclude(p => p.Media)
            .FirstOrDefaultAsync();

        if (cachedUser == null)
            Assert.Fail("Missing cached user");

        try
        {
            WishlistItem[] wishlist = await useCases
                .GetEntireWishlist
                .Invoke();

            wishlist.Should().NotBeEmpty();

            wishlist.Should().BeEquivalentTo(correctUserData);

            WishlistItem[] cachedWishlist = [.. cachedUser
                .Wishlist
                .Select(wi => wi.ToWishlistItem())];

            wishlist.Should().BeEquivalentTo(cachedWishlist);
        }
        catch (Exception exp)
        {
            Assert.Fail(exp.Message);
        }
    }
}
