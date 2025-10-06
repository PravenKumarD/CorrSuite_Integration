
using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class ConvProdDto
    {
        [JsonProperty("SETUPSTARTDATE")]
        public string? SETUPSTARTDATE { get; set; }

        [JsonProperty("SETUPSTARTTIME")]
        public string? SETUPSTARTTIME { get; set; }

        [JsonProperty("SETUPENDDATE")]
        public string? SETUPENDDATE { get; set; }

        [JsonProperty("SETUPENDTIME")]
        public string? SETUPENDTIME { get; set; }

        [JsonProperty("RUNSTARTDATE")]
        public string? RUNSTARTDATE { get; set; }

        [JsonProperty("RUNSTARTTIME")]
        public string? RUNSTARTTIME { get; set; }

        [JsonProperty("RUNENDDATE")]
        public string? RUNENDDATE { get; set; }

        [JsonProperty("RUNENDTIME")]
        public string? RUNENDTIME { get; set; }

        [JsonProperty("SETUPTOTAL")]
        public int? SETUPTOTAL { get; set; }

        [JsonProperty("RUNTOTAL")]
        public int? RUNTOTAL { get; set; }

        [JsonProperty("GOODQUANTITY")]
        public int? GOODQUANTITY { get; set; }

        [JsonProperty("SHIFTID")]
        public string? SHIFTID { get; set; }

        [JsonProperty("TEAMID")]
        public string? TEAMID { get; set; }

        [JsonProperty("TEAMSIZE")]
        public int? TEAMSIZE { get; set; }

        [JsonProperty("INPUTSHEETWIDTH")]
        public double? INPUTSHEETWIDTH { get; set; }

        [JsonProperty("INPUTSHEETLENGTH")]
        public double? INPUTSHEETLENGTH { get; set; }

        [JsonProperty("NUMBEROUT")]
        public int? NUMBEROUT { get; set; }

        [JsonProperty("NUMBERIN")]
        public int? NUMBERIN { get; set; }

        [JsonProperty("COMPLETEINDICATOR")]
        public string? COMPLETEINDICATOR { get; set; }

        [JsonProperty("OPERATIONLINK")]
        public int? OPERATIONLINK { get; set; }

        [JsonProperty("ORIGWORKCENTERID")]
        public string? ORIGWORKCENTERID { get; set; }

        [JsonProperty("SCHEDWORKCENTERID")]
        public string? SCHEDWORKCENTERID { get; set; }

        [JsonProperty("PRODUCTIONDATE")]
        public string? PRODUCTIONDATE { get; set; }

        [JsonProperty("REVIEWEDFLAG")]
        public int? REVIEWEDFLAG { get; set; }

        [JsonProperty("SCHEDWORKCENTER")]
        public string? SCHEDWORKCENTER { get; set; }

        [JsonProperty("STEPNO")]
        public double? STEPNO { get; set; }

        [JsonProperty("DIRECTMACHINEHOURS")]
        public int? DIRECTMACHINEHOURS { get; set; }

        [JsonProperty("DIRECTLABORHOURS")]
        public int? DIRECTLABORHOURS { get; set; }

        [JsonProperty("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonProperty("SETUPPERCENT")]
        public int? SETUPPERCENT { get; set; }

        [JsonProperty("GOODITEMS")]
        public int? GOODITEMS { get; set; }

        [JsonProperty("GOODQUANTITYBEFOREREVIEW")]
        public int? GOODQUANTITYBEFOREREVIEW { get; set; }

        [JsonProperty("SHIFTSTARTDATETIME")]
        public string? SHIFTSTARTDATETIME { get; set; }

        [JsonProperty("SHIFTENDDATETIME")]
        public string? SHIFTENDDATETIME { get; set; }
    }
}