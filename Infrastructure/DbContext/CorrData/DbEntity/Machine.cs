using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("Machine")]
public partial class Machine
{
    [Key]
    [Column("AreaLink")]
    public int Arealink { get; set; }

    [Column("MachineID", TypeName = "varchar(20)")]
    public string? MachineID { get; set; }

    [Column("MachineDescription", TypeName = "varchar(255)")]
    public string? MachineDescription { get; set; }

    [Column("DataInt2302")]
    public int? DataInt2302 { get; set; }

    [Column("MachineStatus")]
    public Int16 MachineStatus { get; set; }

    [Column("ShippingFlag")]
    public Int16? ShippingFlag { get; set; }
    
    [Column("MachineType")]
    public Int16? MachineType { get; set; }
    
    
}
