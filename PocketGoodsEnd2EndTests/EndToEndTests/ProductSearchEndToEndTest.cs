using FluentAssertions;
using PocketGoodsEnd2EndTests.Robot;
using Xunit.Abstractions;

namespace PocketGoodsEnd2EndTests.EndToEndTests;

public class ProductSearchEndToEndTest(
    ITestOutputHelper output
) : EndToEndTest(output), IDisposable
{
    private SplashScreenRobot? _splashScreenRobot;

    private ProductRobot? _productRobot;

    public void Dispose() => CloseApplication();

    [Fact]
    public void Test_typing_in_search_bar_should_show_product_suggestions()
    {
        string searchQuery = "s";

        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _productRobot = new ProductRobot(Driver);

        _splashScreenRobot
           .HasPassedSplashScreenScene()
           .Should()
           .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _productRobot
            .HasCorrectSuggestedProducts(searchQuery)
            .Should()
            .BeTrue();
    }
    [Fact]
    public void Test_clicking_on_suggested_product_should_navigate_to_product_detail()
    {
        string searchQuery = "s";

        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _productRobot = new ProductRobot(Driver);

        _splashScreenRobot
           .HasPassedSplashScreenScene()
           .Should()
           .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _productRobot
            .CanNavigateToProductDetailFromSuggestedProduct(searchQuery);
    }

    [Fact]
    public void Test_submitting_search_query_should_display_matching_products()
    {
        string searchQuery = "s";

        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _productRobot = new ProductRobot(Driver);

        _splashScreenRobot
           .HasPassedSplashScreenScene()
           .Should()
           .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _productRobot
            .CanNavigateToSearchResultScreen(searchQuery);

        _productRobot
            .HasMatchingProducts(searchQuery)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Test_submitting_some_non_existing_product_title_as_search_query_should_show_no_result_message()
    {
        string searchQuery = "some non existing product title";

        LaunchApplication();

        _splashScreenRobot = new SplashScreenRobot(Driver);
        _productRobot = new ProductRobot(Driver);

        _splashScreenRobot
           .HasPassedSplashScreenScene()
           .Should()
           .BeTrue();

        WaitAndSwitchMainWindow(6000);

        _productRobot
            .CanNavigateToSearchResultScreen(searchQuery);

        _productRobot
            .HasWarningMessageAsEmptyResult()
            .Should()
            .BeTrue();
    }
}
