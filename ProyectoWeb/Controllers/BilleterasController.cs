using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Models;

namespace ProyectoWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BilleterasController : ControllerBase
    {
        private readonly ExchangeProDbContext _context;

        public BilleterasController(ExchangeProDbContext context)
        {
            _context = context;
        }

        // GET: api/Billeteras/Usuario/5
        // HU-03: Permite visualizar los saldos disponibles y retenidos del usuario autenticado
        [HttpGet("Usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<Billeteras>>> GetBilleterasPorUsuario(int usuarioId)
        {
            var billeteras = await _context.Billeteras.Where(b => b.UsuarioId == usuarioId).ToListAsync();
            return Ok(billeteras);
        }

        // POST: api/Billeteras/Recargar
        // HU-04: Simula la recarga de saldo virtual en la wallet interna
        [HttpPost("Recargar")]
        public async Task<IActionResult> RecargarSaldo([FromBody] Movimientos recarga)
        {
            if (recarga.Monto <= 0) return BadRequest(new { mensaje = "El monto debe ser mayor a cero." });

            var billetera = await _context.Billeteras
                .FirstOrDefaultAsync(b => b.UsuarioId == recarga.UsuarioId && b.Moneda == recarga.Moneda);

            if (billetera == null)
            {
                billetera = new Billeteras { UsuarioId = recarga.UsuarioId, Moneda = recarga.Moneda, SaldoDisponible = 0, SaldoRetenido = 0 };
                _context.Billeteras.Add(billetera);
            }

            billetera.SaldoDisponible += recarga.Monto;
            recarga.TipoOperacion = "Recarga";
            recarga.FechaRegistro = DateTime.Now;

            _context.Movimientos.Add(recarga);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Recarga exitosa", saldoActual = billetera.SaldoDisponible });
        }
    }
}