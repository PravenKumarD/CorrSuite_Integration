using Newtonsoft.Json;

namespace corr.integration.domain;

public class FluteDto {
    [JsonProperty("UniqueID")]
    public int UniqueID { get; set; }

    [JsonProperty("ID")]
    public string ID { get; set; }

    [JsonProperty("Caliper")]
    public double Caliper { get; set; }

    [JsonProperty("TakeupFactor")]
    public double TakeupFactor { get; set; }

    [JsonProperty("Areafactor")]
    public double? Areafactor { get; set; }

    [JsonProperty("Description")]
    public string? Description { get; set; }

    [JsonProperty("SortIndex")]
    public short? SortIndex { get; set; }

    [JsonProperty("IsDeleted")]
    public bool? IsDeleted { get; set; } = false;

    [JsonProperty("IsArchived")]
    public bool? IsArchived { get; set; } = false;

    [JsonProperty("SecondaryPaperUploadCode")]
    public string? SecondaryPaperUploadCode { get; set; }

    [JsonProperty("StarchWeight")]
    public double? StarchWeight { get; set; }

    [JsonProperty("AverageWidth")]
    public double? AverageWidth { get; set; }

    [JsonProperty("CostingSpeed")]
    public double? CostingSpeed { get; set; }
}