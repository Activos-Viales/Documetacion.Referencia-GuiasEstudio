using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>Diccionario, fila «Zona»: clave Id; Nombre obligatorio, hasta 60 caracteres y único.</summary>
public class ZonaConfiguration : IEntityTypeConfiguration<Zona>
{
    public void Configure(EntityTypeBuilder<Zona> builder)
    {
        builder.HasKey(z => z.Id);

        // El número de zona lo da el organismo: la base no lo genera.
        builder.Property(z => z.Id).ValueGeneratedNever();

        builder.Property(z => z.Nombre)
            .IsRequired()
            .HasMaxLength(Zona.LargoMaximoDelNombre);

        builder.HasIndex(z => z.Nombre).IsUnique();
    }
}
