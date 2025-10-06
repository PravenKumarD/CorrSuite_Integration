using Newtonsoft.Json;

public class ScheduleKnifeDto
{
    [JsonProperty("KNIFE")]
    public string? KNIFE { get; set; }
    [JsonProperty("ORDERID")]
    public string? ORDERID { get; set; }
    [JsonProperty("PARTID")]
    public string? PARTID { get; set; }
    [JsonProperty("OPERATIONNO")]
    public int? OPERATIONNO { get; set; }
    [JsonProperty("BLANKWIDTH")]
    public double? BLANKWIDTH { get; set; }
    [JsonProperty("BLANKLENGTH")]
    public double? BLANKLENGTH { get; set; }
    [JsonProperty("PLANNEDQTY")]
    public int? PLANNEDQTY { get; set; }
    [JsonProperty("PLANNEDTOTAL")]
    public int? PLANNEDTOTAL { get; set; }
    [JsonProperty("NUMBERACROSS")]
    public int? NUMBERACROSS { get; set; }
    [JsonProperty("COMPLETEFLAG")]
    public string? COMPLETEFLAG { get; set; }
    [JsonProperty("OPSTEPNO")]
    public int? OPSTEPNO { get; set; }
    [JsonProperty("NEXTWORKCENTERID")]
    public string? NEXTWORKCENTERID { get; set; }
    [JsonProperty("NEXTWORKCENTERDESC")]
    public string? NEXTWORKCENTERDESC { get; set; }
    [JsonProperty("PLANNEDUNITQTY")]
    public int? PLANNEDUNITQTY { get; set; }
    [JsonProperty("PLANNEDUNITTOTAL")]
    public int? PLANNEDUNITTOTAL { get; set; }
    [JsonProperty("ORDERINSTR")]
    public string? ORDERINSTR { get; set; }
}