using System.Runtime.InteropServices;

namespace PocketGoodsEnd2EndTests.Util;

public static class WindowHelpers
{
    private const int SW_RESTORE = 9;
    public static void BringWindowToFront(IntPtr hwnd)
    {
        ShowWindow(hwnd, SW_RESTORE);

        SetForegroundWindow(hwnd);
    }

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hwnd);


    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
}
