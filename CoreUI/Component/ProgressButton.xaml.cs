using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace CoreUI.Component;

/// <summary>
/// Interaction logic for ProgressButton.xaml
/// </summary>
public partial class ProgressButton : UserControl
{
    public string AID
    {
        get { return (string)GetValue(AIDProperty); }
        set { SetValue(AIDProperty, value); }
    }

    public static readonly DependencyProperty AIDProperty = DependencyProperty.Register(
        "AID",
        typeof(string),
        typeof(ProgressButton),
        new PropertyMetadata(nameof(ProgressButton))
    );

    public static readonly DependencyProperty SlotProperty = DependencyProperty.Register(
        nameof(Slot),
        typeof(object),
        typeof(ProgressButton)
    );

    public object Slot
    {
        get => GetValue(SlotProperty);
        set => SetValue(SlotProperty, value);
    }

    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(ProgressButton),
        new PropertyMetadata(null, OnCommandChanged)
    );

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.Register(
            nameof(CommandParameter),
            typeof(object),
            typeof(ProgressButton)
        );

    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public static readonly DependencyProperty IsLoadingProperty = DependencyProperty.Register(
        nameof(IsLoading),
        typeof(bool),
        typeof(ProgressButton),
        new PropertyMetadata(false)
    );

    public static readonly DependencyProperty IsCommandRunningProperty =
    DependencyProperty.Register(
        nameof(IsCommandRunning),
        typeof(bool),
        typeof(ProgressButton),
        new PropertyMetadata(false)
    );

    public bool IsCommandRunning
    {
        get => (bool)GetValue(IsCommandRunningProperty);
        set => SetValue(IsCommandRunningProperty, value);
    }

    public bool IsLoading
    {
        get => (bool)GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    public ProgressButton()
    {
        InitializeComponent();
    }

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not ProgressButton button)
            return;

        if (e.OldValue is INotifyPropertyChanged oldNotify)
            oldNotify.PropertyChanged -= button.OnCommandPropertyChanged;

        if (e.NewValue is INotifyPropertyChanged newNotify)
            newNotify.PropertyChanged += button.OnCommandPropertyChanged;
    }

    private void OnCommandPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AsyncRelayCommand.IsRunning)
            && sender is IAsyncRelayCommand asyncRelayCommand)
            Dispatcher.Invoke(() => IsCommandRunning = asyncRelayCommand.IsRunning);
    }
}
