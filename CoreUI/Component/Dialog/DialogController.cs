using MaterialDesignThemes.Wpf;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CoreUI.Component.Dialog;

public class DialogController : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public void NotifyOfPropertyChanged([CallerMemberName] string propertyName = "") =>
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public async Task<object?> ShowDialog(
        object? dialogHostId = null,
        DialogOpenedEventHandler? openedAction = null,
        DialogClosingEventHandler? closingAction = null
    ) => await DialogHost.Show(this,
            dialogHostId,
            openedAction,
            closingAction
        );

    public static void TryClose(object? dialogHostId = null)
    {
        try { DialogHost.Close(dialogHostId); }
        catch { }
    }

    public static async Task<object?> ShowDialog(
        object? content,
        object? dialogHostId = null,
        DialogOpenedEventHandler? openedAction = null,
        DialogClosingEventHandler? closingAction = null
    ) => content == null ? throw new ArgumentNullException(nameof(content))
        : await DialogHost.Show(
            content,
            dialogHostId,
            openedAction,
            closingAction
        );
}
