using System.Data.Common;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Tramos.Infrastructure.Tests.Seguimiento;

/// <summary>
/// Anota cada comando que EF Core manda a la base y lo imprime en la salida de la prueba, con el valor de sus
/// parámetros. Se engancha al armar las opciones del contexto, con LogTo(Filtro, Registrar).
/// </summary>
public class RegistroDeSql
{
    private readonly List<string> _comandos = [];

    /// <summary>Si es false, no anota ni imprime: sirve para preparar datos sin llenar la salida.</summary>
    public bool Mostrar { get; set; } = true;

    /// <summary>El texto de cada comando anotado desde la última llamada a Limpiar.</summary>
    public IReadOnlyList<string> Comandos => _comandos;

    public void Limpiar() => _comandos.Clear();

    public bool Filtro(EventId id, LogLevel nivel) =>
        Mostrar && (id == RelationalEventId.CommandExecuted || id == RelationalEventId.CommandError);

    public void Registrar(EventData datos)
    {
        if (datos is not CommandEndEventData fin)
            return;

        var texto = fin.Command.CommandText.Trim();
        _comandos.Add(texto);

        var rotulo = datos is CommandErrorEventData ? "SQL (falló)>" : "SQL>";
        TestContext.Out.WriteLine($"{rotulo} {texto.Replace("\n", "\n     ")}");
        foreach (DbParameter p in fin.Command.Parameters)
            TestContext.Out.WriteLine($"     {p.ParameterName} = {Valor(p.Value)}");
    }

    private static string Valor(object? v) => v switch
    {
        null or DBNull => "NULL",
        string s => $"'{s}'",
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => v.ToString() ?? "",
    };
}
