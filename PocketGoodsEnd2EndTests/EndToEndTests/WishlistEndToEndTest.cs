using CoreUI.Local;
using CoreUI.Util;
using FluentAssertions;
using PocketGoodsEnd2EndTests.Robot;
using Xunit.Abstractions;

namespace PocketGoodsEnd2EndTests.EndToEndTests;

public class WishlistEndToEndTest(
    ITestOutputHelper output
) : EndToEndTest(output), IDisposable
{
    private SplashScreenRobot? _splashScreenRobot;
    private AuthenticationRobot? _authenticationRobot;
    private WishlistRobot? _wishlistRobot;

    public void Dispose() => CloseApplication();

    [Fact]
    public void Test_authenticated_user_can_toggle_wishlist()
    {
        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _authenticationRobot = new AuthenticationRobot(Driver);
        _wishlistRobot = new WishlistRobot(Driver);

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

        _wishlistRobot
            .HasRemovedAndAddedProductToWishlist()
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Test_authenticated_user_can_navigate_to_wishlist_manager_screen_and_delete_product_from_wishlist()
    {
        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _authenticationRobot = new AuthenticationRobot(Driver);
        _wishlistRobot = new WishlistRobot(Driver);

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

        _wishlistRobot
            .HasDeletedProductFromAuthenticatedUserWishlist()
            .Should()
            .BeTrue();
    }
}
