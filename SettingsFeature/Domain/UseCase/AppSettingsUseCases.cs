namespace SettingsFeature.Domain.UseCase;

public sealed class AppSettingsUseCases(
    GetApplicationSettingsUseCase getApplicationSettings,
    SaveApplicationSettingsUseCase saveApplicationSettings
)
{
    public GetApplicationSettingsUseCase GetApplicationSettings { get; } = getApplicationSettings;

    public SaveApplicationSettingsUseCase SaveApplicationSettings { get; } =
        saveApplicationSettings;
}
