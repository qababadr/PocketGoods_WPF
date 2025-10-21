using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Util.Miscellaneous;
using Microsoft.EntityFrameworkCore;

namespace Core.Data.Local.Entity;

[Table(Constant.IMAGES_TABLE)]
[Index(nameof(ModelId))]
public class ImageEntity
{
    [Key]
    [Required]
    [Column("uuid", TypeName = "varchar(200)")]
    public required string UUID { get; set; }

    [Required]
    [Column("file_name", TypeName = "varchar(200)")]
    public required string Filename { get; set; }

    [Required]
    [Column("preview", TypeName = "text")]
    public required string Preview { get; set; }

    [Required]
    [Column("original", TypeName = "text")]
    public required string Original { get; set; }

    [Required]
    [ForeignKey(nameof(Product))]
    [Column("model_id")]
    public long ModelId { get; set; }

    public virtual ProductEntity Product { get; set; } = null!;

}
