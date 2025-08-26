using System.Data;
using System.Data.Common;

public static class DbConnectionExtensions
{
    public static Task OpenAsync(this IDbConnection connection)
    {
        if (connection is DbConnection dbConnection)
            return dbConnection.OpenAsync();
        connection.Open();
        return Task.CompletedTask;
    }
}
