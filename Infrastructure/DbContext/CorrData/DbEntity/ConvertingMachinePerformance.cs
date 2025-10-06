using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("ConvertingMachinePerformance")]
public class ConvertingMachinePerformance
{
    [Key]
    [Column("ConvertingMachinePerformanceLink")]
    public int ConvertingMachinePerformanceLink { get; set; }

    [Column("MachineLink")]
    public int? MachineLink { get; set; }

    [Column("PiecesCounted")]
    public int? PiecesCounted { get; set; }

    [Column("Speed")]
    public int? Speed { get; set; }

    [Column("OperationLink")]
    public int? OperationLink { get; set; }

    [Column("EventDateTime", TypeName = "varchar(255)")]
    public string? EventDateTime { get; set; }

    [Column("DataInt2301")]
    public int? DataInt2301 { get; set; }

    [Column("DataInt2302")]
    public int? DataInt2302 { get; set; }

    [Column("DataInt2303")]
    public int? DataInt2303 { get; set; } 

    [Column("DataInt2304")]
    public int? DataInt2304 { get; set; }                  
}

