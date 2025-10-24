using System.Windows;

namespace CoreUI.Behavior.MediaQuery;

public class MediaQuery
{
    public static readonly DependencyProperty TargetPropertyProperty =
        DependencyProperty.RegisterAttached(
            "TargetProperty",
            typeof(VisualProperty),
            typeof(MediaQuery),
            new PropertyMetadata(
                VisualProperty.Visibility,
                OnMediaQueryChange
            )
        );

    public static VisualProperty GetTargetProperty(DependencyObject obj) =>
        (VisualProperty)obj.GetValue(TargetPropertyProperty);

    public static void SetTargetProperty(DependencyObject obj, VisualProperty value) =>
        obj.SetValue(TargetPropertyProperty, value);


    /// <summary>
    /// Small Screen prop
    /// </summary>
    public static readonly DependencyProperty OnSmallScreenProperty =
        DependencyProperty.RegisterAttached(
            "OnSmallScreen",
            typeof(string),
            typeof(MediaQuery),
            new PropertyMetadata(
                "*",
                OnMediaQueryChange
            )
        );

    public static string GetOnSmallScreen(DependencyObject obj) =>
        (string)obj.GetValue(OnSmallScreenProperty);

    public static void SetOnSmallScreen(DependencyObject obj, string value) =>
        obj.SetValue(OnSmallScreenProperty, value);

    /// <summary>
    /// Medium Screen prop
    /// </summary>
    public static readonly DependencyProperty OnMediumScreenProperty =
        DependencyProperty.RegisterAttached(
            "OnMediumScreen",
            typeof(string),
            typeof(MediaQuery),
            new PropertyMetadata(
                "*",
                OnMediaQueryChange
            )
        );

    public static string GetOnMediumScreen(DependencyObject obj) =>
        (string)obj.GetValue(OnMediumScreenProperty);

    public static void SetOnMediumScreen(DependencyObject obj, string value) =>
        obj.SetValue(OnMediumScreenProperty, value);

    /// <summary>
    /// Large Screen prop
    /// </summary>
    public static readonly DependencyProperty OnLargeScreenProperty =
        DependencyProperty.RegisterAttached(
            "OnLargeScreen",
            typeof(string),
            typeof(MediaQuery),
            new PropertyMetadata(
                "*",
                OnMediaQueryChange
            )
        );

    public static string GetOnLargeScreen(DependencyObject obj) =>
        (string)obj.GetValue(OnLargeScreenProperty);

    public static void SetOnLargeScreen(DependencyObject obj, string value) =>
        obj.SetValue(OnLargeScreenProperty, value);

    /// <summary>
    /// XLarge Screen prop
    /// </summary>
    public static readonly DependencyProperty OnExtraLargeScreenProperty =
        DependencyProperty.RegisterAttached(
            "OnExtraLargeScreen",
            typeof(string),
            typeof(MediaQuery),
            new PropertyMetadata(
                "*",
                OnMediaQueryChange
            )
        );

    public static string GetOnExtraLargeScreen(DependencyObject obj) =>
        (string)obj.GetValue(OnExtraLargeScreenProperty);

    public static void SetOnExtraLargeScreen(DependencyObject obj, string value) =>
        obj.SetValue(OnExtraLargeScreenProperty, value);

    private static void OnMediaQueryChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is FrameworkElement element)
        {
            Window window = Window.GetWindow(element);

            if (window == null)
            {
                element.Loaded += (_, _) =>
                {
                    var win = Window.GetWindow(element);
                    if (win != null)
                    {
                        HookWindowSizeChanged(win, element);
                    }
                };
            }
            else
            {
                HookWindowSizeChanged(window, element);
            }
        }
    }

    private static void UpdateUIElement(Window window, FrameworkElement element)
    {
        double windowWidth = window.ActualWidth;
        switch (GetTargetProperty(element))
        {
            case VisualProperty.Visibility:
                UpdateElementVisibility(windowWidth, element);
                break;

            case VisualProperty.Width:
                UpdateElementWidth(windowWidth, element);
                break;

            case VisualProperty.HorizontalAlignment:
                UpdateElementHorizentalAlignement(windowWidth, element);
                break;

            default:
                break;
        }
    }

    private static void UpdateElementVisibility(
        double windowWidth,
        FrameworkElement element
    )
    {
        string value = GetValueByDepPropObj(windowWidth, element);
        element.Visibility = ToVisibility(value);
    }

    private static string GetValueByDepPropObj(
        double windowWidth,
        FrameworkElement element,
        string defaultValue = ""
    )
    {
        return windowWidth switch
        {
            var width when width >= BreakingPoint.XS && width <= BreakingPoint.MD =>
            GetOnSmallScreen(element),

            var width when width > BreakingPoint.MD && width <= BreakingPoint.LG =>
                GetOnMediumScreen(element),

            var width when width > BreakingPoint.LG && width <= BreakingPoint.XL =>
                 GetOnLargeScreen(element),

            var width when width >= BreakingPoint.XL =>
            GetOnExtraLargeScreen(element),

            _ => defaultValue,
        };
    }

    private static Visibility ToVisibility(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Visibility.Visible;

        value = value.Trim().ToLowerInvariant();

        return value switch
        {
            "visible" => Visibility.Visible,
            "hidden" => Visibility.Hidden,
            "collapsed" => Visibility.Collapsed,
            _ => Visibility.Visible,
        };
    }

    private static void UpdateElementWidth(
        double windowWidth,
        FrameworkElement element
    )
    {
        string value = GetValueByDepPropObj(windowWidth, element, "*");
        double? parsedWidth = ToPixelValue(value, windowWidth);

        if (parsedWidth.HasValue)
        {
            element.Width = parsedWidth.Value;
        }
        else
        {
            element.ClearValue(FrameworkElement.WidthProperty);
        }
    }

    private static double? ToPixelValue(string value, double screenWidth)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value == "*" || value == "100%")
            return null;

        if (value.EndsWith("%") && double.TryParse(value[..^1], out double percent))
        {
            return percent / 100.0 * screenWidth;
        }

        if (
            value.EndsWith("px", StringComparison.OrdinalIgnoreCase)
            && double.TryParse(value[..^2], out double pixels)
        )
        {
            return pixels;
        }

        if (double.TryParse(value, out double raw))
        {
            return raw;
        }

        return null;
    }
    private static void UpdateElementHorizentalAlignement(double windowWidth, FrameworkElement element)
    {
        string value = GetValueByDepPropObj(windowWidth, element, "*");
        HorizontalAlignment alignment = ToHorizontalAlignment(value);
        element.HorizontalAlignment = alignment;
    }

    private static HorizontalAlignment ToHorizontalAlignment(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return HorizontalAlignment.Left;

        value = value.Trim().ToLowerInvariant();

        return value switch
        {
            "left" => HorizontalAlignment.Left,
            "center" => HorizontalAlignment.Center,
            "right" => HorizontalAlignment.Right,
            "stretch" => HorizontalAlignment.Stretch,
            _ => HorizontalAlignment.Left,
        };
    }

    private static void HookWindowSizeChanged(Window window, FrameworkElement element)
    {
        window.SizeChanged += (_, _) => UpdateUIElement(window, element);
        UpdateUIElement(window, element);
    }
}
