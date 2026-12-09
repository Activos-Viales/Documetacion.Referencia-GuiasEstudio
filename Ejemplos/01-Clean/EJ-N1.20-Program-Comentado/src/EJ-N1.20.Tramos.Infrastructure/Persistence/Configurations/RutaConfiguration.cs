using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Ruta»: clave Codigo (6 caracteres); Nombre obligatorio, hasta 100;
/// pertenece a una zona (ruta → zona), y una zona con rutas no se borra.
/// </summary>
public class RutaConfiguration : IEntityTypeConfiguration<Ruta>
{
    public void Configure(EntityTypeBuilder<Ruta> builder)
    {
        builder.HasKey(r => r.Codigo);

        builder.Property(r => r.Codigo)
            .HasMaxLength(Ruta.LargoDelCodigo)
            .ValueGeneratedNever();

        builder.Property(r => r.Nombre)
            .IsRequired()
            .HasMaxLength(Ruta.LargoMaximoDelNombre);

        builder.Property(r => r.ZonaId).IsRequired();

        // Uno a muchos sin navegaciones: la ruta guarda el número de su zona.
        builder.HasOne<Zona>()
            .WithMany()
            .HasForeignKey(r => r.ZonaId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
