namespace app.config.models;

public class RuleConfig
{
    public string name { get; set; }
    public string description { get; set; }
    public string version { get; set; }
    public List<TemplateConfig> templates { get; set; }

}

public class TemplateConfig
{
    public string name { get; set; }
    public string path { get; set; }
    public string evtcls { get; set; }
}