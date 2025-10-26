using Core.Domain.Model;

namespace AuthenticationFeature.Presentation.Component.Auth;

public abstract record AuthEvent;

public sealed record OnRefreshUserData(Action OnRefreshFailed) : AuthEvent;

public sealed record SetAuthenticatedUser(User? User) : AuthEvent;
