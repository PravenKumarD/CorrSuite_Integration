using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("OperWast")]
public class OperWast
{
    [Key]
    [Column("OpWasteLink")]
    public int OpWasteLink { get; set; }

    [Column("OrderOpLink")]
    public int OrderOpLink { get; set; }

    [Column("WasteReasonLink")]
    public int? WasteReasonLink { get; set; }

    [Column("WasteDateTime")]
    public DateTime WasteDateTime { get; set; }

    [Column("WasteCount")]
    public int WasteCount { get; set; }

    [Column("DataInt2301")]
    public int? DataInt2301 { get; set; }

    [Column("LastEditDateTime")]
    public DateTime LastEditDateTime { get; set; }   

    [Column("Remarks", TypeName = "varchar(80)")]
    public string? Remarks { get; set; }

    [Column("DataStr2301")]
    public string? DataStr2301 { get; set; }

    [Column("DataStr2302")]
    public string? DataStr2302 { get; set; }    
}
