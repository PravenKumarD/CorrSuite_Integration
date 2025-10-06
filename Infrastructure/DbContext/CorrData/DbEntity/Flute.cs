using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("Flute")]
public partial class Flute
{
    [Key]
    [Column("FluteLink")]
    public int UniqueID { get; set; }

    [Column("FluteID", TypeName = "varchar(10)")]
    public string? ID { get; set; }

    [Column("FluteCaliper")]
    public double? Caliper { get; set; }

    [Required]
    [Column("TakeupFactor")]
    public double TakeupFactor { get; set; }

    [Column("Areafactor")]
    public double? Areafactor { get; set; }

    [Column("Description", TypeName = "varchar(35)")]
    public string? Description { get; set; }

    [Column("SortIndex")]
    public short? SortIndex { get; set; }

    [Column("DeletedFlag")]
    public int? IsDeleted { get; set; }

    [Column("ArchiveFlag")]
    public int? IsArchieved { get; set; }

    [Column("SecondaryPaperUploadCode", TypeName = "varchar(255)")]
    public string? SecondaryPaperUploadCode { get; set; }

    [Column("StarchWeight")]
    public double? StarchWeight { get; set; }

    [Column("AverageWidth")]
    public double? AverageWidth { get; set; }

    [Column("CostingSpeed")]
    public double? CostingSpeed { get; set; }
}
