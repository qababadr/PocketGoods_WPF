namespace AuthenticationFeature.Presentation.Component.Auth.Login;

public abstract record LoginFormEvent;

public sealed record TogglePasswordVisible : LoginFormEvent;

public sealed record SetAlert(string Message, bool Visible) : LoginFormEvent;

public sealed record ResetTextFields() : LoginFormEvent;
