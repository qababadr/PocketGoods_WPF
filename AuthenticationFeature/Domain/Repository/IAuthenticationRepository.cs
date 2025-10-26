using Core.Domain.Model;
using Core.Util.Api;

namespace AuthenticationFeature.Domain.Repository;

public interface IAuthenticationRepository
{
    public IObservable<Resource<User?>> Login(
        string email,
        string password
    );

    public Task<string> Register(
        string fullName,
        string email,
        string password,
        string passwordConfirmation
    );

    public IObservable<Resource<User?>> GetAuthenticatedUser();

    public Task<User?> GetCachedAuthenticatedUser(long userId);

    public Task<bool> Logout(long userId);

    public Task ClearCachedUser();
}
