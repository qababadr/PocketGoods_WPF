using Core.Domain.Model;
using SettingsFeature.Domain.Repository;

namespace SettingsFeature.Domain.UseCase;

public sealed class GetApplicationSettingsUseCase(IApplicationSettingsRepository repository)
{
    public IObservable<AppSettings> Invoke()
        => repository.GetApplicationSettings();
}
