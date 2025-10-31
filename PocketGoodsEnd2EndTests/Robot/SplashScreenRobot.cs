using CoreUI.Util;
using OpenQA.Selenium.Appium.Windows;

namespace PocketGoodsEnd2EndTests.Robot;

public class SplashScreenRobot(
    WindowsDriver<WindowsElement>? driver
) : Robot(driver)
{
    public bool HasPassedSplashScreenScene()
    {
        WaitAndCheckIfExist(
            UIConstants.AITextCopyRight,
            1
        );

        WaitUntilElementGone(
            UIConstants.AITextCopyRight,
            1
        );

        return true;
    }
}
