using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Core.Util.Extension;

public static class ObservableValidatorExtension
{
    public static string? GetValidationErrorMessage(
        this ObservableValidator viewModel,
        string propertyName
    )
    {
        return viewModel
            .GetErrors(propertyName)
            ?.OfType<ValidationResult>()
            .Select(e => e.ErrorMessage)
            .FirstOrDefault(e => !string.IsNullOrWhiteSpace(e));
    }
}
