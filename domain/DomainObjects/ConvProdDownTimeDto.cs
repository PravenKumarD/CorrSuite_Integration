using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class ConvProdDownTimeDto
    {
        [JsonProperty("DOWNTIMEREASON")]
        public string? DOWNTIMEREASON { get; set; }

        [JsonProperty("DOWNTIMEREASONCODE")]
        public string? DOWNTIMEREASONCODE { get; set; }

        [JsonProperty("SHIFTID")]
        public string? SHIFTID { get; set; }

        [JsonProperty("TEAMID")]
        public string? TEAMID { get; set; }

        [JsonProperty("TEAMSIZE")]
        public int? TEAMSIZE { get; set; }

        [JsonProperty("STARTDATE")]
        public DateTime? STARTDATE { get; set; }

        [JsonProperty("STARTTIME")]
        public string? STARTTIME { get; set; }

        [JsonProperty("ENDDATE")]
        public DateTime? ENDDATE { get; set; }

        [JsonProperty("ENDTIME")]
        public string? ENDTIME { get; set; }

        [JsonProperty("OPERATIONLINK")]
        public int? OPERATIONLINK { get; set; }

        [JsonProperty("DOWNCATEGORY")]
        public int? DOWNCATEGORY { get; set; }

        [JsonProperty("MACHINEHOURS")]
        public int? MACHINEHOURS { get; set; }

        [JsonProperty("LABORHOURS")]
        public int? LABORHOURS { get; set; }

        [JsonProperty("COMMENTS")]
        public string? COMMENTS { get; set; }
    }
}