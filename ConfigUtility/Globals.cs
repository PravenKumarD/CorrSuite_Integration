using System.Net;
using app.config.models;

namespace app.config;

public class Globals
{
    public static string AutomatorUrl { get; set; } = string.Empty;
    public static string SessionId { get; set; } = string.Empty;

    public static List<Template> AllTemplates { get; set; } = new List<Template>();
    public static List<Snippet> AllSnippets { get; set; } = new List<Snippet>();
    public static List<Rule> AllRules { get; set; } = new List<Rule>();
    public static Dictionary<string, RuleDetail> RuleDetails { get; set; } = new Dictionary<string, RuleDetail>();
    public static List<JobDestination> AllDestinations { get; set; } = new List<JobDestination>();

    public static List<TemplateConfig> AllTemplateConfigs { get; set; } = new List<TemplateConfig>();

    // URLS
    public static readonly string AutomatorLoginUrl = "/workbench/htcserver.ashx?interface=com.efi.wb.Proxy.SSOUser&process=Authenticate";
    public static readonly string AutomatorGetSessionId = "/automator/autologin?locale=en&page=myrules.html&token=";
    public static readonly string AutomatorGetAllTemplates = "/automator/getalltemplates";
    public static readonly string AutomatorGetAllSnippets = "/automator/getallSnippets";
    public static readonly string AutomatorCreateSnippet = "/automator/createSnippet";
    public static readonly string AutomatorGetRules = "/automator/getmyjobs";
    public static readonly string AutomatorGetRuleDetails = "/automator/retrieverule?jobid=";
    public static readonly string AutomatorSaveRule = "/automator/createrule?temid=";
    public static readonly string AutomatorGetDestinations = "/automator/getactions";
    public static readonly string AutomatorCreateTemplate = "/automator/createtemplate";
    public static readonly string AutomatorCreateRule = "/automator/createrule?temid=";
}