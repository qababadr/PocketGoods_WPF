using Core.Util.Miscellaneous;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using PocketGoodsEnd2EndTests.Util;
using System.Xml;
using Xunit.Abstractions;

namespace PocketGoodsEnd2EndTests.EndToEndTests;

public class EndToEndTest
{
    public WindowsDriver<WindowsElement>? Driver { get; private set; } = null;

    private readonly ITestOutputHelper _output;

    private readonly AppiumOptions _options;

    private const string windowsApplicationDriverUrl = "http://127.0.0.1:4723";

    private const string appPath =
        @"C:\Users\backu\Documents\apps\projects\windows apps\Tutorials\PocketGoods\PocketGoods\bin\Debug\net8.0-windows\PocketGoods.exe";

    public EndToEndTest(ITestOutputHelper output)
    {
        _options = new();

        _options.AddAdditionalCapability("app", appPath);

        _options.AddAdditionalCapability("platformName", "Windows");

        _options.AddAdditionalCapability(
            "appArguments",
            $"--env={Constant.POCKETGOODS_ENV_TEST_MODE}"
        );

        _output = output;
    }

    public void LaunchApplication()
    {
        if (Driver != null)
            return;

        string appArguments = _options
            .ToCapabilities()
            .GetCapability("appArguments") as string
            ?? throw new InvalidOperationException("App arguments are not set.");

        if (!appArguments.Contains(
            Constant.POCKETGOODS_ENV_TEST_MODE,
            StringComparison.OrdinalIgnoreCase))

            throw new InvalidOperationException(
                $"App arguments must contain the required environment '{Constant.POCKETGOODS_ENV_TEST_MODE}'."
            );

        Driver = new WindowsDriver<WindowsElement>(
            new Uri(windowsApplicationDriverUrl),
            _options,
            TimeSpan.FromSeconds(10)
        );

        BringAppWindowToFront();
    }

    public void CloseApplication()
    {
        if (Driver == null)
            return;


        try
        {
            Driver.Quit();
        }
        catch { }

        var processes
            = System.Diagnostics.Process.GetProcessesByName("PocketGoods");

        try
        {
            foreach (var process in processes)
            {
                process.Kill();
            }
        }
        catch { }

        Driver = null;
    }

    public void WaitAndSwitchMainWindow(int timeout = 3500)
    {
        Thread.Sleep(timeout);

        if (Driver != null && Driver.WindowHandles.Count > 0)
            Driver
                .SwitchTo()
                .Window(Driver.WindowHandles.Last());
        else
            throw new InvalidOperationException("No window handles found to switch to.");
    }

    public void SwitchToWindowByTitle(
        string windowTitle,
        int millisecondsTimeout = 1000
    )
    {
        if (Driver == null)
            throw new Exception("Driver has not been initialized");

        Thread.Sleep(millisecondsTimeout);

        var allWindowHandles = Driver.WindowHandles;

        foreach (var handle in allWindowHandles)
        {
            Driver.SwitchTo().Window(handle);

            string currentTitle = Driver.Title;

            if (string.Equals(currentTitle, windowTitle, StringComparison.OrdinalIgnoreCase))
                return;
        }

        throw new InvalidOperationException($"No window found with title: {windowTitle}");
    }

    public void Log(string message)
        => _output.WriteLine(message);

    public void LogPageSource()
    {
        if (Driver == null)
            return;

        List<string> ids = GetAllAutomationIds();

        string pageSource = Driver.PageSource;

        Log("--------- Page Source --------- \n");

        Log(pageSource);

        Log("\n --------- Available Ids --------- \n");

        foreach (var id in ids)
        {
            Log(id);
        }

        Log("\n--------- End Page Source ---------");
    }

    public List<string> GetAllAutomationIds()
    {
        if (Driver == null)
            return [];

        var automationIds = new List<string>();

        string pageSource = Driver.PageSource;

        XmlDocument xmlDoc = new();
        xmlDoc.LoadXml(pageSource);

        void Traverse(XmlNode node)
        {
            if (node.Attributes != null)
            {
                var automationIdAttr = node.Attributes["AutomationId"];

                if (automationIdAttr != null)
                {
                    var id = automationIdAttr.Value;
                    if (!string.IsNullOrEmpty(id))
                        automationIds.Add(id);
                }
            }
            foreach (XmlNode child in node.ChildNodes)
                Traverse(child);
        }

        if (xmlDoc.DocumentElement == null)
            return [];

        Traverse(xmlDoc.DocumentElement);

        return automationIds;
    }

    private void BringAppWindowToFront()
    {
        if (Driver == null)
            return;

        string handleStr = Driver.CurrentWindowHandle;

        if (handleStr.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            handleStr = handleStr[2..];

        var hwnd = new IntPtr(Convert.ToInt32(handleStr, 16));

        WindowHelpers.BringWindowToFront(hwnd);
    }
}
