using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProyectoWeb.Models;

public partial class ExchangeProDbContext : DbContext
{
    public ExchangeProDbContext()
    {
    }

    public ExchangeProDbContext(DbContextOptions<ExchangeProDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Calificaciones> Calificaciones { get; set; }

    public virtual DbSet<Disputas> Disputas { get; set; }

    public virtual DbSet<Ofertas> Ofertas { get; set; }

    public virtual DbSet<Transacciones> Transacciones { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }
    public virtual DbSet<Billeteras> Billeteras { get; set; }
    public virtual DbSet<Movimientos> Movimientos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-D5GESK2A;Database=ExchangeProDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Calificaciones>(entity =>
        {
            entity.HasKey(e => e.CalificacionId).HasName("PK__Califica__4CF54ADE80453EEC");

            entity.Property(e => e.Comentario).HasMaxLength(250);
            entity.Property(e => e.EtiquetasRapidas).HasMaxLength(100);

            entity.HasOne(d => d.Transaccion).WithMany(p => p.Calificaciones)
                .HasForeignKey(d => d.TransaccionId)
                .HasConstraintName("FK__Calificac__Trans__398D8EEE");

            entity.HasOne(d => d.UsuarioCalificado).WithMany(p => p.Calificaciones)
                .HasForeignKey(d => d.UsuarioCalificadoId)
                .HasConstraintName("FK__Calificac__Usuar__3A81B327");
        });

        modelBuilder.Entity<Disputas>(entity =>
        {
            entity.HasKey(e => e.DisputaId).HasName("PK__Disputas__B43B973E3B31DFFB");

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Abierta");

            entity.HasOne(d => d.Iniciador).WithMany(p => p.Disputas)
                .HasForeignKey(d => d.IniciadorId)
                .HasConstraintName("FK__Disputas__Inicia__35BCFE0A");

            entity.HasOne(d => d.Transaccion).WithMany(p => p.Disputas)
                .HasForeignKey(d => d.TransaccionId)
                .HasConstraintName("FK__Disputas__Transa__34C8D9D1");
        });

        modelBuilder.Entity<Ofertas>(entity =>
        {
            entity.HasKey(e => e.OfertaId).HasName("PK__Ofertas__F262942925391626");

            entity.Property(e => e.Divisa).HasMaxLength(5);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Activa");
            entity.Property(e => e.MontoMaximo).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MontoMinimo).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Tasa).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Tipo).HasMaxLength(10);

            entity.HasOne(d => d.Usuario).WithMany(p => p.Ofertas)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK__Ofertas__Usuario__2A4B4B5E");
        });

        modelBuilder.Entity<Transacciones>(entity =>
        {
            entity.HasKey(e => e.TransaccionId).HasName("PK__Transacc__86A849FEC9A9C83A");

            entity.Property(e => e.Divisa).HasMaxLength(5);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UrlComprobante).HasMaxLength(255);

            entity.HasOne(d => d.Comprador).WithMany(p => p.TransaccionesComprador)
                .HasForeignKey(d => d.CompradorId)
                .HasConstraintName("FK__Transacci__Compr__2F10007B");

            entity.HasOne(d => d.Oferta).WithMany(p => p.Transacciones)
                .HasForeignKey(d => d.OfertaId)
                .HasConstraintName("FK__Transacci__Ofert__2E1BDC42");

            entity.HasOne(d => d.Vendedor).WithMany(p => p.TransaccionesVendedor)
                .HasForeignKey(d => d.VendedorId)
                .HasConstraintName("FK__Transacci__Vende__300424B4");
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK__Usuarios__2B3DE7B8E45C2A3B");

            entity.HasIndex(e => e.Email, "UQ__Usuarios__A9D10534C403DEAC").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.EstaVerificado).HasDefaultValue(false);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreCompleto).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .HasDefaultValue("USU");
        });
        modelBuilder.Entity<Billeteras>(entity =>
        {
            entity.HasKey(e => e.BilleteraId).HasName("PK_Billeteras");
            entity.Property(e => e.Moneda).HasMaxLength(3);
            entity.Property(e => e.SaldoDisponible).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaldoRetenido).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Billeteras)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Movimientos>(entity =>
        {
            entity.HasKey(e => e.MovimientoId).HasName("PK_Movimientos");
            entity.Property(e => e.Moneda).HasMaxLength(3);
            entity.Property(e => e.TipoOperacion).HasMaxLength(50);
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(getdate())").HasColumnType("datetime");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Movimientos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Transaccion).WithMany(p => p.Movimientos)
                .HasForeignKey(d => d.TransaccionId);
        });

        // Actualizaciones de campos nuevos en las entidades existentes
        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.Property(e => e.NombreUsuario).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<Ofertas>(entity =>
        {
            entity.Property(e => e.MetodosPago).HasMaxLength(255).HasDefaultValue("Wallet interna");
            entity.Property(e => e.MonedaRecibir).HasMaxLength(3).HasDefaultValue("USD");
        });

        modelBuilder.Entity<Transacciones>(entity =>
        {
            entity.Property(e => e.MetodoPagoElegido).HasMaxLength(50).HasDefaultValue("Wallet interna");
        });

        OnModelCreatingPartial(modelBuilder);
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
