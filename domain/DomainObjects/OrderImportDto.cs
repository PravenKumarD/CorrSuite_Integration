using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class OrderImportDto : InternalSpecDto
    {
        [JsonProperty("Info")]
        public OrderInfoDto? Info { get; set; }

        [JsonProperty("Spec")]
        public SpecInfoDto? Spec { get; set; }

        [JsonProperty("CorrugatorOperations")]
        public CorrugatorOpInfoDto? CorrugatorOperations { get; set; }

        [JsonProperty("ConvertingOperations")]
        public List<ConvertingOpInfoDto>? ConvertingOperations { get; set; }

        [JsonProperty("LoadForm")]
        public LoadFormDto? LoadForm { get; set; }
    }
}
