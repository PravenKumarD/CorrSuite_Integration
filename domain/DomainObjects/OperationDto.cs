using Newtonsoft.Json;
using corr.integration.common;

namespace corr.integration.domain;

public class OperationDto: IPlantEntity{

    [JsonProperty("OperationLink")]
    public int OperationLink { get; set; }

    [JsonProperty("OrderLink")]
    public int OrderLink { get; set; }

    [JsonProperty("OperationNo")]
    public int OperationNo { get; set; }

    [JsonProperty("SplitNumber")]
    public int SplitNumber { get; set; }

}