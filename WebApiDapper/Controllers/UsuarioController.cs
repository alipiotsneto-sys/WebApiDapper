using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApiDapper.Entities;
using WebApiDapper.Models;
using WebApiDapper.Repositories.Interfaces;

namespace WebApiDapper.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioController(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        [HttpGet()]
        public async Task<IActionResult> Get()
        {
            var usuario = await _usuarioRepository.GetAllAsync();
            return Ok(usuario.ToList( ));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Post(UsuarioModel usuario)
        {
            var entity = new UsuarioEntity(usuario);
            var created = await _usuarioRepository.AddAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = 1 }, created);
        }

        [HttpGet("by-email")]
        public async Task<IActionResult> GetByEmail([FromQuery] string email)
        {
            var usuario = await _usuarioRepository.GetByEmailAsync(email);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        // PUT, DELETE etc...
    }
}
