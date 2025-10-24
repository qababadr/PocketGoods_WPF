using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for Carousel.xaml
/// </summary>
public partial class Carousel : UserControl
{
    public IEnumerable<string> Source
    {
        get { return (IEnumerable<string>)GetValue(SourceProperty); }
        set { SetValue(SourceProperty, value); }
    }

    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        "Source",
        typeof(IEnumerable<string>),
        typeof(Carousel)
    );

    public CornerRadius BorderRadius
    {
        get => (CornerRadius)GetValue(BorderRadiusProperty);
        set => SetValue(BorderRadiusProperty, value);
    }
    public static readonly DependencyProperty BorderRadiusProperty = DependencyProperty.Register(
        "BorderRadius",
        typeof(CornerRadius),
        typeof(Carousel),
        new PropertyMetadata(new CornerRadius(0))
    );

    public double Timeout
    {
        get { return (double)GetValue(TimeoutProperty); }
        set { SetValue(TimeoutProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Timeout.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TimeoutProperty =
        DependencyProperty.Register("Timeout", typeof(double), typeof(Carousel), new PropertyMetadata(5.0));



    private readonly DispatcherTimer _autoAdvanceTimer;

    public Carousel()
    {
        InitializeComponent();
        _autoAdvanceTimer = new()
        {
            Interval = TimeSpan.FromSeconds(Timeout)
        };
        _autoAdvanceTimer.Tick += AutoAdvanceTimerTick;
        _autoAdvanceTimer.Start();
    }

    private void AutoAdvanceTimerTick(object? sender, EventArgs e)
    {
        var nextCommand = NavigationCommands.BrowseForward;
        if (nextCommand.CanExecute(null, FlipView))
        {
            nextCommand.Execute(null, FlipView);
        }
        else
        {
            FlipView.SelectedIndex = 0;
        }
    }
}
