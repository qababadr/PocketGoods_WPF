using AuthenticationFeature.Data.Repository;
using AuthenticationFeature.Domain.Repository;
using AuthenticationFeature.Domain.UseCase;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Dispatcher;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using PocketGoods.Main;
using PocketGoods.OnBoarding;
using PocketGoods.Routes;
using SettingsFeature.Data.Repository;
using SettingsFeature.Domain.Repository;
using SettingsFeature.Domain.UseCase;
using WishlistFeature.Data.Repository;
using WishlistFeature.Domain.Repository;
using WishlistFeature.Domain.UseCase;
using Xunit.Abstractions;

namespace Features.Tests.Main;

// 1. Install WinAppDriver from https://github.com/microsoft/WinAppDriver/actions.
// 2. Start WinAppDriver as administrator.
//==========================================================
// Important: After each code refactoring or fix you have to
// build entire solution
//==========================================================
public class MainViewModelTest : IntegrationTest
{
    private readonly AuthenticationUseCases authUseCases;
    private readonly AppSettingsUseCases settingsUseCases;
    private readonly WishlistUseCases wishlistUseCases;
    private readonly MainViewModel viewModel;
    private readonly IDispatcher dispatcher;

    public MainViewModelTest(ITestOutputHelper output)
        : base(output)
    {
        IAuthenticationRepository authRepository = new AuthenticationRepositoryImpl(
            apiService: apiService,
            context: context,
            cryptoService: cryptoService
        );

        authUseCases = new AuthenticationUseCases(
            getCachedAuthenticatedUser: new GetCachedAuthenticatedUserUseCase(authRepository),
            logout: new LogoutUseCase(authRepository),
            clearCachedUser: new ClearCachedUserUseCase(authRepository),
            login: new LoginUseCase(authRepository),
            register: new RegisterUseCase(authRepository),
            getAuthenticatedUser: new GetAuthenticatedUserUseCase(authRepository)
        );

        IApplicationSettingsRepository settingsRepository = new ApplicationSettingsRepositoryImpl(
            context: context
        );

        settingsUseCases = new AppSettingsUseCases(
            new GetApplicationSettingsUseCase(settingsRepository),
            new SaveApplicationSettingsUseCase(settingsRepository)
        );

        IWishlistRepository wishlistRepository = new WishlistRepositoryImpl(
            apiService: apiService,
            context: context,
            cryptoService: cryptoService
        );

        wishlistUseCases = new WishlistUseCases(
            new GetEntireWishlistUseCase(wishlistRepository),
            new ToggleWishlistUseCase(wishlistRepository)
        );

        dispatcher = new TestDispatcher();

        viewModel = new MainViewModel(
            authUseCases,
            settingsUseCases,
            wishlistUseCases,
            dispatcher
        );
    }

    [Fact]
    public async Task Test_mainViewModel_can_stream_app_settings_and_user_data()
    {
        await MockData.SeedUserData(context);
        await MockData.SeedAppSettings(context);

        cryptoService.ProtectAndSave(
            data: MockData.TOKEN,
            fileName: MockData.TOKEN_FILENAME
        );

        User correctUserData = MockData.UserDTO.ToUser();

        bool onLoadAppSettingsCalled = false;
        bool onCheckingCredentialsCalled = false;
        bool onSuccessCalled = false;

        using var doneEvent = new ManualResetEventSlim();

        viewModel.OnEvent(
           new OnLoadData(
               OnLoadApplicationSettingStarted: () =>
               {
                   Log("Loading application settings...");
                   onLoadAppSettingsCalled = true;
               },
               OnCheckingCredentialsStarted: () =>
               {
                   Log("Checking credentials...");
                   onCheckingCredentialsCalled = true;
               },
               OnAuthSuccess: (User? user) =>
               {
                   if (user != null)
                   {
                       onSuccessCalled = true;
                       user.Should().BeEquivalentTo(correctUserData);

                       Log("Done Checking credentials...");
                       doneEvent.Set();
                   }
               },
               OnAuthFailed: (Exception? exp) =>
               {
                   Log(exp?.Message ?? "error occurred");
                   doneEvent.Set();
               }
           )
       );

        bool finished = doneEvent.Wait(TimeSpan.FromSeconds(5));

        finished
            .Should()
            .BeTrue("The async stream did not complete in time");

        onLoadAppSettingsCalled.Should().BeTrue();
        onCheckingCredentialsCalled.Should().BeTrue();
        onSuccessCalled.Should().BeTrue();

        viewModel.State.IsDarkTheme.Should().BeTrue();
        viewModel
            .State
            .LatestVisitedScreen
            .Should()
            .BeOfType<HomeScreenDestination>();
    }
}
