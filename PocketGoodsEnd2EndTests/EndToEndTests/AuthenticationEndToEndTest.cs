using CoreUI.Local;
using CoreUI.Util;
using FluentAssertions;
using PocketGoodsEnd2EndTests.Robot;
using Xunit.Abstractions;

namespace PocketGoodsEnd2EndTests.EndToEndTests;

public class AuthenticationEndToEndTest(
    ITestOutputHelper output
) : EndToEndTest(output), IDisposable
{
    private SplashScreenRobot? _splashScreenRobot;
    private AuthenticationRobot? _authenticationRobot;

    public void Dispose() => CloseApplication();

    [Fact]
    public void Test_user_should_be_able_to_login_when_providing_correct_credentials()
    {
        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _authenticationRobot = new AuthenticationRobot(Driver);

        _splashScreenRobot
            .HasPassedSplashScreenScene()
            .Should()
            .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _authenticationRobot
            .UserHasLoggedIn(
                onSwitchToAuthAccessWindow: () =>
                {
                    SwitchToWindowByTitle(UIConstants.AIAuthAccess);
                },
                onSwitchToMainWindow: () =>
                {
                    SwitchToWindowByTitle(StringResource.AppName);
                }
            )
            .Should()
            .BeTrue();

    }

    [Fact]
    public void Test_user_can_register()
    {
        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _authenticationRobot = new AuthenticationRobot(Driver);

        _splashScreenRobot
            .HasPassedSplashScreenScene()
            .Should()
            .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _authenticationRobot
            .UserHasRegistered(
                onSwitchToAuthAccessWindow: () =>
                {
                    SwitchToWindowByTitle(UIConstants.AIAuthAccess);
                }
            )
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Test_user_can_logout()
    {
        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _authenticationRobot = new AuthenticationRobot(Driver);

        _splashScreenRobot
            .HasPassedSplashScreenScene()
            .Should()
            .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _authenticationRobot
            .UserHasLoggedIn(
                onSwitchToAuthAccessWindow: () =>
                {
                    SwitchToWindowByTitle(UIConstants.AIAuthAccess);
                },
                onSwitchToMainWindow: () =>
                {
                    SwitchToWindowByTitle(StringResource.AppName);
                }
            )
            .Should()
            .BeTrue();

        _authenticationRobot.ClickOnUserMenu();

        _authenticationRobot
            .UseHasLoggedOut(
                onSwitchToMainWindow: () =>
                {
                    SwitchToWindowByTitle(StringResource.AppName);
                }
            )
            .Should()
            .BeTrue();
    }
}
