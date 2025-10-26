using AuthenticationFeature.Domain.Repository;

namespace AuthenticationFeature.Domain.UseCase;

public sealed class RegisterUseCase(IAuthenticationRepository repository)
{
    public async Task<string> Invoke(string fullName,
        string email,
        string password,
        string passwordConfirmation
    ) => await repository.Register(
            fullName,
            email,
            password,
            passwordConfirmation
        );
}