namespace app.config.models;

public class SaveRuleModel
{
    public string jobid { get; set; } = string.Empty;
    public bool draft { get; set; } = true;
    public bool active { get; set; } = true;
    public _Rule rule { get; set; }
    public List<_Dest> dests { get; set; } = new List<_Dest>();
}

public class _Rule
{
    public string rulename { get; set; } = string.Empty;
}

public class _Dest
{
    public string destid { get; set; } = string.Empty;
    public string[] reportprompts { get; set; } = Array.Empty<string>();
    public int sequence { get; set; } = 1;
}