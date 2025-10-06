namespace corr.integration.intg.entity;

public class EntityExportStatus {
    public int Id { get; set; }
    public int EntitiesToExportId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public int Pointer { get; set; } = 0;
    public int Count { get; set; } = 0;
    public DateTime CreatedDate { get; set; } = DateTime.Now.ToUniversalTime();
    public EntityToExport? EntityToExport { get; set; }
}