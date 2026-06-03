using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Models;

namespace ProyectoWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalificacionesController : ControllerBase
    {
        private readonly ExchangeProDbContext _context;

        public CalificacionesController(ExchangeProDbContext context)
        {
            _context = context;
        }

        // GET: api/Calificaciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Calificaciones>>> GetCalificaciones()
        {
            return await _context.Calificaciones.ToListAsync();
        }

        // POST: api/Calificaciones
        // HU-17: Permite a un usuario calificar a otro tras finalizar una transacción
        [HttpPost]
        public async Task<ActionResult<Calificaciones>> PostCalificacion(Calificaciones calificacion)
        {
            // Validar que la transacción exista y esté finalizada antes de calificar
            var transaccion = await _context.Transacciones.FindAsync(calificacion.TransaccionId);
            if (transaccion == null || transaccion.Estado != "Finalizada")
            {
                return BadRequest(new { mensaje = "Solo se puede calificar transacciones finalizadas." });
            }

            _context.Calificaciones.Add(calificacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCalificaciones), new { id = calificacion.CalificacionId }, calificacion);
        }
    }
}