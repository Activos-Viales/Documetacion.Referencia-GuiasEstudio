using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Tramos.Demo;

/// <summary>
/// Un destino de registro (logger) para el ejemplo: escribe en la consola, en el momento y en orden, el SQL
/// que EF Core manda a la base. El de consola que trae .NET escribe desde otro hilo, y el SQL podía salir
/// mezclado con los rótulos del programa. Los valores de los parámetros no se muestran ('?'): EF Core los
/// oculta salvo que se active EnableSensitiveDataLogging, que este ejemplo no usa.
/// </summary>
public sealed class SqlEnConsola : ILoggerProvider
{
    public static bool Mostrar { get; set; } = true;

    public ILogger CreateLogger(string categoria) => new Registro(categoria);

    public void Dispose() { }

    private sealed class Registro(string categoria) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel nivel) => nivel != LogLevel.None;

        public void Log<TState>(LogLevel nivel, EventId id, TState estado, Exception? ex,
            Func<TState, Exception?, string> formato)
        {
            if (!Mostrar)
                return;
            var texto = formato(estado, ex).Trim();
            if (categoria == DbLoggerCategory.Database.Command.Name)
                Console.WriteLine($"SQL> {texto.Replace("\n", "\n     ")}");
            else // un aviso o un error de otra categoría: sólo su primera línea, sin la pila
                Console.WriteLine($"{nivel} [{categoria}]: {texto.Split('\n')[0].Trim()}");
        }
    }
}
