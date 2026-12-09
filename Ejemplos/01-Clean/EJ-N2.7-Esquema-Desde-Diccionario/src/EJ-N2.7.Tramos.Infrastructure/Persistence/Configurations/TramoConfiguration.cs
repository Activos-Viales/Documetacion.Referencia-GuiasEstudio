using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Tramo»: clave Id; Codigo de 10 caracteres, único y que puede faltar (tramo
/// incompleto); Superficie obligatoria; progresivas en km con tres decimales; pertenece a una ruta
/// (tramo → ruta). La clase Tramo de EJ-N1.12 no cambia por nada de esto.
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

        // Dos tramos no comparten código. El caso de uso ya lo controla (EJ-N1.13); el índice
        // único es la segunda defensa, la que vale también para lo que llega desde QGIS.
        builder.HasIndex(t => t.Codigo).IsUnique();

        builder.Property(t => t.Superficie).IsRequired();

        // Restricción de catálogo: la columna es un entero, y la base acepta sólo los valores del enum
        // Superficie (hoy 1 y 2). Como el índice único, es la defensa que vale también para lo que no pasa
        // por Tramo.Crear, por ejemplo una fila cargada desde QGIS. Los valores se toman del enum, así que
        // un valor nuevo cambia la restricción y la próxima migración lo muestra. Necesita el proveedor
        // relacional (segunda parte); el texto entre comillas es el nombre de la columna en PostgreSQL.
        var superficies = string.Join(", ", Enum.GetValues<Superficie>().Select(s => (int)s));
        builder.ToTable(tabla => tabla.HasCheckConstraint(
            "CK_Tramos_Superficie", $"\"Superficie\" IN ({superficies})"));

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
