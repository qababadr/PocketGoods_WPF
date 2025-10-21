using Core.Data.Local.Entity;
using Core.Data.Remote.DTO;
using Core.Domain.Model;

namespace Core.Data.Mapper;

public static class WishlistItemEntityExtension
{
    public static WishlistItem ToWishlistItem(this WishlistItemEntity entity)
    {
        return new WishlistItem
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            ProductDetail = entity?.Product?.ToProduct()
        };
    }
}

public static class WishlistItemExtension
{
    public static WishlistItemEntity ToWishlistItemEntity(
        this WishlistItem model,
        long userId
    )
    {
        return new WishlistItemEntity()
        {
            Id = model.Id,
            ProductId = model.ProductId,
            UserId = userId,
        };
    }

    public static WishlistItemDTO ToWishlistItemDTO(this WishlistItem model)
    {
        return new WishlistItemDTO()
        {
            Id = model.Id,
            ProductId = model.ProductId,
            ProductDetail = new()
            {
                Id = model.ProductId,
                Title = model.ProductDetail?.Title ?? "",
                Category = model.ProductDetail?.Category ?? "",
                Price = ((double?)model.ProductDetail?.Price) ?? 0.0,
                Quantity = model.ProductDetail?.Quantity ?? 0,
                Description = model.ProductDetail?.Description ?? "",
                Media = [
                    .. model.ProductDetail?.Media.Select(image => new ImageDTO(){
                        UUID = image.UUID,
                        Filename = image.Filename,
                        Original = image.Original,
                        Preview = image.Preview,
                    }) ?? []
                ]
            }
        };
    }
}

public static class WishlistItemDTOExtension
{
    public static WishlistItem ToWishlistItem(this WishlistItemDTO dto)
    {
        return new WishlistItem
        {
            Id = dto.Id,
            ProductId = dto.ProductId,
            ProductDetail = dto.ProductDetail?.ToProduct()
        };
    }

    public static WishlistItemEntity ToWishlistItemEntity(
        this WishlistItemDTO dto,
        long userId
    )
    {
        return new WishlistItemEntity()
        {
            Id = dto.Id,
            ProductId = dto.ProductId,
            UserId = userId,
        };
    }
}

