namespace app.config.models;
public class RuleAction
{
    public string? jobdestid { get; set; }
    public string? destid { get; set; }
    public string? name { get; set; }
    public string? color { get; set; }
    public string? icon { get; set; }
    public string? description { get; set; }
    public string? destClass { get; set; }
}

public class Rule
{
    public string? jobid { get; set; }
    public string? jobname { get; set; }
    public string? description { get; set; }
    public string? destName { get; set; }
    public string? lastRun { get; set; }
    public int? totalRun { get; set; }
    public string? color { get; set; }
    public string? icon { get; set; }
    public bool? active { get; set; }
    public bool? dirty { get; set; }
    public List<RuleAction>? actions { get; set; }
}