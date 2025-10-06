using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class DownTimeDto : OrderHeaderDto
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

        [JsonProperty("DOWNTIMEREASON")]
        public string? DOWNTIMEREASON { get; set; }

        [JsonProperty("DOWNTIMEREASONCODE")]
        public string? DOWNTIMEREASONCODE { get; set; }

        [JsonProperty("STARTDATE")]
        public string? STARTDATE { get; set; }

        [JsonProperty("STARTTIME")]
        public string? STARTTIME { get; set; }

        [JsonProperty("ENDDATE")]
        public string? ENDDATE { get; set; }

        [JsonProperty("ENDTIME")]
        public string? ENDTIME { get; set; }

        [JsonProperty("SETUPID")]
        public string? SETUPID { get; set; }

        [JsonProperty("LASTEDITDATE")]
        public string? LASTEDITDATE { get; set; }

        [JsonProperty("LASTEDITTIME")]
        public string? LASTEDITTIME { get; set; }

        [JsonProperty("CORRUGATORDOWNLINK")]
        public int? CORRUGATORDOWNLINK { get; set; }

        [JsonProperty("IS_SLOW_RUN")]
        public int? IS_SLOW_RUN { get; set; }

        [JsonProperty("NOTES")]
        public string? NOTES { get; set; }

        [JsonProperty("SETUPLINK")]
        public int? SETUPLINK { get; set; }

        [JsonProperty("PRODUCTIONDATE")]
        public string? PRODUCTIONDATE { get; set; }

        [JsonProperty("SEGMENTNO")]
        public int? SEGMENTNO { get; set; }

        [JsonProperty("ACTIVESHIFT")]
        public int? ACTIVESHIFT { get; set; }

        [JsonProperty("IN_SETUP")]
        public int? IN_SETUP { get; set; }

        [JsonProperty("IS_PLANNED")]
        public int? IS_PLANNED { get; set; }

        [JsonProperty("SHIFTSTARTDATETIME")]
        public string? SHIFTSTARTDATETIME { get; set; }

        [JsonProperty("SHIFTENDDATETIME")]
        public string? SHIFTENDDATETIME { get; set; }

        [JsonProperty("DOWNCATEGORY")]
        public int? DOWNCATEGORY { get; set; }
    }
}