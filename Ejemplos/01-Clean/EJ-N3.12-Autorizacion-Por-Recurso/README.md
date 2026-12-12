# EJ-N3.12 · Autorización por recurso: el tramo va a una ruta de tu zona (opcional, ILUSTRATIVO)

**Qué demuestra.** Una pregunta que el nivel no responde: «¿puede esta cuenta dar de alta **este** tramo?». El nivel 2 alcanza para dar de alta tramos, pero aquí se suma una regla que mira el recurso: cada cuenta de carga trabaja en una zona, y sólo da de alta tramos en las rutas de esa zona. La regla no se puede poner en un `[Authorize]`, porque ese atributo se evalúa antes de la acción y todavía no se sabe a qué ruta va el tramo. La acción lee la zona de la ruta y le pregunta a `IAuthorizationService.AuthorizeAsync`, con el recurso y la política `MismaZona`. Si la respuesta es no, 403.

**ILUSTRATIVO.** El caso de estudio no tiene esta regla: su matriz es por nivel, y ningún documento del caso fija un dueño por registro. La zona de la cuenta es un dato inventado para mostrar la técnica. No forma parte de la aplicación del caso, y los ejemplos que siguen (EJ-N3.15, EJ-N4.12) parten de EJ-N3.11, no de este.

**Tema.** T-N3.4.4 (autorización por recurso), opcional, del capítulo de U-N3.4.

**Es EJ-N3.11 más la regla por recurso.** Esta carpeta es la solución completa en este paso. Es una copia de EJ-N3.11 a la que se suma:

| Se suma | Dónde |
| --- | --- |
| la política `MismaZona` y el reclamo `zona` de la cuenta | `src/EJ-N3.12.Tramos.Contracts/Cuentas/Niveles.cs` |
| el recurso (`ZonaDelRecurso`), el requisito y su manejador: la zona de la cuenta tiene que ser la de la ruta; el administrador no tiene zona y puede en todas | `src/EJ-N3.12.Tramos.WebAPI/Autorizacion/MismaZona.cs` |
| el registro de la política y del manejador | `src/EJ-N3.12.Tramos.WebAPI/Program.cs` |
| en el alta, leer la zona de la ruta y preguntar con el recurso, antes del caso de uso | `src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs` |
| el puerto que da la zona de una ruta, su implementación y su doble | `src/EJ-N3.12.Tramos.Application/IConsultaDeRutas.cs`, `src/EJ-N3.12.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeRutas.cs`, `tests/EJ-N3.12.Tramos.Application.Tests/FakeConsultaDeRutas.cs` |
| la zona como reclamo de la cuenta (`AddClaimAsync`), que viaja en la cookie | `src/EJ-N3.12.Tramos.WebAPI/Cuentas/RolesDeLosNiveles.cs` |
| las cuentas de ejemplo: «carga» en la zona 1 y «carga-sur» en la zona 2 | `src/EJ-N3.12.Tramos.WebAPI/Cuentas/CuentasDeEjemplo.cs` |
| las pruebas: su zona, otra zona, sin zona, el administrador, el nivel 1 y la ruta que no existe | `tests/EJ-N3.12.Tramos.WebAPI.Tests/Api/AutorizacionPorRecursoTests.cs` |

En las pruebas con base, «operador» trabaja en la zona 1. En el conjunto de ejemplo, RN9999 y RN9998 son de la zona 1, y RH0001, de la zona 2.

| Quién | Alta en RN9999 (zona 1) | Alta en RH0001 (zona 2) |
| --- | --- | --- |
| nivel 2, zona 1 | 201 | 403 |
| nivel 2, sin zona | 403 | 403 |
| nivel 4 (sin zona) | 201 | 201 |
| nivel 1 | 403 (por el nivel, antes de mirar la ruta) | 403 |

Si la ruta no existe, no hay recurso que autorizar: responde el caso de uso, con su 422.

**Datos.** Los del conjunto de ejemplo del caso de estudio; las zonas de las cuentas, inventadas. Las cuentas de las pruebas y sus claves se inventan en cada corrida. ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.9.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N3.12-Autorizacion-Por-Recurso.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N3.12-Autorizacion-Por-Recurso.slnx                             # todo, con base
```

**Resultado esperado.** Todo en verde. La falla provocada: si la acción pregunta y no hace caso de la respuesta, la cuenta de la zona 1 da de alta en la zona 2 (201) y la cuenta sin zona también. Todo, con la salida, en `SALIDA.md`.
