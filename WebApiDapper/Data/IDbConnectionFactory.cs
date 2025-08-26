using System.Data;

namespace WebApiDapper.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}

