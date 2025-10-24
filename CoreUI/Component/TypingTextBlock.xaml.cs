using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for TypingTextBlock.xaml
/// </summary>
public partial class TypingTextBlock : UserControl
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(TypingTextBlock),
        new PropertyMetadata("", OnTextChanged)
    );

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly DependencyProperty TextFontSizeProperty = DependencyProperty.Register(
        nameof(FontSize),
        typeof(double),
        typeof(TypingTextBlock),
        new PropertyMetadata(14.0)
    );

    public new double FontSize
    {
        get => (double)GetValue(TextFontSizeProperty);
        set => SetValue(TextFontSizeProperty, value);
    }

    public static readonly DependencyProperty ForegroundColorProperty = DependencyProperty.Register(
        nameof(Foreground),
        typeof(Brush),
        typeof(TypingTextBlock),
        new PropertyMetadata(Brushes.Black)
    );
    public new Brush Foreground
    {
        get => (Brush)GetValue(ForegroundColorProperty);
        set => SetValue(ForegroundColorProperty, value);
    }

    public static readonly DependencyProperty TextFontFamilyProperty = DependencyProperty.Register(
        nameof(FontFamily),
        typeof(FontFamily),
        typeof(TypingTextBlock),
        new PropertyMetadata(SystemFonts.MessageFontFamily)
    );
    public new FontFamily FontFamily
    {
        get => (FontFamily)GetValue(TextFontFamilyProperty);
        set => SetValue(TextFontFamilyProperty, value);
    }

    public static readonly DependencyProperty TextWrappingProperty = DependencyProperty.Register(
        nameof(TextWrapping),
        typeof(TextWrapping),
        typeof(TypingTextBlock),
        new PropertyMetadata(TextWrapping.Wrap)
    );

    public TextWrapping TextWrapping
    {
        get => (TextWrapping)GetValue(TextWrappingProperty);
        set => SetValue(TextWrappingProperty, value);
    }

    public static readonly DependencyProperty TypingSpeedProperty = DependencyProperty.Register(
        nameof(TypingSpeed),
        typeof(uint),
        typeof(TypingTextBlock),
        new PropertyMetadata((uint)50, OnTypingSpeedChanged)
    );

    public uint TypingSpeed
    {
        get => (uint)GetValue(TypingSpeedProperty);
        set => SetValue(TypingSpeedProperty, value);
    }

    public static readonly DependencyProperty TextStyleProperty = DependencyProperty.Register(
        "TextStyle",
        typeof(Style),
        typeof(TypingTextBlock)
    );
    public Style TextStyle
    {
        get { return (Style)GetValue(TextStyleProperty); }
        set { SetValue(TextStyleProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Alignment.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AlignmentProperty = DependencyProperty.Register(
        "Alignment",
        typeof(TextAlignment),
        typeof(TypingTextBlock),
        new PropertyMetadata(TextAlignment.Right)
    );
    public TextAlignment Alignment
    {
        get { return (TextAlignment)GetValue(AlignmentProperty); }
        set { SetValue(AlignmentProperty, value); }
    }


    // Using a DependencyProperty as the backing store for LineHeight.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty LineHeightProperty = DependencyProperty.Register(
        "LineHeight",
        typeof(double),
        typeof(TypingTextBlock),
        new PropertyMetadata(10.0)
    );

    public double LineHeight
    {
        get { return (double)GetValue(LineHeightProperty); }
        set { SetValue(LineHeightProperty, value); }
    }

    private readonly DispatcherTimer _timer = new();
    private string _fullText = string.Empty;
    private int _charIndex = 0;

    public TypingTextBlock()
    {
        InitializeComponent();

        _timer.Tick += (_, _) =>
        {
            if (_charIndex < _fullText.Length)
            {
                PART_TextBlock.Text += _fullText[_charIndex];
                _charIndex++;
            }
            else
            {
                _timer.Stop();
            }
        };
    }

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TypingTextBlock control
            && e.NewValue is string newText)
        {
            control.StartTyping(newText);
        }
    }

    private void StartTyping(string newText)
    {
        _timer.Stop();
        _charIndex = 0;
        _fullText = newText;

        PART_TextBlock.Text = "";

        _timer.Interval = TimeSpan.FromMilliseconds(TypingSpeed);
        _timer.Start();
    }

    private static void OnTypingSpeedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TypingTextBlock control)
        {
            control._timer.Interval = TimeSpan.FromMilliseconds(control.TypingSpeed);
        }
    }
}
