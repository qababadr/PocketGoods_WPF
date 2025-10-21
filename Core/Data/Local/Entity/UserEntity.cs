using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Util.Miscellaneous;
using Microsoft.EntityFrameworkCore;

namespace Core.Data.Local.Entity;
[Table(Constant.USERS_TABLE)]
[Index(nameof(Email), IsUnique = true)]
public class UserEntity
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Required]
    [Column("name", TypeName = "varchar(200)")]
    public required string Name { get; set; }

    [Required]
    [Column("email", TypeName = "varchar(200)")]
    public required string Email { get; set; }

    [Column("email_verified_at")]
    public DateTime? EmailVerifiedAt { get; set; }

    public virtual ICollection<WishlistItemEntity> Wishlist { get; set; } = null!;
}
