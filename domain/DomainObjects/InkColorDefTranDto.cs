using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class InkColorDefTranDto : OrderHeaderDto
    {
        [JsonProperty("PLANTCOLORCODE")]
        public string? PLANTCOLORCODE { get; set; }

        [JsonProperty("PLANTCOLORDESC")]
        public string? PLANTCOLORDESC { get; set; }

        [JsonProperty("PSCOLORCODE")]
        public int? PSCOLORCODE { get; set; }

        [JsonProperty("CTIHUECODE")]
        public int? CTIHUECODE { get; set; }

        [JsonProperty("CTISHADECODE")]
        public int? CTISHADECODE { get; set; }
    }

}