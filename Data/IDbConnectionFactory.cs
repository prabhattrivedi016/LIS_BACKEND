using System.Data;

namespace LisBackend.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
