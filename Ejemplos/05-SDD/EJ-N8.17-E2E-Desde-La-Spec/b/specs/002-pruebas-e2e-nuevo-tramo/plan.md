# Implementation Plan: Pruebas de punta a punta de la pantalla «Nuevo tramo»

**Branch**: `002-pruebas-e2e-nuevo-tramo` | **Date**: 2026-12-09 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/002-pruebas-e2e-nuevo-tramo/spec.md`

**Note**: plan generado sin interfaz interactiva. Lo que fijó el pedido del plan (proyecto,
paquetes, navegador remoto, variables, forma de los casos, ruta y tokens) se tomó tal cual; lo
demás se decidió eligiendo la opción más simple que cumple la spec y la constitución, y está en
[research.md](research.md) (E-01 a E-16). Tres puntos del pedido se apartan de la letra de la
spec: ver [Desvíos de la spec](#desvíos-de-la-spec).

## Summary

Una batería de nueve pruebas de punta a punta que demuestra, desde un navegador real, que la
pantalla «Nuevo tramo» del panel cumple los criterios de la 001: alta válida (confirmada y visible
en la ruta, con el código normalizado), errores de forma junto al campo, varias reglas juntas,
código existente y usuario de consulta sin permiso. Sin el sistema levantado, cada caso queda
ignorado con el motivo.

Enfoque técnico: un proyecto NUnit nuevo, `tests/EJ-N1.11.Tramos.E2E`, en la solución, que no
referencia ningún proyecto del sistema. Se conecta con `Microsoft.Playwright` 1.62.0 a un servidor
de Playwright que corre en otro contenedor (`mcr.microsoft.com/playwright:v1.62.1-noble`), maneja
el panel como la persona (etiquetas, roles y nombres; todo por el menú) y espera el primer dibujo
del circuito de Blazor antes de tocar nada. Usa la API por HTTP sólo para preparar: tokens de
`POST /desarrollo/tokens` y la lista de códigos ya ocupados en `RN9999`, para elegir códigos libres
en cada corrida. No cambia el sistema.

## Technical Context

**Language/Version**: C# sobre .NET 10 (`net10.0`), SDK `10.0.403` de `global.json`.

**Primary Dependencies** (ya fijadas en `Directory.Packages.props`; no se agregan filas):

| Proyecto | Paquetes |
|----------|----------|
| `tests/EJ-N1.11.Tramos.E2E` (nuevo) | `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0, `Microsoft.NET.Test.Sdk` 17.14.0, `Microsoft.Playwright.NUnit` 1.62.0 (trae `Microsoft.Playwright` 1.62.0) |
| Fuera de NuGet | imagen `mcr.microsoft.com/playwright:v1.62.1-noble` con `npx -y playwright@1.62.0 run-server --port 3000 --host 0.0.0.0` |

HTTP con `HttpClient` y JSON con `System.Text.Json`, del framework.

**Storage**: ninguno propio. Usa la base de `compose.yaml` sólo a través del panel; la ruta
`RN9999` la carga quien levanta el sistema (E-13).

**Testing**: NUnit, categoría `E2E`. Comando único de la 001: `dotnet test EJ-N1.11-Esqueleto.slnx`.

**Target Platform**: el sistema de `compose.yaml` (contenedores Linux) más un contenedor con el
servidor de Playwright en la misma red; la prueba corre en el equipo (o en otro contenedor).

**Project Type**: proyecto de pruebas de punta a punta de una aplicación web (panel Blazor
Interactive Server + Web API).

**Performance Goals**: batería completa < 5 min con el sistema arriba; < 30 s agregados con el
sistema apagado (SC-003); alta válida confirmada < 1 min (SC-005, medido en E2E-1.1).

**Constraints**: no cambiar el sistema (FR-009); decidir sólo por lo que muestra la pantalla
(FR-003); casos independientes y repetibles sin vaciar la base (FR-008, SC-004); ignorar —no
fallar— sin sistema (FR-006); captura en cada falla (FR-011); todo de código abierto (FR-012).

**Scale/Scope**: 9 pruebas (E2E-1.1 a E2E-5.1) en 5 clases; 2 criterios por demostración
(E2E-6.1, E2E-6.2); 3 pantallas del panel tocadas («Ingresar», «Nuevo tramo», «Tramos de una ruta»).

**NEEDS CLARIFICATION**: ninguno. Quedan dos puntos **a verificar en la primera tarea** (no
bloquean el diseño): que la imagen 1.62.1 sirva al servidor 1.62.0 (E-02) y que la señal del
primer dibujo sea la esperada (E-07); ambos tienen su salida documentada.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principio | Cómo lo cumple el plan | Estado |
|-----------|------------------------|--------|
| **I. Código abierto** | NUnit, adaptador y Test SDK (MIT); Playwright y su imagen (Apache-2.0) con Ubuntu, Node.js (MIT) y Chromium (BSD-3-Clause). Licencias declaradas en [research.md](research.md#pila-fijada-por-el-pedido-sin-cambios). | ✅ |
| **II. C# / .NET 10** | Proyecto `net10.0`; versiones sólo en `Directory.Packages.props`, `PackageReference` sin versión; ningún salto de versión mayor ni fila nueva. | ✅ |
| **III. Arquitectura limpia** | La batería no referencia ninguna capa; no agrega reglas ni duplica ninguna: lee lo que la API decidió y el panel mostró. Las pruebas de referencias del esqueleto no se tocan. | ✅ |
| **IV. Regla → API → pantalla** | No hay caso de uso nuevo. La batería prueba la pantalla de un caso ya expuesto y probado en la API (001). | ✅ |
| **V. PostgreSQL con PostGIS** | Sin cambios de esquema. La ruta se inserta como dato, con el procedimiento del quickstart de la 001; el esquema sigue saliendo sólo de migraciones. | ✅ |
| **VI. Pruebas** | «La API se prueba en proceso, sin puerto» rige las pruebas **de la API** (WebAPI.Tests, sin cambios). Esta batería prueba **la pantalla**, y por eso usa el sistema levantado; a la API sólo le pide preparación (tokens, códigos ocupados) y nunca la usa para decidir un resultado (FR-003). Una prueba E2E roja hace terminar `dotnet test` con error y bloquea (FR-013). | ✅ |
| **VII. Trazabilidad** | No escribe por fuera del sistema; los tramos que crea quedan con fecha y autor (`e2e.carga`) asignados por el servidor. | ✅ |
| **VIII. Historias dado/cuando/entonces** | E2E-1.1 a E2E-5.1 con una prueba cada uno; E2E-6.1 y E2E-6.2 por demostración documentada ([quickstart.md](quickstart.md), pasos 3 a 5). | ✅ |
| **IX. Contenedores** | El sistema no cambia y sigue levantando con `compose.yaml`. El navegador corre en un contenedor con imagen de versión fija y el servidor con versión fija; nada se instala a mano en el equipo (no hace falta `playwright install`). | ✅ |
| **Pila y capas** («un proyecto de pruebas por capa») | Proyecto de pruebas nuevo que no es de una capa: justificado en [Complexity Tracking](#complexity-tracking). Componentes nuevos de la pila (Playwright y su imagen): justificados ahí mismo. | ⚠️ justificado |

**Resultado de la verificación previa**: PASA, con una desviación justificada (proyecto de
pruebas fuera del esquema «uno por capa»).

## Project Structure

### Documentation (this feature)

```text
specs/002-pruebas-e2e-nuevo-tramo/
├── plan.md              # Este archivo
├── research.md          # Fase 0: decisiones E-01 a E-16
├── data-model.md        # Fase 1: piezas de la batería y datos que deja
├── quickstart.md        # Fase 1: cómo correrla y demostrar E2E-6.x
├── contracts/
│   ├── pantallas.md     # Fase 1: lo que la batería espera de cada pantalla
│   └── entorno.md       # Fase 1: variables, navegador, API para preparar, resultados
├── checklists/
│   └── requirements.md  # (de /speckit-specify)
└── tasks.md             # Fase 2 (/speckit-tasks; no lo crea este comando)
```

### Source Code (repository root)

Sólo se agrega el proyecto de la batería y su línea en la solución. `src/`, `compose.yaml`,
`Directory.Packages.props` y los proyectos de pruebas existentes no cambian (FR-009).

```text
EJ-N1.11-Esqueleto.slnx                       # +1 línea en /tests/: el proyecto E2E

tests/
└── EJ-N1.11.Tramos.E2E/                      # NUEVO; espacio de nombres Tramos.E2E
    ├── EJ-N1.11.Tramos.E2E.csproj            # net10.0; NUnit, adaptador, Test SDK, Microsoft.Playwright.NUnit;
    │                                         # sin ProjectReference
    ├── Entorno/
    │   ├── Configuracion.cs                  # E2E__Panel, E2E__Navegador, E2E__Api (E-04)
    │   ├── EstadoDelEntorno.cs               # Ignorar | Fallar | Listo; comprobación única y perezosa (E-05)
    │   ├── TokensDeDesarrollo.cs             # POST /desarrollo/tokens (E-11)
    │   ├── CodigosDeLaCorrida.cs             # códigos libres de RN9999 (E-13)
    │   └── CierreDeLaCorrida.cs              # [SetUpFixture]: cierra navegador y Playwright al final
    ├── Panel/
    │   ├── CasoDePuntaAPunta.cs              # base: [SetUp] aplica el estado, contexto y página nuevos;
    │   │                                     # [TearDown] captura si falló (E-06, E-14)
    │   ├── PrimerDibujo.cs                   # espera el primer JS.RenderBatch del circuito (E-07)
    │   ├── Persona.cs                        # lo que hace la persona: abrir el panel, ingresar, ir por el menú
    │   ├── PantallaNuevoTramo.cs             # completar, guardar, leer confirmación, motivos y aviso (E-08, E-09)
    │   └── PantallaTramosDeRuta.cs           # buscar la ruta, esperar el resultado, leer filas (E-09, E-10)
    └── Casos/                                # [Category("E2E")]
        ├── AltaValidaTests.cs                # US1: E2E-1.1, E2E-1.2
        ├── ErroresDeFormaTests.cs            # US2: E2E-2.1, E2E-2.2, E2E-2.3
        ├── VariasReglasTests.cs              # US3: E2E-3.1, E2E-3.2
        ├── CodigoExistenteTests.cs           # US4: E2E-4.1, E2E-4.2
        └── UsuarioDeConsultaTests.cs         # US5: E2E-5.1
```

**Structure Decision**: un proyecto de pruebas nuevo en `tests/`, como el resto de las pruebas,
con el nombre que fija el pedido. Dentro, tres carpetas: `Entorno/` (configuración, estado y
preparación), `Panel/` (cómo se maneja la pantalla, en el vocabulario de la persona) y `Casos/`
(una clase por historia, un método por criterio). Las pantallas encapsulan los localizadores de
[contracts/pantallas.md](contracts/pantallas.md), así un cambio de etiqueta se corrige en un solo
lugar y los casos se leen como la spec.

## Desvíos de la spec

El pedido del plan prevalece en estos puntos; se registran para que la spec se ajuste si
corresponde (no bloquean: ningún criterio E2E-x.y queda sin prueba).

| # | La spec dice | El plan hace | Por qué |
|---|--------------|--------------|---------|
| D-1 | FR-004, FR-008 y supuestos: la batería carga su ruta, propia de la corrida | La ruta es `RN9999`, fija, y la carga quien levanta el sistema; lo propio de la corrida son los **códigos de tramo** (E-13) | Pedido del plan. FR-008 se cumple en su fin (corridas repetidas sin chocar, SC-004) |
| D-2 | Edge case: sistema levantado sin navegador → las pruebas fallan | Si **falta la variable** `E2E__Navegador`, cada caso queda ignorado; si está y el navegador no responde, falla (E-05) | Pedido del plan. Sin la variable la batería no sabe dónde ver el panel y no puede saber si el sistema está arriba |
| D-3 | FR-004 enumera tokens y ruta como preparación fuera de la pantalla | Además lee una vez `GET /rutas/RN9999/tramos` para elegir códigos libres (E-13) | Sin eso, códigos al azar chocan con corridas anteriores (SC-004). No decide ningún resultado (FR-003) |

## Cobertura de criterios

Cada prueba empieza su nombre por el criterio de esta spec y lleva en `[Description]` los de la
001 (FR-001, SC-006). Todas: categoría `E2E`, persona de carga salvo E2E-5.1. «Ruta» = se abre
«Tramos de una ruta» por el menú y se busca `RN9999`.

| Criterio | Clase | Criterios 001 | Llegar | Actuar | Verificar |
|----------|-------|---------------|--------|--------|-----------|
| E2E-1.1 | `AltaValidaTests` | CA-1.1, SC-003, SC-002 | código libre `C` | `C`, `Pavimentada`, 12.350, 18.900 | «Tramo creado», identificador no vacío, `C`, `Pavimentada`, 12,350 y 18,900; < 60 s desde el primer campo; en la ruta, una fila `C` con los mismos datos |
| E2E-1.2 | `AltaValidaTests` | CA-1.3 | código libre `C` | `"  " + minúsculas(C) + " "`, resto como 1.1 | confirmación y fila de la ruta con `C` en mayúsculas y sin espacios |
| E2E-2.1 | `ErroresDeFormaTests` | CA-2.3, CA-2.11 | código libre `C` | `C`, superficie sin elegir, 12.350, 18.900 | motivo junto a «Superficie» con `Pavimentada` y `NoPavimentada`; sin «Tramo creado»; `C` no figura en la ruta |
| E2E-2.2 | `ErroresDeFormaTests` | CA-2.1, CA-2.11 | — | código vacío, `Pavimentada`, 12.350, 18.900 | motivo «obligatorio» junto a «Código»; sin «Tramo creado» |
| E2E-2.3 | `ErroresDeFormaTests` | CA-2.12 | código libre `C` | `C`, superficie sin elegir, -1, 18.900 | motivo junto a «Superficie»; **cero** motivos junto a las dos progresivas (después de ver el de superficie) |
| E2E-3.1 | `VariasReglasTests` | CA-2.4, CA-2.5, CA-2.6, CA-2.7, CA-2.11 | código libre `C` | `C`, `Pavimentada`, -1, -2.0001 | junto a las progresivas, los tres motivos (negativas, final mayor, precisión) en el mismo resultado; sin «Tramo creado»; `C` no figura en la ruta |
| E2E-3.2 | `VariasReglasTests` | CA-2.2, CA-2.7 | — | `RX12`, `Pavimentada`, -1, 5 | a la vez: formato junto a «Código» y negativa junto a las progresivas |
| E2E-4.1 | `CodigoExistenteTests` | CA-2.8 | código libre `C` dado de alta **por el panel** (`Pavimentada`, 12.350, 18.900) y confirmado | `C`, `NoPavimentada`, 20, 25.5 | «Ya existe» junto a «Código»; sin «Tramo creado»; en la ruta, **una** fila `C` con `Pavimentada`, 12,350 y 18,900 |
| E2E-4.2 | `CodigoExistenteTests` | CA-2.8 | como 4.1 | minúsculas(`C`), resto como 4.1 | lo mismo que 4.1 |
| E2E-5.1 | `UsuarioDeConsultaTests` | CA-1.4, CA-2.11 | persona de **consulta**; código libre `C` | `C`, `Pavimentada`, 12.350, 18.900 | aviso «Sin permiso»; sin «Tramo creado»; `C` no figura en la ruta (consultada por la misma persona) |
| E2E-6.1 | demostración | FR-013, FR-016 (001) | — | [quickstart.md](quickstart.md) paso 4 (y 5) | casos ignorados con motivo; `dotnet test` sin error |
| E2E-6.2 | demostración | FR-013, FR-016 (001) | — | [quickstart.md](quickstart.md) paso 3 (y 5) | casos ejecutados; con una falla, `dotnet test` con error |

En E2E-4.x el alta previa forma parte de «Llegar»: si no se confirma, el caso falla ahí con su
captura (no se ignora), porque es la pantalla bajo prueba la que no anduvo.

## Fases de entrega

1. **Andamiaje y entorno**: proyecto, línea en la solución, `Configuracion`, `EstadoDelEntorno`,
   `TokensDeDesarrollo`, `CierreDeLaCorrida`. Verificar E-02 (versiones del navegador) y E-07 (señal
   del primer dibujo) contra el sistema levantado, y registrar el resultado. Demostrar E2E-6.1 con
   un caso vacío.
2. **Manejo del panel**: `CasoDePuntaAPunta`, `PrimerDibujo`, `Persona`, las dos pantallas y
   `CodigosDeLaCorrida`.
3. **Casos por historia**, en el orden de prioridad: US1 (P1), luego US2 a US5. Cada caso se ve en
   rojo una vez (por ejemplo, esperando otro código) antes de dejarlo en verde, para comprobar que
   la verificación lee la pantalla.
4. **Demostraciones** E2E-6.1 y E2E-6.2 y la repetición de SC-004 según [quickstart.md](quickstart.md);
   salidas registradas.

Si algún caso queda en rojo por un defecto del panel, se entrega así y la corrección va en otro
cambio (FR-013, aclaración de la spec).

## Constitution Check (después del diseño de la Fase 1)

Re-evaluado con [data-model.md](data-model.md), [contracts/](contracts/) y [quickstart.md](quickstart.md):

- **I**: el diseño final no suma componentes fuera de los de la tabla de pila. ✅
- **II**: el `.csproj` referencia los cuatro paquetes sin versión. Al restaurar se verifica que
  `Microsoft.Playwright.NUnit` 1.62.0 acepte NUnit 4.3.2 sin NU1605 (si pidiera más, se informa;
  no se sube NUnit sin una corrida que lo pruebe). ✅
- **III**: la batería no conoce `Tramos.Contracts`: lee el JSON de la API con `System.Text.Json`
  (contracts/entorno.md) y la pantalla por etiquetas. ✅
- **VI**: ninguna verificación lee la API ni la base (contracts/pantallas.md es la única fuente de
  los resultados). ✅
- **VIII**: los nueve criterios tienen su prueba en la tabla de cobertura; los dos de
  demostración, sus pasos en el quickstart. ✅
- **IX**: `compose.yaml` no cambia; el navegador se suma por `docker run` en su red. ✅

**Resultado**: PASA, con la desviación justificada abajo.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Proyecto de pruebas que no corresponde a una capa (`tests/EJ-N1.11.Tramos.E2E`), frente a «un proyecto de pruebas por capa» | La spec pide probar la pantalla en un navegador real contra el sistema armado (panel + API + base). Eso no es de ninguna capa: atraviesa todas, y no debe referenciar ninguna | Sumarlo a `WebAPI.Tests`: ese proyecto referencia la WebAPI y la prueba en proceso (VI); mezclarle un navegador y el sistema levantado confunde dos maneras de probar y su `[SetUpFixture]` exige `TRAMOS_PRUEBAS_DB`. Un `Panel.Tests` con bUnit: prueba componentes aislados, no la pantalla contra la API real, y arrastra el NU1605 anotado en el `.props` |
| Componentes nuevos de la pila: Playwright (cliente .NET) y la imagen `mcr.microsoft.com/playwright` con su servidor | Es lo mínimo para manejar un navegador real desde NUnit (FR-003); el pedido lo fija y ya está en `Directory.Packages.props`. La imagen evita instalar navegadores en cada equipo (IX) | Selenium WebDriver: no está fijado en el `.props` y necesita igual un navegador y un servidor aparte; navegador lanzado por la prueba: el pedido lo descarta e implica `playwright install` en cada equipo |
