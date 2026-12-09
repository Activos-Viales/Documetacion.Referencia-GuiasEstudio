using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Catalogos;

// Las tres tablas del catálogo v1 y sus filas. HasData pone las filas en el modelo: al generar la migración,
// EF Core las escribe como operaciones de datos (InsertData), y desde ahí viajan con la migración por
// cualquier vía (dotnet ef database update, MigrateAsync o el script SQL).
//
// La clave se fija a mano (ValueGeneratedNever): HasData la exige aunque la base pudiera generarla.

/// <summary>Catálogo de superficie: una fila por cada valor del enum Superficie del dominio.</summary>
public class ValorDeSuperficieConfiguration : IEntityTypeConfiguration<ValorDeSuperficie>
{
    public void Configure(EntityTypeBuilder<ValorDeSuperficie> builder)
    {
        builder.ToTable("Superficies");
        builder.HasKey(v => v.Codigo);
        builder.Property(v => v.Codigo).ValueGeneratedNever();
        builder.Property(v => v.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(v => v.Descripcion).IsRequired().HasMaxLength(100);

        // Las filas salen del enum: si el dominio suma un valor, la próxima migración suma su fila.
        builder.HasData(Enum.GetValues<Superficie>().Select(s => new ValorDeSuperficie
        {
            Codigo = s,
            Nombre = s.ToString(),
            Descripcion = s switch
            {
                Superficie.Pavimentada => "Tramo con calzada pavimentada",
                Superficie.NoPavimentada => "Tramo sin pavimentar",
                _ => throw new InvalidOperationException($"Falta la descripción de la superficie {s}."),
            },
        }));
    }
}

/// <summary>Catálogo de estado del bacheo: una fila por cada valor del enum EstadoDeBacheo del dominio.</summary>
public class ValorDeEstadoDeBacheoConfiguration : IEntityTypeConfiguration<ValorDeEstadoDeBacheo>
{
    public void Configure(EntityTypeBuilder<ValorDeEstadoDeBacheo> builder)
    {
        builder.ToTable("EstadosDeBacheo");
        builder.HasKey(v => v.Codigo);
        builder.Property(v => v.Codigo).ValueGeneratedNever();
        builder.Property(v => v.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(v => v.Descripcion).IsRequired().HasMaxLength(100);

        builder.HasData(Enum.GetValues<EstadoDeBacheo>().Select(e => new ValorDeEstadoDeBacheo
        {
            Codigo = e,
            Nombre = e.ToString(),
            Descripcion = e switch
            {
                EstadoDeBacheo.Detectado => "Registrado, sin reparar",
                EstadoDeBacheo.Reparado => "Registrado como reparado",
                _ => throw new InvalidOperationException($"Falta la descripción del estado {e}."),
            },
        }));
    }
}

/// <summary>Catálogo de tipos de activo: los seis del caso, en su orden. No tiene enum en el dominio.</summary>
public class TipoDeActivoConfiguration : IEntityTypeConfiguration<TipoDeActivo>
{
    public void Configure(EntityTypeBuilder<TipoDeActivo> builder)
    {
        builder.ToTable("TiposDeActivo");
        builder.HasKey(t => t.Codigo);
        builder.Property(t => t.Codigo).ValueGeneratedNever();
        builder.Property(t => t.Nombre).IsRequired().HasMaxLength(60);
        builder.Property(t => t.Naturaleza).HasMaxLength(10);

        builder.HasData(
            new TipoDeActivo { Codigo = 1, Nombre = "Bacheo o daño de pavimento", Naturaleza = "Puntual" },
            new TipoDeActivo { Codigo = 2, Nombre = "Señal horizontal", Naturaleza = "Lineal" },
            new TipoDeActivo { Codigo = 3, Nombre = "Señal vertical", Naturaleza = "Puntual" },
            new TipoDeActivo { Codigo = 4, Nombre = "Banquina", Naturaleza = "Lineal" },
            new TipoDeActivo { Codigo = 5, Nombre = "Alcantarilla", Naturaleza = null },
            new TipoDeActivo { Codigo = 6, Nombre = "Defensa", Naturaleza = null });
    }
}
