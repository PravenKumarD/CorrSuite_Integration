using System.Data.SqlClient;

namespace corr.integration.core.repo;

public interface ICustomDbConnection
{
    SqlConnection GetSqlConnection();
}