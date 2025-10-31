using Core.Data.Mapper;
using Core.Util.Mock;
using CoreUI.Local;
using CoreUI.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;

namespace PocketGoodsEnd2EndTests.Robot;

internal class WishlistRobot(
    WindowsDriver<WindowsElement>? driver
) : Robot(driver)
{
    public bool HasDeletedProductFromAuthenticatedUserWishlist()
    {
        long targetWishlistId = MockData
            .UserDTO
            .Wishlist
            .First()
            .Id;

        GetUIElement(UIConstants.AIWishlistManagerMenuItem)
            .Click();

        Thread.Sleep(1000);

        WaitUntilElementGone(UIConstants.AILoadingIndicator);

        PerformScroll(
            UIConstants.AIMainScrollViewer,
            attempts: 1
        );

        IWebElement wishlistUIItem = GetUIElement(
            string.Format(UIConstants.AIWishlistItemDeleteButton, targetWishlistId)
        );

        wishlistUIItem.Click();

        Thread.Sleep(1500);

        GetUIElement(UIConstants.AIDialogConfirmButton)
            .Click();

        Thread.Sleep(2500);

        return !CheckIfExist(
            string.Format(
                UIConstants.AIWishlistItemDeleteButton,
                targetWishlistId
            )
        );
    }

    public bool HasRemovedAndAddedProductToWishlist()
    {
        long productId = MockData
            .ProductsPaginationResponse
            .Data.First()
            .ToProductPreview()
            .Id;

        WindowsElement productUIElement = ScrollToElement(
            UIConstants.AIMainScrollViewer,
            string.Format(
                UIConstants.AIProductPreviewID,
                productId
            ),
            maxAttempts: 2
        ) ?? throw new NoSuchElementException(
            $"Product with ID {productId} not found in the list."
        );

        HoverOverElement(productUIElement);

        Thread.Sleep(500);

        IWebElement toggleWishlistButton
            = TryGetUIElement(
                string.Format(
                    UIConstants.AIProductPreviewToggleWishlistButton,
                    productId
                ))
            ?? throw new NoSuchElementException(
                $"Enable to find toggle wishlist button"
            );

        string inWishlistStatus
            = toggleWishlistButton.GetAttribute("HelpText");


        if (!string.Equals(
                inWishlistStatus,
                StringResource.LblRemoveFromWishlist,
                StringComparison.OrdinalIgnoreCase
            )
        ) return false;

        toggleWishlistButton.Click();

        Thread.Sleep(1000);

        if (!string.Equals(
            toggleWishlistButton.GetAttribute("HelpText"),
            StringResource.LblAddToWishlist,
            StringComparison.OrdinalIgnoreCase
        )) return false;

        toggleWishlistButton.Click();

        Thread.Sleep(1000);

        return string.Equals(
            toggleWishlistButton.GetAttribute("HelpText"),
            StringResource.LblRemoveFromWishlist,
            StringComparison.OrdinalIgnoreCase
        );
    }
}
