using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Models;

namespace ProyectoWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimientosController : ControllerBase
    {
        private readonly ExchangeProDbContext _context;

        public MovimientosController(ExchangeProDbContext context)
        {
            _context = context;
        }

        // GET: api/Movimientos/Usuario/5
        // HU-05: El usuario visualiza el historial completo de movimientos de su wallet
        [HttpGet("Usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<Movimientos>>> GetMovimientos(int usuarioId)
        {
            var historial = await _context.Movimientos
                .Where(m => m.UsuarioId == usuarioId)
                .OrderByDescending(m => m.FechaRegistro)
                .ToListAsync();

            return Ok(historial);
        }
    }
}