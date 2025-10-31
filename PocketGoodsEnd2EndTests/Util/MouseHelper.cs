using System.Runtime.InteropServices;

namespace PocketGoodsEnd2EndTests.Util;

public static class MouseHelper
{
    private const uint MOUSEEVENTF_WHEEL = 0x0800;

    public static void MoveMouse(int x, int y)
        => SetCursorPos(x, y);

    public static void WheelScroll(int delta)
        => mouse_event(
            MOUSEEVENTF_WHEEL,
            0,
            0,
            (uint)delta,
            UIntPtr.Zero
        );

    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll")]
    private static extern void mouse_event(
        uint dwFlags,
        uint dx,
        uint dy,
        uint dwData,
        UIntPtr dwExtraInfo
    );


}
