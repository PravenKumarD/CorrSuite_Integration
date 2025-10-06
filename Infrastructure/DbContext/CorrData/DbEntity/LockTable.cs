using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("LockTable")]
public class LockTable
{
    [Key]
    [Column("LockLink")]
    public int LockLink { get; set; }

    [Column("TableName", TypeName = "varchar(30)")]
    public string TableName { get; set; }

    [Column("NodeLink")]
    public Int16 NodeLink { get; set; }    

    [Column("ApplicationID")]
    public int ApplicationID { get; set; }

    [Column("DataInt1")]
    public int? DataInt1 { get; set; }

    [Column("DataInt2")]
    public int? DataInt2 { get; set; }

    [Column("DataInt3")]
    public int? DataInt3 { get; set; }  

    [Column("EventDateTime")]
    public DateTime? EventDateTime { get; set; }           
}
