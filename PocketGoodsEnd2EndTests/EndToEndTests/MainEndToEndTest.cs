using CoreUI.Local;
using CoreUI.Util;
using FluentAssertions;
using PocketGoodsEnd2EndTests.Robot;
using Xunit.Abstractions;

namespace PocketGoodsEnd2EndTests.EndToEndTests;

public sealed class MainEndToEndTest(
    ITestOutputHelper output
) : EndToEndTest(output), IDisposable
{
    private SplashScreenRobot? _splashScreenRobot;
    private ProductRobot? _productRobot;
    private AuthenticationRobot? _authenticationRobot;

    public void Dispose() => CloseApplication();

    [Fact]
    public void Test_splashScreen_should_be_invisible_when_done_loading()
    {
        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);

        _splashScreenRobot
            .HasPassedSplashScreenScene()
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Test_HomeScreen_should_have_list_of_products()
    {
        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _productRobot = new ProductRobot(Driver);

        _splashScreenRobot
           .HasPassedSplashScreenScene()
           .Should()
           .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _productRobot
            .HasListOfProducts()
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Test_can_navigate_to_product_detail()
    {
        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _productRobot = new ProductRobot(Driver);

        _splashScreenRobot
           .HasPassedSplashScreenScene()
           .Should()
           .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _productRobot.CanNavigateToProductFromList();
    }

    [Fact]
    public void Test_authenticated_user_can_switch_theme()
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
            .UserHasSwitchedToDarkTheme()
            .Should()
            .BeTrue();
    }
}
