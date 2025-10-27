using Core.DI.Container;
using Microsoft.Extensions.DependencyInjection;
using SettingsFeature.Data.Repository;
using SettingsFeature.Domain.Repository;
using SettingsFeature.Domain.UseCase;

namespace SettingsFeature.Data.DI;

public sealed class ApplicationSettingsFeatureDomainModule : IDIModule
{
    public void Install()
    {
        AppContainer
            .Shared
            .RegisterAsTransient<IApplicationSettingsRepository, ApplicationSettingsRepositoryImpl>();

        AppContainer
            .Shared
            .RegisterAsTransient(ProvideAppSettingsUseCases);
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
