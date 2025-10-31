using CoreUI.Theme;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for Skeleton.xaml
/// </summary>
public partial class Skeleton : UserControl
{
    public Color ColorStart
    {
        get { return (Color)GetValue(ColorStartProperty); }
        set { SetValue(ColorStartProperty, value); }
    }

    public static readonly DependencyProperty ColorStartProperty = DependencyProperty.Register(
        "ColorStart",
        typeof(Color),
        typeof(Skeleton),
        new PropertyMetadata(Color.FromRgb(128, 128, 128))
    );

    public Color ColorMiddle
    {
        get { return (Color)GetValue(ColorMiddleProperty); }
        set { SetValue(ColorMiddleProperty, value); }
    }

    public static readonly DependencyProperty ColorMiddleProperty = DependencyProperty.Register(
        "ColorMiddle",
        typeof(Color),
        typeof(Skeleton),
        new PropertyMetadata(Color.FromRgb(255, 255, 255))
    );

    public Color ColorEnd
    {
        get { return (Color)GetValue(ColorEndProperty); }
        set { SetValue(ColorEndProperty, value); }
    }

    public static readonly DependencyProperty ColorEndProperty = DependencyProperty.Register(
        "ColorEnd",
        typeof(Color),
        typeof(Skeleton),
        new PropertyMetadata(Color.FromRgb(211, 211, 211))
    );

    public Duration AnimationDuration
    {
        get { return (Duration)GetValue(AnimationDurationProperty); }
        set { SetValue(AnimationDurationProperty, value); }
    }

    public static readonly DependencyProperty AnimationDurationProperty =
        DependencyProperty.Register(
            "AnimationDuration",
            typeof(Duration),
            typeof(Skeleton),
            new PropertyMetadata(new Duration(TimeSpan.FromSeconds(1)))
        );

    public CornerRadius BorderRadius
    {
        get => (CornerRadius)GetValue(BorderRadiusProperty);
        set => SetValue(BorderRadiusProperty, value);
    }
    public static readonly DependencyProperty BorderRadiusProperty = DependencyProperty.Register(
        "BorderRadius",
        typeof(CornerRadius),
        typeof(Skeleton),
        new PropertyMetadata(new CornerRadius(0))
    );

    public Skeleton()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        ThemeSwitcher.ThemeChanged += OnThemeChanged;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        ApplyColors();

        if (TryFindResource("SkeletonAnimation") is DoubleAnimation animation)
        {
            animation.Duration = AnimationDuration;
        }
        else
        {
            if (Content is Border border
                && border.Triggers.Count > 0
                && border.Triggers[0] is EventTrigger eventTrigger
                && eventTrigger.Actions[0] is BeginStoryboard beginStoryboard)
            {
                if (beginStoryboard.Storyboard.Children[0] is DoubleAnimation anim)
                {
                    anim.Duration = AnimationDuration;
                }
            }
        }
    }

    private void ApplyColors()
    {
        ColorStart = ThemeSwitcher.GetColorFromTheme("ColorStart", Colors.LightGray);
        ColorMiddle = ThemeSwitcher.GetColorFromTheme("ColorMiddle", Colors.LightGray);
        ColorEnd = ThemeSwitcher.GetColorFromTheme("ColorEnd", Colors.LightGray);
    }

    private void OnThemeChanged(object? sender, ThemeDictionary e)
    {
        Dispatcher.Invoke(() =>
        {
            ApplyColors();
        });
    }
}
