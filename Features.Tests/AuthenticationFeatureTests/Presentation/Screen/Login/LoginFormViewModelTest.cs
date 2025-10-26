using AuthenticationFeature.Data.Repository;
using AuthenticationFeature.Domain.Repository;
using AuthenticationFeature.Domain.UseCase;
using AuthenticationFeature.Presentation.Component.Auth.Login;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using Xunit.Abstractions;

namespace Features.Tests.AuthenticationFeatureTests.Presentation.Screen.Login;

public class LoginFormViewModelTest : IntegrationTest
{
    private readonly AuthenticationUseCases useCases;
    private readonly LoginFormViewModel viewModel;

    public LoginFormViewModelTest(ITestOutputHelper output)
        : base(output)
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

        viewModel = new LoginFormViewModel(useCases);
    }

    [Fact]
    public void Test_login_should_authenticate_user()
    {
        var mockUser = MockData.UserDTO.ToUser();
        User correctUserData = mockUser with { Email = MockData.CORRECT_EMAIL };

        viewModel.Email = MockData.CORRECT_EMAIL;
        viewModel.Password = MockData.CORRECT_PASSWORD;

        viewModel.OnLoggedIn += (user) =>
        {
            user.Should().NotBeNull();
            user.Should().BeEquivalentTo(correctUserData);

            var token = cryptoService.RetrieveAndUnprotect(MockData.TOKEN_FILENAME);

            token.Should().NotBeNull();
            token.Should().Be(MockData.TOKEN);
        };

        viewModel.OnLoginError += (exp) =>
        {
            Assert.Fail($"Expecting no error but got {exp}");
        };

        viewModel.LoginCommand.Execute(null);
    }

    [Fact]
    public void Test_login_should_fail_after_passing_wrong_credentials()
    {
        string email = "non_existing_email@email.email";
        string password = "password";

        viewModel.Email = email;
        viewModel.Password = password;

        viewModel.OnLoggedIn += (user) =>
        {
            Assert.Fail($"Expecting error but got login success");
        };

        viewModel.OnLoginError += (exp) =>
        {
            exp?
            .Message
            .Should()
            .Be("No such user found with the given credentials. Please try again");

            string? token = null;

            try
            {
                token = cryptoService
                .RetrieveAndUnprotect(MockData.TOKEN_FILENAME);
            }
            finally
            {
                token.Should().BeNull();
            }
        };

        viewModel.LoginCommand.Execute(null);
    }
}
