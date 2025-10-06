using Newtonsoft.Json;
namespace corr.integration.domain;

public partial class BoardGradeDto : OrderHeaderDto
{

    [JsonProperty("GRADEID")]
    public string? GRADEID { get; set; }

    [JsonProperty("WEIGHT")]
    public float? WEIGHT { get; set; }

    [JsonProperty("COST")]
    public float? COST { get; set; }

    [JsonProperty("TEST")]
    public string? TEST { get; set; }

    [JsonProperty("BOARDCALIPER")]
    public float? BOARDCALIPER { get; set; }

    [JsonProperty("FLUTE")]
    public string? FLUTE { get; set; }

    [JsonProperty("COLOR")]
    public string? COLOR { get; set; }

    [JsonProperty("ADHESIVE")]
    public string? ADHESIVE { get; set; }

    [JsonProperty("PROCESSCODE1")]
    public string? PROCESSCODE1 { get; set; }

    [JsonProperty("PROCESSCODE2")]
    public string? PROCESSCODE2 { get; set; }

    [JsonProperty("PROCESSCODE3")]
    public string? PROCESSCODE3 { get; set; }

    [JsonProperty("PROCESSCODE4")]
    public string? PROCESSCODE4 { get; set; }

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

    [JsonProperty("LINER1_2")]
    public string? LINER1_2 { get; set; }

    [JsonProperty("MEDIUM1_2")]
    public string? MEDIUM1_2 { get; set; }

    [JsonProperty("LINER2_2")]
    public string? LINER2_2 { get; set; }

    [JsonProperty("MEDIUM2_2")]
    public string? MEDIUM2_2 { get; set; }

    [JsonProperty("LINER3_2")]
    public string? LINER3_2 { get; set; }

    [JsonProperty("MEDIUM3_2")]
    public string? MEDIUM3_2 { get; set; }

    [JsonProperty("LINER4_2")]
    public string? LINER4_2 { get; set; }

    [JsonProperty("CERTIFICATIONCODES")]
    public string? CERTIFICATIONCODES { get; set; }

    [JsonProperty("PREPRINTCODE")]
    public string? PREPRINTCODE { get; set; }

    [JsonProperty("PARENTGRADEID")]
    public string? PARENTGRADEID { get; set; }

    [JsonProperty("ECTVALUE")]
    public float? ECTVALUE { get; set; }
}