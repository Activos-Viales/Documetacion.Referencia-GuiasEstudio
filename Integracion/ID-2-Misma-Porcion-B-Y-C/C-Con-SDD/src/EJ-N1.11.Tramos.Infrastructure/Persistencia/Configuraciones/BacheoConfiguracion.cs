using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistencia.Configuraciones;

internal sealed class BacheoConfiguracion : IEntityTypeConfiguration<Bacheo>
{
    public void Configure(EntityTypeBuilder<Bacheo> builder)
    {
        builder.ToTable("bacheos");

        builder.HasKey(b => b.Id).HasName("pk_bacheos");
        builder.Property(b => b.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(b => b.Tramo)
            .HasColumnName("tramo_codigo")
            .HasMaxLength(10)
            .HasConversion(TramoConfiguracion.ConversorDeCodigo)
            .IsRequired();
        // Por código y no por id: el bacheo nombra al tramo por su código en todas las respuestas (R-05).
        builder.HasOne<Tramo>()
            .WithMany()
            .HasForeignKey(b => b.Tramo)
            .HasPrincipalKey(t => t.Codigo)
            .HasConstraintName("fk_bacheos_tramos")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.Progresiva).HasColumnName("progresiva").HasPrecision(9, 3);
        // Sin CHECK: el área positiva y su máximo son reglas del Domain; numeric(9,2) igual topea en 9999999,99 (R-17).
        builder.Property(b => b.Area).HasColumnName("area").HasPrecision(9, 2);

        builder.Property(b => b.Estado)
            .HasColumnName("estado")
            .HasMaxLength(20)
            .HasConversion<string>()
            .IsRequired();

        builder.HasIndex(b => new { b.Tramo, b.Progresiva }).HasDatabaseName("ix_bacheos_tramo_progresiva");

        builder.TieneRegistroDeEscritura().TieneRegistroDeModificacion();
    }
}
