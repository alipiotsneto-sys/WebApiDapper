using System;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WebApiDapper.Data;

public class SqlMigrationRunner
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly string _migrationsFolder;

    public SqlMigrationRunner(IDbConnectionFactory connectionFactory, string migrationsFolder)
    {
        _connectionFactory = connectionFactory;
        _migrationsFolder = migrationsFolder;
    }

    public async Task ApplyMigrationsAsync()
    {
        var files = Directory.GetFiles(_migrationsFolder, "*.sql")
                             .OrderBy(f => f, StringComparer.Ordinal);

        using var conn = _connectionFactory.CreateConnection();

        if (conn is DbConnection dbConn)
            await dbConn.OpenAsync();
        else
            conn.Open();

        // Detect DB type to usar SQL apropriado
        var connTypeName = conn.GetType().Name ?? string.Empty;
        var isSqlServer = connTypeName.IndexOf("SqlConnection", StringComparison.OrdinalIgnoreCase) >= 0;
        var isPostgres = connTypeName.IndexOf("Npgsql", StringComparison.OrdinalIgnoreCase) >= 0;

        // Nome da tabela de migrations (case-sensitive no Postgres normalmente)
        var migrationsTableName = isPostgres ? "migrations" : "Migrations";

        // Garante que a tabela de controle exista antes de qualquer verificação
        await EnsureMigrationsTableAsync(conn, migrationsTableName, isSqlServer, isPostgres);

        foreach (var file in files)
        {
            var fileName = Path.GetFileName(file);

            if (await IsAppliedAsync(conn, migrationsTableName, fileName))
                continue;

            var script = await File.ReadAllTextAsync(file);
            var batches = SplitBatches(script);

            using var tx = conn.BeginTransaction();
            try
            {
                foreach (var batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch)) continue;

                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = batch;
                    cmd.CommandType = CommandType.Text;

                    if (cmd is DbCommand dbCmd)
                        await dbCmd.ExecuteNonQueryAsync();
                    else
                        cmd.ExecuteNonQuery();
                }

                using var insert = conn.CreateCommand();
                insert.Transaction = tx;
                insert.CommandText = $"INSERT INTO {migrationsTableName} (Filename) VALUES (@filename);";
                var p = insert.CreateParameter();
                p.ParameterName = "@filename";
                p.Value = fileName;
                insert.Parameters.Add(p);

                if (insert is DbCommand insertDbCmd)
                    await insertDbCmd.ExecuteNonQueryAsync();
                else
                    insert.ExecuteNonQuery();

                tx.Commit();
                Console.WriteLine($"Applied migration: {fileName}");
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }
    }

    private static string[] SplitBatches(string script)
    {
        var regex = new Regex(@"^\s*GO\s*;?\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
        return regex.Split(script);
    }

    private async Task<bool> IsAppliedAsync(IDbConnection conn, string migrationsTableName, string fileName)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT COUNT(1) FROM {migrationsTableName} WHERE Filename = @filename;";
        var p = cmd.CreateParameter();
        p.ParameterName = "@filename";
        p.Value = fileName;
        cmd.Parameters.Add(p);

        if (cmd is DbCommand dbCmd)
        {
            var scalar = await dbCmd.ExecuteScalarAsync();
            return Convert.ToInt32(scalar) > 0;
        }
        else
        {
            var scalar = cmd.ExecuteScalar();
            return Convert.ToInt32(scalar) > 0;
        }
    }

    private async Task EnsureMigrationsTableAsync(IDbConnection conn, string migrationsTableName, bool isSqlServer, bool isPostgres)
    {
        // Checa se a tabela existe via INFORMATION_SCHEMA (funciona tanto no SQL Server quanto no Postgres)
        using (var check = conn.CreateCommand())
        {
            check.CommandText = "SELECT COUNT(1) FROM information_schema.tables WHERE table_name = @tableName";
            var p = check.CreateParameter();
            p.ParameterName = "@tableName";
            p.Value = migrationsTableName;
            check.Parameters.Add(p);

            int exists;
            if (check is DbCommand dbCheck)
            {
                var scalar = await dbCheck.ExecuteScalarAsync();
                exists = Convert.ToInt32(scalar);
            }
            else
            {
                var scalar = check.ExecuteScalar();
                exists = Convert.ToInt32(scalar);
            }

            if (exists > 0)
                return; // já existe
        }

        // Se não existe, cria com SQL apropriado
        string createSql;
        if (isPostgres)
        {
            createSql = $@"
CREATE TABLE IF NOT EXISTS {migrationsTableName} (
  id SERIAL PRIMARY KEY,
  filename TEXT NOT NULL UNIQUE,
  applied_at TIMESTAMPTZ NOT NULL DEFAULT now()
);";
        }
        else // assume SQL Server por padrão
        {
            createSql = $@"
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.{migrationsTableName}') AND type in (N'U'))
BEGIN
  CREATE TABLE dbo.{migrationsTableName} (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Filename NVARCHAR(255) NOT NULL UNIQUE,
    AppliedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
  );
END;
";
        }

        using var cmd = conn.CreateCommand();
        cmd.CommandText = createSql;
        if (cmd is DbCommand dbCmd)
            await dbCmd.ExecuteNonQueryAsync();
        else
            cmd.ExecuteNonQuery();
    }
}
