using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Util.Miscellaneous;
using Microsoft.EntityFrameworkCore;

namespace Core.Data.Local.Entity;

[Table(Constant.PRODUCTS_TABLE)]
[Index(nameof(Title))]
[Index(nameof(Category))]
public class ProductEntity
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Required]
    [Column("title")]
    public required string Title { get; set; }

    [Required]
    [Column("category")]
    public required string Category { get; set; }

    [Required]
    [Column("price", TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required]
    [Column("quantity")]
    public int Quantity { get; set; }

    [Required]
    [Column("description")]
    [DataType(DataType.MultilineText)]
    public required string Description { get; set; }

    public virtual ICollection<ImageEntity> Media { get; set; } = null!;

    public override string ToString()
    {
        return $"<ProductEntity>({Id}, {Title}, images count: {Media.Count})";
    }
}
