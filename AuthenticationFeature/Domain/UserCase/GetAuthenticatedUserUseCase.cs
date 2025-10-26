using AuthenticationFeature.Domain.Repository;
using Core.Domain.Model;
using Core.Util.Api;

namespace AuthenticationFeature.Domain.UseCase;

public sealed class GetAuthenticatedUserUseCase(IAuthenticationRepository repository)
{
    public IObservable<Resource<User?>> Invoke()
        => repository.GetAuthenticatedUser();
}