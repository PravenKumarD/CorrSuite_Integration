using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("StopReas")]
public class StopReas
{
    [Key]
    [Column("StopReasonLink")]
    public int StopReasonLink { get; set; }

    [Column("StopReasonCode", TypeName = "varchar(4)")]
    public string StopReasonCode { get; set; }

    [Column("DataInt2301")]
    public int? DataInt2301 { get; set; }
}
