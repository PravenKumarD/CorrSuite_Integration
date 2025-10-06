using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.domain;

public class PlantDto: IPlantEntity {
    [JsonProperty("PlantLink")]
    public int PlantLink { get; set; }
   
    [JsonProperty("PlantName")]
    public string PlantName { get; set; }

    [JsonProperty("MetricIndicator")]
    public string MetricIndicator { get; set; }

    [JsonProperty("BPOverheadCostPerArea")]
    public double BPOverheadCostPerArea { get; set; }

    [JsonProperty("BPDefShipCostPerEquivalentArea")]
    public double BPDefShipCostPerEquivalentArea { get; set; }

    [JsonProperty("DataInt2302")]
    public int DataInt2302 { get; set; }    
}