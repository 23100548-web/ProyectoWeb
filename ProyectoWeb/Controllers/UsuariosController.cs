using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Models;

namespace ProyectoWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly ExchangeProDbContext _context;

        // Inyección de dependencias del DbContext
        public UsuariosController(ExchangeProDbContext context)
        {
            _context = context;
        }

        // GET: api/Usuarios
        // Devuelve la lista completa de todos los usuarios registrados
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuarios>>> GetUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }

        // GET: api/Usuarios/5
        // Devuelve un usuario específico buscando por su ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuarios>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            return usuario;
        }

        // POST: api/Usuarios
        // Registra un nuevo usuario en la base de datos
        [HttpPost]
        public async Task<ActionResult<Usuarios>> PostUsuario(Usuarios usuario)
        {
            // Reglas de negocio: Valores por defecto al crear cuenta
            usuario.FechaRegistro = DateTime.Now;
            usuario.EstaVerificado = false;

            // Si no se especifica un rol, se asigna "USU" (Usuario normal) por defecto
            if (string.IsNullOrEmpty(usuario.Rol))
            {
                usuario.Rol = "USU";
            }

            // Guardar en la base de datos
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            // Retornar código 201 (Created) y la ruta para consultar el usuario recién creado
            return CreatedAtAction(nameof(GetUsuario), new { id = usuario.UsuarioId }, usuario);
        }
    }
}