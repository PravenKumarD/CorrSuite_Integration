using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class OperScoreInfoDto
    {
        [JsonProperty("SCOREINDEX")]
        public int? SCOREINDEX { get; set; }

        [JsonProperty("SCOREPOSITION")]
        public double? SCOREPOSITION { get; set; }

        [JsonProperty("SCOREPOLARITY")]
        public string? SCOREPOLARITY { get; set; }

        [JsonProperty("SCOREOFFSET")]
        public double? SCOREOFFSET { get; set; }

        [JsonProperty("SCORETYPE")]
        public string? SCORETYPE { get; set; }
    }
}
