// Ignore Spelling: Wishlist

using CoreUI.Local;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ProductFeature.Presentation.Component;

/// <summary>
/// Interaction logic for ToggleWishlistButton.xaml
/// </summary>
public partial class ToggleWishlistButton : UserControl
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
        typeof(ToggleWishlistButton),
        new PropertyMetadata(nameof(ToggleWishlistButton))
    );

    public static readonly DependencyProperty InWishlistProperty = DependencyProperty.Register(
        nameof(InWishlist),
        typeof(bool),
        typeof(ToggleWishlistButton),
        new PropertyMetadata(false, InWishlistChanged)
    );

    public bool InWishlist
    {
        get => (bool)GetValue(InWishlistProperty);
        set => SetValue(InWishlistProperty, value);
    }

    public ICommand ToggleWishlistCommand
    {
        get { return (ICommand)GetValue(ToggleWishlistCommandProperty); }
        set { SetValue(ToggleWishlistCommandProperty, value); }
    }

    public static readonly DependencyProperty ToggleWishlistCommandProperty =
        DependencyProperty.Register(
            "ToggleWishlistCommand",
            typeof(ICommand),
            typeof(ToggleWishlistButton),
            new PropertyMetadata(null)
        );

    public object ToggleWishlistCommandParameter
    {
        get { return GetValue(ToggleWishlistCommandParameterProperty); }
        set { SetValue(ToggleWishlistCommandParameterProperty, value); }
    }

    public static readonly DependencyProperty ToggleWishlistCommandParameterProperty =
        DependencyProperty.Register(
            "ToggleWishlistCommandParameter",
            typeof(object),
            typeof(ToggleWishlistButton),
            new PropertyMetadata(null)
        );

    public Brush Background
    {
        get { return (Brush)GetValue(BackgroundProperty); }
        set { SetValue(BackgroundProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Background.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty BackgroundProperty = DependencyProperty.Register(
        "Background",
        typeof(Brush),
        typeof(ToggleWishlistButton),
        new PropertyMetadata(Brushes.White)
    );

    public ToggleWishlistButton()
    {
        InitializeComponent();
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        AutomationProperties.SetHelpText(
            PART_Button,
            InWishlist ? StringResource.LblRemoveFromWishlist : StringResource.LblAddToWishlist
        );
    }

    private static void InWishlistChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ToggleWishlistButton button && button.PART_Button != null)
        {
            bool inWishlist = (bool)e.NewValue;
            AutomationProperties.SetHelpText(
                button.PART_Button,
                inWishlist ? StringResource.LblRemoveFromWishlist : StringResource.LblAddToWishlist
            );
        }
    }

    private void OnToggleWishlistClick(object sender, RoutedEventArgs e)
    {
        InWishlist = !InWishlist;
        StartPulseAnimation();
        if (ToggleWishlistCommand?.CanExecute(null) ?? false)
        {
            ToggleWishlistCommand.Execute(null);
        }
    }

    private void StartPulseAnimation()
    {
        var wishlistIcon = GetWishlistIconBorder();

        if (wishlistIcon == null)
            return;

        ScaleTransform scaleTransform;

        if (wishlistIcon.RenderTransform is ScaleTransform existingScale)
        {
            if (existingScale.IsFrozen)
            {
                scaleTransform = new ScaleTransform(1, 1);
                wishlistIcon.RenderTransform = scaleTransform;
            }
            else
            {
                scaleTransform = existingScale;
            }
        }
        else
        {
            scaleTransform = new ScaleTransform(1, 1);
            wishlistIcon.RenderTransform = scaleTransform;
        }

        var animation = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(300),
        };

        animation
            .KeyFrames
            .Add(new EasingDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.Zero)));

        animation
            .KeyFrames
            .Add(
            new EasingDoubleKeyFrame(1.2, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(150)))
            {
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseOut },
            }
        );

        animation
            .KeyFrames
            .Add(
            new EasingDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(300)))
            {
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseIn },
            }
        );

        scaleTransform.BeginAnimation(
            ScaleTransform.ScaleXProperty,
            animation
        );
        scaleTransform.BeginAnimation(
            ScaleTransform.ScaleYProperty,
            animation
        );
    }

    private Border? GetWishlistIconBorder()
    {
        if (PART_Button.Template.FindName("WishlistIcon", PART_Button) is Border border)
            return border;
        return null;
    }
}
