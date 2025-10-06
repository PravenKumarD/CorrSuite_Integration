
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.infra.model;

[Table("app_version")]
public class DbAppVersion {
    [Column("id")]
    public int Id { get; set; }
    [Column("module")]
    public string Module { get; set; }
    [Column("version")]
    public string Version { get; set; }
    [Column("major")]
    public int Major { get; set; }
    [Column("minor")]
    public int Minor { get; set; }
    [Column("patch")]
    public int Patch { get; set; }
    [Column("active")]
    public bool Active { get; set; }
    [Column("cdate")]
    public DateTime? CDate { get; set; }
}