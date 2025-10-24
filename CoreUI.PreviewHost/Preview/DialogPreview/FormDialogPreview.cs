using CoreUI.Component.Dialog;
using CoreUI.Util;
using System.Windows;

namespace CoreUI.PreviewHost.Preview.DialogPreview;

public partial class FormDialogPreview : Window
{
    public FormDialogPreview()
    {
        InitializeComponent();
    }

    private async void Button_Click(object sender, RoutedEventArgs e)
    {
        Form form = new();

        await DialogController.ShowDialog(form, UIConstants.AppDialogHost);
    }
}
