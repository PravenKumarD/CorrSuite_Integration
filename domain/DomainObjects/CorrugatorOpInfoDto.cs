using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class CorrugatorOpInfoDto : OrderHeaderDto
    {
        [JsonProperty("OPERATIONINDEX")]
        public string? OPERATIONINDEX { get; set; }

        [JsonProperty("ROUTINGNO")]
        public int? ROUTINGNO { get; set; }

        [JsonProperty("CORRCODE")]
        public string? CORRCODE { get; set; }

        [JsonProperty("BLANKWIDTH")]
        public double? BLANKWIDTH { get; set; }

        [JsonProperty("BLANKLENGTH")]
        public double? BLANKLENGTH { get; set; }

        [JsonProperty("MAXOVERPERCENT")]
        public int? MAXOVERPERCENT { get; set; }

        [JsonProperty("STDOVERPERCENT")]
        public int? STDOVERPERCENT { get; set; }

        [JsonProperty("UNDERPERCENT")]
        public int? UNDERPERCENT { get; set; }

        [JsonProperty("MINRUN")]
        public double? MINRUN { get; set; }

        [JsonProperty("PERUNIT")]
        public int? PERUNIT { get; set; }

        [JsonProperty("MINOUT")]
        public int? MINOUT { get; set; }

        [JsonProperty("MAXOUT")]
        public int? MAXOUT { get; set; }

        [JsonProperty("SPLITCODE")]
        public int? SPLITCODE { get; set; }

        [JsonProperty("KNIFE")]
        public int? KNIFE { get; set; }

        [JsonProperty("NOEDGE")]
        public int? NOEDGE { get; set; }

        [JsonProperty("CLOSESCORE")]
        public int? CLOSESCORE { get; set; }

        [JsonProperty("ROTATE")]
        public int? ROTATE { get; set; }

        [JsonProperty("CORRSPEED")]
        public double? CORRSPEED { get; set; }

        [JsonProperty("MINSIDETRIM")]
        public double? MINSIDETRIM { get; set; }

        [JsonProperty("MAXSIDETRIM")]
        public double? MAXSIDETRIM { get; set; }

        [JsonProperty("MINLINEAL")]
        public double? MINLINEAL { get; set; }

        [JsonProperty("MAXSETUPS")]
        public int? MAXSETUPS { get; set; }

        [JsonProperty("WIDTHASSIGN")]
        public double? WIDTHASSIGN { get; set; }

        [JsonProperty("BLOCKCORR")]
        public int? BLOCKCORR { get; set; }

        [JsonProperty("COMBINE")]
        public int? COMBINE { get; set; }

        [JsonProperty("FANFOLD")]
        public int? FANFOLD { get; set; }

        [JsonProperty("MILLASSIGN")]
        public string? MILLASSIGN { get; set; }

        [JsonProperty("UPGRADES")]
        public int? UPGRADES { get; set; }

        [JsonProperty("SHYABLE")]
        public int? SHYABLE { get; set; }

        [JsonProperty("MAXSHY")]
        public int? MAXSHY { get; set; }

        [JsonProperty("STACKSPERPALLET")]
        public int? STACKSPERPALLET { get; set; }

        [JsonProperty("STACKHEIGHT")]
        public double? STACKHEIGHT { get; set; }

        [JsonProperty("ROTATECODE")]
        public string? ROTATECODE { get; set; }

        [JsonProperty("INVERTFLAG")]
        public string? INVERTFLAG { get; set; }

        [JsonProperty("CONVEYORINFO")]
        public string? CONVEYORINFO { get; set; }

        [JsonProperty("FANFOLD_PERFORATION_LENGTH")]
        public double? FANFOLD_PERFORATION_LENGTH { get; set; }

        [JsonProperty("MARKCUTMODE")]
        public int? MARKCUTMODE { get; set; }

        [JsonProperty("PATTERNCODE")]
        public string? PATTERNCODE { get; set; }

        [JsonProperty("MARKCUTMARKTYPE")]
        public int? MARKCUTMARKTYPE { get; set; }

        [JsonProperty("MARKCUTOFFSET")]
        public int? MARKCUTOFFSET { get; set; }

        [JsonProperty("CORRCOLOR1")]
        public string? CORRCOLOR1 { get; set; }

        [JsonProperty("CORRPRINTDIEID1")]
        public string? CORRPRINTDIEID1 { get; set; }

        [JsonProperty("SCOREGAPVALUE")]
        public int? SCOREGAPVALUE { get; set; }

        [JsonProperty("CORRUGATORINSTRUCTIONS")]
        public string? CORRUGATORINSTRUCTIONS { get; set; }

        [JsonProperty("TARGETRUNSPEED")]
        public int? TARGETRUNSPEED { get; set; }

        [JsonProperty("BESTRUNSPEED")]
        public int? BESTRUNSPEED { get; set; }

        [JsonProperty("AVERAGERUNSPEED")]
        public int? AVERAGERUNSPEED { get; set; }

        [JsonProperty("CORRCOLOR2")]
        public string? CORRCOLOR2 { get; set; }

        [JsonProperty("CORRPRINTDIE2")]
        public string? CORRPRINTDIE2 { get; set; }

        [JsonProperty("STEPNO")]
        public int? STEPNO { get; set; }

        [JsonProperty("ALTSTACKRESTRICTED")]
        public string? ALTSTACKRESTRICTED { get; set; }

        [JsonProperty("ALTSTACKPERPALLET")]
        public int? ALTSTACKPERPALLET { get; set; }

        [JsonProperty("Scores")]
        public List<OperScoreInfoDto>? Scores { get; set; }

        [JsonProperty("TearTapes")]
        public List<OperTearTapeInfoDto>? TearTapes { get; set; }

        [JsonProperty("AddonCodes")]
        public List<OperProcessInfoDto>? AddonCodes { get; set; }
    }
}
