using Core.Domain.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace ProductFeature.Presentation.Component;

internal class ProductCardMenuAnimationHelper
{
    public static readonly DependencyProperty IsMenuInFrameProperty =
       DependencyProperty.RegisterAttached(
           "IsMenuInFrame",
           typeof(bool),
           typeof(ProductCardMenuAnimationHelper),
           new PropertyMetadata(false)
       );

    public static bool GetIsMenuInFrame(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsMenuInFrameProperty);
    }

    public static void SetIsMenuInFrame(DependencyObject obj, bool value)
    {
        obj.SetValue(IsMenuInFrameProperty, value);
    }
}

public partial class ProductCard : UserControl
{
    public required ProductPreview Product
    {
        get { return (ProductPreview)GetValue(ProductProperty); }
        set { SetValue(ProductProperty, value); }
    }
    public static readonly DependencyProperty ProductProperty = DependencyProperty.Register(
        "Product",
        typeof(ProductPreview),
        typeof(ProductCard),
        new PropertyMetadata(default(ProductPreview))
    );

    public bool IsAuthenticated
    {
        get { return (bool)GetValue(IsAuthenticatedProperty); }
        set { SetValue(IsAuthenticatedProperty, value); }
    }
    public static readonly DependencyProperty IsAuthenticatedProperty = DependencyProperty.Register(
        "IsAuthenticated",
        typeof(bool),
        typeof(ProductCard),
        new PropertyMetadata(false)
    );

    public bool InWishlist
    {
        get { return (bool)GetValue(InWishlistProperty); }
        set { SetValue(InWishlistProperty, value); }
    }
    private static readonly DependencyProperty InWishlistProperty = DependencyProperty.Register(
        "InWishlist",
        typeof(bool),
        typeof(ProductCard),
        new PropertyMetadata(false)
    );

    public ICommand ToggleWishlistCommand
    {
        get { return (ICommand)GetValue(ToggleWishlistCommandProperty); }
        set { SetValue(ToggleWishlistCommandProperty, value); }
    }

    public static readonly DependencyProperty ToggleWishlistCommandProperty =
        DependencyProperty.Register(
            "ToggleWishlistCommand",
            typeof(ICommand),
            typeof(ProductCard),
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
            typeof(ProductCard),
            new PropertyMetadata(null)
        );

    public event EventHandler<long>? LearMoreClick;

    public ProductCard()
    {
        InitializeComponent();
    }

    private void OnLearnMoreClick(object sender, RoutedEventArgs e)
    {
        LearMoreClick?.Invoke(this, Product.Id);
    }

    private void OnShowMenuAnimationCompleted(object? sender, EventArgs e)
    {
        ProductCardMenuAnimationHelper.SetIsMenuInFrame(this, true);
    }

    private void OnHideMenuAnimationCompleted(object? sender, EventArgs e)
    {
        ProductCardMenuAnimationHelper.SetIsMenuInFrame(this, false);
    }

    private void Grid_MouseEnter(object sender, MouseEventArgs e)
    {
        var storyboard = new Storyboard();

        var slideIn = new DoubleAnimation
        {
            From = -50,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        };

        Storyboard.SetTarget(slideIn, LearnMoreButton);
        Storyboard.SetTargetProperty(
            slideIn,
            new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)")
        );

        var fadeIn = new DoubleAnimation
        {
            From = 0,
            To = 1,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        };
        Storyboard.SetTarget(fadeIn, LearnMoreButton);
        Storyboard.SetTargetProperty(
            fadeIn,
            new PropertyPath(OpacityProperty)
        );

        storyboard.Children.Add(slideIn);
        storyboard.Children.Add(fadeIn);

        LearnMoreButton.Visibility = Visibility.Visible;

        storyboard.Begin();

        if (!ProductCardMenuAnimationHelper.GetIsMenuInFrame(this))
        {
            Storyboard showMenuAnimation = (Storyboard)Resources["ShowMenuAnimationStoryboard"];
            showMenuAnimation.Begin();
        }
        else
        {
            Storyboard showMenuAnimation = (Storyboard)Resources["HideMenuAnimationStoryboard"];
            showMenuAnimation.Begin();
        }
    }

    private void Grid_MouseLeave(object sender, MouseEventArgs e)
    {
        var storyboard = new Storyboard();

        var slideOut = new DoubleAnimation
        {
            From = 0,
            To = -50,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        };
        Storyboard.SetTarget(slideOut, LearnMoreButton);
        Storyboard.SetTargetProperty(
            slideOut,
            new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)")
        );

        var fadeOut = new DoubleAnimation
        {
            From = 1,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        };
        Storyboard.SetTarget(fadeOut, LearnMoreButton);
        Storyboard.SetTargetProperty(fadeOut, new PropertyPath(UIElement.OpacityProperty));

        storyboard.Children.Add(slideOut);
        storyboard.Children.Add(fadeOut);

        slideOut.Completed += (_, _) =>
        {
            LearnMoreButton.Visibility = Visibility.Hidden;
        };

        storyboard.Begin();

        if (ProductCardMenuAnimationHelper.GetIsMenuInFrame(this))
        {
            var hideMenuAnimation = (Storyboard)Resources["HideMenuAnimationStoryboard"];
            hideMenuAnimation.Completed += OnHideMenuAnimationCompleted;
            hideMenuAnimation.Begin();
        }
    }
}
