using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CoreUI.Component;

public class Card : ContentControl
{
    public static readonly DependencyProperty CardBackgroundProperty = DependencyProperty.Register(
        nameof(CardBackground),
        typeof(Brush),
        typeof(Card),
        new PropertyMetadata(Brushes.White)
    );

    public Brush CardBackground
    {
        get => (Brush)GetValue(CardBackgroundProperty);
        set => SetValue(CardBackgroundProperty, value);
    }

    public static readonly DependencyProperty BorderRadiusProperty = DependencyProperty.Register(
        nameof(BorderRadius),
        typeof(CornerRadius),
        typeof(Card),
        new PropertyMetadata(new CornerRadius(0))
    );

    public CornerRadius BorderRadius
    {
        get => (CornerRadius)GetValue(BorderRadiusProperty);
        set => SetValue(BorderRadiusProperty, value);
    }

    static Card()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(Card),
            new FrameworkPropertyMetadata(typeof(Card))
        );
    }
}
