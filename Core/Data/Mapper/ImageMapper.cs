using Core.Data.Local.Entity;
using Core.Data.Remote.DTO;
using Core.Domain.Model;

namespace Core.Data.Mapper;

public static class ImageEntityExtension
{
    public static Image ToImage(this ImageEntity entity)
    {
        return new Image
        {
            UUID = entity.UUID,
            Filename = entity.Filename,
            Preview = entity.Preview,
            Original = entity.Original
        };
    }
}

public static class ImageExtension
{
    public static ImageEntity ToImageEntity(this Image model)
    {
        return new ImageEntity()
        {
            UUID = model.UUID,
            Filename = model.Filename,
            Preview = model.Preview,
            Original = model.Original,
        };
    }
}

public static class ImageDTOExtension
{
    public static ImageEntity ToImageEntity(this ImageDTO dto, long productId)
    {
        return new ImageEntity()
        {
            UUID = dto.UUID,
            Filename = dto.Filename,
            Preview = dto.Preview,
            Original = dto.Original,
            ModelId = productId
        };
    }

    public static Image ToImage(this ImageDTO dto)
    {
        return new Image
        {
            UUID = dto.UUID,
            Filename = dto.Filename,
            Preview = dto.Preview,
            Original = dto.Original
        };
    }
}
