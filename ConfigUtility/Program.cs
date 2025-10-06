using app.config.automator;
using app.config.models;
using corr.app.config;

namespace app.config;

public class Program
{
    // "%ConnString%" "%HttpPort%" "%eFlowAutomator%" "%eFlowUser%" "%eFlowPass%"
    public static void Main(string[] args)
    {

        args = ["automator", "http://localhost:8081/","admin","praven!@#123"];
        if (args.Length < 3)
        {
            Console.WriteLine("Usage: ConfigUtility.exe dbconfig <connstring> <httpport>");
            Console.WriteLine("---------- OR ----------");
            Console.WriteLine("Usage: ConfigUtility.exe automator <automatorurl> <automatoruser> <automatorpassword>");
        }
        string command = args[0].Trim().ToLower();
        if (command == "automator" && args.Length < 4)
        {
            Console.WriteLine("Usage: ConfigUtility.exe automator <automatorurl> <automatoruser> <automatorpassword>");
            Environment.Exit(1);
        }
        if (command == "dbconfig")
        {
            string dbUrl = args[1].Trim();
            string httpPort = args[2].Trim();
            if (string.IsNullOrEmpty(dbUrl)
                || string.IsNullOrEmpty(httpPort))
            {
                Console.WriteLine("Both connection string and HTTP port must be provided.");
                Environment.Exit(1);
            }
            else
            {
                ConfigureDb(dbUrl, httpPort);
            }
            Environment.Exit(0);
        }
        if (command == "automator")
        {
            string automatorUrl = args[1].Trim();
            string userId = args[2].Trim();
            string password = args[3].Trim();
            if (string.IsNullOrEmpty(automatorUrl)
            || string.IsNullOrEmpty(userId)
            || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("All parameters must be provided.");
                Environment.Exit(1);
            }
            else
            {
                ConfigureAutomator(automatorUrl, userId, password);
            }
            Environment.Exit(0);
        }
        Console.WriteLine("Invalid command. Use 'dbconfig' or 'automator'.");
        Environment.Exit(1);
    }

    private static void ConfigureAutomator(string automatorUrl, string userId, string password)
    {
        try
        {
            // string userId = "admin";
            // string password = "Windows-ba";
            // string automatorUrl = "http://pack-vision.epsqa.epssw.net:8081";
            if (automatorUrl.EndsWith("/"))
            {
                automatorUrl = automatorUrl.Substring(0, automatorUrl.Length - 1);
            }
            Globals.AutomatorUrl = automatorUrl;

            AutomatorUtility automatorUtility = new AutomatorUtility();
            LoginResponse? loginResponse = automatorUtility.AutomatorLogin(userId, password);
            if (loginResponse == null)
            {
                Console.WriteLine("[ERROR] Failed to login to Automator. Please check your credentials.");
                Environment.Exit(1);
            }
            else
            {
                Console.WriteLine("Login successful. User ID: " + loginResponse.UserId);
            }
            automatorUtility.GetRuleConfig();
            automatorUtility.GetAllTemplates();
            automatorUtility.GetAllSnippets();
            automatorUtility.CreateSnippets();
            automatorUtility.GetAllRules();
            automatorUtility.GetRuleAction();
            automatorUtility.CreateTemplates();
        }
        catch (Exception ex)
        {
            Console.WriteLine("[ERROR] Failed to configure. Cause: " + ex.ToString());
            Environment.Exit(1);
        }
        Environment.Exit(0);
    }

    private static void ConfigureDb(string dbUrl, string httpPort)
    {
        try
        {
            SqlConfigController configController = new SqlConfigController();
            string result = configController.UpdateDataBase(dbUrl);
            Console.WriteLine("DB Install / Upgrade Status is " + result);
            configController.ConfigureAppSettings(dbUrl, httpPort);
            Console.WriteLine("appsettings.json configured successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine("[ERROR] Failed to configure. Cause: " + ex.ToString());
            Environment.Exit(1);
        }
    }
}