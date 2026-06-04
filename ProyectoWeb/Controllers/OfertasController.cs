using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Models;

namespace ProyectoWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfertasController : ControllerBase
    {
        private readonly ExchangeProDbContext _context;

        public OfertasController(ExchangeProDbContext context)
        {
            _context = context;
        }

        // GET: api/Ofertas
        // Lista todas las ofertas (historial completo de la plataforma)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ofertas>>> GetOfertas()
        {
            return await _context.Ofertas.ToListAsync();
        }

        // GET: api/Ofertas/Activas
        // Muestra solo las ofertas vigentes en el Mercado P2P de tu Frontend Vue.js
        [HttpGet("Activas")]
        public async Task<ActionResult<IEnumerable<Ofertas>>> GetOfertasActivas()
        {
            return await _context.Ofertas.Where(o => o.Estado == "Activa").ToListAsync();
        }

        // POST: api/Ofertas
        // Crea una nueva publicación de compra/venta
        [HttpPost]
        public async Task<ActionResult<Ofertas>> PostOferta(Ofertas oferta)
        {
            // Regla de negocio: Toda oferta nueva nace con estado 'Activa'
            if (string.IsNullOrEmpty(oferta.Estado))
            {
                oferta.Estado = "Activa";
            }

            _context.Ofertas.Add(oferta);
            await _context.SaveChangesAsync();

            // Retorna un HTTP 201
            return CreatedAtAction(nameof(GetOfertas), new { id = oferta.OfertaId }, oferta);
        }

        // PUT: api/Ofertas/5
        // Actualiza los datos de una oferta existente (Tasa, Límites, Disponible, etc.)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOferta(int id, Ofertas oferta)
        {
            if (id != oferta.OfertaId)
            {
                return BadRequest(new { mensaje = "El ID de la URL no coincide con el ID de la oferta." });
            }

            // Validar que la oferta exista en la base de datos antes de modificarla
            var existeOferta = await _context.Ofertas.AnyAsync(o => o.OfertaId == id);
            if (!existeOferta)
            {
                return NotFound(new { mensaje = "La oferta que intentas actualizar no existe." });
            }

            _context.Entry(oferta).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, new { mensaje = "Error de concurrencia al actualizar la oferta." });
            }

            return Ok(new { mensaje = "Oferta actualizada con éxito.", datos = oferta });
        }

        // DELETE: api/Ofertas/5
        // Borrado lógico. Cambia el estado a "Inactiva" para que desaparezca del mercado
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOferta(int id)
        {
            var oferta = await _context.Ofertas.FindAsync(id);
            if (oferta == null)
            {
                return NotFound(new { mensaje = "La oferta solicitada no existe." });
            }

            // En lugar de remover la fila de la base de datos, cambiamos su estado
            oferta.Estado = "Inactiva";

            _context.Entry(oferta).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "La oferta ha sido retirada del mercado correctamente." });
        }

        // DELETE: api/Ofertas/Fisico/5
        // Borrado físico. Elimina la fila por completo de la tabla.
        [HttpDelete("Fisico/{id}")]
        public async Task<IActionResult> DeleteOfertaFisica(int id)
        {
            var oferta = await _context.Ofertas.FindAsync(id);
            if (oferta == null)
            {
                return NotFound(new { mensaje = "La oferta solicitada no existe." });
            }

            _context.Ofertas.Remove(oferta);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "La oferta ha sido eliminada permanentemente de la base de datos." });
        }
    }
}