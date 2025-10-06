namespace app.config.models;

public class RuleDetail
{
    public List<Dest>? dests { get; set; }
    public RuleData? rule { get; set; }
}

public class Dest
{
    public string? destid { get; set; }
    public string? color { get; set; }
    public string? name { get; set; }
    public string? icon { get; set; }
    public string? description { get; set; }
    public List<ConfigField>? configfields { get; set; }
    public string? destclass { get; set; } // "dest" in JSON, renamed to avoid C# keyword conflict
}

public class ConfigField
{
    public string? valuefield { get; set; }
    public string? temid { get; set; }
    public string? textfield { get; set; }
    public string? restcallname { get; set; }
    public string? label { get; set; }
    public string? help { get; set; }
    public string? mailfromoverride { get; set; }
    public string? datatype { get; set; }
    public string? fldid { get; set; }
    public string? name { get; set; }
    public string? id { get; set; }
    public string? value { get; set; }
    public int? seq { get; set; }
    public string? mailto { get; set; }
    public string? mailcc { get; set; }
    public string? mailbcc { get; set; }
    public string? mailsubject { get; set; }
    public string? mailbody { get; set; }
}

public class RuleData
{
    public string? owner { get; set; }
    public string? temid { get; set; }
    public string? selcolor { get; set; }
    public string? evtcls { get; set; }
    public bool? active { get; set; }
    public string? rulename { get; set; }
    public long? updatedon { get; set; }
    public string? ownerid { get; set; }
    public long? createdon { get; set; }
    public string? filter { get; set; }
    public string? jobid { get; set; }
    public int? onlinejob { get; set; }
    public bool? draft { get; set; }
    public int? twindow { get; set; }
    public string? selicon { get; set; }
    public List<Field>? fields { get; set; }
}

public class Field
{
    public string? help { get; set; }
    public string? valuefield { get; set; }
    public string? datatype { get; set; }
    public string? temid { get; set; }
    public string? fldid { get; set; }
    public string? name { get; set; }
    public string? textfield { get; set; }
    public string? restcallname { get; set; }
    public string? rulename { get; set; }
    public string? label { get; set; }
    public string? value { get; set; }
    public int? seq { get; set; }
}
