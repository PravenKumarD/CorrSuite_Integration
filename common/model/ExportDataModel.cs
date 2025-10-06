namespace corr.integration.common;

public class ExportData<T> where T : IPlantEntity {
    public T Data { get; set; }
    public Dictionary<string, string> Extra { get; set; }
}


public class IPlantEntity {
    public virtual string PlantId { get; set; }
    public virtual string? EntityId  { get; set; }
}

public class ImportRetValue
{
    public ImportRetValue()
    {
        Extra = new Dictionary<string, string>();
    }

    public ImportIntegrationMessageStatus status { get; set; } = ImportIntegrationMessageStatus.Processed;
    public string? EntityName { get; set; }
    public string? Pkey1 { get; set; }
    public string? Pkey2 { get; set; }
    public Dictionary<string, string> Extra { get; set; }
}