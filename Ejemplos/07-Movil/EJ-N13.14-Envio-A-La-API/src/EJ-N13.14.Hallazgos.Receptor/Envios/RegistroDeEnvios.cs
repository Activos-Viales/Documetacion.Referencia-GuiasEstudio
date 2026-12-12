using Microsoft.EntityFrameworkCore;

namespace Hallazgos.Receptor.Envios;

public enum ResultadoDelRegistro { Nuevo, Repetido, DeOtraIdentidad, OtroCuerpo }

/// <summary>
/// Guarda un envío una sola vez por clave. Con la misma clave, el mismo autor y el mismo cuerpo, es un reenvío:
/// responde lo que ya guardó y no escribe otra fila. Con la misma clave y otro autor, o con otro cuerpo, no es un
/// reenvío: lo rechaza (en el teléfono, un rechazo es carta muerta).
/// </summary>
public class RegistroDeEnvios(EnviosDbContext db, TimeProvider reloj)
{
    public async Task<(ResultadoDelRegistro Resultado, EnvioRecibido Guardado)> RegistrarAsync(
        string clave, string ruta, string autor, string cuerpo, CancellationToken ct)
    {
        // El camino corto: si la clave ya está, no se intenta escribir.
        var existente = await db.Envios.AsNoTracking().SingleOrDefaultAsync(e => e.Clave == clave, ct);

        if (existente is null)
        {
            var nuevo = new EnvioRecibido
            {
                Clave = clave, Ruta = ruta, Autor = autor, Cuerpo = cuerpo, RecibidoEl = reloj.GetUtcNow()
            };
            db.Envios.Add(nuevo);
            try
            {
                await db.SaveChangesAsync(ct);
                return (ResultadoDelRegistro.Nuevo, nuevo);
            }
            catch (DbUpdateException)
            {
                // Otro pedido con la misma clave escribió entre la búsqueda y este INSERT, y el índice único lo frenó.
                // Se lee lo que guardó el otro y se sigue como con un reenvío.
                db.ChangeTracker.Clear();
                existente = await db.Envios.AsNoTracking().SingleAsync(e => e.Clave == clave, ct);
            }
        }

        if (existente.Autor != autor)
            return (ResultadoDelRegistro.DeOtraIdentidad, existente);
        if (existente.Ruta != ruta || existente.Cuerpo != cuerpo)
            return (ResultadoDelRegistro.OtroCuerpo, existente);
        return (ResultadoDelRegistro.Repetido, existente);
    }
}
