namespace AuthenticationFeature.Presentation.Component.Auth.Login;

public sealed record LoginFormState
{
    public bool IsPasswordVisible { get; init; } = false;
    public bool IsLoading { get; init; } = false;
    public string AlertText { get; init; } = string.Empty;
    public bool AlertVisible { get; init; } = false;
    public static LoginFormState Empty => new();
}
