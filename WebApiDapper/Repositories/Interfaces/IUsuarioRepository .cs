using System.Threading.Tasks;
using WebApiDapper.Entities;

namespace WebApiDapper.Repositories.Interfaces
{
    public interface IUsuarioRepository : IRepository<UsuarioEntity>
    {
        Task<UsuarioEntity> GetByEmailAsync(string email);
    }
}
