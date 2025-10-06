using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class CorrugatorSchedulesDto : OrderHeaderDto
    {
        [JsonIgnore]
        public override string? TransactionType { get; set; }

        [JsonIgnore]
        public override string? ORDERID { get; set; }

        [JsonIgnore]
        public override string? PARTID { get; set; }

        [JsonIgnore]
        public override string PlantId { get; set; }

        [JsonIgnore]
        public override string? EntityId { get; set; }

        [JsonProperty("CORRCODE")]
        public string? CORRCODE { get; set; }

        [JsonProperty("Setup")]
        public CorrScheduleSetupDto? Setup { get; set; }
    }
}