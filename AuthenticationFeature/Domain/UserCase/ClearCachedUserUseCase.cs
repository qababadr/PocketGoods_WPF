using AuthenticationFeature.Domain.Repository;

namespace AuthenticationFeature.Domain.UseCase;

public sealed class ClearCachedUserUseCase(IAuthenticationRepository repository)
{
    public async Task Invoke()
        => await repository.ClearCachedUser();
}