using System.Windows;
using System.Windows.Controls;

namespace ProductFeature.Presentation.Component;

/// <summary>
/// Interaction logic for SearchSuggestionItem.xaml
/// </summary>
public partial class SearchSuggestionItem : UserControl
{
    public long ProductId
    {
        get { return (long)GetValue(ProductIdProperty); }
        set { SetValue(ProductIdProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ProductId.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ProductIdProperty = DependencyProperty.Register(
        "ProductId",
        typeof(long),
        typeof(SearchSuggestionItem),
        new PropertyMetadata(0L)
    );

    public string? Thumbnail
    {
        get { return (string?)GetValue(ThumbnailProperty); }
        set { SetValue(ThumbnailProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Thumbnail.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ThumbnailProperty = DependencyProperty.Register(
        "Thumbnail",
        typeof(string),
        typeof(SearchSuggestionItem),
        new PropertyMetadata(string.Empty)
    );

    public string Title
    {
        get { return (string)GetValue(TitleProperty); }
        set { SetValue(TitleProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Title.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        "Title",
        typeof(string),
        typeof(SearchSuggestionItem),
        new PropertyMetadata(string.Empty)
    );

    public string Category
    {
        get { return (string)GetValue(CategoryProperty); }
        set { SetValue(CategoryProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Category.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register(
        "Category",
        typeof(string),
        typeof(SearchSuggestionItem),
        new PropertyMetadata(string.Empty)
    );

    public SearchSuggestionItem()
    {
        InitializeComponent();
    }
}
