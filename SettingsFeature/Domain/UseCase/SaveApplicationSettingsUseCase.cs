using Core.Domain.Model;
using SettingsFeature.Domain.Repository;

namespace SettingsFeature.Domain.UseCase;

public sealed class SaveApplicationSettingsUseCase(IApplicationSettingsRepository repository)
{
    public async Task Invoke(AppSettings settings)
        => await repository.SaveApplicationSettings(settings);
}
