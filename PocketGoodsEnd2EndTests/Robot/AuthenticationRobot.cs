using Core.Util.Mock;
using CoreUI.Local;
using CoreUI.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;

namespace PocketGoodsEnd2EndTests.Robot;

internal sealed class AuthenticationRobot(
    WindowsDriver<WindowsElement>? driver
) : Robot(driver)
{
    internal bool UserHasLoggedIn(
        Action onSwitchToAuthAccessWindow,
        Action onSwitchToMainWindow
    )
    {
        GetUIElement(UIConstants.AIToolbarLoginButton)
            .Click();

        onSwitchToAuthAccessWindow();

        WaitAndInsertText(
            UIConstants.AILoginFormEmailTextField,
            MockData.CORRECT_EMAIL
        );

        WaitAndInsertText(
            UIConstants.AILoginFormPasswordTextField,
            MockData.CORRECT_PASSWORD
        );

        GetUIElement(UIConstants.AILoginFormLoginButton)
            .Click();

        Thread.Sleep(2000);

        onSwitchToMainWindow();

        return CheckIfExist(UIConstants.AIUserMenuButton);
    }

    internal bool UserHasRegistered(Action onSwitchToAuthAccessWindow)
    {
        string name = "some user";
        string email = "email@email.email";
        string password = "Password123#";
        string confirmPassword = "Password123#";

        GetUIElement(UIConstants.AIToolbarLoginButton)
            .Click();

        onSwitchToAuthAccessWindow();

        GetUIElement(UIConstants.AILoginFormRegisterNowButton)
            .Click();

        Thread.Sleep(1000);

        WaitAndInsertText(
            UIConstants.AIRegisterFormFullNameField,
            name
        );

        WaitAndInsertText
            (UIConstants.AIRegisterFormEmailField,
            email
        );

        WaitAndInsertText(
            UIConstants.AIRegisterFormPasswordField,
            password
        );

        WaitAndInsertText(
            UIConstants.AIRegisterFormConfirmPasswordField,
            confirmPassword
        );

        GetUIElement(UIConstants.AIRegisterFormRegisterButton)
            .Click();

        Thread.Sleep(2000);

        IWebElement warningMessage = GetUIElement(UIConstants.AIWarningMessage);

        return string.Equals(
            warningMessage.Text,
            string.Format(StringResource.TxtRegistered, name),
            StringComparison.OrdinalIgnoreCase
        );
    }

    internal void ClickOnUserMenu()
    {
        Thread.Sleep(500);

        GetUIElement(UIConstants.AIUserMenuButton)
            .Click();

        Thread.Sleep(500);
    }

    internal bool UserHasSwitchedToDarkTheme()
    {
        IWebElement themeToggle = GetUIElement(UIConstants.AIThemeToggle);

        string lblSwitchToDarkTheme = themeToggle.GetAttribute("HelpText");

        if (!string.Equals(
                lblSwitchToDarkTheme,
                StringResource.LblSwitchToDarkTheme,
                StringComparison.OrdinalIgnoreCase
            )
        ) return false;

        themeToggle.Click();

        Thread.Sleep(1000);

        string lblSwitchToLightTheme = themeToggle.GetAttribute("HelpText");

        return string.Equals(
            lblSwitchToLightTheme,
            StringResource.LblSwitchToLightTheme,
            StringComparison.OrdinalIgnoreCase
        );
    }

    internal bool UseHasLoggedOut(Action onSwitchToMainWindow)
    {
        GetUIElement(UIConstants.AILogoutMenuItem)
            .Click();

        Thread.Sleep(2000);

        onSwitchToMainWindow();

        bool hasLoggedout = CheckIfExist(UIConstants.AIToolbarLoginButton)
            && !CheckIfExist(UIConstants.AIUserMenuButton);

        return hasLoggedout;
    }
}
