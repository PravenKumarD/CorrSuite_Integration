using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class SpecInfoDto : InternalSpecDto
    {
        [JsonProperty("CUSTWASTE")]
        public int? CUSTWASTE { get; set; }

        [JsonProperty("PROJWASTE")]
        public int? PROJWASTE { get; set; }

        [JsonProperty("SPECIALINSTR")]
        public string? SPECIALINSTR { get; set; }

        [JsonProperty("STACKFLAG")]
        public int? STACKFLAG { get; set; }

        [JsonProperty("ITEMWIDTH")]
        public double? ITEMWIDTH { get; set; }

        [JsonProperty("ITEMLENGTH")]
        public double? ITEMLENGTH { get; set; }

        [JsonProperty("ITEMDEPTH")]
        public double? ITEMDEPTH { get; set; }

        [JsonProperty("GRADEID")]
        public string? GRADEID { get; set; }

        [JsonProperty("JOINING")]
        public string? JOINING { get; set; }

        [JsonProperty("PANELCOUNT")]
        public int? PANELCOUNT { get; set; }

        [JsonProperty("SLOTCOUNT")]
        public int? SLOTCOUNT { get; set; }

        [JsonProperty("FLUTE")]
        public string? FLUTE { get; set; }

        [JsonProperty("STYLECODE")]
        public string? STYLECODE { get; set; }

        [JsonProperty("NUMBERCOLORS")]
        public int? NUMBERCOLORS { get; set; }

        [JsonProperty("NUMBEROUT")]
        public int? NUMBEROUT { get; set; }

        [JsonProperty("NUMBERIN")]
        public int? NUMBERIN { get; set; }

        [JsonProperty("NUMBERUPWIDTH")]
        public int? NUMBERUPWIDTH { get; set; }

        [JsonProperty("NUMBERUPLENGTH")]
        public int? NUMBERUPLENGTH { get; set; }

        [JsonProperty("CUTTINGDIEID")]
        public string? CUTTINGDIEID { get; set; }

        [JsonProperty("PRINTINGDIEID1")]
        public string? PRINTINGDIEID1 { get; set; }

        [JsonProperty("PRINTINGDIEID2")]
        public string? PRINTINGDIEID2 { get; set; }

        [JsonProperty("PRINTINGDIEID3")]
        public string? PRINTINGDIEID3 { get; set; }

        [JsonProperty("PRINTINGDIEID4")]
        public string? PRINTINGDIEID4 { get; set; }

        [JsonProperty("PRINTINGDIEID5")]
        public string? PRINTINGDIEID5 { get; set; }

        [JsonProperty("PRINTINGDIEID6")]
        public string? PRINTINGDIEID6 { get; set; }

        [JsonProperty("PRINTINGDIEID7")]
        public string? PRINTINGDIEID7 { get; set; }

        [JsonProperty("PRINTINGDIEID8")]
        public string? PRINTINGDIEID8 { get; set; }

        [JsonProperty("COLORS1")]
        public string? COLORS1 { get; set; }

        [JsonProperty("COLORS2")]
        public string? COLORS2 { get; set; }

        [JsonProperty("COLORS3")]
        public string? COLORS3 { get; set; }

        [JsonProperty("COLORS4")]
        public string? COLORS4 { get; set; }

        [JsonProperty("COLORS5")]
        public string? ColCOLORS5ors5 { get; set; }

        [JsonProperty("COLORS6")]
        public string? COLORS6 { get; set; }

        [JsonProperty("COLORS7")]
        public string? COLORS7 { get; set; }

        [JsonProperty("COLORS8")]
        public string? COLORS8 { get; set; }

        [JsonProperty("CAD_DRAWING_ID")]
        public string? CAD_DRAWING_ID { get; set; }

        [JsonProperty("CUSTOMERSPECID")]
        public string? CUSTOMERSPECID { get; set; }

        [JsonProperty("CUSTOMERSPECDESCRIPTION")]
        public string? CUSTOMERSPECDESCRIPTION { get; set; }

        [JsonProperty("AUXJOINING")]
        public string? AUXJOINING { get; set; }

        [JsonProperty("ITEMAREA")]
        public double? ITEMAREA { get; set; }

        [JsonProperty("PRINTINGIDDEPTH1")]
        public double? PRINTINGIDDEPTH1 { get; set; }

        [JsonProperty("ITEMWEIGHT")]
        public double? ITEMWEIGHT { get; set; }

        [JsonProperty("PRINT_DRAWING_ID")]
        public string? PRINT_DRAWING_ID { get; set; }

        [JsonProperty("INKCOVERAGE1")]
        public int? INKCOVERAGE1 { get; set; }

        [JsonProperty("INKCOVERAGE2")]
        public int? INKCOVERAGE2 { get; set; }

        [JsonProperty("INKCOVERAGE3")]
        public int? INKCOVERAGE3 { get; set; }

        [JsonProperty("INKCOVERAGE4")]
        public int? INKCOVERAGE4 { get; set; }

        [JsonProperty("INKCOVERAGE5")]
        public int? INKCOVERAGE5 { get; set; }

        [JsonProperty("INKCOVERAGE6")]
        public int? INKCOVERAGE6 { get; set; }

        [JsonProperty("INKCOVERAGE7")]
        public int? INKCOVERAGE7 { get; set; }

        [JsonProperty("INKCOVERAGE8")]
        public int? INKCOVERAGE8 { get; set; }
    }
}
