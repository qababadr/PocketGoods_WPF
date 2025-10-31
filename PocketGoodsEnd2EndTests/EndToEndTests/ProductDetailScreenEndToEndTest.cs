using FluentAssertions;
using PocketGoodsEnd2EndTests.Robot;
using Xunit.Abstractions;

namespace PocketGoodsEnd2EndTests.EndToEndTests;

public class ProductDetailScreenEndToEndTest(
    ITestOutputHelper output
) : EndToEndTest(output), IDisposable
{
    private SplashScreenRobot? _splashScreenRobot;

    private ProductRobot? _productRobot;

    public void Dispose() => CloseApplication();

    [Fact]
    public void Test_product_detail_screen_should_have_correct_detail()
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

        _productRobot
            .HasCorrectProductDetail()
            .Should()
            .BeTrue();
    }
}
