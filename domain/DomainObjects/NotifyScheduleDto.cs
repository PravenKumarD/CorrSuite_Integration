using Newtonsoft.Json;

namespace corr.integration.domain;

public class NotifyScheduleDto{
    [JsonProperty("OrderLink")]
    public int OrderLink { get; set; }

    [JsonProperty("PreferredCorrugationFlag")]
    public int PreferredCorrugationFlag { get; set; }

}