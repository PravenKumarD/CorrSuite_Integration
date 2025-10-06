using System.Data;
using System.Data.SqlClient;

namespace corr.integration.core.repo;

public class CorrCustomDbConnection : ICorrTransDBConnection , ICorrBizDBConnection
{
    private readonly SqlConnection _sqlConnection;

    public CorrCustomDbConnection(string connectionString)
    {
        _sqlConnection = new SqlConnection(connectionString);
    }

    public SqlConnection GetSqlConnection() => _sqlConnection;

}
