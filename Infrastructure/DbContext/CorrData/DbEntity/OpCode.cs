using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.ctidb.model;

[Table("Opcode")]
public class Opcode
{
    [Key]
    [Column("OpcodeLink")]
    public int OpcodeLink { get; set; }

    [Column("DataInt2301")]
    public int? DataInt2301 { get; set; }
}
