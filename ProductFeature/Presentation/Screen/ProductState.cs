using Core.Domain.Model;
using System.Collections.ObjectModel;

namespace ProductFeature.Presentation.Screen;

public record ProductState
{
    public ObservableCollection<ProductPreview> Products { get; init; } = [];
    public ObservableCollection<ProductPreview> SearchResult { get; init; } = [];
    public int LastPage { get; init; } = 1;
    public bool IsPageLoading { get; init; } = false;
    public int CurrentPage { get; init; } = 1;
    public bool IsSearching { get; init; } = false;
    public Product? Product { get; init; } = null;
    public List<ProductPreview> SuggestedProducts { get; init; } = [];
    public List<string> NavigationItems { get; init; } = ["Home", "Product"];
    public static ProductState Empty => new();
}
