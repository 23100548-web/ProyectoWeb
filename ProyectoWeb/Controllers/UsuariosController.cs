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
        // Devuelve la lista completa de todos los usuarios registrados (historial)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuarios>>> GetUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }

        // GET: api/Usuarios/Activos
        // ¡Endpoint clave para el P2P! Devuelve solo los usuarios habilitados para operar
        [HttpGet("Activos")]
        public async Task<ActionResult<IEnumerable<Usuarios>>> GetUsuariosActivos()
        {
            // Asumiendo que usas una propiedad booleana como 'Activo' o similar para el estado
            return await _context.Usuarios.Where(u => u.EstaVerificado == true).ToListAsync();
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

        // PUT: api/Usuarios/5
        // Actualiza los datos de perfil de un usuario existente
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, Usuarios usuario)
        {
            if (id != usuario.UsuarioId)
            {
                return BadRequest(new { mensaje = "El ID de la URL no coincide con el ID del usuario." });
            }

            var existeUsuario = await _context.Usuarios.AnyAsync(u => u.UsuarioId == id);
            if (!existeUsuario)
            {
                return NotFound(new { mensaje = "El usuario que intentas actualizar no existe." });
            }

            _context.Entry(usuario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, new { mensaje = "Error de concurrencia al actualizar el usuario." });
            }

            return Ok(new { mensaje = "Usuario actualizado con éxito.", datos = usuario });
        }

        // DELETE: api/Usuarios/5
        // RECOMENDADO: Borrado lógico. Quita los permisos de verificación o cambia su estado
        // para suspenderlo sin romper las llaves foráneas de sus órdenes o mensajes de chat anteriores.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            // En lugar de eliminar la fila, cambiamos una propiedad de estado.
            // Por ejemplo, le quitamos la verificación o si tienes un campo 'Activo' lo pones en false.
            usuario.EstaVerificado = false;

            _context.Entry(usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "El usuario ha sido dado de baja correctamente en el sistema." });
        }

        // DELETE: api/Usuarios/Fisico/5
        // CONTROLADO: Borrado físico. Elimina la fila permanentemente.
        // Ojo: SQL Server fallará si el usuario ya tiene transacciones registradas.
        [HttpDelete("Fisico/{id}")]
        public async Task<IActionResult> DeleteUsuarioFisico(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "El usuario ha sido eliminado por completo de la base de datos." });
        }
    }
}