using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Application;

namespace Tramos.Infrastructure.Persistencia;

/// <summary>
/// El único punto que asigna la fecha y el autor de una escritura (constitución VII, R-10). Recorre las entradas
/// agregadas de los tipos marcados con <see cref="RegistroDeEscritura.TieneRegistroDeEscritura{T}"/> y les pone
/// la hora del reloj del servidor y el identificador de la persona autenticada.
/// </summary>
public sealed class RegistroDeEscrituraInterceptor(TimeProvider reloj, IUsuarioActual usuario) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Registrar(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Registrar(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void Registrar(DbContext? contexto)
    {
        if (contexto is null)
            return;

        var agregadas = contexto.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added && e.Metadata.FindAnnotation(RegistroDeEscritura.Marca) is not null)
            .ToList();
        if (agregadas.Count == 0)
            return;

        // Sin autor no hay escritura: la API corta antes con 401, pero si aun así llegara vacío no se guarda nada.
        var autor = usuario.Identificador;
        if (string.IsNullOrWhiteSpace(autor))
            throw new InvalidOperationException("No se puede escribir sin un usuario identificado: el autor está vacío.");

        var ahora = reloj.GetUtcNow();
        foreach (var entrada in agregadas)
        {
            entrada.Property(RegistroDeEscritura.FechaAlta).CurrentValue = ahora;
            entrada.Property(RegistroDeEscritura.AutorAlta).CurrentValue = autor;
        }
    }
}

/// <summary>
/// Propiedades sombra de fecha y autor del alta, configuradas una sola vez para cada tipo que las lleve.
/// </summary>
public static class RegistroDeEscritura
{
    internal const string Marca = "Tramos:RegistroDeEscritura";
    internal const string FechaAlta = "FechaAlta";
    internal const string AutorAlta = "AutorAlta";

    public static EntityTypeBuilder<T> TieneRegistroDeEscritura<T>(this EntityTypeBuilder<T> builder) where T : class
    {
        builder.HasAnnotation(Marca, true);
        builder.Property<DateTimeOffset>(FechaAlta).HasColumnName("fecha_alta").HasColumnType("timestamptz").IsRequired();
        builder.Property<string>(AutorAlta).HasColumnName("autor_alta").HasMaxLength(200).IsRequired();
        return builder;
    }
}
