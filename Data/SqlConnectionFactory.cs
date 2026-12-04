using System.Data;
using LisBackend.Extensions;
using LisBackend.Services;
using Microsoft.Data.SqlClient;

namespace LisBackend.Data;

/// <summary>
/// Opens SQL connections. During a request the connection carries the caller's IP and userName in
/// SESSION_CONTEXT ('ipAddress', 'userName'); the audit trigger of every table (migration 999) writes
/// them to ipAddress / createdBy / lastModifiedBy on each insert and update, so every row saved
/// through the API records the right IP. The IP is the client's (behind a proxy: X-Forwarded-For,
/// see UseForwardedHeaders in Program.cs), normalised by GetClientIpAddress.
/// </summary>
public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;
    private readonly IHttpContextAccessor _http;

    public SqlConnectionFactory(IConfiguration configuration, IHttpContextAccessor http)
    {
        _connectionString = configuration.GetConnectionString("LISDB")
            ?? throw new InvalidOperationException("Connection string 'LISDB' is not configured.");
        _http = http;
    }

    public IDbConnection CreateConnection()
    {
        var connection = new SqlConnection(_connectionString);
        var context = _http.HttpContext;
        if (context is null) return connection;   // no request (startup, background work)

        var ipAddress = context.GetClientIpAddress();
        var userName = context.User?.Identity?.IsAuthenticated == true
            ? context.User.FindFirst(TokenService.UserNameClaim)?.Value
            : null;

        // the connection stays open; Dapper uses it as it is and `using` closes it
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "EXEC sys.sp_set_session_context @key = N'ipAddress', @value = @ip; " +
            "EXEC sys.sp_set_session_context @key = N'userName', @value = @user;";
        command.Parameters.Add(new SqlParameter("@ip", SqlDbType.VarChar, 45) { Value = (object?)ipAddress ?? DBNull.Value });
        command.Parameters.Add(new SqlParameter("@user", SqlDbType.VarChar, 50) { Value = (object?)userName ?? DBNull.Value });
        command.ExecuteNonQuery();
        return connection;
    }
}
