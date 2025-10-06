using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.domain;

public class LoadTagStationDto: IPlantEntity {
    [JsonProperty("StationIdx")]
    public int StationIdx { get; set; }
   
    [JsonProperty("Status")]
    public int Status { get; set; }

    [JsonProperty("MachineLink")]
    public int MachineLink { get; set; }
}