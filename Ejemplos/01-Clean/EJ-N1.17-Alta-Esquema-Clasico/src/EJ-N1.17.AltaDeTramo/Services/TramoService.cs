using AltaDeTramo.Data;
using AltaDeTramo.Models;
using Microsoft.EntityFrameworkCore;

namespace AltaDeTramo.Services;

/// <summary>
/// La lógica del alta (BLL): recibe la clase de la tabla, comprueba lo suyo y la guarda con el contexto.
/// </summary>
public class TramoService(TramosContext db)
{
    public async Task<Tramo> Guardar(Tramo tramo, string usuario)
    {
        tramo.Codigo = tramo.Codigo.Trim().ToUpperInvariant();

        if (tramo.ProgresivaDestinoKm <= tramo.ProgresivaOrigenKm)
            throw new InvalidOperationException("La progresiva de destino tiene que ser mayor que la de origen.");

        tramo.RutaCodigo = tramo.Codigo[..6];

        // Para saber si la ruta existe, el servicio le pregunta a la base.
        if (!await db.Rutas.AnyAsync(r => r.Codigo == tramo.RutaCodigo))
            throw new InvalidOperationException($"La ruta {tramo.RutaCodigo} no existe.");

        // Para saber si el código está repetido, también.
        if (await db.Tramos.AnyAsync(t => t.Codigo == tramo.Codigo))
            throw new InvalidOperationException($"Ya existe un tramo con el código {tramo.Codigo}.");

        tramo.Id = Guid.NewGuid();
        tramo.FechaDeCarga = DateTime.UtcNow;
        tramo.CargadoPor = usuario;

        db.Tramos.Add(tramo);
        await db.SaveChangesAsync();
        return tramo;
    }

    public Task<List<Tramo>> Listar() => db.Tramos.OrderBy(t => t.Codigo).ToListAsync();
}
