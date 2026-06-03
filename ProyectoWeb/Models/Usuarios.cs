using System;
using System.Collections.Generic;

namespace ProyectoWeb.Models;

public partial class Usuarios
{
    public int UsuarioId { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string NombreUsuario { get; set; } = null!; // REQUERIDO POR HU-01

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Rol { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? EstaVerificado { get; set; }

    public virtual ICollection<Calificaciones> Calificaciones { get; set; } = new List<Calificaciones>();

    public virtual ICollection<Disputas> Disputas { get; set; } = new List<Disputas>();

    public virtual ICollection<Ofertas> Ofertas { get; set; } = new List<Ofertas>();

    public virtual ICollection<Transacciones> TransaccionesComprador { get; set; } = new List<Transacciones>();

    public virtual ICollection<Transacciones> TransaccionesVendedor { get; set; } = new List<Transacciones>();

    public virtual ICollection<Billeteras> Billeteras { get; set; } = new List<Billeteras>();

    public virtual ICollection<Movimientos> Movimientos { get; set; } = new List<Movimientos>();
}