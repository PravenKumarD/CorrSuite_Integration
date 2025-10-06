
using Newtonsoft.Json;
namespace corr.integration.domain;

public class PaperGradeInfoDto : OrderHeaderDto
{
    [JsonProperty("PAPERGRADEID")]
    public string? PAPERGRADEID { get; set; }

    [JsonProperty("PAPERDESCRIPTION")]
    public string? PAPERDESCRIPTION { get; set; }

    [JsonProperty("CALIPER")]
    public double? CALIPER { get; set; }

    [JsonProperty("WEIGHTPERAREA")]
    public double? WEIGHTPERAREA { get; set; }

    [JsonProperty("AVGLINEALPERROLL")]
    public double? AVGLINEALPERROLL { get; set; }

    [JsonProperty("STDCOSTPERAREA")]
    public double? STDCOSTPERAREA { get; set; }

    [JsonProperty("MAXRUNSPEED")]
    public double? MAXRUNSPEED { get; set; }

    [JsonProperty("COLOR")]
    public string? COLOR { get; set; }

    [JsonProperty("PAPERTYPE")]
    public int? PAPERTYPE { get; set; }

    [JsonProperty("CERTIFICATIONCODES")]
    public string? CERTIFICATIONCODES { get; set; }
}