using AuthenticationFeature.Data.Repository;
using AuthenticationFeature.Domain.Repository;
using AuthenticationFeature.Domain.UseCase;
using Core.Data.Local.Entity;
using Core.Data.Mapper;
using Core.Domain.Model;
using Core.Util.Api;
using Core.Util.Mock;
using Features.Tests.Base;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace Features.Tests.AuthenticationFeatureTests.Domain.UseCase;

public class AuthenticationUseCasesTest : IntegrationTest
{
    private readonly AuthenticationUseCases useCases;

    public AuthenticationUseCasesTest(ITestOutputHelper output)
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
    }

    [Fact]
    public async Task Test_login_useCase_should_authenticate_user_and_get_correct_user_data()
    {
        var mockUser = MockData.UserDTO.ToUser();
        User correctUserData = mockUser with { Email = MockData.CORRECT_EMAIL };
        var results = new List<Resource<User?>>();

        var subscription = useCases
            .Login
            .Invoke(
                MockData.CORRECT_EMAIL,
                MockData.CORRECT_PASSWORD
            )
            .Subscribe(results.Add);

        await Task.Delay(4000);

        results.Should().HaveCountGreaterThan(1);

        var loading = results
            .OfType<Resource<User?>
            .Loading>()
            .FirstOrDefault();

        var success = results
            .OfType<Resource<User?>
            .Success>()
            .LastOrDefault();

        loading.Should().NotBeNull();
        loading!.Data.Should().BeNull();

        success.Should().NotBeNull();
        success!.Data.Should().NotBeNull();

        var user = success.Data!;
        user.Should().NotBeNull();
        user.Should().BeEquivalentTo(correctUserData);

        UserEntity? cachedUserEntity =
                await context
                .UserDataQuery()
                .FirstOrDefaultAsync(u => u.Id == correctUserData.Id);

        cachedUserEntity.Should().NotBeNull();
        cachedUserEntity
            .ToUser()
            .Should()
            .BeEquivalentTo(correctUserData);

        var token = cryptoService.RetrieveAndUnprotect(MockData.TOKEN_FILENAME);

        token.Should().NotBeNull();
        token.Should().Be(MockData.TOKEN);

        subscription.Dispose();
    }

    [Fact]
    public async Task Test_login_useCase_should_fail_after_wrong_credentials()
    {
        string email = "wrong@email.email";
        string password = "wrongPassword";
        var results = new List<Resource<User?>>();

        var subscription = useCases
            .Login
            .Invoke(email, password)
            .Subscribe(results.Add);

        await Task.Delay(4000);

        results.Should().HaveCountGreaterThan(1);

        var loading = results
            .OfType<Resource<User?>
            .Loading>()
            .FirstOrDefault();

        var error = results
            .OfType<Resource<User?>
            .Error>()
            .LastOrDefault();

        loading.Should().NotBeNull();
        loading!.Data.Should().BeNull();

        error.Should().NotBeNull();
        error!.Data.Should().BeNull();
        error!.Exception!.Should().BeOfType<ApiException>();

        subscription.Dispose();
    }

    [Fact]
    public async Task Test_getAuthenticatedUser_useCase_should_get_the_current_authenticated_user()
    {
        await MockData.SeedUserData(context);

        cryptoService.ProtectAndSave(
            data: MockData.TOKEN,
            fileName: MockData.TOKEN_FILENAME
        );

        var results = new List<Resource<User?>>();
        User correctUserData = MockData.UserDTO.ToUser();

        var subscriber = useCases
            .GetAuthenticatedUser
            .Invoke()
            .Subscribe(results.Add);

        await Task.Delay(4000);

        results.Should().HaveCountGreaterThan(1);

        var loading = results
            .OfType<Resource<User?>
            .Loading>()
            .FirstOrDefault();

        var success = results
            .OfType<Resource<User?>
            .Success>()
            .LastOrDefault();

        loading.Should().NotBeNull();
        loading!.Data.Should().BeNull();

        success.Should().NotBeNull();
        success!.Data.Should().NotBeNull();

        var user = success.Data!;
        user.Should().NotBeNull();
        user.Should().BeEquivalentTo(correctUserData);

        subscriber.Dispose();
    }

    [Fact]
    public async Task Test_getAuthenticatedUser_useCase_should_get_no_user_after_wrong_token()
    {
        await MockData.SeedUserData(context);

        var results = new List<Resource<User?>>();

        var subscriber = useCases
            .GetAuthenticatedUser
            .Invoke()
            .Subscribe(results.Add);

        await Task.Delay(4000);

        results.Should().HaveCountGreaterThan(1);

        var loading = results
            .OfType<Resource<User?>
            .Loading>()
            .FirstOrDefault();

        var error = results
            .OfType<Resource<User?>
            .Error>()
            .LastOrDefault();

        loading.Should().NotBeNull();
        loading!.Data.Should().BeNull();

        error.Should().NotBeNull();
        error.Exception.Should().NotBeNull();
        error.Exception.Should().BeOfType<ApiException>();
        error.Exception.Message.Should().Be("Invalid Token");

        subscriber.Dispose();
    }

    [Fact]
    public async Task Test_logout_useCase_should_logout_the_current_authenticated_user()
    {
        long userId = MockData.UserDTO.Id;
        await MockData.SeedUserData(context);

        cryptoService.ProtectAndSave(
            data: MockData.TOKEN,
            fileName: MockData.TOKEN_FILENAME
        );

        try
        {
            var response = await useCases
                .Logout
                .Invoke(userId);

            response.Should().BeTrue();

            UserEntity? cachedUserEntity = await context
                .UserDataQuery()
                .FirstOrDefaultAsync(u => u.Id == userId);

            cachedUserEntity.Should().BeNull();
        }
        catch (Exception exp)
        {
            Assert.Fail($"Expected successful logout but got exception {exp}");
        }
    }

    [Fact]
    public async Task Test_logout_useCase_should_not_logout_the_current_authenticated_user_after_wrong_token()
    {
        long userId = MockData.UserDTO.Id;
        await MockData.SeedUserData(context);

        try
        {
            await useCases.Logout.Invoke(userId);

            Assert.Fail("Expecting error but got success response");
        }
        catch (Exception exp)
        {
            exp.Should().BeOfType<ApiException>();
        }
    }
}
