using Core.Domain.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace ProductFeature.Presentation.Component;

/// <summary>
/// Interaction logic for SearchInput.xaml
/// </summary>
public partial class SearchInput : UserControl
{
    public static readonly DependencyProperty QueryProperty = DependencyProperty.Register(
        nameof(Query),
        typeof(string),
        typeof(SearchInput),
        new FrameworkPropertyMetadata(
            default(string),
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
        )
    );

    public string Query
    {
        get => (string)GetValue(QueryProperty);
        set => SetValue(QueryProperty, value);
    }


    public string SearchLabel
    {
        get { return (string)GetValue(SearchLabelProperty); }
        set { SetValue(SearchLabelProperty, value); }
    }

    // Using a DependencyProperty as the backing store for SearchLabel.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty SearchLabelProperty = DependencyProperty.Register(
        "SearchLabel",
        typeof(string),
        typeof(SearchInput),
        new PropertyMetadata(string.Empty)
    );

    public bool IsProcessing
    {
        get { return (bool)GetValue(IsProcessingProperty); }
        set { SetValue(IsProcessingProperty, value); }
    }

    // Using a DependencyProperty as the backing store for IsProcessing.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsProcessingProperty = DependencyProperty.Register(
        "IsProcessing",
        typeof(bool),
        typeof(SearchInput),
        new PropertyMetadata(false)
    );

    public double RequiredWidth
    {
        get { return (double)GetValue(RequiredWidthProperty); }
        set { SetValue(RequiredWidthProperty, value); }
    }

    // Using a DependencyProperty as the backing store for RequiredWidth.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty RequiredWidthProperty = DependencyProperty.Register(
        "RequiredWidth",
        typeof(double),
        typeof(SearchInput),
        new PropertyMetadata(300.0)
    );

    public List<ProductPreview> SuggestedProducts
    {
        get { return (List<ProductPreview>)GetValue(SuggestedProductsProperty); }
        set { SetValue(SuggestedProductsProperty, value); }
    }

    // Using a DependencyProperty as the backing store for SuggestedProducts.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty SuggestedProductsProperty =
        DependencyProperty.Register(
            "SuggestedProducts",
            typeof(List<ProductPreview>),
            typeof(SearchInput),
            new PropertyMetadata()
        );

    public double AutoCompleteMaxHeight
    {
        get { return (double)GetValue(AutoCompleteMaxHeightProperty); }
        set { SetValue(AutoCompleteMaxHeightProperty, value); }
    }

    // Using a DependencyProperty as the backing store for AutoCompleteMaxHeight.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AutoCompleteMaxHeightProperty =
        DependencyProperty.Register("AutoCompleteMaxHeight", typeof(double), typeof(SearchInput), new PropertyMetadata(400d));



    public event EventHandler<string>? Search;

    public event EventHandler? Clear;

    public event EventHandler<ProductPreview>? SuggestedProductSelected;

    private double? _originalWidth;

    public SearchInput()
    {
        InitializeComponent();
    }

    private void OnHasFocusChanged(object sender, bool hasFocus)
    {
        if (sender is FrameworkElement element)
        {
            if (!_originalWidth.HasValue)
            {
                _originalWidth =
                    double.IsNaN(element.Width) || element.Width == 0
                    ? element.ActualWidth : element.Width;
            }

            double targetWidth = hasFocus
                ? _originalWidth.Value + 150 : _originalWidth.Value;

            var animation = new DoubleAnimation
            {
                To = targetWidth,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut },
            };

            element.BeginAnimation(WidthProperty, animation);
        }
    }

    private void OnSuggestedItemSelected(object sender, object item)
    {
        if (item is ProductPreview product)
        {
            SuggestedProductSelected?.Invoke(this, product);
        }
    }

    private void OnClearClick(object sender, MouseButtonEventArgs e)
    {
        Clear?.Invoke(this, e);
    }

    private void OnSearchClick(object sender, RoutedEventArgs e)
    {
        Search?.Invoke(this, Query);
    }
}
