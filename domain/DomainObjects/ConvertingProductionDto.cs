using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class ConvertingProductionsDto : OrderHeaderDto
    {
        [JsonIgnore]
        public override string? TransactionType { get; set; }

        [JsonIgnore]
        public override string PlantId { get; set; }

        [JsonIgnore]
        public override string? EntityId { get; set; }

        [JsonProperty("WORKCENTERID")]
        public string? WORKCENTERID { get; set; }

        [JsonProperty("OPERATIONNO")]
        public int? OPERATIONNO { get; set; }

        [JsonProperty("OPERATIONSPLITID")]
        public int? OPERATIONSPLITID { get; set; }

        [JsonProperty("LOTID")]
        public string? LOTID { get; set; }

        [JsonProperty("CONVERTORDERID")]
        public string? CONVERTORDERID { get; set; }

        [JsonProperty("CONVERTPARTID")]
        public string? CONVERTPARTID { get; set; }

        [JsonProperty("LASTEDITTIME")]
        public string? LASTEDITTIME { get; set; }

        [JsonProperty("LASTEDITDATE")]
        public string? LASTEDITDATE { get; set; }

        [JsonProperty("Production")]
        public ConvProdDto? Production { get; set; }

        [JsonProperty("Waste")]
        public List<ConvProdWasteDto>? Waste { get; set; }

        [JsonProperty("DownTime")]
        public List<ConvProdDownTimeDto>? DownTime { get; set; }
    }
}