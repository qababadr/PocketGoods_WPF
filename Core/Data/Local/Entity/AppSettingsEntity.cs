using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Util.Miscellaneous;

namespace Core.Data.Local.Entity;

[Table(Constant.APP_SETTINGS_TABLE)]
public class AppSettingsEntity
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [Required]
    [Column("is_dark_mode")]
    public required bool IsDarkMode { get; set; }

    [Required]
    [Column("latest_route")]
    public required string LatestRoute { get; set; }
}
