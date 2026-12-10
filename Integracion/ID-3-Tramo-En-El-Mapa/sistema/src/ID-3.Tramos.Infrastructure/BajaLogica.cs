using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure.Id3;

/// <summary>
/// La baja lógica del tramo en el sistema (U-N2.5, como EJ-N2.11): el tramo dado de baja sale de las consultas y del
/// mapa, pero la fila queda en la base, con el autor y la fecha de la baja.
/// En ID-1 la baja (DarDeBajaTramoHandler, de EJ-N4.20) borra la fila, y la base se lo niega: tramos_app no tiene
/// DELETE. ID-3 no cambia ese caso de uso: le enseña a la persistencia que «borrar un tramo» es marcarlo.
/// La columna "DadoDeBaja" la crea la base (capa-y-reglas.sql de EJ-N9.5); aquí sólo se la nombra en el modelo.
/// </summary>
public static class BajaLogicaDelTramo
{
    public const string Columna = "DadoDeBaja";

    /// <summary>En Program.cs, después de AddInfrastructure: suma al contexto de ID-1 la columna, el filtro y el interceptor.</summary>
    public static IServiceCollection AddBajaLogica(this IServiceCollection servicios)
    {
        servicios.AddScoped<InterceptorDeLaBaja>();
        servicios.ConfigureDbContext<TramosDbContext>((proveedor, opciones) => opciones
            .ReplaceService<IModelCustomizer, ModeloConBajaLogica>()
            .AddInterceptors(proveedor.GetRequiredService<InterceptorDeLaBaja>()));
        return servicios;
    }
}

/// <summary>
/// El modelo de ID-1 más la columna de la baja, como propiedad «en la sombra» (el Tramo de EJ-N4.20 no la tiene), y un
/// filtro global: toda consulta de EF Core sobre tramos lleva «WHERE NOT DadoDeBaja».
/// </summary>
public sealed class ModeloConBajaLogica(ModelCustomizerDependencies dependencias) : RelationalModelCustomizer(dependencias)
{
    public override void Customize(ModelBuilder modelo, DbContext contexto)
    {
        base.Customize(modelo, contexto);
        modelo.Entity<Tramo>(tramo =>
        {
            tramo.Property<bool>(BajaLogicaDelTramo.Columna).HasDefaultValue(false);
            tramo.HasQueryFilter(t => !EF.Property<bool>(t, BajaLogicaDelTramo.Columna));
        });
    }
}

/// <summary>
/// Antes de guardar, cada tramo marcado para borrar pasa a «modificado»: "DadoDeBaja" en true y el autor de la
/// modificación tomado de la sesión, como en toda escritura de la aplicación. La fecha la pone la base.
/// </summary>
public sealed class InterceptorDeLaBaja(IAutorActual autor) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData datos, InterceptionResult<int> resultado)
    {
        Marcar(datos.Context);
        return resultado;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData datos, InterceptionResult<int> resultado, CancellationToken cancelacion = default)
    {
        Marcar(datos.Context);
        return ValueTask.FromResult(resultado);
    }

    private void Marcar(DbContext? contexto)
    {
        if (contexto is null)
            return;

        foreach (var entrada in contexto.ChangeTracker.Entries<Tramo>().Where(e => e.State == EntityState.Deleted).ToList())
        {
            entrada.State = EntityState.Unchanged;          // ya no se borra…
            var baja = entrada.Property<bool>(BajaLogicaDelTramo.Columna);
            baja.CurrentValue = true;                         // …se marca
            baja.IsModified = true;
            var autorDeLaBaja = entrada.Property(ColumnasDeTrazabilidad.AutorDeLaModificacion);
            autorDeLaBaja.CurrentValue = autor.NombreDeCuenta;
            autorDeLaBaja.IsModified = true;
        }
    }
}
