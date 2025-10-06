using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class ConvertingOpInfoDto : OrderHeaderDto
    {
        [JsonProperty("ID")]
        public string ID { get; set; }

        [JsonProperty("WORKCENTERID")]
        public string? WORKCENTERID { get; set; }

        [JsonProperty("ROUTINGNO")]
        public int? ROUTINGNO { get; set; }

        [JsonProperty("MANUFACTURINGSTAGE")]
        public int? MANUFACTURINGSTAGE { get; set; }

        [JsonProperty("OPERATIONNO")]
        public int? OPERATIONNO { get; set; }

        [JsonProperty("TASKNO")]
        public int? TASKNO { get; set; }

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

        [JsonProperty("CUTTINGDIEID")]
        public string? CUTTINGDIEID { get; set; }

        [JsonProperty("COLORS1")]
        public string? COLORS1 { get; set; }

        [JsonProperty("COLORS2")]
        public string? COLORS2 { get; set; }

        [JsonProperty("COLORS3")]
        public string? COLORS3 { get; set; }

        [JsonProperty("COLORS4")]
        public string? COLORS4 { get; set; }

        [JsonProperty("COLORS5")]
        public string? COLORS5 { get; set; }

        [JsonProperty("COLORS6")]
        public string? COLORS6 { get; set; }

        [JsonProperty("COLORS7")]
        public string? COLORS7 { get; set; }

        [JsonProperty("COLORS8")]
        public string? COLORS8 { get; set; }

        [JsonProperty("NUMBEROUT")]
        public int? NUMBEROUT { get; set; }

        [JsonProperty("NUMBERUPWIDTH")]
        public int? NUMBERUPWIDTH { get; set; }

        [JsonProperty("NUMBERUPLENGTH")]
        public int? NUMBERUPLENGTH { get; set; }

        [JsonProperty("INPUTWIDTH")]
        public double? INPUTWIDTH { get; set; }

        [JsonProperty("INPUTLENGTH")]
        public double? INPUTLENGTH { get; set; }

        [JsonProperty("INPUTMULTIPLIER")]
        public int? INPUTMULTIPLIER { get; set; }

        [JsonProperty("RATECLASS")]
        public string? RATECLASS { get; set; }

        [JsonProperty("FIXEDRUNTIME")]
        public int? FIXEDRUNTIME { get; set; }

        [JsonProperty("CLASSARUNNINGRATE")]
        public int? CLASSARUNNINGRATE { get; set; }

        [JsonProperty("CLASSAPROJSETUP")]
        public int? CLASSAPROJSETUP { get; set; }

        [JsonProperty("CLASSBRUNNINGRATE")]
        public int? CLASSBRUNNINGRATE { get; set; }

        [JsonProperty("CLASSBPROJSETUP")]
        public int? CLASSBPROJSETUP { get; set; }

        [JsonProperty("CLASSCRUNNINGRATE")]
        public int? CLASSCRUNNINGRATE { get; set; }

        [JsonProperty("CLASSCPROJSETUP")]
        public int? CLASSCPROJSETUP { get; set; }

        [JsonProperty("CLASSDRUNNINGRATE")]
        public int? CLASSDRUNNINGRATE { get; set; }

        [JsonProperty("CLASSDPROJSETUP")]
        public int? CLASSDPROJSETUP { get; set; }

        [JsonProperty("CLASSERUNNINGRATE")]
        public int? CLASSERUNNINGRATE { get; set; }

        [JsonProperty("CLASSEPROJSETUP")]
        public int? CLASSEPROJSETUP { get; set; }

        [JsonProperty("POSTDELAY")]
        public int? POSTDELAY { get; set; }

        [JsonProperty("MAXDELAYDUR")]
        public int? MAXDELAYDUR { get; set; }

        [JsonProperty("PREDELAY")]
        public int? PREDELAY { get; set; }

        [JsonProperty("NUMBERIN")]
        public int? NUMBERIN { get; set; }

        [JsonProperty("SETUPCODE")]
        public string? SETUPCODE { get; set; }

        [JsonProperty("TOOLING")]
        public string? TOOLING { get; set; }

        [JsonProperty("NOTES")]
        public string? NOTES { get; set; }

        [JsonProperty("BUNDLECOUNT")]
        public int? BUNDLECOUNT { get; set; }

        [JsonProperty("STEPNO")]
        public int? STEPNO { get; set; }

        [JsonProperty("PRINTINGIDDEPTH1")]
        public double? PRINTINGIDDEPTH1 { get; set; }

        [JsonProperty("CUTTINGDIEID2")]
        public string? CUTTINGDIEID2 { get; set; }

        [JsonProperty("LAYOUTURL")]
        public string? LAYOUTURL { get; set; }

        [JsonProperty("HANDHOLEINDICATOR")]
        public int? HANDHOLEINDICATOR { get; set; }

        [JsonProperty("QUALITY")]
        public string? QUALITY { get; set; }

        [JsonProperty("PRINTDRAWINGID")]
        public string? PRINTDRAWINGID { get; set; }

        [JsonProperty("Scores")]
        public List<OperScoreInfoDto>? Scores { get; set; }

        [JsonProperty("AddonCodes")]
        public List<OperProcessInfoDto>? AddonCodes { get; set; }


    }
}
