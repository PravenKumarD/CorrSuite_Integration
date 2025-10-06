using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class KnifeDto
    {
        [JsonProperty("KNIFE")]
        public string? KNIFE { get; set; }

        [JsonProperty("ORDERID")]
        public string? ORDERID { get; set; }

        [JsonProperty("PARTID")]
        public string? PARTID { get; set; }

        [JsonProperty("OPERATIONNO")]
        public int? OPERATIONNO { get; set; }

        [JsonProperty("BLANKWIDTH")]
        public double? BLANKWIDTH { get; set; }

        [JsonProperty("BLANKLENGTH")]
        public double? BLANKLENGTH { get; set; }

        [JsonProperty("TOTALQTY")]
        public int? TOTALQTY { get; set; }

        [JsonProperty("GOODQTY")]
        public int? GOODQTY { get; set; }

        [JsonProperty("GOODQTYAUX")]
        public int? GOODQTYAUX { get; set; }

        [JsonProperty("WASTEQTYAUX")]
        public int? WASTEQTYAUX { get; set; }

        [JsonProperty("PLANNEDQTY")]
        public int? PLANNEDQTY { get; set; }

        [JsonProperty("PLANNEDTOTAL")]
        public int? PLANNEDTOTAL { get; set; }

        [JsonProperty("NUMBERACROSS")]
        public int? NUMBERACROSS { get; set; }

        [JsonProperty("COMPLETEFLAG")]
        public string? COMPLETEFLAG { get; set; }

        [JsonProperty("MACHINETIME")]
        public int? MACHINETIME { get; set; }

        [JsonProperty("OPSTEPNO")]
        public double? OPSTEPNO { get; set; }

        [JsonProperty("PORDERID")]
        public string? PORDERID { get; set; }

        [JsonProperty("POPARTID")]
        public string? POPARTID { get; set; }

        [JsonProperty("LOTID")]
        public string? LOTID { get; set; }

        [JsonProperty("NOTIFICATIONCODE")]
        public string? NOTIFICATIONCODE { get; set; }

        [JsonProperty("TOTALUNITQTY")]
        public int? TOTALUNITQTY { get; set; }

        [JsonProperty("GOODUNITQTY")]
        public int? GOODUNITQTY { get; set; }

        [JsonProperty("GOODUNITQTYAUX")]
        public int? GOODUNITQTYAUX { get; set; }

        [JsonProperty("WASTEUNITQTYAUX")]
        public int? WASTEUNITQTYAUX { get; set; }

        [JsonProperty("PLANNEDUNITQTY")]
        public int? PLANNEDUNITQTY { get; set; }

        [JsonProperty("PLANNEDUNITTOTAL")]
        public int? PLANNEDUNITTOTAL { get; set; }

        [JsonProperty("LINER1WEIGHT")]
        public double? LINER1WEIGHT { get; set; }

        [JsonProperty("MEDIUM1WEIGHT")]
        public double? MEDIUM1WEIGHT { get; set; }

        [JsonProperty("LINER2WEIGHT")]
        public double? LINER2WEIGHT { get; set; }

        [JsonProperty("MEDIUM2WEIGHT")]
        public double? MEDIUM2WEIGHT { get; set; }

        [JsonProperty("LINER3WEIGHT")]
        public double? LINER3WEIGHT { get; set; }

        [JsonProperty("MEDIUM3WEIGHT")]
        public double? MEDIUM3WEIGHT { get; set; }

        [JsonProperty("LINER4WEIGHT")]
        public double? LINER4WEIGHT { get; set; }

        [JsonProperty("ORDERROTATEFLAG")]
        public int? ORDERROTATEFLAG { get; set; }
    }
}