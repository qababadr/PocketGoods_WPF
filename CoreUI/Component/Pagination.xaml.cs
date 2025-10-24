using CoreUI.Theme;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for Pagination.xaml
/// </summary>
public partial class Pagination : UserControl
{
    public int PaginationCount
    {
        get { return (int)GetValue(PaginationCountProperty); }
        set { SetValue(PaginationCountProperty, value); }
    }
    public static readonly DependencyProperty PaginationCountProperty = DependencyProperty.Register(
        "PaginationCount",
        typeof(int),
        typeof(Pagination),
        new PropertyMetadata(1, OnPaginationCountChange)
    );

    public int CurrentPage
    {
        get { return (int)GetValue(CurrentPageProperty); }
        set { SetValue(CurrentPageProperty, value); }
    }
    public static readonly DependencyProperty CurrentPageProperty = DependencyProperty.Register(
        "CurrentPage",
        typeof(int),
        typeof(Pagination),
        new PropertyMetadata(1, OnCurrentPageChange)
    );

    public int LastVisiblePageIndex
    {
        get { return (int)GetValue(LastVisiblePageIndexProperty); }
        set { SetValue(LastVisiblePageIndexProperty, value); }
    }
    public static readonly DependencyProperty LastVisiblePageIndexProperty =
        DependencyProperty.Register(
            "LastVisiblePageIndex",
            typeof(int),
            typeof(Pagination),
            new PropertyMetadata(2)
        );

    public ICommand Command
    {
        get { return (ICommand)GetValue(CommandProperty); }
        set { SetValue(CommandProperty, value); }
    }
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        "Command",
        typeof(ICommand),
        typeof(Pagination)
    );

    public double PaginationButtonWidth
    {
        get { return (double)GetValue(PaginationButtonWidthProperty); }
        set { SetValue(PaginationButtonWidthProperty, value); }
    }
    public static readonly DependencyProperty PaginationButtonWidthProperty =
        DependencyProperty.Register(
            nameof(PaginationButtonWidth),
            typeof(double),
            typeof(Pagination),
            new PropertyMetadata(25.0) // default width
        );

    public double PaginationButtonHeight
    {
        get { return (double)GetValue(PaginationButtonHeightProperty); }
        set { SetValue(PaginationButtonHeightProperty, value); }
    }
    public static readonly DependencyProperty PaginationButtonHeightProperty =
        DependencyProperty.Register(
            nameof(PaginationButtonHeight),
            typeof(double),
            typeof(Pagination),
            new PropertyMetadata(25.0) // default height
        );

    public Brush SelectedBackgroundBrush
    {
        get { return (Brush)GetValue(SelectedBackgroundBrushProperty); }
        set { SetValue(SelectedBackgroundBrushProperty, value); }
    }

    // Using a DependencyProperty as the backing store for SelectedBackgroundBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty SelectedBackgroundBrushProperty =
        DependencyProperty.Register(
            "SelectedBackgroundBrush",
            typeof(Brush),
            typeof(Pagination),
            new PropertyMetadata(Brushes.Green)
        );

    public Brush SelectedForegroundBrush
    {
        get { return (Brush)GetValue(SelectedForegroundBrushProperty); }
        set { SetValue(SelectedForegroundBrushProperty, value); }
    }

    // Using a DependencyProperty as the backing store for SelectedForegroundBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty SelectedForegroundBrushProperty =
        DependencyProperty.Register(
            "SelectedForegroundBrush",
            typeof(Brush),
            typeof(Pagination),
            new PropertyMetadata(Brushes.LightGreen)
        );

    public Brush IdleBackgroundBrush
    {
        get { return (Brush)GetValue(IdleBackgroundBrushProperty); }
        set { SetValue(IdleBackgroundBrushProperty, value); }
    }

    // Using a DependencyProperty as the backing store for IdleBackgroundBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IdleBackgroundBrushProperty =
        DependencyProperty.Register(
            "IdleBackgroundBrush",
            typeof(Brush),
            typeof(Pagination),
            new PropertyMetadata(Brushes.LightGray)
        );

    public Brush IdleForegroundBrush
    {
        get { return (Brush)GetValue(IdleForegroundBrushProperty); }
        set { SetValue(IdleForegroundBrushProperty, value); }
    }

    // Using a DependencyProperty as the backing store for IdleForegroundBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IdleForegroundBrushProperty =
        DependencyProperty.Register(
            "IdleForegroundBrush",
            typeof(Brush),
            typeof(Pagination),
            new PropertyMetadata(Brushes.Black)
        );


    private readonly ObservableCollection<string> data = [];
    private bool IsNextEnabled => CurrentPage < PaginationCount;
    private bool IsPreviousEnabled => CurrentPage > 1;


    public Pagination()
    {
        InitializeComponent();

        Loaded += OnLoaded;

        ThemeSwitcher.ThemeChanged += OnThemeChanged;
    }

    private void OnThemeChanged(object? sender, ThemeDictionary e)
    {
        Dispatcher.Invoke(() => ApplyBrushes());
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        ApplyBrushes();

        FillData();

        PART_Pagination.ItemsSource = data;

        UpdateButtonStates();
    }

    private void UpdateButtonStates()
    {
        NextButton.IsEnabled = IsNextEnabled;
        PreviousButton.IsEnabled = IsPreviousEnabled;
    }

    private void ApplyBrushes()
    {
        SelectedBackgroundBrush = ThemeSwitcher.GetBrushFromTheme(
            key: "MaterialDesign.Brush.Primary.Lighter",
            defaultBrush: Brushes.Green
        );

        IdleBackgroundBrush = ThemeSwitcher.GetBrushFromTheme(
            key: "MaterialDesign.Brush.Surface",
            defaultBrush: Brushes.LightGray
        );

        SelectedForegroundBrush = ThemeSwitcher.GetBrushFromTheme(
            key: "MaterialDesign.Brush.Primary",
            defaultBrush: Brushes.Green
        );

        IdleForegroundBrush = ThemeSwitcher.GetBrushFromTheme(
            key: "MaterialDesign.Foreground",
            defaultBrush: Brushes.LightGray
        );

    }

    private void OnNextClick(object sender, RoutedEventArgs e)
    {
        if (CurrentPage < PaginationCount)
        {
            CurrentPage++;
            if (Command?.CanExecute(CurrentPage) == true)
                Command.Execute(CurrentPage);

            FillData();
            PART_Pagination.ItemsSource = data;
        }
    }

    private void OnPreviousClick(object sender, RoutedEventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            if (Command?.CanExecute(CurrentPage) == true)
                Command.Execute(CurrentPage);

            FillData();
            PART_Pagination.ItemsSource = data;
        }
    }

    private void OnPageClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button
            && button.DataContext is string pageStr)
        {
            if (int.TryParse(pageStr, out int page))
            {
                if (Command != null
                    && Command.CanExecute(page)
                    && CurrentPage != page
                )
                {
                    CurrentPage = page;
                    Command.Execute(page);
                }
            }
        }
    }

    private void FillData()
    {
        data.Clear();

        int windowSize = LastVisiblePageIndex;
        int maxPage = PaginationCount;

        if (maxPage < 2)
        {
            data.Add("1");
            return;
        }

        data.Add("1");

        int start,
            end;

        if (CurrentPage <= windowSize)
        {
            start = 2;
            end = Math.Min(windowSize + 1, maxPage - 1);
        }
        else if (CurrentPage >= maxPage - windowSize)
        {
            start = Math.Max(maxPage - windowSize, 2);
            end = maxPage - 1;

            data.Add(". . .");
        }
        else
        {
            start = CurrentPage - windowSize / 2;
            end = CurrentPage + windowSize / 2;

            if (start < 2)
            {
                end += (2 - start);
                start = 2;
            }
            if (end > maxPage - 1)
            {
                start -= (end - (maxPage - 1));
                end = maxPage - 1;
            }
        }

        for (int i = start; i <= end; i++)
            data.Add($"{i}");

        if (end < maxPage - 1)
            data.Add(". . .");

        data.Add($"{maxPage}");
    }

    private static void OnPaginationCountChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Pagination pagination)
        {
            int newCount = (int)e.NewValue;

            if (newCount < 1)
                throw new ArgumentException("The value provided should be greater than 1");

            pagination.FillData();
        }
    }

    private static void OnCurrentPageChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Pagination pagination)
        {
            pagination.FillData();

            pagination.PART_Pagination.ItemsSource = pagination.data;

            pagination.UpdateButtonStates();
        }
    }
}
