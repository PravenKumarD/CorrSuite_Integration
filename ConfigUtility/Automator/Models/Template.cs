namespace app.config.models;

public class Template
{
    public string? role1 { get; set; }
    public bool? internalFlag { get; set; } // 'internal' is a reserved word in C#
    public string? updatedby { get; set; }
    public string? temid { get; set; }
    public string? selcolor { get; set; }
    public string? importedtemid { get; set; }
    public string? role2 { get; set; }
    public string? description { get; set; }
    public bool? overriderule { get; set; }
    public string? evtcls { get; set; }
    public string? createdstr { get; set; }
    public long? updatedon { get; set; }
    public long? createdon { get; set; }
    public string? filter { get; set; }
    public string? component { get; set; }
    public int? onlinejob { get; set; }
    public string? updatedstr { get; set; }
    public bool? draft { get; set; }
    public int? remcount { get; set; }
    public string? name { get; set; }
    public bool? isscript { get; set; }
    public string? selicon { get; set; }
    public int? twindow { get; set; }
    public int? usecount { get; set; }

    public List<RuleCondition>? rules { get; set; }
    public List<TemplateField>? fields { get; set; }
}

public class RuleCondition
{
    public string? field { get; set; }
    public string? @operator { get; set; }
    public string? value { get; set; }
    public string? condition { get; set; }
}

public class TemplateField
{
    public string? help { get; set; }
    public string? datatype { get; set; }
    public string? name { get; set; }
    public string? label { get; set; }
}

// Usage example:
// var templates = JsonSerializer.Deserialize<List<Template>>(jsonString);