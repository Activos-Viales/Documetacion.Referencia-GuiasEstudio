using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LineaBase.Datos;

public partial class TramosContext : DbContext
{
    public TramosContext(DbContextOptions<TramosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ruta> Rutas { get; set; }

    public virtual DbSet<Tramo> Tramos { get; set; }

    public virtual DbSet<TramosPorRutum> TramosPorRuta { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ruta>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("rutas_pkey");

            entity.ToTable("rutas");

            entity.Property(e => e.Codigo)
                .HasMaxLength(6)
                .HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tramo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tramos_pkey");

            entity.ToTable("tramos");

            entity.HasIndex(e => e.Codigo, "ix_tramos_codigo").IsUnique();

            entity.HasIndex(e => e.RutaCodigo, "ix_tramos_ruta_codigo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AnchoM)
                .HasPrecision(4, 1)
                .HasColumnName("ancho_m");
            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .HasColumnName("codigo");
            entity.Property(e => e.KmFin)
                .HasPrecision(7, 3)
                .HasColumnName("km_fin");
            entity.Property(e => e.KmInicio)
                .HasPrecision(7, 3)
                .HasColumnName("km_inicio");
            entity.Property(e => e.RutaCodigo)
                .HasMaxLength(6)
                .HasColumnName("ruta_codigo");
            entity.Property(e => e.Superficie)
                .HasMaxLength(12)
                .HasColumnName("superficie");

            entity.HasOne(d => d.RutaCodigoNavigation).WithMany(p => p.Tramos)
                .HasForeignKey(d => d.RutaCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tramos_ruta_codigo_fkey");
        });

        modelBuilder.Entity<TramosPorRutum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("tramos_por_ruta");

            entity.Property(e => e.Codigo)
                .HasMaxLength(6)
                .HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .HasColumnName("nombre");
            entity.Property(e => e.Tramos).HasColumnName("tramos");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
