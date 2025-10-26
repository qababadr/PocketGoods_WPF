using AuthenticationFeature.Domain.Repository;
using Core.Data.Local.Database;
using Core.Data.Local.Entity;
using Core.Data.Mapper;
using Core.Data.Remote.DTO;
using Core.Domain.Model;
using Core.Util.Api;
using Core.Util.Crypto;
using Core.Util.Miscellaneous;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.IO;
using System.Reactive.Disposables;
using System.Reactive.Linq;

namespace AuthenticationFeature.Data.Repository;

public class AuthenticationRepositoryImpl(
    ApiService apiService,
    PocketGoodsDatabaseContext context,
    ICryptoService cryptoService
) : IAuthenticationRepository
{
    public async Task ClearCachedUser()
    {
        UserEntity? userToBeDeleted = await context
            .UserEntities
            .FirstOrDefaultAsync();

        if (userToBeDeleted == null)
            return;

        context.UserEntities.Remove(userToBeDeleted);

        await context.SaveChangesAsync();

        await context.UserDataQuery().LoadAsync();
    }

    public IObservable<Resource<User?>> GetAuthenticatedUser()
    {
        return Observable.Create<Resource<User?>>(observer =>
        {
            CancellationTokenSource cancellationToken = new();
            var cleanup = new CompositeDisposable();

            Task.Run(async () =>
            {
                observer.OnNext(new Resource<User?>.Loading());

                UserEntity? entity = await context
                        .UserDataQuery()
                        .FirstOrDefaultAsync(cancellationToken.Token);

                if (entity == null)
                {
                    observer.OnNext(
                        new Resource<User?>.Error(
                            exception: new ApiException("Cached user is not found")
                        )
                    );

                    observer.OnCompleted();
                    return;
                }
                else
                {
                    using IDbContextTransaction transaction =
                            await context.Database.BeginTransactionAsync();

                    try
                    {
                        string token = cryptoService.RetrieveAndUnprotect(Constant.TOKEN_FILENAME);
                        var headers = new Dictionary<string, string>()
                        {
                            { "Authorization", $"Bearer {token}" },
                        };

                        UserDTO userDTO = await apiService.Get<UserDTO>(
                            url: "user/is-authenticated",
                            headers: headers
                        );

                        foreach (var item in userDTO.Wishlist)
                        {
                            var product = item.ProductDetail;
                            if (product != null)
                            {
                                var productEntity = product.ToProductEntity();
                                await context.CreateOrUpdate(
                                    context.ProductEntities,
                                    productEntity,
                                    async (_) =>
                                        await context.ProductEntities.FirstOrDefaultAsync(p =>
                                            p.Id == product.Id
                                    )
                                );

                                foreach (var image in product.Media)
                                {
                                    var imageEntity = image.ToImageEntity(product.Id);
                                    await context.CreateOrUpdate(
                                        context.ImageEntities,
                                        imageEntity,
                                        async (_) =>
                                            await context.ImageEntities.FirstOrDefaultAsync(m =>
                                                m.UUID == image.UUID
                                            )
                                    );
                                }
                            }
                        }

                        await context.SaveChangesAsync(cancellationToken.Token);

                        context.WishlistItemEntities.RemoveRange(entity.Wishlist);
                        await context.SaveChangesAsync(cancellationToken.Token);

                        var items = userDTO
                            .Wishlist
                            .Select(item => item.ToWishlistItemEntity(userDTO.Id))
                            .ToList();

                        entity.Wishlist = items;

                        await context.SaveChangesAsync(cancellationToken.Token);
                        await transaction.CommitAsync(cancellationToken.Token);

                        var subscription = context
                            .StreamUserResource()
                            .Subscribe(observer);

                        cleanup.Add(subscription);
                    }
                    catch (FileNotFoundException)
                    {
                        await transaction.RollbackAsync(cancellationToken.Token);

                        observer.OnNext(
                            new Resource<User?>.Error(
                                exception: new ApiException("Invalid Token")
                            )
                        );

                        observer.OnCompleted();
                        cleanup.Dispose();
                    }
                    catch (DbUpdateException exp)
                    {
                        await transaction.RollbackAsync(cancellationToken.Token);

                        observer.OnNext(
                            new Resource<User?>.Error(
                                exception: new ApiException(
                                    "An error occurred while updating user data.",
                                    exp
                                )
                            )
                        );

                        observer.OnCompleted();
                        cleanup.Dispose();
                    }
                    catch (Exception exp)
                    {
                        await transaction.RollbackAsync(cancellationToken.Token);

                        observer.OnNext(new Resource<User?>.Error(exception: exp));

                        observer.OnCompleted();

                        cleanup.Dispose();
                    }
                }

            }, cancellationToken.Token);

            cleanup.Add(Disposable.Create(() => cancellationToken.Cancel()));
            return cleanup;
        });
    }

    public async Task<User?> GetCachedAuthenticatedUser(long userId)
    {
        UserEntity? entity = await context
            .UserDataQuery()
            .FirstOrDefaultAsync(u => u.Id == userId);

        return entity?.ToUser();
    }

    public IObservable<Resource<User?>> Login(string email, string password)
    {
        return Observable.Create<Resource<User?>>(observer =>
        {
            CancellationTokenSource cancellationToken = new();
            var cleanup = new CompositeDisposable();

            Task.Run(async () =>
            {
                using IDbContextTransaction transaction =
                    await context.Database.BeginTransactionAsync(cancellationToken.Token);

                try
                {
                    observer.OnNext(new Resource<User?>.Loading());

                    LoginResponseDTO response = await apiService.Post<LoginResponseDTO>(
                        url: "login",
                        data: new { email, password }
                    );

                    UserDTO? userDTO = response.User;
                    string? token = response.Token;

                    if (userDTO == null || token == null)
                    {
                        observer.OnNext(
                            new Resource<User?>.Error(
                                exception: new ApiException("User is not found")
                            )
                        );
                        observer.OnCompleted();
                        return;
                    }

                    UserEntity entity = userDTO.ToUserEntity();

                    context.UserEntities.Add(entity);
                    await context.SaveChangesAsync(cancellationToken.Token);

                    foreach (var item in userDTO.Wishlist)
                    {
                        var product = item.ProductDetail;
                        if (product != null)
                        {
                            var productEntity = product.ToProductEntity();
                            await context.CreateOrUpdate(
                                context.ProductEntities,
                                productEntity,
                                async (_) =>
                                    await context.ProductEntities.FirstOrDefaultAsync(p => p.Id == product.Id)
                            );

                            foreach (var image in product.Media)
                            {
                                var imageEntity = image.ToImageEntity(product.Id);
                                await context.CreateOrUpdate(
                                    context.ImageEntities,
                                    imageEntity,
                                    async (entity) =>
                                        await context.ImageEntities.FirstOrDefaultAsync(m =>
                                            m.UUID == image.UUID
                                        )
                                );
                            }
                        }
                    }

                    await context.SaveChangesAsync(cancellationToken.Token);

                    var items = userDTO
                        .Wishlist
                        .Select(item => item.ToWishlistItemEntity(userDTO.Id))
                        .ToList();

                    entity.Wishlist = items;

                    await context.SaveChangesAsync(cancellationToken.Token);
                    await transaction.CommitAsync(cancellationToken.Token);

                    cryptoService.ProtectAndSave(token, Constant.TOKEN_FILENAME);

                    var subscription = context
                        .StreamUserResource()
                        .Subscribe(observer);

                    cleanup.Add(subscription);
                }

                catch (DbUpdateException exp)
                {
                    await transaction.RollbackAsync(cancellationToken.Token);

                    observer.OnNext(
                        new Resource<User?>.Error(
                            exception: new ApiException(
                                "An error occurred while updating user data.",
                                exp
                            )
                        )
                    );
                    observer.OnCompleted();

                    cleanup.Dispose();
                }
                catch (Exception exp)
                {
                    await transaction.RollbackAsync(cancellationToken.Token);

                    observer.OnNext(new Resource<User?>.Error(exception: exp));

                    observer.OnCompleted();

                    cleanup.Dispose();
                }

            }, cancellationToken.Token);

            cleanup.Add(Disposable.Create(() => cancellationToken.Cancel()));
            return cleanup;
        });
    }

    public async Task<bool> Logout(long userId)
    {
        try
        {
            UserEntity? entity =
                await context
                .UserDataQuery()
                .FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new ApiException("Cached user is not found");

            string token = cryptoService.RetrieveAndUnprotect(Constant.TOKEN_FILENAME);

            var headers = new Dictionary<string, string>()
            {
                { "Authorization", $"Bearer {token}" },
            };

            bool response = await apiService.Get<bool>(
                url: "logout",
                headers: headers
            );

            await ClearCachedUser();

            context.UserEntities.Local.Clear();

            return response;
        }
        catch (FileNotFoundException)
        {
            throw new ApiException("Invalid token");
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<string> Register(
        string fullName,
        string email,
        string password,
        string passwordConfirmation
    ) => await apiService.Put<string>(
        url: "register",
        data: new
        {
            name = fullName,
            email,
            password,
            password_confirmation = passwordConfirmation,
        }
    );
}
