using Newtonsoft.Json;
using corr.integration.common;

namespace corr.integration.domain;

public class OrdersDto: IPlantEntity{

    [JsonProperty("Orderlink")]
    public int Orderlink { get; set; }

    [JsonProperty("PlantLink")]
    public int PlantLink { get; set; }

    [JsonProperty("OrderID")]
    public string? OrderID { get; set; }

    [JsonProperty("PartID")]
    public string? PartID { get; set; }

    [JsonProperty("SplitNumber")]
    public int? SplitNumber { get; set; }

    [JsonProperty("PreferredCorrugationFlag")]
    public int? PreferredCorrugationFlag { get; set; }

}