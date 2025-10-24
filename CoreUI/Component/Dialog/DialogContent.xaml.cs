using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CoreUI.Component.Dialog;

/// <summary>
/// Interaction logic for DialogContent.xaml
/// </summary>
public partial class DialogContent : UserControl, INotifyPropertyChanged
{

    public Brush HeaderBackground
    {
        get { return (Brush)GetValue(HeaderBackgroundProperty); }
        set { SetValue(HeaderBackgroundProperty, value); }
    }

    // Using a DependencyProperty as the backing store for HeaderBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderBackgroundProperty =
        DependencyProperty.Register(
            "HeaderBackground",
            typeof(Brush),
            typeof(DialogContent),
            new PropertyMetadata(Brushes.White)
        );



    public object Header
    {
        get { return (object)GetValue(HeaderProperty); }
        set { SetValue(HeaderProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Header.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(
            "Header",
            typeof(object),
            typeof(DialogContent)
        );


    public object MainContent
    {
        get { return (object)GetValue(MainContentProperty); }
        set { SetValue(MainContentProperty, value); }
    }

    // Using a DependencyProperty as the backing store for MainContent.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MainContentProperty =
        DependencyProperty.Register(
            "MainContent",
            typeof(object),
            typeof(DialogContent),
            new FrameworkPropertyMetadata(
                default,
                FrameworkPropertyMetadataOptions.AffectsParentArrange
                | FrameworkPropertyMetadataOptions.AffectsParentMeasure
                | FrameworkPropertyMetadataOptions.AffectsRender
                | FrameworkPropertyMetadataOptions.AffectsMeasure,
                Refresh
            )
        );

    public object Footer
    {
        get { return (object)GetValue(FooterProperty); }
        set { SetValue(FooterProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Footer.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty FooterProperty = DependencyProperty.Register(
        "Footer",
        typeof(object),
        typeof(DialogContent),
        new PropertyMetadata(null)
    );

    public event PropertyChangedEventHandler? PropertyChanged;

    public void NotifyOfPropertyChanged([CallerMemberName] string propertyName = "") =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public DialogContent() => InitializeComponent();

    public DialogContent(UserControl mainContent)
        : this() => MainContent = mainContent;

    public void UpdateMainContent() => NotifyOfPropertyChanged(nameof(MainContent));

    private static void Refresh(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DialogContent dialog)
        {
            dialog.Refresh();
        }
    }

    private void Refresh() => NotifyOfPropertyChanged(nameof(MainContent));
}
