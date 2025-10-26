using System.Net.Http;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for AsyncImage.xaml
/// </summary>
public partial class AsyncImage : UserControl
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
        typeof(AsyncImage),
        new PropertyMetadata(nameof(AsyncImage))
    );

    public int QualityLevel
    {
        get => (int)GetValue(QualityLevelProperty);
        set => SetValue(QualityLevelProperty, value);
    }
    public static readonly DependencyProperty QualityLevelProperty = DependencyProperty.Register(
        "QualityLevel",
        typeof(int),
        typeof(AsyncImage),
        new PropertyMetadata(50)
    );

    public Thickness BorderThickness
    {
        get => (Thickness)GetValue(BorderThicknessProperty);
        set => SetValue(BorderThicknessProperty, value);
    }
    public static readonly DependencyProperty BorderThicknessProperty = DependencyProperty.Register(
        "BorderThickness",
        typeof(Thickness),
        typeof(AsyncImage),
        new PropertyMetadata(new Thickness(0))
    );

    public Brush BorderBrush
    {
        get => (Brush)GetValue(BorderBrushProperty);
        set => SetValue(BorderBrushProperty, value);
    }
    public static readonly DependencyProperty BorderBrushProperty = DependencyProperty.Register(
        "BorderBrush",
        typeof(Brush),
        typeof(AsyncImage),
        new PropertyMetadata(Brushes.Transparent)
    );

    public CornerRadius BorderRadius
    {
        get => (CornerRadius)GetValue(BorderRadiusProperty);
        set => SetValue(BorderRadiusProperty, value);
    }
    public static readonly DependencyProperty BorderRadiusProperty = DependencyProperty.Register(
        "BorderRadius",
        typeof(CornerRadius),
        typeof(AsyncImage),
        new PropertyMetadata(new CornerRadius(0))
    );

    public Stretch Stretch
    {
        get => (Stretch)GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }
    public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
        "Stretch",
        typeof(Stretch),
        typeof(AsyncImage),
        new PropertyMetadata(Stretch.UniformToFill)
    );

    public string Url
    {
        get => (string)GetValue(UrlProperty);
        set => SetValue(UrlProperty, value);
    }
    public static readonly DependencyProperty UrlProperty = DependencyProperty.Register(
        "Url",
        typeof(string),
        typeof(AsyncImage),
        new PropertyMetadata(null, OnUrlChanged)
    );

    public object LoadingIndicator
    {
        get => GetValue(LoadingIndicatorProperty);
        set => SetValue(LoadingIndicatorProperty, value);
    }
    public static readonly DependencyProperty LoadingIndicatorProperty =
        DependencyProperty.Register(
            "LoadingIndicator",
            typeof(object),
            typeof(AsyncImage),
            new PropertyMetadata(null)
        );

    public object ErrorIndicator
    {
        get => GetValue(ErrorIndicatorProperty);
        set => SetValue(ErrorIndicatorProperty, value);
    }
    public static readonly DependencyProperty ErrorIndicatorProperty = DependencyProperty.Register(
        "ErrorIndicator",
        typeof(object),
        typeof(AsyncImage),
        new PropertyMetadata(null)
    );

    public static readonly RoutedEvent LoadingStartedEvent =
        EventManager.RegisterRoutedEvent(
            "LoadingStarted",
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(AsyncImage)
        );

    public static void AddLoadingStartedHandler(
        AsyncImage image,
        RoutedEventHandler handler
    ) => image.AddHandler(LoadingStartedEvent, handler);

    public static void RemoveLoadingStartedHandler(
        AsyncImage image,
        RoutedEventHandler handler
    ) => image.RemoveHandler(LoadingStartedEvent, handler);

    public static readonly RoutedEvent LoadingCompletedEvent = EventManager.RegisterRoutedEvent(
        "LoadingCompleted",
        RoutingStrategy.Bubble,
        typeof(RoutedEventHandler),
        typeof(AsyncImage)
    );
    public static void AddLoadingCompletedHandler(AsyncImage image, RoutedEventHandler handler) =>
        image.AddHandler(LoadingCompletedEvent, handler);

    public static void RemoveLoadingCompletedHandler(
        AsyncImage image,
        RoutedEventHandler handler
    ) => image.RemoveHandler(LoadingCompletedEvent, handler);

    public static readonly RoutedEvent LoadingFailedEvent = EventManager.RegisterRoutedEvent(
        "LoadingFailed",
        RoutingStrategy.Bubble,
        typeof(RoutedEventHandler),
        typeof(AsyncImage)
    );
    public static void AddLoadingFailedHandler(AsyncImage image, RoutedEventHandler handler) =>
        image.AddHandler(LoadingFailedEvent, handler);

    public static void RemoveLoadingFailedHandler(AsyncImage image, RoutedEventHandler handler) =>
        image.RemoveHandler(LoadingFailedEvent, handler);

    public AsyncImage()
    {
        InitializeComponent();
        PART_ImageControl.Loaded += LoadImage;
    }

    private async void LoadImage(object sender, RoutedEventArgs e)
    {
        PART_ImageControl.RaiseEvent(new RoutedEventArgs(LoadingStartedEvent));

        PART_LoadingIndicator.Visibility = Visibility.Visible;
        PART_ErrorIndicator.Visibility = Visibility.Collapsed;

        try
        {
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(Url);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync();

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();

            PART_ImageControl.Source = bitmap;

            PART_LoadingIndicator.Visibility = Visibility.Collapsed;
            PART_ImageControl.RaiseEvent(new RoutedEventArgs(LoadingCompletedEvent));
        }
        catch
        {
            PART_LoadingIndicator.Visibility = Visibility.Collapsed;
            PART_ErrorIndicator.Visibility = Visibility.Visible;
            PART_ImageControl.RaiseEvent(new RoutedEventArgs(LoadingFailedEvent));
        }
    }

    private static async void OnUrlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not AsyncImage image)
            return;

        await image.Dispatcher.InvokeAsync(() =>
        {
            image.PART_LoadingIndicator.Visibility = Visibility.Visible;
            image.PART_ErrorIndicator.Visibility = Visibility.Collapsed;
            image.PART_ImageControl.Source = null;
        });

        image.RaiseEvent(new RoutedEventArgs(LoadingStartedEvent));

        if (string.IsNullOrWhiteSpace(image.Url)
            || !Uri.IsWellFormedUriString(image.Url, UriKind.Absolute))
        {
            await image.Dispatcher.InvokeAsync(() =>
            {
                image.PART_LoadingIndicator.Visibility = Visibility.Collapsed;
                image.PART_ErrorIndicator.Visibility = Visibility.Visible;
            });

            image.RaiseEvent(new RoutedEventArgs(LoadingFailedEvent));
            return;
        }

        try
        {
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(image.Url);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync();
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();

            await image.Dispatcher.InvokeAsync(() =>
            {
                image.PART_ImageControl.Source = bitmap;
                image.PART_LoadingIndicator.Visibility = Visibility.Collapsed;
                image.PART_ErrorIndicator.Visibility = Visibility.Collapsed;

                if (!string.IsNullOrWhiteSpace(image.Url))
                    AutomationProperties.SetHelpText(image.PART_ImageControl, image.Url);
                else
                    AutomationProperties.SetHelpText(image.PART_ImageControl, "AsyncImage");

                image.RaiseEvent(new RoutedEventArgs(LoadingCompletedEvent));
            });
        }
        catch
        {
            await image.Dispatcher.InvokeAsync(() =>
            {
                image.PART_ImageControl.Source = null;
                image.PART_LoadingIndicator.Visibility = Visibility.Collapsed;
                image.PART_ErrorIndicator.Visibility = Visibility.Visible;
                image.RaiseEvent(new RoutedEventArgs(LoadingFailedEvent));
            });
        }
    }
}
