using AuthenticationFeature.Domain.Repository;

namespace AuthenticationFeature.Domain.UseCase;

public sealed class LogoutUseCase(IAuthenticationRepository repository)
{
    public async Task<bool> Invoke(long userId)
        => await repository.Logout(userId);
}