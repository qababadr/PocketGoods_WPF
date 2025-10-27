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
using WishlistFeature.Domain.Repository;

namespace WishlistFeature.Data.Repository;

public class WishlistRepositoryImpl(
    ApiService apiService,
    PocketGoodsDatabaseContext context,
    ICryptoService cryptoService
) : IWishlistRepository
{
    public async Task<WishlistItem[]> GetEntireWishlist()
    {
        UserEntity? userEntity =
            await context
                .UserEntities.Include(u => u.Wishlist)
                .ThenInclude(wi => wi.Product)
                .ThenInclude(p => p.Media)
                .FirstOrDefaultAsync() ?? throw new ApiException("Cached user is not found");

        using var transaction = context.Database.BeginTransaction();

        try
        {
            string token = cryptoService.RetrieveAndUnprotect(Constant.TOKEN_FILENAME);

            var headers = new Dictionary<string, string>()
            {
                { "Authorization", $"Bearer {token}" },
            };

            WishlistItemDTO[] list = await apiService.Get<WishlistItemDTO[]>(
                url: "wishlist/list",
                headers: headers
            );

            context
                .WishlistItemEntities
                .RemoveRange(userEntity.Wishlist);

            foreach (var item in list)
            {
                var product = item.ProductDetail;
                if (product != null)
                {
                    bool exists = await context
                        .ProductEntities
                        .AnyAsync(p => p.Id == product.Id);

                    if (!exists)
                        context.ProductEntities.Add(product.ToProductEntity());
                }
            }

            await context.SaveChangesAsync();

            var newWishlistItems = list
                .Select(item => item.ToWishlistItemEntity(userEntity.Id))
                .ToList();

            userEntity.Wishlist = newWishlistItems;

            context.UserEntities.Update(userEntity);

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            context.EmitUserUpdate();

            return [.. list.Select(item => item.ToWishlistItem())];
        }
        catch (DbUpdateException exp)
        {
            await transaction.RollbackAsync();
            throw new ApiException(
                "An error occurred while updating the wishlist.",
                exp
            );
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<long> ToggleWishlist(long productId, long userId)
    {
        UserEntity? userEntity =
            await context
                .UserEntities.Where(u => u.Id == userId)
                .Include(u => u.Wishlist)
                .ThenInclude(wi => wi.Product)
                .ThenInclude(p => p.Media)
                .FirstOrDefaultAsync() ?? throw new ApiException("Cached user is not found");

        using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync();

        try
        {
            string token = cryptoService.RetrieveAndUnprotect(Constant.TOKEN_FILENAME);
            var headers = new Dictionary<string, string>()
            {
                { "Authorization", $"Bearer {token}" },
            };

            WishlistResponseDTO response = await apiService.Get<WishlistResponseDTO>(
                url: $"wishlist/toggle/{productId}",
                headers: headers
            );

            if (response.WishlistItemId == -1)
            {
                WishlistItemEntity? wishlistItemEntity = userEntity
                    .Wishlist
                    .FirstOrDefault(w => w.ProductId == productId);

                if (wishlistItemEntity != null)
                    userEntity.Wishlist.Remove(wishlistItemEntity);

                userEntity.Wishlist = [.. userEntity.Wishlist];

                context.Entry(userEntity).State = EntityState.Modified;

                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                context.EmitUserUpdate();

                return -1;
            }
            else
            {
                ProductDTO? productDetail = response.Product;

                if (productDetail != null)
                {
                    bool exists = await context
                        .ProductEntities
                        .AnyAsync(p => p.Id == productId);

                    if (!exists)
                        context.ProductEntities.Add(productDetail.ToProductEntity());

                    userEntity
                        .Wishlist
                        .Add(new WishlistItemEntity
                        {
                            Id = response.WishlistItemId,
                            ProductId = productId,
                            UserId = userEntity.Id,
                        });
                }

                userEntity.Wishlist = [.. userEntity.Wishlist];

                context.Entry(userEntity).State = EntityState.Modified;

                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                context.EmitUserUpdate();

                return response.WishlistItemId;
            }
        }
        catch (FileNotFoundException exp)
        {
            throw new ApiException("Invalid token", exp);
        }
        catch (DbUpdateException exp)
        {
            await transaction.RollbackAsync();
            throw new ApiException(
                "An error occurred while updating the wishlist.",
                exp
            );
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
