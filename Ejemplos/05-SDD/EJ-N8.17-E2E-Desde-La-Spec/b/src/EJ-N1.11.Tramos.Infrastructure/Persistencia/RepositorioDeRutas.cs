using Microsoft.EntityFrameworkCore;
using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.Persistencia.Configuraciones;

namespace Tramos.Infrastructure.Persistencia;

public sealed class RepositorioDeRutas(TramosDbContext contexto) : IRepositorioDeRutas
{
    public Task<bool> ExisteAsync(CodigoDeRuta ruta, CancellationToken cancelacion = default) =>
        contexto.Set<RutaFila>().AnyAsync(r => r.Codigo == ruta, cancelacion);
}
