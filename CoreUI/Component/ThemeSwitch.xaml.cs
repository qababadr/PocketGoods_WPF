using CoreUI.Local;
using CoreUI.Theme;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for ThemeSwitch.xaml
/// </summary>
public partial class ThemeSwitch : UserControl
{
    public string AID
    {
        get { return (string)GetValue(AIDProperty); }
        set { SetValue(AIDProperty, value); }
    }

    // Using a DependencyProperty as the backing store for AID.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AIDProperty = DependencyProperty.Register(
        "AID",
        typeof(string),
        typeof(ThemeSwitch),
        new PropertyMetadata(nameof(ThemeSwitch))
    );

    public bool IsDarkTheme
    {
        get { return (bool)GetValue(IsDarkThemeProperty); }
        set { SetValue(IsDarkThemeProperty, value); }
    }

    // Using a DependencyProperty as the backing store for IsDarkTheme.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsDarkThemeProperty = DependencyProperty.Register(
        "IsDarkTheme",
        typeof(bool),
        typeof(ThemeSwitch),
        new PropertyMetadata(false, OnIsDarkThemePropertyChanged)
    );

    public ICommand Command
    {
        get { return (ICommand)GetValue(CommandProperty); }
        set { SetValue(CommandProperty, value); }
    }
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        "Command",
        typeof(ICommand),
        typeof(ThemeSwitch)
    );

    public event EventHandler<bool>? IsDarkThemeChanged;

    public ThemeSwitch()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        ThemeSwitcher.ThemeChanged += OnThemeChanged;
    }

    private void OnThemeChanged(object? sender, ThemeDictionary e)
    {
        Dispatcher.Invoke(ApplyBackgroundColor);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        ApplyBackgroundColor();
    }

    private void ApplyBackgroundColor()
    {
        if (PART_ToggleButton.Template.FindName("Track", PART_ToggleButton)
            is Border trackBorder)
        {
            trackBorder.Background
                = ThemeSwitcher.GetBrushFromTheme(
                    "MaterialDesign.Brush.Surface",
                    defaultBrush: Brushes.White
                );
        }
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (PART_ToggleButton != null)
        {
            AutomationProperties.SetHelpText(
                PART_ToggleButton,
                IsDarkTheme ? StringResource.LblSwitchToLightTheme
                : StringResource.LblSwitchToDarkTheme
            );
        }
    }

    private static void OnIsDarkThemePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ThemeSwitch switcher)
        {
            if (e.NewValue is bool newValue
                && newValue != (bool)e.OldValue)
            {
                switcher.IsDarkThemeChanged?.Invoke(switcher, newValue);

                if (switcher.PART_ToggleButton != null)
                {
                    AutomationProperties.SetHelpText(
                        switcher.PART_ToggleButton,
                        newValue ? StringResource.LblSwitchToLightTheme
                        : StringResource.LblSwitchToDarkTheme
                    );
                }

            }
        }
    }
}
