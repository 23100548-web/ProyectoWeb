using System;
using System.Collections.Generic;

namespace ProyectoWeb.Models;

public partial class Ofertas
{
    public int OfertaId { get; set; }

    public int? UsuarioId { get; set; }

    public string Tipo { get; set; } = null!;

    public string Divisa { get; set; } = null!;

    public decimal Tasa { get; set; }

    public decimal? MontoMinimo { get; set; }

    public decimal? MontoMaximo { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Transacciones> Transacciones { get; set; } = new List<Transacciones>();

    public virtual Usuarios? Usuario { get; set; }
}
