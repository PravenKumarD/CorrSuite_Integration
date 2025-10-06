using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class WasteDto : OrderHeaderDto
    {
        [JsonIgnore]
        public override required string TransactionType { get; set; }

        [JsonIgnore]
        public override Int32? TRANSACTIONINDEX { get; set; }

        [JsonIgnore]
        public override string? PLANTID { get; set; }

        [JsonIgnore]
        public override string PlantId { get; set; }

        [JsonIgnore]
        public override string? EntityId  { get; set; }

        [JsonProperty("SETUPID")]
        public string? SETUPID { get; set; }

        [JsonProperty("OPERATIONNO")]
        public int? OPERATIONNO { get; set; }

        [JsonProperty("WASTELINEAL")]
        public double? WASTELINEAL { get; set; }

        [JsonProperty("WASTEWEIGHT")]
        public double? WASTEWEIGHT { get; set; }

        [JsonProperty("WASTESHEETS")]
        public int? WASTESHEETS { get; set; }

        [JsonProperty("WASTEREASON")]
        public string? WASTEREASON { get; set; }

        [JsonProperty("BOARDWIDTH")]
        public double? BOARDWIDTH { get; set; }

        [JsonProperty("GRADEID")]
        public string? GRADEID { get; set; }

        [JsonProperty("LINER1")]
        public string? LINER1 { get; set; }

        [JsonProperty("LINER1WIDTH")]
        public double? LINER1WIDTH { get; set; }

        [JsonProperty("MEDIUM1")]
        public string? MEDIUM1 { get; set; }

        [JsonProperty("MEDIUM1WIDTH")]
        public double? MEDIUM1WIDTH { get; set; }

        [JsonProperty("LINER2")]
        public string? LINER2 { get; set; }

        [JsonProperty("LINER2WIDTH")]
        public double? LINER2WIDTH { get; set; }

        [JsonProperty("MEDIUM2")]
        public string? MEDIUM2 { get; set; }

        [JsonProperty("MEDIUM2WIDTH")]
        public double? MEDIUM2WIDTH { get; set; }

        [JsonProperty("LINER3")]
        public string? LINER3 { get; set; }

        [JsonProperty("LINER3WIDTH")]
        public double? LINER3WIDTH { get; set; }

        [JsonProperty("MEDIUM3")]
        public string? MEDIUM3 { get; set; }

        [JsonProperty("MEDIUM3WIDTH")]
        public double? MEDIUM3WIDTH { get; set; }

        [JsonProperty("LINER4")]
        public string? LINER4 { get; set; }

        [JsonProperty("LINER4WIDTH")]
        public double? LINER4WIDTH { get; set; }

        [JsonProperty("EVENTDATETIME")]
        public string? EVENTDATETIME { get; set; }

        [JsonProperty("EVENTTIME")]
        public string? EVENTTIME { get; set; }

        [JsonProperty("SHIFTID")]
        public string? SHIFTID { get; set; }

        [JsonProperty("LASTEDITDATE")]
        public string? LASTEDITDATE { get; set; }

        [JsonProperty("LASTEDITTIME")]
        public string? LASTEDITTIME { get; set; }

        [JsonProperty("wastereasoncode")]
        public string? wastereasoncode { get; set; }

        [JsonProperty("EVENTDATE")]
        public string? EVENTDATE { get; set; }

        [JsonProperty("SETUPLINK")]
        public int? SETUPLINK { get; set; }

        [JsonProperty("PRODUCTIONDATE")]
        public string? PRODUCTIONDATE { get; set; }

        [JsonProperty("STEPNO")]
        public double? STEPNO { get; set; }

        [JsonProperty("SEGMENTNO")]
        public int? SEGMENTNO { get; set; }
    }
}