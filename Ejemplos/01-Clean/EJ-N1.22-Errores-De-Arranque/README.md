# EJ-N1.22 · Tres errores de arranque, en Development y en Production

**Qué demuestra.** Qué pasa, y cuándo se nota, si el arranque de la aplicación del alta de tramos (la versión 2 de EJ-N1.21, más quién hizo el alta) tiene uno de estos tres errores:

| Falla | Qué se cambia en `Program.cs` | Tema |
| --- | --- | --- |
| 1 · servicio sin registrar | se comenta `AddSingleton<TramosEnMemoria>()`, que `AltaDeTramo` necesita | T-N1.10.7 (capítulo 7) |
| 2 · Scoped dentro de Singleton | `AltaDeTramo` pasa de `AddScoped` a `AddSingleton`, y pide `UsuarioActual`, que es Scoped | T-N1.10.7 (capítulo 7); la causa, T-N1.3.3 |
| 3 · autorización antes de autenticación | se invierte el orden de `UseAuthentication()` y `UseAuthorization()` | U-N3.4 (capítulo 30) |

`Program.cs` está correcto: cada falla se provoca cambiando una línea, marcada con su comentario («Falla 1», «Falla 2», «Falla 3»), y se repone después. Cada una se corre en los dos entornos, porque `WebApplication.CreateBuilder` valida el contenedor sólo en Development.

**La autenticación es de juguete** (ILUSTRATIVO, no es seguridad): el usuario es lo que diga el encabezado `X-Usuario`. Sirve para ver el orden del pipeline sin tokens; la identidad real es de U-N3.3.

**Datos.** Los de la historia HC-2 del caso de estudio: `ana` da de alta `RN99990040` y `beto`, `RN99990050`; un pedido sin usuario intenta `RN99990060`. ILUSTRATIVOS.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, `curl` y red para el primer restore.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet build EJ-N1.22-Errores-De-Arranque.slnx
cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000
# en otra terminal, desde esta carpeta:
./pedidos.sh
```

Para cada falla: cambiá la línea marcada, compilá y corré otra vez, con `ASPNETCORE_ENVIRONMENT=Development` y con `ASPNETCORE_ENVIRONMENT=Production`.

**Resultado esperado.** Correcto: `ana` y `beto` registran su tramo (201, cada uno con su nombre) y el pedido sin usuario recibe 401. Las tres fallas, con lo que dijo cada entorno, están en `SALIDA.md`.
