using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Trazabilidad;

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

        builder.Property(t => t.ProgresivaOrigenKm).HasPrecision(9, 3);
        builder.Property(t => t.ProgresivaDestinoKm).HasPrecision(9, 3);

        // tramo → ruta. Puede faltar mientras el tramo esté incompleto.
        builder.Property<string?>(RutaCodigo).HasMaxLength(Ruta.LargoDelCodigo);
        builder.HasOne<Ruta>()
            .WithMany()
            .HasForeignKey(RutaCodigo)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Trazabilidad: fecha y autor del alta y de la última modificación, en propiedades en la sombra (Tramo no
        // las tiene). Las fechas las genera la base: EF Core no las manda en el INSERT ni en el UPDATE, y las lee
        // de vuelta (RETURNING). Los autores los manda la aplicación (AutorInterceptor) y la base los controla: el
        // disparador de la migración Trazabilidad firma con su propia cuenta a quien no es la aplicación.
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

        // Baja lógica: la marca es del tramo (Domain); el filtro es de aquí. Toda consulta de EF Core sobre tramos
        // lleva «WHERE NOT DadoDeBaja», salvo la que lo apague con IgnoreQueryFilters. El filtro no existe para
        // quien lee la tabla sin EF Core (QGIS). El valor por defecto de la columna sirve a las filas que llegan
        // sin la marca, como un alta desde QGIS.
        builder.Property(t => t.DadoDeBaja).HasDefaultValue(false);
        builder.HasQueryFilter(t => !t.DadoDeBaja);
    }
}
