using Core.Data.Local.Entity;
using Core.Domain.Model;

namespace Core.Data.Mapper;

public static class AppSettingsEntityExtension
{
    public static AppSettings ToAppSettings(this AppSettingsEntity entity)
    {
        return new AppSettings
        {
            IsDarkMode = entity.IsDarkMode,
            LatestRoute = entity.LatestRoute
        };
    }
}

public static class AppSettingsExtension
{
    public static AppSettingsEntity ToAppSettingsEntity(this AppSettings model)
    {
        return new AppSettingsEntity
        {
            Id = 0,
            IsDarkMode = model.IsDarkMode,
            LatestRoute = model.LatestRoute
        };
    }
}