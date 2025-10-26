using AuthenticationFeature.Data.Repository;
using AuthenticationFeature.Domain.Repository;
using AuthenticationFeature.Domain.UseCase;
using AuthenticationFeature.Presentation.Component.Auth.Register;
using Features.Tests.Base;
using FluentAssertions;
using Xunit.Abstractions;

namespace Features.Tests.AuthenticationFeatureTests.Presentation.Screen.Register;

public class RegisterFormViewModelTest : IntegrationTest
{
    private readonly AuthenticationUseCases useCases;
    private readonly RegisterFormViewModel viewModel;

    public RegisterFormViewModelTest(ITestOutputHelper output) : base(output)
    {
        IAuthenticationRepository repository = new AuthenticationRepositoryImpl(
            apiService: apiService,
            context: context,
            cryptoService: cryptoService
        );
        useCases = new AuthenticationUseCases(
            getCachedAuthenticatedUser: new GetCachedAuthenticatedUserUseCase(repository),
            logout: new LogoutUseCase(repository),
            clearCachedUser: new ClearCachedUserUseCase(repository),
            login: new LoginUseCase(repository),
            register: new RegisterUseCase(repository),
            getAuthenticatedUser: new GetAuthenticatedUserUseCase(repository)
        );

        viewModel = new RegisterFormViewModel(useCases);
    }


    [Fact]
    public async Task Test_register_should_signup_user()
    {
        string userName = "some user name";
        string email = "some_new_email@email.email";
        string password = "Password@123";

        viewModel.FirstAndLastName = userName;
        viewModel.Email = email;
        viewModel.Password = password;
        viewModel.ConfirmPassword = password;

        viewModel.OnRegistered += (string message) =>
        {
            message.Should().NotBeNullOrEmpty();
            message.Should().Be("Registered");
        };

        viewModel.OnRegisterFail += (exp) =>
        {
            Assert.Fail($"Expecting no error but got {exp}");
        };

        await viewModel.RegisterCommand.ExecuteAsync(null);
    }
}
