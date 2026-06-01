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
        // Lista todas las ofertas (historial completo)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ofertas>>> GetOfertas()
        {
            return await _context.Ofertas.ToListAsync();
        }

        // GET: api/Ofertas/Activas
        // ¡Endpoint clave para tu Frontend Vue.js! Muestra solo el mercado actual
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
    }
}