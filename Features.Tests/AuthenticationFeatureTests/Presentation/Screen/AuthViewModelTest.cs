using AuthenticationFeature.Data.Repository;
using AuthenticationFeature.Domain.Repository;
using AuthenticationFeature.Domain.UseCase;
using AuthenticationFeature.Presentation.Component.Auth;
using Core.Data.Local.Entity;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace Features.Tests.AuthenticationFeatureTests.Presentation.Screen;

public class AuthViewModelTest : IntegrationTest
{
    private readonly AuthenticationUseCases useCases;
    private readonly AuthViewModel viewModel;

    public AuthViewModelTest(ITestOutputHelper output)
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

        viewModel = new AuthViewModel(useCases);
    }

    [Fact]
    public async Task Test_logout_should_sign_out_user()
    {
        long userId = MockData.UserDTO.Id;
        await MockData.SeedUserData(context);

        cryptoService.ProtectAndSave(
            data: MockData.TOKEN,
            fileName: MockData.TOKEN_FILENAME
        );

        viewModel.OnLoggedOutSuccess += async () =>
        {
            viewModel.AuthenticatedUser.Should().BeNull();

            UserEntity? entity = await context
                .UserEntities.Include(u => u.Wishlist)
                .ThenInclude(wi => wi.Product)
                .ThenInclude(p => p.Media)
                .FirstOrDefaultAsync(u => u.Id == userId);

            entity.Should().BeNull();

            try
            {
                cryptoService.RetrieveAndUnprotect(MockData.TOKEN_FILENAME);
            }
            catch (Exception exp)
            {
                exp.Should().BeOfType<FileNotFoundException>();
            }
        };

        viewModel.OnLogOutError += () =>
        {
            Assert.Fail("Expecting no Error but got one");
        };

        await viewModel.LogoutCommand.ExecuteAsync(null);
    }

    [Fact]
    public async Task Test_logout_should_not_sign_out_user_after_passing_wrong_token()
    {
        long userId = MockData.UserDTO.Id;
        await MockData.SeedUserData(context);

        cryptoService.ProtectAndSave(
            data: "askjdoas-sadasjdhgas-sdasd",
            fileName: MockData.TOKEN_FILENAME
        );

        viewModel.OnLoggedOutSuccess += () =>
        {
            Assert.Fail("Expecting failure but got success");
        };

        viewModel.OnLogOutError += async () =>
        {
            UserEntity? entity = await context
                .UserEntities.Include(u => u.Wishlist)
                .ThenInclude(wi => wi.Product)
                .ThenInclude(p => p.Media)
                .FirstOrDefaultAsync(u => u.Id == userId);

            entity.Should().NotBeNull();
        };

        await viewModel.LogoutCommand.ExecuteAsync(null);
    }
}
