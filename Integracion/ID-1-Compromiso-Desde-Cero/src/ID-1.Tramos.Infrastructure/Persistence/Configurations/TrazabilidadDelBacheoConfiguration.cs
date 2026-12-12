using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Propio de ID-1 (I4, HC-8): las cuatro columnas de la trazabilidad, ahora en el bacheo, iguales a las del tramo
/// (TramoConfiguration de EJ-N3.15): en la sombra, con las fechas generadas por la base y los autores obligatorios.
/// Es una configuración más de Bacheo: el contexto aplica todas las del ensamblado, y ésta se suma a la de la tabla,
/// que no cambia.
/// </summary>
public class TrazabilidadDelBacheoConfiguration : IEntityTypeConfiguration<Bacheo>
{
    public void Configure(EntityTypeBuilder<Bacheo> builder)
    {
        builder.Property<DateTimeOffset>(ColumnasDeTrazabilidad.FechaDeAlta)
            .HasDefaultValueSql("now()")
            .ValueGeneratedOnAdd();
        builder.Property<DateTimeOffset>(ColumnasDeTrazabilidad.FechaDeModificacion)
            .HasDefaultValueSql("now()")
            .ValueGeneratedOnAddOrUpdate();
        builder.Property<string>(ColumnasDeTrazabilidad.AutorDelAlta)
            .HasMaxLength(ColumnasDeTrazabilidad.LargoDelAutor)
            .IsRequired();
        builder.Property<string>(ColumnasDeTrazabilidad.AutorDeLaModificacion)
            .HasMaxLength(ColumnasDeTrazabilidad.LargoDelAutor)
            .IsRequired();
    }
}
