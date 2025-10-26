namespace AuthenticationFeature.Domain.UseCase;

public sealed class AuthenticationUseCases(
    GetCachedAuthenticatedUserUseCase getCachedAuthenticatedUser,
    LogoutUseCase logout,
    ClearCachedUserUseCase clearCachedUser,
    LoginUseCase login,
    RegisterUseCase register,
    GetAuthenticatedUserUseCase getAuthenticatedUser
)
{
    public GetCachedAuthenticatedUserUseCase GetCachedAuthenticatedUser { get; } =
        getCachedAuthenticatedUser;
    public LogoutUseCase Logout { get; } = logout;
    public ClearCachedUserUseCase ClearCachedUser { get; } = clearCachedUser;
    public LoginUseCase Login { get; } = login;
    public RegisterUseCase Register { get; } = register;
    public GetAuthenticatedUserUseCase GetAuthenticatedUser { get; } =
        getAuthenticatedUser;
}
