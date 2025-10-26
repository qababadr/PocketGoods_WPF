namespace AuthenticationFeature.Presentation.Component.Auth.Register;

public abstract record RegisterFormEvent;

public sealed record TogglePasswordVisible : RegisterFormEvent;

public sealed record ToggleConfirmPasswordVisible : RegisterFormEvent;

public sealed record SetAlert(
    string Message,
    bool Visible,
    RegisterAlertType AlertType
    ) : RegisterFormEvent;

public sealed record OnReset : RegisterFormEvent;

public sealed record OnResetTextFields : RegisterFormEvent;
