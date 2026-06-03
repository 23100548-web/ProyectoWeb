using System;

namespace ProyectoWeb.Models;

public partial class Billeteras
{
    public int BilleteraId { get; set; }

    public int UsuarioId { get; set; }

    public string Moneda { get; set; } = null!; // 'PEN', 'USD', 'EUR'

    public decimal SaldoDisponible { get; set; }

    public decimal SaldoRetenido { get; set; }

    public virtual Usuarios Usuario { get; set; } = null!;
}