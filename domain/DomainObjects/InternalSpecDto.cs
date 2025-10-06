using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class InternalSpecDto : OrderHeaderDto
    {
        [JsonProperty("INTERNALSPECID")]
        public string? INTERNALSPECID { get; set; }
    }
}
