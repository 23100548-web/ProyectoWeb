using System;

namespace ProyectoWeb.Models;

public partial class Movimientos
{
    public int MovimientoId { get; set; }

    public int UsuarioId { get; set; }

    public string TipoOperacion { get; set; } = null!; // 'Recarga', 'Retencion', 'Liberacion', 'Pago', 'Devolucion'

    public string Moneda { get; set; } = null!;

    public decimal Monto { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? TransaccionId { get; set; }

    public virtual Usuarios Usuario { get; set; } = null!;

    public virtual Transacciones? Transaccion { get; set; }
}