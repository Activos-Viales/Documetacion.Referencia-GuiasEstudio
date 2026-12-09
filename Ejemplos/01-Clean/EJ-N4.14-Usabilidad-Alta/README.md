# EJ-N4.14 · La usabilidad del alta de un tramo: la prueba con un usuario y dos requisitos de accesibilidad que pueden fallar

**Qué demuestra.** Cómo se evalúa la pantalla de alta de un tramo (historia HC-2 del caso) después de construirla, con tres instrumentos que miden cosas distintas:
- **la prueba de una tarea con un usuario de carga** ([`USABILIDAD/Guion.md`](USABILIDAD/Guion.md) y la planilla [`USABILIDAD/Registro.md`](USABILIDAD/Registro.md)): ¿completa el alta sin ayuda? Da la tasa de éxito, y el tiempo en tarea si se quiere comparar con otra versión;
- **la revisión heurística** ([`USABILIDAD/Revision-Heuristica.md`](USABILIDAD/Revision-Heuristica.md)): la pantalla contra las diez heurísticas de Nielsen, sin participantes, con la evidencia de cada fila;
- **dos requisitos de accesibilidad verificables** ([`ACCESIBILIDAD.md`](ACCESIBILIDAD.md)): A11Y-ALTA-1 (WCAG 2.2, 2.1.1, el alta sólo con teclado) y A11Y-ALTA-2 (WCAG 2.2, 3.3.1, el dato rechazado identificado y descrito en texto), cada uno con su prueba y una falla provocada que la prueba detecta.

**Temas.** T-N4.7.1 (heurísticas de Nielsen), T-N4.7.2 (tasa de éxito de tarea), T-N4.7.3 (tiempo en tarea y SUS) y T-N4.7.4 (accesibilidad verificable), en el capítulo de U-N4.7.

**De dónde sale.** Es una copia de EJ-N4.10 (el flujo del alta), con el prefijo cambiado: la misma solución, un proyecto por capa, el panel que nombra sólo `Contracts` y la tarea del alta con su flujo ([`FLU-ALTA-TRAMO.md`](FLU-ALTA-TRAMO.md)). Lo que crece:
- **Cada campo dice dónde está su error.** En `Components/Pages/AltaDeTramo.razor`, cada campo lleva `aria-describedby` hacia su ayuda y hacia el contenedor de su mensaje (`codigo-error`, `superficie-error`, `origen-error`, `destino-error`). El campo rechazado ya llevaba `aria-invalid="true"`, que pone Blazor; ahora el lector de pantalla también puede leer el mensaje al llegar al campo. Nada más cambia en la pantalla: se ve igual.
- **Las pruebas de accesibilidad,** en `tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/`: `Requisitos.cs` escribe cada requisito como una comprobación sobre el HTML, que devuelve la lista de lo que no cumple; `AccesibilidadDelAltaTests` la aplica sin API, y `AccesibilidadContraLaApiTests`, con los rechazos de la API de verdad.
- **Los documentos de la evaluación,** en `USABILIDAD/` y `ACCESIBILIDAD.md`.

**Precondiciones.** Las de EJ-N4.10: el SDK que fija `global.json` en la raíz del repo (10.0.403), o Docker con `mcr.microsoft.com/dotnet/sdk:10.0.403`; para las pruebas con base y con la API, PostgreSQL con PostGIS (`postgis/postgis:18-3.7`). Para la prueba con un usuario: el panel y la API corriendo, un navegador, una persona de carga que no vio la pantalla, y dos practicantes (uno conduce, otro observa).

**Las pruebas que crecen**

| Clase | Qué comprueba |
| --- | --- |
| `Panel.Tests/Accesibilidad/AccesibilidadDelAltaTests` | Sin API. A11Y-ALTA-1: ningún manejador del puntero fuera de un control nativo, ningún control con `tabindex` negativo y cada campo con su etiqueta, en el formulario vacío, después de un rechazo, después del alta y en la barra con el menú abierto; el fondo que cierra el menú tiene su equivalente de teclado. A11Y-ALTA-2: cada 422 y el 400 dejan su campo con `aria-invalid="true"` (y ningún otro), un `aria-describedby` que lleva al texto del error y el aviso con `role="alert"`; al corregir, la marca se va |
| `Panel.Tests/Accesibilidad/AccesibilidadContraLaApiTests` | A11Y-ALTA-2 con la API corriendo aparte (`Api__TramosPruebas`): la ruta que no existe, la progresiva fuera del diccionario, el destino igual al origen y la superficie que falta. Sólo rechazos: no escriben nada. Categoría `Base` |

**Cómo se corre** (desde esta carpeta). Sin base ni API:

```bash
dotnet test EJ-N4.14-Usabilidad-Alta.slnx --filter "Category!=Base"
```

Con base y con la API, como en EJ-N4.10, en tres terminales:

```bash
# 1. la base
docker run --rm --name tramos-pg -e POSTGRES_PASSWORD=guias -p 127.0.0.1:5432:5432 \
  -v tramos-pg:/var/lib/postgresql postgis/postgis:18-3.7
# 2. la semilla y la API (la semilla borra la base «tramos»: correla con la API parada)
export ConnectionStrings__Tramos="Host=127.0.0.1;Port=5432;Username=postgres;Password=guias;Database=tramos"
dotnet run --project tests/EJ-N4.14.Tramos.Semilla
dotnet run --project src/EJ-N4.14.Tramos.WebAPI --urls http://127.0.0.1:5071
# 3. los requisitos de accesibilidad contra la API, y el panel para la prueba con un usuario
Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests --filter "FullyQualifiedName~Accesibilidad"
dotnet run --project src/EJ-N4.14.Tramos.Panel --urls http://127.0.0.1:5081
```

Para la prueba con un usuario se abre `http://127.0.0.1:5081/tramos` y se sigue el guion. Antes de cada sesión, con la API parada, se vuelve a sembrar: la tarea da de alta `RN99990040`, y una segunda sesión lo encontraría repetido.

**Resultado esperado.** Todas las pruebas en verde, con base y con la API. Lo que miró cada prueba de accesibilidad y las dos fallas provocadas (el campo que pierde su `aria-describedby` y el botón que sale del orden del teclado) están en `SALIDA.md`.

**Lo que no se comprobó** (SIN VERIFICAR):
- **La prueba con un usuario no se condujo:** `USABILIDAD/Registro.md` es la planilla vacía. Ninguna tasa de éxito ni tiempo en tarea de este ejemplo sale de una sesión.
- **La accesibilidad en un navegador:** el recorrido con Tab, el orden y la visibilidad del foco, y lo que anuncia un lector de pantalla. Las pruebas leen el HTML que dibuja bUnit y el que manda el servidor.
- **El alta del bacheo,** la otra tarea que nombra el plan para esta prueba, no está en esta copia: su pantalla es de EJ-N4.11. El guion sirve igual, con su historia y sus datos.
