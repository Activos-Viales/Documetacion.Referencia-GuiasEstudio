using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistencia.Configuraciones;

/// <summary>
/// Fila de la tabla <c>rutas</c>. La ruta no tiene alta propia en esta funcionalidad: existe para que la clave
/// foránea de los tramos la exija (FR-004, R-08).
/// </summary>
internal sealed class RutaFila
{
    public required CodigoDeRuta Codigo { get; init; }
}

internal sealed class RutaConfiguracion : IEntityTypeConfiguration<RutaFila>
{
    /// <summary>
    /// Lo guardado ya está normalizado y validado: si no fuera un código de ruta, la base estaría corrupta.
    /// </summary>
    internal static CodigoDeRuta LeerCodigo(string valor) =>
        CodigoDeRuta.TryCrear(valor, out var ruta)
            ? ruta
            : throw new InvalidOperationException($"La base tiene un código de ruta inválido: «{valor}».");

    internal static readonly ValueConverter<CodigoDeRuta, string> ConversorDeCodigo =
        new(ruta => ruta.Valor, valor => LeerCodigo(valor));

    public void Configure(EntityTypeBuilder<RutaFila> builder)
    {
        builder.ToTable("rutas");

        builder.HasKey(r => r.Codigo).HasName("pk_rutas");
        builder.Property(r => r.Codigo)
            .HasColumnName("codigo")
            .HasMaxLength(6)
            .HasConversion(ConversorDeCodigo)
            .ValueGeneratedNever();
    }
}
