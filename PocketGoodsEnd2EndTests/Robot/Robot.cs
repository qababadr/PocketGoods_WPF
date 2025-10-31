using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using PocketGoodsEnd2EndTests.Util;

namespace PocketGoodsEnd2EndTests.Robot;

public enum ScrollDirection
{
    Up,
    Down,
}


public class Robot(WindowsDriver<WindowsElement>? driver)
{
    public IWebElement? WaitForElementByAccessibilityId(
        string id,
        int timeoutSeconds = 5
    )
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));

        return wait.Until(d =>
        {
            try
            {
                if (d is not WindowsDriver<WindowsElement> winDriver)
                    return null;

                return winDriver.FindElementByAccessibilityId(id);
            }
            catch (NoSuchElementException)
            {
                return null;
            }
            catch (WebDriverException)
            {
                return null;
            }
        });
    }

    public bool WaitUntilElementGone(string id, int timeoutSeconds = 5)
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");

        driver
            .Manage()
            .Timeouts()
            .ImplicitWait = TimeSpan.FromSeconds(timeoutSeconds);

        return driver.FindElementsByAccessibilityId(id).Count == 0;
    }

    public void WaitAndPerformClick(string accessibilityId, int timeoutSeconds)
    {
        var element =
            WaitForElementByAccessibilityId(accessibilityId, timeoutSeconds)
            ?? throw new NoSuchElementException(
                $"Element with accessibility ID '{accessibilityId}' not found."
            );

        element.Click();
    }

    public bool WaitAndCheckIfExist(string accessibilityId, int timeoutSeconds)
    {
        WaitForElementByAccessibilityId(accessibilityId, timeoutSeconds);
        return true;
    }

    public bool CheckIfExist(string accessibilityId)
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");

        return driver.FindElementsByAccessibilityId(accessibilityId).Count != 0;
    }

    public IWebElement? TryGetUIElement(string accessibilityId)
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");
        try
        {
            return driver.FindElementByAccessibilityId(accessibilityId);
        }
        catch (NoSuchElementException)
        {
            return null;
        }
    }

    public IWebElement GetUIElement(string accessibilityId)
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");

        return driver.FindElementByAccessibilityId(accessibilityId);
    }

    public WindowsElement? ScrollToElement(
        string scrollableId,
        string targetElementId,
        int maxAttempts = 5,
        ScrollDirection direction = ScrollDirection.Down
    )
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");

        var scrollable = driver.FindElementByAccessibilityId(scrollableId);

        for (int i = 0; i < maxAttempts; i++)
        {

            scrollable.SendKeys(
                direction == ScrollDirection.Down ? Keys.PageDown : Keys.PageUp
            );

            WindowsElement? target = TryFindUIElement(targetElementId);

            if (target != null && target.Displayed)
                return target;

        }

        return null;
    }

    public void PerformScroll(
       string scrollableId,
       int attempts = 5,
       int timeoutMs = 200,
       ScrollDirection direction = ScrollDirection.Down
   )
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");

        var scrollable =
           WaitForElementByAccessibilityId(scrollableId, 1)
           ?? throw new NoSuchElementException(
               $"ScrollViewer with accessibility ID '{scrollableId}' not found."
           );

        for (int i = 0; i < attempts; i++)
        {
            scrollable.SendKeys(
                direction == ScrollDirection.Down ? Keys.PageDown : Keys.PageUp
            );

            Thread.Sleep(timeoutMs);
        }
    }

    public void HoverOverElement(WindowsElement element)
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");

        Actions actions = new(driver);

        actions
            .MoveToElement(element)
            .Perform();
    }

    public void WaitAndInsertText(
        string textBoxId,
        string text,
        int timeoutSeconds = 5
    )
    {
        var element =
            WaitForElementByAccessibilityId(textBoxId, timeoutSeconds)
            ?? throw new NoSuchElementException(
                $"Element with accessibility ID '{textBoxId}' not found."
            );
        ;

        element.Clear();
        element.SendKeys(text);
    }

    public void InsertText(
    string textBoxId,
    string text
)
    {
        var element =
            TryGetUIElement(textBoxId)
            ?? throw new NoSuchElementException(
                $"Element with accessibility ID '{textBoxId}' not found."
            );
        ;

        element.Clear();
        element.SendKeys(text);
    }

    public WindowsElement? TryFindUIElement(string id)
    {
        WindowsElement? target = null;

        try
        {
            target = driver?.FindElementByAccessibilityId(id);
        }
        catch { }

        return target;
    }

    public void MoveToScrollableContainer(string id, int offsetX = 0, int offsetY = 0)
    {
        if (driver == null)
            throw new InvalidOperationException("Driver is not initialized.");

        var scrollable =
            driver.FindElementByAccessibilityId(id);

        var location = scrollable.Location;
        var size = scrollable.Size;

        int centerX = (location.X + size.Width / 2) + offsetX;
        int centerY = (location.Y + size.Height / 2) + offsetY;

        MouseHelper.MoveMouse(centerX, centerY);
    }
}
