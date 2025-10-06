using System.Text.Json.Serialization;

namespace app.config.models;

public class AutomatorRule
{
    [JsonPropertyName("rule")]
    public RuleDraftRule? Rule { get; set; }
    [JsonPropertyName("dests")]
    public List<RuleDraftDest>? Dests { get; set; }
    [JsonPropertyName("draft")]
    public bool Draft { get; set; }
    [JsonPropertyName("active")]
    public bool Active { get; set; }
}

public class RuleDraftRule
{
    [JsonPropertyName("rulename")]
    public string? Rulename { get; set; }
}

public class RuleDraftDest
{
    [JsonPropertyName("destid")]
    public string? Destid { get; set; }
    [JsonPropertyName("reportprompts")]
    public List<object>? Reportprompts { get; set; }
    [JsonPropertyName("sequence")]
    public int Sequence { get; set; }
}
