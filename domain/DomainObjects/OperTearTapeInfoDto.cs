using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class OperTearTapeInfoDto : OrderHeaderDto
    {
        [JsonProperty("TEARTAPEINDEX")]
        public int? TEARTAPEINDEX { get; set; }

        [JsonProperty("TEARTAPEPOSITION")]
        public double? TEARTAPEPOSITION { get; set; }

        [JsonProperty("TEARTAPEDESCRIPTION")]
        public string? TEARTAPEDESCRIPTION { get; set; }

        [JsonProperty("TEARTAPETYPE")]
        public int? TEARTAPETYPE { get; set; }
    }
}
