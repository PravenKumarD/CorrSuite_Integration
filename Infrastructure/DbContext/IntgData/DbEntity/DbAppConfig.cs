using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace corr.integration.infra.model;

[Table("app_config")]
public class DbAppConfig {
    public DbAppConfig(string key, string value)
    {
        this.Key = key;
        this.Value = value;
    }

    public DbAppConfig()
    {
        this.Key = string.Empty;
        this.Value = string.Empty;
    }

    [Column("id")]
    [Key]
    public int Id { get; set; }

    [Column("order")]
    public int Order { get; set; }

    [Column("key")]
    public string Key { get; set; }

    [Column("value")]
    public string Value { get; set; }

    [Column("secret")]
    public Boolean Secret { get; set; }

    [Column("cdate")]
    public DateTime? CDate { get; set; }

    [Column("mdate")]
    public DateTime? MDate { get; set; }

    [Column("created_by")]
    public string? CreatedBy { get; set; }

    [Column("modified_by")]
    public string? ModifiedBy { get; set; }
}