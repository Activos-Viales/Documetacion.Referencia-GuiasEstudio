# EJ-N1.2 · De `new` a mano al contenedor, en tres pasos (existente)

**Qué es.** Un ejemplo que ya existe en el repositorio público `hdcm-dev/Lab-Documentos`, en `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Conceptos-DI/`, revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`. No se copia: esta carpeta sólo dice cómo correrlo y guarda su salida.

| Paso | Qué hace `Program.cs` |
| --- | --- |
| `Paso0` | la regla del alta crea con `new` el detalle que usa (un archivo de texto) |
| `Paso1` | la regla pide una interfaz en el constructor y `Program.cs` arma las piezas a mano (línea 1) |
| `Paso2` | `Program.cs` registra las piezas en un `ServiceCollection` (líneas 3 a 5) y el contenedor hace los `new` |

**Temas.** T-N1.10.3 (registrar por tipo, `AddTransient<AltaDeProducto>()`, `Paso2/Program.cs:L5`) y T-N1.10.8 (lo que antes se hacía con `new`), en el capítulo 4.

**Precondiciones.** El SDK 10.0.403, o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el restore de `Paso2` (pide `Microsoft.Extensions.DependencyInjection` 10.0.12, fijado en su propio `.csproj`).

**Cómo se corre** (en un clon del repo, en esa revisión, desde la carpeta `Conceptos-DI/`):

```bash
cd Paso0 && dotnet run; cd ..
cd Paso1 && dotnet run; cd ..
cd Paso2 && dotnet run; cd ..
```

**Resultado esperado.** Los tres pasos guardan el mismo producto y lo muestran. La salida, y la falla de `Paso2` sin un registro, están en `SALIDA.md`.
