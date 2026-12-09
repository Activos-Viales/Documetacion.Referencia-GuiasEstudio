# EJ-N2.13 · EnsureCreated y después migrar: los dos caminos no se mezclan

**Qué demuestra.** Contraejemplo. Una base creada desde el modelo con `EnsureCreated` tiene las tablas, pero no el historial de migraciones: para EF Core la migración `Inicial` sigue pendiente, y al aplicarla (`MigrateAsync` o `dotnet ef database update`) la base responde **42P07**, `relation "Zonas" already exists`. Al revés, con la base migrada, `EnsureCreated` no hace nada.

**Tema.** T-N2.3.3, «Lo que no se hace» (esencial). Capítulo de U-N2.3.

**De dónde sale.** Es una copia de EJ-N2.7 completo (las dos partes), con la misma migración `Inicial`. Se suma una clase de pruebas:

| Se suma | Dónde |
| --- | --- |
| `EnsureCreatedYMigrarTests`: la mezcla, que falla con 42P07, y el orden inverso, que no crea nada (categoría `Base`) | `tests/EJ-N2.13.Tramos.Infrastructure.Tests/ConBase/EnsureCreatedYMigrarTests.cs` |

**Precondiciones.** Las de EJ-N2.7, segunda parte: el SDK de `global.json` (10.0.403) o Docker con `mcr.microsoft.com/dotnet/sdk:10.0.403`; una base `postgis/postgis:18-3.7`; la variable `ConnectionStrings__TramosPruebas`, nunca en el repositorio.

**Cómo se corre** (desde esta carpeta; los contenedores, en `SALIDA.md`):

```bash
dotnet tool restore
dotnet test tests/EJ-N2.13.Tramos.Infrastructure.Tests --filter "FullyQualifiedName~EnsureCreatedYMigrar" \
  --logger "console;verbosity=detailed"

# la base que deja la primera prueba, mirada con la herramienta
dotnet test tests/EJ-N2.13.Tramos.Infrastructure.Tests --filter "Name~Falla_EnsureCreated"
P="--project src/EJ-N2.13.Tramos.Infrastructure --startup-project src/EJ-N2.13.Tramos.WebAPI"
dotnet ef migrations list $P --connection "$ConnectionStrings__TramosPruebas"     # Inicial (Pending)
dotnet ef database update $P --connection "$ConnectionStrings__TramosPruebas"     # 42P07
```

**Resultado esperado.** Con base, 69 pruebas en verde: 36 en `Domain`, 8 en `Application`, 23 en `Infrastructure` y 2 en `WebAPI`. Sin la variable, las de la categoría `Base` quedan ignoradas. `dotnet ef database update` sobre la base creada desde el modelo sale con 1. La salida completa está en `SALIDA.md`.
