using System.Data.SqlClient;
using System.Xml.Serialization;
using corr.app.model;


namespace corr.app.config;

public class SqlConfigController
{
    private static readonly string ROOT_DIR = ".";
    private static string CONTEXT = "mssql";
    public SqlConfigController()
    {
    }

    private DatabaseChangeLog GetDbChangeLog()
    {
        var xmlPath = $"{ROOT_DIR}/changelogs/base/changelog.xml";
        var serializer = new XmlSerializer(typeof(DatabaseChangeLog));

        using (var reader = new StreamReader(xmlPath))
        {
            var databaseChangeLog = (DatabaseChangeLog)serializer.Deserialize(reader);
            // Access the deserialized data
            Console.WriteLine($"Number of ChangeSets: {databaseChangeLog.ChangeSets.Count}");
            return databaseChangeLog;
        }
    }

    public string UpdateDataBase(string connectionString)
    {
        DatabaseChangeLog? changeLog = GetDbChangeLog();
        if (changeLog == null)
        {
            Console.WriteLine("Error deserializing changelog.json");
            return "failed";
        }
        using (var conn = new SqlConnection(connectionString))
        {
            conn.Open();
            if (!CheckDbConnection(conn))
            {
                Console.WriteLine("DB connection failed.");
                return "failed";
            }
            Console.WriteLine("DB connection successful.");
            // Check if the table exists
            List<SchemaChangeLog> _list = GetChangeLogsFromDb(conn);
            SqlScriptRunner scriptRunner = new SqlScriptRunner();
            if (_list == null)
            {
                // Read the SQL script from the file
                string script1 = File.ReadAllText($"{ROOT_DIR}/changelogs/base/sql/schema_change_log.sql");
                scriptRunner.RunScript(conn, script1, null);
                _list = new List<SchemaChangeLog>();
            }
            for (int i = 0; i < changeLog.ChangeSets.Count; i++)
            {
                ChangeSet change = changeLog.ChangeSets[i];
                if (change.Context != CONTEXT)
                {
                    Console.WriteLine($"Skipping change with tag {change.Id} as it does not match the context {CONTEXT}.");
                    continue;
                } 
                if (change.SqlFiles.Count == 0 || _list.Any(x => x.Tag == change.Id))
                {
                    Console.WriteLine($"Change with tag {change.Id} already exists in the database.");
                    continue;
                }
                string sqlFile = $"{ROOT_DIR}/{change.SqlFiles[0].Path}";
                string script = File.ReadAllText(sqlFile);
                scriptRunner.RunScript(conn, script, change);
            }
            Console.WriteLine("Schema change log table created  initial seed data inserted.");
        }
        return "success";
    }

    public bool CheckDbConnection(SqlConnection connection)
    {
        // Check DB Version
        try
        {
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT GETDATE()";
                var result = cmd.ExecuteScalar();
                Console.WriteLine($"Date is: {result}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking DB Date: {ex.Message}");
            return false;
        }
        return true;
    }

    public List<SchemaChangeLog> GetChangeLogsFromDb(SqlConnection conn)
    {
        try
        {
            Console.WriteLine("Connection successful.");
            List<SchemaChangeLog> schemaChangeLogs = new List<SchemaChangeLog>();

            using (var cmd = new SqlCommand("select * from schema_change_log", conn))
            {
                // Initialize SchemaChangeLog entity
                // Execute the command
                using (var reader = cmd.ExecuteReader())
                {
                    // Check if the table exists
                    if (reader.HasRows)
                    {
                        Console.WriteLine("Table exists.");
                        // Read the data
                        while (reader.Read())
                        {
                            var schemaChangeLog = new SchemaChangeLog();
                            schemaChangeLog.Id = reader.GetInt32(0);
                            schemaChangeLog.Tag = reader.GetString(1);
                            schemaChangeLog.Author = reader.GetString(2);
                            schemaChangeLog.SqlFile = reader.GetString(3);
                            schemaChangeLog.Version = reader.GetString(4);
                            schemaChangeLog.Status = reader.GetString(5);
                            schemaChangeLog.Error = reader.IsDBNull(6) ? null : reader.GetString(6);
                            schemaChangeLog.CDate = reader.GetDateTime(7);
                            schemaChangeLogs.Add(schemaChangeLog);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Table does not exist.");
                    }
                }
            }
            return schemaChangeLogs;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            if (ex.Message.IndexOf("Invalid object name") > -1)
            {
                Console.WriteLine("Schema change log table does not exist. Creating it.");
                return null;
            }
            else
            {
                return new List<SchemaChangeLog>();
            }
        }
    }

    public void ConfigureAppSettings(string connstr, string httpPort)
    {
        string appsettings = Constant.APP_SETTINGS
            .Replace("{CONN_STR}", connstr)
            .Replace("{HTTP_PORT}", httpPort);
        File.WriteAllText("../appconfig/appsettings.json", appsettings);

        string appsettings1 = Constant.DATA_SCANNER_CONFIG
            .Replace("{CONN_STR}", connstr);
        File.WriteAllText("../datascanner/appsettings.json", appsettings1);

        string appsettingsAPI = Constant.API_SETTINGS
            .Replace("{CONN_STR}", connstr)
            .Replace("{HTTP_API_PORT}", (Convert.ToInt32(httpPort) + 1).ToString());
        File.WriteAllText("../api/appsettings.json", appsettingsAPI);
    }
}