using corr.integration.common.enums;
using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class EntityToExport {
    public int Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string Key1 { get; set; } = string.Empty;
    public string? Key2 { get; set; }
    public string? Key3 { get; set; }
    public string? Key4 { get; set; }
    public ExportStatus Status { get; set; }
    public int RetryCount { get; set; } = 0;
    public int TotalCount { get; set; } = 0;
    public long LastScanTime { get; set; } = 0;
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();
    public DateTime? ModifiedDate { get; set; } = DateTime.Now.ToUniversalTime();

    [JsonIgnore]
    public List<EntityExportStatus>? EntityExportStat { get; set; }
}