using System;
using System.Collections.Generic;

namespace ProyectoWeb.Models;

public partial class Transacciones
{
    public int TransaccionId { get; set; }

    public int? OfertaId { get; set; }

    public int? CompradorId { get; set; }

    public int? VendedorId { get; set; }

    public decimal Monto { get; set; }

    public string Divisa { get; set; } = null!;

    public string MetodoPagoElegido { get; set; } = null!; // REQUERIDO POR HU-09

    public string? Estado { get; set; }

    public string? UrlComprobante { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<Calificaciones> Calificaciones { get; set; } = new List<Calificaciones>();

    public virtual Usuarios? Comprador { get; set; }

    public virtual ICollection<Disputas> Disputas { get; set; } = new List<Disputas>();

    public virtual Ofertas? Oferta { get; set; }

    public virtual Usuarios? Vendedor { get; set; }

    public virtual ICollection<Movimientos> Movimientos { get; set; } = new List<Movimientos>();
}