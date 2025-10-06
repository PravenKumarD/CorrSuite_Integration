using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("Transact")]
public class Transact
{
    [Key]
    [Column("TransactionLink")]
    public int TransactionLink { get; set; }

    [Column("NodeLink")]
    public int NodeLink { get; set; }

    [Column("ApplicationID")]
    public int ApplicationID { get; set; }    

    [Column("TransactionType")]
    public int TransactionType { get; set; }      

    [Column("ObjectType")]
    public int ObjectType { get; set; }

    [Column("DataInt1")]
    public int? DataInt1 { get; set; }          

    [Column("DataInt2")]
    public int? DataInt2 { get; set; }

    [Column("DataInt3")]
    public int? DataInt3 { get; set; }

    [Column("DataInt4")]
    public int? DataInt4 { get; set; }

    [Column("DataInt5")]
    public int? DataInt5 { get; set; }

    [Column("DataInt6")]
    public int? DataInt6 { get; set; }

    [Column("DataInt7")]
    public int? DataInt7 { get; set; }

    [Column("DataInt8")]
    public int? DataInt8 { get; set; }

    [Column("DataInt9")]
    public int? DataInt9 { get; set; }

    [Column("DataInt10")]
    public int? DataInt10 { get; set; }    

    [Column("EventDateTime")]
    public DateTime EventDateTime { get; set; }

    [Column("DataStr1", TypeName = "varchar(255)")]
    public string? DataStr1 { get; set; }      

    [Column("DataStr2", TypeName = "varchar(255)")]
    public string? DataStr2 { get; set; } 

    [Column("DataStr3", TypeName = "varchar(255)")]
    public string? DataStr3 { get; set; } 

    [Column("DataStr4", TypeName = "varchar(255)")]
    public string? DataStr4 { get; set; }    

    [Column("Dataflt1")]
    public double? Dataflt1 { get; set; }   

    [Column("Dataflt2")]
    public double? Dataflt2 { get; set; } 

    [Column("Dataflt3")]
    public double? Dataflt3 { get; set; }

    [Column("Dataflt4")]
    public double? Dataflt4 { get; set; }

    [Column("Dataflt5")]
    public double? Dataflt5 { get; set; }

    [Column("Dataflt6")]
    public double? Dataflt6 { get; set; }                            
}

