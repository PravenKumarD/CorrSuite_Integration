using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("LoadTag_Station")]
public class LoadTag_Station
{
    [Column("StationIdx", Order = 0)]
    public int StationIdx { get; set; }

    [Column("Status", Order = 1)]
    public Int16? Status { get; set; }

    [Column("MachineLink")]
    public int? MachineLink { get; set; }

    [Column("WarehouseLink")]
    public int? WarehouseLink { get; set; }
    
    [Column("StationName", TypeName = "varchar(50)")]
    public string StationName { get; set; }

    
}

