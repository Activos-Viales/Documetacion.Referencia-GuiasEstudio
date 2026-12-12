using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Application;

namespace Tramos.Infrastructure.Persistencia;

/// <summary>
/// El único punto que asigna la fecha y el autor de una escritura (constitución VII, R-10; 002 R-07). Recorre las
/// entradas de los tipos marcados con <see cref="RegistroDeEscritura.TieneRegistroDeEscritura{T}"/> y les pone la hora
/// del reloj del servidor y el identificador de la persona autenticada: a las agregadas, en el alta; a las modificadas,
/// en la modificación (sólo si el tipo tiene <see cref="RegistroDeEscritura.TieneRegistroDeModificacion{T}"/>).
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

        // El cambio de área o de estado se hace sobre la entidad seguida: se detecta antes de recorrer (002 R-07).
        contexto.ChangeTracker.DetectChanges();

        var escritas = contexto.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified
                        && e.Metadata.FindAnnotation(RegistroDeEscritura.Marca) is not null)
            .ToList();
        if (escritas.Count == 0)
            return;

        // Sin autor no hay escritura: la API corta antes con 401, pero si aun así llegara vacío no se guarda nada.
        var autor = usuario.Identificador;
        if (string.IsNullOrWhiteSpace(autor))
            throw new InvalidOperationException("No se puede escribir sin un usuario identificado: el autor está vacío.");

        // timestamptz guarda microsegundos: se trunca acá para que la respuesta del alta o de la modificación muestre
        // la misma fecha que después devuelve la consulta.
        var ahora = reloj.GetUtcNow();
        ahora = ahora.AddTicks(-(ahora.Ticks % 10));
        foreach (var entrada in escritas)
        {
            if (entrada.State == EntityState.Added)
            {
                // La modificación queda nula: el alta no es una modificación (CA-1.2).
                entrada.Property(RegistroDeEscritura.FechaAlta).CurrentValue = ahora;
                entrada.Property(RegistroDeEscritura.AutorAlta).CurrentValue = autor;
            }
            else if (entrada.Metadata.FindAnnotation(RegistroDeEscritura.MarcaDeModificacion) is null)
            {
                // No hay escritura sin registro: un tipo sin columnas de modificación (hoy, el tramo) no se modifica.
                throw new InvalidOperationException(
                    $"{entrada.Metadata.DisplayName()} no tiene registro de modificación: no se puede modificar.");
            }
            else
            {
                // La fecha y el autor del alta no se tocan (CA-4.2, CA-5.2).
                entrada.Property(RegistroDeEscritura.FechaModificacion).CurrentValue = ahora;
                entrada.Property(RegistroDeEscritura.AutorModificacion).CurrentValue = autor;
            }
        }
    }
}

/// <summary>
/// Propiedades sombra de fecha y autor del alta y de la última modificación, configuradas una sola vez para cada tipo
/// que las lleve.
/// </summary>
public static class RegistroDeEscritura
{
    internal const string Marca = "Tramos:RegistroDeEscritura";
    internal const string FechaAlta = "FechaAlta";
    internal const string AutorAlta = "AutorAlta";

    internal const string MarcaDeModificacion = "Tramos:RegistroDeModificacion";
    internal const string FechaModificacion = "FechaModificacion";
    internal const string AutorModificacion = "AutorModificacion";

    public static EntityTypeBuilder<T> TieneRegistroDeEscritura<T>(this EntityTypeBuilder<T> builder) where T : class
    {
        builder.HasAnnotation(Marca, true);
        builder.Property<DateTimeOffset>(FechaAlta).HasColumnName("fecha_alta").HasColumnType("timestamptz").IsRequired();
        builder.Property<string>(AutorAlta).HasColumnName("autor_alta").HasMaxLength(200).IsRequired();
        return builder;
    }

    /// <summary>
    /// Fecha y autor de la última modificación, nulos hasta la primera modificación aceptada. Sólo para tipos que
    /// también tienen <see cref="TieneRegistroDeEscritura{T}"/>.
    /// </summary>
    public static EntityTypeBuilder<T> TieneRegistroDeModificacion<T>(this EntityTypeBuilder<T> builder) where T : class
    {
        builder.HasAnnotation(MarcaDeModificacion, true);
        builder.Property<DateTimeOffset?>(FechaModificacion).HasColumnName("fecha_modificacion").HasColumnType("timestamptz");
        builder.Property<string>(AutorModificacion).HasColumnName("autor_modificacion").HasMaxLength(200).IsRequired(false);
        return builder;
    }
}
