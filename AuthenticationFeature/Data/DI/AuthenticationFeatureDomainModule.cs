using AuthenticationFeature.Data.Repository;
using AuthenticationFeature.Domain.Repository;
using AuthenticationFeature.Domain.UseCase;
using AuthenticationFeature.Presentation.Component.Auth;
using AuthenticationFeature.Presentation.Component.Auth.Login;
using AuthenticationFeature.Presentation.Component.Auth.Register;
using AuthenticationFeature.Presentation.Component.Auth.Toolbar;
using Core.DI.Container;
using Microsoft.Extensions.DependencyInjection;

namespace AuthenticationFeature.Data.DI;

public class AuthenticationFeatureDomainModule : IDIModule
{
    public void Install()
    {
        AppContainer
            .Shared
            .RegisterAsTransient<IAuthenticationRepository, AuthenticationRepositoryImpl>();

        AppContainer
            .Shared
            .RegisterAsTransient(ProvideAuthenticationUseCases);

        AppContainer
            .Shared
            .RegisterAsTransient<RegisterFormViewModel>();

        AppContainer
            .Shared
            .RegisterAsTransient<LoginFormViewModel>();

        AppContainer
            .Shared
            .RegisterAsTransient<ToolbarViewModel>();

        AppContainer
            .Shared
            .RegisterAsSingleton<AuthViewModel>();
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
}
