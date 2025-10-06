using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class FinishedGoodsChangeDto : OrderHeaderDto
    {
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

        [JsonProperty("LOADID")]
        public string? LOADID { get; set; }

        [JsonProperty("UNITNO")]
        public int? UNITNO { get; set; }

        [JsonProperty("TOTALLOADQTY")]
        public int? TOTALLOADQTY { get; set; }

        [JsonProperty("STACKCOUNT")]
        public int? STACKCOUNT { get; set; }

        [JsonProperty("LOADSIZE")]
        public int? LOADSIZE { get; set; }

        [JsonProperty("REPRINTINDICATOR")]
        public string? REPRINTINDICATOR { get; set; }

        [JsonProperty("STRAPPATTERN")]
        public string? STRAPPATTERN { get; set; }

        [JsonProperty("COMPRESSION")]
        public int? COMPRESSION { get; set; }

        [JsonProperty("STACKINGPATTERN")]
        public string? STACKINGPATTERN { get; set; }

        [JsonProperty("PROTECTCODE")]
        public string? PROTECTCODE { get; set; }

        [JsonProperty("CONVEYORINFO")]
        public string? CONVEYORINFO { get; set; }

        [JsonProperty("PALLETTYPE")]
        public string? PALLETTYPE { get; set; }

        [JsonProperty("EVENTDATETIME")]
        public string? EVENTDATETIME { get; set; }

        [JsonProperty("EVENTTIME")]
        public string? EVENTTIME { get; set; }

        [JsonProperty("STEPNO")]
        public float? STEPNO { get; set; }

        [JsonProperty("SAPPOID")]
        public int? SAPPOID { get; set; }

        [JsonProperty("WASTEDQUANTITY")]
        public int? WASTEDQUANTITY { get; set; }

        [JsonProperty("INTERNALSPECID")]
        public string? INTERNALSPECID { get; set; }

        [JsonProperty("ORIGINALQUANTITY")]
        public int? ORIGINALQUANTITY { get; set; }

        [JsonProperty("LOTID")]
        public string? LOTID { get; set; }

        [JsonProperty("CONSUMEDQTY")]
        public string? CONSUMEDQTY { get; set; }

        [JsonProperty("WEIGHT")]
        public decimal? WEIGHT { get; set; }

        [JsonProperty("CALCULATEDWEIGHT")]
        public decimal? CALCULATEDWEIGHT { get; set; }

        [JsonProperty("STATUS")]
        public short? STATUS { get; set; }

        [JsonProperty("CONSUMINGORDERID")]
        public string? CONSUMINGORDERID { get; set; }

        [JsonProperty("CONSUMINGPARTID")]
        public string? CONSUMINGPARTID { get; set; }
    }
}