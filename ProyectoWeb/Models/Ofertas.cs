using System;
using System.Collections.Generic;

namespace ProyectoWeb.Models;

public partial class Ofertas
{
    public int OfertaId { get; set; }

    public int? UsuarioId { get; set; }

    public string Tipo { get; set; } = null!; // 'Compra' o 'Venta'

    public string Divisa { get; set; } = null!; // Divisa a entregar (Ej: PEN)

    public string MonedaRecibir { get; set; } = null!; // REQUERIDO POR HU-06 (Ej: USD)

    public decimal Tasa { get; set; }

    public decimal? MontoMinimo { get; set; }

    public decimal? MontoMaximo { get; set; }

    public string MetodosPago { get; set; } = null!; // REQUERIDO POR HU-06 (Ej: 'Yape, Plin')

    public string? Estado { get; set; }

    public virtual ICollection<Transacciones> Transacciones { get; set; } = new List<Transacciones>();

    public virtual Usuarios? Usuario { get; set; }
}