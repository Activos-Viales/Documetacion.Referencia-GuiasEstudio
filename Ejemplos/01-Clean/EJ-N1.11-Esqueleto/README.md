# EJ-N1.11 · El esqueleto de Tramos y la regla de dependencia

**Qué demuestra.** La regla de dependencia hecha cumplir por el compilador: seis proyectos, uno por capa, con las referencias permitidas de la tabla de la guía 1. El dominio no puede nombrar Infrastructure; si alguien «lo arregla» con la referencia prohibida, la solución deja de compilar por un ciclo. Muestra también el límite: una referencia prohibida que no forma ciclo (el panel hacia Infrastructure) compila igual, y eso sólo lo detecta una prueba de arquitectura (guía 2).

**Temas.** T-N1.2.1 (capítulo de U-N1.2) y T-N1.6.1 (U-N1.6 lo cita).

**Precondiciones.** El SDK que fija `global.json` en la raíz del repo (10.0.403). No pide base ni red, salvo el primer restore.

**Las referencias** (el panel consume la API, no la referencia: decisión de los ejemplos, K-I.1):

| Proyecto | Referencia a |
| --- | --- |
| `Tramos.Domain` | nada |
| `Tramos.Application` | `Domain` |
| `Tramos.Infrastructure` | `Application` (y `Domain`, por transitividad) |
| `Tramos.Contracts` | nada |
| `Tramos.WebAPI` | `Application`, `Infrastructure` (sólo para registrar servicios), `Contracts` |
| `Tramos.Panel` | `Contracts` |

**Nombres.** El archivo del proyecto lleva el id del ejemplo (`EJ-N1.11.Tramos.Domain.csproj`), para que la solución general no repita nombres; el espacio de nombres y el ensamblado, no (`Tramos.Domain`). Cada proyecto tiene una sola clase, `Capa`, que no es lógica del caso: sirve para ver qué alcanza cada uno.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet build EJ-N1.11-Esqueleto.slnx
dotnet run --project src/EJ-N1.11.Tramos.WebAPI --urls http://127.0.0.1:5080
# en otra terminal:
curl http://127.0.0.1:5080/capas
```

**Resultado esperado.** El build termina con 0 errores, y `/capas` responde `["Domain","Application","Infrastructure","Contracts"]`: la WebAPI alcanza `Domain` sin referenciarlo. Las fallas provocadas, con su salida, están en `SALIDA.md`.
