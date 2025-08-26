using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using WebApiDapper.Data;
using WebApiDapper.Repositories.Interfaces;

namespace WebApiDapper.Repositories.Implementations
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly string _tableName;

        public Repository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
            // Por convenção: nome da tabela = nome da classe + "s" (ajuste conforme seu DB)
            _tableName = typeof(T).Name.Replace("Entity", "");
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            using var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();
            var sql = $"SELECT * FROM [{_tableName}]";
            return await conn.QueryAsync<T>(sql);
        }

        public async Task<T> GetByIdAsync(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();
            var sql = $"SELECT * FROM [{_tableName}] WHERE Id = @Id";
            return await conn.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
        }

        public async Task<T> AddAsync(T entity)
        {
            using var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();

            // Gerar colunas e parâmetros dinamicamente (somente para propriedades simples)
            var props = typeof(T).GetProperties().Where(p => p.Name != "Id").ToArray();
            var columns = string.Join(", ", props.Select(p => $"[{p.Name}]"));
            var parameters = string.Join(", ", props.Select(p => $"@{p.Name}"));

            var sql = $@"
                INSERT INTO [{_tableName}] ({columns})
                VALUES ({parameters});
                SELECT CAST(SCOPE_IDENTITY() AS int);
            ";

            var param = new DynamicParameters();
            foreach (var p in props)
                param.Add($"@{p.Name}", p.GetValue(entity));

            var newId = await conn.QuerySingleAsync<int>(sql, param);

            // atribuir Id de volta ao objeto, se existir propriedade Id
            var idProp = typeof(T).GetProperty("Id");
            if (idProp != null && idProp.CanWrite)
                idProp.SetValue(entity, newId);

            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            using var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();

            var props = typeof(T).GetProperties().Where(p => p.Name != "Id").ToArray();
            var setClause = string.Join(", ", props.Select(p => $"[{p.Name}] = @{p.Name}"));

            var sql = $"UPDATE [{_tableName}] SET {setClause} WHERE Id = @Id";

            var param = new DynamicParameters();
            foreach (var p in typeof(T).GetProperties())
                param.Add($"@{p.Name}", p.GetValue(entity));

            await conn.ExecuteAsync(sql, param);
        }

        public async Task DeleteAsync(T entity)
        {
            using var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();
            var idProp = typeof(T).GetProperty("Id");
            if (idProp == null) return;
            var id = idProp.GetValue(entity);
            var sql = $"DELETE FROM [{_tableName}] WHERE Id = @Id";
            await conn.ExecuteAsync(sql, new { Id = id });
        }
    }
}
