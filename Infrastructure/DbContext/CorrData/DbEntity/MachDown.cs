using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("MachDown")]
public class MachDown
{
    [Key]
    [Column("StopPeriodLink")]
    public int StopPeriodLink { get; set; }

    [Column("ParentOpLink")]
    public int? ParentOpLink { get; set; }  

    [Column("AreaLink")]
    public int AreaLink { get; set; }     

    [Column("StopReasonLink")]
    public int StopReasonLink { get; set; }      

    [Column("ShiftID", TypeName = "varchar(20)")]
    public string ShiftID { get; set; }

    [Column("ScheduledDown")]
    public Int16 ScheduledDown { get; set; }     

    [Column("PeriodStartDateTime")]
    public DateTime? PeriodStartDateTime { get; set; }  

    [Column("PeriodEndDateTime")]
    public DateTime? PeriodEndDateTime { get; set; }     

    [Column("LastEditDateTime")]
    public DateTime LastEditDateTime { get; set; }        

    [Column("DataStr2302")]
    public string? DataStr2302 { get; set; }
}
