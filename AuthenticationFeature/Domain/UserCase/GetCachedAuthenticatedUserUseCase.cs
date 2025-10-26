using AuthenticationFeature.Domain.Repository;
using Core.Domain.Model;

namespace AuthenticationFeature.Domain.UseCase;

public sealed class GetCachedAuthenticatedUserUseCase(IAuthenticationRepository repository)
{
    public Task<User?> Invoke(long userId)
        => repository.GetCachedAuthenticatedUser(userId);
}