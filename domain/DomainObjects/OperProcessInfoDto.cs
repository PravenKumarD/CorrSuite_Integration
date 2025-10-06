using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class OperProcessInfoDto: OrderHeaderDto
    {
        [JsonProperty("PROCESSCODE")]
        public string? PROCESSCODE { get; set; }

        [JsonProperty("PROCESSCOVERAGE")]
        public double? PROCESSCOVERAGE { get; set; }

        [JsonProperty("PROCESSDESCRIPTION")]
        public string? PROCESSDESCRIPTION { get; set; }
    }
}
