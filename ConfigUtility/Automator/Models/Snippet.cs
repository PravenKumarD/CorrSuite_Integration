namespace app.config.models;

public class Snippet
{
    public string id { get; set; }
    public string? role1 { get; set; }
    public bool? internalFlag { get; set; } // 'internal' is a C# keyword, so use a different property name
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
}

public class SnippetTemplate
{
    public Snippet? template { get; set; }
}

public class TemplateTemplate
{
    public Template? template { get; set; }
}