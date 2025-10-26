using System.Windows;
using System.Windows.Controls;

namespace ProductFeature.Presentation.Component;

/// <summary>
/// Interaction logic for ProductsLoadingIndicator.xaml
/// </summary>
public partial class ProductsLoadingIndicator : UserControl
{
    public static string[] ProductsSkeleton { get; }
        = [.. Enumerable.Repeat("", 9)];
    public ProductsLoadingIndicator()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        foreach (var _ in ProductsSkeleton)
        {
            PART_Panel.Children.Add(new CardSkeleton());
        }
    }
}
