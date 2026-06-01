using System;
using System.Collections.Generic;

namespace ProyectoWeb.Models;

public partial class Calificaciones
{
    public int CalificacionId { get; set; }

    public int? TransaccionId { get; set; }

    public int? UsuarioCalificadoId { get; set; }

    public int? Estrellas { get; set; }

    public string? Comentario { get; set; }

    public string? EtiquetasRapidas { get; set; }

    public virtual Transacciones? Transaccion { get; set; }

    public virtual Usuarios? UsuarioCalificado { get; set; }
}
