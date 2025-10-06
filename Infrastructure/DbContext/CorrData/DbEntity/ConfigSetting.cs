using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("ConfigSettings")]
public partial class ConfigSetting
{
    [Column("Item", Order = 0, TypeName = "varchar(116)")]
    public string Item { get; set; }

    [Column("ApplicationID", Order = 1)]
    public int ApplicationID { get; set; }

    [Column("NodeLink", Order = 2)]
    public int NodeLink { get; set; }

    [Column("UserID", Order = 3, TypeName = "varchar(60)")]
    public string UserID { get; set; }

    [Column("ItemIndex", Order = 4)]
    public int ItemIndex { get; set; }

    [Column("Setting", TypeName = "varchar(256)")]
    public string? Setting { get; set; }

    [Column("PlantDefaultFlag")]
    public int? PlantDefaultFlag { get; set; }

    [Column("PlantLink")]
    public int? PlantLink { get; set; }

    [Column("AreaLink")]
    public int? AreaLink { get; set; }

    [Column("Comment", TypeName = "varchar(max)")]
    public string? Comment { get; set; }
}

