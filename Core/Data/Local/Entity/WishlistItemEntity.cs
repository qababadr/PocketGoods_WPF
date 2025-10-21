using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Util.Miscellaneous;
using Microsoft.EntityFrameworkCore;

namespace Core.Data.Local.Entity;


[Table(Constant.WISHLIST_TABLE)]
[Index(nameof(ProductId))]
[Index(nameof(UserId))]
public class WishlistItemEntity
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Column("product_id")]
    [Required]
    public long ProductId { get; set; }

    [Column("user_id")]
    [Required]
    public long UserId { get; set; }

    public virtual UserEntity User { get; set; } = null!;

    public virtual ProductEntity Product { get; set; } = null!;


    public override string ToString()
    {
        return $"<WishlistEntity>({Id},{ProductId},{UserId})";
    }
}
