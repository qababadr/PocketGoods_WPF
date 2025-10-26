using CoreUI.Theme;
using CoreUI.Util;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace AuthenticationFeature.Presentation.Component;

/// <summary>
/// Interaction logic for UserMenu.xaml
/// </summary>
public partial class UserMenu : UserControl
{
    public bool IsMenuOpen
    {
        get { return (bool)GetValue(IsMenuOpenProperty); }
        set { SetValue(IsMenuOpenProperty, value); }
    }

    // Using a DependencyProperty as the backing store for IsMenuOpen.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsMenuOpenProperty = DependencyProperty.Register(
        "IsMenuOpen",
        typeof(bool),
        typeof(UserMenu),
        new PropertyMetadata(false)
    );

    public string Initials
    {
        get { return (string)GetValue(InitialsProperty); }
        set { SetValue(InitialsProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Initials.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty InitialsProperty = DependencyProperty.Register(
        "Initials",
        typeof(string),
        typeof(UserMenu),
        new PropertyMetadata(string.Empty)
    );

    public bool IsDarkTheme
    {
        get { return (bool)GetValue(IsDarkThemeProperty); }
        set { SetValue(IsDarkThemeProperty, value); }
    }

    public static readonly DependencyProperty IsDarkThemeProperty = DependencyProperty.Register(
        "IsDarkTheme",
        typeof(bool),
        typeof(UserMenu),
        new PropertyMetadata(false)
    );

    public int WishlistCount
    {
        get { return (int)GetValue(WishlistCountProperty); }
        set { SetValue(WishlistCountProperty, value); }
    }

    // Using a DependencyProperty as the backing store for WishlistCount.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty WishlistCountProperty = DependencyProperty.Register(
        "WishlistCount",
        typeof(int),
        typeof(UserMenu),
        new PropertyMetadata(0)
    );

    public ICommand ThemeSwitchCommand
    {
        get { return (ICommand)GetValue(ThemeSwitchCommandProperty); }
        set { SetValue(ThemeSwitchCommandProperty, value); }
    }
    public static readonly DependencyProperty ThemeSwitchCommandProperty =
        DependencyProperty.Register("ThemeSwitchCommand", typeof(ICommand), typeof(UserMenu));

    public ICommand LogoutCommand
    {
        get { return (ICommand)GetValue(LogoutCommandProperty); }
        set { SetValue(LogoutCommandProperty, value); }
    }

    // Using a DependencyProperty as the backing store for LogoutCommand.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty LogoutCommandProperty = DependencyProperty.Register(
        "LogoutCommand",
        typeof(ICommand),
        typeof(UserMenu)
    );

    public event EventHandler? OnUserMenuClick;
    public event EventHandler? OnWishlistClick;

    public UserMenu()
    {
        InitializeComponent();
        Loaded += (s, e) => OnLoaded(s, IsDarkTheme);
        ThemeToggle.IsDarkThemeChanged += OnLoaded;
    }

    private void OnLoaded(object? s, bool isDarkTheme)
    {
        if (PART_Menu.Template.FindName("PART_ToggleButton", PART_Menu)
            is Button toggleButton)
        {
            AutomationProperties.SetAutomationId(
                toggleButton,
                UIConstants.AIUserMenuButton
            );
        }

        Dispatcher.BeginInvoke(new Action(() =>
        {
            var theme = ThemeSwitcher.GetMDTheme();

            WishlistIcon.OverrideFillColor = theme.Foreground;
            ThemeIcon.OverrideFillColor = theme.Foreground;
            LogoutIcon.OverrideFillColor = theme.Foreground;

        }), DispatcherPriority.Loaded);
    }

    private void OnMenuClick(object sender, RoutedEventArgs e)
    {
        OnUserMenuClick?.Invoke(this, e);
        PART_Menu.IsPopupOpen = true;
    }

    private void OnWishlistMenuClick(object sender, RoutedEventArgs e)
    {
        OnWishlistClick?.Invoke(this, e);
        PART_Menu.IsPopupOpen = false;
    }
}
