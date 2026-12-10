using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistencia.Configuraciones;

internal sealed class TramoConfiguracion : IEntityTypeConfiguration<Tramo>
{
    /// <summary>Lo guardado ya está normalizado y validado: si no fuera un código de tramo, la base estaría corrupta.</summary>
    internal static CodigoDeTramo LeerCodigo(string valor) =>
        CodigoDeTramo.TryCrear(valor, out var codigo, out _)
            ? codigo
            : throw new InvalidOperationException($"La base tiene un código de tramo inválido: «{valor}».");

    internal static readonly ValueConverter<CodigoDeTramo, string> ConversorDeCodigo =
        new(codigo => codigo.Valor, valor => LeerCodigo(valor));

    public void Configure(EntityTypeBuilder<Tramo> builder)
    {
        builder.ToTable("tramos");

        builder.HasKey(t => t.Id).HasName("pk_tramos");
        builder.Property(t => t.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(t => t.Codigo)
            .HasColumnName("codigo")
            .HasMaxLength(10)
            .HasConversion(ConversorDeCodigo)
            .IsRequired();
        // El código se guarda normalizado en mayúsculas: una unicidad común alcanza para «sin distinguir mayúsculas»
        // (R-07). Es restricción única (clave alternativa) y no índice para que fk_bacheos_tramos la referencie; el
        // nombre es el mismo, así que el error 23505 que atrapa RepositorioDeTramos no cambia (002 R-05).
        builder.HasAlternateKey(t => t.Codigo).HasName("ux_tramos_codigo");

        builder.Property(t => t.Ruta)
            .HasColumnName("ruta_codigo")
            .HasMaxLength(6)
            .HasConversion(RutaConfiguracion.ConversorDeCodigo)
            .IsRequired();
        builder.HasOne<RutaFila>()
            .WithMany()
            .HasForeignKey(t => t.Ruta)
            .HasPrincipalKey(r => r.Codigo)
            .HasConstraintName("fk_tramos_rutas")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.Superficie)
            .HasColumnName("superficie")
            .HasMaxLength(20)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(t => t.ProgresivaInicial).HasColumnName("progresiva_inicial").HasPrecision(9, 3);
        builder.Property(t => t.ProgresivaFinal).HasColumnName("progresiva_final").HasPrecision(9, 3);
        builder.HasIndex(t => new { t.Ruta, t.ProgresivaInicial }).HasDatabaseName("ix_tramos_ruta_progresiva");

        builder.TieneRegistroDeEscritura();
    }
}
