using Core.Data.Local.Entity;
using Core.Data.Remote.DTO;
using Core.Domain.Model;

namespace Core.Data.Mapper;

public static class ProductExtension
{
    public static ProductEntity ToProductEntity(this Product model)
    {
        return new ProductEntity()
        {
            Id = model.Id,
            Title = model.Title,
            Category = model.Category,
            Price = model.Price,
            Description = model.Description,
        };
    }

    public static Product ToProduct(this ProductEntity entity)
    {
        return new Product
        {
            Id = entity.Id,
            Title = entity.Title,
            Category = entity.Category,
            Price = entity.Price,
            Quantity = entity.Quantity,
            Description = entity.Description,
            Media = entity.Media == null
            ? []
            : [.. entity.Media.Select(imageEntity => imageEntity.ToImage())]
        };
    }
}

public static class ProductDTOExtension
{
    public static ProductEntity ToProductEntity(this ProductDTO dto)
    {
        return new ProductEntity()
        {
            Id = dto.Id,
            Title = dto.Title,
            Category = dto.Category,
            Price = (decimal)dto.Price,
            Description = dto.Description,
            Quantity = dto.Quantity,
        };
    }

    public static Product ToProduct(this ProductDTO dto)
    {
        return new Product
        {
            Id = dto.Id,
            Title = dto.Title,
            Category = dto.Category,
            Price = (decimal)dto.Price,
            Quantity = dto.Quantity,
            Description = dto.Description,
            Media = [.. dto.Media.Select((imageDTO) => imageDTO.ToImage())]
        };
    }
}

public static class ProductPreviewDTOExtension
{
    public static ProductPreview ToProductPreview(this ProductPreviewDTO dto)
    {
        return new ProductPreview
        {
            Id = dto.Id,
            Title = dto.Title,
            Category = dto.Category,
            Price = (decimal)dto.Price,
            Thumbnail = dto.Thumbnail
        };
    }
}
