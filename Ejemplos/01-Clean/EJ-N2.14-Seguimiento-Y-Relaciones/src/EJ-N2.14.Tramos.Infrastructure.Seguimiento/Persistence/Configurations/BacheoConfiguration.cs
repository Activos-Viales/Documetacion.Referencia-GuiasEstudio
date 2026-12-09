using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario (ILUSTRATIVO), fila «Bacheo»: clave Id; pertenece a un tramo (obligatorio);
/// progresiva en km con tres decimales; área en m² con dos; estado obligatorio.
/// </summary>
public class BacheoConfiguration : IEntityTypeConfiguration<Bacheo>
{
    public void Configure(EntityTypeBuilder<Bacheo> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever(); // lo genera Bacheo.Crear

        builder.Property(b => b.ProgresivaKm).HasPrecision(9, 3);
        builder.Property(b => b.AreaM2).HasPrecision(7, 2);
        builder.Property(b => b.Estado).IsRequired();

        // Uno a muchos: un tramo tiene muchos bacheos; el bacheo guarda TramoId y navega a su Tramo.
        // WithMany() va vacío porque Tramo (EJ-N1.12) no tiene una lista de bacheos, y la cadena no
        // lo cambia. Restrict: un tramo con bacheos no se borra (lo rechaza la base).
        builder.HasOne(b => b.Tramo)
            .WithMany()
            .HasForeignKey(b => b.TramoId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
