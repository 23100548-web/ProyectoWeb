using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Models;

namespace ProyectoWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisputasController : ControllerBase
    {
        private readonly ExchangeProDbContext _context;

        public DisputasController(ExchangeProDbContext context)
        {
            _context = context;
        }

        // GET: api/Disputas
        // HU-16: El Administrador visualiza la bandeja de disputas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Disputas>>> GetDisputas()
        {
            return await _context.Disputas.ToListAsync();
        }

        // POST: api/Disputas
        // HU-15: Un usuario comprador o vendedor abre una disputa formal
        [HttpPost]
        public async Task<ActionResult<Disputas>> PostDisuta(Disputas disputa)
        {
            var transaccion = await _context.Transacciones.FindAsync(disputa.TransaccionId);
            if (transaccion == null)
            {
                return NotFound(new { mensaje = "Transacción no encontrada para abrir disputa." });
            }

            // Cambiar el estado de la orden a 'En disputa' de forma automática
            disputa.Estado = "Abierta";
            transaccion.Estado = "En disputa";

            _context.Disputas.Add(disputa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDisputas), new { id = disputa.DisputaId }, disputa);
        }
    }
}