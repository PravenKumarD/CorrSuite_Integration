using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("LoadTag_Data")]
public class LoadTag_Data
{
    [Column("LoadtagIdx", Order = 0)]
    public int LoadtagIdx { get; set; }

    [Column("LoadIdx", Order = 1)]
    public int LoadIdx { get; set; }

    [Column("LoadNumber", TypeName = "varchar(25)")]
    public string? LoadNumber { get; set; }

    [Column("TagNumber")]
    public int? TagNumber { get; set; }

    [Column("SheetsPerload")]
    public int? SheetsPerload { get; set; }

    [Column("StacksPerload")]
    public Int16? StacksPerload { get; set; }

    [Column("StationIdx")]
    public int? StationIdx { get; set; }

    [Column("OperationNo")]
    public int? OperationNo { get; set; }

    [Column("LoadCreationTime")]
    public DateTime? LoadCreationTime { get; set; }

    [Column("OperationLink")]
    public int? OperationLink { get; set; }

    [Column("OriginalOrderLink")]
    public int? OriginalOrderLink { get; set; }

    [Column("OpsigalCount")]
    public int? OpsigalCount { get; set; }

    [Column("CombinationLink")]
    public int? CombinationLink { get; set; }

    [Column("Knife")]
    public Int16? Knife { get; set; }

    [Column("VendorTicketNumber", TypeName = "varchar(255)")]
    public string? VendorTicketNumber { get; set; }        
    
}

