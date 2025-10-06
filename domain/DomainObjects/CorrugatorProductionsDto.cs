using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class CorrugatorProductionsDto: OrderHeaderDto
    {

        [JsonIgnore]
        public override required string TransactionType { get; set; }

        [JsonIgnore]
        public override string? ORDERID { get; set; }

        [JsonIgnore]
        public override string? PARTID { get; set; }

        [JsonIgnore]
        public override string PlantId { get; set; }

        [JsonIgnore]
        public override string? EntityId { get; set; }

        [JsonProperty("CORRCODE", Order = -2)]
        public string? CORRCODE { get; set; }

        [JsonProperty("SHIFTID")]
        public string? SHIFTID { get; set; }

        [JsonProperty("TEAMID")]
        public string? TEAMID { get; set; }

        [JsonProperty("TEAMSIZE")]
        public int? TEAMSIZE { get; set; }

        [JsonProperty("Setup")]
        public SetupDto? Setup { get; set; }

        [JsonProperty("DownTime")]
        public List<DownTimeDto>? DownTime { get; set; }

        [JsonProperty("Waste")]
        public List<WasteDto>? Waste { get; set; }
    }
}