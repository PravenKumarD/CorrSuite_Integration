using System.Net.Http.Json;
using System.Text.Json;
using app.config.models;

namespace app.config.automator;

public class AutomatorUtility
{
    private static readonly string ROOT_DIR = ".";
    private readonly HttpClient client;
    public AutomatorUtility()
    {
        client = new HttpClient();
        client.BaseAddress = new Uri(Globals.AutomatorUrl);
    }

    public LoginResponse? AutomatorLogin(string username, string password)
    {
        string payload = $"{{\"FedLoginId\":\"{username}\",\"Password\":\"{password}\"}}";
        var response = client.PostAsync($"{Globals.AutomatorLoginUrl}", new StringContent(
            payload,
            System.Text.Encoding.UTF8,
            "application/json")).GetAwaiter().GetResult();
        Console.WriteLine($"Login Response: {response.StatusCode}");
        response.EnsureSuccessStatusCode();

        Console.WriteLine("Login successful.");
        string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (string.IsNullOrEmpty(jsonResp))
        {
            Console.WriteLine("Login response is empty.");
            return null;
        }
        LoginResponse? loginResponse = JsonSerializer.Deserialize<LoginResponse>(jsonResp);
        if (loginResponse == null || string.IsNullOrEmpty(loginResponse.Ssotoken))
        {
            Console.WriteLine("Login failed. Please check your credentials.");
            return null;
        }
        string sessionId = GetSsoToken(loginResponse.Ssotoken);
        if (string.IsNullOrEmpty(sessionId))
        {
            Console.WriteLine("Failed to retrieve session ID.");
            return null;
        }
        return loginResponse;
    }

    public string GetSsoToken(string ssoToken)
    {
        var response = client.GetAsync($"{Globals.AutomatorGetSessionId}{ssoToken}").GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
        string sessionId = string.Empty;
        response.Headers.GetValues("Set-Cookie").ToList().ForEach(cookie =>
        {
            Console.WriteLine($"Cookie: {cookie}");
            if (cookie.StartsWith("JSESSIONID="))
            {
                sessionId = cookie.Split(';')[0].Replace("JSESSIONID=", "");
            }
        });
        Console.WriteLine($"Session ID: {sessionId}");
        Globals.SessionId = sessionId;
        return sessionId;
    }

    public void GetAllTemplates()
    {
        // Add A cookie header with the session ID
        if (!string.IsNullOrEmpty(Globals.SessionId))
        {
            client.DefaultRequestHeaders.Add("Cookie", $"JSESSIONID={Globals.SessionId}");
        }
        else
        {
            Console.WriteLine("Session ID is not set. Please login first.");
            return;
        }

        var response = client.GetAsync($"{Globals.AutomatorGetAllTemplates}").GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
        string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (string.IsNullOrEmpty(jsonResp))
        {
            Console.WriteLine("No templates found.");
            return;
        }
        Console.WriteLine("Templates retrieved successfully.");
        List<Template>? templates = JsonSerializer.Deserialize<List<Template>>(jsonResp);
        Globals.AllTemplates = templates ?? new List<Template>();
        Console.WriteLine($"Total Templates: {Globals.AllTemplates.Count}");
    }

    public void GetAllSnippets()
    {
        // Add A cookie header with the session ID
        if (!string.IsNullOrEmpty(Globals.SessionId))
        {
            client.DefaultRequestHeaders.Add("Cookie", $"JSESSIONID={Globals.SessionId}");
        }
        else
        {
            Console.WriteLine("Session ID is not set. Please login first.");
            return;
        }

        var response = client.GetAsync($"{Globals.AutomatorGetAllSnippets}").GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
        string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (string.IsNullOrEmpty(jsonResp))
        {
            Console.WriteLine("No snippets found.");
            return;
        }
        Console.WriteLine("Snippets retrieved successfully.");
        List<Snippet>? snippets = JsonSerializer.Deserialize<List<Snippet>>(jsonResp);
        Globals.AllSnippets = snippets ?? new List<Snippet>();
        Console.WriteLine($"Total Snippets: {Globals.AllSnippets.Count}");
    }

    public void GetAllRules()
    {
        if (!string.IsNullOrEmpty(Globals.SessionId))
        {
            client.DefaultRequestHeaders.Add("Cookie", $"JSESSIONID={Globals.SessionId}");
        }
        else
        {
            Console.WriteLine("Session ID is not set. Please login first.");
            return;
        }

        var response = client.GetAsync($"{Globals.AutomatorGetRules}").GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
        string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (string.IsNullOrEmpty(jsonResp))
        {
            Console.WriteLine("No Rules found.");
            return;
        }
        Console.WriteLine("Rules retrieved successfully.");
        List<Rule>? rules = JsonSerializer.Deserialize<List<Rule>>(jsonResp);
        Globals.AllRules = rules ?? new List<Rule>();
        Console.WriteLine($"Total Rules: {Globals.AllRules.Count}");
        GetRuleDetails(Globals.AllRules);
    }

    private void GetRuleDetails(List<Rule> rules)
    {
        Dictionary<string, RuleDetail> ruleDetailsDict = new Dictionary<string, RuleDetail>();
        for (var i = 0; i < rules.Count; i++)
        {
            Rule rule = rules[i];
            var response = client.GetAsync($"{Globals.AutomatorGetRuleDetails}" + rule.jobid).GetAwaiter().GetResult();
            response.EnsureSuccessStatusCode();
            string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            if (string.IsNullOrEmpty(jsonResp))
            {
                Console.WriteLine($"No details found for rule: {rule.jobid}");
                continue;
            }
            RuleDetail? ruleDetail = JsonSerializer.Deserialize<RuleDetail>(jsonResp);
            Console.WriteLine($"Rule: {rule.jobid} - Owner: {ruleDetail?.rule?.owner} - Template ID: {ruleDetail?.rule?.temid}");
            if (ruleDetail?.rule?.temid != null)
            {
                ruleDetailsDict[ruleDetail.rule.temid] = ruleDetail;
            }
        }
        Globals.RuleDetails = ruleDetailsDict;
        Console.WriteLine($"Total Rule Details: {Globals.RuleDetails.Count}");
    }

    public void CreateSnippets(bool dryRun = true)
    {
        // List all directories from the Snippets folder
        string snippetsFolder = Path.Combine($"{ROOT_DIR}", "Automator/Snippets");
        if (!Directory.Exists(snippetsFolder))
        {
            Console.WriteLine("Snippets folder does not exist.");
            return;
        }
        var files = Directory.GetFiles(snippetsFolder, "*.*", SearchOption.TopDirectoryOnly);
        if (files.Length == 0)
        {
            Console.WriteLine("No snippets found in the folder.");
            return;
        }
        Console.WriteLine($"Found {files.Length} snippets in the folder.");
        List<Snippet> newSnippets = new List<Snippet>();


        for (var i = 0; i < files.Length; i++)
        {
            string file = files[i];
            Console.WriteLine($"Processing file: {file}");
            string fileName = Path.GetFileName(file);
            Snippet? existing = Globals.AllSnippets.Where(s => s.name == fileName).FirstOrDefault();
            if (existing != null)
            {
                Console.WriteLine($"Snippet {fileName} already exists. Skipping.");
                existing.filter = File.ReadAllText(file);
                existing.description = fileName;
                newSnippets.Add(existing);
            }
            else
            {
                Snippet newSnippet = new Snippet
                {
                    name = fileName,
                    filter = File.ReadAllText(file),
                    description = fileName,
                    internalFlag = false,
                    updatedby = "admin",
                    selcolor = "#f47c03",
                    importedtemid = "",
                    overriderule = true,
                    evtcls = "Unknown",
                    // Get Unix epoch time in milliseconds
                    createdon = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    updatedon = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    component = "na",
                    onlinejob = 0,
                    draft = false,
                    isscript = true,
                    selicon = "dot-code-icon",
                    twindow = 0,
                    id = ""
                };
                newSnippets.Add(newSnippet);
            }
        }

        for (var i = 0; i < newSnippets.Count; i++)
        {
            Snippet snippet = newSnippets[i];
            Console.WriteLine($"Snippet {i + 1}/{newSnippets.Count}: {snippet.name}");
            if (dryRun)
            {
                if (string.IsNullOrEmpty(snippet.id))
                {
                    Console.WriteLine($"Dry run enabled. Snippet {snippet.name} would be created with filter: {snippet.name}");
                }
                else
                {
                    Console.WriteLine($"Dry run enabled. Snippet {snippet.name} would be updated with filter: {snippet.name}");
                }
            }
        }
        for (var i = 0; i < newSnippets.Count; i++)
        {
            CreateSnippet(newSnippets[i]);
        }
    }

    public void CreateTemplates(bool dryRun = true)
    {
        string templatesFolder = Path.Combine($"{ROOT_DIR}", "Automator/Templates");
        if (!Directory.Exists(templatesFolder))
        {
            Console.WriteLine("Snippets folder does not exist.");
            return;
        }
        var files = Directory.GetFiles(templatesFolder, "*.*", SearchOption.TopDirectoryOnly);
        if (files.Length == 0)
        {
            Console.WriteLine("No snippets found in the folder.");
            return;
        }
        Console.WriteLine($"Found {files.Length} snippets in the folder.");
        List<Template> newTemplates = new List<Template>();
        for (var i = 0; i < files.Length; i++)
        {
            string file = files[i];
            Console.WriteLine($"Processing file: {file}");
            string fileName = Path.GetFileName(file);
            Template? existing = Globals.AllTemplates.Where(s => s.name == fileName).FirstOrDefault();
            if (existing != null)
            {
                Console.WriteLine($"Snippet {fileName} already exists. Skipping.");
                existing.filter = "## SCRIPT\n\n" + File.ReadAllText(file);
                existing.description = fileName;
                newTemplates.Add(existing);
            }
            else
            {
                Template newSnippet = new Template
                {
                    name = fileName,
                    filter = "## SCRIPT\n\n" + File.ReadAllText(file),
                    description = ".",
                    internalFlag = false,
                    updatedby = "admin",
                    selcolor = "#f47c03",
                    importedtemid = "",
                    overriderule = true,
                    evtcls = "Unknown",
                    // Get Unix epoch time in milliseconds
                    createdon = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    updatedon = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    component = "na",
                    onlinejob = 0,
                    draft = false,
                    isscript = true,
                    selicon = "dot-code-icon",
                    twindow = 0,
                    fields = new List<TemplateField>()
                    {
                        new TemplateField
                        {
                            help = "",
                            datatype = "text",
                            name = "rulename",
                            label = "Enter Rule Name",
                        }
                    },
                    rules = new List<RuleCondition>()
                    {
                        new RuleCondition
                        {
                            field = "",
                            @operator = "==",
                            value = "",
                            condition = "",
                        }
                    },
                };
                newTemplates.Add(newSnippet);
            }
        }
        for (var i = 0; i < newTemplates.Count; i++)
        {
            CreateTemplateAndRule(newTemplates[i]);
        }
    }

    public RuleConfig? GetRuleConfig()
    {
        string file = Path.Combine($"{ROOT_DIR}", "Automator/AutomatorRuleAndTemplates.json");
        if (!File.Exists(file))
        {
            Console.WriteLine("Rule configuration file does not exist.");
            return null;
        }
        string jsonContent = File.ReadAllText(file);
        if (string.IsNullOrEmpty(jsonContent))
        {
            Console.WriteLine("Rule configuration file is empty.");
            return null;
        }
        RuleConfig? ruleConfig = JsonSerializer.Deserialize<RuleConfig>(jsonContent);
        if (ruleConfig == null)
        {
            Console.WriteLine("No rule configurations found.");
            return null;
        }
        Globals.AllTemplateConfigs = ruleConfig.templates ?? new List<TemplateConfig>();
        return ruleConfig;
    }

    public void GetRuleAction()
    {
        if (!string.IsNullOrEmpty(Globals.SessionId))
        {
            client.DefaultRequestHeaders.Add("Cookie", $"JSESSIONID={Globals.SessionId}");
        }
        else
        {
            Console.WriteLine("Session ID is not set. Please login first.");
            return;
        }

        var response = client.GetAsync($"{Globals.AutomatorGetDestinations}").GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
        string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (string.IsNullOrEmpty(jsonResp))
        {
            Console.WriteLine("No Destinations found.");
            return;
        }
        List<JobDestination> jobDestinations = JsonSerializer.Deserialize<List<JobDestination>>(jsonResp) ?? new List<JobDestination>();
        Globals.AllDestinations = jobDestinations;
        Console.WriteLine($"Total Destinations: {Globals.AllDestinations.Count}");
    }

    /**
     * Create a new snippet in the Automator.
     * @param snippet Snippet object to be created.
     */
    private void CreateSnippet(Snippet snippet)
    {
        var snippetTemplate = new SnippetTemplate
        {
            template = snippet
        };
        if (!string.IsNullOrEmpty(Globals.SessionId))
        {
            client.DefaultRequestHeaders.Add("Cookie", $"JSESSIONID={Globals.SessionId}");
        }
        else
        {
            Console.WriteLine("Session ID is not set. Please login first.");
            return;
        }
        var response = client.PostAsync($"{Globals.AutomatorCreateSnippet}",
            new StringContent(JsonSerializer.Serialize(snippetTemplate),
            System.Text.Encoding.UTF8, "application/json")).GetAwaiter().GetResult();
        // response.EnsureSuccessStatusCode();
        string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        Console.WriteLine($"Create Snippet Response: {jsonResp}");
        Console.WriteLine($"Created new snippet: {snippet.name}");
    }

    private void CreateTemplateAndRule(Template template)
    {
        TemplateConfig? _tc = Globals.AllTemplateConfigs.Where(c => c.name == template.name).FirstOrDefault();
        if (_tc != null)
        {
            template.evtcls = _tc.evtcls;
        }
        else
        {
            Console.WriteLine($"No template configuration found for {template.name}. Skipping the template.");
            return;
        }

        var templateTemplate = new TemplateTemplate
        {
            template = template
        };
        if (!string.IsNullOrEmpty(Globals.SessionId))
        {
            client.DefaultRequestHeaders.Add("Cookie", $"JSESSIONID={Globals.SessionId}");
        }
        else
        {
            Console.WriteLine("Session ID is not set. Please login first.");
            return;
        }
        var response = client.PostAsync($"{Globals.AutomatorCreateTemplate}",
            new StringContent(JsonSerializer.Serialize(templateTemplate),
            System.Text.Encoding.UTF8, "application/json")).GetAwaiter().GetResult();
        // response.EnsureSuccessStatusCode();
        string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        Console.WriteLine($"Created new template: {template.name}");

        // Refresh The templates list
        GetAllTemplates();
        Template? createdTemplate = Globals.AllTemplates.Where(t => t.name == template.name).FirstOrDefault();
        if (createdTemplate == null)
        {
            Console.WriteLine($"[ERROR ***] Template {template.name} not found after creation.");
            return;
        }
        if (!Globals.RuleDetails.ContainsKey(createdTemplate.temid))
        {
            createRule(createdTemplate, null);
            Console.WriteLine($"Created rule for template: {template.name}");
        }
        else
        {
            Console.WriteLine($"Rule already exists for template: {template.name}");
            RuleDetail? detail = Globals.RuleDetails[createdTemplate.temid];
            if (detail != null)
            {
                createRule(createdTemplate, detail.rule?.jobid);
            }
        }
    }

    private void createRule(Template template, string? jobid)
    {
        JobDestination? _logDest = Globals.AllDestinations.Where(d => d.dest == "com.efi.eflow.automator.action.LogAction").FirstOrDefault();
        SaveRuleModel _rule = new SaveRuleModel
        {
            jobid = jobid,
            draft = true,
            active = true,
            rule = new _Rule
            {
                rulename = "[REALTIME][MUTABLE] " + template.name,
            },
            dests = new List<_Dest>
            {
                new _Dest
                {
                    destid = _logDest.destid,
                }
            }
        };
        if (!string.IsNullOrEmpty(Globals.SessionId))
        {
            client.DefaultRequestHeaders.Add("Cookie", $"JSESSIONID={Globals.SessionId}");
        }
        var response = client.PostAsync($"{Globals.AutomatorCreateRule}" + template.temid,
            new StringContent(JsonSerializer.Serialize(_rule),
            System.Text.Encoding.UTF8, "application/json")).GetAwaiter().GetResult();
        // response.EnsureSuccessStatusCode();
        string jsonResp = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        Console.WriteLine($"Create Rule Response: {jsonResp}");
    }
}