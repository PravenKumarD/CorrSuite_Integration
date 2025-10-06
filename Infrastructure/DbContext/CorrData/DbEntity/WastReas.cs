using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("WastReas")]
public class WastReas
{
    [Key]
    [Column("WasteReasonLink")]
    public int WasteReasonLink { get; set; }

    [Column("WasteReasonCode", TypeName = "varchar(4)")]
    public string WasteReasonCode { get; set; }  

    [Column("CodeDesc", TypeName = "varchar(60)")]
    public string CodeDesc { get; set; } 

    [Column("PlantLink")]
    public int PlantLink { get; set; }       

    [Column("WasteCategory")]
    public Int16 WasteCategory { get; set; }       

    [Column("DataInt2301")]
    public int? DataInt2301 { get; set; }
}
