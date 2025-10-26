using AuthenticationFeature.Domain.Repository;
using Core.Domain.Model;
using Core.Util.Api;

namespace AuthenticationFeature.Domain.UseCase;

public sealed class LoginUseCase(IAuthenticationRepository repository)
{
    public IObservable<Resource<User?>> Invoke(string email, string password)
        => repository.Login(email, password);
}