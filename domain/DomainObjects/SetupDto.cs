using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class SetupDto
    {
        [JsonProperty("SETUPID")]
        public string? SETUPID { get; set; }

        [JsonProperty("SETUPPRODSEGMENTNO")]
        public int? SETUPPRODSEGMENTNO { get; set; }

        [JsonProperty("SEGMENTREASON")]
        public string? SEGMENTREASON { get; set; }

        [JsonProperty("BOARDWIDTH")]
        public double? BOARDWIDTH { get; set; }

        [JsonProperty("GRADEID")]
        public string? GRADEID { get; set; }

        [JsonProperty("ACTUALSTARTDATE")]
        public string? ACTUALSTARTDATE { get; set; }

        [JsonProperty("ACTUALSTARTTIME")]
        public string? ACTUALSTARTTIME { get; set; }

        [JsonProperty("ACTUALENDDATE")]
        public string? ACTUALENDDATE { get; set; }

        [JsonProperty("ACTUALENDTIME")]
        public string? ACTUALENDTIME { get; set; }

        [JsonProperty("LINER1")]
        public string? LINER1 { get; set; }

        [JsonProperty("MEDIUM1")]
        public string? MEDIUM1 { get; set; }

        [JsonProperty("LINER2")]
        public string? LINER2 { get; set; }

        [JsonProperty("MEDIUM2")]
        public string? MEDIUM2 { get; set; }

        [JsonProperty("LINER3")]
        public string? LINER3 { get; set; }

        [JsonProperty("MEDIUM3")]
        public string? MEDIUM3 { get; set; }

        [JsonProperty("LINER4")]
        public string? LINER4 { get; set; }

        [JsonProperty("LINER1WIDTH")]
        public double? LINER1WIDTH { get; set; }

        [JsonProperty("MEDIUM1WIDTH")]
        public double? MEDIUM1WIDTH { get; set; }

        [JsonProperty("LINER2WIDTH")]
        public double? LINER2WIDTH { get; set; }

        [JsonProperty("MEDIUM2WIDTH")]
        public double? MEDIUM2WIDTH { get; set; }

        [JsonProperty("LINER3WIDTH")]
        public double? LINER3WIDTH { get; set; }

        [JsonProperty("MEDIUM3WIDTH")]
        public double? MEDIUM3WIDTH { get; set; }

        [JsonProperty("LINER4WIDTH")]
        public double? LINER4WIDTH { get; set; }

        [JsonProperty("LASTEDITDATE")]
        public string? LASTEDITDATE { get; set; }

        [JsonProperty("LASTEDITTIME")]
        public string? LASTEDITTIME { get; set; }

        [JsonProperty("TOTALLINEAL")]
        public double? TOTALLINEAL { get; set; }

        [JsonProperty("GOODLINEAL")]
        public double? GOODLINEAL { get; set; }

        [JsonProperty("WASTELINEAL")]
        public double? WASTELINEAL { get; set; }

        [JsonProperty("TOTALDURATION")]
        public double? TOTALDURATION { get; set; }

        [JsonProperty("RELATIVERATE")]
        public double? RELATIVERATE { get; set; }

        [JsonProperty("SETUPLINK")]
        public int? SETUPLINK { get; set; }

        [JsonProperty("GRADEBASISWEIGHT")]
        public int? GRADEBASISWEIGHT { get; set; }

        [JsonProperty("PRODUCTIONDATE")]
        public string? PRODUCTIONDATE { get; set; }

        [JsonProperty("SHIFTSTARTDATETIME")]
        public string? SHIFTSTARTDATETIME { get; set; }

        [JsonProperty("SHIFTENDDATETIME")]
        public string? SHIFTENDDATETIME { get; set; }

        [JsonProperty("ACTIVESHIFT")]
        public int? ACTIVESHIFT { get; set; }

        [JsonProperty("SETUPENDDATETIME")]
        public string? SETUPENDDATETIME { get; set; }

        [JsonProperty("SETUPENDTIME")]
        public string? SETUPENDTIME { get; set; }

        [JsonProperty("NOTIFICATIONCODE")]
        public string? NOTIFICATIONCODE { get; set; }

        [JsonProperty("TARGETRUNSPEED")]
        public int? TARGETRUNSPEED { get; set; }

        [JsonProperty("RATEDRUNSPEED")]
        public int? RATEDRUNSPEED { get; set; }

        [JsonProperty("SETUPINSTRUCTIONS")]
        public string? SETUPINSTRUCTIONS { get; set; }

        [JsonProperty("REVIEWEDFLAG")]
        public int? REVIEWEDFLAG { get; set; }

        [JsonProperty("CTISETUPID")]
        public string? CTISETUPID { get; set; }
        
        [JsonProperty("Orders")]
        public List<KnifeDto>? Orders { get; set; }
    }
}