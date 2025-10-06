using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("Areashft")]
public class Areashft
{
    [Key]
    [Column("ShiftLink")]
    public int ShiftLink { get; set; }

    [Column("AreaLink")]
    public int AreaLink { get; set; }

    [Column("ShiftNumber")]
    public Int16 ShiftNumber { get; set; }        

    [Column("ShiftID", TypeName = "varchar(20)")]
    public string ShiftID { get; set; } 

    [Column("StartDateTime")]
    public DateTime StartDateTime { get; set; }  

    [Column("EndDateTime")]
    public DateTime EndDateTime { get; set; }  

    [Column("ActiveShift")]
    public Int16 ActiveShift { get; set; }     

    [Column("CrewID", TypeName = "varchar(20)")]
    public string CrewID { get; set; }      

    [Column("CrewSize")]
    public Int16 CrewSize { get; set; }             
                  
}

