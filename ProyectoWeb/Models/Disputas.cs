using System;
using System.Collections.Generic;

namespace ProyectoWeb.Models;

public partial class Disputas
{
    public int DisputaId { get; set; }

    public int? TransaccionId { get; set; }

    public int? IniciadorId { get; set; }

    public string? Motivo { get; set; }

    public string? DictamenAdmin { get; set; }

    public string? Estado { get; set; }

    public virtual Usuarios? Iniciador { get; set; }

    public virtual Transacciones? Transaccion { get; set; }
}
