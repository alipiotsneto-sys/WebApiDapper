using Dapper;
using WebApiDapper.Data;
using WebApiDapper.Entities;
using WebApiDapper.Repositories.Interfaces;

namespace WebApiDapper.Repositories.Implementations
{
    public class UsuarioRepository : Repository<UsuarioEntity>, IUsuarioRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UsuarioRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<UsuarioEntity> GetByEmailAsync(string email)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            var sql = "SELECT TOP(1) * FROM Usuarios WHERE Email = @Email";
            return await connection.QueryFirstOrDefaultAsync<UsuarioEntity>(sql, new { Email = email });
        }
    }
}
