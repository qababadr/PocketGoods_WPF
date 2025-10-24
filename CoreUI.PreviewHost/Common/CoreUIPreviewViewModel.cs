using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Mock;
using CoreUI.Theme;
using System.ComponentModel.DataAnnotations;
using System.Windows;

namespace CoreUI.PreviewHost.Common;

internal partial class CoreUIPreviewViewModel : ObservableValidator
{
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Email is required")]
    private string email = "";

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "password is required")]
    private string password = "";

    [Required(ErrorMessage = "search query is required")]
    [NotifyDataErrorInfo]
    [ObservableProperty]
    private string searchQuery = "";

    [ObservableProperty]
    private List<ProductPreview> suggestions = [];

    [ObservableProperty]
    private bool isPassowrdVisible = false;

    [ObservableProperty]
    private string? emailError = string.Empty;

    [ObservableProperty]
    private string? passwordError = string.Empty;

    [ObservableProperty]
    private List<string> breadcrumbItems = ["Home", "Product Detail"];

    [ObservableProperty]
    private bool isVisible = false;

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private int currentPage = 1;

    [ObservableProperty]
    private bool isDarkTheme = true;

    public void ToggleVisible()
    {
        IsVisible = !IsVisible;
    }

    [RelayCommand]
    private void OnNextPage()
    {
        CurrentPage++;
    }

    [RelayCommand]
    private async Task OnLogin()
    {
        IsLoading = true;
        await Task.Delay(2000);
        IsLoading = false;
        MessageBox.Show($"Logged in with {Email}");
    }

    partial void OnSearchQueryChanged(string value)
    {
        Task.Delay(500)
            .ContinueWith(_ =>
            {
                Suggestions = [
                    ..MockData
                    .SuggestedProducts(value)
                    .Data
                    .Select(item => item.ToProductPreview())
                ];
            },
            TaskScheduler.FromCurrentSynchronizationContext()
        );
    }

    public void TogglePasswordVisibility()
    {
        IsPassowrdVisible = !IsPassowrdVisible;
    }

    [RelayCommand]
    private void OnSwitchTheme()
    {
        if (IsDarkTheme)
        {
            ThemeSwitcher.ApplyLightTheme();
            IsDarkTheme = false;
        }
        else
        {
            ThemeSwitcher.ApplyDarkTheme();
            IsDarkTheme = true;
        }
    }
}
