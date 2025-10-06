using Npgsql;
using Microsoft.Extensions.Configuration;
using domain.DomainObjects.IntgEntity;
using Microsoft.Data.SqlClient;
using corr.integration.domain;
using System.Text.RegularExpressions;


namespace eps.radius.core.config;

public class ConfigManager {
    private string connstr;
    private string dbType;
    private const string APP_CONFIG_TABLENAME = "app_config";
    

    private Dictionary<string, string> configurations = new Dictionary<string, string>();
    public ConfigManager(string connstr, string dbType)
    {
        this.connstr = connstr;
        this.dbType = dbType;
    }

    public bool IsConfifured() {
        return configurations.ContainsKey(SetupConstants.CONFIG_DONE) && "true".Equals(configurations[SetupConstants.CONFIG_DONE]);
    }

    public string? GetConfig(string key)
    {
        if (configurations.ContainsKey(key))
        {
            return configurations[key];
        }
        else
        {
            return null;
        }
    }

    public bool LoadConfig()
    {
        try
        {
            if (SupportedDbTypes.DB_TYPE_PG.Equals(this.dbType))
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(this.connstr))
                {
                    connection.Open();
                    using NpgsqlCommand cmd = new NpgsqlCommand($"select * from {APP_CONFIG_TABLENAME}", connection);
                    using NpgsqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string? key = reader["key"].ToString();
                        string? value = reader["value"].ToString();
                        if (key != null && value != null)
                        {
                            configurations.Add(key, value);
                        }
                    }
                }
            }
            else
            {

                using (SqlConnection connection = new SqlConnection(this.connstr))
                {
                    connection.Open();
                    using SqlCommand cmd = new SqlCommand($"select * from {APP_CONFIG_TABLENAME}", connection);
                    using SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string? key = reader["key"].ToString();
                        string? value = reader["value"].ToString();
                        if (key != null && value != null)
                        {
                            configurations.Add(key, value);
                        }
                    }
                }
            }
            Console.WriteLine("Number of Configurations " + this.configurations.Count);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error loading configurations " + ex.ToString());
            if (ex.Message.Contains("42P01")) // Table not found error
            {
                Console.WriteLine($"Table '{APP_CONFIG_TABLENAME}' does not exist in the database");
                Console.WriteLine("Will wait for the Db manager to create the table.");
            }
            else
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }
            return false;
        }
    }

    public bool SaveVersion(string module, string version) {
        if (SupportedDbTypes.DB_TYPE_PG.Equals(this.dbType))
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(this.connstr))
            {
                connection.Open();

                Console.WriteLine("Got Version as " + version);
                // Get the current Version from database
                string query = $"select * from app_version where module = '{module}' and version = '{version}'";
                Console.WriteLine("Query: " + query);
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, connection))
                {
                    using NpgsqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        Console.WriteLine("Version already exists in DB");
                        return true;
                    }
                }
                (int major, int minor, int patch) = ParseVersion(version);
                using (NpgsqlCommand insertCmd = new NpgsqlCommand("""
                        INSERT INTO app_version (module, version, major, minor, patch, active, cdate) VALUES (@module, @version, @major, @minor, @patch, @active, @cdate)
                        ON CONFLICT (module, version) DO NOTHING
                        """, connection))
                {
                    insertCmd.Parameters.AddWithValue("module", module);
                    insertCmd.Parameters.AddWithValue("version", version);
                    insertCmd.Parameters.AddWithValue("major", major); // Example value for major
                    insertCmd.Parameters.AddWithValue("minor", minor); // Example value for minor
                    insertCmd.Parameters.AddWithValue("patch", patch); // Example value for patch
                    insertCmd.Parameters.AddWithValue("active", true); // Example value for active
                    insertCmd.Parameters.AddWithValue("cdate", DateTime.UtcNow); // Example value for cdate

                    insertCmd.ExecuteNonQuery();
                }
            }
            return false;
        }
        else
        {
            using (SqlConnection connection = new SqlConnection(this.connstr))
            {
                connection.Open();

                Console.WriteLine("Got Version as " + version);
                // Get the current Version from database
                string query = $"select * from app_version where module = '{module}' and version = '{version}'";
                Console.WriteLine("Query: " + query);
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    using SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        Console.WriteLine("Version already exists in DB");
                        return true;
                    }
                }
                (int major, int minor, int patch) = ParseVersion(version);
                using (SqlCommand insertCmd = new SqlCommand("""
                        INSERT INTO app_version (module, version, major, minor, patch, active, cdate) VALUES (@module, @version, @major, @minor, @patch, @active, @cdate)
                        """, connection))
                {
                    insertCmd.Parameters.AddWithValue("module", module);
                    insertCmd.Parameters.AddWithValue("version", version);
                    insertCmd.Parameters.AddWithValue("major", major); // Example value for major
                    insertCmd.Parameters.AddWithValue("minor", minor); // Example value for minor
                    insertCmd.Parameters.AddWithValue("patch", patch); // Example value for patch
                    insertCmd.Parameters.AddWithValue("active", true); // Example value for active
                    insertCmd.Parameters.AddWithValue("cdate", DateTime.UtcNow); // Example value for cdate

                    insertCmd.ExecuteNonQuery();
                }
            }
            return false;
        }
    }

    private static (int major, int minor, int build) ParseVersion(string version)
    {
        // Regex to match "V12.1.2" format
        var regex = new Regex(@"^v(\d+)\.(\d+)\.(\d+)$");
        var match = regex.Match(version);

        if (!match.Success)
        {
            throw new ArgumentException("Invalid version format. Expected format: Vx.y.z (e.g., V12.1.2)");
        }

        int major = int.Parse(match.Groups[1].Value);
        int minor = int.Parse(match.Groups[2].Value);
        int build = int.Parse(match.Groups[3].Value);

        return (major, minor, build);
    }

    public void SetConfiguration(ConfigurationManager cMgr)
    {
        foreach (KeyValuePair<string, string> entry in this.configurations)
        {
            cMgr[entry.Key] = entry.Value;
        }
    }
}