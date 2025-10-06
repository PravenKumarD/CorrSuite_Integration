using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class ReportOrderStatusDto : OrderHeaderDto
    {

        [JsonIgnore]
        public override required string TransactionType { get; set; }
        [JsonIgnore]
        public override string PlantId { get; set; }
        [JsonIgnore]
        public override string? EntityId { get; set; }

        [JsonProperty("TRANSACTIONINDEX")]
        public override Int32? TRANSACTIONINDEX { get; set; }

        [JsonProperty("ORDERSTATUS")]
        public int ORDERSTATUS { get; set; }

        [JsonProperty("PARENTORDERID")]
        public string? PARENTORDERID { get; set; }

        [JsonProperty("PARENTPARTID")]
        public string? PARENTPARTID { get; set; }

        [JsonProperty("EVENTDATE")]
        public DateTime? EVENTDATE { get; set; }

        [JsonProperty("EVENTTIME")]
        public string? EVENTTIME { get; set; }

        [JsonProperty("TOTALSCHEDQTY")]
        public int? TOTALSCHEDQTY { get; set; }

        [JsonProperty("STATUSDESCRIPTION")]
        public string? STATUSDESCRIPTION { get; set; }

        [JsonProperty("DIRECTSTATUS")]
        public int? DIRECTSTATUS { get; set; }

        [JsonProperty("DIRECTSTATUSDESCRIPTION")]
        public string? DIRECTSTATUSDESCRIPTION { get; set; }
    
    }
}