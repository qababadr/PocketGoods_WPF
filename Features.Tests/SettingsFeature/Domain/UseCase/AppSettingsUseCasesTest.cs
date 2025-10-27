using Core.Domain.Model;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using SettingsFeature.Data.Repository;
using SettingsFeature.Domain.Repository;
using SettingsFeature.Domain.UseCase;
using Xunit.Abstractions;

namespace Features.Tests.SettingsFeature.Domain.UseCase;

public class AppSettingsUseCasesTest : IntegrationTest
{
    private readonly AppSettingsUseCases useCases;

    public AppSettingsUseCasesTest(ITestOutputHelper output)
        : base(output)
    {
        IApplicationSettingsRepository repository = new ApplicationSettingsRepositoryImpl(
            context: context
        );

        useCases = new AppSettingsUseCases(
            new GetApplicationSettingsUseCase(repository),
            new SaveApplicationSettingsUseCase(repository)
        );
    }

    [Fact]
    public async Task Test_getApplicationSettings_useCase_should_stream_app_settings()
    {
        await MockData.SeedAppSettings(context);

        var results = new List<AppSettings>();
        var correctSettings = MockData.SavedAppSetting;

        var subscription = useCases
            .GetApplicationSettings
            .Invoke()
            .Subscribe(results.Add);

        var settings = results.FirstOrDefault();

        settings.Should().NotBeNull();
        settings.Should().BeEquivalentTo(correctSettings);

        subscription.Dispose();
    }

    [Fact]
    public async Task Test_saveApplicationSettings_should_save_app_settings()
    {
        var results = new List<AppSettings>();
        var correctSettings = new AppSettings()
        {
            IsDarkMode = true,
            LatestRoute = "HomeScreen"
        };

        try
        {
            await useCases
                .SaveApplicationSettings
                .Invoke(correctSettings);
        }
        catch (Exception exp)
        {
            Assert.Fail($"Expecting no error but got {exp.Message}");
        }

        var subscription = useCases
            .GetApplicationSettings
            .Invoke()
            .Subscribe(results.Add);

        await Task.Delay(2000);

        var settings = results.FirstOrDefault();

        settings.Should().NotBeNull();
        settings.Should().BeEquivalentTo(correctSettings);

        subscription.Dispose();
    }
}
