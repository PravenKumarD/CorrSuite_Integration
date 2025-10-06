using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class CorrScheduleSetupDto
    {
        [JsonProperty("SETUPID")]
        public string? SETUPID { get; set; }

        [JsonProperty("BOARDWIDTH")]
        public double? BOARDWIDTH { get; set; }

        [JsonProperty("GRADEID")]
        public string? GRADEID { get; set; }

        [JsonProperty("PLANNEDSTARTDATE")]
        public string? PLANNEDSTARTDATE { get; set; }

        [JsonProperty("PLANNEDSTARTTIME")]
        public string? PLANNEDSTARTTIME { get; set; }

        [JsonProperty("PLANNEDENDDATE")]
        public string? PLANNEDENDDATE { get; set; }

        [JsonProperty("PLANNEDENDTIME")]
        public string? PLANNEDENDTIME { get; set; }

        [JsonProperty("LINER1")]
        public string? LINER1 { get; set; }

        [JsonProperty("MEDIUM1")]
        public string? MEDIUM1 { get; set; }

        [JsonProperty("LINER2")]
        public string? LINER2 { get; set; }

        [JsonProperty("MEDIUM2")]
        public string? MEDIUM2 { get; set; }

        [JsonProperty("LINER3")]
        public string? LINER3 { get; set; }

        [JsonProperty("MEDIUM3")]
        public string? MEDIUM3 { get; set; }

        [JsonProperty("LINER4")]
        public string? LINER4 { get; set; }

        [JsonProperty("LINER1WIDTH")]
        public double? LINER1WIDTH { get; set; }

        [JsonProperty("MEDIUM1WIDTH")]
        public double? MEDIUM1WIDTH { get; set; }

        [JsonProperty("LINER2WIDTH")]
        public double? LINER2WIDTH { get; set; }

        [JsonProperty("MEDIUM2WIDTH")]
        public double? MEDIUM2WIDTH { get; set; }

        [JsonProperty("LINER3WIDTH")]
        public double? LINER3WIDTH { get; set; }

        [JsonProperty("MEDIUM3WIDTH")]
        public double? MEDIUM3WIDTH { get; set; }

        [JsonProperty("LINER4WIDTH")]
        public double? LINER4WIDTH { get; set; }

        [JsonProperty("SETUPLINK")]
        public int? SETUPLINK { get; set; }

        [JsonProperty("TEST")]
        public int? TEST { get; set; }

        [JsonProperty("CTISETUPID")]
        public string? CTISETUPID { get; set; }

        [JsonProperty("SETUPINSTRUCTIONS")]
        public string? SETUPINSTRUCTIONS { get; set; }

        [JsonProperty("Orders")]
        public List<ScheduleKnifeDto>? Orders { get; set; }
    }
}