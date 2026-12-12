using Tramos.Carpetas.Domain;

namespace Tramos.Carpetas.Application;

// Lo que la aplicación necesita para guardar un tramo, sin decir cómo.
public interface IRepositorioDeTramos
{
    void Guardar(Tramo tramo);

    int Cantidad();
}
