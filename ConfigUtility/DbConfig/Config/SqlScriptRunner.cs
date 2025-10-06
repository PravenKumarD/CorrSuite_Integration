
using System.Data.SqlClient;
using corr.app.model;

namespace corr.app.config;

public class SqlScriptRunner {
    public SqlScriptRunner() {
    }

    // Caller should take care of closing the connection and handling the transactions.
    public void RunScript(SqlConnection connection, string script, ChangeSet change) {
        var txn = connection.BeginTransaction();
        try {
            using (var cmd = new SqlCommand(script, connection))
            {
              cmd.Transaction = txn;
              Console.WriteLine($"Executing script: {script}");
              var result = cmd.ExecuteScalar()?.ToString();
              Console.WriteLine($"Result is: {result}");
            }
            if (change != null) {
                SaveToChangeLog(connection, txn, change, "success");
            }
            txn.Commit();
        } catch (Exception ex) {
            Console.WriteLine($"Error executing script: {ex.Message}");
            txn.Rollback();
            if (change != null) {
                SaveToChangeLog(connection, txn, change, "failed", ex.Message);
            }
        }
    }

    private bool SaveToChangeLog(SqlConnection conn, SqlTransaction txn, ChangeSet change,
      string status, string error = null)
    {
        try
        {
            using (var cmd = conn.CreateCommand())
            {
              cmd.Transaction = txn;
              cmd.CommandText = "INSERT INTO schema_change_log (tag, author, version, sqlfile, status, error) VALUES (@tag, @author, @version, @sqlfile, @status, @error)";
              cmd.Parameters.Add(new SqlParameter("tag", change.Id));
              cmd.Parameters.Add(new SqlParameter("author", change.Author));
              cmd.Parameters.Add(new SqlParameter("version", "na"));
              cmd.Parameters.Add(new SqlParameter("sqlfile", change.SqlFiles[0].Path));
              cmd.Parameters.Add(new SqlParameter("status", status));
              cmd.Parameters.Add(new SqlParameter("error", error ?? string.Empty));

              cmd.ExecuteNonQuery();
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving to changelog: {ex.Message}");
            throw;
        }
    }
}