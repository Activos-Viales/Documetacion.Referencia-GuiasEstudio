# EJ-N1.11 · El esqueleto de Tramos y la regla de dependencia

**Qué demuestra.** La regla de dependencia hecha cumplir por el compilador: cinco proyectos, uno por capa, con las referencias permitidas de la tabla de la guía 1, un proyecto de pruebas por capa y el panel, una aplicación aparte que comparte con la API sólo `Contracts`. El dominio no puede nombrar Infrastructure; si alguien «lo arregla» con la referencia prohibida, la solución deja de compilar por un ciclo. Muestra también el límite: una referencia prohibida que no forma ciclo (Domain hacia Contracts) compila igual, y la detecta la prueba de la capa, no el compilador.

**Temas.** T-N1.2.1 (capítulo de U-N1.2) y T-N1.6.1 (U-N1.6 lo cita). Es la base de la cadena de la guía 1: EJ-N1.12, EJ-N1.13 y los siguientes son copias de esta solución que crecen.

**Precondiciones.** El SDK que fija `global.json` en la raíz del repo (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. No pide base; pide red para el primer restore.

**Las referencias** (el panel es otra aplicación: consume la API por HTTP y comparte con ella sólo `Contracts`):

| Proyecto | Referencia a |
| --- | --- |
| `Tramos.Domain` | nada |
| `Tramos.Application` | `Domain` |
| `Tramos.Infrastructure` | `Application` (y `Domain`, por transitividad) |
| `Tramos.Contracts` | nada |
| `Tramos.WebAPI` | `Application`, `Infrastructure` (sólo para registrar servicios), `Contracts` |
| `Tramos.Panel` | `Contracts` |

**Las pruebas, una por capa** (`tests/`): cada una mira, en lo compilado, qué ensamblados nombra su capa.

| Proyecto de pruebas | Qué comprueba |
| --- | --- |
| `Tramos.Domain.Tests` | el dominio sólo usa la biblioteca base de .NET (`System.*`) |
| `Tramos.Application.Tests` | de las capas, Application sólo nombra `Domain` |
| `Tramos.Infrastructure.Tests` | de las capas, Infrastructure sólo nombra `Application` y `Domain` |
| `Tramos.WebAPI.Tests` | `/capas` responde las cuatro capas (la API corre dentro de la prueba) y `Contracts` no nombra ninguna capa |

**Nombres.** El archivo del proyecto lleva el id del ejemplo (`EJ-N1.11.Tramos.Domain.csproj`), para que la solución general no repita nombres; el espacio de nombres y el ensamblado, no (`Tramos.Domain`). Así el mismo código se reconoce en cada paso de la cadena. Cada proyecto de capa tiene una sola clase, `Capa`, que no es lógica del caso: sirve para ver qué alcanza cada uno. El panel es la plantilla vacía de Blazor (`dotnet new blazor --empty --interactivity Server`): todavía no pide nada a la API; lo hacen los ejemplos del panel de la guía 1, que crecen desde EJ-N3.16.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N1.11-Esqueleto.slnx
dotnet run --project src/EJ-N1.11.Tramos.WebAPI --urls http://127.0.0.1:5080
# en otra terminal:
dotnet run --project src/EJ-N1.11.Tramos.Panel --urls http://127.0.0.1:5081
# en una tercera:
curl http://127.0.0.1:5080/capas
curl http://127.0.0.1:5081/
```

**Resultado esperado.** Las cinco pruebas en verde, y `/capas` responde `["Domain","Application","Infrastructure","Contracts"]`: la WebAPI alcanza `Domain` sin referenciarlo. El panel responde su página de inicio. Las fallas provocadas, con su salida, están en `SALIDA.md`.
