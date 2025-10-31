using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Mock;
using CoreUI.Local;
using CoreUI.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;
using PocketGoodsEnd2EndTests.Util;

namespace PocketGoodsEnd2EndTests.Robot;

internal sealed class ProductRobot(
    WindowsDriver<WindowsElement>? driver
) : Robot(driver)
{
    internal void IsPageReady()
        => WaitUntilElementGone(UIConstants.AILoadingIndicator);

    internal bool HasListOfProducts()
    {
        IsPageReady();

        IEnumerable<ProductPreview> products = MockData.ProductsPaginationResponse.Data.Select(
            productDTO => productDTO.ToProductPreview()
        );

        foreach (ProductPreview product in products)
        {
            if (!ScrollAndCheckHasCorrectData(product))
                return false;
        }

        return true;
    }

    internal void CanNavigateToProductFromList()
    {
        IsPageReady();

        long productId = MockData
            .ProductsPaginationResponse
            .Data
            .First()
            .Id;

        WindowsElement? productUIElement =
            ScrollToElement(
                UIConstants.AIMainScrollViewer,
                string.Format(UIConstants.AIProductPreviewID, productId),
                maxAttempts: 2
            )
            ?? throw new NoSuchElementException(
                $"Product with ID {productId} not found in the list."
            );

        HoverOverElement(productUIElement);

        Thread.Sleep(500);

        IWebElement? learnMoreButton =
            TryGetUIElement(string.Format(UIConstants.AIProductPreviewLearnMoreButtonID, productId))
            ?? throw new NoSuchElementException($"Enable to find learn more button");

        learnMoreButton.Click();

        Thread.Sleep(1000);

        IsPageReady();
    }

    internal bool HasCorrectProductDetail()
    {
        Product productDetail = MockData
            .SunGlassesProductResponse
            .Data
            .ToProduct();

        IWebElement carousel = GetUIElement(UIConstants.AIProductDetailCarousel);

        string urls = carousel.GetAttribute("HelpText");

        foreach (string url in productDetail.OriginalUrls)
        {
            if (!urls.Contains(url))
                return false;
        }

        bool hasCorrectTitle = string.Equals(
            GetUIElement(UIConstants.AIProductDetailTitle).Text,
            productDetail.Title,
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasCorrectTitle)
            return false;

        bool hasSamePriceAsString = string.Equals(
            GetUIElement(UIConstants.AIProductDetailPrice).Text,
            string.Format(
                StringResource.LblPriceValue,
                productDetail.Price
            ),
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasSamePriceAsString)
            return false;

        bool hasCorrectDescription = string.Equals(
            GetUIElement(UIConstants.AIProductDetailDescription).Text,
            productDetail.Description,
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasCorrectDescription)
            return false;

        bool hasCorrectQuantityAsString = string.Equals(
           GetUIElement(UIConstants.AIProductDetailQuantity).Text,
           productDetail.Quantity.ToString()
       );

        if (!hasCorrectQuantityAsString)
            return false;

        bool hasCorrectCategory = string.Equals(
            GetUIElement(UIConstants.AIProductDetailCategory).Text,
            productDetail.Category,
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasCorrectCategory)
            return false;

        bool hasToggleButton
             = CheckIfExist(UIConstants.AIProductDetailToggleWishlistButton);

        if (!hasToggleButton)
            return false;

        return true;
    }

    internal bool HasCorrectSuggestedProducts(string searchQuery)
    {
        List<ProductPreview> correctSuggestedProducts =
        [
            .. MockData
                .SuggestedProducts(searchQuery)
                .Data.Select(suggestion => suggestion.ToProductPreview()),
        ];

        InsertText(
            UIConstants.AISearchInput,
            searchQuery
        );

        InsertText(
            UIConstants.AISearchInput,
            searchQuery
        );

        Thread.Sleep(1000);

        MoveToScrollableContainer(
            UIConstants.AISearchInput,
            offsetY: 100
        );

        foreach (ProductPreview product in correctSuggestedProducts)
        {
            if (!ScrollAndCheckSuggestedProductHasCorrectData(product))
                return false;
        }

        return true;
    }

    internal void CanNavigateToProductDetailFromSuggestedProduct(string searchQuery)
    {
        ProductPreview correctProduct = MockData
                   .SuggestedProducts(searchQuery)
                   .Data
                   .Select(suggestion => suggestion.ToProductPreview())
                   .First();

        InsertText(
            UIConstants.AISearchInput,
            searchQuery
        );

        InsertText(
            UIConstants.AISearchInput,
            searchQuery
        );

        Thread.Sleep(1000);

        var suggestedUIProduct = TryGetUIElement(
           string.Format(
               UIConstants.AISuggestedProduct,
                correctProduct.Id
            )
       ) ?? throw new Exception($"Suggested UI product with id {correctProduct.Id} not found");

        suggestedUIProduct.Click();

        Thread.Sleep(1000);

        IsPageReady();
    }

    internal void CanNavigateToSearchResultScreen(string searchQuery)
    {
        InsertText(
            UIConstants.AISearchInput,
            searchQuery
        );

        Thread.Sleep(1000);

        IWebElement searchButton = GetUIElement(UIConstants.AISearchButton);

        IWebElement parentScrollable = GetUIElement(UIConstants.AIMainScrollViewer);

        parentScrollable.Click();

        searchButton.Click();
    }

    internal bool HasMatchingProducts(string searchQuery)
    {
        var correctProducts = MockData
            .SearchPaginationResponse(searchQuery)
            .Data
            .Select(suggestion => suggestion.ToProductPreview());

        int suggestedProductsUIElements = 0;

        IsPageReady();

        foreach (ProductPreview product in correctProducts)
        {
            if (!ScrollAndCheckHasCorrectData(product))
                return false;

            suggestedProductsUIElements++;
        }

        return suggestedProductsUIElements == correctProducts.Count();
    }

    internal bool HasWarningMessageAsEmptyResult()
    {
        IsPageReady();

        IWebElement warningMessageUI = GetUIElement(UIConstants.AIWarningMessage);

        string warningMessage = warningMessageUI.Text;

        return string.Equals(
            warningMessage,
            StringResource.TxtEmptyProductList,
            StringComparison.OrdinalIgnoreCase
        );
    }

    private bool ScrollAndCheckSuggestedProductHasCorrectData(ProductPreview product)
    {
        MouseHelper.WheelScroll(-120);

        Thread.Sleep(200);

        if (!CheckIfExist(string.Format(UIConstants.AIProductPreviewImageID, product.Id)))
        {
            return false;
        }

        IWebElement thumnailImage = GetUIElement(
            string.Format(UIConstants.AIProductPreviewImageID, product.Id)
        );

        string url = thumnailImage.GetAttribute("HelpText");

        bool hasCorrectThumbnailUrl = string.Equals(
            url,
            product.Thumbnail,
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasCorrectThumbnailUrl)
        {
            return false;
        }

        IWebElement suggestedProductUITitle = GetUIElement(
            string.Format(UIConstants.AISuggestedProductTitle, product.Id)
        );

        bool hasCorrectTitle = string.Equals(
            suggestedProductUITitle.Text,
            product.Title,
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasCorrectTitle)
        {
            return false;
        }

        IWebElement suggestedProductUICategory = GetUIElement(
            string.Format(UIConstants.AISuggestedProductCategory, product.Id)
        );

        bool hasCorrectCategory = string.Equals(
            suggestedProductUICategory.Text,
            product.Category,
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasCorrectCategory)
        {
            return false;
        }

        return true;
    }

    private bool ScrollAndCheckHasCorrectData(ProductPreview product)
    {
        WindowsElement? productUIElement = ScrollToElement(
            UIConstants.AIMainScrollViewer,
            string.Format(
                UIConstants.AIProductPreviewID,
                product.Id
            ),
            maxAttempts: 1
        );

        if (productUIElement == null)
            return false;

        if (!CheckIfExist(
            string.Format(
                UIConstants.AIProductPreviewImageID
                , product.Id
                )
            )
        ) return false;

        IWebElement? productPreviewCardTitle = TryGetUIElement(
            string.Format(
                UIConstants.AIProductPreviewTitleID,
                product.Id
            )
        );

        if (productPreviewCardTitle == null)
            return false;

        bool hasCorrectTitle = string.Equals(
            productPreviewCardTitle.Text,
            product.Title,
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasCorrectTitle)
            return false;

        IWebElement? productPreviewCardPrice = TryGetUIElement(
            string.Format(
                UIConstants.AIProductPreviewPriceID,
                product.Id
            )
        );


        if (productPreviewCardPrice == null)
            return false;

        bool hasCorrectPrice = string.Equals(
            productPreviewCardPrice.Text,
            string.Format(
                StringResource.LblPriceValue,
                product.Price.ToString()
            ),
            StringComparison.OrdinalIgnoreCase
        );

        if (!hasCorrectPrice)
            return false;

        return true;
    }
}
