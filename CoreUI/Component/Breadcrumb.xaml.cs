using System.Windows;
using System.Windows.Controls;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for Breadcrumb.xaml
/// </summary>
public partial class Breadcrumb : UserControl
{
    public static readonly DependencyProperty BreadcrumbItemsProperty = DependencyProperty.Register(
        "BreadcrumbItems",
        typeof(List<string>),
        typeof(Breadcrumb)
    );

    public List<string> BreadcrumbItems
    {
        get { return (List<string>)GetValue(BreadcrumbItemsProperty); }
        set
        {
            SetValue(BreadcrumbItemsProperty, value);
        }
    }

    public delegate void BreadcrumbItemClickEventHandler(
        object sender,
        RoutedEventArgs e,
        string itemName
    );
    public event BreadcrumbItemClickEventHandler? BreadcrumbItemClick;

    public Breadcrumb()
    {
        InitializeComponent();
        BreadcrumbItems = [];
    }

    private void OnBreadCrumbItemClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button
            && button.DataContext is string clickedItem)
        {
            int index = BreadcrumbItems.IndexOf(clickedItem);

            if (index >= 0)
            {
                var newItems = BreadcrumbItems
                    .Take(index + 1)
                    .ToList();

                BreadcrumbItems.Clear();

                foreach (var item in newItems)
                {
                    BreadcrumbItems.Add(item);
                }
            }
            BreadcrumbItemClick?.Invoke(this, e, clickedItem);
        }
    }
}
