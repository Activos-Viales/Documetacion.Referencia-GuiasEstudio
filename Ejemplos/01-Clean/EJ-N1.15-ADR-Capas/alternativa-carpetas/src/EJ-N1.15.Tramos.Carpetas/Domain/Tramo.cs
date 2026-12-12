namespace Tramos.Carpetas.Domain;

// La capa de dominio: no tendría que nombrar nada de Application ni de Infrastructure.
public class Tramo
{
    public Tramo(string codigo)
    {
        Codigo = codigo;
    }

    public string Codigo { get; }
}
