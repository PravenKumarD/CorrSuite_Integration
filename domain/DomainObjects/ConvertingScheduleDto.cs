using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class ConvertingScheduleDto : OrderHeaderDto
    {

        [JsonIgnore]
        public override string PlantId { get; set; }
        [JsonIgnore]
        public override string? EntityId { get; set; }

        [JsonProperty("TRANSACTIONINDEX")]
        public override Int32? TRANSACTIONINDEX { get; set; }

        [JsonProperty("WORKCENTERID")]
        public string? WORKCENTERID { get; set; }

        [JsonProperty("SEQUENCENO")]
        public int? SEQUENCENO { get; set; }

        [JsonProperty("OPERATIONNO")]
        public int? OPERATIONNO { get; set; }

        [JsonProperty("OPERATIONSPLITID")]
        public int? OPERATIONSPLITID { get; set; }

        [JsonProperty("SETUPSTARTDATE")]
        public DateTime? SETUPSTARTDATE { get; set; }

        [JsonProperty("SETUPSTARTTIME")]
        public string? SETUPSTARTTIME { get; set; }

        [JsonProperty("SETUPENDDATE")]
        public DateTime? SETUPENDDATE { get; set; }

        [JsonProperty("SETUPENDTIME")]
        public string? SETUPENDTIME { get; set; }

        [JsonProperty("RUNSTARTDATE")]
        public DateTime? RUNSTARTDATE { get; set; }

        [JsonProperty("RUNSTARTTIME")]
        public string? RUNSTARTTIME { get; set; }

        [JsonProperty("RUNENDDATE")]
        public DateTime? RUNENDDATE { get; set; }

        [JsonProperty("RUNENDTIME")]
        public string? RUNENDTIME { get; set; }

        [JsonProperty("QUANTITYIN")]
        public int? QUANTITYIN { get; set; }

        [JsonProperty("COMPLETEINDICATOR")]
        public string? COMPLETEINDICATOR { get; set; }

        [JsonProperty("INPUTSHEETWIDTH")]
        public float? INPUTSHEETWIDTH { get; set; }

        [JsonProperty("INPUTSHEETLENGTH")]
        public float? INPUTSHEETLENGTH { get; set; }

        [JsonProperty("NUMBEROUT")]
        public int NUMBEROUT { get; set; }

        [JsonProperty("NUMBERIN")]
        public int? NUMBERIN { get; set; }

        [JsonProperty("ORIGWORKCENTERID")]
        public string? ORIGWORKCENTERID { get; set; }

        [JsonProperty("OPERATIONLINK")]
        public int? OPERATIONLINK { get; set; }

        [JsonProperty("MANUFACTURINGINSTRUCTIONS")]
        public string? MANUFACTURINGINSTRUCTIONS { get; set; }

        [JsonProperty("BLANKSREQUIRED")]
        public int? BLANKSREQUIRED { get; set; }
    }
}