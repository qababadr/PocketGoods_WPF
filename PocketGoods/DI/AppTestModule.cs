using AuthenticationFeature.Data.Repository;
using AuthenticationFeature.Domain.Repository;
using AuthenticationFeature.Domain.UseCase;
using AuthenticationFeature.Presentation.Component.Auth;
using AuthenticationFeature.Presentation.Component.Auth.Login;
using AuthenticationFeature.Presentation.Component.Auth.Register;
using AuthenticationFeature.Presentation.Component.Auth.Toolbar;
using Core.Data.Local.Database;
using Core.DI.Container;
using Core.Util.Api;
using Core.Util.Crypto;
using Core.Util.Dispatcher;
using Core.Util.Miscellaneous;
using Core.Util.Mock;
using CoreUI.Component.Snackbar;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PocketGoods.Main;
using PocketGoods.SplashScreen;
using ProductFeature.Data.Repository;
using ProductFeature.Domain.Repository;
using ProductFeature.Domain.UseCase;
using ProductFeature.Presentation.Screen;
using SettingsFeature.Data.Repository;
using SettingsFeature.Domain.Repository;
using SettingsFeature.Domain.UseCase;
using WishlistFeature.Data.Repository;
using WishlistFeature.Domain.Repository;
using WishlistFeature.Domain.UseCase;
using WishlistFeature.Presentation.Screen;

namespace PocketGoods.DI;

public sealed class AppTestModule : IDIModule
{
    private SqliteConnection? _connection;

    public void Install()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<PocketGoodsDatabaseContext>()
            .UseSqlite(_connection)
            .Options;

        AppContainer
            .Shared
            .RegisterAsSingleton(provider => new PocketGoodsDatabaseContext(options));

        AppContainer
            .Shared
            .RegisterAsSingleton(provider => new ApiServiceBuilder()
            .BaseUrl(Constant.API_BASE_URL)
            .SetClient(ApiMockClientFactory.Create())
            .WithLogger()
            .Build());

        AppContainer
            .Shared
            .RegisterAsSingleton<ICryptoService>(provider => new MockCryptoService());

        AppContainer
            .Shared
            .RegisterAsSingleton<IDispatcher, DispatcherImpl>();

        AppContainer
            .Shared.
            RegisterAsTransient<IProductRepository, ProductRepositoryImpl>();

        AppContainer
            .Shared
            .RegisterAsTransient(ProvideProductsUseCases);

        AppContainer
            .Shared
            .RegisterAsTransient<
            IAuthenticationRepository,
            AuthenticationRepositoryImpl>();

        AppContainer
            .Shared
            .RegisterAsTransient(ProvideAuthenticationUseCases);

        AppContainer
            .Shared
            .RegisterAsTransient<IWishlistRepository, WishlistRepositoryImpl>();

        AppContainer
            .Shared
            .RegisterAsTransient(ProvideWishlistUseCases);

        AppContainer
            .Shared
            .RegisterAsTransient<
            IApplicationSettingsRepository,
            ApplicationSettingsRepositoryImpl>();

        AppContainer
            .Shared
            .RegisterAsTransient(ProvideAppSettingsUseCases);

        AppContainer
            .Shared
            .RegisterAsSingleton<SnackbarController>();

        AppContainer
            .Shared
            .RegisterAsSingleton<ProductViewModel>();

        AppContainer
            .Shared
            .RegisterAsTransient<WishlistManagerViewModel>();

        AppContainer
            .Shared
            .RegisterAsSingleton<AuthViewModel>();

        AppContainer
            .Shared
            .RegisterAsTransient<LoginFormViewModel>();

        AppContainer
            .Shared
            .RegisterAsTransient<RegisterFormViewModel>();

        AppContainer
            .Shared
            .RegisterAsSingleton<ToolbarViewModel>();

        AppContainer
            .Shared
            .RegisterAsSingleton<SplashScreenWindow>();

        AppContainer
            .Shared.
            RegisterAsSingleton<MainViewModel>();

        AppContainer
            .Shared
            .RegisterAsSingleton<MainWindow>();
    }

    private static ProductUseCases ProvideProductsUseCases(IServiceProvider provider)
    {
        IProductRepository productRepository = provider.GetRequiredService<IProductRepository>();
        return new ProductUseCases(
            GetProducts: new GetProductsUseCase(repository: productRepository),
            GetProduct: new GetProductUseCase(repository: productRepository),
            GetSuggestedProducts: new GetSuggestedProductsUseCase(repository: productRepository),
            SearchProducts: new SearchProductsUseCase(repository: productRepository)
        );
    }

    private static AuthenticationUseCases ProvideAuthenticationUseCases(IServiceProvider provider)
    {
        IAuthenticationRepository repository =
            provider.GetRequiredService<IAuthenticationRepository>();
        return new AuthenticationUseCases(
            getCachedAuthenticatedUser: new GetCachedAuthenticatedUserUseCase(repository),
            logout: new LogoutUseCase(repository),
            clearCachedUser: new ClearCachedUserUseCase(repository),
            login: new LoginUseCase(repository),
            register: new RegisterUseCase(repository),
            getAuthenticatedUser: new GetAuthenticatedUserUseCase(repository)
        );
    }

    private static WishlistUseCases ProvideWishlistUseCases(IServiceProvider provider)
    {
        IWishlistRepository repository = provider.GetRequiredService<IWishlistRepository>();
        return new WishlistUseCases(
            new GetEntireWishlistUseCase(repository),
            new ToggleWishlistUseCase(repository)
        );
    }

    private static AppSettingsUseCases ProvideAppSettingsUseCases(IServiceProvider provider)
    {
        IApplicationSettingsRepository repository =
            provider.GetRequiredService<IApplicationSettingsRepository>();
        return new AppSettingsUseCases(
            new GetApplicationSettingsUseCase(repository),
            new SaveApplicationSettingsUseCase(repository)
        );
    }
}
