// La clave de la base llega por una variable de entorno, nunca desde el repositorio.
var clave = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");

Console.WriteLine(string.IsNullOrEmpty(clave)
    ? "Falta POSTGRES_PASSWORD: copiá .env.example a .env y completalo."
    : "POSTGRES_PASSWORD está definida (el valor no se muestra).");
