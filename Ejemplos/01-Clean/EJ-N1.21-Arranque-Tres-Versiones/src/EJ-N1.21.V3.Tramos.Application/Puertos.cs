using Tramos.Domain;

namespace Tramos.Application;

// Lo que el alta necesita de afuera, dicho como interfaz. Lo implementa Infrastructure.
public interface ITramoRepository
{
    bool Existe(string codigo);
    void Agregar(Tramo tramo);
    IReadOnlyList<Tramo> Todos();
}

public interface IConsultaDeRutas
{
    bool Existe(string ruta);
}
