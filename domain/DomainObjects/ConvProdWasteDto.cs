using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class ConvProdWasteDto
    {
        [JsonProperty("WASTEWEIGHT")]
        public double? WASTEWEIGHT { get; set; }

        [JsonProperty("WASTESHEETS")]
        public int? WASTESHEETS { get; set; }

        [JsonProperty("WASTEREASON")]
        public string? WASTEREASON { get; set; }

        [JsonProperty("WASTECODE")]
        public string? WASTECODE { get; set; }

        [JsonProperty("WASTECATEGORY")]
        public int? WASTECATEGORY { get; set; }

        [JsonProperty("SHIFTID")]
        public string? SHIFTID { get; set; }

        [JsonProperty("TEAMID")]
        public string? TEAMID { get; set; }

        [JsonProperty("TEAMSIZE")]
        public int? TEAMSIZE { get; set; }

        [JsonProperty("EVENTDATE")]
        public DateTime? EVENTDATE { get; set; }

        [JsonProperty("EVENTTIME")]
        public string? EVENTTIME { get; set; }

        [JsonProperty("OPERATIONLINK")]
        public int? OPERATIONLINK { get; set; }

        [JsonProperty("AUXILIARYINFO")]
        public string? AUXILIARYINFO { get; set; }
    }
}