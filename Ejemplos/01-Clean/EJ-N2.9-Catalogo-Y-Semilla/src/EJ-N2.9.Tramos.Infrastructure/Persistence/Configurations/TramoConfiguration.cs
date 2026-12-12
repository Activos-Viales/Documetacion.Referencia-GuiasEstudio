using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Catalogos;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Tramo»: clave Id; Codigo de 10 caracteres, único y que puede faltar (tramo
/// incompleto); Superficie obligatoria; progresivas en km con tres decimales; pertenece a una ruta
/// (tramo → ruta). La clase Tramo no cambia por nada de esto: el mapeo vive aquí, en Infrastructure.
/// </summary>
public class TramoConfiguration : IEntityTypeConfiguration<Tramo>
{
    /// <summary>
    /// La clave foránea hacia la ruta. Tramo no tiene esa propiedad: es una propiedad «en la
    /// sombra» (shadow), que existe en el modelo y no en la clase. Su valor sale del código.
    /// </summary>
    public const string RutaCodigo = "RutaCodigo";

    public void Configure(EntityTypeBuilder<Tramo> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever(); // lo genera Tramo.Crear

        // CodigoDeTramo es un objeto de valor: se guarda su texto y se reconstruye con Crear,
        // que vuelve a comprobar el formato. Si el valor es nulo (tramo incompleto), queda nulo.
        builder.Property(t => t.Codigo)
            .HasConversion(
                codigo => codigo!.Valor,
                valor => CodigoDeTramo.Crear(valor))
            .HasMaxLength(10)
            .IsRequired(false);

        // Dos tramos no comparten código. El caso de uso ya lo controla (el alta); el índice
        // único es la segunda defensa, la que vale también para lo que llega desde QGIS.
        builder.HasIndex(t => t.Codigo).IsUnique();

        // Obligatoria, y sólo con los valores del catálogo. La restricción vive en la tabla: también la
        // cumple una fila que llega por fuera de la aplicación (QGIS). El texto entre comillas es el
        // nombre de la columna en PostgreSQL.
        builder.Property(t => t.Superficie).IsRequired();
        var superficies = string.Join(", ", Enum.GetValues<Superficie>().Select(s => (int)s));
        builder.ToTable(tabla => tabla.HasCheckConstraint(
            "CK_Tramos_Superficie", $"\"Superficie\" IN ({superficies})"));

        // La superficie, además, apunta a su fila del catálogo (tabla Superficies, EJ-N2.9): la base tiene la
        // lista con sus nombres. La restricción de arriba ya estaba desde Inicial y queda.
        builder.HasOne<ValorDeSuperficie>()
            .WithMany()
            .HasForeignKey(t => t.Superficie)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.ProgresivaOrigenKm).HasPrecision(9, 3);
        builder.Property(t => t.ProgresivaDestinoKm).HasPrecision(9, 3);

        // tramo → ruta. Puede faltar mientras el tramo esté incompleto.
        builder.Property<string?>(RutaCodigo).HasMaxLength(Ruta.LargoDelCodigo);
        builder.HasOne<Ruta>()
            .WithMany()
            .HasForeignKey(RutaCodigo)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
