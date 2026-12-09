using System.Reflection;
using Tramos.Carpetas.Domain;

namespace Tramos.Carpetas.Tests;

// Con las capas como carpetas, el compilador no hace cumplir la regla de dependencia:
// la vigila esta prueba. Mira la firma de cada tipo del dominio (campos, propiedades,
// parámetros y valores de retorno) y falla si alguna nombra un tipo de Application o
// de Infrastructure. Lo que no está en una firma, por ejemplo una variable dentro de
// un método, esta prueba no lo ve.
public class ArquitecturaTests
{
    private const BindingFlags Todos =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [Test]
    public void El_dominio_no_nombra_Application_ni_Infrastructure()
    {
        var ensamblado = typeof(Tramo).Assembly;
        var delDominio = ensamblado.GetTypes()
            .Where(t => t.Namespace == "Tramos.Carpetas.Domain");

        var prohibidos = new List<string>();
        foreach (var tipo in delDominio)
        {
            foreach (var usado in TiposEnLaFirma(tipo))
            {
                var espacio = usado.Namespace ?? "";
                if (espacio.StartsWith("Tramos.Carpetas.Application") ||
                    espacio.StartsWith("Tramos.Carpetas.Infrastructure"))
                {
                    prohibidos.Add($"{tipo.Name} -> {usado.FullName}");
                }
            }
        }

        Assert.That(prohibidos, Is.Empty);
    }

    private static IEnumerable<Type> TiposEnLaFirma(Type tipo)
    {
        foreach (var campo in tipo.GetFields(Todos))
            yield return campo.FieldType;
        foreach (var propiedad in tipo.GetProperties(Todos))
            yield return propiedad.PropertyType;
        foreach (var metodo in tipo.GetMethods(Todos))
        {
            yield return metodo.ReturnType;
            foreach (var parametro in metodo.GetParameters())
                yield return parametro.ParameterType;
        }
        foreach (var constructor in tipo.GetConstructors(Todos))
            foreach (var parametro in constructor.GetParameters())
                yield return parametro.ParameterType;
    }
}
