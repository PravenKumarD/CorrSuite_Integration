using corr.integration.common;
using EFI.COM.OAGIS.V4;
using Newtonsoft.Json;

namespace corr.integration.intg.entity;

public class ImportAcknowledgeDto : IPlantEntity
{
    [JsonProperty("Id")]
    public int Id { get; set; }

    [JsonProperty("CorrelationId")]
    public string CorrelationId { get; set; }

    [JsonProperty("DataArea")]
    public string DataArea { get; set; }
}