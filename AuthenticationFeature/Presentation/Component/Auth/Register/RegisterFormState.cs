namespace AuthenticationFeature.Presentation.Component.Auth.Register;

public enum RegisterAlertType
{
    Success, Error
}

public sealed record RegisterFormState
{
    public bool IsPasswordVisible { get; init; } = false;
    public bool IsConfirmPasswordVisible { get; init; } = false;
    public bool IsLoading { get; init; } = false;
    public string AlertText { get; init; } = string.Empty;
    public bool AlertVisible { get; init; } = false;
    public RegisterAlertType AlertType { get; init; } = RegisterAlertType.Error;
    public static RegisterFormState Empty => new();
}
