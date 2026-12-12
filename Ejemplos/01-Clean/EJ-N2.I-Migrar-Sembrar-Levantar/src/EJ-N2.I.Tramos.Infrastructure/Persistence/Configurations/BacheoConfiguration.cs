using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Catalogos;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Bacheo»: clave Id; pertenece a un tramo (obligatorio, y un tramo con bacheos no se
/// borra); progresiva en km con tres decimales; área en m² con dos; estado obligatorio.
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

        // Catálogo cerrado: el estado es el código de una fila de EstadosDeBacheo. Un valor que no está en la
        // lista lo rechaza la base, también si llega por fuera de la aplicación. Restrict: un estado en uso no
        // se borra del catálogo.
        builder.HasOne<ValorDeEstadoDeBacheo>()
            .WithMany()
            .HasForeignKey(b => b.Estado)
            .OnDelete(DeleteBehavior.Restrict);

        // Uno a muchos: un tramo tiene muchos bacheos; el bacheo guarda TramoId y navega a su Tramo.
        // WithMany() va vacío porque Tramo no tiene una lista de bacheos, y este paso no se la agrega.
        // Restrict: un tramo con bacheos no se borra (lo rechaza la base).
        builder.HasOne(b => b.Tramo)
            .WithMany()
            .HasForeignKey(b => b.TramoId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
