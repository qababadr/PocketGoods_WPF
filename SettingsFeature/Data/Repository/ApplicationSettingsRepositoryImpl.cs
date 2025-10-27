using Core.Data.Local.Database;
using Core.Data.Local.Entity;
using Core.Domain.Model;
using Microsoft.EntityFrameworkCore;
using SettingsFeature.Domain.Repository;

namespace SettingsFeature.Data.Repository;

public class ApplicationSettingsRepositoryImpl(
    PocketGoodsDatabaseContext context
) : IApplicationSettingsRepository
{
    public IObservable<AppSettings> GetApplicationSettings()
        => context.StreamAppSettings();

    public async Task SaveApplicationSettings(AppSettings settings)
    {
        AppSettingsEntity? currentSettings =
                await context.AppSettingsEntities.FirstOrDefaultAsync();

        if (currentSettings != null)
        {
            currentSettings.IsDarkMode = settings.IsDarkMode;
            currentSettings.LatestRoute = settings.LatestRoute;

            context.AppSettingsEntities.Update(currentSettings);
        }
        else
        {
            context.AppSettingsEntities.Add(
                new AppSettingsEntity
                {
                    IsDarkMode = settings.IsDarkMode,
                    LatestRoute = settings.LatestRoute,
                }
            );
        }

        await context.SaveChangesAsync();
        context.EmitAppSettingsUpdate();
    }
}
