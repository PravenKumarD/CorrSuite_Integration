using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("Plant")]
public class Plant
{
    [Key]
    [Column("Plantlink")]
    public int Plantlink { get; set; }

    [Column("DataInt2302")]
    public int? DataInt2302 { get; set; }

    [Column("PlantName", TypeName = "varchar(30)")]
    public string PlantName { get; set; }

    [Column("PlantID", TypeName = "varchar(30)")]
    public string PlantID { get; set; }

    [Column("FunctionalCurrencyLink")]
    public int? FunctionalCurrencyLink { get; set; }    
    
}
