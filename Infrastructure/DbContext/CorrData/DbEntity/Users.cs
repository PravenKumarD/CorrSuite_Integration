using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("Users")]
public class Users
{
    [Key]
    [Column("UserLink")]
    public int UserLink { get; set; }

    [Column("DataInt2305")]
    public int? DataInt2305 { get; set; }
}
