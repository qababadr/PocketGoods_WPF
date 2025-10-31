using Core.Util.Extension;
using CoreUI.Component.Dialog;
using CoreUI.PreviewHost.Common;
using CoreUI.Util;
using System.Windows;
using System.Windows.Controls;

namespace CoreUI.PreviewHost.Preview.DialogPreview;

/// <summary>
/// Interaction logic for Form.xaml
/// </summary>
public partial class Form : UserControl
{
    private readonly CoreUIPreviewViewModel _viewModel;
    public Form()
    {
        InitializeComponent();

        _viewModel = new CoreUIPreviewViewModel();

        Loaded += (s, e) =>
        {
            _viewModel.EmailError = _viewModel.GetValidationErrorMessage(nameof(_viewModel.Email));
            _viewModel.PasswordError = _viewModel.GetValidationErrorMessage(nameof(_viewModel.Password));
        };

        _viewModel.ErrorsChanged += (sender, e) =>
        {
            switch (e.PropertyName)
            {
                case nameof(_viewModel.Email):
                    _viewModel.EmailError = _viewModel.GetValidationErrorMessage(nameof(_viewModel.Email));
                    break;

                case nameof(_viewModel.Password):
                    _viewModel.PasswordError = _viewModel.GetValidationErrorMessage(nameof(_viewModel.Password));
                    break;
                default:
                    break;
            }
        };

        DataContext = _viewModel;
    }

    private void Close_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        DialogController.TryClose(UIConstants.AppDialogHost);
    }

    private void OnTogglePasswordVisible(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        _viewModel.TogglePasswordVisibility();
    }

    private void OnSearch(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        MessageBox.Show($"SVG Image clicked! performing search now {_viewModel.SearchQuery} ...!");
    }
}
