using Core.Domain.Model;

namespace SettingsFeature.Domain.Repository;

public interface IApplicationSettingsRepository
{
    public IObservable<AppSettings> GetApplicationSettings();

    public Task SaveApplicationSettings(AppSettings settings);
}
