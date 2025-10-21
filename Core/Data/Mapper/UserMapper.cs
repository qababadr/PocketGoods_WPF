using Core.Data.Local.Entity;
using Core.Data.Remote.DTO;
using Core.Domain.Model;
using Core.Util.Extension;

namespace Core.Data.Mapper;

public static class UserEntityExtension
{
    public static User ToUser(this UserEntity entity)
    {
        return new User
        {
            Id = entity.Id,
            Name = entity.Name,
            Email = entity.Email,
            Wishlist = [.. entity.Wishlist.Select((item) => item.ToWishlistItem())],
            EmailVerifiedAt = entity.EmailVerifiedAt
        };
    }
}
public static class UserDTOExtension
{
    public static UserEntity ToUserEntity(this UserDTO dto)
    {
        return new UserEntity()
        {
            Id = dto.Id,
            Name = dto.Name,
            Email = dto.Email,
            EmailVerifiedAt = dto.EmailVerifiedAt?.ToDate()
        };
    }

    public static User ToUser(this UserDTO dto)
    {
        return new User
        {
            Id = dto.Id,
            Name = dto.Name,
            Email = dto.Email,
            EmailVerifiedAt = dto.EmailVerifiedAt?.ToDate(),
            Wishlist = [.. dto.Wishlist.Select((item) => item.ToWishlistItem())]
        };
    }
}