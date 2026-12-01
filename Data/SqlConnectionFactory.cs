using System.Data;
using Microsoft.Data.SqlClient;

namespace LisBackend.Data;

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LISDB")
            ?? throw new InvalidOperationException("Connection string 'LISDB' is not configured.");
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
