using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Dispatcher;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using WishlistFeature.Data.Repository;
using WishlistFeature.Domain.Repository;
using WishlistFeature.Domain.UseCase;
using WishlistFeature.Presentation.Screen;
using Xunit.Abstractions;

namespace Features.Tests.WishlistFeatureTests.Presentation.Screen;

public class WishlistManagerViewModelTest : IntegrationTest
{
    private readonly IDispatcher dispatcher;
    private readonly WishlistUseCases useCases;
    private readonly WishlistManagerViewModel viewModel;
    private readonly WishlistItem[] correctWishlist =
    [
        .. MockData
            .LoginResponse
            .Data
            .User
            .Wishlist.Select((item) => item.ToWishlistItem()),
    ];

    public WishlistManagerViewModelTest(ITestOutputHelper output)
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

        dispatcher = new TestDispatcher();

        viewModel = new WishlistManagerViewModel(useCases, dispatcher);
    }

    [Fact]
    public async Task Test_getWishlistItems_should_get_entire_wishlist_for_the_current_user()
    {
        await MockData.SeedUserData(context);

        cryptoService.ProtectAndSave(
            data: MockData.TOKEN,
            fileName: MockData.TOKEN_FILENAME
        );

        var tcs = new TaskCompletionSource<WishlistManagerState>();

        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.State))
            {
                var state = viewModel.State;

                if (!state.IsPageLoading)
                {
                    if (state.Wishlist.Count > 0)
                        tcs.TrySetResult(state);
                }
            }
        };

        viewModel.OnEvent(e: new GetWishlistItems(() =>
        {
            Assert.Fail("Expecting no error but got one");
        }));

        var result = await Task
            .WhenAny(tcs.Task,
            Task.Delay(TimeSpan.FromSeconds(5)));

        if (result != tcs.Task)
            throw new TimeoutException("Test timed out waiting for state update");

        var finalState = await tcs.Task;

        finalState.Wishlist.Should().NotBeEmpty();
        finalState.Wishlist.Should().BeEquivalentTo(correctWishlist);
    }
}

