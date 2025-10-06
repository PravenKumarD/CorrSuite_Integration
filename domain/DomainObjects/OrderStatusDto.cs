using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class OrderStatusDto: OrderHeaderDto
    {
        [JsonProperty("HOLDREASON")]
        public string? HOLDREASON { get; set; }

        [JsonProperty("HOLDUNTILDATE")]
        public DateTime? HOLDUNTILDATE { get; set; }

        [JsonProperty("HOLDUNTILTIME")]
        public string? HOLDUNTILTIME { get; set; }

        [JsonProperty("SHEETBOARDPO")]
        public string? SHEETBOARDPO { get; set; }

        [JsonProperty("SUPPLIERORDERID")]
        public string? SUPPLIERORDERID { get; set; }

        [JsonProperty("SHEETSRECEIVED")]
        public int? SHEETSRECEIVED { get; set; }

        [JsonProperty("PARENTORDERID")]
        public string? PARENTORDERID { get; set; }

        [JsonProperty("PARENTPARTID")]
        public string? PARENTPARTID { get; set; }

        [JsonProperty("COMPONENTQTY")]
        public int? COMPONENTQTY { get; set; }

        [JsonProperty("STEPNO")]
        public double? STEPNO { get; set; }

        [JsonProperty("OPERATIONNO")]
        public int? OPERATIONNO { get; set; }

        [JsonProperty("INVONHAND")]
        public int? INVONHAND { get; set; }

        [JsonProperty("INVALLOCATED")]
        public int? INVALLOCATED { get; set; }

        [JsonProperty("NEXTRELEASE")]
        public DateTime? NEXTRELEASE { get; set; }

        [JsonProperty("SHIPMENTIDENTIFIER")]
        public string? SHIPMENTIDENTIFIER { get; set; }

        [JsonProperty("TRAILERID")]
        public string? TRAILERID { get; set; }

        [JsonProperty("LOCATION")]
        public string? LOCATION { get; set; }

        [JsonProperty("SHEETSHIPPED")]
        public int? SHEETSHIPPED { get; set; }
    }
}
