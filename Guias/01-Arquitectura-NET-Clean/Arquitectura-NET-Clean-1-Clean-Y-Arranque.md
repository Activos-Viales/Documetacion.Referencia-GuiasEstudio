---
doc_id: guia-01-arquitectura-net-clean-parte-1
doc_type: study-guide
title: "Guía 1 · Arquitectura .NET Clean · Parte 1 · Clean y el arranque"
version: 0.7.0
status: borrador
origin: ai-assisted
confidence: alta en lo capturado; media en lo rotulado como criterio de esta guía
owner: "<responsable del repo de guías>"
last_review: 2026-12-21
audience: [desarrollador que recién empieza, practicante de la Tecnicatura en Programación]
prerequisites: ["Git y la base en contenedor (complemento de Entorno, U-N6.1 a U-N6.3)", "los datos del caso (01-Marco-De-Referencia/Caso-De-Estudio.md)"]
sdk_validado: "SDK 10.0.403, 10.0.400; Node.js 22.23.5, 24.18.1; PostgreSQL 18.7, 17.6; PostGIS 3.7.0; Playwright 1.62.1; Android 13; WebView 94, 83, 155"
traces: [U-N1.0, U-N1.9, U-N1.1, U-N1.10, U-N1.2, U-N1.3, U-N1.4, U-N1.5, U-N1.6, U-N1.7, U-N1.8, T-N1.0.1, T-N1.0.2, T-N1.9.1, T-N1.9.2, T-N1.1.1, T-N1.1.2, T-N1.1.3, T-N1.10.1, T-N1.10.2, T-N1.10.3, T-N1.10.5, T-N1.10.6, T-N1.10.8, T-N1.2.1, T-N1.2.2, T-N1.2.3, T-N1.2.4, T-N1.3.1, T-N1.3.2, T-N1.3.3, T-N1.10.4, T-N1.10.7, T-N1.4.1, T-N1.4.2, T-N1.4.3, T-N1.4.4, T-N1.5.1, T-N1.5.2, T-N1.5.3, T-N1.5.4, T-N1.9.3, T-N1.9.4, T-N1.6.1, T-N1.6.2, T-N1.6.3, T-N1.7.1, T-N1.7.2, T-N1.7.3, T-N1.7.4, EJ-N1.12, EJ-N1.13, EJ-N1.17, EJ-N1.19, EJ-N1.1, EJ-N1.21, EJ-N1.3, EJ-N1.22, EJ-N1.2, EJ-N1.7, EJ-N1.11, EJ-N1.10, EJ-N1.14, EJ-N1.4, EJ-N2.7, EJ-N3.3, EJ-N1.5, EJ-N1.16, EJ-N1.18, EJ-N1.6, EJ-N1.8, EJ-N1.15, EJ-N1.9, EJ-N7.14]
related: [Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md, Ejemplos/01-Clean/]
guia: 1
nucleos: [N1]
escenarios: [E1, E2, E3, E4, E5, E6, E7]
---

# Guía 1 · Arquitectura .NET Clean · Parte 1 · Clean y el arranque

<a id="indice"></a>
## Índice

- [U-N1.0 El C# que el proyecto exige](#u-n1-0)
  - [T-N1.0.1 Inventario](#t-n1-0-1)
  - [T-N1.0.2 Material](#t-n1-0-2)
- [U-N1.9 Del esquema vista, servicio y DAL a Clean: problemas, preguntas y clases](#u-n1-9)
  - [T-N1.9.1 El esquema conocido y su modelo de persistencia](#t-n1-9-1)
  - [T-N1.9.2 Las cuatro problemáticas](#t-n1-9-2)
- [U-N1.1 Solución, proyecto, referencia y paquete](#u-n1-1)
  - [T-N1.1.1 Versión de la plataforma](#t-n1-1-1)
  - [T-N1.1.2 Solución, proyecto, referencia](#t-n1-1-2)
  - [T-N1.1.3 El C# de la arquitectura](#t-n1-1-3)
- [U-N1.10 El arranque de una aplicación .NET: el host, `Program.cs` y el contenedor de servicios](#u-n1-10)
  - [T-N1.10.1 El host y `WebApplication.CreateBuilder`](#t-n1-10-1)
  - [T-N1.10.2 Las dos mitades de `Program.cs`](#t-n1-10-2)
  - [T-N1.10.3 Registrar](#t-n1-10-3)
  - [T-N1.10.5 Resolver](#t-n1-10-5)
  - [T-N1.10.6 Configuración y opciones](#t-n1-10-6)
  - [T-N1.10.8 Si ya viste la inyección en Spring](#t-n1-10-8)
- [U-N1.2 Regla de dependencia y Clean](#u-n1-2)
  - [T-N1.2.1 Regla de dependencia](#t-n1-2-1)
  - [T-N1.2.2 El «estándar de Microsoft»](#t-n1-2-2)
  - [T-N1.2.3 Clean, Hexagonal, Onion](#t-n1-2-3)
  - [T-N1.2.4 Qué se gana y qué se paga](#t-n1-2-4)
- [U-N1.3 Inversión e inyección](#u-n1-3)
  - [T-N1.3.1 Inversión frente a inyección](#t-n1-3-1)
  - [T-N1.3.2 Composition root](#t-n1-3-2)
  - [T-N1.3.3 Ciclos de vida](#t-n1-3-3)
- [U-N1.10 (cierre) El arranque de una aplicación .NET: el host, `Program.cs` y el contenedor de servicios](#u-n1-10-cierre)
  - [T-N1.10.4 Registrar por interfaz y organizar por capa (cierre)](#t-n1-10-4)
  - [T-N1.10.7 Diagnóstico (cierre)](#t-n1-10-7)
- [U-N1.4 Domain: lo que es verdad del tramo](#u-n1-4)
  - [T-N1.4.1 Entity, Value Object, regla, invariante](#t-n1-4-1)
  - [T-N1.4.2 Una regla del dominio vial](#t-n1-4-2)
  - [T-N1.4.3 Qué regla vive en la base](#t-n1-4-3)
  - [T-N1.4.4 Excepción o resultado](#t-n1-4-4)
- [U-N1.5 Application: caso de uso y prueba](#u-n1-5)
  - [T-N1.5.1 Caso de uso, command, query, handler](#t-n1-5-1)
  - [T-N1.5.2 Repositorio como puerto](#t-n1-5-2)
  - [T-N1.5.3 Probar la regla sin base](#t-n1-5-3)
  - [T-N1.5.4 Caso de uso con dos entidades](#t-n1-5-4)
- [U-N1.9 (cierre) Del esquema vista, servicio y DAL a Clean: problemas, preguntas y clases](#u-n1-9-cierre)
  - [T-N1.9.3 Las preguntas que ubican cada pieza](#t-n1-9-3)
  - [T-N1.9.4 Del backlog a las clases: el alta del tramo en los dos esquemas](#t-n1-9-4)
- [U-N1.6 Estructura física](#u-n1-6)
  - [T-N1.6.1 Árbol y referencias permitidas](#t-n1-6-1)
  - [T-N1.6.2 Carpetas frente a proyectos](#t-n1-6-2)
  - [T-N1.6.3 `Contracts` y cliente remoto](#t-n1-6-3)
- [U-N1.7 Escalera, ADR y dependencias](#u-n1-7)
  - [T-N1.7.1 Escalera de opciones](#t-n1-7-1)
  - [T-N1.7.2 ADR](#t-n1-7-2)
  - [T-N1.7.3 Evaluar un paquete NuGet](#t-n1-7-3)
  - [T-N1.7.4 Leer un ADR heredado y aceptarlo o reemplazarlo](#t-n1-7-4)
- [U-N1.8 Estilos que no hacen falta todavía](#u-n1-8)

<a id="u-n1-0"></a>
## U-N1.0 El C# que el proyecto exige

Marca PPS: esencial

**Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; esta guía la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para esta guía, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan.

**Qué es.** El Plan de Trabajo de la PPS fija el lenguaje del proyecto: «C# sobre .NET 10, versión de soporte extendido (seguridad hasta el 14/11/2028), de código abierto» (Plan de Trabajo de la PPS, cuerpo, fila «Lenguaje y plataforma»). Fija el lenguaje, pero no dice cuánto C# hace falta. Esta unidad lo dice: lista el C# que aparece en los ejemplos de esta parte de la guía, en el orden en que se leen, con su línea en el código del alta del tramo, que la guía construye de [U-N1.1](#u-n1-1) a [U-N1.5](#u-n1-5), y enseña lo que no se enseña en otro lado. De interfaces, `record`, constructores privados y `async`/`await`, aquí va la pregunta y la línea; el desarrollo está en [T-N1.1.3](#t-n1-1-3), donde la arquitectura los usa.

**Para quién.** El practicante de cualquier perfil (A, B o C) que va a leer y escribir el código del alta del tramo (escenario E1, contexto C3; los escenarios E1 a E7 y los contextos C1 a C5 están en el [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). Conviene leerla desde el inicio, en paralelo con la guía 3, porque el caso la ubica en I0 ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Qué deja.** Una ficha propia con cada rasgo de C# del inventario marcado como «lo leo», «lo escribo» o «me falta», y dos pruebas escritas a mano sobre una copia del código del tramo. Se comprueba con la prueba de identificación de cada concepto: dada una línea del código del tramo, decir qué rasgo del lenguaje usa y qué problema resuelve (temario de las guías).

**Qué hay que saber antes.** Ninguna unidad del temario. Se da por sabido el C# básico que supone la guía de arquitectura de Lab-Documentos: «qué es una clase, un método y una propiedad, y cómo se ejecuta un comando en una terminal» (en adelante, `ARQ`). Ninguna unidad del temario enseña C# desde cero. Para quien empieza de cero, Microsoft propone empezar por sus tutoriales: «**New to developing software?** Start with the Get started tutorials» ([*Nullable reference types*](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/nullable-reference-types), consultado el 2026-12-09; enlace a [*Get started*](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tutorials/)).

**Qué versión del lenguaje.** C# 14. El repositorio de guías no fija `LangVersion`, así que cada proyecto usa la versión que corresponde a su marco, `net10.0`: «the default version aligns with the project's target framework (`TFM`)» ([*Configure language version*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/configure-language-version), consultado el 2026-12-09), y «C# 14 is supported on **.NET 10**» ([*What's new in C# 14*](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14), consultado el 2026-12-09). Si un tutorial muestra algo que no compila aquí, mirá primero para qué versión está escrito.

**Temas.** [T-N1.0.1 Inventario](#t-n1-0-1) · [T-N1.0.2 Material](#t-n1-0-2)

<a id="t-n1-0-1"></a>
### T-N1.0.1 Inventario

Marca PPS: esencial · Escenarios: E1, E2, E3, E7 · Ejemplos: los de N1, como lectura, en el orden de la guía; las líneas del tramo, de EJ-N1.12 y EJ-N1.13 (AC, con `SALIDA.md`; ver [U-N1.4](#u-n1-4) y [U-N1.5](#u-n1-5))

#### 1. Resumen ejecutivo

**Qué se aprende.** A saber, antes de empezar, qué C# vas a tener que leer y escribir en esta guía, dónde aparece cada rasgo por primera vez y qué sección lo enseña.

**Qué se necesita.** C# básico: clase, método y propiedad.

El temario de stack .NET que recibió el proyecto pide nueve rasgos del lenguaje: programación orientada a objetos; clases, interfaces, estructuras y enumeraciones; genéricos y colecciones; delegados, eventos y lambdas; LINQ; `Task`, `async` y `await`; excepciones; métodos de extensión; y records y patrones modernos. La lista no dice cuáles usa el caso, ni en qué orden. Esta sección los cruza con el código de los ejemplos de la guía, en el orden en que se leen, y con el código del alta del tramo, que ya está construido, compilado y probado en el repositorio de guías. Así cada rasgo deja de ser un ítem de programa y pasa a tener una línea concreta donde mirarlo. Con la tabla de la parte 4 armás tu ficha y ves qué te falta.

#### 2. Definición

**Pregunta: la de cada concepto, en [T-N1.0.2](#t-n1-0-2).** Este tema no tiene una pregunta propia: el temario lo marca «sin pregunta propia» y deja que el material la construya concepto por concepto (el temario de las guías).

**Respuesta: el inventario es la lista de los rasgos de C# que usa el código del caso, cada uno con la línea donde aparece por primera vez y la sección que lo enseña.**

Resuelve no tener que estudiar todo C# antes de empezar: alcanza con lo que el código del caso usa, en el orden en que lo usa. **Qué no es:** un curso de C#. No enseña el lenguaje desde cero (ver «Qué hay que saber antes»), y tampoco es el temario de stack completo: un rasgo de esa lista que no aparece en el código del caso queda anotado como «no aparece», y no se estudia ahora. Tampoco es la arquitectura: que `Tramo` tenga un constructor privado es una decisión de diseño que enseña [T-N1.1.3](#t-n1-1-3), aunque use un rasgo del lenguaje.

**Cómo se midió.** Se buscó cada rasgo con `grep` (2026-12-09) en dos lugares:
- los archivos `.cs` de los ejemplos de N1 del repositorio de guías, en el orden de lectura de la guía: EJ-N1.17 (U-N1.9), EJ-N1.21 (U-N1.10), EJ-N1.11 (U-N1.2), EJ-N1.14 (U-N1.3), EJ-N1.22 (U-N1.10), EJ-N1.12 (U-N1.4), EJ-N1.13 (U-N1.5) y EJ-N1.15 (U-N1.7);
- el código de los ejemplos existentes que lo tienen: EJ-N1.2 y EJ-N1.3, de Lab-Documentos (revisión `19fa5b9`), y el `DependencyInjection.cs` de EJ-N1.7, de Lab-E2E.WebBlazor (revisión `59399ba`).

Los demás ejemplos existentes de N1 son capturas de una salida, sin código que buscar. EJ-N1.8 se usa como contraste de las dependencias entre proyectos, no se lee línea por línea, y no se midió. Para los rasgos que no aparecen en N1, la búsqueda siguió por la cadena del tramo (EJ-N2.7 y EJ-N3.3). Lo que cuenta la tabla es esa búsqueda, no una opinión.

```mermaid
flowchart LR
  A["Rasgos de C#<br/>(temario de stack)"] --> B["Ejemplos de N1<br/>en orden de lectura"]
  B --> F["Línea en el código<br/>del alta del tramo"]
  F --> C["T-N1.1.3<br/>interfaces, record,<br/>constructor privado, async,<br/>con sus preguntas"]
  F --> D["T-N1.0.2<br/>el resto, y un adelanto<br/>de los cuatro de T-N1.1.3"]
  A -.->|no aparece| E["se reconoce<br/>cuando aparezca"]
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El inventario sale del código del alta del tramo: cada rasgo tiene su línea en `Tramo.cs`, `CodigoDeTramo.cs` o el caso de uso. En I0 se lee ese código; en I1 y en I2 se escribe ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) | — |
| E2 | El alta del bacheo usa el mismo lenguaje sobre otro objeto, y no suma rasgos a la tabla. Se midió con `grep` en EJ-N2.14 (`…Domain/Bacheo.cs` y `EstadoDeBacheo.cs`, revisión `883da15`): clase, método `static`, constructor privado (`Bacheo.cs:L30`), `throw` (`L36`), `enum` y `Tramo?` (`L19`), todos ya en la tabla | — |
| E3 | El tramo que llega desde QGIS no suma código C#: su huella en el lenguaje es el `CodigoDeTramo?`, que está en la tabla (fila «Tipos que admiten `null`») y que [T-N1.0.2](#t-n1-0-2) explica | — |
| E7 | Antes de escribir código, el equipo mira las fichas y estima cuánto C# le falta para la lista de tareas | C3: el tiempo de estudio entra en la estimación del compromiso |
| E4 a E6 · No aplica | E4 levanta en otra computadora el mismo código, y el lenguaje no cambia; E5 y E6 son extensiones fuera del compromiso | — |

En C1 hay una diferencia (C1 es el método; las [líneas](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas) B y C, el tradicional y SDD). Con la línea B, el practicante escribe cada línea de código. Con la línea C, una parte del código la escribe un asistente a partir de la especificación, y el practicante tiene que leerla igual para revisarla: el inventario es el mismo, y cambia la proporción de «lo leo» frente a «lo escribo» (criterio de esta guía).

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo propio. Usa como lectura el código de los ejemplos de N1 (ver «Cómo se midió»), y toma la línea de cada rasgo en el código del tramo de dos ejemplos de la cadena, que ya se construyeron y se corrieron con el SDK 10.0.403:

**EJ-N1.12 (AC, con `SALIDA.md`; ver [U-N1.4](#u-n1-4)).** El tramo con sus reglas. Su corrida dio 25 pruebas en verde.
**EJ-N1.13 (AC, con `SALIDA.md`; ver [U-N1.5](#u-n1-5)).** El caso de uso del alta. Su corrida dio 32 pruebas en verde y 0 avisos del compilador.

Dónde: `Ejemplos/01-Clean/` del repositorio de guías. EJ-N1.11, EJ-N1.12 y EJ-N1.13 están en la revisión `aa7a889`, cada uno con su `SALIDA.md`. Las líneas de EJ-N1.14, EJ-N1.17, EJ-N1.21 y EJ-N1.22 son de la revisión `264647b`. En la columna «En el código del tramo», las rutas son relativas a `EJ-N1.13-Alta-De-Tramo/`, salvo donde se indica.

EJ-N1.17 es el alta escrita al modo clásico, que [U-N1.9](#u-n1-9) usa como contraste. Ahí aparece primero casi todo el C# de la tabla, así que conviene armar la ficha antes de leerlo.

| Rasgo (temario de stack) | Dónde aparece primero, en orden de lectura | En el código del tramo | Qué unidad lo necesita | Dónde se enseña |
| --- | --- | --- | --- | --- |
| Clase y propiedad | U-N1.9, EJ-N1.17, `Models/Tramo.cs:L11`, `L13` | `src/…Domain/Tramo.cs:L7` (`public class Tramo`), `L18` | [U-N1.9](#u-n1-9) y todas las que siguen | se da por sabido |
| Herencia | U-N1.9, EJ-N1.17, `Data/TramosContext.cs:L9` (`: DbContext(options)`) | `src/…Domain/DomainException.cs:L4` (`: Exception`), `L6` | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2) |
| `override` y `sealed` | `override`: U-N1.9, EJ-N1.17, `TramosContext.cs:L14`; `sealed`: U-N1.3, EJ-N1.14, `…Domain/CodigoDeTramo.cs:L9` | `CodigoDeTramo.cs:L39`, `L9` | [U-N1.9](#u-n1-9), [U-N1.3](#u-n1-3) | [T-N1.0.2](#t-n1-0-2) |
| Constructor primario (fuera de la lista del temario) | U-N1.9, EJ-N1.17, `Services/TramoService.cs:L10` | no lo usa: `AltaDeTramoHandler.cs:L15` es un constructor común | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2), con la herencia |
| Miembros `static` y `const` | U-N1.9, EJ-N1.17, `tests/…/BaseDePrueba.cs:L14`; en la cadena, U-N1.2, EJ-N1.11, `…Domain/Capa.cs:L7`, `L9` | `Tramo.cs:L34`, `L46` | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2) |
| Interfaces | U-N1.10, EJ-N1.2, `Conceptos-DI/Paso1/Program.cs:L9`; en el código del tramo, U-N1.3, EJ-N1.14 (una copia de EJ-N1.13, fuera de la cadena), `…Domain/ITramoRepository.cs:L8` | `src/…Domain/ITramoRepository.cs:L8` | [U-N1.10](#u-n1-10) | pregunta en [T-N1.0.2](#t-n1-0-2); desarrollo en [T-N1.1.3](#t-n1-1-3) |
| Estructuras (`struct`) propias | no aparecen (0 archivos) | — | — | se reconocen cuando aparezcan |
| Enumeraciones | U-N1.3, EJ-N1.14, `…Domain/Superficie.cs:L7` | `src/…Domain/Superficie.cs:L7` | [U-N1.3](#u-n1-3) | [T-N1.0.2](#t-n1-0-2) |
| Genéricos y colecciones | U-N1.9, EJ-N1.17, `TramoService.cs:L38` (`Task<List<Tramo>>`) | `ITramoRepository.cs:L10` (`Task<Tramo?>`); `tests/…Application.Tests/FakeTramoRepository.cs:L11` (`List<Tramo>`) | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2) |
| Lambdas | U-N1.9, EJ-N1.17, `Program.cs:L8` (`o => o.UseNpgsql(…)`) | `FakeTramoRepository.cs:L14` (`t => t.Id == id`) | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2) |
| Delegados y eventos propios | no aparecen (0 archivos) | — | — | se reconocen cuando aparezcan |
| LINQ | U-N1.9, EJ-N1.17, `TramoService.cs:L38` (`OrderBy`) y `L22` (`AnyAsync`, la versión de EF Core) | `src/…Domain/CodigoDeTramo.cs:L29` (`All`); `FakeTramoRepository.cs:L14`, `L17` | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2) |
| `Task`, `async` y `await` | U-N1.9, EJ-N1.17, `TramoService.cs:L12`, `L22`; en la cadena, U-N1.2, EJ-N1.11, `…WebAPI.Tests/SuperficieTests.cs:L12`, `L14` | `src/…Application/AltaDeTramo/AltaDeTramoHandler.cs:L22`, `L28` | [U-N1.9](#u-n1-9) | pregunta en [T-N1.0.2](#t-n1-0-2); desarrollo en [T-N1.1.3](#t-n1-1-3) |
| Excepciones: lanzar | U-N1.9, EJ-N1.17, `TramoService.cs:L17` (`throw new InvalidOperationException(…)`) | `Tramo.cs:L53` (`throw new DomainException(…)`) | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2); cuándo conviene, [T-N1.4.4](#t-n1-4-4) |
| Excepciones: atrapar | U-N1.9, EJ-N1.17, `Pages/Tramos/Alta.cshtml.cs:L24-L28` | no aparece en N1; en la cadena, primero en EJ-N3.3, `TramosController.cs:L44` | [U-N1.9](#u-n1-9); en la cadena, [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1) | [T-N1.0.2](#t-n1-0-2) |
| Métodos de extensión: usarlos | U-N1.9, EJ-N1.17, `TramoService.cs:L38` (`OrderBy` es uno) | `FakeTramoRepository.cs:L14` (`FirstOrDefault` es uno) | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2) |
| Métodos de extensión: escribirlos | U-N1.3, EJ-N1.14, `…Infrastructure/DependencyInjection.cs:L14` | no aparece en N1; en la cadena, primero en EJ-N2.7, `src/…Infrastructure/DependencyInjection.cs:L17` | [U-N1.3](#u-n1-3); para qué sirve, [T-N1.10.4](#t-n1-10-4) | [T-N1.0.2](#t-n1-0-2) |
| `record` | U-N1.10, EJ-N1.21 (versión 1), `Tramos.cs:L5` | `CodigoDeTramo.cs:L9`; `AltaDeTramoCommand.cs:L6` | [U-N1.10](#u-n1-10) | pregunta en [T-N1.0.2](#t-n1-0-2); desarrollo en [T-N1.1.3](#t-n1-1-3) |
| Constructor privado | U-N1.3, EJ-N1.14, `…Domain/Tramo.cs:L40` | `Tramo.cs:L40` | [U-N1.3](#u-n1-3) | pregunta en [T-N1.0.2](#t-n1-0-2); desarrollo en [T-N1.1.3](#t-n1-1-3) |
| Tipos que admiten `null` y el patrón `is null` | U-N1.9, EJ-N1.17, `Models/Tramo.cs:L37` (`string?`) | `Tramo.cs:L16` (`CodigoDeTramo?`), `L28` | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2) |
| Rangos y expresiones de colección | U-N1.9, EJ-N1.17, `TramoService.cs:L19` (`[..6]`); `Pages/Tramos/Index.cshtml.cs:L13` (`= []`) | `CodigoDeTramo.cs:L16` (`Valor[..6]`), `L11` (`["RN", "RH", "RI"]`) | [U-N1.9](#u-n1-9) | [T-N1.0.2](#t-n1-0-2) |

Los «no aparece» son el resultado de la búsqueda, no un juicio: `struct`, `event` y `delegate` dieron 0 archivos en todo el código medido. En la cadena del tramo, `catch` y `this I…` (la marca de un método de extensión escrito a mano) tampoco aparecen en N1: llegan en EJ-N3.3 y EJ-N2.7. Fuera de la cadena, el lector los ve antes, en EJ-N1.17 y en EJ-N1.14.

#### 5. Preguntas guía

- ¿Qué concepto de C# necesita la unidad que sigue, y en qué línea del código del tramo lo vas a ver?
  - *Pista:* la tabla de [T-N1.0.1, parte 4](#t-n1-0-1), columnas «Qué unidad lo necesita» y «En el código del tramo».
- En `Tramo.cs`, ¿qué parte es del lenguaje y qué parte es de la arquitectura?
  - *Pista:* el «Qué no es» de [T-N1.0.1, parte 2](#t-n1-0-1); el constructor privado, en [T-N1.1.3, parte 2](#t-n1-1-3).
- Te pasan una línea con un rasgo que la tabla marca «no aparece». ¿Cómo decidís si lo estudiás ahora o cuando aparezca?
  - *Pista:* el párrafo que sigue a la tabla de [T-N1.0.1, parte 4](#t-n1-0-1) y el «Qué no es» de la parte 2.
- ¿Cuándo no aplica? Cuando ya escribís C# con todos estos rasgos. Entonces la tabla te sirve sólo como mapa de dónde está cada cosa en el código del caso.
  - *Pista:* la ficha de [T-N1.0.1, parte 7](#t-n1-0-1): un «lo escribo» en cada fila.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Antes de empezar estudio todo C#» | «Estudio los rasgos de la tabla, en el orden en que aparecen en el código del tramo» |
| La ficha dice «LINQ: lo sé» | La ficha dice «LINQ: leo `Guardados.Any(t => t.Codigo == codigo)` y sé qué devuelve» |
| Marcar un rasgo «no aparece» porque no lo conocés | Marcarlo «no aparece» porque la búsqueda en el código dio 0 |

**Antipatrones.** Confundir el lenguaje con la arquitectura y estudiar Clean como si fuera sintaxis. Copiar el temario de stack como lista de tareas sin mirar el código. Saltear la ficha y descubrir en [U-N1.9](#u-n1-9), con EJ-N1.17 abierto, que `async`, las lambdas y el `catch` eran nuevos.

**Puntos clave.**
- El inventario sale del código del caso, no de un índice de C#.
- Cada rasgo tiene la línea donde aparece primero, una línea en el código del tramo y una sección dueña.
- De interfaces, `record`, constructor privado y `async`, [T-N1.0.2](#t-n1-0-2) da la pregunta y [T-N1.1.3](#t-n1-1-3) el desarrollo; el resto se enseña entero en [T-N1.0.2](#t-n1-0-2).

#### 7. Anexo

Plantilla comentada de la ficha propia. Va en tus notas, no en el repositorio del caso:

| Rasgo | Lo leo / lo escribo / me falta | Línea donde lo comprobé | Pregunta que me hice |
| --- | --- | --- | --- |
| LINQ | lo leo | `FakeTramoRepository.cs:L17` | ¿Qué devuelve `Any` si la lista está vacía? |

| Campo | Pregunta que lo completa |
| --- | --- |
| Rasgo | ¿Qué fila de la tabla de la parte 4 estoy evaluando? |
| Lo leo / lo escribo / me falta | ¿Puedo explicar esa línea? ¿Podría escribir una parecida sin copiarla? |
| Línea donde lo comprobé | ¿En qué archivo y línea del código del tramo lo miré? |
| Pregunta que me hice | ¿Qué duda me quedó, para llevarla a [T-N1.0.2](#t-n1-0-2) o a la sección dueña? |

**Lista de verificación.**
- [ ] La ficha tiene una fila por cada rasgo de la tabla de la parte 4.
- [ ] Cada «lo leo» tiene la línea donde lo comprobaste.
- [ ] Cada «me falta» tiene la sección donde se enseña.

**Fuentes.**
- Repositorio de guías, revisión `aa7a889`: `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/`, `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/` y `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/`, con sus `SALIDA.md`; `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/` (revisión `aa7a889`), `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/` (revisión `883da15`) y `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/` (revisión `b2428a1`), para los rasgos que aparecen después.
- Repositorio de guías, revisión `264647b`: `Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/`, `EJ-N1.15-ADR-Capas/`, `EJ-N1.17-Alta-Esquema-Clasico/`, `EJ-N1.21-Arranque-Tres-Versiones/` y `EJ-N1.22-Errores-De-Arranque/`.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md` (`ARQ`), §0.2; `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Conceptos-DI/` (EJ-N1.2) y `…/MyProject/src/Backend/MyProject.WebAPI/Program.cs` (EJ-N1.3).
- Lab-E2E.WebBlazor (repositorio público), revisión `59399ba`: `src/MovilidadUrbana.ApiWeb/Application/DependencyInjection.cs` y `src/MovilidadUrbana.MAUI/Application/DependencyInjection.cs` (EJ-N1.7).

<a id="t-n1-0-2"></a>
### T-N1.0.2 Material

Marca PPS: esencial · Escenarios: E1, E2, E3 · Ejemplos: ninguno propio; se lee EJ-N1.12 y EJ-N1.13 (ver [T-N1.0.1](#t-n1-0-1)), una línea de EJ-N1.17 para el constructor primario, y una regla del enum se apoya en la captura V08 de Lab-Documentos (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** Los rasgos de C# del inventario que ninguna otra sección enseña: excepciones, herencia, miembros `static`, enumeraciones, genéricos, lambdas, LINQ, tipos que admiten `null` y métodos de extensión. Cada uno se aprende sobre su línea en el código del tramo. De los cuatro que desarrolla [T-N1.1.3](#t-n1-1-3) (interfaz, `record`, constructor privado y `async`), aquí va la pregunta que responden y su línea.

**Qué se necesita.** La ficha de [T-N1.0.1](#t-n1-0-1) y una copia de `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/` para los ejercicios.

Cada rasgo responde una necesidad del código del tramo: rechazar un dato inválido, limitar un valor a unos pocos nombres, preguntarle algo a una lista o decir que un dato puede faltar. Por eso cada concepto abre con esa necesidad, en forma de pregunta, y no con la sintaxis. La sintaxis se ve en las líneas del código real, que compila y pasa sus pruebas. Al final, dos ejercicios cortos para escribir a mano.

#### 2. Definición

Las preguntas de esta parte son las que el temario dejó para que las construyera el material (el temario de las guías). Para sus cuatro rasgos, [T-N1.1.3](#t-n1-1-3) arma las suyas, con otras palabras. Siguen el recorrido de un alta por el código del tramo: `Tramo.Crear` corta con una excepción, que es una clase heredada; usa un valor fijo y un método de la clase; rechaza una superficie que no existe; el repositorio falso guarda los tramos en una lista y les pregunta con lambdas y LINQ; el código del tramo puede faltar; y el arranque suma la infraestructura con un método de extensión. Al final van las cuatro preguntas cuyo desarrollo está en [T-N1.1.3](#t-n1-1-3).

**¿Cómo corta un método lo que está haciendo, en el medio, y obliga a quien lo llamó a enterarse de que no pudo cumplir, aunque no mire lo que el método devuelve?**

**Respuesta: lanza una excepción con `throw`; la del caso es `DomainException`.**

`Tramo.Crear` no puede devolver un tramo con el destino antes del origen, así que corta con `throw new DomainException("…")` (`Tramo.cs:L58-L59`). La excepción viaja hacia arriba hasta que alguien la atrapa con `try … catch`. En la cadena del tramo, eso pasa recién en la API, que la traduce a una respuesta HTTP (EJ-N3.3, `TramosController.cs:L44`; [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1)). La guía de arquitectura la define así: «Tipo de excepción propio (`DomainException`) que señala que una operación violaría una regla del negocio, para distinguirla de un error técnico» (`ARQ`). **Qué no es:** devolver un resultado que diga «no se pudo». Eso también avisa, pero no corta nada, y quien llama puede no mirarlo: EJ-N1.21 lo hace así, con `ResultadoDelAlta(Tramo? Tramo, string? Error)` (versión 1, `Tramos.cs:L9`). Cuándo conviene cada camino lo decide [T-N1.4.4](#t-n1-4-4). Tampoco es un error de compilación. El programa compila, y la excepción aparece al correr. Cuando en EJ-N1.13 se quitó la regla del código repetido, la prueba falló con `Expected: <Tramos.Domain.DomainException> But was: null` (`SALIDA.md`, paso 3): esperaba la excepción y no llegó.

**¿Cómo se escribe una clase que es otra ya existente, con nombre propio, sin copiar su código?**

**Respuesta: con herencia: `class Hija : Madre`. `override` cambia un método heredado, y `sealed` cierra la clase para que nadie herede de ella.**

`public class DomainException : Exception` (`DomainException.cs:L4`) dice que `DomainException` es una `Exception` con nombre propio, y `: base(message)` le pasa el mensaje al constructor de la clase de la que hereda (`L6`): «When you declare an instance constructor in a derived class, you can call a constructor of a base class. To do that, use the `base` keyword» ([*Instance constructors*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/instance-constructors)). `CodigoDeTramo` cambia el `ToString` que todo tipo hereda: `public override string ToString() => Valor;` (`CodigoDeTramo.cs:L39`). Microsoft: «Use the `override` modifier to extend or modify the abstract or virtual implementation of an inherited method» ([*override*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/override)). Y el mismo tipo se declara `sealed` (`L9`): «it prevents other classes from inheriting from that class» ([*sealed*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/sealed)). En [U-N1.9](#u-n1-9) vas a ver la herencia antes que en el tramo, junto con un **constructor primario**: `public class TramosContext(DbContextOptions<TramosContext> options) : DbContext(options)` (EJ-N1.17, `Data/TramosContext.cs:L9`). Los parámetros van entre paréntesis después del nombre de la clase («You place any parameters in parentheses following the type name»), y se pueden pasar a la clase madre («They can be passed to a base constructor», misma página de *Instance constructors*). El código del tramo usa el constructor común (`AltaDeTramoHandler.cs:L15`). **Qué no es:** implementar una interfaz. Se escribe con los mismos dos puntos, `class FakeTramoRepository : ITramoRepository` (`FakeTramoRepository.cs:L9`), pero no hereda código: sólo promete cumplir un contrato (pregunta más abajo; desarrollo en [T-N1.1.3](#t-n1-1-3)).

**¿Qué dato o qué método pertenece a la clase misma y no a cada tramo que se crea con ella?**

**Respuesta: el miembro `static`, o `const` si es un valor fijo que se conoce al compilar.**

`Tramo.ProgresivaMaximaKm` vale `999_999.999m` para todos los tramos (`Tramo.cs:L34`; el `_` separa miles para leer mejor, y la `m` dice que es `decimal`). `Tramo.Crear` es un método `static`: se llama sobre la clase, `Tramo.Crear(…)`, porque todavía no hay un tramo al que pedírselo (`L46`). **Qué no es:** un dato de cada objeto. `Codigo` y `Superficie` cambian de un tramo a otro y no son `static`.

**¿Cómo se limita un dato a unos pocos valores con nombre, para escribir `Superficie.Pavimentada` y no un número o un texto suelto?**

**Respuesta: con una enumeración, `enum`.**

`Superficie` tiene dos valores, `Pavimentada = 1` y `NoPavimentada = 2` (`Superficie.cs:L7-L12`). Con eso, un nombre mal escrito, como `Superficie.Pavimentda`, no compila: `error CS0117: 'Superficie' does not contain a definition for 'Pavimentda'` (`EJ-N1.13-Alta-De-Tramo/SALIDA-Ejercicios-CSharp.md`, paso 5). **Qué no es:** un conjunto cerrado. Un número cualquiera se convierte en `enum` sin error: en el laboratorio de Lab-Documentos, «`(EstadoProducto)99` compila y no lanza: ToString() = '99', IsDefined = False» (captura `V08-enum-y-valor.txt`, SDK 10.0.400; `ARQ`). Por eso `Tramo.Crear` pregunta `Enum.IsDefined(superficie)` antes de aceptar el valor (`Tramo.cs:L52`), y `Superficie` empieza en 1: el valor por omisión de un `enum` es 0, y así 0 quiere decir «nadie eligió» (`Superficie.cs:L9-L10`). La prueba `Crear_sin_elegir_la_superficie_se_rechaza` lo comprueba, y está entre las 21 de Domain que pasaron en EJ-N1.12 (`SALIDA.md`). Tampoco es el catálogo de la base, que guarda valores con código estable y se enseña en [U-N2.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4).

**¿Cómo se escribe una lista que sólo acepta tramos, o una tarea que al terminar entrega un `Guid`, sin inventar un tipo distinto para cada clase?**

**Respuesta: con un tipo genérico, que recibe entre `<` y `>` el tipo con que trabaja: `List<Tramo>`, `Task<Guid>`.**

`List<T>` es una colección que crece, y `T` es el lugar del tipo. `List<Tramo>` sólo acepta tramos (`FakeTramoRepository.cs:L11`), y el compilador lo controla: «The compiler enforces type safety. You can't accidentally add a `string` to a `List<int>`» ([*Generic types and methods*](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics)). `Task<Tramo?>` es una tarea que entrega un tramo, o nada (`ITramoRepository.cs:L10`; el `?` se explica más abajo, y `Task` en [T-N1.1.3](#t-n1-1-3)). **Qué no es:** una clase nueva por cada tipo. `List<Tramo>` y `List<CodigoDeTramo>` son la misma `List<T>` con distinto argumento.

**¿Cómo se le pasa a un método una condición corta, para que la pruebe con cada elemento, sin escribir aparte un método con nombre?**

**Respuesta: con una expresión lambda, por ejemplo `t => t.Id == id`.**

Microsoft la define así: «Use a *lambda expression* to create an anonymous function. Use the lambda declaration operator `=>` to separate the lambda's parameter list from its body» ([*Lambda expressions*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)). En `Guardados.FirstOrDefault(t => t.Id == id)`, `t` es cada tramo de la lista y lo que sigue a `=>` es la condición (`FakeTramoRepository.cs:L14`). La lambda se convierte en un **delegado**, un tipo que representa un método: «If it returns a value, convert it to one of the `Func` delegate types» (misma página). **Qué no es:** el nombre de un método que ya existe. `All(char.IsAsciiDigit)` (`CodigoDeTramo.cs:L29`) responde la misma pregunta sin lambda, porque la condición ya tiene nombre. Tampoco es el `=>` de `public decimal LongitudKm => ProgresivaDestinoKm - ProgresivaOrigenKm;` (`Tramo.cs:L26`). Esa flecha no recibe ningún elemento: es una propiedad que se calcula cada vez que se lee, escrita en una línea. Eventos y delegados propios no aparecen en el código de esta guía ([T-N1.0.1](#t-n1-0-1)).

**¿Cómo se le pregunta algo a una colección entera (si hay alguno así, cuál es el primero así, si todos cumplen) sin escribir el bucle?**

**Respuesta: con los operadores de consulta de LINQ, como `Any`, `FirstOrDefault` y `All`.**

`Guardados.Any(t => t.Codigo == codigo)` responde si ya hay un tramo con ese código (`FakeTramoRepository.cs:L17`). `limpio[2..].All(char.IsAsciiDigit)` responde si todos los caracteres después del prefijo son dígitos (`CodigoDeTramo.cs:L29`). Son métodos de extensión que se suman a toda colección: «The most common extension members are the LINQ standard query operators that add query functionality to the existing […] `IEnumerable<T>` types» ([*Extension members*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods)). **Qué no es:** SQL, ni una consulta a la base. En el repositorio falso, `Any` recorre una lista en memoria. Con EF Core, la misma lambda puede llegar a la base como un árbol de expresión, que el proveedor traduce: cuando se llama a `Queryable.Select`, «the parameter type is an expression tree type» ([*Lambda expressions*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)). Eso se ve en [U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1). Tampoco es LINQ todo lo que se llama igual. `Prefijos.Contains(limpio[..2])` (`CodigoDeTramo.cs:L28`) parece el `Contains` de LINQ, pero `Prefijos` es un arreglo (`L11`), y en C# 14 un arreglo puede tomar otro método: Microsoft muestra `array.Contains(num)` con el comentario «binds to MemoryExtensions.Contains», porque «span-based methods like the ones from the `System.MemoryExtensions` class bind in more scenarios» ([*Breaking change: C# 14 overload resolution with span parameters*](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/10.0/csharp-overload-resolution)). La línea 28 del caso toma ese método y no el de LINQ: en el `.dll` compilado, `CodigoDeTramo.Crear` llama a `System.MemoryExtensions::Contains<…>`, y la línea 29, a `System.Linq.Enumerable::All<…>` (`EJ-N1.13-Alta-De-Tramo/SALIDA-Ejercicios-CSharp.md`, paso 6). La misma página advierte que, dentro de un árbol de expresión, ese enlace puede causar «runtime exceptions when compiled with interpretation», y eso importa en [U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), cuando EF Core traduce una consulta con un arreglo.

**¿Cómo dice el código que un dato puede faltar, y cómo se pregunta si falta?**

**Respuesta: con `?` después del tipo (`CodigoDeTramo?`) y con el patrón `is null`.**

Un tramo cargado desde QGIS puede no tener código, así que `Codigo` es `CodigoDeTramo?` (`Tramo.cs:L12-L16`), y `EstaIncompleto => Codigo is null` pregunta si falta (`L28`). Con `<Nullable>enable</Nullable>` en el proyecto (`EJ-N1.13.Tramos.Domain.csproj:L8`), el compilador avisa cuando el código usa sin preguntar un valor que puede faltar. El build de EJ-N1.13 dio 0 avisos (`SALIDA.md`, paso 1). **Qué no es:** una validación al correr. «The runtime behavior of your program is unchanged. Nullable reference types are entirely a compile-time feature» ([*Nullable reference types*](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/nullable-reference-types)). Si venís de React con TypeScript, la misma página lo compara con `strictNullChecks`: «C# uses static analysis and warning diagnostics instead of a separate type». Tampoco es una cadena vacía: `""` no es `null`, y por eso `CodigoDeTramo.Crear` pregunta las dos cosas con `string.IsNullOrWhiteSpace` (`CodigoDeTramo.cs:L23`). Dos patrones más del mismo archivo: `Valor[..6]` toma los seis primeros caracteres, que son la ruta (`L16`), y `["RN", "RH", "RI"]` es una expresión de colección, «the `[1, 2, 3]` literal syntax» (misma página), que arma el arreglo de prefijos (`L11`).

**¿Cómo se le suma un método a un tipo que no escribiste, para llamarlo con un punto como si fuera suyo?**

**Respuesta: con un método de extensión, un método `static` cuyo primer parámetro lleva `this`.**

«Extension members enable you to "add" methods to existing types without creating a new derived type, recompiling, or otherwise modifying the original type», y antes de C# 14 se declaran agregando «the `this` modifier to the first parameter of a static method» ([*Extension members*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods)). Desde C# 14 hay una segunda forma, que vas a ver en la documentación: «Beginning with C# 14, there are two syntaxes», y la nueva agrupa los miembros en un bloque `extension(…) { … }` (misma página; [*What's new in C# 14*](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)). El código de esta guía usa la primera, con `this`. Ya los usás con LINQ. En la guía, el primero escrito a mano aparece en [U-N1.3](#u-n1-3): `public static IServiceCollection AddInfrastructure(this IServiceCollection services)` (EJ-N1.14, `…Infrastructure/DependencyInjection.cs:L14`). En la cadena del tramo llega con EJ-N2.7: `public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? cadenaDeConexion)` (`DependencyInjection.cs:L17`). Gracias a él, `Program.cs` puede escribir `services.AddInfrastructure(…)`. Para qué sirve eso se ve en [T-N1.10.4](#t-n1-10-4). Para verlos hace falta el `using` de su espacio de nombres: «Extension methods are only in scope when you explicitly import the namespace into your source code with a `using` directive» (misma página). **Qué no es:** herencia, ni un cambio del tipo original. Tampoco reemplaza un método que el tipo ya tiene: «extension members always have lower priority than instance (or static) members defined in the type itself» (misma página).

Las cuatro preguntas que siguen son de los rasgos que desarrolla [T-N1.1.3](#t-n1-1-3), que allá las formula con sus palabras. Aquí van la pregunta y la línea del caso; la respuesta, el «qué no es», la definición con su fuente oficial y el desarrollo están allá.

**¿Cómo pide una parte del código algo que necesita (guardar un tramo, saber si un código ya existe) sin nombrar quién lo hace ni cómo?**

`public interface ITramoRepository` (`ITramoRepository.cs:L8`) declara tres métodos sin cuerpo, y `FakeTramoRepository` los escribe para las pruebas (`FakeTramoRepository.cs:L9`).

**¿Cómo se escribe un valor que vale por lo que dice y no por dónde está guardado, de modo que dos códigos `RN99990020` cuenten como el mismo?**

`public sealed record CodigoDeTramo` (`CodigoDeTramo.cs:L9`); también el pedido del alta, `AltaDeTramoCommand` (`AltaDeTramoCommand.cs:L6`).

**¿Cómo se impide que alguien arme un tramo con `new` y se saltee las reglas?**

`private Tramo() { }` (`Tramo.cs:L40`), y el único camino es `Tramo.Crear` (`L46`).

**¿Cómo espera un método una respuesta que tarda, como la de una base, sin dejar el programa parado mientras tanto?**

`public async Task<Guid> Handle(…)` (`AltaDeTramoHandler.cs:L22`) espera con `await` la respuesta del puerto de rutas (`L28`).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Cada concepto se aprende sobre una línea del alta del tramo: el `enum` de la superficie, la excepción del dato inválido, el `?` del código que falta | C4: la superficie es un `enum`, y su valor 0 «sin elegir» se rechaza en el dominio |
| E2 | El bacheo valida sus valores de catálogo con los mismos rasgos: excepción y conjunto de valores | Que el bacheo use un `enum` o una tabla de catálogo lo decide [U-N2.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4), no este tema |
| E3 | El tramo sin código que llega desde QGIS es la razón del `CodigoDeTramo?` | C5: el dato parcial no es un error del programa; `EstaIncompleto` lo dice |
| E4 a E7 · No aplica | El lenguaje no cambia al levantar en otra computadora (E4), en las extensiones fuera del compromiso (E5, E6) ni al armar la lista de tareas, que no tiene código (E7) | — |

En C1, con la línea C, el asistente puede escribir `(Superficie)0` o un `List<object>` sin que nada falle al compilar. Leer con las preguntas de la parte 2 es lo que permite rechazarlo en la revisión (criterio de esta guía).

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo con id: el material de C# es A CONSTRUIR y no tiene carpeta propia en el repositorio de guías. Las líneas de la parte 2 son del código de EJ-N1.12 y EJ-N1.13 (ver [T-N1.0.1](#t-n1-0-1), parte 4), que se construyó y se corrió. Lo que sigue son dos ejercicios para escribir a mano sobre una copia de `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/`. Las dos pruebas se corrieron tal como están, sobre esa copia, y pasan junto con las 21 que ya tenía el proyecto (`EJ-N1.13-Alta-De-Tramo/SALIDA-Ejercicios-CSharp.md`, paso 3). El criterio para darlas por buenas es tuyo: `dotnet test` tiene que quedar en verde con tu prueba nueva incluida. Cada prueba lleva `[Test]`, un **atributo**: una marca entre corchetes que NUnit, la biblioteca de pruebas del caso, usa para encontrarla. El caso fija NUnit 4.3.2 (`Directory.Packages.props`), publicada en nuget.org el 2024-12-28 ([NUnit 4.3.2](https://www.nuget.org/packages/NUnit/4.3.2); la estable vigente es la 5.0.0, un salto de versión mayor que el caso no adoptó).

La copia y las corridas, como las hizo la salida (pasos 0 y 3), desde la raíz del repositorio de guías y con el SDK de `global.json`. La copia lleva `global.json` y `Directory.Packages.props`, de donde salen la versión del SDK y las de los paquetes:

```bash
mkdir -p /tmp/w/Ejemplos/01-Clean && cp global.json Directory.Packages.props /tmp/w/ \
  && cp -r Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo /tmp/w/Ejemplos/01-Clean/
cd /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo
dotnet test tests/EJ-N1.13.Tramos.Domain.Tests          # antes de escribir: 21 en verde
# con los dos archivos escritos: 23 en verde, cada una con su nombre
dotnet test tests/EJ-N1.13.Tramos.Domain.Tests --logger "console;verbosity=normal"
```

**Ejercicio 1: excepción.** Escribí una prueba que pida un tramo con el destino igual al origen y lea el motivo de la excepción. Precondición: la copia compila y sus pruebas pasan.

```csharp
// tests/EJ-N1.13.Tramos.Domain.Tests/ExcepcionTests.cs
namespace Tramos.Domain.Tests;

public class ExcepcionTests
{
    [Test]
    public void La_excepcion_trae_el_motivo()
    {
        var error = Assert.Throws<DomainException>(
            () => Tramo.Crear(null, Superficie.Pavimentada, 5m, 5m));

        Assert.That(error!.Message, Does.Contain("mayor que la de origen"));
    }
}
```

El texto que busca la prueba sale de `Tramo.cs:L59`. El `!` le dice al compilador que `error` no es `null` en ese punto, y la página de Microsoft pide usarlo poco: «Use `!` sparingly» ([*Nullable reference types*](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/nullable-reference-types)). `Assert.Throws` corre el código que le pasás para «verify that it throws a particular exception», y si la excepción llega, la devuelve: «returns an Exception, rather than void, if the Assert is successful»; además pide ese tipo exacto: «Assert.Throws requires that exact type to be thrown» ([NUnit, *Assert.Throws*](https://docs.nunit.org/articles/nunit/writing-tests/assertions/classic-assertions/Assert.Throws.html)). Qué pasa si la excepción no llega lo muestra una corrida del caso con su hermana para métodos `async`, `Assert.ThrowsAsync`: la prueba falló con `Expected: <Tramos.Domain.DomainException> But was: null` (EJ-N1.13, `SALIDA.md`, paso 3).

**Ejercicio 2: lambda, LINQ y `null`.** Escribí una prueba que arme una lista con un tramo sin código y otro con código, y cuente los incompletos.

```csharp
// tests/EJ-N1.13.Tramos.Domain.Tests/IncompletosTests.cs
namespace Tramos.Domain.Tests;

public class IncompletosTests
{
    [Test]
    public void Se_cuentan_los_tramos_sin_codigo()
    {
        var tramos = new List<Tramo>
        {
            Tramo.Crear(null, Superficie.Pavimentada, 0m, 3m),
            Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.NoPavimentada, 3m, 7.5m),
        };

        Assert.That(tramos.Count(t => t.EstaIncompleto), Is.EqualTo(1));
    }
}
```

El código `RN99990020` y las progresivas son ILUSTRATIVO: los datos de ejemplo del caso. Los dos archivos no llevan `using System.Linq;` ni `using NUnit.Framework;`: los da el proyecto, con `<ImplicitUsings>enable</ImplicitUsings>` y `<Using Include="NUnit.Framework" />` (`EJ-N1.13.Tramos.Domain.Tests.csproj`).

**Falla provocada, para leer el rojo.** En el ejercicio 2, cambiá `Is.EqualTo(1)` por `Is.EqualTo(2)` y corré `dotnet test tests/EJ-N1.13.Tramos.Domain.Tests --filter "FullyQualifiedName~IncompletosTests"`: la prueba tiene que fallar, y el mensaje dice qué esperaba y qué obtuvo (`EJ-N1.13-Alta-De-Tramo/SALIDA-Ejercicios-CSharp.md`, paso 4):

```text
  Failed Se_cuentan_los_tramos_sin_codigo [28 ms]
  Error Message:
     Assert.That(tramos.Count(t => t.EstaIncompleto), Is.EqualTo(2))
  Expected: 2
  But was:  1
```

Dónde: los ejercicios no tienen carpeta propia; su salida es `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/SALIDA-Ejercicios-CSharp.md` del repositorio de guías. Las líneas citadas son de la revisión `aa7a889`, y la captura del `enum`, de Lab-Documentos `19fa5b9`: `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Variantes/capturas/V08-enum-y-valor.txt` (SDK 10.0.400, 2026-09-21).

#### 5. Preguntas guía

- En `CodigoDeTramo.Crear`, ¿qué línea rechaza un código mal formado, y qué rasgo del lenguaje usa para avisarlo?
  - *Pista:* el primer bloque de [T-N1.0.2, parte 2](#t-n1-0-2); el archivo entero está en [T-N1.1.3, parte 4](#t-n1-1-3).
- Te pasan un `Tramo.Crear(null, (Superficie)7, 0m, 3m)`. ¿Compila? ¿Qué línea de `Tramo.cs` lo frena, y por qué hace falta?
  - *Pista:* el bloque del `enum` en [T-N1.0.2, parte 2](#t-n1-0-2), con su «Qué no es».
- ¿Qué diferencia hay entre el `=>` de `LongitudKm` y el de `t => t.Id == id`?
  - *Pista:* el «Qué no es» del bloque de la lambda, en [T-N1.0.2, parte 2](#t-n1-0-2).
- ¿Cuándo no aplica? Cuando el rasgo no aparece en el código que vas a leer (eventos, delegados y estructuras propias, en esta guía). Se estudia cuando aparezca, con la plantilla del anexo.
  - *Pista:* las filas «no aparecen» de [T-N1.0.1, parte 4](#t-n1-0-1) y la plantilla de [T-N1.0.2, parte 7](#t-n1-0-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `Superficie` empieza en 0 y nadie pregunta si el valor existe | Empieza en 1 y `Tramo.Crear` llama a `Enum.IsDefined` |
| `string Codigo` y un `""` para decir «falta» | `CodigoDeTramo? Codigo` y `is null` para preguntarlo |
| Un `foreach` con una bandera para saber si ya existe el código | `Guardados.Any(t => t.Codigo == codigo)` |
| Un `!` en cada línea para callar los avisos | Preguntar `is null` antes de usar el valor |

**Antipatrones.** Atrapar una excepción para no hacer nada con ella. Creer que un `enum` sólo admite sus nombres. Leer el `?` como si validara al correr. Escribir un método de extensión para cambiar un método que el tipo ya tiene, que nunca se va a llamar.

**Puntos clave.**
- Una excepción corta el método y viaja hasta quien la atrape; cuándo usarla lo decide [T-N1.4.4](#t-n1-4-4).
- Un `enum` le pone nombre a un número, pero no lo cierra: hace falta `Enum.IsDefined`.
- Lambda y LINQ le preguntan cosas a una colección sin escribir el bucle.
- El `?` hace que el compilador avise; no frena nada al correr.
- Un método de extensión se llama con un punto, pero es un `static` con `this`.

#### 7. Anexo

Plantilla comentada de la ficha de un concepto. Sirve para un rasgo que todavía no aparece, cuando aparezca:

```markdown
**<¿Qué necesidad del código resuelve, dicha sin el nombre del rasgo?>**

**Respuesta: <el rasgo, en una frase>.**

<La línea del código del caso donde aparece, con archivo y línea.>
**Qué no es:** <el rasgo vecino que se confunde, y por qué no responde la pregunta>.
<La fuente: la página oficial con fecha, o la salida de una corrida.>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Pregunta | ¿Qué problema tenía el código antes de usar el rasgo? ¿La pregunta se entiende sin conocer el nombre? |
| Respuesta | ¿Cómo lo nombra la documentación oficial? |
| Línea del caso | ¿Dónde lo veo en el código del tramo, y en qué revisión? |
| Qué no es | ¿Con qué otro rasgo lo confundiría alguien que recién lo ve? |
| Fuente | ¿Lo dice una página que abrí, con su fecha, o una salida capturada? |

**Lista de verificación.**
- [ ] La pregunta no contiene el nombre del rasgo.
- [ ] La línea citada existe en la revisión que nombrás.
- [ ] El «qué no es» nombra un rasgo vecino.
- [ ] Ninguna salida se escribió sin haberla corrido.

**Fuentes.**
- Microsoft Learn, consultadas el 2026-12-09: [*Lambda expressions*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions); [*Nullable reference types*](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/nullable-reference-types); [*Extension members*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods); [*Generic types and methods*](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics); [*Instance constructors*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/instance-constructors); [*override*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/override); [*sealed*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/sealed); [*What's new in C# 14*](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14); [*Breaking change: C# 14 overload resolution with span parameters*](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/10.0/csharp-overload-resolution).
- NUnit, consultadas el 2026-12-09: [*Assert.Throws*](https://docs.nunit.org/articles/nunit/writing-tests/assertions/classic-assertions/Assert.Throws.html); [NUnit 4.3.2 en nuget.org](https://www.nuget.org/packages/NUnit/4.3.2).
- `ARQ` (Lab-Documentos, revisión `19fa5b9`), L549, L993, L2739 y L2782; del mismo repositorio, `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Variantes/capturas/V08-enum-y-valor.txt`.
- Repositorio de guías, revisión `aa7a889`: `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/`, `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/` (con sus `SALIDA.md`) y `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/`; revisión `b2428a1`: `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/`; revisión `73a6603`: `Directory.Packages.props`; revisión `264647b`: `Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/`, `EJ-N1.17-Alta-Esquema-Clasico/` y `EJ-N1.21-Arranque-Tres-Versiones/`; y la salida de los ejercicios, `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/SALIDA-Ejercicios-CSharp.md`.

<a id="u-n1-9"></a>
## U-N1.9 Del esquema vista, servicio y DAL a Clean: problemas, preguntas y clases

Marca PPS: esencial (la apertura, porque sin ella el cierre no tiene con qué comparar; el cierre ejercita el punto 2 de la definición de terminado del Plan de Trabajo de la PPS, [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3))

**Qué es.** Antes de aprender Clean conviene mirar cómo se escribe hoy, casi siempre, el alta de un tramo: una página con un formulario, un servicio que guarda y una clase que es la tabla. Esta unidad toma esa alta ya escrita, EJ-N1.17, la lee sin cambiarla y marca dónde duele: qué hay que levantar para comprobar una regla y a quién le llega una columna nueva. No se trata de mostrar un error: con una aplicación y pocas reglas, ese esquema es una arquitectura legítima. Se lee en dos bloques. La apertura, acá, abre la guía con el esquema conocido y sus cuatro problemáticas. El cierre, después de [U-N1.5](#u-n1-5), vuelve al mismo código con lo aprendido y responde en qué capa de Clean va cada clase y qué pregunta la ubicó.

**Para quién.** El practicante (perfiles A, B y C del Plan) que va a construir el alta del tramo (E1) y la del bacheo (E2), con el método tradicional o con SDD (desarrollo guiado por especificaciones: el código se escribe con asistencia a partir de una especificación; C1), para el panel web (C2; los escenarios E1 a E7 y los contextos C1 a C5 están en el [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). También quien llega con la pregunta «¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?» (CON-2): entra por la guía 3, [U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4), y sigue en el cierre de esta unidad.

**Qué deja.**
- Apertura: en el código de EJ-N1.17, señalar la línea que obliga a levantar la base para comprobar una regla del alta y el cambio de la tabla que llega a la pantalla sin que nadie lo decida. Se comprueba reproduciendo los pasos 5 y 7 de su `SALIDA.md` (las órdenes, en [T-N1.9.2, parte 4](#t-n1-9-2)), o leyéndolos allí, y explicando por qué las mismas siete reglas de EJ-N1.13 pasan con la base apagada (paso 6).
- Cierre: escribir la traducción del alta de un esquema al otro: para cada clase o línea de EJ-N1.17, la pieza de Clean, su capa y la pregunta que la ubicó. Se comprueba con el punto 2 de la definición de terminado del Plan de Trabajo de la PPS (Anexo B; la definición, en [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3)), «Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias», leído con el criterio que fija [T-N1.9.4](#t-n1-9-4), y con la pregunta de identificación de la unidad: dada una clase del esquema clásico, como `TramoService.Guardar`, decir a qué pieza de Clean pasa y con qué pregunta la ubicaste.

**Qué hay que saber antes.**
- Apertura: [U-N1.0](#u-n1-0) (esta guía, «El C# que el proyecto exige»). La ficha de [T-N1.0.1](#t-n1-0-1) ubica en EJ-N1.17 casi todo el C# que aparece acá: clase y propiedad, herencia, constructor primario, `Task` con `async` y `await`, lambdas y excepciones. Conviene armarla antes de leer.
- Apertura: abrir una terminal y correr una orden se da por sabido, como en [U-N1.1](#u-n1-1). Correr EJ-N1.17 pide Docker, que enseña el complemento de Entorno ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2)); para la apertura alcanza con leer su salida registrada.
- Cierre: esta apertura, [U-N1.4](#u-n1-4) (la entidad `Tramo` y sus reglas, EJ-N1.12) y [U-N1.5](#u-n1-5) (el caso de uso del alta, sus puertos y sus siete pruebas sin base, EJ-N1.13). Qué prueba lleva cada capa es de la guía 2, [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4), y cómo se escribe una prueba unitaria, de [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2): el cierre las nombra y no las explica.
- Cierre: cómo se llega de la historia a las tareas técnicas es de la guía 3, [U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4); acá se remite en una línea.
- La historia HC-2 (el alta del tramo) y el diccionario de datos v1 se dan hechos en [`Caso-De-Estudio.md`](../../01-Marco-De-Referencia/Caso-De-Estudio.md) (§3.2 y §4.3). Cómo se escriben se aprende en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Ejemplo base.** Las cuatro secciones usan el mismo ejemplo, EJ-N1.17. La apertura lo lee y lo anota; el cierre lo traduce a la cadena de código de la guía (EJ-N1.11 a EJ-N1.13).

**EJ-N1.17 (AC, con `SALIDA.md`).**
- **Qué demuestra.** El alta de un tramo escrita en el esquema clásico: un solo proyecto web, repartido en las carpetas `Pages/`, `Services/`, `Data/` y `Models/`. La clase `Models/Tramo.cs` es a la vez la tabla, el formulario y la respuesta del listado. Sus pruebas (código que llama al alta y comprueba el resultado, escrito con NUnit 4.3.2) comprueban las mismas siete reglas del alta que EJ-N1.13, pero contra PostgreSQL, porque en este esquema no hay otra forma.
- **Precondiciones.** El SDK que fija `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; para las pruebas, una base PostgreSQL, la imagen `postgis/postgis:18-3.7` (el ejemplo usa PostgreSQL y no PostGIS); red para el primer *restore* (la descarga de los paquetes). Los paquetes salen del `Directory.Packages.props` de la raíz del repositorio de guías: `Microsoft.EntityFrameworkCore` y `Microsoft.EntityFrameworkCore.Relational` 10.0.12, y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3.
- **Resultado esperado.** El de la corrida del 2026-12-09, con el SDK y la base de las precondiciones (la huella de la base, el *digest*, es `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`): el build da 0 avisos y 0 errores; con la base, las 8 pruebas en verde; con la base apagada, las siete del alta en rojo; con la misma conexión apagada, las siete de EJ-N1.13 en verde; una propiedad nueva en `Models/Tramo.cs` aparece sola en el JSON del listado; sin la variable de la conexión, las 8 quedan ignoradas, no fallan.
- **Dónde.** `Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/` del repositorio de guías, con `README.md` y `SALIDA.md`. La carpeta entró al repositorio en la revisión `aa7a889`.
- **Datos.** Los del conjunto de ejemplo del caso (`Caso-De-Estudio.md` §3.1): las rutas `RN9999`, `RN9998` y `RH0001`, y el tramo `RN99990020`, pavimentado, de 0 a 12,5 km. El alta prueba con `RN99990040`, del km 20 al 31,5, y la cuenta `carga.norte`. Son ILUSTRATIVOS, como los nombres de las clases (`TramoService`, `TramosContext`).

Para correrlo, desde la raíz del repositorio de guías (la orden completa, con cada paso, está en `SALIDA.md`; las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# la base, con los datos en memoria: se borran al pararla
docker run -d --rm --name ej-n1-17-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# esperar a que la base acepte conexiones: puede tardar (150 s en una corrida, 2 s en otra)
until docker exec ej-n1-17-pg pg_isready -h localhost -U postgres -q; do sleep 2; done

# el SDK, en la misma red que la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n1-17-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx

docker stop ej-n1-17-pg
```

Si `dotnet test` arranca antes de que la base esté lista, las pruebas no la encuentran, como en el paso 5 (allí, a propósito): por eso la espera. La espera usa `pg_isready`, el programa de PostgreSQL que dice si la base ya acepta conexiones. Esta secuencia se corrió en ese orden, con dos diferencias que `SALIDA.md` explica (la base en primer plano, en otra terminal, y el SDK sin `-it`): la espera respondió a los 2 s, y `dotnet test` terminó así (`SALIDA.md`, «La secuencia de la guía, con la espera de `pg_isready`»):

```text
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 2 s - AltaDeTramo.Tests.dll (net10.0)
```

En la otra corrida registrada, el contenedor del SDK abrió la red y la base se sumó a ella; allí la base tardó 150 s (`SALIDA.md`, «Espera de la base»).

La variable `ConnectionStrings__TramosPruebas` es sólo de las pruebas: cada clase de pruebas crea su propia base a partir de ese nombre, la borra y la vuelve a crear en cada prueba.

**Temas.** Apertura: [T-N1.9.1 El esquema conocido y su modelo de persistencia](#t-n1-9-1) · [T-N1.9.2 Las cuatro problemáticas](#t-n1-9-2). Cierre, después de [U-N1.5](#u-n1-5): [T-N1.9.3 Las preguntas que ubican cada pieza](#t-n1-9-3) · [T-N1.9.4 Del backlog a las clases: el alta del tramo en los dos esquemas](#t-n1-9-4).

```mermaid
flowchart LR
  A["U-N1.9 apertura"] --> B["U-N1.1 a U-N1.4"]
  B --> C["U-N1.5"]
  C --> D["U-N1.9 cierre"]
```

<a id="t-n1-9-1"></a>
### T-N1.9.1 El esquema conocido y su modelo de persistencia

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.17 (AC; ejemplo base del capítulo, ver [U-N1.9](#u-n1-9))

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer, en un código que ya existe, las tres capas del esquema clásico (la pantalla, la lógica y el acceso a datos), hacia dónde apuntan sus dependencias y qué clase usan todas para hablar de la tabla.

**Qué se necesita.** C# básico ([U-N1.0](#u-n1-0)) y el código de EJ-N1.17, que se lee y no se escribe.

Es el punto de partida de la guía: lo que muchos ya escribieron, o lo que encuentran al abrir un proyecto ajeno. Una página recibe el formulario, se lo pasa a un servicio, y el servicio lo guarda con el acceso a datos, usando en todo el recorrido una misma clase que tiene una propiedad por columna. La sección no lo critica: lo nombra con precisión, para que la sección siguiente pueda señalar dónde duele y el cierre pueda traducirlo pieza por pieza.

#### 2. Definición

Una **capa** es una parte del código que agrupa una responsabilidad, como mostrar, decidir o guardar. Es una separación lógica, no física: «*Layers* represent logical separation within the application» (Microsoft Learn, *Common web application architectures*, `MS`, «What are layers?»).

**¿Quién depende de quién cuando la página guarda un tramo?**

**Respuesta: en el esquema clásico, la página depende del servicio y el servicio depende del acceso a datos; la flecha baja de la pantalla hacia la base.**

Las tres capas tienen siglas en inglés: UI (*user interface*, la pantalla), BLL (*Business Logic Layer*, la lógica del negocio) y DAL (*Data Access Layer*, el acceso a datos). Microsoft las describe así: «users make requests through the UI layer, which interacts only with the BLL. The BLL, in turn, can call the DAL for data access requests» (`MS`, «Traditional "N-Layer" architecture applications»). En EJ-N1.17 la UI es una **página**: en ASP.NET Core con Razor Pages, un archivo `.cshtml` con su clase `.cshtml.cs`, que atiende una dirección del sitio (`/Tramos/Alta`). La BLL es `TramoService` y la DAL es `TramosContext`. Cada una recibe la siguiente en su constructor: así se ve quién depende de quién. **Qué no es:** un *tier*, que es una máquina o un proceso aparte. «It's possible, and quite common, to have an N-Layer application that is deployed to a single tier» (`MS`), y EJ-N1.17 es eso: tres capas en una sola aplicación. Tampoco es la regla de dependencia de Clean, que da vuelta la última flecha para que la lógica no dependa de la base; se enseña en [T-N1.2.1](#t-n1-2-1).

**¿Qué separa la página, el servicio y el acceso a datos cuando todo vive en un mismo proyecto?**

**Respuesta: sólo las carpetas, que ordenan el código pero no le impiden a ninguna clase usar a otra.**

Un proyecto nuevo de ASP.NET Core «starts out as a simple "all-in-one" monolith», y la separación se hace con carpetas: «The default template includes separate folders for MVC pattern responsibilities of Models, Views, and Controllers, as well as additional folders for Data and Services» (`MS`, «All-in-one applications»). La misma página indica dónde va la lógica: «Business logic should reside in services and classes within the Models folder». EJ-N1.17 sigue ese reparto con Razor Pages (`Pages/` en lugar de `Views/` y `Controllers/`), y su archivo de proyecto lo dice en un comentario: «Las carpetas ordenan el código, pero no restringen quién usa a quién: todo ve a todo» (`EJ-N1.17.AltaDeTramo.csproj:L4-L5`). **Qué no es:** el esquema en varios proyectos, uno por capa. Cuando la aplicación crece, «applications often evolve into multi-project solutions, where each project is considered to reside in a particular *layer*» (`MS`); las flechas siguen apuntando hacia la base, pero ahora el compilador las controla. Qué es un proyecto y cómo uno usa a otro se enseña en [T-N1.1.2](#t-n1-1-2).

**¿Qué clase le pasa el servicio al acceso a datos para guardar un tramo, y qué clase devuelve el acceso a datos al leerlo?**

**Respuesta: el modelo de persistencia, una clase con una propiedad por columna de la tabla, que el ORM convierte en fila al guardar y en objeto al leer.**

Un **ORM** (*object-relational mapper*) es el programa que traduce clases a tablas y filas a objetos; el de esta guía es EF Core, y su dueño es [U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1). En EJ-N1.17 el modelo de persistencia es `Models/Tramo.cs`, y `TramosContext` le dice a EF Core que hay una tabla de tramos (`DbSet<Tramo>`). La guía de arquitectura de referencia nombra este objeto por la pregunta que responde, «¿Qué forma tiene la tabla?» (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`, §7.1), y describe a quien viene de este esquema: «Quien viene de organizar una solución con clases planas en `Models/`, un servicio por concepto y DTOs para lo que viaja ya escribió todas las piezas de esta guía» (`ARQ` §7.4); un DTO es un objeto plano que sólo transporta datos, y se trata en la parte de la API ([T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)). Sin ORM, la costumbre es la misma con otra herramienta: una clase por tabla, una propiedad por columna, y el SQL escrito a mano en la capa de datos. **Qué no es:** un error. «[…] con una sola aplicación y pocas reglas, el esquema página → servicio → EF Core en un único proyecto es una arquitectura legítima» (`ARQ` §2.8). Tampoco es todavía la clase que Clean usa para el tramo: la diferencia entre las dos se ve en [U-N1.4](#u-n1-4) y se mide en el cierre ([T-N1.9.3](#t-n1-9-3)).

```mermaid
flowchart LR
  P["Pages/Tramos/Alta.cshtml.cs<br/>página (UI)"] --> S["Services/TramoService<br/>servicio (BLL)"]
  S --> D["Data/TramosContext<br/>acceso a datos (DAL)"]
  D --> B[("PostgreSQL")]
  P -.-> M["Models/Tramo<br/>la tabla"]
  S -.-> M
  D -.-> M
```

Las flechas llenas son «recibe en su constructor»; las punteadas, «usa la clase». Las tres capas usan `Models.Tramo`: ése es el dato que la sección siguiente vuelve problema.

**Si viste Spring.** Es el mismo esquema con otros nombres: «`@Repository`, `@Service`, and `@Controller` are specializations of `@Component` for more specific use cases (in the persistence, service, and presentation layers, respectively)» ([Spring Framework 7.1.0, *Classpath Scanning and Managed Components*](https://docs.spring.io/spring-framework/reference/core/beans/classpath-scanning.html)). La anotación nombra la capa; la flecha del controlador al servicio y del servicio al repositorio es la misma de este diagrama.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo en el esquema que muchos ya conocen: el punto de partida para comparar | C1: con el método tradicional o con SDD, el esquema que se lee es el mismo. C2: en EJ-N1.17 la pantalla vive en el mismo proyecto que la base; el panel Blazor de la guía es otra aplicación (N4) |
| E2 | El alta del bacheo tendría la misma forma: `BacheoService` con el contexto y una clase `Models/Bacheo` | Ninguno: la lectura es la misma |
| E3 | No aplica en la apertura: la geometría se corrige desde QGIS directo contra la base, sin pasar por la página ni por el servicio | — |
| E4 | No aplica: levantar en otra computadora pide lo mismo en los dos esquemas | — |
| E5, E6 | No aplica: la captura sin conexión y la revisión en oficina no tienen un esquema clásico que leer en esta guía | — |
| E7 | Antes de escribir código, reconocer qué esquema tiene el sistema que se recibe | Si el esquema conviene o no se decide con la escalera de [T-N1.7.1](#t-n1-7-1) |

#### 4. Ejemplos concretos

**EJ-N1.17 (AC; ejemplo base, ver [U-N1.9](#u-n1-9)).** Esta sección usa la estructura del proyecto y tres de sus archivos. Las rutas son relativas a `Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/`.

```text
EJ-N1.17-Alta-Esquema-Clasico.slnx
src/EJ-N1.17.AltaDeTramo/            un solo proyecto web
  Pages/Tramos/Alta.cshtml(.cs)      la página del alta (UI)
  Pages/Tramos/Index.cshtml(.cs)     el listado, en HTML y en JSON (UI)
  Services/TramoService.cs           el servicio (BLL)
  Data/TramosContext.cs              el acceso a datos (DAL)
  Models/Tramo.cs, Models/Ruta.cs    las clases de las tablas
  Program.cs
tests/EJ-N1.17.AltaDeTramo.Tests/    las pruebas, que piden PostgreSQL
```

La clase de la tabla. Un **atributo** de C# es una etiqueta entre corchetes que se pone sobre una propiedad para que otra pieza la lea: `[Required]` dice «obligatorio», `[StringLength]` fija el largo, `[Range]` el rango y `[Precision(9, 3)]` le dice a EF Core la precisión de la columna.

```csharp
// src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AltaDeTramo.Models;

/// <summary>
/// La clase de la tabla «Tramos»: una propiedad por columna. Es la misma clase en todo el recorrido:
/// la página la recibe del formulario, el servicio la guarda y la base la devuelve.
/// Algunas reglas viven aquí, como atributos, y sólo las comprueba la página (ModelState).
/// </summary>
public class Tramo
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "El código de tramo es obligatorio.")]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "El código de tramo tiene diez caracteres.")]
    public string Codigo { get; set; } = "";

    /// <summary>Los seis primeros caracteres del código. La completa el servicio.</summary>
    public string RutaCodigo { get; set; } = "";

    [Required(ErrorMessage = "La superficie es obligatoria.")]
    public string Superficie { get; set; } = "";

    [Precision(9, 3)]
    [Range(0, 999999.999, ErrorMessage = "La progresiva de origen va de 0 a 999999.999 km.")]
    public decimal ProgresivaOrigenKm { get; set; }

    [Precision(9, 3)]
    [Range(0, 999999.999, ErrorMessage = "La progresiva de destino va de 0 a 999999.999 km.")]
    public decimal ProgresivaDestinoKm { get; set; }

    /// <summary>La pone el servicio al guardar.</summary>
    public DateTime FechaDeCarga { get; set; }

    /// <summary>La cuenta que cargó el tramo. La pone el servicio al guardar.</summary>
    public string? CargadoPor { get; set; }
}
```

El acceso a datos:

```csharp
// src/EJ-N1.17.AltaDeTramo/Data/TramosContext.cs
using AltaDeTramo.Models;
using Microsoft.EntityFrameworkCore;

namespace AltaDeTramo.Data;

/// <summary>
/// El acceso a datos (DAL): el contexto de EF Core con las clases de Models, que son las tablas.
/// </summary>
public class TramosContext(DbContextOptions<TramosContext> options) : DbContext(options)
{
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Ruta> Rutas => Set<Ruta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ruta>().HasKey(r => r.Codigo);
        modelBuilder.Entity<Tramo>().HasIndex(t => t.Codigo).IsUnique();
        modelBuilder.Entity<Tramo>()
            .HasOne<Ruta>().WithMany().HasForeignKey(t => t.RutaCodigo).OnDelete(DeleteBehavior.Restrict);
    }
}
```

El servicio, con el método que el cierre va a partir en piezas:

```csharp
// src/EJ-N1.17.AltaDeTramo/Services/TramoService.cs
using AltaDeTramo.Data;
using AltaDeTramo.Models;
using Microsoft.EntityFrameworkCore;

namespace AltaDeTramo.Services;

/// <summary>
/// La lógica del alta (BLL): recibe la clase de la tabla, comprueba lo suyo y la guarda con el contexto.
/// </summary>
public class TramoService(TramosContext db)
{
    public async Task<Tramo> Guardar(Tramo tramo, string usuario)
    {
        tramo.Codigo = tramo.Codigo.Trim().ToUpperInvariant();

        if (tramo.ProgresivaDestinoKm <= tramo.ProgresivaOrigenKm)
            throw new InvalidOperationException("La progresiva de destino tiene que ser mayor que la de origen.");

        tramo.RutaCodigo = tramo.Codigo[..6];

        // Para saber si la ruta existe, el servicio le pregunta a la base.
        if (!await db.Rutas.AnyAsync(r => r.Codigo == tramo.RutaCodigo))
            throw new InvalidOperationException($"La ruta {tramo.RutaCodigo} no existe.");

        // Para saber si el código está repetido, también.
        if (await db.Tramos.AnyAsync(t => t.Codigo == tramo.Codigo))
            throw new InvalidOperationException($"Ya existe un tramo con el código {tramo.Codigo}.");

        tramo.Id = Guid.NewGuid();
        tramo.FechaDeCarga = DateTime.UtcNow;
        tramo.CargadoPor = usuario;

        db.Tramos.Add(tramo);
        await db.SaveChangesAsync();
        return tramo;
    }

    public Task<List<Tramo>> Listar() => db.Tramos.OrderBy(t => t.Codigo).ToListAsync();
}
```

`Program.cs` registra las dos piezas para que .NET las cree y se las pase a quien las pide en su constructor (`AddDbContext<TramosContext>` y `AddScoped<TramoService>`, L8 y L9); cómo funciona ese registro es de [U-N1.10](#u-n1-10).

**Qué anotar.** Tres marcas en el código, con lápiz o con comentarios en una copia:
1. Arriba de cada archivo, su capa: UI, BLL, DAL o «la tabla».
2. Al lado de cada constructor, la flecha: `TramoService` recibe `TramosContext` (L10); la página del alta recibe `TramoService` (`Pages/Tramos/Alta.cshtml.cs:L11`).
3. Cada lugar donde aparece `Models.Tramo`: la página lo recibe del formulario, el servicio lo guarda, el contexto lo mapea y el listado lo devuelve.

La salida lo confirma desde el lado de los paquetes: el único proyecto trae EF Core y el proveedor de PostgreSQL, así que la pantalla, el servicio y los datos comparten las mismas dependencias (`SALIDA.md`, paso 2):

```text
Project 'EJ-N1.17.AltaDeTramo' has the following package references
   [net10.0]: 
   Top-level Package                               Requested   Resolved
   > Microsoft.EntityFrameworkCore                 10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  
```

#### 5. Preguntas guía

- En un proyecto que no escribiste, ¿cómo sabés a qué capa pertenece una clase sin mirar en qué carpeta está?
  - *Pista:* mirá qué recibe en su constructor y a quién llama; el primer bloque y el diagrama de [T-N1.9.1, parte 2](#t-n1-9-1).
- Si mañana la columna `Superficie` cambia de nombre, ¿qué archivos de EJ-N1.17 tenés que tocar, y en qué capa está cada uno?
  - *Pista:* «Qué anotar», punto 3, en [T-N1.9.1, parte 4](#t-n1-9-1).
- ¿Qué haría falta para que la página del alta no pudiera usar `TramosContext` directamente?
  - *Pista:* la referencia de proyecto, en [T-N1.1.2, parte 2](#t-n1-1-2), y el segundo bloque de [T-N1.9.1, parte 2](#t-n1-9-1).
- ¿Cuándo no aplica? Cuando el código nace en Clean y no hay un esquema previo que leer: entonces el tema sirve sólo como contraste. Y cuando la aplicación es una sola, con pocas reglas, el esquema no es un problema que haya que resolver ([T-N1.7.1](#t-n1-7-1)).
  - *Pista:* las filas «No aplica» de [T-N1.9.1, parte 3](#t-n1-9-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El servicio es la lógica, así que no depende de la base» | «`TramoService` recibe `TramosContext` en su constructor: la lógica depende del acceso a datos» |
| «Las carpetas separan las capas» | «Las carpetas ordenan; en un proyecto, cualquier clase puede usar a cualquier otra» |
| «Este esquema está mal hecho» | «Es legítimo con una aplicación y pocas reglas; su costo aparece con señales que se pueden medir ([T-N1.9.2](#t-n1-9-2))» |
| «`Models/Tramo.cs` es el modelo» | «`Models/Tramo.cs` es el modelo de persistencia, y además lo usan la página y el listado» |

**Antipatrones.** Caricaturizar el esquema para que Clean quede bien; juzgar la capa de una clase por el nombre de su carpeta; confundir capa con *tier*; describir el esquema sin decir qué clase recorre todas las capas.

**Puntos clave.**
- El esquema clásico tiene tres capas, UI, BLL y DAL, y la flecha baja de la pantalla a la base.
- En un solo proyecto, las capas son carpetas, y una carpeta no le impide nada a nadie.
- El modelo de persistencia es la clase de la tabla, una propiedad por columna; en este esquema la usan las tres capas.
- No es un error: es legítimo con una aplicación y pocas reglas.

#### 7. Anexo

Plantilla comentada de la **ficha de lectura de un esquema**, sin archivo propio: se completa una fila por clase del código que se recibe.

| Clase | Capa | Qué recibe en su constructor | A quién llama | Qué clase de la tabla usa |
| --- | --- | --- | --- | --- |
| `TramoService` | BLL | `TramosContext` | `db.Rutas`, `db.Tramos`, `SaveChangesAsync` | `Models.Tramo` |

| Campo | Pregunta que lo completa |
| --- | --- |
| Clase | ¿Qué clase del proyecto estoy leyendo? |
| Capa | ¿Muestra, decide o guarda? Si hace más de una cosa, se anotan todas |
| Qué recibe en su constructor | ¿De quién depende para existir? |
| A quién llama | ¿Qué otra capa usa al trabajar? |
| Qué clase de la tabla usa | ¿Qué clase de `Models/` (o equivalente) atraviesa esta capa? |

**Lista de verificación.**
- [ ] Cada clase tiene su capa anotada, y no por la carpeta sino por lo que recibe y lo que llama.
- [ ] Las flechas del diagrama son las de los constructores, y ninguna sube de la base a la pantalla.
- [ ] Está marcada la clase que recorre todas las capas.
- [ ] La ficha no juzga: describe.

**Fuentes.** Microsoft Learn, [*Common web application architectures*](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures) (`MS`), apartados «All-in-one applications», «What are layers?» y «Traditional "N-Layer" architecture applications», consultado el 2026-12-09. Spring Framework 7.1.0, [*Classpath Scanning and Managed Components*](https://docs.spring.io/spring-framework/reference/core/beans/classpath-scanning.html), consultado el 2026-12-09. [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público, consultado el 2026-12-09), revisión `19fa5b9`: [`Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md) (`ARQ`), §2.8 (L531), §7.1 y §7.4 (L2272). Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/` y su `SALIDA.md`, 2026-12-09, SDK 10.0.403; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.1.

<a id="t-n1-9-2"></a>
### T-N1.9.2 Las cuatro problemáticas

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.17 (AC; ejemplo base, ver [U-N1.9](#u-n1-9)); EJ-N1.19 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A señalar, en el código del esquema clásico, cuatro problemáticas con su línea y su prueba: la lógica depende de la base (P1), comprobar una regla pide la base (P2), la tabla llega a la pantalla (P3) y las reglas quedan repartidas (P4).

**Qué se necesita.** [T-N1.9.1](#t-n1-9-1), y la salida registrada de EJ-N1.17 (o Docker para reproducirla).

Una problemática no es una opinión sobre el código: es una pregunta con una respuesta que se mide. ¿Qué hay que levantar para comprobar la regla del tramo? ¿A quién le llega una columna nueva? EJ-N1.17 responde las dos con una corrida, y la compara con EJ-N1.13, que prueba las mismas siete reglas sin base. Las cuatro problemáticas no aparecen siempre: aparecen con su señal, y esa señal es la que justifica el resto de la guía.

#### 2. Definición

La pregunta del tema es una sola: **¿qué hay que levantar para comprobar la regla del tramo, y a quién alcanza un cambio de columna?** Se responde con cuatro conceptos, uno por problemática.

**¿Qué necesita tener a mano la lógica del alta para poder ejecutarse?**

**Respuesta (P1): el acceso a datos concreto y, casi siempre, una base funcionando: la lógica depende de la base.**

Microsoft lo dice del esquema en capas: la BLL, «which usually holds the most important logic in the application, is dependent on data access implementation details (and often on the existence of a database)» (`MS`, «Traditional "N-Layer" architecture applications»). En EJ-N1.17 se ve en el constructor, `TramoService(TramosContext db)` (`Services/TramoService.cs:L10`), y en las tres líneas que usan el contexto: `db.Rutas.AnyAsync(...)` (L22), `db.Tramos.AnyAsync(...)` (L26) y `db.SaveChangesAsync()` (L34). **Qué no es:** «usar una base de datos». Toda versión del alta guarda en PostgreSQL; el problema no es la base, sino que la regla no pueda correr sin ella. EJ-N1.19 muestra el mismo problema en su forma más chica: una clase del negocio que escribe SQL compila sin aviso cuando todo está en un proyecto, y deja de compilar cuando se separa (parte 4).

**¿Qué hay que poner en marcha para comprobar que el alta rechaza un tramo con el destino antes del origen?**

**Respuesta (P2): una base PostgreSQL de prueba, aunque esa regla no le pregunte nada a la base.**

«Testing business logic in such an architecture is often difficult, requiring a test database» (`MS`, mismo apartado). En EJ-N1.17 no hay dónde poner otra cosa en lugar del contexto: para llamar a `Guardar` hace falta un `TramosContext`, y el contexto necesita una base. La salida lo mide. Con la conexión apuntada al 5433, un puerto de red (el número en el que un programa espera conexiones; nada que ver con el puerto de Clean que se enseña en [T-N1.5.2](#t-n1-5-2)) donde no escucha nadie, caen las siete pruebas del alta, también la de las progresivas, que no consulta la base: la prueba no llega a llamar al servicio, porque antes tiene que preparar su base (`SALIDA.md`, paso 5). Las siete reglas de EJ-N1.13, con la misma conexión apagada, pasan en 87 ms (paso 6). **Qué no es:** la prueba de integración, que sí necesita la base porque su pregunta es otra: si lo que se guarda queda bien guardado. Qué prueba lleva cada capa lo enseña la guía 2, [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4); cómo se logra probar la regla sin base, [U-N1.5](#u-n1-5).

**¿A quién le llega una columna que se agrega a la tabla?**

**Respuesta (P3): a todo el que recibe la clase de la tabla, la pantalla y quien consume el listado incluidos, sin que nadie lo haya decidido.**

La guía de arquitectura de referencia lo dice así: «si la pantalla recibe la Entity, cualquier campo nuevo de la tabla llega al cliente sin que nadie lo haya decidido» (`ARQ` §7.5); la *Entity* es la clase del negocio que se enseña en [U-N1.4](#u-n1-4), y en EJ-N1.17 lo que recibe la pantalla es todavía más: la clase de la tabla. El listado en JSON, el formato de texto con que la aplicación entrega datos a otro programa (`GET /Tramos?handler=Lista`), devuelve `Models.Tramo` tal cual, con `fechaDeCarga` y `cargadoPor`, el nombre de la cuenta que cargó el tramo (paso 4). Ese dato es personal: el caso de estudio dice que el autor «no va en las capas publicadas y sólo se muestra con sesión» (`Caso-De-Estudio.md` §4.5), y aquí sale en una lista que nadie eligió. Al sumar una propiedad a `Models/Tramo.cs`, y nada más, el JSON la trae (paso 7). **Qué no es:** un descuido de quien escribió el listado. `Pages/Tramos/Index.cshtml.cs:L18` devuelve lo que devuelve el servicio; el problema es que la misma clase sea la tabla y la respuesta. Una respuesta con las columnas elegidas a propósito es un contrato de la API, que enseña la guía 1 en [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1).

**¿Dónde quedó escrita cada regla del alta?**

**Respuesta (P4): repartida: unas como atributos en la clase de la tabla, que sólo comprueba la página; otras en el servicio; otras sólo en la base; y alguna en ninguna parte.**

En la plantilla de un solo proyecto, «Business logic is scattered between the Models and Services folders, and there's no clear indication of which classes in which folders should depend on which others» (`MS`, «All-in-one applications»). Los atributos de `Models/Tramo.cs` los comprueba la página con `ModelState.IsValid` (`Pages/Tramos/Alta.cshtml.cs:L21`), la propiedad que dice si los campos recibidos del formulario cumplen esos atributos; y sólo la página: quien llame al servicio por otro camino no pasa por ellos. Una guía de pruebas pública describe la consecuencia cuando las reglas viven en la vista: «Solo se alcanzan por la interfaz» (*Panorama de pruebas automatizadas*, de Lab-Documentos, en adelante `PAN`). La salida lo mide, regla por regla (paso 3):
- el destino antes del origen, la ruta que no existe y el código repetido los rechaza el servicio;
- el código vacío lo rechazaría la página (`[Required]`), pero por el servicio falla al cortar el código: `ArgumentOutOfRangeException`;
- la progresiva `1000000` la rechazaría la página (`[Range]`), pero por el servicio llega a la base y la rechaza la columna: `22003: numeric field overflow`;
- la progresiva `12.3456` no la revisa nadie: la base guarda `12.346`, sin avisar.

La superficie es un `string`, y sus valores viven sólo en el `<select>` de la página, que ofrece «No pavimentada» (`Pages/Tramos/Alta.cshtml:L11-L14`) cuando el catálogo del caso dice `NoPavimentada` (`Caso-De-Estudio.md` §5.2). Ni el servicio ni la configuración de la tabla la revisan (se lee en `TramoService.cs` y `TramosContext.cs`); un alta con una superficie fuera del catálogo no se corrió, y lo que guardaría queda SIN VERIFICAR. **Qué no es:** falta de validación. Las reglas están escritas; el problema es que están en cuatro lugares y que cada camino de entrada ve sólo algunas.

**Qué no son: problemas de siempre.** Aparecen con su señal. «Con una sola aplicación Blazor que corre en el servidor, sin API aparte y con pocas reglas», el esquema página → servicio → EF Core «es la organización por procedimientos que Fowler llama *Transaction Script*»; «El costo aparece cuando se suma un segundo cliente —ahí nace la API, y con ella los DTOs— o cuando las reglas empiezan a repetirse en varias páginas» (`ARQ` §7.6). Cuándo conviene cada escalón es de [T-N1.7.1](#t-n1-7-1).

| Problemática | Línea en EJ-N1.17 | Señal medida (`SALIDA.md`) |
| --- | --- | --- |
| P1, la lógica depende de la base | `TramoService.cs:L10`, `L22`, `L26`, `L34` | El servicio no se puede crear sin `TramosContext` |
| P2, comprobar la regla pide base | `tests/…/BaseDePrueba.cs:L36-L40` (`Preparar`) | Paso 5: 7 de 7 en rojo con la base apagada; paso 6: las de EJ-N1.13, 7 en verde |
| P3, la tabla llega a la pantalla | `Pages/Tramos/Index.cshtml.cs:L18` | Paso 4: `cargadoPor` en el JSON; paso 7: `"notaInterna":null` |
| P4, la regla repartida | `Models/Tramo.cs:L15-L30`; `Alta.cshtml.cs:L21` | Paso 3: el destino antes del origen, la ruta que no existe y el código repetido, en el servicio; el código vacío y el rango, sólo en la página (por el servicio, `ArgumentOutOfRangeException` y la columna, `22003`); los decimales, en ninguna parte |

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las cuatro problemáticas, medidas en el alta del tramo | C1: con B o con C la medida es la misma. C4: la superficie, el único contexto que cambia el cálculo, es justo la que nadie revisa (P4) |
| E2 | El bacheo repetiría P2 y P4: su regla de catálogo también quedaría en la página o en la base | C5: un dato que falta no lo detecta nadie si la regla vive sólo en la página |
| E3 | Lo que entra por QGIS no pasa por la página: las reglas que viven en los atributos no lo alcanzan (P4). Criterio de esta guía; la edición desde QGIS se trata en la guía 1, [U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) | — |
| E4 | No aplica: en otra computadora, los dos esquemas levantan la base para funcionar; la diferencia está en las pruebas | — |
| E5, E6 | No aplica: fuera del compromiso y sin un esquema clásico que medir | — |
| E7 | Saber qué señal miraría el equipo para decidir si sube de escalón | Se decide con [T-N1.7.1](#t-n1-7-1) y se registra en un ADR ([T-N1.7.2](#t-n1-7-2)) |

#### 4. Ejemplos concretos

**EJ-N1.19 (E).** Demuestra que nada impide que una clase del negocio escriba SQL cuando todo está en un proyecto, y que el compilador lo impide cuando se separa en dos. Precondiciones: ninguna, se lee la salida registrada; reproducirla pide el laboratorio de la guía de arquitectura de referencia y Docker. Resultado esperado: en la captura `L06-todo-junto.txt`, `Build succeeded`; en la `L07-separado.txt`, el mismo código falla con `CS0234` y `CS0246` y código de salida 1. Dónde: [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), [`Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L06-todo-junto.txt`](https://github.com/hdcm-dev/Lab-Documentos/blob/203ebd7/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L06-todo-junto.txt) y [`L07-separado.txt`](https://github.com/hdcm-dev/Lab-Documentos/blob/203ebd7/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L07-separado.txt), revisión `203ebd7`, SDK 10.0.400. Los nombres (`Producto`, `ConexionSql`) son los del laboratorio, no los del caso.

En la captura `L06-todo-junto.txt` la clase `Producto` y la clase de acceso a datos `ConexionSql` están en un mismo proyecto, `TodoJunto` (la captura muestra sólo la compilación; el código lo arma el guion del laboratorio, [`lab.sh`, L136-L154](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/lab.sh#L136-L154), revisión `19fa5b9`), y compila:

```text
  TodoJunto -> /tmp/work/TodoJunto/bin/Debug/net10.0/TodoJunto.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)
```

En la captura `L07-separado.txt` el mismo código se reparte en dos proyectos y el negocio ya no ve la clase de datos:

```text
using MyProject.Infrastructure.Persistence;

namespace MyProject.Domain;

public class Producto
{
    public string Nombre { get; set; } = "";

    public void Guardar(ConexionSql conexion) =>
        conexion.Ejecutar($"INSERT INTO Productos VALUES ('{Nombre}')");
}

/tmp/work/MyProject/src/Backend/MyProject.Domain/Producto.cs(1,17): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'MyProject' (are you missing an assembly reference?) [/tmp/work/MyProject/src/Backend/MyProject.Domain/MyProject.Domain.csproj]
/tmp/work/MyProject/src/Backend/MyProject.Domain/Producto.cs(9,25): error CS0246: The type or namespace name 'ConexionSql' could not be found (are you missing a using directive or an assembly reference?) [/tmp/work/MyProject/src/Backend/MyProject.Domain/MyProject.Domain.csproj]
```

La guía de referencia lo resume en una frase: «la regla deja de ser una intención y pasa a ser un error de compilación» (`ARQ` §2.3). Qué significan `CS0234` y `CS0246`, y qué es la referencia que falta, se enseña en [T-N1.1.2](#t-n1-1-2). Aquí importa P1: en un solo proyecto, como EJ-N1.17, el compilador no avisa.

**EJ-N1.17 (AC; ejemplo base, ver [U-N1.9](#u-n1-9)).** Esta sección usa las dos páginas y los pasos 3 a 7 de su `SALIDA.md`. Las páginas:

```csharp
// src/EJ-N1.17.AltaDeTramo/Pages/Tramos/Alta.cshtml.cs
using AltaDeTramo.Models;
using AltaDeTramo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AltaDeTramo.Pages.Tramos;

/// <summary>
/// La página del alta. El formulario llega directo a la clase de la tabla (Models.Tramo).
/// </summary>
public class AltaModel(TramoService service) : PageModel
{
    [BindProperty]
    public Tramo Tramo { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        // Las reglas de los atributos de Models.Tramo sólo se comprueban aquí.
        if (!ModelState.IsValid)
            return Page();

        try
        {
            await service.Guardar(Tramo, User.Identity?.Name ?? "anonimo");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }

        return RedirectToPage("Index");
    }
}
```

```csharp
// src/EJ-N1.17.AltaDeTramo/Pages/Tramos/Index.cshtml.cs
using AltaDeTramo.Models;
using AltaDeTramo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AltaDeTramo.Pages.Tramos;

/// <summary>
/// El listado de tramos, en HTML y en JSON (para el mapa o para otra pantalla).
/// </summary>
public class IndexModel(TramoService service) : PageModel
{
    public List<Tramo> Tramos { get; private set; } = [];

    public async Task OnGetAsync() => Tramos = await service.Listar();

    // GET /Tramos?handler=Lista: la lista, tal como sale de la tabla.
    public async Task<JsonResult> OnGetListaAsync() => new(await service.Listar());
}
```

`[BindProperty]` le pide a Razor Pages que llene la propiedad `Tramo` con los campos del formulario: la página recibe directamente la clase de la tabla. El formulario en un navegador no se corrió; lo que muestra la página con datos inválidos queda SIN VERIFICAR.

Las órdenes de los pasos 3 a 7 son las de `SALIDA.md`. Se escriben dentro del contenedor del SDK, abierto como en la apertura pero con `bash` al final en lugar de `dotnet test …` (`SALIDA.md`, «Cómo se abren los contenedores»), con la base lista y el ejemplo compilado (paso 1, `dotnet build EJ-N1.17-Alta-Esquema-Clasico.slnx`):

```bash
# paso 3: las siete reglas, contra PostgreSQL
dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx --no-build --filter "FullyQualifiedName~ReglasDelAltaConBaseTests" --logger "console;verbosity=detailed"
# paso 4: el listado en JSON
dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx --no-build --filter "FullyQualifiedName~PantallaConBaseTests" --logger "console;verbosity=detailed"
# paso 5: la misma conexión, en el puerto 5433, donde no hay base
ConnectionStrings__TramosPruebas="Host=localhost;Port=5433;Database=tramos_pruebas;Username=postgres;Password=guias" \
  dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx --no-build --filter "FullyQualifiedName~ReglasDelAltaConBaseTests"
# paso 6: las siete de EJ-N1.13, con la misma conexión apagada
ConnectionStrings__TramosPruebas="Host=localhost;Port=5433;Database=tramos_pruebas;Username=postgres;Password=guias" \
  dotnet test ../EJ-N1.13-Alta-De-Tramo/EJ-N1.13-Alta-De-Tramo.slnx --filter "FullyQualifiedName~AltaDeTramoHandlerTests"
# paso 7: con public string? NotaInterna { get; set; } sumada al final de Models/Tramo.cs
dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx --filter "FullyQualifiedName~PantallaConBaseTests" --logger "console;verbosity=detailed"
```

Después del paso 7, la propiedad se quita, como en la salida.

Paso 3, las siete reglas contra PostgreSQL (las líneas que escribe cada prueba):

```text
InvalidOperationException: La progresiva de destino tiene que ser mayor que la de origen.
InvalidOperationException: Ya existe un tramo con el código RN99990020.
InvalidOperationException: La ruta RN1234 no existe.
ArgumentOutOfRangeException: Index and length must refer to a location within the string. (Parameter 'length')
Guardado: RN99990040, ruta RN9999, km 20.000 a 31.500, por carga.norte.
Se pidió 12.3456 y la base guardó 12.346.
DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details. | adentro: PostgresException: 22003: numeric field overflow
```

Paso 5, la falla provocada: la misma conexión, en el puerto de red 5433, donde no hay base. La primera prueba y el resumen:

```text
  Failed El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada [377 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433
  ----> System.Net.Sockets.SocketException : Connection refused

Failed!  - Failed:     7, Passed:     0, Skipped:     0, Total:     7, Duration: 450 ms - AltaDeTramo.Tests.dll (net10.0)
```

Paso 6, las siete reglas de EJ-N1.13 con la misma conexión apagada:

```text
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 87 ms - Tramos.Application.Tests.dll (net10.0)
```

Paso 4 y paso 7: el listado antes y después de sumar `public string? NotaInterna { get; set; }` a `Models/Tramo.cs`, sin tocar la página ni el servicio:

```text
[{"id":"e93917f4-5790-4015-b373-873a675575bb","codigo":"RN99990020","rutaCodigo":"RN9999","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500,"fechaDeCarga":"2026-12-09T09:56:15.00657Z","cargadoPor":"carga.norte"}]
[{"id":"b34c0955-204f-4ef2-ba5d-1411491adb7e","codigo":"RN99990020","rutaCodigo":"RN9999","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500,"fechaDeCarga":"2026-12-09T09:56:33.086115Z","cargadoPor":"carga.norte","notaInterna":null}]
```

El identificador y la fecha cambian en cada corrida.

#### 5. Preguntas guía

- ¿Qué línea del alta clásica dejaría de compilar si la lógica y el acceso a datos fueran proyectos separados y sacaras la referencia a la capa de datos?
  - *Pista:* la fila P1 de la tabla de [T-N1.9.2, parte 2](#t-n1-9-2), y lo que pasa en L07, en la parte 4.
- ¿Qué campo de la tabla aparece hoy en la pantalla sin que nadie lo haya decidido, y cuál de ellos no debería salir sin sesión?
  - *Pista:* el bloque P3 de [T-N1.9.2, parte 2](#t-n1-9-2) y el listado de los pasos 4 y 7, en la parte 4.
- Te piden comprobar sólo la regla de las progresivas. ¿Qué tenés que levantar en EJ-N1.17, y qué en EJ-N1.13?
  - *Pista:* el bloque P2 de [T-N1.9.2, parte 2](#t-n1-9-2) y los pasos 5 y 6, en la parte 4.
- Una regla está como atributo en `Models/Tramo.cs`. ¿Por qué caminos de entrada se cumple y por cuáles no?
  - *Pista:* el bloque P4 de [T-N1.9.2, parte 2](#t-n1-9-2) y su lista.
- ¿Cuándo no aplica? Cuando la aplicación es una sola, sin API aparte ni otro camino de entrada, y las reglas no se repiten: las cuatro problemáticas existen, pero su costo todavía no aparece (`ARQ` §7.6; [T-N1.7.1](#t-n1-7-1)).
  - *Pista:* «Qué no son: problemas de siempre», en [T-N1.9.2, parte 2](#t-n1-9-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Este código es difícil de probar» | «Para comprobar la regla de las progresivas hay que levantar PostgreSQL: con la base apagada caen 7 de 7 (paso 5)» |
| «Se filtran datos» | «El listado publica `cargadoPor`, que el caso pide mostrar sólo con sesión; una columna nueva aparece sola (paso 7)» |
| «Falta validación» | «La validación está en la página: por el servicio, `1000000` llega a la base y `12.3456` se guarda redondeado» |
| «Clean es mejor» | «Con un segundo cliente o reglas repetidas, el costo de este esquema aparece; antes, no» |

**Antipatrones.** Nombrar una problemática sin su línea y sin su prueba; presentar las cuatro como defectos de siempre; tratar la base como el problema (el problema es depender de ella para comprobar una regla); corregir el ejemplo en lugar de leerlo, que en la apertura no se escribe.

**Puntos clave.**
- P1: la lógica recibe el acceso a datos; P2: por eso comprobar una regla pide la base.
- P3: la clase de la tabla es también la respuesta, y una columna nueva llega sola a la pantalla.
- P4: las reglas quedan entre los atributos, el servicio y la base, y cada camino de entrada ve sólo algunas.
- Cada problemática tiene una señal medible; sin señal, no hay problema que resolver.

#### 7. Anexo

Plantilla comentada del **registro de una problemática**, sin archivo propio: una fila por problemática encontrada en un código que se recibe.

| Problemática | Línea | Señal observable | Cómo se comprueba | Cuándo deja de importar |
| --- | --- | --- | --- | --- |
| P2 | `TramoService.cs:L10` | Con la base apagada caen 7 de 7 | Paso 5 de `SALIDA.md` | Una aplicación sola, con pocas reglas |

| Campo | Pregunta que lo completa |
| --- | --- |
| Problemática | ¿Cuál de las cuatro es, P1 a P4? |
| Línea | ¿En qué archivo y en qué línea se ve? |
| Señal observable | ¿Qué pasa, medido, que muestra el problema? |
| Cómo se comprueba | ¿Qué orden lo reproduce, y en qué paso de la salida quedó? |
| Cuándo deja de importar | ¿En qué escenario este costo todavía no aparece? |

**Lista de verificación.**
- [ ] Cada problemática tiene su línea y su señal medida, no una opinión.
- [ ] La señal de P2 se contrastó con una versión que prueba la misma regla sin base.
- [ ] Lo que no se corrió está marcado SIN VERIFICAR.
- [ ] La última columna dice cuándo el esquema sigue siendo legítimo.

**Fuentes.** [`MS`](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures), apartados «All-in-one applications» y «Traditional "N-Layer" architecture applications». [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos): [`ARQ`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md) §2.3 (L415), §7.5 (L2346) y §7.6 (L2352), revisión `19fa5b9`; [`Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/Panorama-De-Pruebas-Automatizadas.md`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/Panorama-De-Pruebas-Automatizadas.md) (`PAN`), §4.3, L594, revisión `19fa5b9`; [`lab.sh`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/lab.sh), L136-L154, revisión `19fa5b9`; capturas [`L06-todo-junto.txt`](https://github.com/hdcm-dev/Lab-Documentos/blob/203ebd7/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L06-todo-junto.txt) y [`L07-separado.txt`](https://github.com/hdcm-dev/Lab-Documentos/blob/203ebd7/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L07-separado.txt), revisión `203ebd7`, SDK 10.0.400. Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/SALIDA.md`, 2026-12-09, SDK 10.0.403 y `postgis/postgis:18-3.7`; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §4.5 y §5.2.

<a id="u-n1-1"></a>
## U-N1.1 Solución, proyecto, referencia y paquete

Marca PPS: esencial

**Qué es.** El caso de estudio va a repartir su código en varios proyectos, y lo van a compilar varias personas en varias computadoras. Esta unidad enseña lo mínimo para que uno de esos proyectos use lo que escribió otro, con qué versión de .NET compila todo el equipo, y qué C# aparece en cuanto el código se reparte. El paquete NuGet se nombra aquí, como vecino de la referencia, y se evalúa en [T-N1.7.3](#t-n1-7-3).

**Para quién.** El practicante que va a armar el esqueleto del caso (escenario E1, contexto C3; los escenarios E1 a E7 y los contextos C1 a C5 están en el [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), con C# básico y sin experiencia previa en soluciones de varios proyectos.

**Qué deja.** Fijar el SDK del repositorio con `global.json`, crear una solución con dos proyectos, unirlos con una referencia y explicar, con la salida del compilador, por qué el `using` solo no alcanza. Se comprueba reproduciendo EJ-N1.1 (su `SALIDA.md`, con la falla provocada) y respondiendo la pregunta de identificación de [T-N1.1.2](#t-n1-1-2) (temario de las guías).

**Qué hay que saber antes.** [U-N1.0](#u-n1-0) (guía 1, «El C# que el proyecto exige»): clase, método y propiedad. Además, abrir una terminal y correr una orden: se da por sabido, porque ninguna unidad del temario lo enseña. Viene de la apertura de [U-N1.9](#u-n1-9), que mostró por qué conviene separar el código; esta unidad muestra con qué se separa.

**Temas.** [T-N1.1.1 Versión de la plataforma](#t-n1-1-1) · [T-N1.1.2 Solución, proyecto, referencia](#t-n1-1-2) · [T-N1.1.3 El C# de la arquitectura](#t-n1-1-3)

<a id="t-n1-1-1"></a>
### T-N1.1.1 Versión de la plataforma

Marca PPS: esencial · Escenarios: E1 · Ejemplos: EJ-N1.1 (E, ver [T-N1.1.2](#t-n1-1-2): sólo el entorno, pasos 0 y 1.2)

#### 1. Resumen ejecutivo

**Qué se aprende.** A elegir la versión de .NET del proyecto por su soporte, y a fijar en un archivo la herramienta con la que compila todo el equipo.

**Qué se necesita.** Una terminal, y el SDK de .NET instalado o la imagen de contenedor del SDK (la orden `docker run` está en [T-N1.1.2, parte 4](#t-n1-1-2)).

El caso lo van a construir varias personas en varias computadoras, y al final alguien lo va a levantar en una que nunca lo tuvo (E4). Si cada uno compila con la versión que tiene instalada, el mismo código puede comportarse distinto y nadie sabe por qué. Dos decisiones lo evitan: qué versión de la plataforma usa el proyecto, elegida por cuánto tiempo recibe parches, y un archivo, `global.json`, que hace que todos compilen con la misma versión del SDK. Esta sección enseña las dos; la siguiente, [T-N1.1.2](#t-n1-1-2), arranca con ese archivo en la carpeta.

#### 2. Definición

El SDK (*software development kit*) es el conjunto de herramientas que crea, compila, prueba y ejecuta código .NET; se usa con una sola orden, `dotnet`, desde la terminal (la guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`, §1.1). El *runtime* es lo que ejecuta el programa ya compilado: «La línea `Version` del SDK es la de la herramienta que compila; la del `Host` es la del runtime que ejecuta» (`ARQ` §0.6). Un número de versión del SDK tiene la forma `x.y.znn`: «`x` is the major version. `y` is the minor version. `z` is the feature band. `nn` is the patch version» ([Microsoft Learn, *global.json overview*](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json)). En `10.0.403`, la versión mayor es 10, la menor 0, la banda de funciones (*feature band*) 4 y el parche 03.

**¿Qué versión de la plataforma conviene para un sistema que tiene que seguir recibiendo parches cuando la práctica termine, y hasta cuándo los recibe?**

**Respuesta: .NET 10, una versión LTS (soporte de largo plazo), con parches hasta el 14 de noviembre de 2028.**

Resuelve elegir por el soporte y no por el número. Microsoft publica dos tipos de versión: «LTS releases get free support and patches for three years. STS releases get free support and patches for two years», y «Even numbered releases are LTS releases». Su tabla dice de .NET 10: «November 11, 2025 | … | LTS | Active | November 14, 2028» ([.NET and .NET Core Support Policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)). El Plan de Trabajo de la PPS fija lo mismo: «C# sobre .NET 10, versión de soporte extendido (seguridad hasta el 14/11/2028), de código abierto; migrar a la siguiente es mantenimiento» (Plan de Trabajo de la PPS, cuerpo, fila «Lenguaje y plataforma»). **Qué no es:** «la última versión». La última es .NET 11, y la misma tabla la da así: «.NET 11 | November 10, 2026 | 11.0.1 | December 8, 2026 | STS | Active | November 14, 2028». Termina el mismo día que .NET 10, así que la fecha sola no decide entre las dos. Desempatan tres cosas: .NET 10 es LTS y .NET 11 es STS; el Plan fija la 10 y trata el paso a la siguiente como mantenimiento; y todas las salidas de esta guía se capturaron con el SDK 10.0.403. Una versión posterior conviene cuando su soporte llega más lejos, y eso se mira en esa página, con la fecha de consulta (criterio de esta guía). .NET 8 y .NET 9 figuran en la misma página entre las versiones sin soporte, con fin el 10 de noviembre de 2026. Tampoco es el número de parche: la página da como último parche de .NET 10 el «10.0.16 | December 8, 2026», y los parches llegan dentro de la misma versión, sin cambiar de plataforma.

**¿Cómo se consigue que cada integrante compile con la misma herramienta, aunque tenga otras instaladas?**

**Respuesta: con un archivo `global.json` en la raíz del repositorio, que fija la versión del SDK.**

Resuelve que el resultado no dependa de la computadora: «The *global.json* file allows you to define which .NET SDK version is used when you run .NET CLI commands». La orden `dotnet` lo busca empezando por «the current working directory», y «searches up through ancestor directories» (*global.json overview*): vale para todo lo que se corra dentro de la carpeta del repositorio o debajo de ella. **Qué no es:** la versión para la que se compila el programa. Eso lo dice el `.csproj` de cada proyecto, con `<TargetFramework>net10.0</TargetFramework>` (salida de EJ-N1.1, paso 1.10b), y Microsoft separa las dos cosas: «Selecting the .NET SDK version is independent from specifying the runtime version a project targets» (misma página). Tampoco es una instalación: si el SDK pedido no está, `global.json` no lo descarga, y la orden falla (parte 4).

El artefacto que deja esta sección es un `global.json` en la raíz, con una versión de un SDK de .NET 10. Es el primer archivo de la carpeta de EJ-N1.1, y con él empieza la pregunta siguiente: ¿qué conjunto de archivos compila ese SDK de una vez? ([T-N1.1.2](#t-n1-1-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El esqueleto del alta del tramo compila con el SDK de `global.json` desde el primer `dotnet new` | C3: igual en el compromiso y en los Bloques 1 y 2 ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E2 | El bacheo se suma a la misma solución, con el mismo `global.json` | Ninguno |
| E4 | Es donde más se nota: en otra computadora, `dotnet` usa el SDK que pide `global.json` o falla si no lo encuentra; con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, el SDK viaja dentro del contenedor | Levantar todo desde cero es del complemento de Entorno, [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) |
| E7 | La versión se decide antes de escribir código y queda en el ADR de la estructura ([T-N1.7.2](#t-n1-7-2)) | C3: el Plan ya fija .NET 10 (Plan de Trabajo de la PPS, cuerpo, fila «Lenguaje y plataforma») |
| E3, E5, E6 | No aplica: QGIS (E3) no compila .NET; la aplicación de captura de E5 es de la guía 7, que declara su propio entorno; la revisión en oficina (E6) no decide versiones | — |

En C1 el archivo es el mismo con las dos [líneas](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas): B, el método tradicional, y C, SDD. Con B, la versión es una decisión del equipo que queda en el ADR; con C, entra en la constitución como restricción, y el agente que genera código la respeta (criterio de esta guía, por analogía con la tabla de referencias del temario).

#### 4. Ejemplos concretos

**EJ-N1.1 (E, ver [T-N1.1.2](#t-n1-1-2)).** Esta sección usa sólo el entorno de ese ejemplo: el `global.json` del repositorio de guías y lo que responde `dotnet`. Muestra qué SDK usa la orden en la carpeta del archivo; con un solo SDK instalado, no distingue si lo eligió el archivo. Precondiciones: el repositorio de guías clonado, y el SDK 10.0.403 instalado o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`.

El archivo, en la raíz del repositorio de guías (no se escribe a mano: se copia):

```json
{
  "sdk": {
    "version": "10.0.403",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
```

- `version` lleva el número completo: el campo «Requires the full version number, such as 10.0.100» y «Doesn't support version numbers like 10, 10.0, or 10.0.x».
- `rollForward` dice qué se acepta si esa versión no está. Con `latestPatch`: «Uses the latest installed patch level that matches the requested major, minor, and feature band with a patch level that's greater than or equal to the specified value. If not found, fails». Es decir, 10.0.403 o un parche posterior de la banda 4, y nada más.
- `allowPrerelease` dice si se aceptan versiones preliminares: «Indicates whether the SDK resolver should consider prerelease versions». Si no se escribe, fuera de Visual Studio las acepta: «If you're **not** in Visual Studio, the default value is `true`»; por eso el archivo lo fija en `false` (las cuatro citas, *global.json overview*).

Resultado esperado, tal como salió en el contenedor (EJ-N1.1, corrida 2, pasos 0 y 1.2, 2026-12-09):

```text
$ dotnet --list-sdks
10.0.403 [/usr/share/dotnet/sdk]
$ dotnet --version
10.0.403
```

`--list-sdks` muestra los SDK instalados, y `--version`, el que va a usar la orden en esa carpeta: el que eligió `global.json`. En el contenedor hay uno solo, así que las dos líneas coinciden con el archivo o sin él: esta salida muestra qué SDK se usa, pero no prueba que lo haya elegido `global.json`. En una computadora con varios SDK, la segunda línea es la que importa. Cuando ningún SDK instalado cumple el archivo, `dotnet` no arranca. Con un `global.json` que pide 10.0.404 con `latestPatch`, en la imagen que tiene sólo 10.0.403, `dotnet --version` sale con 155 (`SALIDA.md`, corrida 3):

```text
$ dotnet --version
The command could not be loaded, possibly because:
  * You intended to execute a .NET application:
      The application '--version' does not exist or is not a managed .dll or .exe.
  * You intended to execute a .NET SDK command:
      A compatible .NET SDK was not found.

Requested SDK version: 10.0.404
global.json file: /tmp/ausente/global.json

Installed SDKs:

Install the [10.0.404] .NET SDK or update [/tmp/ausente/global.json] to match an installed SDK.
```

El aviso nombra la versión pedida y el archivo que la pide. `latestPatch` no acepta un parche anterior: 10.0.403 no cumple un pedido de 10.0.404. `dotnet new` falla igual; sin el archivo, la misma imagen da `10.0.403`. La lista de SDK que sigue a «Installed SDKs:» sale por la salida normal, y en la `SALIDA.md` aparece al final del aviso.

Para un repositorio propio se copia este archivo, o se crea con `dotnet new globaljson`. El laboratorio de `ARQ` lo hizo con `dotnet new globaljson --sdk-version "$(dotnet --version)" --roll-forward latestFeature`, que fija el SDK instalado y deja pasar bandas posteriores (`ARQ` §1.2, captura `L01-nueva-solucion.txt`, SDK 10.0.400). El repositorio de guías elige `latestPatch`, más estricto, porque sus salidas se capturaron con 10.0.403 (criterio de esta guía).

Dónde: `global.json` en la raíz del repositorio de guías (revisión `aa7a889`); salida, `Ejemplos/01-Clean/EJ-N1.1-Solucion-Dos-Proyectos/SALIDA.md`, corridas 2 y 3 (revisión A CONSTRUIR: se fija al versionar la carpeta).

#### 5. Preguntas guía

- Un compañero dice «a mí me compila» y a vos no: ¿qué dos órdenes le pedís que corra en la raíz del repositorio, y qué tienen que mostrar?
  - *Pista:* el resultado esperado de [T-N1.1.1, parte 4](#t-n1-1-1) y el párrafo que lo sigue.
- Te pasan un repositorio con `"rollForward": "latestMajor"`: ¿qué SDK va a usar cada integrante, y qué queda fijo?
  - *Pista:* el campo `rollForward` en [T-N1.1.1, parte 4](#t-n1-1-1) y los antipatrones de la parte 6.
- ¿Qué página y qué fecha mirás antes de proponer pasar a otra versión de .NET?
  - *Pista:* la primera pregunta de [T-N1.1.1, parte 2](#t-n1-1-1) y su «Qué no es».
- ¿Cuándo no aplica? En un guion de una sola persona, que se corre una vez: «If you always want to use the latest SDK version that is installed on your machine, no *global.json* file is needed». En cuanto hay un segundo integrante o una integración continua, aplica: «In CI (continuous integration) scenarios, however, you typically want to specify an acceptable range for the SDK version» (*global.json overview*).
  - *Pista:* la fila E4 de [T-N1.1.1, parte 3](#t-n1-1-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Usamos .NET, la última» | «.NET 10, LTS, con soporte hasta el 14-11-2028, según la página de soporte consultada el 2026-12-09; .NET 11, STS, termina el mismo día, y el Plan y las salidas capturadas fijan la 10» |
| Sin `global.json`: cada uno compila con lo que tiene instalado | `global.json` en la raíz, con la versión completa y `rollForward` escrito |
| `"version": "10.0"` | `"version": "10.0.403"` |
| Cambiar `<TargetFramework>` para «usar otro SDK» | `TargetFramework` dice para qué runtime se compila; el SDK lo elige `global.json` |

**Antipatrones.** Dejar `global.json` en una subcarpeta y correr las órdenes desde la raíz: la búsqueda va hacia arriba, no hacia abajo. Usar `latestMajor` y creer que fija algo: acepta cualquier SDK igual o posterior. Elegir la versión por el número, sin la fecha de fin de soporte.

**Puntos clave.**
- La versión se elige por su soporte: .NET 10 es LTS, hasta el 14-11-2028. .NET 11 es STS y termina el mismo día; desempatan la línea LTS, el Plan y el SDK con que se capturaron las salidas.
- `global.json` fija el SDK que compila; el `.csproj` fija el runtime para el que se compila.
- `dotnet --version`, corrido en la carpeta del repositorio, dice qué SDK se está usando.
- Si el SDK pedido no está, la orden falla; el archivo no instala nada.

#### 7. Anexo

Plantilla comentada de `global.json` (el archivo admite comentarios: «Comments in *global.json* files are supported using JavaScript or C# style comments», *global.json overview*):

```jsonc
{
  "sdk": {
    // ¿Con qué SDK exacto se capturaron las salidas del repositorio? Número completo: mayor.menor.banda y parche.
    "version": "10.0.403",
    // ¿Qué se acepta si esa versión no está instalada? latestPatch: sólo parches posteriores de la misma banda.
    "rollForward": "latestPatch",
    // ¿Se aceptan versiones preliminares? En un repositorio de equipo, no.
    "allowPrerelease": false
  }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `version` | ¿Con qué SDK se capturaron las salidas que el repositorio promete? |
| `rollForward` | ¿Qué diferencia de versión aguanta el equipo sin volver a capturar? |
| `allowPrerelease` | ¿Alguien necesita probar una versión preliminar en este repositorio? |
| `errorMessage` (optativo, desde el SDK 10) | ¿Qué tiene que leer quien no tiene el SDK pedido? «Specifies a custom error message displayed when the SDK resolver can't find a compatible .NET SDK» (*global.json overview*). El repositorio de guías no lo usa |
| Dónde va el archivo | ¿Desde qué carpeta se corren las órdenes? En ésa o en una de arriba |

**Lista de verificación.**
- [ ] La versión elegida tiene soporte vigente, con la fecha de consulta de la página de Microsoft.
- [ ] `global.json` está en la raíz del repositorio, con la versión completa.
- [ ] `rollForward` está escrito, y el equipo sabe qué acepta.
- [ ] `dotnet --version`, corrido en la raíz, da la versión del archivo.

**Fuentes.** [.NET and .NET Core Support Policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) (2026-12-09); [Microsoft Learn, *global.json overview*](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json) (2026-12-09); `ARQ` §0.6, §1.1 y §1.2, en [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md` (versión 2.5.0, revisión `19fa5b9`), con la captura `L01-nueva-solucion.txt` (revisión `203ebd7`); `global.json` y `Ejemplos/01-Clean/EJ-N1.1-Solucion-Dos-Proyectos/SALIDA.md` del repositorio de guías.

<a id="t-n1-1-2"></a>
### T-N1.1.2 Solución, proyecto, referencia

Marca PPS: esencial · Escenarios: E1 · Ejemplos: EJ-N1.1 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A unir dos proyectos de .NET para que uno use las clases del otro, y a leer el error cuando falta esa unión.

**Qué se necesita.** C# básico (clase, método, propiedad), una terminal y el SDK fijado en `global.json` ([T-N1.1.1](#t-n1-1-1)).

El código del caso no vive en un solo archivo: se reparte en proyectos, y un proyecto no ve las clases de otro por estar en la carpeta de al lado ni por llamarse parecido. Lo que lo deja verlas es una línea en su archivo de proyecto, y esa línea tiene dirección. Esta sección muestra esa línea, la falla que aparece sin ella y por qué escribir `using` no la reemplaza. Todo lo que viene después en la guía, empezando por la regla de dependencia ([T-N1.2.1](#t-n1-2-1)), se arma decidiendo hacia dónde apuntan esas líneas.

#### 2. Definición

**¿Qué conjunto de archivos compila .NET de una vez, y entrega como un único archivo de código compilado?**

**Respuesta: el proyecto, un archivo `.csproj` con el código de su carpeta.**

Resuelve qué se compila junto: `dotnet build` convierte cada proyecto en un ensamblado, un `.dll` (`ARQ` §1.1). **Qué no es:** una carpeta. Lo que hace un proyecto es su `.csproj`, que abarca «los archivos de código de su carpeta»; una carpeta vecina con su propio `.csproj` es otro proyecto, aunque esté en la misma solución (`ARQ` §1.1).

**¿Qué archivo junta varios proyectos para abrirlos, compilarlos y probarlos juntos?**

**Respuesta: la solución, que con el SDK 10 es un archivo `.slnx`.**

Resuelve trabajar con varios proyectos a la vez. **Qué no es:** un proyecto; «no compila nada por sí mismo» y no hace que un proyecto vea a otro (`ARQ` §1.1). `dotnet new sln` crea `.slnx` con el SDK 10.0.403 (salida de EJ-N1.1, corrida 1, paso 1.3).

**¿Qué le permite a un proyecto usar los tipos de otro?**

**Respuesta: una referencia de proyecto, la línea `<ProjectReference>` de su `.csproj`, que apunta en una sola dirección.**

Resuelve quién puede conocer a quién: el compilador deja usar los tipos públicos (las clases declaradas `public`, por ejemplo) del proyecto referenciado, «y nunca al revés» (`ARQ` §1.3). **Qué no es:** el `using`. El espacio de nombres (`namespace Viales.Dominio;`) es sólo un nombre que agrupa clases y no crea ninguna dependencia (`ARQ` §1.1). Un `using` «enables you to use types defined in a namespace without specifying the fully qualified namespace» ([Microsoft Learn, *The using directive*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/using-directive)): acorta nombres que el proyecto ya ve, pero no agrega nada que no vea (`ARQ` §1.4). Tampoco es un paquete NuGet (`<PackageReference>`), que trae código de afuera de la solución y se evalúa en [T-N1.7.3](#t-n1-7-3).

```mermaid
flowchart LR
  C["Viales.Consola<br/>(console)"] -->|ProjectReference| D["Viales.Dominio<br/>(classlib)"]
```

La flecha dice que la consola puede usar `Tramo`; el dominio no sabe que la consola existe. Si se agrega también la flecha de vuelta, la orden que la agrega termina bien, pero `dotnet build` falla con `MSB4006`, un error de MSBuild, el motor que ordena la compilación: en la restauración, que corre antes de compilar, no puede decidir qué proyecto va primero (`ARQ` §1.5; captura `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L04-ciclo-compilar.txt` de Lab-Documentos, medido entre dos bibliotecas). El artefacto que deja esta sección, una solución con una flecha, es el que usa la pregunta siguiente: ¿hacia dónde puede apuntar esa flecha sin que el negocio dependa de la base? ([T-N1.2.1](#t-n1-2-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El esqueleto del alta del tramo es una solución con varios proyectos unidos por referencias | C3: en [I0](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos) se entiende sin código; en I1 se construye ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E2 | El bacheo usa los mismos proyectos y las mismas flechas que E1 | Ninguno: no se agrega un proyecto |
| E3 | No aplica: la geometría se corrige desde QGIS, contra la base, sin tocar referencias | — |
| E4 | Las referencias viajan en los `.csproj` del repositorio: en otra computadora, `dotnet build` las sigue sin pasos a mano | Con el SDK de `global.json` ([T-N1.1.1](#t-n1-1-1)) |
| E5 | Fuera del compromiso: un cliente sin conexión que comparta tipos con la API se resuelve en [T-N1.6.3](#t-n1-6-3) | C2: cliente MAUI |
| E6 | No aplica: es revisión en oficina, sin una decisión de proyectos propia | — |
| E7 | Decidir si hace falta un segundo proyecto, antes de escribir código | Ver «¿Cuándo no aplica?» en la parte 5 |

En C1 no hay diferencia de contenido: con B o con C las referencias son las mismas. Con C, la tabla de referencias permitidas entra en la especificación como restricción (el temario de las guías).

#### 4. Ejemplos concretos

**EJ-N1.1 (E).** Demuestra que una consola usa una clase de una biblioteca sólo si tiene la referencia, y que sin ella el `using` no compila. Precondiciones: el SDK de `global.json` (10.0.403) y una carpeta vacía con ese `global.json`; sin instalar el SDK, las mismas órdenes corren dentro de la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el `docker run` que trae la `SALIDA.md` del ejemplo. Los nombres `Viales.Dominio`, `Viales.Consola` y el tramo `RN-0001-A` de 12,5 km son ILUSTRATIVO: inventados para el ejemplo. El código `RN-0001-A` no sigue el formato del diccionario del caso (`Caso-De-Estudio.md` §4.3, por ejemplo `RN99990020`): este ejemplo es anterior al caso y sólo muestra la referencia; desde EJ-N1.11, el código de la guía usa el formato del diccionario.

Sin el SDK instalado, la corrida entera se reproduce con la orden de la `SALIDA.md`, desde la raíz del repositorio de guías, con el guion de la corrida 2 guardado como `ej-n1-1.sh` (está en la misma `SALIDA.md`, «El guion de la corrida 2»); el repositorio se monta sólo para leer (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -v "$PWD":/src:ro -w /tmp \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash -c "$(cat ej-n1-1.sh)"
```

Paso a paso, con el SDK instalado:

```bash
dotnet --version                       # 10.0.403
dotnet new sln -n Viales               # crea Viales.slnx
dotnet new classlib -n Viales.Dominio -o src/Viales.Dominio --framework net10.0
dotnet new console  -n Viales.Consola -o src/Viales.Consola --framework net10.0
rm src/Viales.Dominio/Class1.cs        # la clase vacía que trae la plantilla
```

`classlib` y `console` son plantillas de `dotnet new`: una biblioteca de clases, que no se ejecuta sola, y una aplicación de consola, que sí. La biblioteca trae `Class1.cs`, una clase vacía que el ejemplo no usa, y se borra. Antes de seguir se escriben a mano dos archivos: `Tramo.cs` es nuevo, y `Program.cs` reemplaza el que trae la plantilla de consola.

```csharp
// src/Viales.Dominio/Tramo.cs — public: sin él, la consola no la ve aun con la referencia
namespace Viales.Dominio;

public class Tramo
{
    public string Codigo { get; }
    public double LongitudKm { get; }

    public Tramo(string codigo, double longitudKm)
    {
        Codigo = codigo;
        LongitudKm = longitudKm;
    }

    public string Describir() => $"Tramo {Codigo}: {LongitudKm} km";
}
```

```csharp
// src/Viales.Consola/Program.cs
using Viales.Dominio;

var tramo = new Tramo("RN-0001-A", 12.5);
Console.WriteLine(tramo.Describir());
```

`Program.cs` no tiene clase ni método `Main`: las plantillas de consola usan instrucciones de nivel superior, y `Console` se usa sin `using System;` porque el SDK agrega `using` globales implícitos ([*The using directive*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/using-directive)).

Con los dos archivos escritos, se suman los proyectos a la solución, se agrega la referencia y se compila:

```bash
dotnet sln add src/Viales.Dominio src/Viales.Consola
dotnet add src/Viales.Consola reference src/Viales.Dominio
dotnet build
dotnet run --project src/Viales.Consola --no-build
```

`dotnet add … reference` tiene un alias con el sustantivo primero, `dotnet reference add`, que Microsoft recomienda para guiones y documentación (`ARQ` §1.2).

Resultado esperado: `dotnet add … reference` escribe `<ProjectReference Include="..\Viales.Dominio\Viales.Dominio.csproj" />` en el `.csproj` de la consola; el build da `Build succeeded.` con 0 errores, `Viales.Dominio` se compila antes que `Viales.Consola`, y la corrida escribe `Tramo RN-0001-A: 12.5 km`. El separador decimal depende de la configuración regional: «By default, an interpolated string uses the current culture» ([Microsoft Learn, *String interpolation*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated)), así que en una computadora en español puede verse `12,5`.

**La falla provocada.** Si se quita la referencia y el `using` queda, el build falla con un error `CS` y código de salida 1 (el número que devuelve cada orden al terminar: 0 dice que terminó bien; los códigos `CS` son del compilador de C#). En la captura L03, con dos bibliotecas, salieron `CS0234` (el espacio de nombres «does not exist», porque `MyProject` existía en el proyecto que fallaba) y `CS0246` (el tipo «could not be found»); con el SDK 10.0.403 y los nombres de este ejemplo, el error es uno solo: `Program.cs(1,7): error CS0246: The type or namespace name 'Viales' could not be found (are you missing a using directive or an assembly reference?)` (salida capturada, EJ-N1.1, corrida 2, paso 1.10b). El número entre paréntesis del mensaje es (línea, columna): la línea 1 es el `using`, y lo que el compilador no encuentra es el espacio de nombres entero. La pista está al final: *assembly reference* (`ARQ` §1.4). Para quitarla, la orden lleva la ruta del `.csproj`:

```bash
dotnet remove src/Viales.Consola reference src/Viales.Dominio/Viales.Dominio.csproj
dotnet build src/Viales.Consola
```

⚠ **Trampa:** con la ruta de la carpeta, `dotnet remove … reference src/Viales.Dominio` responde «could not be found», **sale con código 0 y no quita nada**; el build siguiente compila y la falla no aparece. Se midió tres veces: con el SDK 10.0.400 (`L05-quitar-con-carpeta.txt`) y en las dos corridas de EJ-N1.1 con el 10.0.403 (paso 1.10a de la corrida 2). Leé el mensaje, no sólo el código de salida.

Dónde: `Ejemplos/01-Clean/EJ-N1.1-Solucion-Dos-Proyectos/SALIDA.md` en el repositorio de guías (pasos, trampa y falla con el SDK 10.0.403, corrida 2 del 2026-12-09; revisión A CONSTRUIR: se fija al versionar la carpeta); captura L03 con dos bibliotecas, ciclo y trampa con la carpeta, `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/` de Lab-Documentos, `L03`, `L04` y `L05` (revisión `203ebd7`, SDK 10.0.400).

#### 5. Preguntas guía

- ¿Qué proyecto se compila primero, y cómo lo ves en la salida de `dotnet build`?
  - *Pista:* el resultado esperado de [T-N1.1.2, parte 4](#t-n1-1-2).
- Te pasan una solución que no compila con `CS0246` en una línea que usa un tipo de otro proyecto: ¿qué archivo abrís primero, y qué buscás en él?
  - *Pista:* «La falla provocada» de [T-N1.1.2, parte 4](#t-n1-1-2) y la tercera pregunta de la parte 2.
- ¿Por qué una orden que terminó con código 0 puede no haber hecho lo que pediste?
  - *Pista:* la «Trampa» de [T-N1.1.2, parte 4](#t-n1-1-2).
- ¿Cuándo no aplica? Cuando nada del código necesita estar protegido de otra parte: un prototipo o un guion con pocas reglas. Un segundo proyecto sólo impide lo que su referencia no permite; si no hay nada que impedir, no aporta (`ARQ` §1.6).
  - *Pista:* la fila E7 de [T-N1.1.2, parte 3](#t-n1-1-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Agregué el `using` y no anda: falta instalar algo» | «Falta la referencia: el `.csproj` de la consola no tiene `<ProjectReference>` al dominio» |
| «`dotnet remove` dio 0, ya la quité» | «Dio 0 pero dijo *could not be found*: `dotnet list … reference` muestra que sigue» |
| Los dos proyectos se referencian entre sí «para que se vean» | Una sola flecha, elegida a propósito |

**Antipatrones.** Creer que la carpeta vecina o el nombre del espacio de nombres alcanzan; confiar en el código de salida sin leer el mensaje; agregar la flecha de vuelta para «arreglar» un error y caer en `MSB4006`.

**Puntos clave.**
- El proyecto es lo que se compila; la solución sólo los junta.
- Un proyecto usa los tipos de otro sólo con una `<ProjectReference>`, y esa flecha tiene dirección.
- `using` acorta nombres; no da acceso.
- Para quitar una referencia, la ruta del `.csproj`; y siempre se lee el mensaje.

#### 7. Anexo

Plantilla comentada de la referencia, en el `.csproj` del proyecto que usa al otro:

```xml
<ItemGroup>
  <!-- ¿Qué proyecto necesita usar los tipos de cuál? Esta línea va en el que usa. -->
  <!-- ¿La flecha va hacia el centro (T-N1.2.1)? Si va al revés, no se agrega. -->
  <ProjectReference Include="..\Viales.Dominio\Viales.Dominio.csproj" />
</ItemGroup>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `Include` | ¿Cuál es la ruta, relativa a este `.csproj`, del `.csproj` al que se apunta? |
| El archivo donde va | ¿Cuál de los dos proyectos es el que usa? |

**Lista de verificación.**
- [ ] La solución lista los dos proyectos (`dotnet sln list`).
- [ ] `dotnet list <proyecto> reference` muestra la flecha en el sentido elegido, y sólo en ése.
- [ ] `dotnet build` da 0 errores y compila primero el proyecto referenciado.
- [ ] Sin la referencia (quitada con la ruta del `.csproj`), el mismo `using` no compila: el build sale con 1 y un error `CS`.

**Fuentes.** `ARQ` §1.1 a §1.6 ([hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`), con las capturas `L03`, `L04` y `L05` de `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/` (revisión `203ebd7`); [Microsoft Learn, *The using directive*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/using-directive) (2026-12-08); [Microsoft Learn, *String interpolation*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated) (2026-12-08); `Ejemplos/01-Clean/EJ-N1.1-Solucion-Dos-Proyectos/SALIDA.md` del repositorio de guías.

<a id="t-n1-1-3"></a>
### T-N1.1.3 El C# de la arquitectura

Marca PPS: esencial · Escenarios: E1 · Ejemplos: EJ-N1.12 (AC, ver [U-N1.4](#u-n1-4): aquí sólo se leen tres archivos y dos resultados de su salida) · EJ-N1.13 (cadena, ver [U-N1.5](#u-n1-5): aquí sólo se lee un método)

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer tres construcciones de C# que el código de la guía usa desde que se reparte en capas: la interfaz, el `record` y el constructor privado; y a leer un método que espera una respuesta con `async`, `await` y `Task<…>`.

**Qué se necesita.** El C# de [U-N1.0](#u-n1-0) (clase, método, propiedad, `new`) y el proyecto con su referencia de [T-N1.1.2](#t-n1-1-2).

La consola de EJ-N1.1 se escribe con una clase común. El dominio del tramo, no: pide decir qué se necesita sin decir cómo (una interfaz), que dos valores con los mismos datos cuenten como iguales (un `record`) y que un objeto sólo se pueda crear pasando por sus reglas (un constructor privado). Y el alta del tramo le pregunta cosas a la base, que tarda en contestar: el método espera con `await`. Esta sección enseña qué hace cada una en el lenguaje, sobre el código real del tramo. Por qué la arquitectura las usa lo dicen otras secciones: la interfaz, [T-N1.3.1](#t-n1-3-1); el `record` y el constructor privado, [U-N1.4](#u-n1-4); el caso de uso que espera, [U-N1.5](#u-n1-5).

#### 2. Definición

Esta sección no tiene una pregunta propia (el temario de las guías). Como en [T-N1.0.2](#t-n1-0-2), el material la construye concepto por concepto: una pregunta para cada uno de los cuatro rasgos que el inventario de [T-N1.0.1](#t-n1-0-1) manda aquí.

**¿Cómo declara una parte del código lo que necesita que otro haga, sin saber quién lo hace?**

**Respuesta: una interfaz declara qué tiene que saber hacer un tipo, sin decir cómo; la clase que la implementa pone el cómo.**

Resuelve que una parte del código pida algo sin depender de quién lo hace: «An interface defines a contract. Any `class`, `record`, or `struct` that implements that contract must provide an implementation of the members defined in the interface» ([Microsoft Learn, *interface keyword*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface)). `ARQ` la define como «Tipo de C# que declara métodos sin implementarlos» (`ARQ`, Anexo D, L2782). **Qué no es:** una clase con código. C# permite que una interfaz traiga un cuerpo («An interface can define a default implementation for a member», misma página), pero en esta guía ninguna lo usa. Tampoco es la «interfaz de usuario», la pantalla: comparten la palabra y nada más.

**¿Qué tipo hace que dos objetos con los mismos datos cuenten como iguales, sin escribir la comparación?**

**Respuesta: un `record` es un tipo cuyos objetos son iguales cuando guardan los mismos datos.**

Resuelve comparar valores por lo que dicen y no por dónde están en memoria. Microsoft lo contrapone a la clase: en una clase, «two objects are equal if they refer to the same object in memory»; en un `record`, «two objects are equal if they are of the same type and store the same values» ([Microsoft Learn, *Records*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)). **Qué no es:** una entidad, el objeto que tiene identidad propia aunque cambien sus datos (`ARQ` §3.1). Dos tramos con los mismos datos siguen siendo dos tramos, y la misma página lo advierte: «records and record structs aren't appropriate for use as entity types in Entity Framework Core». Tampoco es sinónimo de «no se puede cambiar»: «While records can be mutable, they're primarily intended for supporting immutable data models» (misma página).

**¿Cómo se impide crear un objeto con `new` sin pasar por el método que comprueba sus reglas?**

**Respuesta: un constructor `private` deja crear el objeto sólo desde adentro de su clase; desde afuera hay que pasar por un método `static` que lo crea.**

Resuelve que no haya un `new` que se saltee las reglas: «If a class has one or more private constructors and no public constructors, other classes (except nested classes) cannot create instances of this class», y se usa «when a method is called to obtain an instance of a class» ([Microsoft Learn, *Private Constructors*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/private-constructors)). **Qué no es:** el *setter* privado, `{ get; private set; }`, que deja leer la propiedad desde cualquier lugar y cambiarla sólo desde adentro (`ARQ` §3.1): uno cierra la creación y el otro la modificación. Tampoco es la regla: el constructor privado sólo cierra la puerta; la regla está en el método que crea, y es tema de [U-N1.4](#u-n1-4).

**¿Cómo espera un método una respuesta que tarda, como la de la base, sin dejar bloqueado el hilo que lo corre?**

**Respuesta: con `await` sobre una tarea (`Task`), dentro de un método marcado `async`.**

Resuelve que un servidor no se quede quieto mientras la base contesta. Microsoft lo dice así: cuando escribís programas de servidor, «you don't want to block threads that might be serving other requests». Una `Task` es un objeto «that represents the ongoing work»; `await` «provides a nonblocking way to start a task, then continue execution when the task completes»; y el modificador `async` en la firma «signals to the compiler that the method contains an `await` expression and contains asynchronous operations» ([Microsoft Learn, *Asynchronous programming*](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)). `ARQ` lo define como «Forma de escribir operaciones que esperan sin bloquear el hilo» (Anexo D, L2739). **Qué no es:** hacer varias cosas a la vez. La misma página separa lo asincrónico de lo paralelo: preparar un desayuno «is a good example of asynchronous work that isn't parallel». En el código de la guía, cada `await` espera a que termine su tarea antes de seguir con la línea siguiente.

Las tres construcciones y la espera con `await` dejan el código del dominio del tramo listo para leer. La interfaz es la que usa la pregunta de [T-N1.3.1](#t-n1-3-1): ¿cómo guarda el dominio un tramo si no puede nombrar la base?

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El dominio del tramo usa las tres: `Tramo`, clase con constructor privado; `CodigoDeTramo`, `record` con constructor privado; `ITramoRepository`, interfaz (EJ-N1.12). El alta suma un `record` más, `AltaDeTramoCommand` (EJ-N1.13) | C3: en I1 sobre una entidad de ejemplo, en I2 sobre el tramo ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E2 | El bacheo es una clase con constructor privado y un `Crear`, como el tramo (EJ-N2.14) | Ninguno |
| E5 | Fuera del compromiso: los tipos que un cliente MAUI comparte con la API son del proyecto `Contracts` ([T-N1.6.3](#t-n1-6-3)) | C2: cliente MAUI |
| E3, E4, E6, E7 | No aplica: son construcciones del lenguaje, que no cambian según quién edite la geometría (E3), dónde se levante el sistema (E4), cómo se revise en oficina (E6) ni cómo se planifique antes del código (E7) | — |

En C1 no hay diferencia de contenido. Con C, el código lo propone un agente, y quien lo revisa tiene que reconocer estas tres construcciones para saber si el agente respetó la regla: un `new Tramo()` desde afuera, por ejemplo, no compila (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N1.12 (AC, ver [U-N1.4](#u-n1-4)).** El ejemplo se construye y se explica en U-N1.4; esta sección sólo lee tres de sus archivos y dos resultados de su salida. Precondiciones: ninguna para leer; para correrlo, las de U-N1.4. Los códigos y las progresivas son ILUSTRATIVO, con el formato del diccionario (`Caso-De-Estudio.md` §4.3).

Los nombres cambian respecto de EJ-N1.1. Desde EJ-N1.11, el código del caso usa el espacio de nombres `Tramos.<Capa>`, con las capas nombradas en inglés (`Domain`, `Application`, `Infrastructure`, `Contracts`, `WebAPI`), como los proyectos del laboratorio de `ARQ` (`MyProject.Domain`). La carpeta de cada proyecto lleva delante el id del ejemplo (`src/EJ-N1.12.Tramos.Domain/`), pero el espacio de nombres no lo lleva: es `Tramos.Domain`. Qué hace cada capa lo enseña [U-N1.6](#u-n1-6).

La interfaz, en el proyecto del dominio:

```csharp
namespace Tramos.Domain;

/// <summary>
/// Lo que el dominio necesita para guardar y buscar tramos, dicho sin nombrar la base: es un
/// puerto. La implementación vive en Infrastructure; en las pruebas, un repositorio falso.
/// Lo usa el caso de uso del alta (EJ-N1.13).
/// </summary>
public interface ITramoRepository
{
    Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default);

    Task AddAsync(Tramo tramo, CancellationToken ct = default);
}
```

Los tres métodos no tienen cuerpo. Devuelven `Task<…>`: una tarea que termina más tarde con un tramo, o con nada (`Tramo?`), o con un sí o un no; quien la llama la espera con `await` (parte 2). El `CancellationToken` permite cancelar la espera, y `= default` lo hace optativo.

El `record`, con su constructor privado:

```csharp
namespace Tramos.Domain;

public sealed record CodigoDeTramo
{
    private static readonly string[] Prefijos = ["RN", "RH", "RI"];

    public string Valor { get; }

    public string Ruta => Valor[..6];

    // Constructor privado: un código sólo se obtiene con Crear, que comprueba el formato.
    private CodigoDeTramo(string valor) => Valor = valor;

    public static CodigoDeTramo Crear(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DomainException("El código de tramo es obligatorio.");

        var limpio = valor.Trim().ToUpperInvariant();
        var formatoValido = limpio.Length == 10
            && Prefijos.Contains(limpio[..2])
            && limpio[2..].All(char.IsAsciiDigit);

        if (!formatoValido)
            throw new DomainException(
                $"El código de tramo «{valor}» no tiene el formato esperado: RN, RH o RI, "
                + "cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).");

        return new CodigoDeTramo(limpio);
    }

    public override string ToString() => Valor;
}
```

(Se omiten los comentarios `///` del archivo.) `sealed` impide que otra clase herede de ésta; `Valor[..6]` son los seis primeros caracteres. La prueba de EJ-N1.12 que compara dos códigos creados con `"RN99990020"` y `" rn99990020 "` espera que sean iguales:

```csharp
var uno = CodigoDeTramo.Crear("RN99990020");
var otro = CodigoDeTramo.Crear(" rn99990020 ");

Assert.That(otro, Is.EqualTo(uno));
```

Es una de las 21 pruebas del proyecto de pruebas del dominio que la salida de EJ-N1.12 da en verde (paso 2). Son dos objetos distintos, y son iguales porque guardan el mismo `Valor`.

La entidad, con el constructor privado (extracto de `Tramo.cs`):

```csharp
public class Tramo
{
    public Guid Id { get; private set; }
    // … las demás propiedades, todas con private set

    // Constructor privado: la única forma de crear un tramo es Crear, que hace cumplir las reglas.
    private Tramo() { }

    public static Tramo Crear(
        CodigoDeTramo? codigo,
        Superficie superficie,
        decimal progresivaOrigenKm,
        decimal progresivaDestinoKm)
    {
        // … las reglas; si se rompe una, lanza DomainException
        return new Tramo { Id = Guid.NewGuid(), Codigo = codigo, /* … */ };
    }
}
```

`Tramo` es una clase, no un `record`: lo identifica su `Id`. Su salida registra lo que pasa si otro proyecto intenta `new Tramo()`: `error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments` (EJ-N1.12, paso 4). El mensaje no dice «privado»: desde otro ensamblado, el compilador informa que no hay un constructor sin argumentos que pueda usar.

**EJ-N1.13 (cadena, ver [U-N1.5](#u-n1-5)).** El caso de uso del alta, que se construye y se explica en U-N1.5, usa la interfaz con `await`. Esta sección sólo lee su método (extracto de `AltaDeTramoHandler.cs`, líneas 22 a 41, sin los comentarios):

```csharp
public async Task<Guid> Handle(AltaDeTramoCommand command, CancellationToken ct = default)
{
    var codigo = CodigoDeTramo.Crear(command.Codigo);

    if (!await _rutas.ExisteAsync(codigo.Ruta, ct))
        throw new DomainException($"La ruta {codigo.Ruta} no existe.");

    // … la otra regla del alta, también con await

    var tramo = Tramo.Crear(codigo, command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
    await _repository.AddAsync(tramo, ct);

    await _unidadDeTrabajo.ConfirmarAsync(ct);
    return tramo.Id;
}
```

`async` en la firma es lo que permite escribir `await` adentro. En la línea 28, `await` espera la respuesta de `ExisteAsync`, que llega como `Task<bool>`, y el `if` usa el `bool` que trae la tarea. La firma promete `Task<Guid>`, y el `return` entrega `tramo.Id`, un `Guid`: quien llama a `Handle` recibe la tarea y obtiene el `Guid` con su propio `await`. Que este método compila lo registra la salida de EJ-N1.13 (paso 1, `dotnet build`, 0 errores).

Dónde: `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/` en el repositorio de guías, `src/EJ-N1.12.Tramos.Domain/ITramoRepository.cs`, `CodigoDeTramo.cs` y `Tramo.cs`, y `tests/EJ-N1.12.Tramos.Domain.Tests/CodigoDeTramoTests.cs` (revisión `aa7a889`); salida, `SALIDA.md` de esa carpeta, pasos 2 y 4 (2026-12-09). `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs`, líneas 22 a 40, y su `SALIDA.md`, paso 1 (revisión `aa7a889`).

#### 5. Preguntas guía

- En un archivo nuevo del dominio ves `public interface IBacheoRepository` con tres métodos sin cuerpo: ¿dónde buscás el código que de verdad guarda un bacheo?
  - *Pista:* el comentario de `ITramoRepository` en [T-N1.1.3, parte 4](#t-n1-1-3) y la interfaz de la parte 2.
- Dos objetos con el mismo `Valor` dan `true` al compararlos con `==`: ¿qué te dice eso de cómo está declarado su tipo?
  - *Pista:* el segundo bloque de [T-N1.1.3, parte 2](#t-n1-1-3) y la prueba de `CodigoDeTramo` en la parte 4.
- Te piden revisar un cambio que agrega `public Tramo() { }`: ¿qué camino abre, y qué regla deja de estar garantizada?
  - *Pista:* el tercer bloque de [T-N1.1.3, parte 2](#t-n1-1-3); las reglas de `Crear`, en [U-N1.4](#u-n1-4).
- ¿Cuándo no aplica? Cuando no hay nada que proteger ni nada que comparar por valor: una clase que sólo lleva datos de un lado a otro dentro de un mismo método no necesita constructor privado ni interfaz; se escribe como clase o `record` simple (criterio de esta guía).
  - *Pista:* las preguntas de la plantilla de [T-N1.1.3, parte 7](#t-n1-1-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `public record Tramo(...)` para la entidad | `public class Tramo` con `Id`; `record` sólo para valores como `CodigoDeTramo` |
| `public Tramo(...)` que cualquiera llama con `new` sin pasar por las reglas | `private Tramo()` y `public static Tramo Crear(...)` |
| Una interfaz con métodos que nombran la base (`SaveToPostgres`) | Una interfaz que dice qué se necesita (`AddAsync`), sin decir con qué |
| «CS1729: falta un constructor, agrego uno público» | «CS1729 desde otro proyecto: el constructor es privado a propósito; se usa `Crear`» |

**Antipatrones.** Usar `record` para todo «porque es más corto»; abrir el constructor para que compile una prueba; leer una interfaz y buscar en ella el código que ejecuta.

**Puntos clave.**
- Una interfaz dice qué; la clase que la implementa dice cómo.
- Un `record` es igual a otro si guarda los mismos datos; una entidad, no.
- Un constructor privado obliga a crear el objeto por su método `Crear`.
- `Task<…>` en una firma significa que la respuesta llega más tarde y se espera con `await`, que no bloquea el hilo; `await` sólo se escribe dentro de un método `async`.

#### 7. Anexo

Plantilla comentada de las tres construcciones, para reconocerlas en el código de la guía:

```csharp
// ¿Qué necesita esta capa, dicho sin nombrar quién lo hace? Una interfaz, sin cuerpo.
public interface I<Necesidad>
{
    Task<Resultado> <Verbo>Async(<Dato> dato, CancellationToken ct = default);
}

// ¿Dos objetos con los mismos datos son el mismo valor? Entonces, record.
public sealed record <Valor>
{
    // ¿Puede existir un valor que no cumpla su formato? Si no puede, constructor privado y Crear.
    private <Valor>(string valor) => Valor = valor;
    public static <Valor> Crear(string? valor) { /* comprueba y devuelve */ }
    public string Valor { get; }
}

// ¿Tiene identidad propia aunque cambien sus datos? Entonces, class con Id.
public class <Entidad>
{
    public Guid Id { get; private set; }
    private <Entidad>() { }
    public static <Entidad> Crear(/* … */) { /* reglas */ }
}
```

| Lugar | Pregunta que lo completa |
| --- | --- |
| `interface` | ¿Qué necesita esta parte del código, y quién se lo va a dar? |
| `record` o `class` | ¿Lo identifican sus datos o un `Id`? |
| Constructor `private` y `Crear` | ¿Hay alguna combinación de datos que no debería existir? |
| `Task<…>` | ¿La respuesta depende de algo que tarda, como la base? |

**Lista de verificación.**
- [ ] Cada interfaz del dominio declara métodos sin cuerpo y no nombra la base.
- [ ] Las entidades son clases con `Id`; los valores comparables por sus datos son `record`.
- [ ] Toda clase con reglas de creación tiene constructor privado y un `Crear`.
- [ ] Un `new` desde otro proyecto sobre una clase con constructor privado no compila.

**Fuentes.** [Microsoft Learn, *interface keyword*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/interface) (2026-12-09); [Microsoft Learn, *Records*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record) (2026-12-09); [Microsoft Learn, *Private Constructors*](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/private-constructors) (2026-12-09); [Microsoft Learn, *Asynchronous programming*](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/) (2026-12-09); `ARQ` §3.1 y Anexo D ([hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`); `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/` y `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/`, con sus `SALIDA.md`, del repositorio de guías (revisión `aa7a889`).

<a id="u-n1-10"></a>
## U-N1.10 El arranque de una aplicación .NET: el host, `Program.cs` y el contenedor de servicios

Marca PPS: esencial (ejercita el punto 4 de la definición de terminado del Plan de Trabajo de la PPS, Anexo B: «el sistema completo levanta con contenedores desde cero») · opcional (servicios con clave, en [T-N1.10.3](#t-n1-10-3))

**Qué es.** En [U-N1.1](#u-n1-1) quedó una solución que compila. Pero una aplicación web no es sólo código que compila: alguien tiene que leer la configuración, crear los objetos que el alta del tramo necesita, abrir un puerto y quedarse esperando pedidos. Esta unidad responde quién hace ese trabajo antes del primer pedido, qué hace cada mitad de `Program.cs` y cómo le pide una clase a .NET un objeto que nadie construyó a mano. Se lee en dos bloques: el núcleo, acá, después de U-N1.1; el cierre, que registra por capa y detecta un ciclo de vida equivocado, después de [U-N1.3](#u-n1-3). El porqué de todo esto (la inversión de dependencias y el *composition root*) es de [U-N1.3](#u-n1-3); acá queda el cómo de .NET.

**Para quién.** El practicante (perfiles A, B y C) que arma el alta del tramo (E1) y tiene que demostrar que el sistema levanta en otra computadora (E4). Sirve igual con el método tradicional o con SDD (C1). Vale para la API y para el panel (C2): cada aplicación que arranca tiene su propio `Program.cs`. En el compromiso (C3), el arranque es el mismo desde el esqueleto de I1 hasta el final. E1 a E7 son los escenarios del caso; C1 a C5, sus contextos; I1, un incremento, y N2, el segundo núcleo de esta guía: los define el [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos), [núcleos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura), [incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)); en C1, el método es el tradicional o SDD ([líneas](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)).

**Qué deja.** Núcleo: en el `Program.cs` de EJ-N1.3, decir en qué mitad va cada línea y si su orden importa, y provocar y leer un error de registro. Cierre: registrar lo de cada capa en su proyecto y detectar un ciclo de vida equivocado antes de producción. Se comprueba con el punto 4 de la definición de terminado del Plan de Trabajo de la PPS (Anexo B): la historia «Fue revisada por un compañero —por los dos, cuando corresponde (Anexo D.3)— e integrada a la rama principal, y el sistema completo levanta con contenedores desde cero». Y con la pregunta de identificación de la unidad que fija el temario: dada una línea de `Program.cs`, decir en qué mitad va y qué pasa si se mueve. El `Program.cs` del alta completa, comentado línea por línea, se escribe en [T-N3.1.2](Arquitectura-NET-Clean-3-API.md#t-n3-1-2), parte 4, con EJ-N1.20.

**Qué hay que saber antes.**
- Núcleo: [U-N1.1](#u-n1-1) (guía 1, «Solución, proyecto, referencia y paquete»): qué es un proyecto y cómo se compila con `dotnet build`.
- Núcleo: del C# de [U-N1.0](#u-n1-0), la clase con su constructor, el `record`, el tipo genérico (`List<Tramo>`) y la expresión lambda (`t => t.Codigo == codigo`), que enseña [T-N1.0.2](#t-n1-0-2).
- Cierre: [U-N1.3](#u-n1-3) (guía 1, «Inversión e inyección»): la interfaz en el centro, el *composition root* y los tres ciclos de vida.
- Cierre: el método de extensión (un método `static` con `this` antes del primer parámetro), de [T-N1.0.2](#t-n1-0-2).
- Qué es HTTP, un pedido `GET` o `POST` y un código de respuesta (200, 201, 401, 422, 500) se da por sabido: lo usa todo el capítulo y ninguna unidad anterior lo enseña. El 201 y el 422 del alta se tratan en [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1).
- Las rutas, los tramos y el alta del tramo se dan hechos en la historia HC-2 de [`Caso-De-Estudio.md`](../../01-Marco-De-Referencia/Caso-De-Estudio.md). Las reglas del alta se aprenden en [U-N1.4](#u-n1-4) y [U-N1.5](#u-n1-5); acá se usan sólo por lo que piden para trabajar.

**Ejemplo base.** Las ocho secciones usan el mismo ejemplo, EJ-N1.21. El núcleo mira sus versiones 1 y 2; el cierre, la 3. El cierre suma EJ-N1.22, que es la versión 2 con tres errores provocados.

**EJ-N1.21 (AC, con `SALIDA.md`).**
- **Qué demuestra.** La misma aplicación, el alta y la consulta de tramos en memoria, arrancada de tres maneras y con la misma salida. En la versión 1, `Program.cs` crea cada objeto con `new` y no hay contenedor de servicios. En la 2, `Program.cs` registra cada clase y el contenedor crea los objetos. En la 3, cada proyecto registra lo suyo y `Program.cs` sólo junta las capas. Entre la 1 y la 2 cambia sólo `Program.cs`: `Tramos.cs` es el mismo archivo.
- **Precondiciones.** El SDK que fija `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; `curl`; red para el primer restore. No pide base: los tramos viven en una lista mientras la aplicación está levantada.
- **Resultado esperado.** El de la corrida del 2026-12-09: el build da 0 avisos y 0 errores (6 proyectos), y las tres versiones responden lo mismo a los seis pedidos de `pedidos.sh`: 200 con la lista vacía, 201 para `RN99990040`, tres 422 (código repetido, ruta `RN1234` inexistente, progresivas) y 200 con un tramo. `diff` entre las tres salidas: sin diferencias.
- **Dónde.** `Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/` del repositorio de guías, con `README.md`, `pedidos.sh` y `SALIDA.md`. Revisión `aa7a889`. Corrida con `mcr.microsoft.com/dotnet/sdk:10.0.403` (runtime de ASP.NET Core 10.0.14).
- **Datos.** Los de la historia HC-2 del caso: las rutas `RN9999`, `RN9998` y `RH0001`; el tramo `RN99990040`, pavimentado, del km 20 al 31,5. Son ILUSTRATIVOS. Las reglas del alta son una versión reducida de las de la cadena (EJ-N1.13): acá importa el arranque, no el dominio. Por eso el ejemplo no valida la superficie, como sí lo hace el alta completa de [U-N1.5](#u-n1-5); sus pedidos usan sólo los dos valores del catálogo v1 del caso, `Pavimentada` y `NoPavimentada`.

Para correrlo sin instalar el SDK, desde la raíz del repositorio de guías (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Adentro del contenedor de Docker, o en la carpeta del ejemplo si se tiene el SDK:

```bash
dotnet build EJ-N1.21-Arranque-Tres-Versiones.slnx
cd src/EJ-N1.21.V1.AMano && dotnet run --no-build --urls http://localhost:5000
# en otra terminal, desde la carpeta del ejemplo:
./pedidos.sh
```

Se baja con Ctrl+C y se repite con `src/EJ-N1.21.V2.RegistrosSueltos` y con `src/EJ-N1.21.V3.Tramos.WebAPI`. Los seis pedidos, en `pedidos.sh`:

```bash
#!/bin/bash
# Los mismos seis pedidos contra cualquiera de las tres versiones. Uso: ./pedidos.sh [url base]
# Cada línea: el método y la ruta, la respuesta y, entre corchetes, el código HTTP.
B=${1:-http://localhost:5000}
p(){ printf '%s %s %s -> ' "$1" "$2" "${3:-}"; curl -s -X "$1" "$B$2" -H 'Content-Type: application/json' ${3:+-d "$3"} -w ' [%{http_code}]\n'; }
p GET /tramos
p POST /tramos '{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}'
p POST /tramos '{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}'
p POST /tramos '{"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5}'
p POST /tramos '{"codigo":"rn99990050","superficie":"NoPavimentada","desde":31.5,"hasta":31.5}'
p GET /tramos
```

**Una palabra con dos sentidos.** En este capítulo aparecen dos «contenedores» que no tienen nada que ver. El **contenedor de Docker** es un proceso aislado que corre una imagen; acá sirve para no instalar el SDK. El **contenedor de servicios** es un objeto de .NET, dentro de la aplicación, que crea los objetos que las clases piden ([T-N1.10.3](#t-n1-10-3)). Cuando el texto dice «contenedor» a secas, es el de servicios.

**Temas.** Núcleo: [T-N1.10.1 El host y `WebApplication.CreateBuilder`](#t-n1-10-1) · [T-N1.10.2 Las dos mitades de `Program.cs`](#t-n1-10-2) · [T-N1.10.3 Registrar](#t-n1-10-3) · [T-N1.10.5 Resolver](#t-n1-10-5) · [T-N1.10.6 Configuración y opciones](#t-n1-10-6) · [T-N1.10.8 Si ya viste la inyección en Spring](#t-n1-10-8). Cierre: [T-N1.10.4 Registrar por interfaz y organizar por capa](#t-n1-10-4) · [T-N1.10.7 Diagnóstico](#t-n1-10-7)

<a id="t-n1-10-1"></a>
### T-N1.10.1 El host y `WebApplication.CreateBuilder`

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N1.21 (AC, ejemplo base del capítulo: versión 1); EJ-N1.3 (E: código existente; el arranque capturado es el de la versión en memoria del mismo laboratorio, con el SDK 10.0.400)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer el objeto que arma la aplicación antes del primer pedido, a crearlo con `WebApplication.CreateBuilder` y a leer lo que escribe al arrancar y al bajar.

**Qué se necesita.** [U-N1.1](#u-n1-1) (proyecto y `dotnet build`) y el C# de [U-N1.0](#u-n1-0): clase, constructor, `record` y lambda.

En un programa de consola, `Program.cs` hace su trabajo y termina. Una aplicación web no termina: tiene que cargar la configuración, preparar los objetos, abrir un puerto y quedarse atendiendo pedidos hasta que alguien la baje. Todo eso lo junta un solo objeto, el *host*, y `Program.cs` lo crea en su primera línea. Esta sección muestra esa línea, lo que el host escribe cuando arranca y por qué no es lo mismo que el servidor web. Lo que se hace entre `CreateBuilder` y `Run` es de [T-N1.10.2](#t-n1-10-2).

#### 2. Definición

**¿Qué objeto junta, antes del primer pedido, la configuración, el registro de mensajes, los objetos que la aplicación va a entregar y el servidor, y los arranca y los baja juntos?**

**Respuesta: el host, que en una aplicación web de .NET 10 se arma con `WebApplication.CreateBuilder(args)` y se construye con `builder.Build()`.**

Resuelve que todas esas piezas, que dependen unas de otras, arranquen y se detengan en orden. Microsoft lo define así: «A *host* is an object that encapsulates an application's resources», y nombra cuatro: la inyección de dependencias, el registro de mensajes (*logging*), la configuración y las implementaciones de `IHostedService`, que son tareas que arrancan con la aplicación. Y agrega: «By including all of the app's interdependent resources in a single object, the host enables control of application startup and graceful shutdown» ([Microsoft Learn, *.NET Generic Host in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/generic-host?view=aspnetcore-10.0)). **Qué no es:** el servidor web. El servidor que abre el puerto y recibe los pedidos HTTP es Kestrel, y el host lo arranca como una de sus tareas: «In a web app, one of the `IHostedService` implementations is a web service that starts an HTTP server implementation» (misma página). Tampoco es `Program.cs`: `Program.cs` es el archivo que crea el host; el host es el objeto que queda vivo mientras la aplicación corre.

**¿Qué línea crea ese objeto con todo lo de siempre ya cargado, sin que tenga que escribir una clase de arranque?**

**Respuesta: `var builder = WebApplication.CreateBuilder(args);`, que devuelve un `WebApplicationBuilder`; `builder.Build()` devuelve la `WebApplication`.**

Resuelve no escribir a mano lo que toda aplicación web necesita. Microsoft: `WebApplicationBuilder` y `WebApplication` «provide a streamlined way to configure and run web applications without a `Startup` class» (misma página). El *builder* trae tres cosas que el resto del capítulo usa: `builder.Configuration`, los valores de configuración ([T-N1.10.6](#t-n1-10-6)); `builder.Services`, la lista de lo que la aplicación va a poder entregar ([T-N1.10.3](#t-n1-10-3)); y `builder.Environment`, el entorno en que corre. `args` son los argumentos de la línea de órdenes, como `--urls http://localhost:5000`, que el host también lee. **Qué no es:** la clase `Startup` de las versiones viejas de ASP.NET Core, que la misma página da como lo que `WebApplicationBuilder` evita. Tampoco `Host.CreateDefaultBuilder`, el arranque anterior a `WebApplication`, que la misma página documenta y que, con `ConfigureWebHostDefaults`, también arma una web: «For an HTTP workload, call the `ConfigureWebHostDefaults` method after the `CreateDefaultBuilder` method». Hace un trabajo parecido, pero `Program.cs` de las plantillas web de .NET 10 usa `WebApplication.CreateBuilder` (`Program.cs:L7` de EJ-N1.3).

```mermaid
flowchart LR
  P["Program.cs<br/>WebApplication.CreateBuilder(args)"] --> B["builder<br/>Configuration · Services · Environment"]
  B -->|"builder.Build()"| A["app (el host construido)"]
  A -->|"app.Run()"| K["Kestrel escucha<br/>y atiende pedidos"]
```

El artefacto que deja esta sección es un `Program.cs` que arranca y se baja, y del que se sabe qué línea crea el host. La pregunta siguiente es qué se escribe entre esa línea y `app.Run()`, y en qué orden ([T-N1.10.2](#t-n1-10-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo se atiende porque el host dejó a Kestrel escuchando; sin `app.Run()` no hay pedido que llegue | C2: la API y el panel son dos aplicaciones, y cada una crea su host |
| E2 | No aplica por separado: el bacheo se atiende en el mismo host que el tramo | — |
| E3 | No aplica: la geometría se corrige desde QGIS, contra la base, sin pasar por el host de la API | — |
| E4 | En otra computadora, lo primero que se mira es lo que el host escribe al arrancar: «Now listening on», «Hosting environment» y «Content root path» dicen si levantó, en qué entorno y desde qué carpeta | C3: igual en todo el compromiso |
| E5, E6 · No aplica | La captura sin conexión y la revisión en oficina no agregan un host propio a esta guía; la app móvil tiene su propio arranque, que es de la guía 7 ([T-N13.2.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-2-1)) | C2: cliente MAUI |
| E7 | Antes de escribir código: la tarea «el sistema levanta» empieza por una aplicación vacía que arranca y se baja | C1: igual con B y con C |

#### 4. Ejemplos concretos

**EJ-N1.21, versión 1 (AC; ejemplo base del capítulo).** Demuestra un host que arranca, atiende el alta y la consulta, y se baja con Ctrl+C. Precondiciones y dónde: los del ejemplo base. El proyecto es una aplicación web vacía (`dotnet new web`); su `.csproj` usa el SDK `Microsoft.NET.Sdk.Web`, que trae ASP.NET Core sin otro paquete. Los tres archivos que se escriben a mano son `Program.cs`, `Tramos.cs` y `appsettings.json`.

`src/EJ-N1.21.V1.AMano/Program.cs`:

```csharp
// EJ-N1.21, versión 1: a mano y sin contenedor. Cada objeto propio lo crea este archivo con new.
var builder = WebApplication.CreateBuilder(args);

// Primera mitad: preparar. No se registra nada propio; las piezas se arman a mano.
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
var tramos = new TramosEnMemoria();             // una sola, para toda la aplicación
var rutasConocidas = new RutasConocidas(rutas);

var app = builder.Build();

// Segunda mitad: lo que recorre cada pedido.
app.MapPost("/tramos", (AltaDeTramoRequest pedido) =>
{
    var alta = new AltaDeTramo(tramos, rutasConocidas);   // a mano, en cada pedido
    return Respuestas.DelAlta(alta.Ejecutar(pedido));
});

app.MapGet("/tramos", () =>
{
    var consulta = new ConsultaDeTramos(tramos);          // a mano, en cada pedido
    return consulta.Todos();
});

app.Run();
```

`MapPost` y `MapGet` publican una ruta HTTP: cuando llega un `POST` o un `GET` a `/tramos`, se ejecuta la lambda. El cuerpo JSON del `POST` llega como `AltaDeTramoRequest`. `[]` es una colección vacía: si la configuración no trae rutas, la lista queda vacía.

`src/EJ-N1.21.V1.AMano/Tramos.cs`, el mismo archivo en las versiones 1 y 2:

```csharp
// Las piezas del alta de un tramo. Este archivo es el mismo en las versiones 1 y 2:
// lo único que cambia entre ellas es Program.cs, es decir, quién crea estos objetos.
// Los datos y las reglas son los de la historia HC-2 del caso de estudio, simplificados (ILUSTRATIVO).

public record Tramo(string Codigo, string Superficie, decimal Desde, decimal Hasta);

public record AltaDeTramoRequest(string Codigo, string Superficie, decimal Desde, decimal Hasta);

public record ResultadoDelAlta(Tramo? Tramo, string? Error);

// Guarda los tramos mientras la aplicación está levantada (no hay base todavía).
public class TramosEnMemoria
{
    private readonly List<Tramo> _tramos = new();

    public bool Existe(string codigo) => _tramos.Any(t => t.Codigo == codigo);
    public void Agregar(Tramo tramo) => _tramos.Add(tramo);
    public IReadOnlyList<Tramo> Todos() => _tramos.ToList();
}

// Las rutas que existen. Las recibe ya leídas de la configuración.
public class RutasConocidas
{
    private readonly HashSet<string> _rutas;

    public RutasConocidas(IEnumerable<string> rutas) => _rutas = rutas.ToHashSet();

    public bool Existe(string ruta) => _rutas.Contains(ruta);
}

// El caso de uso: las reglas del alta. Necesita las dos piezas de arriba y no sabe quién las crea.
public class AltaDeTramo
{
    private readonly TramosEnMemoria _tramos;
    private readonly RutasConocidas _rutas;

    public AltaDeTramo(TramosEnMemoria tramos, RutasConocidas rutas)
    {
        _tramos = tramos;
        _rutas = rutas;
    }

    public ResultadoDelAlta Ejecutar(AltaDeTramoRequest pedido)
    {
        var codigo = pedido.Codigo.Trim().ToUpperInvariant();
        var ruta = codigo.Length >= 6 ? codigo[..6] : codigo;

        if (!_rutas.Existe(ruta))
            return new ResultadoDelAlta(null, $"La ruta {ruta} no existe.");
        if (_tramos.Existe(codigo))
            return new ResultadoDelAlta(null, $"El código {codigo} ya existe.");
        if (pedido.Hasta <= pedido.Desde)
            return new ResultadoDelAlta(null, "La progresiva de destino tiene que ser mayor que la de origen.");

        var tramo = new Tramo(codigo, pedido.Superficie, pedido.Desde, pedido.Hasta);
        _tramos.Agregar(tramo);
        return new ResultadoDelAlta(tramo, null);
    }
}

// La consulta: devuelve los tramos registrados.
public class ConsultaDeTramos
{
    private readonly TramosEnMemoria _tramos;

    public ConsultaDeTramos(TramosEnMemoria tramos) => _tramos = tramos;

    public IReadOnlyList<Tramo> Todos() => _tramos.Todos();
}

// Traduce el resultado del alta a una respuesta HTTP: 201 si se registró, 422 si una regla la rechazó.
public static class Respuestas
{
    public static IResult DelAlta(ResultadoDelAlta resultado) =>
        resultado.Tramo is not null
            ? Results.Created($"/tramos/{resultado.Tramo.Codigo}", resultado.Tramo)
            : Results.UnprocessableEntity(new { error = resultado.Error });
}
```

`src/EJ-N1.21.V1.AMano/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Rutas": {
    "Conocidas": [ "RN9999", "RN9998", "RH0001" ]
  }
}
```

Resultado esperado, de la corrida del 2026-12-09 (`SALIDA.md`, paso 2): los seis pedidos responden 200, 201, 422, 422, 422 y 200, y el host escribe al arrancar y al bajar:

```text
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V1.AMano
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
```

La última línea sale al apretar Ctrl+C: el host baja ordenado. Antes de esas líneas aparece un aviso, `Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.`: la imagen de Docker fija el puerto 8080 y `--urls` lo reemplaza. Fuera de Docker no se corrió: si el aviso aparece ahí queda SIN VERIFICAR. El entorno es Production porque nadie fijó `ASPNETCORE_ENVIRONMENT` y la carpeta no trae `launchSettings.json` ([T-N1.10.6](#t-n1-10-6)).

**EJ-N1.3 (E).** El `Program.cs` de la API del laboratorio de la guía de arquitectura. De él, esta sección usa la línea 7, `var builder = WebApplication.CreateBuilder(args);`, la línea 20, `var app = builder.Build();`, y la 32, `app.Run();`. Lo que hay entre ellas es de [T-N1.10.2](#t-n1-10-2). El laboratorio no versiona una captura del arranque de esta versión, la que usa SQLite. Sí versiona la del arranque de la versión en memoria del mismo laboratorio (`capturas/L13-arranque.txt`, SDK 10.0.400, en Development), que tiene otro `Program.cs`, sin SQLite ni `EnsureDatabaseCreated`: muestra las mismas líneas de `Microsoft.Hosting.Lifetime`, con «Hosting environment: Development» y la API en `http://127.0.0.1:5180`. Dónde: [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público), `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/MyProject/src/Backend/MyProject.WebAPI/Program.cs`, revisión `19fa5b9`; la captura, en `…/Dot-NET-Arquitectura-Lab/capturas/L13-arranque.txt`, de la misma revisión (el archivo cambió por última vez en `203ebd7`).

#### 5. Preguntas guía

- Corrés la API en otra computadora y no responde. ¿Qué tres líneas del registro del host mirás primero, y qué te dice cada una?
  - *Pista:* lo que el host escribe al arrancar, en [T-N1.10.1, parte 4](#t-n1-10-1), y la primera fila de la parte 6.
- En `Program.cs` de la versión 1, ¿qué líneas corren una sola vez al arrancar, y cuáles corren en cada pedido?
  - *Pista:* los comentarios del `Program.cs` de la versión 1, en [T-N1.10.1, parte 4](#t-n1-10-1), y el «Qué no es» de [T-N1.10.2, parte 2](#t-n1-10-2).
- Te muestran un `Program.cs` con una clase `Startup` y un método `ConfigureServices`. ¿Es otra forma de crear el host o otra cosa? ¿Dónde lo comprobás?
  - *Pista:* el «Qué no es» de la segunda respuesta de [T-N1.10.1, parte 2](#t-n1-10-1) y la página que cita, en «Fuentes».
- ¿Cuándo no aplica? En un programa de consola que hace su trabajo y termina no hace falta un host web: alcanza con instrucciones de nivel superior, como el `Program.cs` de EJ-N1.1 ([T-N1.1.2](#t-n1-1-2)). Si el programa no atiende pedidos ni corre tareas de fondo, el host sólo agrega piezas.
  - *Pista:* la definición del host en [T-N1.10.1, parte 2](#t-n1-10-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La API no anda» | «El host escribió "Now listening on: http://localhost:5000" y "Hosting environment: Production"; el pedido no llega a ese puerto» |
| «El host es Kestrel» | «El host arranca a Kestrel como una de sus tareas; también tiene la configuración, el registro y los servicios» |
| Bajar la API matando el proceso y concluir que «se cortó» | Ctrl+C y leer «Application is shutting down...»: el host bajó ordenado |

**Antipatrones.** Confundir `Program.cs` (el archivo) con el host (el objeto que queda vivo). Leer sólo el código de salida y no lo que el host escribe. Copiar un `Program.cs` con clase `Startup` de una guía vieja sin saber que .NET 10 ya no la pide.

**Puntos clave.**
- El host junta configuración, registro, servicios y servidor, y los arranca y baja juntos.
- `WebApplication.CreateBuilder(args)` crea el *builder*; `Build()` crea la aplicación; `Run()` la deja atendiendo.
- Lo que el host escribe al arrancar dice si levantó, en qué entorno y desde qué carpeta.

#### 7. Anexo

Plantilla comentada del esqueleto mínimo de `Program.cs`:

```csharp
// ¿Qué configuración, servicios y entorno necesita esta aplicación? Todo eso cuelga del builder.
var builder = WebApplication.CreateBuilder(args);

// … primera mitad (T-N1.10.2): registrar

// ¿Está todo registrado? Desde acá, la lista de servicios queda cerrada.
var app = builder.Build();

// … segunda mitad (T-N1.10.2): el camino de cada pedido

// ¿Qué pasa al bajar? El host espera Ctrl+C y baja ordenado.
app.Run();
```

| Línea | Pregunta que la completa |
| --- | --- |
| `CreateBuilder(args)` | ¿Qué argumentos de la línea de órdenes tiene que poder leer el arranque? |
| `Build()` | ¿Terminé de decir qué entrega la aplicación? |
| `Run()` | ¿Qué tiene que quedar atendiendo hasta que alguien la baje? |

**Lista de verificación.**
- [ ] `Program.cs` tiene una sola llamada a `CreateBuilder`, una a `Build` y una a `Run`, en ese orden.
- [ ] Al arrancar, el registro muestra «Now listening on», «Hosting environment» y «Content root path».
- [ ] Con Ctrl+C, el registro muestra «Application is shutting down...».

**Fuentes.** Microsoft Learn, *.NET Generic Host in ASP.NET Core*, https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/generic-host?view=aspnetcore-10.0 (consultada el 2026-12-09; actualizada el 2026-12-03). Lab-Documentos, repositorio público, revisión `19fa5b9`: https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/MyProject/src/Backend/MyProject.WebAPI/Program.cs y https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L13-arranque.txt. `Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/SALIDA.md` del repositorio de guías (revisión `aa7a889`). Plan de Trabajo de la PPS, Anexo B, «Definición de terminado», punto 4.

<a id="t-n1-10-2"></a>
### T-N1.10.2 Las dos mitades de `Program.cs`

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N1.21 (AC, versión 1: ver [T-N1.10.1](#t-n1-10-1)); EJ-N1.3 (E, ver [T-N1.10.1](#t-n1-10-1)); EJ-N1.22 (AC, su tercer caso: se presenta acá y se estudia entero en [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A partir cualquier `Program.cs` en dos mitades con una sola línea de referencia, `builder.Build()`, y a decir de cada línea si prepara algo o arma el camino de los pedidos, y si su orden importa.

**Qué se necesita.** [T-N1.10.1](#t-n1-10-1): qué crea `CreateBuilder` y qué hace `Run`.

`Program.cs` parece un guion que se lee de arriba abajo, y lo es, pero corre una sola vez: al arrancar. Lo que corre en cada pedido es otra cosa, una cadena de piezas que `Program.cs` arma y deja lista. La línea `var app = builder.Build();` separa las dos tareas: antes se dice qué objetos va a poder entregar la aplicación; después, por qué piezas pasa cada pedido. En la primera mitad el orden casi nunca cambia el resultado; en la segunda, el orden es el resultado. Esta sección da la regla, la aplica al `Program.cs` de EJ-N1.3 y muestra un caso medido en que mover dos líneas cambia la respuesta.

#### 2. Definición

**¿Qué parte de `Program.cs` dice qué objetos va a poder entregar la aplicación, y cuál dice por dónde pasa cada pedido?**

**Respuesta: lo que va antes de `builder.Build()` registra servicios en `builder.Services`; lo que va después arma el *pipeline*, la cadena de piezas que recorre cada pedido.**

Resuelve dónde poner cada línea nueva. En la versión 1 de EJ-N1.21, la primera mitad (líneas 4 a 7) prepara las piezas y la segunda (líneas 11 a 22) publica las rutas. En EJ-N1.3, la primera mitad son las líneas 9 a 18, y la segunda, de la 24 a la 31. **Qué no es:** un guion que corre en cada pedido. Todas las líneas de `Program.cs` corren una vez, al arrancar; lo que corre en cada pedido es lo que esas líneas dejaron armado. En la versión 1 se ve: `new TramosEnMemoria()` (línea 6) corre una sola vez, y por eso el segundo alta de `RN99990040` choca con el primero y recibe 422, «El código RN99990040 ya existe.» (`SALIDA.md`, paso 2). En cambio, el `new AltaDeTramo(...)` de la línea 14 está dentro de la lambda: corre en cada `POST`.

**¿Cómo se llama cada pieza de esa cadena, y quién decide en qué orden actúan?**

**Respuesta: cada pieza es un *middleware*, y actúan en el orden en que `Program.cs` las agrega.**

Microsoft lo define: «Middleware is software that's assembled into an app pipeline to handle requests and responses», y cada middleware «Chooses whether to pass the request to the next middleware in the pipeline» y «Can perform work before and after the next middleware». Sobre el orden: «The order that middleware appears in the app's `Program` file defines the order in which middleware are invoked on a request with the reverse order for the response», y ese orden «can be critical for security, performance, and functionality» ([Microsoft Learn, *ASP.NET Core middleware*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0)). Los `Map…` (`MapPost`, `MapGet`, `MapControllers`) publican los *endpoints*: el final del camino, el código que responde una ruta. **Qué no es:** el registro de servicios. `AddAuthentication()` (primera mitad) deja disponible la autenticación; `UseAuthentication()` (segunda mitad) la pone en el camino de los pedidos. Las dos se escriben y no se reemplazan. En la primera mitad, el orden de dos registros de tipos distintos no cambia lo que se entrega, porque nada se crea hasta que alguien lo pide (criterio de esta guía: las versiones 2 y 3 de EJ-N1.21 registran el alta antes y después de lo que el alta pide, y responden lo mismo). Lo que sí está documentado es el caso en que dos líneas registran lo mismo: gana la segunda ([T-N1.10.3](#t-n1-10-3)).

```mermaid
flowchart TB
  subgraph Arranque["Program.cs: corre una vez, al arrancar"]
    direction TB
    C["CreateBuilder(args)"] --> R["Primera mitad: builder.Services.Add…<br/>qué objetos se pueden entregar"]
    R --> B["builder.Build()"]
    B --> U["Segunda mitad: app.Use… y app.Map…<br/>el camino de cada pedido, en orden"]
    U --> RUN["app.Run()"]
  end
  P(["Cada pedido"]) --> M1["middleware 1"] --> M2["middleware 2"] --> E["endpoint"]
```

El artefacto de esta sección es un `Program.cs` con cada línea asignada a su mitad. La pregunta siguiente es qué se escribe exactamente en la primera: cómo se le dice a .NET qué objeto entregar ([T-N1.10.3](#t-n1-10-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo pasa por el camino de la segunda mitad; si el `MapPost` del alta pide autorización, la autenticación tiene que estar antes en ese camino | C2: el panel tiene su propio `Program.cs` y su propia segunda mitad |
| E2 | Mismo camino que E1: el bacheo agrega un endpoint en la segunda mitad y sus servicios en la primera | — |
| E3 | No aplica: QGIS escribe en la base sin pasar por el pipeline de la API | — |
| E4 | Si una línea de la segunda mitad depende del entorno (`if (app.Environment.IsDevelopment())`, EJ-N1.3, líneas 26 a 29), la misma aplicación arma un camino distinto en otra computadora con otro entorno | C3: igual en todo el compromiso |
| E5, E6 · No aplica | No agregan un `Program.cs` propio a esta guía | — |
| E7 | Al partir la tarea «el sistema levanta», cada servicio nuevo es una línea en la primera mitad, y cada ruta o filtro, una en la segunda | C1: igual con B y con C |

En C1, B frente a C: con SDD, la constitución puede fijar qué va en cada mitad y en qué orden, y se verifica igual, leyendo `Program.cs`.

#### 4. Ejemplos concretos

**EJ-N1.21, versión 1 (AC; ver [T-N1.10.1](#t-n1-10-1)).** De él, esta sección usa la partición: líneas 4 a 7, primera mitad; línea 9, `Build()`; líneas 11 a 22, segunda mitad; línea 24, `Run()`. Y el 422 del segundo alta, que prueba que `TramosEnMemoria` se creó una sola vez, al arrancar (`SALIDA.md`, paso 2).

**EJ-N1.3 (E; ver [T-N1.10.1](#t-n1-10-1)).** Demuestra las dos mitades en una API con controladores y base. No se copia: se lee línea por línea, en [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público), `…/MyProject/src/Backend/MyProject.WebAPI/Program.cs`, revisión `19fa5b9`.

| Líneas | Qué dice | Mitad | ¿Importa el orden? |
| --- | --- | --- | --- |
| 7 | `var builder = WebApplication.CreateBuilder(args);` | crea el host ([T-N1.10.1](#t-n1-10-1)) | Va primero |
| 9 a 12 | `AddControllers()`, `AddOpenApi()`, `AddProblemDetails()`, `AddExceptionHandler<DomainExceptionHandler>()` | primera: registros del framework | No entre ellas |
| 14 | comentario: «Composition root: cambió la implementación del repositorio; Domain y Application no se tocaron.» | — | — |
| 15 a 18 | `AddInfrastructure(...)` y tres `AddScoped<…Handler>()` | primera: registros propios | No entre ellas |
| 20 | `var app = builder.Build();` | la línea que separa | Después de todo registro |
| 22 | `app.Services.EnsureDatabaseCreated();` | ninguna de las dos: corre una vez, al arrancar, y crea la base | Después de `Build()`, porque pide un servicio ya construido |
| 24 | `app.UseExceptionHandler();` | segunda: middleware | Sí: va primero para atrapar los errores de lo que sigue |
| 26 a 29 | `if (app.Environment.IsDevelopment()) { app.MapOpenApi(); }` | segunda: un endpoint que sólo existe en Development | — |
| 31 | `app.MapControllers();` | segunda: los endpoints de los controladores | Al final del camino |
| 32 | `app.Run();` | arranca | Última |

La línea 24 sigue la regla de Microsoft: «Exception-handling delegates should be called early in the pipeline, so they can catch exceptions that occur in later stages of the pipeline» ([*ASP.NET Core middleware*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0)). La línea 22 es una salvedad: crear la base al arrancar con `EnsureCreated` es lo que [T-N2.3.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-3-3) desaconseja, y el propio laboratorio lo avisa: «En un proyecto real se usan migraciones» (`…/MyProject.Infrastructure/DependencyInjection.cs:L18`).

**Mover dos líneas de la segunda mitad cambia la respuesta: lo midió EJ-N1.22 (AC, con `SALIDA.md`).** EJ-N1.22 es la versión 2 de EJ-N1.21 con un dato más, quién hizo el alta, y con tres errores que se provocan cambiando una línea; se estudia entero en el cierre ([T-N1.10.7](#t-n1-10-7)). Para saber quién pide, el ejemplo lee un encabezado del pedido, `X-Usuario`: es una autenticación de juguete (ILUSTRATIVA, no es seguridad). `ana` y `beto` son dos usuarios inventados que mandan ese encabezado; un pedido sin él no tiene usuario, y el alta le responde 401, «no autenticado». Su tercer caso invierte `app.UseAuthentication()` y `app.UseAuthorization()`. Compila con 0 errores y la aplicación arranca, pero `ana` y `beto`, que mandan su usuario, reciben 401, en Development y en Production (`Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md`, paso 5). La autorización mira al usuario antes de que la autenticación lo arme. Microsoft fija ese orden para la autorización: «Immediately after the authentication middleware» (*ASP.NET Core middleware*, tabla «Built-in middleware»). El caso se estudia entero en [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4), cuando hay identidad de verdad. Acá alcanza con lo que muestra: el orden de la segunda mitad no es estética.

#### 5. Preguntas guía

- En el `Program.cs` de EJ-N1.3, ¿qué línea moverías de lugar sin cambiar nada, y cuál no? Decí por qué en cada caso.
  - *Pista:* la columna «¿Importa el orden?» de la tabla de EJ-N1.3, en [T-N1.10.2, parte 4](#t-n1-10-2).
- Agregás un registro nuevo después de `builder.Build()`. ¿En qué mitad quedó, y por qué está mal?
  - *Pista:* la primera respuesta de [T-N1.10.2, parte 2](#t-n1-10-2). Qué hace .NET con ese registro al correr no se midió en la guía.
- Un compañero dice que `Program.cs` «corre en cada pedido». ¿Qué salida de EJ-N1.21 le mostrás para discutirlo?
  - *Pista:* el 422 del segundo alta, en [T-N1.10.2, parte 4](#t-n1-10-2).
- ¿Cuándo no aplica? En un programa de consola sin host, como el `Paso2` de EJ-N1.2, no hay pipeline: hay registros y llamadas directas, y la segunda mitad no existe ([T-N1.10.3](#t-n1-10-3)).
  - *Pista:* `Paso2` de EJ-N1.2, en [T-N1.10.3, parte 4](#t-n1-10-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Puse `UseAuthorization()` donde había lugar» | «`UseAuthorization()` va inmediatamente después de `UseAuthentication()`: la autorización necesita al usuario ya armado» |
| Registros y `Use…` mezclados alrededor de `Build()` | Todo `builder.Services.Add…` antes de `Build()`; todo `app.Use…` y `app.Map…` después |
| «`AddAuthentication` ya pone la autenticación» | «`AddAuthentication` la registra; `UseAuthentication` la pone en el camino» |

**Antipatrones.** Leer `Program.cs` como si corriera en cada pedido. Poner lógica del alta dentro de `Program.cs` en vez de en su clase. Reordenar la segunda mitad «para que quede prolijo».

**Puntos clave.**
- `builder.Build()` parte `Program.cs` en dos: antes se registra, después se arma el camino de cada pedido.
- Todo `Program.cs` corre una vez; lo que corre por pedido es el middleware y el endpoint.
- En la segunda mitad, el orden es el comportamiento.

#### 7. Anexo

Plantilla comentada de `Program.cs` con sus dos mitades:

```csharp
var builder = WebApplication.CreateBuilder(args);

// PRIMERA MITAD · ¿Qué objetos tiene que poder entregar la aplicación? (T-N1.10.3)
// builder.Services.Add…();   ¿del framework o propio? ¿qué vida tiene? (T-N1.3.3)

var app = builder.Build();

// SEGUNDA MITAD · ¿Por qué piezas pasa cada pedido, y en qué orden?
// app.UseExceptionHandler();   ¿atrapa los errores de todo lo que sigue? Entonces va primero.
// app.UseAuthentication();     ¿quién sos?
// app.UseAuthorization();      ¿qué podés? Inmediatamente después de la anterior.
// app.Map…();                  ¿qué ruta responde qué código?

app.Run();
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Cada `Add…` | ¿Qué clase o grupo de clases tiene que poder entregar la aplicación? |
| Cada `Use…` | ¿Qué tiene que pasarle a todo pedido antes de llegar a su endpoint, y antes o después de qué? |
| Cada `Map…` | ¿Qué ruta y qué método HTTP atiende, y qué servicio pide? |

**Lista de verificación.**
- [ ] Ningún `builder.Services.Add…` aparece después de `builder.Build()`.
- [ ] El manejador de excepciones es el primer `Use…`.
- [ ] `UseAuthorization()` va inmediatamente después de `UseAuthentication()`.
- [ ] Cada línea de la segunda mitad que depende del entorno está a la vista, en un `if`.

**Fuentes.** Microsoft Learn, *ASP.NET Core middleware*, https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0 (consultada el 2026-12-09; actualizada el 2026-12-03). Lab-Documentos, repositorio público, revisión `19fa5b9`: `…/MyProject.WebAPI/Program.cs` ([T-N1.10.1](#t-n1-10-1)) y https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/MyProject/src/Backend/MyProject.Infrastructure/DependencyInjection.cs. `Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md` del repositorio de guías (revisión `aa7a889`).

<a id="t-n1-10-3"></a>
### T-N1.10.3 Registrar

Marca PPS: esencial (registrar) · opcional (servicios con clave) · Escenarios: E1, E4 · Ejemplos: EJ-N1.21 (AC, versión 2; ejemplo base del capítulo); EJ-N1.2 (E\*: código existente, salida capturada el 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decirle a .NET, en la primera mitad de `Program.cs`, qué objetos tiene que poder entregar, de qué clase y por cuánto tiempo, sin escribir el `new` de ninguno.

**Qué se necesita.** [T-N1.10.2](#t-n1-10-2) (la primera mitad) y la clase con constructor de [U-N1.0](#u-n1-0).

En la versión 1, `Program.cs` crea cada pieza con `new` y se la pasa a la siguiente: sabe qué necesita cada clase y en qué orden crearlas. Con dos clases alcanza; con veinte, `Program.cs` se vuelve una lista de `new` que hay que tocar cada vez que un constructor cambia. La versión 2 hace otra cosa: anota en una lista qué clases se pueden pedir y deja que .NET las cree. Esa anotación es registrar. Esta sección muestra las tres formas de registrar un tipo concreto (por tipo, por instancia y con clave), qué pasa si se registra dos veces lo mismo y qué pasa si falta un registro. Por interfaz y por capa se registra en el cierre ([T-N1.10.4](#t-n1-10-4)), después de [U-N1.3](#u-n1-3).

#### 2. Definición

**¿Qué le digo de antemano a .NET para que, cuando una clase pida un objeto, se lo entregue sin que yo escriba el `new`?**

**Respuesta: lo registro como servicio en `builder.Services`, con un método `Add…` que dice la clase y cuánto vive: `builder.Services.AddScoped<AltaDeTramo>();`.**

Resuelve que `Program.cs` deje de saber cómo se arma cada objeto. Un **servicio**, en esta jerga, es cualquier objeto que el contenedor entrega; no tiene que ver con un servicio web. `builder.Services` es la lista de servicios (un `IServiceCollection`), y `builder.Build()` la convierte en el **contenedor de servicios**: «ASP.NET Core provides a built-in service container, `IServiceProvider`» ([Microsoft Learn, *Dependency injection in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0)). El nombre del método dice la vida del objeto: `AddSingleton`, uno para toda la aplicación; `AddScoped`, uno por pedido; `AddTransient`, uno nuevo cada vez que se pide. Cuál elegir y por qué es de [T-N1.3.3](#t-n1-3-3). **Qué no es:** crear el objeto. Registrar no ejecuta ningún constructor; el contenedor crea el objeto cuando alguien lo pide, y también lo descarta (*dispose*): «The dependency is created and disposed by the service container» (misma página). Tampoco es el contenedor de Docker (ver la apertura del capítulo).

**¿Y si el objeto ya lo tengo creado, porque necesita un dato que el contenedor no conoce?**

**Respuesta: lo registro por instancia: `builder.Services.AddSingleton(new RutasConocidas(rutas));`.**

Resuelve el caso de una clase cuyo constructor pide algo que no es un servicio: acá, la lista de rutas leída de la configuración. Registrar por tipo (`AddSingleton<TramosEnMemoria>()`) le deja la creación al contenedor; registrar por instancia le entrega un objeto ya creado. **Qué no es:** lo mismo con otra sintaxis. Con la instancia, «The service instances aren't created by the service container» y «The framework doesn't dispose of the services automatically»: descartarla queda a cargo de quien la creó (misma página, «Services not created by the service container»). Por eso la instancia va siempre con `AddSingleton`: hay una sola.

**¿Qué pasa si dos líneas registran lo mismo?**

**Respuesta: al pedirlo, gana el último registro; `TryAdd…` registra sólo si no había otro.**

Microsoft: la segunda llamada a `AddSingleton` con el mismo tipo «overrides the previous one when resolved as `IMyDependency` and adds to the previous one when multiple services are resolved via `IEnumerable<IMyDependency>`» (*Dependency injection in ASP.NET Core*, «Service registration methods»). La variante `TryAdd{LIFETIME}` registra «only if there isn't already an implementation registered» ([Microsoft Learn, *Service registration*](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-registration)). Este capítulo no corrió un registro doble: el comportamiento es el documentado. **Qué no es:** un error. Registrar dos veces no falla al compilar ni al arrancar; el resultado depende de cómo se pida.

**¿Cómo registra el framework sus propias piezas sin que yo tenga que saber cuáles son?**

**Respuesta: con un método `Add{GRUPO}` por función: `AddControllers()`, `AddAuthentication()`, `AddOpenApi()`.**

Microsoft lo da como convención: «use a single `Add{GROUP NAME}` extension method to register all of the services required by a framework feature» (*Dependency injection in ASP.NET Core*, «Register groups of services with extension methods»). Las líneas 9 a 12 de EJ-N1.3 son cuatro de esos. **Qué no es:** magia del framework: cada `Add…` es un método de extensión ([T-N1.0.2](#t-n1-0-2)) que hace los mismos `AddScoped` y `AddSingleton` que vos. El cierre escribe uno propio por capa ([T-N1.10.4](#t-n1-10-4)).

**(Opcional) ¿Cómo pido una de dos implementaciones registradas para lo mismo?**

**Respuesta: con servicios con clave: `AddKeyedSingleton<T, Impl>("clave")` al registrar y `[FromKeyedServices("clave")]` al pedir.**

Microsoft: «*Keyed services* registers and retrieves services using keys» (*Dependency injection in ASP.NET Core*, «Keyed services»). Sirve cuando hay dos implementaciones vivas a la vez y cada consumidor elige una. **Qué no es:** la forma de cambiar de implementación entre desarrollo y producción; para eso alcanza con registrar otra ([T-N1.10.4](#t-n1-10-4)). El caso de estudio no tiene dos implementaciones a la vez: el tema queda sin ejemplo propio.

El artefacto de esta sección es la primera mitad de `Program.cs` con un registro por clase. La pregunta siguiente es cómo llega cada objeto registrado a la clase que lo necesita ([T-N1.10.5](#t-n1-10-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo funciona porque `AltaDeTramo`, `TramosEnMemoria` y `RutasConocidas` están registrados; si falta uno, el alta no se puede crear | C2: el panel registra lo suyo en su propio `Program.cs` |
| E2 | El bacheo suma sus registros en la misma primera mitad | — |
| E3 | No aplica: QGIS no usa el contenedor de la API | — |
| E4 | En otra computadora, un registro que falta aparece al arrancar o en el primer pedido, según el entorno ([T-N1.10.7](#t-n1-10-7)) | C3: igual en todo el compromiso |
| E5, E6 · No aplica | No registran servicios en esta guía; la app móvil registra en su `MauiProgram` (guía 7) | C2: cliente MAUI |
| E7 | Al partir una tarea, cada clase nueva que otra pide en su constructor es un registro más | C1: igual con B y con C |

En C1 no hay diferencia de contenido. Con C, la constitución puede fijar qué vida tiene cada tipo de clase, y se verifica leyendo la primera mitad.

#### 4. Ejemplos concretos

**EJ-N1.21, versión 2 (AC; ejemplo base del capítulo).** Demuestra el mismo arranque de la versión 1, pero con el contenedor creando los objetos. Precondiciones y dónde: los del ejemplo base. `Tramos.cs` y `appsettings.json` son los de la versión 1 ([T-N1.10.1](#t-n1-10-1)); el único archivo nuevo es `Program.cs`.

`src/EJ-N1.21.V2.RegistrosSueltos/Program.cs`:

```csharp
// EJ-N1.21, versión 2: con registros sueltos. Program.cs ya no llama a new para las piezas
// del alta: le dice al contenedor qué entregar, y el contenedor las crea cuando alguien las pide.
var builder = WebApplication.CreateBuilder(args);

// Primera mitad: registrar.
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
builder.Services.AddSingleton(new RutasConocidas(rutas));   // por instancia: ya viene creada
builder.Services.AddSingleton<TramosEnMemoria>();            // por tipo: una sola, para toda la aplicación
builder.Services.AddScoped<AltaDeTramo>();                   // por tipo: una por pedido
builder.Services.AddScoped<ConsultaDeTramos>();

var app = builder.Build();

// Segunda mitad: lo que recorre cada pedido. Los parámetros que son servicios registrados
// los entrega el contenedor; el pedido (el JSON) llega del cuerpo.
app.MapPost("/tramos", (AltaDeTramoRequest pedido, AltaDeTramo alta) =>
    Respuestas.DelAlta(alta.Ejecutar(pedido)));

app.MapGet("/tramos", (ConsultaDeTramos consulta) => consulta.Todos());

app.Run();
```

Resultado esperado, de la corrida del 2026-12-09: los mismos seis códigos que la versión 1, y `diff` entre las dos salidas sin diferencias (`SALIDA.md`, pasos 3 y 5). `TramosEnMemoria` es Singleton: por eso el segundo alta de `RN99990040` choca con el primero, igual que en la versión 1. `AltaDeTramo` es Scoped: se crea una por pedido, como el `new` de la línea 14 de la versión 1.

**EJ-N1.2 (E\*: código existente, salida capturada).** Demuestra lo mismo en un programa de consola, sin host: `Paso0` crea el detalle con `new` dentro de la regla; `Paso1` lo arma a mano en `Program.cs`; `Paso2` registra en un `ServiceCollection` y deja que el contenedor haga los `new`. De `Paso2/Program.cs`, esta sección usa las líneas 3 a 8:

```csharp
var services = new ServiceCollection();
services.AddSingleton<IAlmacenDeProductos, ArchivoDeTexto>();   // «cuando pidan la interfaz, entregá esto»
services.AddTransient<AltaDeProducto>();

using var provider = services.BuildServiceProvider();
var alta = provider.GetRequiredService<AltaDeProducto>();       // el contenedor hace los new
```

La línea 5 registra por tipo, como la versión 2 del alta del tramo. La línea 4 registra por interfaz, que es del cierre ([T-N1.10.4](#t-n1-10-4)). Fuera de ASP.NET Core, la consola necesita el paquete `Microsoft.Extensions.DependencyInjection` (10.0.12, fijado en el `.csproj` del paso; publicada en nuget.org el 2026-09-08, https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection/10.0.12). En una aplicación web no hace falta sumarlo: el SDK `Microsoft.NET.Sdk.Web` ya trae ASP.NET Core (la versión 2 de EJ-N1.21 no pide ningún paquete), y `builder.Services` es la lista de registros, una `IServiceCollection`, que la aplicación recibe ya cargada: «Initially, the `IServiceCollection` has services defined by the framework depending on how the host was configured» (*Dependency injection in ASP.NET Core*, «Framework-provided services»). Resultado de la corrida del 2026-12-09: los tres pasos escriben `Mate;3500`.

**La falla provocada.** Sin la línea 4, `Paso2` compila, pero al correr sale con código 134 (distinto de 0: el proceso terminó por una excepción que nadie atrapó) y escribe:

```text
Unhandled exception. System.InvalidOperationException: Unable to resolve service for type 'IAlmacenDeProductos' while attempting to activate 'AltaDeProducto'.
```

Se lee de atrás para adelante: para crear `AltaDeProducto` hacía falta un `IAlmacenDeProductos`, y nadie lo registró. Acá el error aparece al pedir el servicio, en `GetRequiredService`, porque `BuildServiceProvider()` sin opciones no revisa nada al construir. Con el host web en Development, el mismo error aparece antes, en `builder.Build()` ([T-N1.10.7](#t-n1-10-7)). Dónde: [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público), `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Conceptos-DI/`, revisión `19fa5b9`; la salida, en `Ejemplos/01-Clean/EJ-N1.2-Conceptos-DI/SALIDA.md` del repositorio de guías (revisión `264647b`), con el SDK 10.0.403.

#### 5. Preguntas guía

- Tu clase nueva pide en su constructor un `string` con una ruta de archivo. ¿La registrás por tipo o por instancia? ¿Por qué?
  - *Pista:* la segunda respuesta de [T-N1.10.3, parte 2](#t-n1-10-3) y su «Qué no es».
- En la versión 2, ¿qué cambiaría en las respuestas si `TramosEnMemoria` fuera Scoped? Respondelo sin correrlo, y después leé [T-N1.3.3](#t-n1-3-3).
  - *Pista:* el resultado de la versión 2, en [T-N1.10.3, parte 4](#t-n1-10-3).
- Leés `Unable to resolve service for type 'X' while attempting to activate 'Y'`. ¿Qué clase falta registrar, y en qué archivo la buscás?
  - *Pista:* la falla provocada de EJ-N1.2, en [T-N1.10.3, parte 4](#t-n1-10-3), y «Cómo leer el error», en [T-N1.10.7, parte 4](#t-n1-10-7).
- ¿Qué pasa si dos `Add…` registran la misma clase? ¿Cómo lo averiguás sin correrlo?
  - *Pista:* la tercera respuesta de [T-N1.10.3, parte 2](#t-n1-10-3) y la cita que la sigue.
- ¿Cuándo no aplica? Cuando las piezas son dos o tres y no cambian: el `new` a mano de la versión 1 (o de `Paso1` en EJ-N1.2) es más corto y se lee mejor. El contenedor paga cuando los constructores crecen o cuando una pieza tiene que cambiar sin tocar a las demás.
  - *Pista:* la tabla de [T-N1.10.8, parte 2](#t-n1-10-8).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `AddSingleton<AltaDeTramo>()` «porque así se crea una sola vez y es más rápido» | `AddScoped<AltaDeTramo>()`, una por pedido, y la vida elegida con [T-N1.3.3](#t-n1-3-3) |
| `new AltaDeTramo(...)` dentro de un endpoint de la versión 2 | El endpoint pide `AltaDeTramo` como parámetro y el contenedor lo crea |
| «Agregué el registro y no cambió nada»: había otro antes que ya registraba la misma clase | Buscar todos los registros de esa clase antes de agregar uno; si el segundo tiene que ser condicional, `TryAdd…` |

**Antipatrones.** Registrar por instancia lo que el contenedor podría crear por tipo. Registrar todo como Singleton. Leer el error de registro como un error de compilación.

**Puntos clave.**
- Registrar es anotar en `builder.Services` qué clase se puede pedir y cuánto vive; no crea nada.
- Por tipo, el contenedor crea y descarta; por instancia, lo creaste vos.
- Dos registros de lo mismo: gana el último al pedir uno.
- Sin el registro, el error dice qué tipo faltaba y para quién.

#### 7. Anexo

Plantilla comentada de un registro:

```csharp
// ¿Qué clase tiene que poder pedirse? ¿Cuánto vive cada objeto (T-N1.3.3)?
builder.Services.AddScoped<AltaDeTramo>();

// ¿Su constructor pide algo que no es un servicio? Entonces se crea antes y se registra la instancia.
builder.Services.AddSingleton(new RutasConocidas(rutas));
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `Add…` (Singleton, Scoped, Transient) | ¿Uno para toda la aplicación, uno por pedido o uno cada vez? |
| `<Clase>` | ¿Qué clase pide alguien en su constructor o en un endpoint? |
| `(new …)` | ¿El constructor necesita un dato que el contenedor no tiene? |
| `TryAdd…` | ¿Puede haber otro registro de lo mismo que tiene que ganar? |

**Lista de verificación.**
- [ ] Cada clase que otra pide en su constructor tiene su registro.
- [ ] Ninguna clase está registrada dos veces sin querer.
- [ ] Cada vida está elegida con un motivo, no por costumbre.
- [ ] Las instancias registradas son sólo las que necesitan un dato de afuera.

**Fuentes.** Microsoft Learn, *Dependency injection in ASP.NET Core*, https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0 (consultada el 2026-12-09; actualizada el 2026-12-03). Microsoft Learn, *Service registration*, https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-registration (consultada el 2026-12-08). nuget.org, *Microsoft.Extensions.DependencyInjection* 10.0.12, https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection/10.0.12 (publicada el 2026-09-08; consultada el 2026-12-09). Lab-Documentos, repositorio público, revisión `19fa5b9`: https://github.com/hdcm-dev/Lab-Documentos/tree/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Conceptos-DI. `Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.2-Conceptos-DI/SALIDA.md` del repositorio de guías (revisiones `aa7a889` y `264647b`).

<a id="t-n1-10-5"></a>
### T-N1.10.5 Resolver

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N1.21 (AC, versión 2: ver [T-N1.10.3](#t-n1-10-3)); EJ-N1.3 (E, ver [T-N1.10.1](#t-n1-10-1)); EJ-N1.7 (E\*: se presenta acá y se estudia entero en [T-N1.10.4](#t-n1-10-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir una clase o un endpoint que recibe lo que necesita sin crearlo ni salir a buscarlo, y a reconocer las cuatro formas en que .NET se lo entrega.

**Qué se necesita.** [T-N1.10.3](#t-n1-10-3): los servicios ya registrados.

Registrar dice qué se puede pedir; falta decir cómo se pide. La respuesta corta es: no se pide, se declara. La clase pone en su constructor lo que necesita, el endpoint lo pone entre sus parámetros, y el contenedor, cuando tiene que crear una u otro, busca en su lista y lo entrega. Esa búsqueda es **resolver**. Esta sección muestra la cadena que resuelve el contenedor en el alta del tramo, las otras tres formas de declarar (Razor, acción de controlador, tarea de fondo) y el atajo que hay que evitar: llamar al contenedor desde adentro de la clase.

#### 2. Definición

**¿Cómo recibe una clase lo que necesita para trabajar, si no lo crea ni lo sale a buscar?**

**Respuesta: lo declara como parámetro de su constructor, y el contenedor, al crearla, resuelve cada parámetro con lo registrado y se lo pasa.**

Resuelve que la clase no sepa de dónde vienen sus piezas. En la versión 2, `AltaDeTramo` pide `TramosEnMemoria` y `RutasConocidas` en su constructor (`Tramos.cs`, líneas 37 a 41); cuando llega un `POST`, el contenedor crea un `AltaDeTramo` y, para eso, resuelve antes esas dos. La resolución es en cadena: «Each requested dependency in turn requests its own dependencies. The container resolves the dependencies in the graph and returns the fully resolved service» ([Microsoft Learn, *Dependency injection in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0)). Para el contenedor, el constructor tiene que ser público: «constructor injection requires a *public* constructor» ([Microsoft Learn, *Dependency injection - .NET*](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview)). **Qué no es:** salir a buscar la dependencia. Pedirle el objeto al contenedor desde adentro de la clase (`GetService`, `GetRequiredService`) es el localizador de servicios, que Microsoft desaconseja; la cita y por qué esconde lo que la clase necesita están en [T-N1.3.1](#t-n1-3-1).

**¿Y si quien necesita el objeto no es una clase que crea el contenedor, sino un endpoint, una página o una tarea de fondo?**

**Respuesta: cada uno lo declara a su modo: el endpoint, como parámetro de su función; la página Razor, con `@inject` o `[Inject]`; la acción de un controlador, en su constructor o con `[FromServices]`; la tarea de fondo, creando un ámbito.**

- **Endpoint.** En la versión 2, `(AltaDeTramoRequest pedido, AltaDeTramo alta)`: el contenedor entrega `alta`, y `pedido` llega del cuerpo JSON. Que ASP.NET Core distinga los dos por si el tipo está registrado lo dice el comentario del ejemplo y lo confirma la corrida (201 y 422 como en la versión 1); la regla completa de dónde sale cada parámetro queda SIN VERIFICAR en este capítulo y es de [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1).
- **Página Razor.** `@inject IMyDependency Dependency` en la página, o una propiedad con `[Inject]` (*Dependency injection in ASP.NET Core*). EJ-N1.7 tiene una: la página `/localidades` pide `LocalidadService` con `[Inject]`. El panel lo usa en [U-N4.1](Arquitectura-NET-Clean-4-Panel.md#u-n4-1).
- **Acción de un controlador.** Por constructor, o en un solo método: «Action injection with `FromServices`», con `About([FromServices] IDateTime dateTime)` ([Microsoft Learn, *Dependency injection into controllers*](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/dependency-injection?view=aspnetcore-10.0)). Los controladores son de [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1).
- **Tarea de fondo.** Una tarea que vive toda la aplicación no puede recibir por constructor un servicio de un pedido. Microsoft: «inject `IServiceScopeFactory`, create a scope, then resolve dependencies from the scope to use the appropriate service lifetime» (*Dependency injection - .NET*, «Scope scenarios»). Un **ámbito** (*scope*) es lo que en una aplicación web hace cada pedido: el período en que vive un servicio Scoped.

**Qué no es:** una excepción a la regla anterior. En los cuatro casos el código declara qué necesita; el único lugar donde está bien pedirle algo al contenedor a mano es el arranque, fuera de un pedido. EJ-N1.3 lo hace: `EnsureDatabaseCreated` crea un ámbito y pide el contexto de la base (`…/MyProject.Infrastructure/DependencyInjection.cs:L21-L22`), que es la forma que Microsoft da para «Resolve a service at app startup» (*Dependency injection in ASP.NET Core*).

```mermaid
flowchart LR
  P(["POST /tramos"]) --> E["endpoint<br/>(pedido, AltaDeTramo alta)"]
  E -->|"el contenedor resuelve"| A["AltaDeTramo<br/>Scoped: uno por pedido"]
  A -->|"pide en su constructor"| T["TramosEnMemoria<br/>Singleton"]
  A -->|"pide en su constructor"| R["RutasConocidas<br/>instancia registrada"]
```

El artefacto de esta sección es una clase cuyo constructor dice todo lo que necesita, y un endpoint que la pide como parámetro. La pregunta siguiente es de dónde salen los valores que no son objetos sino datos, como la lista de rutas ([T-N1.10.6](#t-n1-10-6)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El endpoint del alta recibe el caso de uso, y el caso de uso recibe el repositorio, sin un solo `new` en el camino | C2: en el panel, la página pide con `[Inject]` o `@inject` |
| E2 | El alta del bacheo pide sus servicios de la misma forma | — |
| E3 | No aplica: QGIS no pasa por el contenedor | — |
| E4 | Lo que falta resolver aparece al arrancar o en el primer pedido; la frase del error es la misma en las dos ([T-N1.10.7](#t-n1-10-7)) | C3: igual en todo el compromiso |
| E5, E6 · No aplica | No agregan una forma de resolver propia en esta guía; la app móvil resuelve en su `MauiProgram` y sus páginas (guía 7) | C2: cliente MAUI |
| E7 | Al escribir la tarea de una clase nueva, su constructor ya es la lista de lo que necesita: sirve para estimar | C1: igual con B y con C |

#### 4. Ejemplos concretos

**EJ-N1.21, versión 2 (AC; ver [T-N1.10.3](#t-n1-10-3)).** De él, esta sección usa el endpoint del alta, `app.MapPost("/tramos", (AltaDeTramoRequest pedido, AltaDeTramo alta) => …)` (línea 16), el de la consulta, `(ConsultaDeTramos consulta) => consulta.Todos()` (línea 19), y el constructor de `AltaDeTramo` en `Tramos.cs` (líneas 37 a 41). Resultado medido: las seis respuestas son las de la versión 1 (`SALIDA.md`, paso 5). Lo que antes hacía el `new` de la línea 14 de la versión 1 ahora lo hace el contenedor, en cada pedido.

**EJ-N1.3 (E; ver [T-N1.10.1](#t-n1-10-1)).** Resolver en el arranque, fuera de un pedido. [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público), `…/MyProject/src/Backend/MyProject.Infrastructure/DependencyInjection.cs`, líneas 19 a 23, revisión `19fa5b9`:

```csharp
public static void EnsureDatabaseCreated(this IServiceProvider services)
{
    using var scope = services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}
```

El contexto de la base es Scoped; sin un ámbito no hay pedido que lo contenga, y por eso se crea uno a mano. Es el único `GetRequiredService` legítimo del ejemplo, y está en el arranque.

**EJ-N1.7 (E\*: código existente, salida capturada el 2026-12-09).** Una aplicación web Blazor del laboratorio público [Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), revisión `59399ba`, que lista localidades para un caso de movilidad urbana; su registro por capa se estudia en el cierre ([T-N1.10.4](#t-n1-10-4)). Acá importa una página Razor que resuelve con `[Inject]`: `/localidades` pide `LocalidadService`, y la página responde 200 con la lista (`Ejemplos/01-Clean/EJ-N1.7-AddApplication/SALIDA.md`, paso 3). Sin el registro, el error dice «Cannot provide a value for property 'Servicio' on type '…Localidades'. There is no registered service of type '…LocalidadService'» (paso 4). La propiedad se llama `Servicio`; el atributo `[Inject]` le dice a Blazor que la complete desde el contenedor.

#### 5. Preguntas guía

- Leés una clase con un constructor vacío y, adentro de un método, `provider.GetRequiredService<ITramoRepository>()`. ¿Qué le falta a esa clase para que se pueda probar sin el contenedor?
  - *Pista:* el «Qué no es» de la primera respuesta de [T-N1.10.5, parte 2](#t-n1-10-5).
- En la versión 2, ¿cuántos objetos `AltaDeTramo` se crean en los seis pedidos de `pedidos.sh`? ¿Y `TramosEnMemoria`?
  - *Pista:* el ciclo de vida de cada registro, en [T-N1.10.3, parte 4](#t-n1-10-3), y los seis pedidos de `pedidos.sh` en la apertura. La corrida no cuenta objetos: se razona.
- Necesitás una tarea que cada hora limpie algo de la base. ¿Por qué no puede recibir el contexto de la base en su constructor?
  - *Pista:* «Tarea de fondo», en [T-N1.10.5, parte 2](#t-n1-10-5).
- ¿Cuándo no aplica? En el arranque, para algo que corre una vez antes del primer pedido (crear la base de un laboratorio, sembrar datos), se resuelve a mano con un ámbito, como `EnsureDatabaseCreated`. Fuera del arranque, no.
  - *Pista:* el último «Qué no es» de [T-N1.10.5, parte 2](#t-n1-10-5) y EJ-N1.3 en la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `var repo = app.Services.GetRequiredService<TramosEnMemoria>();` dentro de un endpoint | El endpoint pide lo que necesita como parámetro |
| Una clase que recibe `IServiceProvider` en su constructor y saca de ahí lo que usa | Una clase que recibe en su constructor cada pieza que usa |
| Una tarea de fondo que pide un servicio Scoped en su constructor | La tarea pide `IServiceScopeFactory`, crea un ámbito por vuelta y resuelve adentro |

**Antipatrones.** El localizador de servicios: `GetService` dentro de la lógica. Constructores con diez parámetros que nadie cuestiona: Microsoft lo da como señal de que la clase hace demasiado (*Dependency injection in ASP.NET Core*, «Design services for dependency injection»). Resolver en el arranque algo que es de cada pedido.

**Puntos clave.**
- Se declara, no se busca: constructor, parámetro del endpoint, `[Inject]`, `[FromServices]`.
- El contenedor resuelve en cadena, desde el objeto pedido hasta la última pieza.
- `GetRequiredService` a mano, sólo en el arranque y dentro de un ámbito.

#### 7. Anexo

Plantilla comentada de una clase que recibe sus piezas:

```csharp
public class AltaDeTramo
{
    // ¿Qué necesita para trabajar? Un campo por pieza, de sólo lectura.
    private readonly TramosEnMemoria _tramos;
    private readonly RutasConocidas _rutas;

    // ¿Qué tiene que estar registrado para que el contenedor pueda crearla? Lo que dice este constructor.
    public AltaDeTramo(TramosEnMemoria tramos, RutasConocidas rutas)
    {
        _tramos = tramos;
        _rutas = rutas;
    }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Cada parámetro del constructor | ¿Qué pieza usa la clase, y está registrada? |
| `public` en el constructor | ¿Lo puede llamar el contenedor? |
| El parámetro del endpoint | ¿Es un servicio registrado o un dato del pedido? |

**Lista de verificación.**
- [ ] Ninguna clase de la aplicación recibe `IServiceProvider` para sacar de ahí sus piezas.
- [ ] Cada parámetro de constructor corresponde a un registro.
- [ ] Todo `GetRequiredService` escrito a mano está en el arranque y dentro de un `CreateScope()`.

**Fuentes.** Microsoft Learn, *Dependency injection in ASP.NET Core* ([T-N1.10.3](#t-n1-10-3)). Microsoft Learn, *Dependency injection - .NET*, https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview (consultada el 2026-12-09; actualizada el 2026-04-23). Microsoft Learn, *Dependency injection into controllers in ASP.NET Core*, https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/dependency-injection?view=aspnetcore-10.0 (consultada el 2026-12-08). Lab-Documentos, repositorio público, revisión `19fa5b9`: `…/MyProject.Infrastructure/DependencyInjection.cs` ([T-N1.10.2](#t-n1-10-2)). Lab-E2E.WebBlazor, repositorio público, revisión `59399ba`: https://github.com/hdcm-dev/Lab-E2E.WebBlazor/tree/59399ba/src/MovilidadUrbana.Web. `Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.7-AddApplication/SALIDA.md` del repositorio de guías (revisiones `aa7a889` y `264647b`).

<a id="t-n1-10-6"></a>
### T-N1.10.6 Configuración y opciones

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N1.21 (AC, versiones 1 y 2: ver [T-N1.10.1](#t-n1-10-1)); EJ-N1.22 (AC, el entorno: presentado en [T-N1.10.2](#t-n1-10-2), entero en [T-N1.10.7](#t-n1-10-7))

#### 1. Resumen ejecutivo

**Qué se aprende.** A sacar del código los valores que cambian entre una computadora y otra, a leerlos en el arranque y a cambiarlos sin recompilar; y a saber en qué entorno corre la aplicación.

**Qué se necesita.** [T-N1.10.1](#t-n1-10-1) (`builder.Configuration`) y [T-N1.10.3](#t-n1-10-3) (registrar por instancia).

La lista de rutas que existen no es código: en la máquina del practicante son tres de ejemplo y en el servidor serán otras. Si está escrita en `Program.cs`, cada cambio pide recompilar. El arranque la lee de la configuración, un conjunto de pares clave y valor que .NET arma juntando varias fuentes en orden: el archivo `appsettings.json`, el de cada entorno, las variables de entorno y los argumentos de la línea de órdenes. Esta sección muestra cómo se lee una sección, cómo una variable de entorno completa lo que dice el archivo (medido) y cómo se fija el entorno. Las opciones tipadas y los secretos son de [U-N3.5](Arquitectura-NET-Clean-3-API.md#u-n3-5).

#### 2. Definición

**¿De dónde saca el arranque los valores que cambian entre mi máquina y el servidor, sin que tenga que recompilar?**

**Respuesta: de la configuración, `builder.Configuration`, que junta varias fuentes; si dos dicen algo distinto para la misma clave, gana la de más prioridad.**

Resuelve tener un solo código para todas las computadoras. Microsoft da el orden, de mayor a menor prioridad: los argumentos de la línea de órdenes; las variables de entorno sin prefijo `ASPNETCORE_` ni `DOTNET_`; los secretos de usuario en Development; `appsettings.{ENVIRONMENT}.json`; y `appsettings.json` ([Microsoft Learn, *Configuration in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0), «Default app configuration sources»). Por eso, «key values read from the environment override values read from `appsettings.json`, `appsettings.{ENVIRONMENT}.json`, and user secrets» (misma página). Las claves son jerárquicas y se escriben con dos puntos: `Rutas:Conocidas`. En una variable de entorno se usan dos guiones bajos, porque el `:` no anda en todas las plataformas: «A double underscore (`__`) is supported by all platforms and is automatically converted into a colon (`:`) when the configuration is read by the app» (misma página). **Qué no es:** el lugar de los secretos. «Never store passwords or other sensitive data in configuration provider code or in plain text configuration files» (misma página, «Security and user secrets»). La clave de la base y la del token van fuera del repositorio: [T-N3.5.2](Arquitectura-NET-Clean-3-API.md#t-n3-5-2) y [T-N3.5.3](Arquitectura-NET-Clean-3-API.md#t-n3-5-3).

**¿Cómo sabe la aplicación si corre en la máquina de desarrollo o en el servidor?**

**Respuesta: por su entorno, que se fija con la variable `ASPNETCORE_ENVIRONMENT` y que, si nadie la fija, vale `Production`.**

Resuelve que una misma aplicación cambie de comportamiento según dónde corre sin cambiar el código. El nombre del entorno es una clave más de la configuración del host: «Default: `Production`», y los valores que define el framework son «`Development`, `Staging`, and `Production`» ([Microsoft Learn, *.NET Generic Host in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/generic-host?view=aspnetcore-10.0), «Environment name»). El entorno elige qué `appsettings.{ENVIRONMENT}.json` se carga y qué ramas de `Program.cs` se ejecutan (`if (app.Environment.IsDevelopment())`, EJ-N1.3, línea 26). **Qué no es:** un detalle cosmético. En Development, el contenedor revisa los registros al arrancar; en Production, no ([T-N1.10.7](#t-n1-10-7)). Correr siempre en Production «porque es lo que va al servidor» esconde errores que Development encuentra.

**¿Cómo llega un valor de la configuración a la clase que lo usa?**

**Respuesta: en el núcleo, leyéndolo en el arranque y pasándolo al registro: `GetSection("Rutas:Conocidas").Get<string[]>()` y `AddSingleton(new RutasConocidas(rutas))`. Con opciones tipadas, `builder.Services.Configure<T>(…)` lo hace por vos.**

Lo primero es lo que hace EJ-N1.21: lee la sección como un arreglo y la entrega a la instancia registrada. Lo segundo es el patrón de opciones: una clase con las propiedades de la sección, que se registra con `builder.Services.Configure<PositionOptions>(builder.Configuration.GetSection(PositionOptions.Position));` (*Dependency injection in ASP.NET Core*, «Register groups of services with extension methods») y que la clase recibe ya completa. Cómo se escribe y se valida es de [U-N3.5](Arquitectura-NET-Clean-3-API.md#u-n3-5). **Qué no es:** leer la configuración desde adentro de la regla del alta. `AltaDeTramo` recibe `RutasConocidas` y no sabe que existe un `appsettings.json`.

El artefacto de esta sección es un `appsettings.json` con los valores que cambian, y un arranque que los lee. La pregunta siguiente compara lo que hizo todo el núcleo con lo que el lector tal vez vio en Spring ([T-N1.10.8](#t-n1-10-8)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La lista de rutas que el alta acepta sale de la configuración; cambiarla no pide recompilar | C2: el panel tiene su propio `appsettings.json` (por ejemplo, la dirección de la API) |
| E2 | Los valores que cambian del bacheo, si los hay, van igual a la configuración; el catálogo, no: está en la base ([U-N2.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4)) | — |
| E3 | No aplica: QGIS tiene su propia conexión, fuera de esta configuración | — |
| E4 | En otra computadora se cambia la configuración, no el código: una variable de entorno o un argumento pisan lo del archivo, y `ASPNETCORE_ENVIRONMENT` dice el entorno | C3: igual en todo el compromiso; los secretos, con [U-N3.5](Arquitectura-NET-Clean-3-API.md#u-n3-5) |
| E5, E6 · No aplica | No agregan configuración propia en esta guía | — |
| E7 | Al escribir la tarea «el sistema levanta», la lista de valores que cambian entre computadoras es parte del criterio de terminado | C1: igual con B y con C |

#### 4. Ejemplos concretos

**EJ-N1.21 (AC; ver [T-N1.10.1](#t-n1-10-1)).** Demuestra la lectura de una sección y una variable de entorno que la completa. El `appsettings.json` de las tres versiones trae las rutas en `Rutas:Conocidas` (ver [T-N1.10.1](#t-n1-10-1)), y la línea que las lee es la misma en las tres:

```csharp
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
```

**Cambiar la configuración sin tocar el código** (`SALIDA.md`, paso 6). La versión 2 se levanta con una variable de entorno más:

```bash
cd src/EJ-N1.21.V2.RegistrosSueltos && Rutas__Conocidas__3=RN1234 dotnet run --no-build --urls http://localhost:5000
```

Resultado de la corrida del 2026-12-09: el alta de `RN12340010`, que sin la variable recibía 422 «La ruta RN1234 no existe.», ahora recibe 201, y la consulta final trae dos tramos:

```text
POST /tramos {"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5} -> {"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5} [201]
```

`Rutas__Conocidas__3` es la clave `Rutas:Conocidas:3`: el cuarto elemento del arreglo, porque las posiciones empiezan en 0 y el archivo trae tres. La variable no reemplazó la lista: la completó (medido). `appsettings.json` no cambió, ni el código.

**El entorno, medido.** Las cuatro corridas de EJ-N1.21, sin `ASPNETCORE_ENVIRONMENT` y sin `launchSettings.json`, escriben «Hosting environment: Production». EJ-N1.22, el alta con usuario de [T-N1.10.2](#t-n1-10-2), se corre con `ASPNETCORE_ENVIRONMENT=Development` y escribe «Hosting environment: Development» (`Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md`, paso 2). Ninguno de los dos ejemplos trae un `appsettings.Development.json`: que se cargue después de `appsettings.json` y lo pise es lo documentado, no lo medido acá.

#### 5. Preguntas guía

- La API levanta en el servidor pero rechaza todas las rutas. ¿Qué tres lugares mirás para saber qué lista de rutas leyó, y en qué orden?
  - *Pista:* el orden de las fuentes, en la primera respuesta de [T-N1.10.6, parte 2](#t-n1-10-6), y el paso 6 de la parte 4.
- ¿Qué valor de tu `appsettings.json` no tendría que estar en el repositorio? ¿Dónde va?
  - *Pista:* la fila de la cadena de conexión en [T-N1.10.6, parte 6](#t-n1-10-6) y [U-N3.5](Arquitectura-NET-Clean-3-API.md#u-n3-5).
- Corriste la API desde Visual Studio Code y dice «Hosting environment: Development»; en Docker dice «Production». ¿Qué fijó el entorno en cada caso?
  - *Pista:* la segunda respuesta de [T-N1.10.6, parte 2](#t-n1-10-6) y «El entorno, medido», en la parte 4.
- ¿Cuándo no aplica? Un valor que no cambia nunca entre computadoras (el formato del código de tramo, la regla de las progresivas) no es configuración: es una regla del dominio y vive en el código ([U-N1.4](#u-n1-4)).
  - *Pista:* la primera respuesta de [T-N1.10.6, parte 2](#t-n1-10-6).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `var rutas = new[] { "RN9999", "RN9998" };` en `Program.cs` | Las rutas en `appsettings.json`, leídas en el arranque |
| La cadena de conexión con la contraseña en `appsettings.json` del repositorio | La cadena sin secreto en el archivo y la contraseña afuera ([U-N3.5](Arquitectura-NET-Clean-3-API.md#u-n3-5)) |
| `AltaDeTramo` lee `IConfiguration` para buscar las rutas | `AltaDeTramo` recibe `RutasConocidas`; la configuración se lee en el arranque |
| Probar siempre en Production | Probar en Development, donde el contenedor revisa los registros al arrancar ([T-N1.10.7](#t-n1-10-7)) |

**Antipatrones.** Escribir en el código valores que cambian por computadora. Guardar secretos en `appsettings.json`. Usar `:` en el nombre de una variable de entorno en Linux. Leer la configuración desde el dominio.

**Puntos clave.**
- La configuración junta archivo, entorno y línea de órdenes; la fuente de más prioridad gana.
- En las variables de entorno, `__` hace de `:`.
- Sin `ASPNETCORE_ENVIRONMENT`, el entorno es Production.
- La configuración se lee en el arranque y llega a las clases como objeto, no como `IConfiguration`.

#### 7. Anexo

Plantilla comentada de `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Rutas": {
    "Conocidas": [ "RN9999", "RN9998", "RH0001" ]
  }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `Logging:LogLevel` | ¿Qué cantidad de mensajes del host y del framework quiero ver? |
| `AllowedHosts` | ¿Desde qué nombres de servidor acepta pedidos? (lo deja la plantilla `dotnet new web`) |
| `Rutas:Conocidas` | ¿Qué valor cambia entre esta computadora y otra, y quién lo usa? |
| (ausente) contraseñas, claves, tokens | ¿Es un secreto? Entonces no va acá |

**Lista de verificación.**
- [ ] Ningún valor que cambia entre computadoras está escrito en el código.
- [ ] Ningún secreto está en `appsettings.json` ni en otro archivo del repositorio.
- [ ] Se sabe qué entorno usa cada forma de correr la aplicación (terminal, Docker, servidor).
- [ ] Las clases del dominio y de la aplicación no reciben `IConfiguration`.

**Fuentes.** Microsoft Learn, *Configuration in ASP.NET Core*, https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0 (consultada el 2026-12-09; actualizada el 2026-12-08). Microsoft Learn, *.NET Generic Host in ASP.NET Core* ([T-N1.10.1](#t-n1-10-1)). Microsoft Learn, *Dependency injection in ASP.NET Core* ([T-N1.10.3](#t-n1-10-3)). `Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md` del repositorio de guías (revisión `aa7a889`).

<a id="t-n1-10-8"></a>
### T-N1.10.8 Si ya viste la inyección en Spring

Marca PPS: esencial · Escenarios: E1 · Ejemplos: EJ-N1.21 (AC, versiones 1 y 2: ver [T-N1.10.1](#t-n1-10-1) y [T-N1.10.3](#t-n1-10-3)); EJ-N1.2 (E\*, ver [T-N1.10.3](#t-n1-10-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué trabajo dejó de hacer `Program.cs` cuando pasó del `new` a mano al contenedor, y a ubicar lo que se sabe de Spring sin trasladarlo de más.

**Qué se necesita.** C# básico y [T-N1.10.3](#t-n1-10-3). No hace falta haber visto Spring: la sección empieza por el `new`.

Si nunca usaste inyección de dependencias, ya la hiciste a mano: en la versión 1 de EJ-N1.21, `Program.cs` crea `TramosEnMemoria` y `RutasConocidas`, y en cada pedido crea un `AltaDeTramo` y le pasa esas dos. Eso es inyectar: pasarle a una clase lo que necesita en vez de que lo cree ella. Lo que el contenedor agrega no es la idea, sino quién hace el trabajo. Esta sección compara las dos versiones línea por línea y, para quien vio algo de Java, pone al lado lo que dice Spring de su propio contenedor. Con React, a lo sumo una nota.

#### 2. Definición

**¿Qué hacía yo a mano con `new` que ahora hace el contenedor de `Program.cs`?**

**Respuesta: crear cada objeto en el orden correcto, pasarle a cada uno lo que pide su constructor y decidir cuántos hay de cada uno; con el contenedor, eso se declara una vez y lo hace .NET.**

Resuelve que `Program.cs` deje de cambiar cada vez que cambia un constructor. Comparando las dos versiones de EJ-N1.21, que dan la misma salida (`SALIDA.md`, paso 5):

| Trabajo | Versión 1, a mano | Versión 2, con el contenedor |
| --- | --- | --- |
| Crear `TramosEnMemoria` una sola vez | `var tramos = new TramosEnMemoria();` antes de `Build()` | `AddSingleton<TramosEnMemoria>()` |
| Crear `RutasConocidas` con las rutas | `new RutasConocidas(rutas)` | `AddSingleton(new RutasConocidas(rutas))`: la crea `Program.cs`, como antes |
| Crear un `AltaDeTramo` por pedido y pasarle sus piezas | `new AltaDeTramo(tramos, rutasConocidas)` dentro del endpoint | `AddScoped<AltaDeTramo>()` y el endpoint lo pide como parámetro |
| Saber qué pide cada constructor | `Program.cs` | el contenedor, que lee el constructor |

Microsoft lo dice en una línea: «ASP.NET Core provides a built-in service container, `IServiceProvider`», y «The framework creates instances of dependencies and disposes of them when they're no longer required» ([Microsoft Learn, *Dependency injection in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0)). **Qué no es:** otra arquitectura. `Tramos.cs` es el mismo archivo en las dos versiones; las clases no se enteraron del cambio. Tampoco es obligatorio: la versión 1 funciona, y en un programa chico es la mejor opción ([T-N1.10.3](#t-n1-10-3), «¿Cuándo no aplica?»).

**Si vi Spring, ¿qué pieza de Spring hace lo que hace el contenedor de `Program.cs`, y qué no conviene trasladar?**

**Respuesta: el contenedor de Spring, que crea los *beans* y les inyecta sus dependencias; en los dos, la dependencia puede entrar por el constructor, que es la forma que usa esta guía.**

Spring lo define así: «Dependency injection (DI) is a process whereby objects define their dependencies (that is, the other objects with which they work) only through constructor arguments, arguments to a factory method, or properties that are set on the object instance after it is constructed or returned from a factory method. The container then injects those dependencies when it creates the bean» ([Spring Framework, *Dependency Injection*](https://docs.spring.io/spring-framework/reference/core/beans/dependencies/factory-collaborators.html), Spring Framework 7.1.0). El *bean* de Spring es lo que acá se llama servicio registrado, y el contenedor de Spring es lo que acá es `IServiceProvider`. Lo mismo en los dos: el objeto declara qué necesita en su constructor y el contenedor se lo pasa al crearlo; `AltaDeTramo` sería igual en Java. **Qué no es:** «lo mismo con otro nombre». En este capítulo, cada servicio se registra con una línea explícita en `Program.cs` o en un `Add…` de su capa ([T-N1.10.4](#t-n1-10-4)), y su vida se elige en esa línea ([T-N1.3.3](#t-n1-3-3)). Cómo descubre Spring sus *beans* y cómo nombra sus vidas no se trata en esta guía: trasladar esas reglas a .NET sin la documentación de .NET a la vista queda SIN VERIFICAR.

**Nota para quien vio algo de React.** El *context* de React «lets the parent component make some information available to any component in the tree below it» ([React, *Passing Data Deeply with Context*](https://react.dev/learn/passing-data-deeply-with-context)). Se parece en que el componente recibe algo sin que se lo pasen a mano en cada nivel, pero no es un contenedor de servicios: no crea objetos a partir de su constructor ni les da una vida de pedido o de aplicación (criterio de esta guía).

El artefacto de esta sección es la tabla de arriba, completada para cualquier objeto nuevo. Con ella se cierra el núcleo; el cierre del capítulo, después de [U-N1.3](#u-n1-3), registra por interfaz y por capa ([T-N1.10.4](#t-n1-10-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo se arma igual con `new` o con el contenedor; la tabla dice qué cambió | C2: el panel hace lo mismo con sus páginas |
| E2, E3, E5, E6 · No aplica | La comparación es la misma para cualquier escenario: no agrega nada propio | — |
| E4 | No aplica por separado: el arranque en otra computadora es el de [T-N1.10.1](#t-n1-10-1) | — |
| E7 | Quien viene de Spring estima el arranque por lo que conoce; la tabla le marca qué no trasladar | C1: igual con B y con C |

#### 4. Ejemplos concretos

**EJ-N1.21, versiones 1 y 2 (AC; ver [T-N1.10.1](#t-n1-10-1) y [T-N1.10.3](#t-n1-10-3)).** De él, esta sección usa la comparación: `Tramos.cs` es idéntico en las dos (el `diff` entre los dos archivos no da diferencias), y la salida de las dos también (`SALIDA.md`, paso 5: `diff /tmp/v1.txt /tmp/v2.txt`, código 0). Lo único distinto es `Program.cs`: cuatro `new` en la versión 1 (dos antes de `Build()` y dos dentro de los endpoints) frente a cuatro registros en la 2.

**EJ-N1.2 (E\*; ver [T-N1.10.3](#t-n1-10-3)).** Los mismos tres pasos en consola: `Paso0`, la regla crea su detalle con `new`; `Paso1`, `Program.cs` arma las piezas a mano («composition root: el único que conoce las dos piezas», `Paso1/Program.cs:L1`); `Paso2`, el contenedor. Los tres escriben `Mate;3500` (`Ejemplos/01-Clean/EJ-N1.2-Conceptos-DI/SALIDA.md`).

No hay ejemplo en Java ni en React: la guía no los corre, y las citas de Spring y React son de su documentación oficial.

#### 5. Preguntas guía

- Completá la tabla de la parte 2 para `ConsultaDeTramos`. ¿Qué fila cambia?
  - *Pista:* la tabla de [T-N1.10.8, parte 2](#t-n1-10-8) y el registro de `ConsultaDeTramos` en la versión 2 ([T-N1.10.3, parte 4](#t-n1-10-3)).
- Un compañero que viene de Spring busca «dónde se escanean los componentes». ¿Qué le mostrás en `Program.cs`?
  - *Pista:* el «Qué no es» de la segunda respuesta de [T-N1.10.8, parte 2](#t-n1-10-8).
- ¿Qué tendrías que cambiar en la versión 1 si `AltaDeTramo` pidiera una tercera pieza? ¿Y en la versión 2?
  - *Pista:* la última fila de la tabla de [T-N1.10.8, parte 2](#t-n1-10-8) y el resumen de [T-N1.10.3](#t-n1-10-3).
- ¿Cuándo no aplica? Si nunca usaste Spring, la segunda pregunta de la parte 2 no te hace falta: la primera alcanza. Y si el programa tiene dos o tres piezas que no cambian, el `new` a mano sigue siendo la opción más clara.
  - *Pista:* el «¿Cuándo no aplica?» de [T-N1.10.3](#t-n1-10-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El contenedor es magia: crea lo que haga falta» | «El contenedor crea lo que está registrado, leyendo el constructor de cada clase» |
| «Es igual que Spring» | «Como en Spring, la dependencia entra por el constructor; el registro y la vida se escriben como dice la documentación de .NET» |
| «Con el contenedor cambié la arquitectura» | «Cambié quién crea los objetos; las clases son las mismas» |

**Antipatrones.** Aprender el contenedor sin haber hecho una vez el `new` a mano. Trasladar reglas de otro entorno sin la documentación de .NET. Usar el contenedor en un programa de tres clases porque «es lo profesional».

**Puntos clave.**
- Inyectar es pasarle a una clase lo que necesita; el `new` a mano ya lo hacía.
- El contenedor hace ese trabajo a partir de los registros y de los constructores.
- Con Spring comparte la idea y la inyección por constructor; el registro y las vidas se leen en la documentación de .NET.

#### 7. Anexo

Plantilla comentada de la comparación, para cualquier objeto nuevo:

| Campo | Pregunta que lo completa |
| --- | --- |
| Trabajo | ¿Qué objeto hay que crear y qué pide su constructor? |
| A mano | ¿Dónde estaría el `new`, y cuántas veces correría? |
| Con el contenedor | ¿Qué registro lo reemplaza, con qué vida, y quién lo pide? |

**Lista de verificación.**
- [ ] Cada fila tiene la línea de la versión a mano y la línea del registro.
- [ ] La vida del registro coincide con cuántas veces corría el `new`.
- [ ] Ninguna afirmación sobre Spring o React va sin su documentación.

**Fuentes.** Microsoft Learn, *Dependency injection in ASP.NET Core* ([T-N1.10.3](#t-n1-10-3)). Spring Framework 7.1.0, *Dependency Injection*, https://docs.spring.io/spring-framework/reference/core/beans/dependencies/factory-collaborators.html (consultada el 2026-12-08). React, *Passing Data Deeply with Context*, https://react.dev/learn/passing-data-deeply-with-context (consultada el 2026-12-08). Lab-Documentos, repositorio público, revisión `19fa5b9`: `…/Dot-NET-Arquitectura-Lab/Conceptos-DI/`. `Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.2-Conceptos-DI/SALIDA.md` del repositorio de guías (revisiones `aa7a889` y `264647b`).

<a id="u-n1-2"></a>
## U-N1.2 Regla de dependencia y Clean

Marca PPS: esencial; [T-N1.2.3](#t-n1-2-3), opcional

**Qué es.** En [U-N1.1](#u-n1-1) la referencia entre dos proyectos resultó ser una flecha con dirección. El caso de estudio reparte el alta de un tramo en varios proyectos: uno con lo que es verdad del tramo, otro con lo que quiere hacer el usuario de carga, otro que lo guarda en la base y otros que lo publican y lo muestran. Esta unidad responde hacia dónde puede apuntar cada flecha para que la regla del tramo no dependa de la base, y le pone nombre a esa respuesta: la regla de dependencia de la arquitectura Clean. Cómo guarda el dominio un tramo sin nombrar la base es la unidad siguiente, [U-N1.3](#u-n1-3); la prueba que vigila las flechas en cada compilación es de [U-N1.6](#u-n1-6).

**Para quién.** El practicante (perfiles A, B y C) que va a armar el esqueleto del alta del tramo (E1) y del bacheo (E2). Sirve igual con el método tradicional o con SDD (C1), y con el panel o con otro cliente (C2). E1 a E7 son los escenarios del caso; C1 a C5, sus contextos, y N1 a N4, los núcleos de esta guía: los define el [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos), [núcleos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura)); en C1, el método es el tradicional o SDD ([líneas](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)).

**Qué deja.** Dibujar las referencias de la solución del tramo, señalar la que viola la regla y decir de qué fuente sale la regla. Se comprueba con la evaluación de la unidad: dado un diagrama con una flecha hacia afuera, el lector la encuentra y explica qué se pierde. Es la condición del punto 2 de la definición de terminado del Plan de Trabajo, «regla en la capa de aplicación con pruebas unitarias»: sin la regla de dependencia, esa prueba necesita la base.

**Qué hay que saber antes.** [U-N1.1](#u-n1-1) (guía 1, «Solución, proyecto, referencia y paquete»): qué es una referencia de proyecto y qué pasa cuando dos proyectos se referencian entre sí ([T-N1.1.2](#t-n1-1-2)). Ayuda, sin ser condición, haber leído la apertura de [U-N1.9](#u-n1-9), que muestra qué duele cuando la lógica depende de la base.

**Temas.** [T-N1.2.1 Regla de dependencia](#t-n1-2-1) · [T-N1.2.2 El «estándar de Microsoft»](#t-n1-2-2) · [T-N1.2.3 Clean, Hexagonal, Onion](#t-n1-2-3) · [T-N1.2.4 Qué se gana y qué se paga](#t-n1-2-4)

<a id="t-n1-2-1"></a>
### T-N1.2.1 Regla de dependencia

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.11 (AC, con `SALIDA.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir hacia dónde puede apuntar cada referencia de la solución del tramo, a reconocer la que rompe la regla y a leer lo que dicen el compilador y el build cuando alguien la agrega.

**Qué se necesita.** [T-N1.1.2](#t-n1-1-2) (la referencia y el error `MSB4006`), una terminal, y el SDK que fija `global.json` (10.0.403) o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`.

Una solución de varios proyectos no ordena nada por sí sola: lo que la ordena es hacia dónde apuntan sus referencias. La regla de dependencia dice que apuntan siempre hacia el centro, donde está lo que es verdad del tramo, y nunca hacia afuera, donde están la base, la API y el panel. Así la regla del tramo se escribe una vez y se prueba sin levantar la base. Esta sección muestra la regla en el esqueleto del caso, EJ-N1.11, y las dos fallas que la hacen visible: el dominio que quiere usar algo de afuera y no puede, y la referencia prohibida que deja la solución sin compilar.

#### 2. Definición

**¿Hacia dónde puede apuntar la referencia entre dos proyectos sin que el negocio dependa de la base?**

**Respuesta: sólo hacia adentro, hacia el código que guarda las reglas del caso; nada de adentro puede nombrar algo de afuera.**

Esa es la regla de dependencia. Resuelve que la regla del tramo no cambie ni se rompa cuando cambia la base, la API o la pantalla, y que se pueda probar sin ellas. El Plan de Trabajo la pide en su fila de estructura: «Arquitectura limpia: reglas de negocio escritas una vez en el centro, probadas sin base ni pantalla, compartidas por panel y API». Robert C. Martin, que le dio el nombre, la formula así: «This rule says that source code dependencies can only point inwards», y «Nothing in an inner circle can know anything at all about something in an outer circle» (Martin, *The Clean Architecture*, 2012). La guía de Microsoft lo dice sobre su diagrama de círculos: «In this diagram, dependencies flow toward the innermost circle» (Microsoft Learn, *Common web application architectures*). En las dos fuentes, «dependencia» quiere decir lo que el código nombra: el tipo que usa y, en .NET, la referencia que lo deja usarlo (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`, §2.1).

**Qué no es:** una ubicación en disco. Los círculos expresan «**dependencia, no ubicación**: los proyectos son hermanos en disco y en espacios de nombres; la cebolla existe solo en sus referencias» (guía de arquitectura de Lab-Documentos, `ARQ`). Una carpeta `Core/` con subcarpetas no hace cumplir nada: lo hacen las referencias entre proyectos, y por qué las carpetas no alcanzan es de [T-N1.6.2](#t-n1-6-2). Tampoco es una pila de capas, una encima de otra: lo que cuenta es hacia dónde apunta cada flecha, porque «no es una regla de orden sino de dirección» (`ARQ`). Y no es la inversión de dependencias, el vecino con el que más se confunde: la inversión es cómo se cumple la regla cuando el centro necesita algo de afuera, como guardar un tramo; el centro «declara una interfaz adentro y la implementación vive afuera» (`ARQ`), y eso es de [T-N1.3.1](#t-n1-3-1).

Términos de apoyo. Una **capa** es un grupo de código con una sola clase de responsabilidad; en esta guía, cada capa es un proyecto. Las del caso son seis:
- `Domain`: lo que es verdad del tramo, por cualquier vía ([U-N1.4](#u-n1-4));
- `Application`: lo que quiere hacer el usuario, el caso de uso ([U-N1.5](#u-n1-5));
- `Infrastructure`: cómo se guarda (la guía lo construye en N2);
- `WebAPI`: lo que se publica por HTTP (N3);
- `Contracts`: los tipos que la API comparte con sus clientes ([T-N1.6.3](#t-n1-6-3));
- `Panel`: lo que ve la persona (N4).

En el caso, el centro es `Domain`, alrededor va `Application`, y afuera quedan `Infrastructure`, `WebAPI` y `Panel`. Cada flecha de afuera termina en el centro:

```mermaid
flowchart LR
  subgraph nucleo["Centro: lo que es verdad del tramo y sus casos de uso"]
    Application["Tramos.Application"] --> Domain["Tramos.Domain"]
  end
  Infrastructure["Tramos.Infrastructure"] --> Application
  WebAPI["Tramos.WebAPI"] --> Application
  WebAPI -->|arranque| Infrastructure
  WebAPI --> Contracts["Tramos.Contracts"]
  Panel["Tramos.Panel"] --> Contracts
  Domain -.->|prohibida| Infrastructure
```

Las flechas llenas son las referencias de EJ-N1.11, tal como las lista `dotnet list … reference` (`SALIDA.md`, paso 2). La punteada es la que viola la regla: `Domain` nombraría algo de afuera. Dos flechas piden una palabra:
- **`WebAPI → Infrastructure`.** La API está afuera y referencia otro proyecto de afuera para el arranque: ahí se registra qué implementación recibe cada interfaz. Microsoft lo admite con un límite: «the UI layer project may need to reference the Infrastructure project», pero «developers should limit actual references to types in the Infrastructure project to the app's composition root». Por qué ese lugar es uno solo es de [T-N1.3.2](#t-n1-3-2). En EJ-N1.11 todavía no hay nada que registrar: la `WebAPI` usa `Infrastructure` sólo para la demostración de `/capas`, en su `Program.cs` ([T-N1.2.4](#t-n1-2-4)). El primer registro de la cadena aparece en EJ-N2.7, con `builder.Services.AddInfrastructure(…)` en el `Program.cs` de su `WebAPI`.
- **`Panel → Contracts`.** El panel es otra aplicación, que le va a hablar a la API por HTTP desde los ejemplos del panel de esta guía; en EJ-N1.11 es la plantilla vacía de Blazor y todavía no le pide nada (`SALIDA.md`, «Lo que sirve a quien escribe»). No referencia `Application` ni `Infrastructure`, sólo el contrato que comparte con la API ([T-N1.6.3](#t-n1-6-3)). `Contracts` no nombra ninguna capa.

La `WebAPI` llega a `Domain` sin referenciarlo, porque las referencias de proyecto son transitivas: lo alcanza a través de `Application`. No es una violación (la flecha sigue apuntando hacia adentro), y su porqué es de [T-N1.6.1](#t-n1-6-1).

El artefacto que deja esta sección, el mapa de referencias de la solución con su flecha prohibida, es el que usa la pregunta siguiente: si `Domain` no puede nombrar la base, ¿cómo guarda un tramo? ([T-N1.3.1](#t-n1-3-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La regla del código del tramo vive en `Domain`, el alta en `Application`; la base y la API quedan afuera y apuntan hacia ellos | C2: con el panel, la única flecha del cliente va a `Contracts` |
| E2 | El bacheo suma clases en las mismas capas; ninguna flecha nueva sale del centro | Ninguno |
| E3 | No aplica: QGIS escribe en la base sin pasar por el código, y la regla de dependencia no lo alcanza. Qué regla tiene que vivir en la base por eso es de [T-N1.4.3](#t-n1-4-3) | — |
| E4 | Las flechas viajan en los `.csproj`: en otra computadora, `dotnet build` rechaza la referencia prohibida igual que en la propia | Con el SDK de `global.json` ([T-N1.1.1](#t-n1-1-1)) |
| E5 | Fuera del compromiso: un cliente sin conexión respeta la misma regla, con una sola flecha a `Contracts` ([T-N1.6.3](#t-n1-6-3)) | C2: captura MAUI, en la guía 7 |
| E6 | No aplica: la revisión en oficina no agrega proyectos ni flechas | — |
| E7 | Antes de escribir código, la lista de flechas permitidas entra en las tareas por capa | C1, abajo |

En C1, la regla es la misma con los dos métodos. Con el tradicional (B), el equipo la comprueba compilando y corriendo las pruebas de arquitectura. Con SDD (C), la tabla de referencias entra en la especificación como restricción, y se verifica igual.

#### 4. Ejemplos concretos

**EJ-N1.11 (AC, con `SALIDA.md`).** Demuestra la regla de dependencia hecha cumplir en el esqueleto del caso: seis proyectos, uno por capa, con las referencias del diagrama de la parte 2, y cuatro proyectos de pruebas. Muestra también que el dominio no puede usar un tipo de `Infrastructure`, y que «arreglarlo» con la referencia prohibida deja la solución sin compilar. Es el primer paso de la cadena de código de la guía: los ejemplos siguientes (EJ-N1.12, EJ-N1.13 y otros) son copias de esta solución que crecen. Precondiciones: el SDK 10.0.403 o Docker con su imagen, y red para el primer `restore` (la descarga de paquetes). No pide base. Resultado esperado: el que muestra la tabla de abajo, sacado de la corrida. Dónde: `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/` del repositorio de guías, con `README.md` y `SALIDA.md`, revisión `aa7a889`; corrida del 2026-12-09 con `mcr.microsoft.com/dotnet/sdk:10.0.403`.

El ejemplo ya está armado: cómo se crea una solución y se agregan referencias es [T-N1.1.2](#t-n1-1-2), y el árbol completo de carpetas, [T-N1.6.1](#t-n1-6-1). Para correrlo sin instalar el SDK, desde la raíz del repositorio de guías (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Adentro del contenedor, o en la carpeta del ejemplo si se tiene el SDK:

```bash
dotnet build EJ-N1.11-Esqueleto.slnx
dotnet list src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference
dotnet list src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj reference
dotnet test EJ-N1.11-Esqueleto.slnx
```

Lo que salió (`SALIDA.md`, pasos 1 a 3): el build da `Build succeeded.` con 0 avisos y 0 errores; `Domain` responde «There are no Project to Project references in project …», y `Application` lista sólo `../EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj`. Las referencias de los seis proyectos:

| Proyecto | Referencia a (salida de `dotnet list … reference`) |
| --- | --- |
| `Tramos.Domain` | ninguno |
| `Tramos.Application` | `Domain` |
| `Tramos.Infrastructure` | `Application` |
| `Tramos.Contracts` | ninguno |
| `Tramos.WebAPI` | `Application`, `Infrastructure`, `Contracts` |
| `Tramos.Panel` | `Contracts` |

Cada proyecto de capa tiene una sola clase, `Capa`, que no es lógica del caso: sirve para ver qué alcanza cada uno. Es el único código de las bibliotecas de capa que se escribe a mano, y es igual en las cuatro capas salvo el espacio de nombres y el texto (`"Domain"`, `"Application"`, `"Infrastructure"`, `"Contracts"`):

```csharp
// src/EJ-N1.11.Tramos.Domain/Capa.cs
namespace Tramos.Domain;

/// <summary>
/// Marca de la capa. No es lógica del caso: sirve para ver, al compilar, qué capas alcanza
/// cada proyecto por sus referencias.
/// </summary>
public static class Capa
{
    public const string Nombre = "Domain";
}
```

Los `.csproj` los genera `dotnet new classlib`; a mano se cambian dos propiedades, para que el ensamblado y el espacio de nombres no lleven el id del ejemplo (`Tramos.Application`, y no `EJ-N1.11.Tramos.Application`). La `<ProjectReference>` la escribe `dotnet add … reference`. Así queda el de `Application`:

```xml
<!-- src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <ProjectReference Include="..\EJ-N1.11.Tramos.Domain\EJ-N1.11.Tramos.Domain.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Application</RootNamespace>
    <AssemblyName>Tramos.Application</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

Los demás `.csproj` cambian sólo en el nombre y en sus `<ProjectReference>`, las de la tabla. El de `Domain` no tiene ninguna.

**Falla provocada 1: el dominio quiere usar algo de afuera** (`SALIDA.md`, paso 5). Se agrega a `Domain` este archivo, que nombra un tipo de `Infrastructure`:

```csharp
// src/EJ-N1.11.Tramos.Domain/Atajo.cs
namespace Tramos.Domain;

// Falla provocada: el dominio quiere usar algo de Infrastructure.
public static class Atajo
{
    public static readonly Type Destino = typeof(Tramos.Infrastructure.Capa);
}
```

`dotnet build EJ-N1.11-Esqueleto.slnx` sale con código 1:

```text
Atajo.cs(6,57): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?)
```

Es la regla haciéndose cumplir: sin referencia, el tipo de afuera no existe para el dominio. La guía de arquitectura de Lab-Documentos lo dice con su propio ejemplo: «el error CS0234 de L07 es la regla haciéndose cumplir» (`ARQ`).

**Falla provocada 2: «arreglarlo» con la flecha prohibida** (`SALIDA.md`, paso 6). Con `Atajo.cs` todavía en su lugar, se agrega la referencia que el error parece pedir:

```bash
dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
dotnet build EJ-N1.11-Esqueleto.slnx
```

`dotnet add` sale con código 0 y escribe «Reference `..\EJ-N1.11.Tramos.Infrastructure\EJ-N1.11.Tramos.Infrastructure.csproj` added to the project.». El build sale con 1:

```text
error MSB4006: There is a circular dependency in the target dependency graph involving target "_GenerateRestoreProjectPathWalk". [/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj]
```

`Infrastructure` ya llegaba a `Domain` a través de `Application`; con la flecha nueva, `Domain` llega a `Infrastructure`, y el círculo se cierra. Es el mismo `MSB4006` de [T-N1.1.2](#t-n1-1-2), ahora con tres proyectos.

⚠ **Trampa:** `dotnet add … reference` acepta la referencia prohibida y sale con 0; el error aparece recién en el build, y señalado en `Infrastructure`, no en `Domain`, que es donde está la flecha nueva. Leé el `.csproj` que tocaste, no sólo el proyecto que nombra el error.

Para volver al estado inicial, se quita la referencia con la ruta del `.csproj` y se borra `Atajo.cs` (`SALIDA.md`, paso 6, últimas órdenes):

```bash
dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
rm src/EJ-N1.11.Tramos.Domain/Atajo.cs
```

El esqueleto sólo frena la flecha prohibida cuando cierra un círculo: la que no lo cierra compila, y eso es parte de lo que se paga ([T-N1.2.4](#t-n1-2-4)).

#### 5. Preguntas guía

- ¿Qué flecha agregarías para que `Domain` guarde un tramo en la base, y por qué no se puede? (La respuesta que sí se puede es de [T-N1.3.1](#t-n1-3-1).)
  - *Pista:* la flecha punteada del diagrama de [T-N1.2.1, parte 2](#t-n1-2-1) y la «Falla provocada 2» de la parte 4.
- Te pasan el diagrama de referencias de una solución con seis proyectos. ¿Cómo encontrás la flecha que apunta hacia afuera, y qué se pierde con ella?
  - *Pista:* la regla y el diagrama de [T-N1.2.1, parte 2](#t-n1-2-1); lo que se pierde, en la tabla del balance de [T-N1.2.4, parte 2](#t-n1-2-4).
- El build falla con `MSB4006` y nombra `Infrastructure`. ¿Qué archivo abrís primero, y qué buscás en él?
  - *Pista:* la «Trampa» que sigue a la «Falla provocada 2», en [T-N1.2.1, parte 4](#t-n1-2-1).
- ¿Por qué la `WebAPI` puede referenciar `Infrastructure` y `Application` no?
  - *Pista:* las dos flechas «que piden una palabra», en [T-N1.2.1, parte 2](#t-n1-2-1), y el composition root de [T-N1.3.2, parte 2](#t-n1-3-2).
- ¿Cuándo no aplica? Cuando hay una sola aplicación con pocas reglas: ahí, «el esquema página → servicio → EF Core en un único proyecto es una arquitectura legítima», y la regla «empieza a pagar cuando aparecen reglas que proteger» o «una segunda forma de acceder a los mismos datos» (`ARQ`). El caso de estudio tiene las dos: las reglas del diccionario, y el panel y la API sobre los mismos datos.
  - *Pista:* lo que se paga, en la tabla del balance de [T-N1.2.4, parte 2](#t-n1-2-4).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «`Domain` referencia `Infrastructure` para poder guardar» | «`Domain` no referencia nada; quien guarda está afuera y apunta hacia adentro» ([T-N1.3.1](#t-n1-3-1)) |
| «Está bien: los proyectos están en la carpeta `Core/`» | «Está bien: `dotnet list … reference` muestra que ninguna flecha sale de `Domain`» |
| «`dotnet add` dio 0, la referencia es válida» | «`dotnet add` acepta cualquier referencia; el build y las pruebas dicen si respeta la regla» |
| Un diagrama con `Application` apilado sobre `Infrastructure` | Un diagrama con las capas de afuera alrededor del centro, cada una con su flecha hacia adentro |

**Antipatrones.** Agregar la referencia que pide el error sin preguntar hacia dónde apunta; confundir la carpeta con la capa; leer el diagrama en capas apiladas, que es la imagen de «la lógica depende de la base» ([T-N1.9.2](#t-n1-9-2)); creer que si compila, respeta la regla.

**Puntos clave.**
- Las referencias apuntan sólo hacia adentro, hacia `Domain`; nada de adentro nombra algo de afuera.
- La regla vive en los `.csproj`, no en las carpetas.
- `WebAPI → Infrastructure` es para el arranque, donde se registran los servicios; en EJ-N1.11 sólo sirve a la demostración de `/capas`.
- El compilador frena el uso sin referencia (`CS0234`); el build, ya en el restore, frena la flecha prohibida que cierra un círculo (`MSB4006`); la que no lo cierra pasa (ver [T-N1.2.4](#t-n1-2-4)).

#### 7. Anexo

Plantilla comentada del mapa de referencias, el artefacto de esta sección. Se completa una fila por proyecto, con la salida de `dotnet list <proyecto> reference`:

| Proyecto | Referencia a | ¿Adentro o afuera? | ¿Cada flecha apunta hacia adentro? |
| --- | --- | --- | --- |
| `Tramos.Domain` | ninguno | centro | — |
| `Tramos.Application` | `Domain` | alrededor del centro | sí |
| … | … | … | … |

| Columna | Pregunta que la completa |
| --- | --- |
| Proyecto | ¿Qué proyectos tiene la solución (`dotnet sln list`)? |
| Referencia a | ¿Qué dice `dotnet list <proyecto> reference`, y no lo que creo que tiene? |
| ¿Adentro o afuera? | ¿Este proyecto guarda reglas del caso, o habla con la base, con HTTP o con la persona? |
| ¿Cada flecha apunta hacia adentro? | ¿El proyecto al que apunta está más cerca del centro? Si no, ¿es la excepción del arranque (`WebAPI → Infrastructure`) o el contrato (`→ Contracts`)? |

**Lista de verificación.**
- [ ] `Domain` no referencia ningún proyecto.
- [ ] Ninguna flecha sale del centro hacia afuera.
- [ ] La única flecha entre dos proyectos de afuera es `WebAPI → Infrastructure`, y sus tipos se usan sólo en el arranque (`Program.cs`).
- [ ] El cliente (`Panel`) sólo referencia `Contracts`, y `Contracts` no referencia nada.
- [ ] `dotnet build` da 0 errores y las pruebas de arquitectura pasan; sé qué proyectos no tienen la suya (en EJ-N1.11, `WebAPI` y `Panel`).

**Fuentes.** Robert C. Martin, *The Clean Architecture*, https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html (consultada el 2026-12-09). Microsoft Learn, *Common web application architectures*, https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures (consultada el 2026-12-09; la página se actualizó el 2026-12-04). `ARQ`: `Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md` del repositorio público Lab-Documentos, revisión `19fa5b9` (§2.1, L255, L256 y L260; L531). Plan de Trabajo de la PPS, fila de estructura y definición de terminado. `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md`, revisión `aa7a889`. `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI/Program.cs`, línea 7, revisión `aa7a889`.

<a id="t-n1-2-2"></a>
### T-N1.2.2 El «estándar de Microsoft»

Marca PPS: esencial · Escenarios: E1, E2, E7 · Ejemplos: EJ-N1.10 (Ext, sólo lectura); EJ-N1.11 (ver [T-N1.2.1](#t-n1-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué toma esta guía de la arquitectura Clean que describe Microsoft y qué es adaptación propia, sin atribuirle a Microsoft lo que no dice.

**Qué se necesita.** [T-N1.2.1](#t-n1-2-1) y leer inglés técnico.

El pedido del proyecto habla de «Arquitecturas de dependencias clean en .NET del estandar de microsoft», y el Plan de Trabajo cita como fuente de su estructura una página de Microsoft Learn. Esa página describe una arquitectura con un solo núcleo, el *Application Core*; esta guía lo parte en dos proyectos, `Domain` y `Application`. Las dos cosas son ciertas a la vez, y conviene saber cuál es cuál antes de escribir un ADR, una especificación o una defensa: la regla de dependencia es la de Microsoft; la partición en capas, no. Esta sección arma esa correspondencia y la compara con la aplicación de referencia de Microsoft, eShopOnWeb, leída sin copiarla.

#### 2. Definición

**Pregunta: la de [T-N1.2.1](#t-n1-2-1)** (¿hacia dónde puede apuntar la referencia entre dos proyectos sin que el negocio dependa de la base?). Esta sección no responde una pregunta nueva: dice de qué fuente sale la respuesta y qué parte de ella es adaptación.

**Respuesta: la regla de la arquitectura Clean de la guía de Microsoft *Common web application architectures*, con la partición en capas de la guía de arquitectura de Lab-Documentos y de la tarea 3 del Plan.**

La fuente es la que cita el Plan de Trabajo como referencia [7], «Microsoft Learn, arquitecturas web comunes, "Arquitectura limpia"», en su fila de estructura. La página pone en el centro las reglas del negocio y da vuelta la dependencia: «Clean architecture puts the business logic and application model at the center of the application. Instead of having business logic depend on data access or other infrastructure concerns, this dependency is inverted: infrastructure and implementation details depend on the Application Core». Ese centro es **uno solo**: «The Application Core holds the business model, which includes entities, services, and interfaces», y lista sus tipos, desde «Entities (business model classes that are persisted)» hasta «Domain Events and Handlers».

La guía separa ese centro en dos proyectos: `Domain`, con lo que es verdad del tramo, y `Application`, con los casos de uso. La separación sale de la tabla de referencias de la guía de arquitectura de Lab-Documentos (`ARQ` §8.3) y de la tarea 3 del Plan, que pide «Capas según [7] (dominio, aplicación, infraestructura, API, panel)». La tarea 3 nombra «dominio» y «aplicación» como capas distintas y las atribuye a [7], que tiene un solo núcleo: la adaptación ya está en el Plan, y la guía la declara.

**Qué no es:** «la norma de Microsoft». La página es un capítulo de un libro electrónico que describe y recomienda: dice que el soporte de inyección de ASP.NET Core «makes this architecture the most appropriate way to structure non-trivial monolithic applications», sin fijar cuántos proyectos ni cómo se llaman. Tampoco es eShopOnWeb: la aplicación de referencia muestra una manera de aplicar la regla, no la única.

Por eso, en un ADR o en una especificación, se escribe «la arquitectura Clean de la guía de Microsoft *Common web application architectures*, con la partición en capas de la guía de arquitectura y del Plan», y nunca «la norma de Microsoft» ni «tal como la describe Microsoft» (criterio de esta guía).

La correspondencia entre las cuatro fuentes:

| Microsoft, la página | eShopOnWeb (`4da8212`) | `ARQ` §8.3 | Esta guía (EJ-N1.11) |
| --- | --- | --- | --- |
| Application Core: entidades, agregados, interfaces, servicios de dominio, especificaciones…; también DTO | `ApplicationCore` | `Domain` (entidades, objetos de valor, interfaces de repositorio) y `Application` (casos de uso, handlers) | `Tramos.Domain` y `Tramos.Application` |
| Infrastructure | `Infrastructure` | `Infrastructure` | `Tramos.Infrastructure` |
| UI layer: controladores, vistas, `Program.cs` | `Web`, `PublicApi`, `BlazorAdmin` | `WebAPI` y los clientes | `Tramos.WebAPI` y `Tramos.Panel` |
| No es una capa: los DTO pueden vivir en el Application Core | `BlazorShared` | `Contracts` | `Tramos.Contracts` |

Un DTO (*data transfer object*) es una clase que sólo lleva datos de un lado a otro, sin reglas; los de la API son de [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5). La fila de abajo es la menos segura: que `BlazorShared` cumpla en eShopOnWeb el papel de `Contracts` es lectura de esta guía, por su nombre y por sus carpetas (`Interfaces`, `Models`); no se midió qué tipos tiene. Lo que sí se ve en su `.csproj` está en la parte 4.

El artefacto de esta sección, la cita correcta de la fuente con su adaptación declarada, es el que necesita el ADR de la estructura ([T-N1.7.2](#t-n1-7-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Al defender el esqueleto del tramo, se sabe qué parte sale de Microsoft y qué parte es adaptación | C1, abajo |
| E2 | El bacheo no cambia la correspondencia: se suma a las mismas capas | Ninguno |
| E3, E4, E5, E6 · No aplica: no deciden ni citan la estructura de capas | — | — |
| E7 | La fuente de la estructura entra en el ADR antes de escribir código ([T-N1.7.2](#t-n1-7-2)) | C3: en el compromiso, el ADR de la tarea 3 |

En C1, con el método tradicional (B), la cita va en el ADR. Con SDD (C), va en la constitución, la regla que fija la arquitectura para todas las especificaciones ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)), y la partición en capas se escribe como decisión propia, no como requisito de Microsoft.

#### 4. Ejemplos concretos

**EJ-N1.10 (Ext, sólo lectura).** Demuestra cómo aplica la regla la aplicación de referencia que nombra la página de Microsoft: «The eShopOnWeb reference application uses the Clean Architecture approach in organizing its code into projects». Precondiciones: un navegador. No se clona, no se compila y no se copia código de ahí: el repositorio está archivado («This repository was archived by the owner on Jan 13, 2025. It is now read-only.») y su README dice «The `main` branch is currently running ASP.NET Core 8.0», una versión anterior a la de la guía. Su README remite a su sucesor, `dotnet/eShop`, que la guía no usa. Resultado esperado: la lista de referencias de abajo. Dónde: https://github.com/dotnet-architecture/eShopOnWeb, revisión `4da8212`; es público.

En la carpeta `src/` hay seis proyectos: `ApplicationCore`, `Infrastructure`, `Web`, `PublicApi`, `BlazorAdmin` y `BlazorShared`. Sus `<ProjectReference>`, leídas en cada `.csproj` en esa revisión:

| Proyecto | Referencia a |
| --- | --- |
| `ApplicationCore` | `BlazorShared` |
| `Infrastructure` | `ApplicationCore` |
| `PublicApi` | `ApplicationCore`, `Infrastructure` |
| `Web` | `ApplicationCore`, `BlazorAdmin`, `BlazorShared`, `Infrastructure` |
| `BlazorAdmin` | `BlazorShared` |
| `BlazorShared` | ninguno |

Tres cosas para leer ahí:
- **La regla se cumple:** `Infrastructure` apunta al núcleo, y no al revés.
- **El borde referencia `Infrastructure`:** `Web` y `PublicApi`, como la `WebAPI` del caso. Los dos la usan en el arranque: su `Program.cs` llama a `Microsoft.eShopWeb.Infrastructure.Dependencies.ConfigureServices(…)` para registrar los servicios. Si otros archivos de `Web` o de `PublicApi` usan tipos de `Infrastructure` no se midió: SIN VERIFICAR.
- **El núcleo referencia un proyecto compartido:** `ApplicationCore → BlazorShared`. En la tabla de esta guía, el centro no referencia nada: `Domain → Contracts` es justamente la flecha que EJ-N1.11 pone en rojo ([T-N1.2.4](#t-n1-2-4)). Para `Application`, la guía de arquitectura admite `Application → Contracts` como «Apartamiento válido» si la API es la única entrada a los casos de uso, con un costo: «un cambio de contrato obliga a tocar los Use Cases» (`ARQ`). No es un error de Microsoft: es otra decisión sobre la misma regla, y muestra que la tabla de referencias es elección de cada solución.

**EJ-N1.11 (ver [T-N1.2.1](#t-n1-2-1)).** De él se usa sólo la última columna de la tabla de correspondencia: los seis proyectos del caso, con `Domain` y `Application` separados.

#### 5. Preguntas guía

- ¿Qué podés afirmar citando la página de Microsoft, y qué tenés que declarar como adaptación?
  - *Pista:* la respuesta y el «Qué no es» de [T-N1.2.2, parte 2](#t-n1-2-2).
- Un compañero escribe en el ADR: «Usamos el estándar de Microsoft: Domain, Application, Infrastructure y WebAPI». ¿Qué corregís, y con qué ancla?
  - *Pista:* el párrafo «Por eso, en un ADR…» de [T-N1.2.2, parte 2](#t-n1-2-2) y la frase comentada de la parte 7.
- ¿Qué fila de la tabla de correspondencia es la menos segura, y qué haría falta medir para afirmarla?
  - *Pista:* el párrafo que sigue a la tabla de correspondencia, en [T-N1.2.2, parte 2](#t-n1-2-2), y el `.csproj` de eShopOnWeb en la parte 4.
- ¿Cuándo no aplica? Cuando las reglas son pocas y no hay casos de uso que separar: entonces un solo núcleo, como el *Application Core* de Microsoft, alcanza, y partirlo en `Domain` y `Application` es un escalón que se sube cuando aparecen «reglas ricas» (`ARQ` §9.2, diagrama 9.1).
  - *Pista:* el centro único de Microsoft, en [T-N1.2.2, parte 2](#t-n1-2-2), y la escalera de [T-N1.7.1](#t-n1-7-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Microsoft manda separar `Domain` y `Application`» | «La regla es la de la arquitectura Clean de Microsoft; la partición en `Domain` y `Application` es de la guía de arquitectura y de la tarea 3 del Plan» |
| «Copiamos la estructura de eShopOnWeb» | «Leímos eShopOnWeb (archivado, ASP.NET Core 8.0) para ver la regla aplicada; la estructura es la de la guía» |
| La cita sin URL ni fecha | La cita con la URL de la página y la fecha en que se abrió |

**Antipatrones.** Citar a Microsoft para una decisión propia; copiar código de una aplicación archivada en otra versión de .NET; tomar la aplicación de referencia como la norma.

**Puntos clave.**
- La regla de dependencia sale de la guía de Microsoft que cita el Plan como [7].
- Microsoft tiene un solo núcleo; la partición en `Domain` y `Application` es adaptación, y se declara.
- eShopOnWeb se lee, no se copia: está archivado y en ASP.NET Core 8.0.

#### 7. Anexo

La sección no tiene plantilla propia: su artefacto es una frase que va en el ADR ([T-N1.7.2](#t-n1-7-2), con `Plantilla-ADR.md`). Se comenta aquí:

```markdown
**Fuente de la estructura.** La arquitectura Clean de la guía de Microsoft
*Common web application architectures* (<URL>, consultada el <fecha>), con
la partición en capas de <fuente de la partición>. Adaptación: <qué se separó
o se juntó respecto del Application Core, y por qué>.
```

| Campo | Pregunta que lo completa |
| --- | --- |
| La página y la fecha | ¿Qué página abrí, y cuándo? |
| La partición | ¿De dónde sale cada capa que no está en la página? |
| La adaptación | ¿Qué hace mi solución distinto de un solo núcleo, y qué lo justifica? |

**Lista de verificación.**
- [ ] La frase nombra la página, no «Microsoft» a secas.
- [ ] La partición en capas tiene su propia fuente.
- [ ] Ninguna frase dice «norma» ni «estándar» sin las comillas del pedido.

**Fuentes.** Microsoft Learn, *Common web application architectures* ([T-N1.2.1](#t-n1-2-1)). eShopOnWeb, https://github.com/dotnet-architecture/eShopOnWeb, revisión `4da8212`, consultado el 2026-12-09. `ARQ` (§8.3, L2413-L2423; §9.2). Plan de Trabajo de la PPS, fila de estructura, tarea 3 y referencia [7].

<a id="t-n1-2-3"></a>
### T-N1.2.3 Clean, Hexagonal, Onion

Marca PPS: opcional · Escenarios: E1, E7 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer la regla de dependencia cuando la bibliografía la llama con otro nombre.

**Qué se necesita.** [T-N1.2.1](#t-n1-2-1).

Quien busca sobre la regla de dependencia encuentra varios nombres: arquitectura hexagonal, puertos y adaptadores, cebolla, Clean. Esta sección dice qué tienen en común, qué no se pudo comprobar que los distinga y con qué se confunden. Es opcional: el compromiso de la PPS no la necesita, pero ahorra tiempo al leer.

#### 2. Definición

**¿Con qué otros nombres aparece la regla de las dependencias hacia el centro?**

**Respuesta: arquitectura hexagonal, puertos y adaptadores (*Ports-and-Adapters*), cebolla (*Onion*) y Clean.**

Resuelve leer la bibliografía sin creer que son cuatro arquitecturas para elegir. Microsoft los da como nombres de la misma idea: «This architecture has gone by many names over the years. One of the first names was Hexagonal Architecture, followed by Ports-and-Adapters. More recently, it's been cited as the Onion Architecture or Clean Architecture. The latter name, Clean Architecture, is used as the name for this architecture in this e-book». Martin presenta la suya como una síntesis de ideas anteriores, entre ellas «Hexagonal Architecture» y «Onion Architecture» (Martin, 2012). La palabra «puerto» vuelve en la guía con el repositorio, la interfaz que el centro declara para que afuera la implemente ([T-N1.5.2](#t-n1-5-2)). Qué distingue a la hexagonal de la cebolla: **SIN VERIFICAR**, las fuentes de esta guía no lo dicen.

**Qué no es:** la arquitectura en N capas tradicional (interfaz, lógica de negocio y acceso a datos, en ese orden), donde «compile-time dependencies run from the top to the bottom» y la lógica depende de la base (Microsoft Learn, *Common web application architectures*). Ese esquema y sus problemas son de [T-N1.9.1](#t-n1-9-1) y [T-N1.9.2](#t-n1-9-2). Tampoco son cuatro círculos fijos: «No, the circles are schematic. You may find that you need more than just these four» (Martin, 2012).

El artefacto es el vocabulario para leer la bibliografía, y la pregunta siguiente lo usa para pesar la regla: ¿qué se gana y qué se paga con ella? ([T-N1.2.4](#t-n1-2-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Leer un artículo sobre «hexagonal» y reconocer el esqueleto del tramo | Ninguno |
| E2 a E6 · No aplica: los nombres no cambian ninguna decisión del bacheo, de QGIS, del arranque ni de los clientes | — | — |
| E7 | Al buscar fuentes para el ADR, saber que los cuatro nombres llevan a la misma regla | C1: igual con B y con C |

#### 4. Ejemplos concretos

Ejemplos: ninguno. Los cuatro nombres describen la misma regla, y EJ-N1.11 ([T-N1.2.1](#t-n1-2-1)) es un ejemplo de cualquiera de ellos: ningún ejemplo de la guía distingue uno de otro, porque la diferencia entre ellos quedó SIN VERIFICAR.

#### 5. Preguntas guía

- Un artículo dice «puertos y adaptadores». ¿Qué parte del esqueleto del tramo sería un puerto, y cuál un adaptador?
  - *Pista:* el final del primer párrafo de [T-N1.2.3, parte 2](#t-n1-2-3) y la primera respuesta de [T-N1.3.1, parte 2](#t-n1-3-1).
- ¿Qué tendrías que leer para afirmar en qué se diferencian la hexagonal y la cebolla?
  - *Pista:* la guía no lo responde: [T-N1.2.3, parte 4](#t-n1-2-3) dice por qué la diferencia quedó SIN VERIFICAR; se empieza por las fuentes que cita la parte 2.
- ¿Cuándo no aplica? Cuando no hace falta leer bibliografía externa: para construir el caso alcanza con la regla de [T-N1.2.1](#t-n1-2-1).
  - *Pista:* el párrafo de entrada de [T-N1.2.3](#t-n1-2-3), que dice por qué la sección es opcional.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Elegimos hexagonal en vez de Clean» | «Usamos la regla de dependencia; en la bibliografía también se la llama hexagonal o cebolla» |
| «La cebolla es la de cuatro capas» | «Los círculos son esquemáticos: pueden ser más o menos» |

**Antipatrones.** Tratar los nombres como arquitecturas rivales; afirmar una diferencia entre la hexagonal y la cebolla sin fuente.

**Puntos clave.**
- Hexagonal, puertos y adaptadores, cebolla y Clean nombran la misma regla.
- No es la de N capas tradicional.
- Lo que distingue a cada nombre está SIN VERIFICAR.

#### 7. Anexo

No aplica una plantilla: la sección no produce un artefacto con campos.

**Lista de verificación.**
- [ ] Cada nombre que uso tiene su fuente.
- [ ] No afirmo una diferencia entre nombres que mis fuentes no dicen.

**Fuentes.** Microsoft Learn, *Common web application architectures* ([T-N1.2.1](#t-n1-2-1)). Robert C. Martin, *The Clean Architecture* ([T-N1.2.1](#t-n1-2-1)). Plan de Trabajo de la PPS, alcance del compromiso.

<a id="t-n1-2-4"></a>
### T-N1.2.4 Qué se gana y qué se paga

Marca PPS: esencial · Escenarios: E1, E2, E7 · Ejemplos: EJ-N1.11 (ver [T-N1.2.1](#t-n1-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A pesar la regla de dependencia: qué da, qué cuesta y qué no controla el compilador.

**Qué se necesita.** [T-N1.2.1](#t-n1-2-1).

La regla no es gratis. Da reglas que se prueban sin base y errores de diseño que aparecen al compilar; cuesta más proyectos, más clases que se parecen y más conceptos antes de ser productivo. Además, el build no frena toda flecha prohibida: sólo la que cierra un círculo. Esta sección arma ese balance con el esqueleto del tramo y muestra, con una corrida, la flecha prohibida que compila igual.

#### 2. Definición

**Pregunta: la de [T-N1.2.1](#t-n1-2-1)** (¿hacia dónde puede apuntar la referencia entre dos proyectos sin que el negocio dependa de la base?). Esta sección no abre una pregunta nueva: pesa la respuesta.

**Respuesta: «se gana poder cambiar y probar cada parte por separado; se paga con más proyectos y más traducciones entre objetos» (`ARQ` §2.6).**

Resuelve decidir si la regla conviene en un problema dado, en vez de aplicarla por costumbre. **Qué no es:** una mejora sin costo. «Si el problema no tiene reglas que proteger ni partes que vayan a cambiar, el costo supera al beneficio» (`ARQ`). Tampoco es una garantía del build: una flecha prohibida escrita en el `.csproj` la frena el build, en el restore, sólo cuando cierra un círculo.

El balance, con el caso:

| Se gana (`ARQ` §2.6) | En el caso | Se paga (`ARQ` §2.6) | En el caso |
| --- | --- | --- | --- |
| Reglas del negocio que se prueban sin base ni HTTP | La regla del código del tramo se prueba sin PostgreSQL ([T-N1.5.3](#t-n1-5-3)). Microsoft: «Because the Application Core doesn't depend on Infrastructure, it's very easy to write automated unit tests for this layer» | Varios proyectos donde antes había uno | EJ-N1.11: seis proyectos y cuatro de pruebas para un esqueleto sin lógica (`SALIDA.md`, paso 1) |
| Cambiar el almacenamiento sin tocar el dominio | `Domain` no cambia cuando N2 suma EF Core y PostgreSQL | Objetos que se parecen y se copian entre capas | El tramo del dominio, su fila en la base y el DTO de la API ([T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)) |
| Errores de diseño que detecta el compilador | `CS0234`, del compilador, y `MSB4006`, del build en el restore, en EJ-N1.11 ([T-N1.2.1](#t-n1-2-1)) | Más conceptos antes de ser productivo | Capa, referencia, transitividad, inversión, contenedor: esta unidad y las dos siguientes |

**Lo que el compilador no ve.** Una flecha prohibida que no cierra un círculo compila. En el caso, `Contracts` no referencia nada; si `Domain` lo referencia, no hay círculo y el build pasa, aunque el centro quede atado al contrato de la API. Para eso el esqueleto trae pruebas de arquitectura, que leen en lo compilado qué ensamblados nombra una capa y vigilan las flechas en cada corrida ([T-N1.6.1](#t-n1-6-1)). No hay una por proyecto: tienen la suya `Domain`, `Application`, `Infrastructure` y `Contracts` (la de `Contracts` vive en el proyecto de pruebas de la `WebAPI`); la `WebAPI` y el `Panel` no tienen prueba de referencias, y que el panel sólo nombre `Contracts` lo muestra `dotnet list` (`SALIDA.md`, paso 2). Estas pruebas tienen su propio límite: miran el metadato del ensamblado, la lista de ensamblados que el código compilado usa, y una referencia en el `.csproj` que ningún tipo usa no aparece ahí (`SALIDA.md`, «Lo que sirve a quien escribe»). La transitividad también tiene su precio: la `WebAPI` alcanza `Domain` sin pedirlo. La guía de arquitectura nombra la propiedad de MSBuild que la desactiva, `DisableTransitiveProjectReferences`, y advierte que «no se ejercitó en el laboratorio» (`ARQ`): en esta guía queda SIN VERIFICAR.

El artefacto de esta sección, el balance de la regla para el caso, es el que va al ADR de la estructura ([T-N1.7.2](#t-n1-7-2)), y la escalera de opciones dice cuándo conviene subir un escalón ([T-N1.7.1](#t-n1-7-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo tiene reglas que proteger y dos consumidores (la API y el panel): la regla paga | C3: en el compromiso, con las reglas del diccionario |
| E2 | El bacheo suma reglas sin sumar proyectos: el costo ya está pagado | Ninguno |
| E3 | No aplica: lo que cambia QGIS en la base no lo protege la regla ([T-N1.4.3](#t-n1-4-3)) | — |
| E4 | La prueba de arquitectura corre en otra computadora igual que en la propia | Con el SDK de `global.json` |
| E5, E6 · No aplica: fuera del compromiso, y no cambian el balance del esqueleto | — | — |
| E7 | El balance entra en el ADR antes de escribir código | C1, abajo |

En C1, con el método tradicional (B), el balance se escribe en el ADR. Con SDD (C), la regla y su prueba van a la constitución como restricción, y el costo se declara una vez para todas las especificaciones.

#### 4. Ejemplos concretos

**EJ-N1.11 (ver [T-N1.2.1](#t-n1-2-1)).** De él se usan dos pasos: el 7, la flecha prohibida que compila, y el 4, la transitividad.

**Paso 7: lo que el compilador no ve** (`SALIDA.md`, paso 7). Se agrega la referencia `Domain → Contracts` y este archivo:

```bash
dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
```

```csharp
// src/EJ-N1.11.Tramos.Domain/Atajo.cs
namespace Tramos.Domain;

// Falla provocada: el dominio usa un tipo de Contracts. No hay ciclo: Contracts no referencia nada.
public static class Atajo
{
    public static readonly Type Destino = typeof(Tramos.Contracts.Capa);
}
```

`dotnet build EJ-N1.11-Esqueleto.slnx` da `Build succeeded.` con 0 errores. La prueba de `Domain` lo ve: `dotnet test tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj --no-build` sale con 1:

```text
  Failed El_dominio_solo_usa_la_biblioteca_base_de_NET [21 ms]
  Error Message:
     Assert.That(referencias.Where(nombre => !nombre.StartsWith("System")), Is.Empty)
  Expected: <empty>
  But was:  < "Tramos.Contracts" >
```

La prueba, que se escribe a mano:

```csharp
// tests/EJ-N1.11.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs
namespace Tramos.Domain.Tests;

/// <summary>
/// La regla de dependencia, comprobada sobre lo compilado. El compilador sólo frena una referencia prohibida
/// cuando forma un ciclo; esta prueba frena también las demás. Mira los ensamblados que Domain nombra en su
/// metadato: el compilador sólo nombra los que el código usa de verdad.
/// </summary>
public class ReferenciasDelDominioTests
{
    [Test]
    public void El_dominio_solo_usa_la_biblioteca_base_de_NET()
    {
        var referencias = typeof(Tramos.Domain.Capa).Assembly.GetReferencedAssemblies()
            .Select(r => r.Name!);

        // Ni otra capa (Tramos.*) ni un paquete (EF Core, ASP.NET Core): sólo System.*.
        Assert.That(referencias.Where(nombre => !nombre.StartsWith("System")), Is.Empty);
    }
}
```

Y su proyecto, con los paquetes sin versión: las versiones salen del `Directory.Packages.props` de la raíz del repositorio de guías (NUnit 4.3.2, NUnit3TestAdapter 5.0.0 y Microsoft.NET.Test.Sdk 17.14.0).

```xml
<!-- tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Domain.Tests</RootNamespace>
    <AssemblyName>Tramos.Domain.Tests</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <!-- Las versiones salen del Directory.Packages.props de la raíz del repo. -->
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="NUnit" />
    <PackageReference Include="NUnit3TestAdapter" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\EJ-N1.11.Tramos.Domain\EJ-N1.11.Tramos.Domain.csproj" />
  </ItemGroup>

</Project>
```

`GetReferencedAssemblies()` devuelve los ensamblados que el código compilado de `Domain` usa; la prueba acepta sólo los de la biblioteca base de .NET, cuyos nombres empiezan con `System`, así que frena otra capa y también un paquete. Las otras pruebas de referencias son más laxas: las de `Application` e `Infrastructure` miran sólo los nombres que empiezan con `Tramos.` y los comparan con su lista permitida (`ReferenciasDeApplicationTests.cs` y `ReferenciasDeInfrastructureTests.cs`), y la de `Contracts`, `Contracts_no_depende_de_ninguna_capa`, está en `tests/EJ-N1.11.Tramos.WebAPI.Tests/SuperficieTests.cs`. Esas tres frenan otra capa, pero no un paquete. Cómo se arma la lista permitida para toda la solución es de [T-N1.6.1](#t-n1-6-1). Al quitar la referencia y borrar `Atajo.cs`, las cinco pruebas de la solución vuelven a verde (`SALIDA.md`, paso 8).

**Paso 4: la transitividad** (`SALIDA.md`, paso 4). Después del build del paso 1, se levanta la `WebAPI` en segundo plano y se le pide `/capas`:

```bash
dotnet run --project src/EJ-N1.11.Tramos.WebAPI --no-build --urls http://127.0.0.1:5080 > /tmp/api.log 2>&1 &
curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5080/capas
kill %1
```

`curl` responde `["Domain","Application","Infrastructure","Contracts"]` y `HTTP 200`: la `WebAPI` nombra `Tramos.Domain.Capa` sin referenciar `Domain`. Su `Program.cs`, escrito a mano:

```csharp
// src/EJ-N1.11.Tramos.WebAPI/Program.cs
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Las capas que la WebAPI alcanza por sus referencias. Domain no está referenciado
// directamente: llega a través de Application, porque las referencias son transitivas.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

app.Run();
```

`MapGet` publica una ruta HTTP que responde lo que devuelve la función; las dos mitades de `Program.cs` son de [T-N1.10.2](#t-n1-10-2).

#### 5. Preguntas guía

- ¿Qué flecha prohibida de tu solución compila igual, y qué la detecta?
  - *Pista:* «Lo que el compilador no ve», en [T-N1.2.4, parte 2](#t-n1-2-4), y el paso 7 de la parte 4.
- En el balance de tu solución, ¿qué fila de «se paga» pesa más hoy, y qué señal haría que valga la pena?
  - *Pista:* la tabla del balance de [T-N1.2.4, parte 2](#t-n1-2-4); la señal, en la escalera de [T-N1.7.1](#t-n1-7-1).
- Una referencia en el `.csproj` que ningún tipo usa, ¿la ve la prueba de arquitectura? ¿Qué harías para que la vea?
  - *Pista:* el final de «Lo que el compilador no ve», en [T-N1.2.4, parte 2](#t-n1-2-4), y el paso 9 de [T-N1.6.2, parte 4](#t-n1-6-2).
- ¿Cuándo no aplica? Cuando el problema no tiene reglas que proteger ni partes que vayan a cambiar: «el costo supera al beneficio» (`ARQ`). La señal para adoptarla la da la escalera de [T-N1.7.1](#t-n1-7-1).
  - *Pista:* el «Qué no es» de [T-N1.2.4, parte 2](#t-n1-2-4).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Compila, así que respeta la regla» | «Compila y las pruebas de arquitectura pasan; el build sólo frena los círculos» |
| «Clean siempre conviene» | «Conviene porque el caso tiene reglas del diccionario y dos consumidores; el costo es de seis proyectos más sus pruebas» |
| «La prueba de arquitectura lo ve todo» | «Ve lo que el código compilado usa; una referencia sin uso no aparece» |

**Antipatrones.** Adoptar la regla sin nombrar su costo; confiar sólo en el compilador; desactivar la transitividad sin haberlo probado.

**Puntos clave.**
- Se gana probar y cambiar cada parte por separado; se paga con proyectos, copias y conceptos.
- El build frena, en el restore, la flecha prohibida que cierra un círculo; las demás las ven las pruebas de arquitectura, en los proyectos que tienen la suya.
- La prueba de arquitectura ve lo que el código usa, no lo que el `.csproj` declara.

#### 7. Anexo

Plantilla comentada del balance de la regla, que va al ADR de la estructura ([T-N1.7.2](#t-n1-7-2)):

| Se gana | Evidencia | Se paga | Evidencia |
| --- | --- | --- | --- |
| <qué regla se prueba sin base> | <la prueba que lo muestra> | <cuántos proyectos más> | <la solución> |
| … | … | … | … |

**Qué no ve el compilador:** <la flecha prohibida que compila, y la prueba que la detecta>.

| Campo | Pregunta que lo completa |
| --- | --- |
| Se gana | ¿Qué regla del caso cambia o se prueba sin tocar la base, la API ni la pantalla? |
| Se paga | ¿Cuántos proyectos, clases parecidas y conceptos nuevos cuesta? |
| Evidencia | ¿Qué corrida o qué archivo lo muestra, y no sólo lo afirma? |
| Qué no ve el compilador | ¿Qué flecha prohibida no cierra un círculo en mi solución, y qué prueba la frena? |

**Lista de verificación.**
- [ ] Cada fila del balance tiene evidencia.
- [ ] El balance dice qué flecha prohibida compila igual.
- [ ] Cada proyecto que tiene que quedar limpio tiene una prueba que lee sus referencias, en verde, y el balance nombra los que no la tienen.
- [ ] Se sabe qué prueba frena también los paquetes y cuál sólo las otras capas.
- [ ] El ADR dice cuándo dejaría de convenir la regla.

**Fuentes.** `ARQ` (§2.6, L469-L479; §8.2, L2407). Microsoft Learn, *Common web application architectures* ([T-N1.2.1](#t-n1-2-1)). `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md`, revisión `aa7a889`. `Directory.Packages.props` de la raíz del repositorio de guías, revisión `aa7a889`.

<a id="u-n1-3"></a>
## U-N1.3 Inversión e inyección

Marca PPS: esencial

**Qué es.** En [U-N1.2](#u-n1-2) quedó una regla: ninguna flecha sale del centro. Pero el alta de un tramo tiene que terminar guardada, y guardar es cosa de afuera. Esta unidad responde cómo guarda el dominio un tramo sin nombrar la base, quién decide qué objeto concreto hace ese trabajo y cuánto vive cada objeto que entrega el contenedor. Termina en el error más común del registro: un objeto que vive toda la aplicación y se queda con otro que tendría que vivir un solo pedido. El cómo de .NET (registrar, resolver, las dos mitades de `Program.cs`) ya lo dio [U-N1.10](#u-n1-10). Acá queda el porqué. El diagnóstico al arrancar es de [T-N1.10.7](#t-n1-10-7), en el cierre de U-N1.10.

**Para quién.** El practicante (perfiles A, B y C) que arma el alta del tramo (E1) sobre el esqueleto del caso. Sirve igual con el método tradicional o con SDD (C1). Con el panel, que pasa por la API (C2), hay un solo lugar donde se juntan las capas, y esta unidad dice cuál. E1 a E7 son los escenarios del caso; C1 a C5, sus contextos; N1, el primer núcleo de esta guía, e I1, un incremento: los define el [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos), [núcleos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura), [incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)); en C1, el método es el tradicional o SDD ([líneas](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)).

**Qué deja.** Tres cosas. Declarar una interfaz en el centro y su implementación afuera. Señalar en `Program.cs` el único lugar que las une. Elegir el ciclo de vida de cada registro y justificarlo. Se comprueba con la evaluación de la unidad: dado un registro con el ciclo de vida equivocado, el lector lo corrige y explica el síntoma. Es lo que pide el Plan de Trabajo para la estructura: «reglas de negocio escritas una vez en el centro, probadas sin base ni pantalla, compartidas por panel y API».

**Qué hay que saber antes.**
- [U-N1.2](#u-n1-2) (guía 1, «Regla de dependencia y Clean»): las referencias apuntan hacia adentro.
- [T-N1.10.3](#t-n1-10-3) y [T-N1.10.5](#t-n1-10-5) (guía 1, capítulo 4): registrar y resolver un servicio en el contenedor.
- El tramo (`Tramo`, `CodigoDeTramo`) y el caso de uso del alta (`AltaDeTramoHandler`) se dan hechos en el ejemplo base. Se aprenden después, en [U-N1.4](#u-n1-4) y [U-N1.5](#u-n1-5). Este capítulo los lee sólo por lo que piden en su constructor.
- La interfaz de C# (un tipo que declara métodos sin implementarlos) es de [U-N1.0](#u-n1-0) y [T-N1.1.3](#t-n1-1-3).

**Ejemplo base.** Los tres temas usan el mismo ejemplo, EJ-N1.14, y cada uno mira una parte distinta.

**EJ-N1.14 (AC, con `SALIDA.md`).**
- **Qué demuestra.** Los tres ciclos de vida del contenedor de .NET, elegidos y justificados en el registro de cada capa, y la dependencia cautiva. Un caso de uso registrado como Singleton se queda con la unidad de trabajo que recibió la primera vez y la usa en todos los pedidos. Las pruebas miran el registro real de `Program.cs`, y cada ámbito (`CreateScope`) hace de un pedido. No es un paso de la cadena de código de la guía: es una copia de EJ-N1.13 (la solución completa del alta del tramo, [U-N1.5](#u-n1-5)) a la que se suman `AddApplication`, `AddInfrastructure` con adaptadores en memoria, las dos llamadas en `Program.cs` y cuatro pruebas de los ciclos de vida.
- **Precondiciones.** El SDK que fija `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. Hace falta red para el primer restore. No pide base: la «base» es un objeto en memoria, `AlmacenDeTramos`. La base de verdad llega con EF Core, en la parte 2 de la guía.
- **Resultado esperado.** El de la corrida del 2026-12-09: el build da 0 avisos y 0 errores, y pasan las 36 pruebas (8 de Application, 21 de Domain, 1 de Infrastructure y 6 de WebAPI, de las que 4 son de los ciclos de vida).
- **Dónde.** `Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/` del repositorio de guías, con `README.md` y `SALIDA.md`. Revisión `264647b`. Corrida del 2026-12-09 con `mcr.microsoft.com/dotnet/sdk:10.0.403`.
- **Datos.** Los de la historia HC-2 de [`Caso-De-Estudio.md`](../../01-Marco-De-Referencia/Caso-De-Estudio.md) (ruta `RN9999`; tramo `RN99990040`, pavimentado, de 20 a 31,5 km). El segundo tramo, `RN99990050`, no pavimentado, de 31,5 a 40 km, lo suma el ejemplo. Son ILUSTRATIVOS.

Para correrlo sin instalar el SDK, desde la raíz del repositorio de guías (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Adentro del contenedor, o en la carpeta del ejemplo si se tiene el SDK:

```bash
dotnet build EJ-N1.14-Ciclos-De-Vida.slnx
dotnet test EJ-N1.14-Ciclos-De-Vida.slnx --no-build
dotnet test tests/EJ-N1.14.Tramos.WebAPI.Tests --no-build --filter FullyQualifiedName~CiclosDeVida --logger 'console;verbosity=detailed'
```

La tercera orden corre sólo las cuatro pruebas de los ciclos de vida y muestra lo que imprime cada una. Las líneas `Now listening on: http://*:8080` y `Hosting environment` que aparecen en la salida las escribe la API que cada prueba levanta dentro de su propio proceso: no se abre ningún puerto.

**Temas.** [T-N1.3.1 Inversión frente a inyección](#t-n1-3-1) · [T-N1.3.2 Composition root](#t-n1-3-2) · [T-N1.3.3 Ciclos de vida](#t-n1-3-3)

<a id="t-n1-3-1"></a>
### T-N1.3.1 Inversión frente a inyección

Marca PPS: esencial · Escenarios: E1 · Ejemplos: EJ-N1.14 (AC, ejemplo base del capítulo); EJ-N1.2 (E\*, ver [T-N1.10.3](#t-n1-10-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** A darle al dominio una forma de guardar un tramo sin que nombre la base, y a distinguir dos ideas que se nombran juntas y no son lo mismo: dónde se declara lo que el centro necesita, y quién se lo entrega.

**Qué se necesita.** [T-N1.2.1](#t-n1-2-1) (ninguna flecha sale de `Domain`) y [T-N1.10.3](#t-n1-10-3) (registrar un servicio).

La regla de dependencia prohíbe que `Domain` referencie `Infrastructure`, y sin embargo el tramo tiene que terminar en la base. La salida es invertir la flecha. El centro declara, con sus propias palabras, lo que necesita («guardá este tramo»), y el de afuera lo implementa. En ejecución la llamada va hacia afuera, pero en el código la flecha sigue apuntando hacia adentro. Falta todavía alguien que le entregue al centro el objeto concreto. Eso es otra idea, la inyección, y se puede tener la primera sin la segunda. Esta sección separa las dos con el ejemplo base del capítulo y con el paso de EJ-N1.2 que compone todo a mano.

#### 2. Definición

**¿Cómo guarda el dominio un tramo si no puede nombrar la base?**

**Respuesta: con la inversión de dependencias. El centro declara una interfaz con lo que necesita, y la implementación vive afuera.**

Resuelve el choque entre la regla de dependencia y la necesidad de guardar. En palabras de la guía de arquitectura de Lab-Documentos: «Cuando el código de adentro necesita algo de afuera (guardar datos), declara una interfaz adentro y la implementación vive afuera. La flecha del código queda apuntando hacia adentro aunque la llamada vaya hacia afuera» (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`, que cita a Martin, 2012). En el caso, `ITramoRepository` está en `Domain` y `TramoRepositoryEnMemoria` en `Infrastructure`. Una interfaz que el centro declara para hablar con afuera se llama también puerto, y su implementación, adaptador. El repositorio como puerto es tema de [T-N1.5.2](#t-n1-5-2), que comparte esta pregunta.

**Qué no es:**
- No es la inyección. La inversión decide **dónde se declara** la interfaz, y no dice quién crea el objeto ni cómo llega. EJ-N1.2 lo muestra: en `Paso1`, la interfaz ya está adentro y `Program.cs` arma las piezas a mano, con `new`, sin contenedor (`Paso1/Program.cs:L1`).
- No es «poner una interfaz en cualquier lado». Si `ITramoRepository` se declarara en `Infrastructure`, `Domain` tendría que referenciarlo para usarla y se cerraría el ciclo que el build frena con `MSB4006` (`ARQ`; la falla, en [T-N1.2.1](#t-n1-2-1)).

**Si la clase de adentro sólo conoce la interfaz, ¿quién le da el objeto concreto que la cumple, y por dónde se lo da?**

**Respuesta: la inyección de dependencias. Un contenedor crea el objeto concreto y se lo entrega a la clase por su constructor.**

Resuelve que nadie dentro del caso de uso tenga que escribir `new TramoRepositoryEnMemoria(...)`, que es justo lo que la inversión quiere evitar. La guía de arquitectura la define como el «Mecanismo por el cual un **contenedor** entrega a cada clase las implementaciones de las interfaces que pide en su constructor» (`ARQ`). Microsoft la describe en tres piezas: una interfaz que abstrae la implementación, el registro de la dependencia en un contenedor de servicios y la «Injection of the service into the constructor of the class where it's used». Y agrega: «The framework takes on the responsibility of creating an instance of the dependency and disposing of it when it's no longer needed» ([Microsoft Learn, *Dependency injection - .NET*](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview)). El contenedor, el registro y la resolución ya se vieron en [U-N1.10](#u-n1-10).

**Qué no es:**
- No es la inversión: hay inyección por constructor sin contenedor (`Paso1`) y contenedor sin que nada esté invertido.
- No es «salir a buscar» la dependencia. Pedirle el servicio al contenedor desde adentro de la clase es el localizador de servicios, que Microsoft desaconseja: «Avoid using the *service locator pattern*. For example, don't invoke GetService to obtain a service instance when you can use DI instead» ([Microsoft Learn, *Dependency injection guidelines*](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)). Esconde lo que la clase necesita: su constructor ya no lo dice. Resolver es de [T-N1.10.5](#t-n1-10-5).

```mermaid
flowchart LR
  subgraph Adentro
    H["AltaDeTramoHandler<br/>(Application)"]
    I["ITramoRepository<br/>(Domain)"]
  end
  subgraph Afuera
    R["TramoRepositoryEnMemoria<br/>(Infrastructure)"]
  end
  H -->|usa| I
  R -->|implementa| I
  H -. "en ejecución, la llamada" .-> R
```

Las flechas continuas son dependencias del código: las dos apuntan a la interfaz, que está adentro. La punteada es el camino de la llamada cuando el programa corre. Ese camino va hacia afuera, pero no es una referencia. El artefacto que deja esta sección, `ITramoRepository` adentro y su implementación afuera, abre la pregunta siguiente: si hay una interfaz y una o más implementaciones, ¿quién decide cuál recibe cada clase? ([T-N1.3.2](#t-n1-3-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta guarda el tramo por `ITramoRepository` y confirma por `IUnidadDeTrabajo`, sin nombrar la base. La regla del alta se prueba con un repositorio falso ([T-N1.5.3](#t-n1-5-3)) | C4: la superficie es un dato del tramo; la interfaz no cambia por ella |
| E2 | El bacheo se guarda con la misma forma: una interfaz adentro, su implementación afuera | Ninguno. Qué interfaz pide el bacheo lo decide su caso de uso, cuando la cadena llegue a E2 |
| E3, E6 · No aplica | En E3 la geometría se corrige desde QGIS directamente contra la base, sin pasar por el caso de uso. En E6 la revisión en oficina no tiene una decisión de interfaces propia | — |
| E4 | No aplica a la inversión: que el sistema levante desde cero depende del arranque ([T-N1.3.2](#t-n1-3-2)), no de dónde se declara la interfaz | — |
| E5 | Fuera del compromiso: un cliente sin conexión podría guardar en el teléfono con otra implementación del mismo puerto. No se construye (criterio de esta guía) | C2: cliente MAUI |
| E7 | Antes de escribir código, decidir qué necesita el centro de afuera (guardar, consultar rutas, confirmar) y nombrarlo con palabras del caso | C1: igual con B y con C |

En C1 no hay diferencia de contenido. Con B, la interfaz sale de partir la historia en tareas por capa. Con C, la especificación nombra el puerto como restricción. La interfaz es la misma.

#### 4. Ejemplos concretos

**EJ-N1.14 (ejemplo base; ver la apertura).** De él, esta sección usa la inversión: dónde se declara la interfaz del repositorio y quién la implementa. El primero, `src/EJ-N1.14.Tramos.Domain/ITramoRepository.cs`, está en `Domain`, que no referencia ningún proyecto: es la interfaz de tres métodos que se leyó en [T-N1.1.3, parte 4](#t-n1-1-3) (`GetByIdAsync`, `ExistsByCodigoAsync` y `AddAsync`).

El segundo, completo, está en `Infrastructure`, que referencia a `Application`, y por ella a `Domain`:

```csharp
// src/EJ-N1.14.Tramos.Infrastructure/EnMemoria/TramoRepositoryEnMemoria.cs
using Tramos.Domain;

namespace Tramos.Infrastructure.EnMemoria;

/// <summary>
/// El adaptador del puerto ITramoRepository (declarado en Domain). Prepara el alta en la unidad de trabajo del
/// pedido y no confirma: confirma el caso de uso.
/// </summary>
public sealed class TramoRepositoryEnMemoria : ITramoRepository
{
    private readonly AlmacenDeTramos _almacen;
    private readonly UnidadDeTrabajoEnMemoria _unidadDeTrabajo;

    public TramoRepositoryEnMemoria(AlmacenDeTramos almacen, UnidadDeTrabajoEnMemoria unidadDeTrabajo)
    {
        _almacen = almacen;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_almacen.Buscar(id));

    public Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        Task.FromResult(_almacen.ExisteTramo(codigo) || _unidadDeTrabajo.EstaPreparado(codigo));

    public Task AddAsync(Tramo tramo, CancellationToken ct = default)
    {
        _unidadDeTrabajo.Preparar(tramo);
        return Task.CompletedTask;
    }
}
```

`Task<…>` y `async` son de [U-N1.0](#u-n1-0). `sealed` impide que otra clase herede de esta. La unidad de trabajo es el objeto que junta lo que un pedido preparó y lo confirma de una vez. Se presenta en [T-N1.5.2](#t-n1-5-2), y su ciclo de vida es el centro de [T-N1.3.3](#t-n1-3-3).

El caso de uso pide sus tres dependencias en el constructor y no crea ninguna. Las tres son interfaces de adentro: `ITramoRepository` de `Domain`, e `IConsultaDeRutas` e `IUnidadDeTrabajo` de `Application` (`src/EJ-N1.14.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs`, líneas 9 a 20):

```csharp
public class AltaDeTramoHandler
{
    private readonly ITramoRepository _repository;
    private readonly IConsultaDeRutas _rutas;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public AltaDeTramoHandler(ITramoRepository repository, IConsultaDeRutas rutas, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repository = repository;
        _rutas = rutas;
        _unidadDeTrabajo = unidadDeTrabajo;
    }
    // …Handle: ver T-N1.5.1
```

Lo que salió (`SALIDA.md`, pasos 1 y 2): la solución compila con 0 errores, y las 8 pruebas de Application pasan con un repositorio, una consulta y una unidad de trabajo falsos. Ninguna de esas pruebas levanta la base ni `Infrastructure`. Eso es lo que la inversión hace posible ([T-N1.5.3](#t-n1-5-3)).

**EJ-N1.2 (E\*; ver [T-N1.10.3](#t-n1-10-3)).** De él, esta sección usa una sola cosa: el `Paso1` tiene inversión sin contenedor. La interfaz `IAlmacenDeProductos` está «adentro», junto a la regla, y `Program.cs` compone a mano:

```csharp
var alta = new AltaDeProducto(new ArchivoDeTexto());   // composition root: el único que conoce las dos piezas
```

La línea 4 del mismo archivo arma otra `AltaDeProducto` con `new AlmacenEnMemoria()`, «en una prueba: sin disco». El `Paso2` hace lo mismo con un `ServiceCollection`, y ahí sí hay contenedor. La salida de los tres pasos está en [T-N1.10.3](#t-n1-10-3). Dónde: Lab-Documentos (repositorio público), `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Conceptos-DI/Paso1/Program.cs`, líneas 1 y 4, revisión `19fa5b9`; la corrida, en `Ejemplos/01-Clean/EJ-N1.2-Conceptos-DI/SALIDA.md` del repositorio de guías.

#### 5. Preguntas guía

- `Domain` necesita guardar un tramo. ¿Qué escribís en `Domain` y qué escribís en `Infrastructure`? ¿Hacia dónde apunta cada referencia?
  - *Pista:* la primera respuesta de [T-N1.3.1, parte 2](#t-n1-3-1) y los dos archivos de la parte 4.
- Te pasan un caso de uso con `new RepositorioSql(...)` en el medio de `Handle`. ¿Qué regla rompe, y qué cambiarías primero, la interfaz o el registro?
  - *Pista:* la segunda respuesta de [T-N1.3.1, parte 2](#t-n1-3-1) y la regla de [T-N1.2.1, parte 2](#t-n1-2-1).
- En `Paso1` de EJ-N1.2 no hay contenedor. ¿Hay inversión? ¿Hay inyección? ¿Qué cambia en `Paso2`?
  - *Pista:* los dos «Qué no es» de [T-N1.3.1, parte 2](#t-n1-3-1) y EJ-N1.2 en la parte 4.
- ¿Por qué el mismo `AltaDeTramoHandler` funciona con el repositorio en memoria y con uno falso de prueba sin cambiar una línea?
  - *Pista:* las flechas del diagrama de [T-N1.3.1, parte 2](#t-n1-3-1); la prueba con un repositorio falso es de [T-N1.5.3](#t-n1-5-3).
- ¿Cuándo no aplica? Cuando el código de adentro no necesita nada de afuera: una regla que sólo calcula con sus datos (la progresiva de destino mayor que la de origen) no pide interfaz. Tampoco hace falta en un guion o un prototipo con una sola implementación posible y sin reglas que proteger; ahí la interfaz agrega un archivo y no impide nada (`ARQ`, para la regla de dependencia en general).
  - *Pista:* el «¿Cuándo no aplica?» de [T-N1.2.1](#t-n1-2-1), para la regla en general.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `ITramoRepository` declarada en `Infrastructure`, «porque ahí está la base» | `ITramoRepository` en `Domain`; `TramoRepositoryEnMemoria` en `Infrastructure` la implementa |
| «Uso inyección, así que mi código está invertido» | «La interfaz está adentro (inversión) y el contenedor la entrega por constructor (inyección): son dos decisiones» |
| El handler hace `new TramoRepositoryEnMemoria(...)` | El handler pide `ITramoRepository` en su constructor |
| La interfaz copia los nombres de la tabla (`InsertRowAsync`) | La interfaz habla con palabras del caso (`AddAsync(Tramo)`, `ExistsByCodigoAsync`) |

**Antipatrones.**
- Declarar la interfaz junto a su implementación.
- Pedir el servicio al contenedor desde adentro de la clase (`GetService` en el medio de un método).
- Una interfaz por clase «por las dudas», sin que el centro la necesite.
- Creer que el contenedor es lo que invierte la dependencia.

**Puntos clave.**
- La inversión decide dónde se declara la interfaz: adentro, con palabras del caso.
- La inyección decide cómo llega el objeto concreto: por el constructor, desde afuera.
- La flecha del código apunta hacia adentro aunque la llamada vaya hacia afuera.
- Se puede invertir sin contenedor (`Paso1`); el contenedor sólo automatiza la composición.

#### 7. Anexo

Plantilla comentada del par interfaz e implementación, el artefacto de esta sección:

```csharp
// En el proyecto de adentro (Domain o Application): ¿quién necesita esto?
namespace Tramos.Domain;

// ¿Qué necesita el centro de afuera, dicho con palabras del caso y sin nombrar la base?
public interface ITramoRepository
{
    // ¿Qué tipos aparecen en la firma? Todos tienen que ser de adentro (Tramo, CodigoDeTramo).
    Task AddAsync(Tramo tramo, CancellationToken ct = default);
}

// En el proyecto de afuera (Infrastructure): ¿quién sabe cómo hacerlo de verdad?
public sealed class TramoRepositoryEnMemoria : ITramoRepository { /* … */ }
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Proyecto de la interfaz | ¿Qué proyecto la usa? La interfaz va en ése o más adentro, nunca afuera |
| Nombre y métodos | ¿Qué diría alguien del caso que hace falta («guardar un tramo», «saber si existe la ruta»)? |
| Tipos de la firma | ¿Algún tipo es de EF Core, de SQL o de HTTP? Si sí, la interfaz no está invertida |
| Proyecto de la implementación | ¿Qué proyecto conoce la tecnología? Ése la implementa |
| Constructor de quien la usa | ¿Pide la interfaz, o crea la implementación con `new`? |

**Lista de verificación.**
- [ ] La interfaz está en el proyecto que la usa, o más adentro.
- [ ] Su firma sólo nombra tipos de adentro.
- [ ] La implementación está en `Infrastructure`, y `Domain` sigue sin referencias (`dotnet list … reference`).
- [ ] Quien la usa la recibe en el constructor y no hace `new` de la implementación.
- [ ] Una prueba con una implementación falsa pasa sin levantar la base.

**Fuentes.**
- `ARQ`, `Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md` del repositorio público Lab-Documentos, revisión `19fa5b9` (L256, L257, L434, L531).
- Lab-Documentos, `…/Conceptos-DI/Paso1/Program.cs`, revisión `19fa5b9`.
- `Ejemplos/01-Clean/EJ-N1.2-Conceptos-DI/SALIDA.md` (2026-12-09).
- Microsoft Learn, *Dependency injection - .NET*, https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview (actualizada el 2026-04-23; consultada el 2026-12-09).
- Microsoft Learn, *Dependency injection guidelines*, https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines (actualizada el 2026-12-08; consultada el 2026-12-09).
- Robert C. Martin, *The Clean Architecture*, https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html, vía `ARQ` (referencia de L2900).
- `Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/SALIDA.md`, pasos 1 y 2 (2026-12-09).

<a id="t-n1-3-2"></a>
### T-N1.3.2 Composition root

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N1.14 (AC, ejemplo base del capítulo); EJ-N1.3 (E, ver [T-N1.10.1](#t-n1-10-1)); EJ-N1.7 (E\*, ver [T-N1.10.4](#t-n1-10-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A señalar el único lugar de la aplicación que conoce todas las piezas y decide qué implementación recibe cada interfaz. También a explicar por qué la `WebAPI` referencia a `Infrastructure` sin romper la regla de dependencia.

**Qué se necesita.** [T-N1.3.1](#t-n1-3-1) y [T-N1.10.2](#t-n1-10-2) (las dos mitades de `Program.cs`).

Con la inversión, `Domain` y `Application` sólo conocen interfaces. Alguien tiene que decir «cuando pidan `ITramoRepository`, entregá `TramoRepositoryEnMemoria`», y ese alguien no puede estar adentro, porque nombraría algo de afuera. La respuesta es un solo lugar, cerca del arranque, que conoce a todos: el composition root. En el caso es el `Program.cs` de la `WebAPI`. Esta sección dice por qué ahí, qué no habilita y qué pasa cuando la aplicación tiene dos puntos de entrada. El cómo escribe .NET esos registros es de [U-N1.10](#u-n1-10). Acá queda el porqué.

#### 2. Definición

**¿Quién decide qué implementación recibe cada interfaz?**

**Respuesta: el composition root, un único lugar cerca del punto de entrada que conoce todas las piezas y las une. En el caso, el `Program.cs` de la `WebAPI`.**

Resuelve dónde vive el único código que tiene permiso para nombrar a la vez el centro y el borde. El término es de Mark Seemann, que lo define como «a (preferably) unique location in an application where modules are composed together» y lo ubica lo más cerca posible del punto de entrada. La guía de arquitectura lo resume así: «El único lugar del programa que conoce todas las piezas y registra en el contenedor qué implementación corresponde a cada interfaz» (`ARQ`, que cita a Seemann, 2011). Es «único» por aplicación, es decir, por proceso que arranca, no por solución.

**Qué no es:**
- No es el contenedor. El contenedor cumple lo que se le registra; decide quien escribe el registro, en un solo lugar.
- No es un permiso para que el panel o un controlador llamen a `Infrastructure`. La `WebAPI` la referencia sólo para registrar. «la conoce solo para registrar en el contenedor qué implementación usar; no la llama» (`ARQ`). Y en la tabla de referencias permitidas: «En todos los casos: ningún cliente referencia `Infrastructure`» (`ARQ`).
- No es cualquier clase con un `new`. Si el cableado se reparte (un `new` en un controlador, otro en un servicio), ningún lugar sabe cómo se arma la aplicación, y cambiar una implementación obliga a buscarla en todo el código.
- No es el cómo de .NET. `WebApplication.CreateBuilder`, `builder.Services` y el orden de `Program.cs` son de [T-N1.10.1](#t-n1-10-1) y [T-N1.10.2](#t-n1-10-2).

```mermaid
flowchart TB
  P["WebAPI · Program.cs<br/>(composition root)"]
  P -->|"AddApplication()"| A["Application<br/>DependencyInjection.cs"]
  P -->|"AddInfrastructure()"| I["Infrastructure<br/>DependencyInjection.cs"]
  I -->|implementa| D["Domain · ITramoRepository<br/>Application · IUnidadDeTrabajo, IConsultaDeRutas"]
  PA["Panel"] -->|referencia| C["Contracts"]
```

`Program.cs` llama a un método por capa, y cada capa dice qué aporta y cuánto vive cada cosa ([T-N1.3.3](#t-n1-3-3)). El panel no aparece del lado de `Infrastructure`: en la variante del caso, el panel pasa por la API y referencia sólo `Contracts` ([T-N1.6.3](#t-n1-6-3)). El artefacto de esta sección es `Program.cs` con los registros, y cada registro lleva un ciclo de vida. Eso abre la pregunta siguiente: ¿cuánto dura lo que entrega el contenedor? ([T-N1.3.3](#t-n1-3-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo se arma en un solo lugar: `Program.cs` llama a `AddApplication` y `AddInfrastructure`. Cambiar el repositorio en memoria por uno con EF Core toca `Infrastructure` y nada de `Domain` ni de `Application` | C2: con el panel por la API hay un solo composition root, el de la `WebAPI` |
| E2 | El bacheo suma sus registros en los mismos `Add…` de cada capa; `Program.cs` no cambia | Ninguno |
| E3, E6 · No aplica | QGIS escribe en la base sin pasar por la aplicación; la revisión en oficina no arma piezas propias | — |
| E4 | Que el sistema levante desde cero empieza en el composition root: si falta un registro, la aplicación no arranca o falla en el primer pedido. El caso del servicio sin registrar es de EJ-N1.22 ([T-N1.10.7](#t-n1-10-7)) | C3: en I1, el esqueleto ya arranca con sus registros |
| E5 | Fuera del compromiso: una app MAUI sería otra aplicación, con su propio composition root | C2: cliente MAUI |
| E7 | Decidir, antes del código, cuántos puntos de entrada tendrá el sistema; cada uno es un composition root | C1: igual con B y con C |

En C1 no hay diferencia de contenido. Con C, la constitución puede fijar qué registra cada capa, y se verifica igual, leyendo `Program.cs`.

#### 4. Ejemplos concretos

**EJ-N1.14 (ejemplo base; ver la apertura).** De él, esta sección usa el composition root, `Program.cs` de la `WebAPI` (`src/EJ-N1.14.Tramos.WebAPI/Program.cs`), completo:

```csharp
using Tramos.Application;
using Tramos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// El composition root: el único lugar que junta las capas. Cada capa dice lo suyo y Program.cs sólo las llama.
// La WebAPI nombra Infrastructure sólo acá; ningún otro cliente (el panel) la referencia.
builder.Services.AddApplication();      // los casos de uso, con su ciclo de vida
builder.Services.AddInfrastructure();   // qué implementación recibe cada puerto, con su ciclo de vida

var app = builder.Build();

// Las capas que la WebAPI alcanza por sus referencias. Domain no está referenciado
// directamente: llega a través de Application, porque las referencias son transitivas.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

app.Run();
```

Las líneas 8 y 9 del archivo son el cableado (los números son los del archivo, y coinciden con los del bloque). `AddApplication` y `AddInfrastructure` son métodos de extensión: métodos estáticos que se escriben con `this` antes del primer parámetro y se llaman como si fueran de `builder.Services`. Se escriben en [T-N1.0.2](#t-n1-0-2), y por qué cada capa tiene el suyo es de [T-N1.10.4](#t-n1-10-4). La línea 19 del archivo nombra `Infrastructure` sólo para la demostración de `/capas` de [T-N1.2.1](#t-n1-2-1).

Leído en el código (no es una corrida):
- En la `WebAPI`, la palabra `Infrastructure` aparece sólo en `Program.cs` (líneas 2, 7, 9 y 19 del archivo) y en la referencia de su `.csproj`.
- El `.csproj` del panel tiene una sola referencia, a `Contracts`.
- Lo que sí salió de la corrida: con esos registros, la API arranca en cada prueba y las 6 pruebas de `WebAPI` pasan (`SALIDA.md`, paso 2).

**EJ-N1.3 (E; ver [T-N1.10.1](#t-n1-10-1)).** El mismo papel en el laboratorio de la guía de arquitectura, con un comentario que lo nombra. De él, esta sección usa sólo las líneas 14 a 18:

```csharp
// Composition root: cambió la implementación del repositorio; Domain y Application no se tocaron.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("MyProject") ?? "Data Source=myproject.db");
builder.Services.AddScoped<CrearProductoHandler>();
builder.Services.AddScoped<ObtenerProductosHandler>();
builder.Services.AddScoped<ObtenerProductoPorIdHandler>();
```

Acá los handlers se registran sueltos en `Program.cs`. En EJ-N1.14 los registra `AddApplication`. El composition root es el mismo; cambia cuánto detalle ve. La guía de arquitectura dice cómo comprobarlo: un paso del laboratorio busca la palabra `Infrastructure` en el código de la `WebAPI`, y «aparece solo en `Program.cs`» (`ARQ`). Dónde: Lab-Documentos (repositorio público), `…/Dot-NET-Arquitectura-Lab/MyProject/src/Backend/MyProject.WebAPI/Program.cs`, líneas 14 a 18, revisión `19fa5b9`.

**EJ-N1.7 (E\*; ver [T-N1.10.4](#t-n1-10-4)).** La otra respuesta a «¿dónde vive el registro si hay dos puntos de entrada?». En Lab-E2E.WebBlazor, `AddApplication` dice de sí mismo: «Registra los casos de uso. Lo invoca cada punto de composición: la web y la API» (`src/MovilidadUrbana.Web/Application/DependencyInjection.cs`, línea 7, revisión `59399ba`). Son dos aplicaciones, cada una con su composition root, que comparten el mismo `Add…`. En el caso de estudio hay uno solo, porque el panel pasa por la API. El código no tiene salida registrada (E\*). Esta sección lo usa por lo que dice, no por lo que imprime.

#### 5. Preguntas guía

- Abrís una solución que no conocés. ¿Cómo encontrás el composition root, y qué buscás para saber qué implementación recibe `ITramoRepository`?
  - *Pista:* la respuesta de [T-N1.3.2, parte 2](#t-n1-3-2) y la búsqueda de la palabra `Infrastructure` en EJ-N1.3, parte 4.
- La `WebAPI` referencia a `Infrastructure`. ¿Rompe la regla de dependencia? ¿Qué uso de esa referencia sí la rompería?
  - *Pista:* el segundo «Qué no es» de [T-N1.3.2, parte 2](#t-n1-3-2).
- Querés cambiar el repositorio en memoria por uno con EF Core. ¿Qué archivos tocás, y cuáles no deberían cambiar?
  - *Pista:* la fila E1 de [T-N1.3.2, parte 3](#t-n1-3-2) y el comentario de EJ-N1.3 en la parte 4.
- ¿Dónde vive el registro si hay dos puntos de entrada, el panel y la API? ¿Y en la variante del caso, donde el panel pasa por la API?
  - *Pista:* el párrafo bajo el diagrama de [T-N1.3.2, parte 2](#t-n1-3-2) y EJ-N1.7 en la parte 4.
- ¿Cuándo no aplica? En un programa sin contenedor y con dos o tres piezas, el composition root existe igual, pero es una línea con `new` (`Paso1/Program.cs:L1` de EJ-N1.2), y separarlo por capa no aporta. Tampoco se agrega un segundo composition root para «ordenar» una sola aplicación: uno por proceso que arranca.
  - *Pista:* la definición de Seemann en [T-N1.3.2, parte 2](#t-n1-3-2) y `Paso1` de EJ-N1.2 en [T-N1.3.1, parte 4](#t-n1-3-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un controlador hace `new TramoRepositoryEnMemoria(...)` | El controlador pide la interfaz; sólo `Program.cs` la une a su implementación |
| El panel referencia `Infrastructure` «para registrar lo mismo que la API» | El panel referencia `Contracts` y pasa por la API; o, con dos aplicaciones, cada una llama al mismo `Add…` (EJ-N1.7) |
| «La `WebAPI` referencia `Infrastructure`: la regla está rota» | «La referencia existe sólo para el arranque; ningún controlador usa un tipo de `Infrastructure`» |
| `Program.cs` con cuarenta `AddScoped` de todas las capas mezclados | Una llamada por capa, y cada capa dice lo suyo |

**Antipatrones.** Repartir el cableado por el código; usar la referencia del arranque para llamar a `Infrastructure` desde un controlador; un cliente que referencia `Infrastructure`; un «composition root» que no está cerca del arranque y se ejecuta tarde, cuando ya hubo pedidos.

**Puntos clave.**
- Un solo lugar por aplicación decide qué implementación recibe cada interfaz, y está junto al arranque.
- En el caso es el `Program.cs` de la `WebAPI`; el panel no compone porque pasa por la API.
- La referencia `WebAPI → Infrastructure` es para registrar, no para llamar.
- Cada capa aporta su `Add…`; `Program.cs` sólo los llama ([T-N1.10.4](#t-n1-10-4)).

#### 7. Anexo

Plantilla comentada del composition root, el artefacto de esta sección:

```csharp
// ¿Qué proyecto arranca esta aplicación? Este archivo va en ése, y sólo en ése.
var builder = WebApplication.CreateBuilder(args);

// ¿Qué aporta cada capa? Una llamada por capa, en la primera mitad de Program.cs (T-N1.10.2).
builder.Services.AddApplication();      // ¿cuánto vive cada caso de uso? (T-N1.3.3)
builder.Services.AddInfrastructure();   // ¿qué implementación recibe cada interfaz, y cuánto vive?

var app = builder.Build();
// … segunda mitad: el pipeline (T-N1.10.2)
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Proyecto | ¿Qué proceso arranca? Si hay dos (web y API), ¿cada uno tiene el suyo? |
| Llamadas `Add…` | ¿Qué capas aportan servicios? ¿Falta alguna cuya interfaz se pide en un constructor? |
| Referencias del proyecto | ¿Las referencias a `Infrastructure` se usan sólo en este archivo? |
| Lo que no va | ¿Hay algún `new` de una implementación fuera de este archivo o de un `Add…`? |

**Lista de verificación.**
- [ ] Hay un solo composition root por aplicación, en el proyecto que arranca.
- [ ] Fuera de `Program.cs`, ningún archivo de la `WebAPI` nombra `Infrastructure`.
- [ ] Ningún cliente (el panel) referencia `Infrastructure`.
- [ ] Cada capa expone su `Add…` y `Program.cs` sólo los llama.
- [ ] Cambiar una implementación toca `Infrastructure` (y su `Add…`), no `Domain` ni `Application`.

**Fuentes.**
- `ARQ` (L258, L437 a L441, L2424).
- Mark Seemann, *Composition Root*, https://blog.ploeh.dk/2011/07/28/CompositionRoot/, vía `ARQ` (referencia de L2938).
- Lab-Documentos, `…/MyProject/src/Backend/MyProject.WebAPI/Program.cs`, revisión `19fa5b9`.
- Lab-E2E.WebBlazor (repositorio público), `src/MovilidadUrbana.Web/Application/DependencyInjection.cs`, revisión `59399ba`.
- `Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/` (`Program.cs` y `SALIDA.md`, paso 2; 2026-12-09).

<a id="t-n1-3-3"></a>
### T-N1.3.3 Ciclos de vida

Marca PPS: esencial · Escenarios: E1, E2, E4 · Ejemplos: EJ-N1.14 (AC, ejemplo base del capítulo; con la falla provocada)

#### 1. Resumen ejecutivo

**Qué se aprende.** A elegir cuánto vive cada objeto que entrega el contenedor (uno para toda la aplicación, uno por pedido o uno cada vez), a justificarlo, y a reconocer y corregir la dependencia cautiva: un objeto que vive mucho y se queda con otro que tendría que vivir poco.

**Qué se necesita.** [T-N1.3.2](#t-n1-3-2), [T-N1.10.3](#t-n1-10-3) y [T-N1.10.5](#t-n1-10-5), y el ejemplo base corriendo.

Cada registro del composition root dice dos cosas: qué implementación recibe una interfaz y cuánto vive. Lo segundo no es un detalle. Un pedido de alta prepara un tramo en su unidad de trabajo, y esa unidad tiene que ser de ese pedido y de ningún otro. Si el caso de uso que la recibe vive toda la aplicación, se queda con la primera que le dieron y la usa para todos. En el ejemplo base eso no rompe nada a la vista: las dos altas se guardan, y el error sólo aparece cuando se mira quién confirmó cada una. Esta sección muestra los tres ciclos de vida en el registro del caso, la falla provocada y su corrección. Cómo se detecta al arrancar es de [T-N1.10.7](#t-n1-10-7).

#### 2. Definición

El ámbito (*scope*) se definió en [T-N1.10.5](#t-n1-10-5): en una API, uno por pedido HTTP; en una prueba se abre a mano con `CreateScope()`. Descartar (*dispose*) un objeto es avisarle que no se va a usar más, para que libere lo que tiene; en .NET, llamar a su `Dispose()`.

**¿Cuánto dura lo que entrega el contenedor?**

**Respuesta: lo que diga su ciclo de vida, elegido en el registro. Singleton, uno para toda la aplicación; Scoped, uno por ámbito (en una API, por pedido); Transient, uno nuevo cada vez que alguien lo pide.**

Resuelve qué objetos comparten estado y cuáles no. La guía de arquitectura lo resume en una tabla (`ARQ`):
- `AddSingleton`: «Una para todo el programa».
- `AddScoped`: «Una por *scope*; en ASP.NET Core, por petición HTTP».
- `AddTransient`: «Una por cada vez que alguien la pide».

Microsoft agrega cuándo se descartan. Los Scoped, al terminar el pedido: «scoped services are disposed at the end of the request». Los Singleton, al cerrar la aplicación: «singleton services are disposed when the ServiceProvider is disposed on application shutdown». Y también que «Singleton services must be thread safe» (*Service lifetimes*, ya citada). La regla práctica de la guía de arquitectura: «un handler que recibe un `DbContext` no puede ser Singleton, porque retendría una sesión con la base para siempre; el Repository en memoria de L13 no puede ser Scoped, porque perdería los datos al terminar la petición» (`ARQ`).

**Qué no es:**
- No es una preferencia de estilo: cambia qué objetos comparten estado entre pedidos.
- No es el patrón Singleton del diseño clásico, la clase con una instancia estática. Microsoft pide lo contrario: «Don't implement the singleton design pattern and provide code to dispose of the singleton» (*Service lifetimes*); el contenedor maneja la vida.

**¿Qué le pasa a un objeto que tendría que vivir un pedido cuando lo recibe otro que vive toda la aplicación?**

**Respuesta: queda cautivo. Vive lo que vive quien lo retiene, y lo comparten todos los pedidos. Es la dependencia cautiva.**

Resuelve por qué la regla «un servicio no puede vivir más que lo que recibe» no es una formalidad. Microsoft toma el término de Seemann: «The term "captive dependency" […] refers to the misconfiguration of service lifetimes, where a longer-lived service holds a shorter-lived service captive» (*Dependency injection guidelines*, ya citada). Y advierte sobre el efecto: «Do ***not*** resolve a scoped service directly from a singleton using constructor injection or by requesting it from IServiceProvider in the singleton. Doing so causes the scoped service to behave like a singleton, which can lead to incorrect state when processing subsequent requests» (*Service lifetimes*). Lo que sí se puede: «Resolve a singleton service from a scoped or transient service» y «Resolve a scoped service from another scoped or transient service» (misma página).

**Qué no es:**
- No es un error de compilación: el código compila igual.
- Tampoco es siempre un error al arrancar. En EJ-N1.14, con el entorno en Production, la API arrancó con el registro equivocado y el error sólo se vio en el resultado (parte 4).
- Detectarlo al arrancar es de [T-N1.10.7](#t-n1-10-7). Este tema es dueño de la causa.

```mermaid
flowchart LR
  subgraph App["Aplicación (Singleton)"]
    H["AltaDeTramoHandler<br/>registrado Singleton"]
    U1["unidad de trabajo n.º 1"]
  end
  subgraph P1["pedido 1"]
    U2["unidad n.º 2"]
  end
  subgraph P2["pedido 2"]
    U3["unidad n.º 3"]
  end
  H -->|la retiene| U1
  P1 -. "usa el handler" .-> H
  P2 -. "usa el handler" .-> H
```

Es el dibujo de la falla provocada de la parte 4, con los números que salieron de la corrida: los dos pedidos pasan por el mismo handler, y el handler confirma con la n.º 1. El artefacto que deja esta sección es el registro de cada servicio con su ciclo de vida y su porqué. Con él se cierra la cadena de N1 sobre cómo se cablea el caso. Lo que sigue es el cierre del arranque, dónde vive el registro de cada capa ([T-N1.10.4](#t-n1-10-4)); después, el centro: ¿qué es verdad de un tramo en cualquier pantalla y en cualquier vía? ([T-N1.4.1](#t-n1-4-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo: el caso de uso y su unidad de trabajo, Scoped (uno por pedido); el almacén, Singleton; la consulta de rutas, Transient | C2: con Blazor Interactive Server, el ámbito no es un pedido HTTP sino el circuito del usuario; qué cambia es de [U-N4.1](Arquitectura-NET-Clean-4-Panel.md#u-n4-1), SIN VERIFICAR en esta guía |
| E2 | El bacheo repite la elección: su caso de uso recibe la misma unidad de trabajo y vive lo mismo | Ninguno |
| E3, E5, E6 · No aplica | E3 escribe desde QGIS sin pasar por el contenedor; E5 y E6 están fuera del compromiso | — |
| E4 | En la demostración en otra computadora, el entorno lo fija la configuración. Con Production, el registro equivocado no frenó el arranque en EJ-N1.14: lo encontró una prueba. Criterio de esta guía: una prueba de ciclos de vida en verde antes de E4 | C3: en I1 ya hay registros que probar |
| E7 | No aplica: el ciclo de vida se decide con el código, no al partir el problema en tareas | — |

#### 4. Ejemplos concretos

**EJ-N1.14 (ejemplo base; ver la apertura).** De él, esta sección usa los dos registros, la unidad de trabajo, las cuatro pruebas y la falla provocada.

**Qué vive cuánto.** El registro de cada capa, completo. Primero `Application`:

```csharp
// src/EJ-N1.14.Tramos.Application/DependencyInjection.cs
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application.AltaDeTramo;

namespace Tramos.Application;

/// <summary>
/// Lo que Application le aporta al contenedor: sus casos de uso. Application no elige implementaciones de los
/// puertos (eso es de Infrastructure); sólo dice cuánto vive cada caso de uso.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Scoped, uno por pedido. El handler recibe IUnidadDeTrabajo, que es Scoped: un servicio no puede vivir
        // más que lo que recibe. Si fuera Singleton, se quedaría con la primera unidad de trabajo que le dieron
        // y la usaría en todos los pedidos (la dependencia cautiva). Transient también serviría; Scoped alcanza.
        services.AddScoped<AltaDeTramoHandler>();

        return services;
    }
}
```

Después `Infrastructure`:

```csharp
// src/EJ-N1.14.Tramos.Infrastructure/DependencyInjection.cs
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.EnMemoria;

namespace Tramos.Infrastructure;

/// <summary>
/// Lo que Infrastructure le aporta al contenedor: qué implementación recibe cada puerto, y cuánto vive.
/// Quien arranca la aplicación (Program.cs) llama a AddInfrastructure y no sabe nada más.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Singleton: uno para toda la aplicación. Es la «base» en memoria: si cada pedido tuviera la suya,
        // lo que se confirma en un pedido no existiría en el siguiente.
        services.AddSingleton<AlmacenDeTramos>();

        // Scoped: una por pedido. Lo que un pedido prepara no lo ve ni lo confirma otro. El repositorio y el
        // caso de uso del mismo pedido reciben la misma (por eso IUnidadDeTrabajo se pide a la clase concreta).
        services.AddScoped<UnidadDeTrabajoEnMemoria>();
        services.AddScoped<IUnidadDeTrabajo>(sp => sp.GetRequiredService<UnidadDeTrabajoEnMemoria>());
        services.AddScoped<ITramoRepository, TramoRepositoryEnMemoria>();

        // Transient: una nueva cada vez que alguien la pide. No guarda nada propio; Scoped también serviría.
        services.AddTransient<IConsultaDeRutas, ConsultaDeRutasEnMemoria>();

        return services;
    }
}
```

`IServiceCollection` viene del paquete `Microsoft.Extensions.DependencyInjection.Abstractions`, en la versión 10.0.12 que fija `Directory.Packages.props` en la raíz del repositorio (nuget.org, https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions/10.0.12). Es la misma versión que ya arrastra EF Core 10.0.12.

La línea de `IUnidadDeTrabajo` usa una fábrica: `sp => sp.GetRequiredService<UnidadDeTrabajoEnMemoria>()` le pide al contenedor la unidad concreta del mismo ámbito. Así el repositorio, que pide la clase concreta, y el caso de uso, que pide la interfaz, reciben el mismo objeto dentro de un pedido. La prueba de Scoped lo comprueba (abajo). Registrar por fábrica es de [T-N1.10.4](#t-n1-10-4).

| Servicio | Ciclo de vida | Qué recibe | Por qué |
| --- | --- | --- | --- |
| `AlmacenDeTramos` (hace de base) | Singleton | nada | lo confirmado en un pedido tiene que existir en el siguiente; lo comparten pedidos simultáneos, y por eso cada acceso pasa por un candado (`lock`) |
| `UnidadDeTrabajoEnMemoria` (`IUnidadDeTrabajo`) | Scoped | el almacén (Singleton: vive más, se puede) | lo que un pedido prepara no lo ve ni lo confirma otro |
| `TramoRepositoryEnMemoria` (`ITramoRepository`) | Scoped | el almacén y la unidad del pedido | comparte la unidad con el caso de uso del mismo pedido |
| `ConsultaDeRutasEnMemoria` (`IConsultaDeRutas`) | Transient | el almacén | no guarda nada propio |
| `AltaDeTramoHandler` | Scoped | repositorio, consulta y unidad | recibe servicios Scoped: no puede vivir más que ellos |

La unidad de trabajo del ejemplo lleva un número, para ver en las pruebas cuál usó cada pedido, y se marca como descartada cuando el contenedor la descarta. Completa:

```csharp
// src/EJ-N1.14.Tramos.Infrastructure/EnMemoria/UnidadDeTrabajoEnMemoria.cs
using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure.EnMemoria;

/// <summary>
/// Guarda lo que un pedido dejó preparado hasta que el caso de uso confirma, como hará el DbContext de EF Core.
/// Es del pedido: cuando el pedido termina, el contenedor la descarta (Dispose) y ya no se puede usar.
/// Cada una lleva un número, para ver en las pruebas cuál usó cada pedido.
/// </summary>
public sealed class UnidadDeTrabajoEnMemoria : IUnidadDeTrabajo, IDisposable
{
    private static int _creadas;
    private readonly AlmacenDeTramos _almacen;
    private readonly List<Tramo> _pendientes = new();

    public UnidadDeTrabajoEnMemoria(AlmacenDeTramos almacen)
    {
        _almacen = almacen;
        Numero = Interlocked.Increment(ref _creadas);
    }

    public int Numero { get; }

    public bool Descartada { get; private set; }

    public void Preparar(Tramo tramo)
    {
        ObjectDisposedException.ThrowIf(Descartada, this);
        _pendientes.Add(tramo);
    }

    public bool EstaPreparado(CodigoDeTramo codigo) => _pendientes.Any(t => t.Codigo == codigo);

    public Task<int> ConfirmarAsync(CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(Descartada, this);
        var filas = _pendientes.Count;
        _almacen.Guardar(_pendientes, Numero);
        _pendientes.Clear();
        return Task.FromResult(filas);
    }

    public void Dispose() => Descartada = true;
}
```

`Interlocked.Increment` suma uno a un contador compartido sin que dos hilos se pisen.

**Las cuatro pruebas** están en `tests/EJ-N1.14.Tramos.WebAPI.Tests/CiclosDeVidaTests.cs`. Levantan la API real con `WebApplicationFactory<Program>`, una clase de pruebas de ASP.NET Core que arranca la aplicación dentro del proceso de la prueba; su uso es de la guía 2, [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3). Fijan el entorno en Production a propósito: en Development el contenedor revisa los ciclos de vida al arrancar, y en Production no, así que lo que se ve es el síntoma. Lo dice *Service lifetimes*: «By default, in the development environment, resolving a service from another service with a longer lifetime throws an exception». Y lo midió EJ-N1.22 con `WebApplication.CreateBuilder`: el mismo registro equivocado detiene la app en Development y arranca en Production (`Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md`, «Lo que sirve a quien escribe»; ver [T-N1.10.7](#t-n1-10-7)). Cada `CreateScope()` hace de un pedido.
- `Singleton_el_almacen_es_uno_para_toda_la_aplicacion`: dos ámbitos reciben el mismo almacén.
- `Scoped_cada_pedido_tiene_su_unidad_de_trabajo_y_al_terminar_se_descarta`: dentro de un ámbito, la unidad pedida por la clase y por la interfaz es la misma; al cerrarse el ámbito queda descartada; otro ámbito recibe otra.
- `Transient_la_consulta_de_rutas_es_nueva_cada_vez`: dos pedidos de `IConsultaDeRutas` en el mismo ámbito dan dos objetos.
- `Cada_alta_la_confirma_la_unidad_de_trabajo_de_su_pedido`: la que decide. Completa:

```csharp
[Test]
public async Task Cada_alta_la_confirma_la_unidad_de_trabajo_de_su_pedido()
{
    // Dos pedidos de alta, uno después del otro, con los datos de la historia del alta. ILUSTRATIVOS.
    var altas = new[]
    {
        new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 20m, 31.5m),
        new AltaDeTramoCommand("RN99990050", Superficie.NoPavimentada, 31.5m, 40m),
    };
    var unidadesDeLosPedidos = new List<int>();

    foreach (var alta in altas)
    {
        using var pedido = _fabrica.Services.CreateScope();
        var handler = pedido.ServiceProvider.GetRequiredService<AltaDeTramoHandler>();
        await handler.Handle(alta);
        unidadesDeLosPedidos.Add(pedido.ServiceProvider.GetRequiredService<UnidadDeTrabajoEnMemoria>().Numero);
    }

    var almacen = _fabrica.Services.GetRequiredService<AlmacenDeTramos>();
    var unidadesQueConfirmaron = almacen.Confirmaciones.Select(c => c.UnidadDeTrabajo).ToList();
    foreach (var c in almacen.Confirmaciones)
        TestContext.Out.WriteLine($"{c.Codigo}: lo confirmó la unidad de trabajo n.º {c.UnidadDeTrabajo}");
    TestContext.Out.WriteLine($"unidades de los pedidos: {string.Join(", ", unidadesDeLosPedidos)}");

    Assert.That(unidadesQueConfirmaron, Is.EqualTo(unidadesDeLosPedidos),
        "cada alta tiene que confirmarla la unidad de trabajo de su propio pedido");
}
```

En la prueba, `GetRequiredService` hace de ASP.NET Core, que resuelve el caso de uso en cada pedido. Dentro de la aplicación no se escribe así ([T-N1.10.5](#t-n1-10-5)).

**Con el registro correcto** (`SALIDA.md`, paso 3), las cuatro pruebas pasan, y la decisiva imprime:

```text
RN99990040: lo confirmó la unidad de trabajo n.º 1
RN99990050: lo confirmó la unidad de trabajo n.º 2
unidades de los pedidos: 1, 2
```

Cada alta la confirmó la unidad de su pedido. La prueba de Scoped imprimió `pedido 1: unidad de trabajo n.º 3; pedido 2: n.º 4`. Los números dependen del orden en que corren las pruebas, porque el contador es uno solo para el proceso. Por eso las pruebas comparan, no fijan números.

**La falla provocada** (`SALIDA.md`, paso 4). Se cambia una línea de `Application/DependencyInjection.cs`:

```bash
sed -i 's/services.AddScoped<AltaDeTramoHandler>();/services.AddSingleton<AltaDeTramoHandler>();/' src/EJ-N1.14.Tramos.Application/DependencyInjection.cs
dotnet test EJ-N1.14-Ciclos-De-Vida.slnx
```

`dotnet test` sale con código 1: en `WebAPI`, 2 pruebas en rojo y 4 en verde. Las de Domain, Application e Infrastructure siguen en verde, porque ninguna mira el registro. La prueba decisiva, en Production, imprimió:

```text
RN99990040: lo confirmó la unidad de trabajo n.º 1
RN99990050: lo confirmó la unidad de trabajo n.º 1
unidades de los pedidos: 2, 3
```

y falló con `Values differ at index [0]`, `Expected: 2`, `But was:  1`. Las dos altas se guardaron, y nada falló a la vista. Pero las confirmó la unidad n.º 1, que no es la de ninguno de los dos pedidos (2 y 3). El handler Singleton se construyó una vez y se quedó con la unidad que recibió entonces: la dependencia cautiva, medida. Esa unidad n.º 1 sería la del ámbito raíz y viviría lo que vive la aplicación, pero la corrida no lo mide: SIN VERIFICAR. Lo que sí dice la fuente (*Dependency injection - .NET*, «Scope validation»): «If a scoped service is created in the root container, the service's lifetime is effectively promoted to singleton because it's only disposed by the root container when the app shuts down». Con el `DbContext` de EF Core en lugar de la unidad en memoria, el efecto es el que describen las dos fuentes: «incorrect state when processing subsequent requests» (*Service lifetimes*) y una «sesión con la base para siempre» (`ARQ`). Esta guía no lo corre con EF Core. El `DbContext` y su vida corta son de [T-N2.7.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-1).

La otra prueba en rojo es `Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI`, que no fija el entorno. Ahí la API no arrancó: `WebApplicationBuilder.Build()` lanzó tres errores, uno dentro del otro (`SALIDA.md`, paso 4, abreviado con […]):

```text
System.AggregateException : Some services are not able to be constructed (Error while validating the service descriptor 'ServiceType: Tramos.Application.AltaDeTramo.AltaDeTramoHandler Lifetime: Singleton […]': Cannot consume scoped service […])
 ----> System.InvalidOperationException : Error while validating the service descriptor 'ServiceType: Tramos.Application.AltaDeTramo.AltaDeTramoHandler Lifetime: Singleton […]': Cannot consume scoped service […]
 ----> System.InvalidOperationException : Cannot consume scoped service 'Tramos.Infrastructure.EnMemoria.UnidadDeTrabajoEnMemoria' from singleton 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler'.
```

Lo primero que se ve es la `AggregateException`, que sólo avisa que algunos servicios no se pudieron construir. La causa está en la última línea, la más adentro.

Dos lecturas de ese mensaje:
- Nombra a `UnidadDeTrabajoEnMemoria`, la clase concreta, y no a `IUnidadDeTrabajo`, la interfaz que pide el handler. Eso es lo observado. Por qué nombra a la unidad y no al repositorio, que también es Scoped y es el primer parámetro del handler, la corrida no lo muestra: SIN VERIFICAR.
- La corrida no imprime en qué entorno corrió esa prueba. Que sea Development, el que pone `WebApplicationFactory` cuando no se fija otro, queda SIN VERIFICAR.

Por qué la validación frena el arranque en un entorno y no en otro es de [T-N1.10.7](#t-n1-10-7), con EJ-N1.22. Acá alcanza con lo medido: el mismo registro equivocado frenó el arranque en una prueba y pasó en silencio en Production.

⚠ **Trampa:** que la aplicación arranque y las altas se guarden no prueba que los ciclos de vida estén bien. En Production el registro equivocado no avisa; sólo lo encontró una prueba que compara qué unidad confirmó cada alta.

**La corrección** (`SALIDA.md`, paso 5): se vuelve a `AddScoped<AltaDeTramoHandler>()` y `dotnet test` da las 36 pruebas en verde.

```bash
sed -i 's/services.AddSingleton<AltaDeTramoHandler>();/services.AddScoped<AltaDeTramoHandler>();/' src/EJ-N1.14.Tramos.Application/DependencyInjection.cs
dotnet test EJ-N1.14-Ciclos-De-Vida.slnx
```

#### 5. Preguntas guía

- ¿Qué pasa con el `DbContext` si el handler es Singleton? ¿Qué parte de la falla de EJ-N1.14 se repetiría?
  - *Pista:* la falla provocada de [T-N1.3.3, parte 4](#t-n1-3-3) y el dibujo de la parte 2.
- Para cada servicio de `AddInfrastructure`, ¿qué pasaría si cambiaras su ciclo de vida por cada uno de los otros dos? ¿Cuál de los cambios lo detecta una prueba de EJ-N1.14, y cuál no?
  - *Pista:* la tabla de «Qué vive cuánto» y las cuatro pruebas, en [T-N1.3.3, parte 4](#t-n1-3-3).
- Te pasan un registro con un servicio Singleton que recibe uno Transient. ¿Es una dependencia cautiva? ¿Qué tendrías que saber del Transient para decidir?
  - *Pista:* la segunda respuesta de [T-N1.3.3, parte 2](#t-n1-3-3) y la columna del porqué en la tabla de la parte 4.
- La aplicación arrancó y las altas se guardan. ¿Qué mirarías para saber si la unidad de trabajo es la de cada pedido?
  - *Pista:* la prueba decisiva y la «Trampa», en [T-N1.3.3, parte 4](#t-n1-3-3).
- ¿Cuándo no aplica? Cuando el servicio no guarda estado y no recibe nada con estado: ahí cualquier ciclo de vida da el mismo resultado, y Microsoft desaconseja el Singleton: «Avoid using singleton lifetime for services that have no state themself» (*Dependency injection guidelines*). En un programa que no atiende pedidos, como la consola de EJ-N1.2, no hay un ámbito natural y Scoped no tiene a qué atarse si nadie abre uno.
  - *Pista:* la tabla de [T-N1.3.3, parte 4](#t-n1-3-3) y la consola de EJ-N1.2 en [T-N1.10.3, parte 4](#t-n1-10-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Todo Singleton, que es más rápido» | Singleton sólo para lo que tiene que compartirse (el almacén), con su porqué y seguro para varios hilos |
| `AddSingleton<AltaDeTramoHandler>()` porque «el handler no tiene estado» | Scoped, porque recibe la unidad de trabajo, que es Scoped: no puede vivir más que ella |
| «Arranca y guarda, así que el registro está bien» | «Una prueba compara qué unidad confirmó cada alta, y está en verde» |
| El registro sin comentarios | Cada registro con una línea que dice por qué vive lo que vive |

**Antipatrones.**
- Elegir el ciclo de vida por rendimiento sin mirar qué recibe el servicio.
- Un Singleton que recibe un Scoped en el constructor.
- Implementar el patrón Singleton a mano, con una instancia estática, en lugar de registrarlo.
- Confiar en que el error aparece al arrancar en todos los entornos.
- Fijar en una prueba los números de las instancias en lugar de compararlos.

**Puntos clave.**
- Singleton: uno para toda la aplicación. Scoped: uno por pedido. Transient: uno cada vez.
- Un servicio no puede vivir más que lo que recibe: si recibe un Scoped, es Scoped o Transient.
- La dependencia cautiva compila, puede arrancar y puede guardar: se ve mirando quién confirmó.
- En Production el registro equivocado pasó en silencio en EJ-N1.14; una prueba de ciclos de vida lo encontró.

#### 7. Anexo

Plantilla comentada del registro con su ciclo de vida, el artefacto de esta sección. Se completa una fila por servicio del `Add…` de cada capa y, en el código, una línea de comentario por registro:

| Servicio (implementación → interfaz) | Ciclo de vida | Qué recibe, con su ciclo de vida | Por qué |
| --- | --- | --- | --- |
| `UnidadDeTrabajoEnMemoria` → `IUnidadDeTrabajo` | Scoped | `AlmacenDeTramos` (Singleton) | lo que prepara un pedido no lo confirma otro |
| … | … | … | … |

| Columna | Pregunta que la completa |
| --- | --- |
| Servicio | ¿Qué clase entrega el contenedor, y por qué interfaz se la piden? |
| Ciclo de vida | ¿Tiene que compartirse entre pedidos (Singleton), ser uno por pedido (Scoped) o puede ser nuevo cada vez (Transient)? |
| Qué recibe | ¿Qué pide en su constructor, y cuánto vive cada cosa? ¿Alguna vive menos que este servicio? Si sí, el ciclo de vida está mal |
| Por qué | ¿Qué se rompería con cada uno de los otros dos ciclos de vida? |

**Lista de verificación.**
- [ ] Cada registro tiene su ciclo de vida elegido y una línea que lo justifica.
- [ ] Ningún servicio recibe en su constructor otro que viva menos.
- [ ] Lo que es Singleton es seguro para varios hilos a la vez.
- [ ] Una prueba sobre el registro real compara qué instancia usa cada ámbito, con el entorno en Production.
- [ ] Al cambiar el caso de uso a Singleton, esa prueba se pone en rojo.

**Fuentes.**
- `ARQ` (L463 a L467).
- Microsoft Learn, *Service lifetimes (dependency injection)*, https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes (actualizada el 2026-12-08; consultada el 2026-12-09).
- Microsoft Learn, *Dependency injection guidelines*, «Captive dependency» y «Recommendations» ([T-N1.3.1](#t-n1-3-1)).
- Microsoft Learn, *Dependency injection - .NET*, «Scope validation» ([T-N1.3.1](#t-n1-3-1)).
- nuget.org, `Microsoft.Extensions.DependencyInjection.Abstractions` 10.0.12 (consultada el 2026-12-09).
- `Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/SALIDA.md`, pasos 3 a 5 (2026-12-09, SDK 10.0.403).
- `Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md`, «Lo que sirve a quien escribe» (Development frente a Production).

<a id="u-n1-10-cierre"></a>
## U-N1.10 (cierre) El arranque de una aplicación .NET: el host, `Program.cs` y el contenedor de servicios

Viene de [U-N1.10](#u-n1-10); se lee después de [U-N1.3](#u-n1-3).

<a id="t-n1-10-4"></a>
### T-N1.10.4 Registrar por interfaz y organizar por capa (cierre)

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N1.21 (AC, versión 3; ejemplo base del capítulo); EJ-N1.3 (E, ver [T-N1.10.1](#t-n1-10-1)); EJ-N1.7 (E\*: código existente, salida capturada el 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** A registrar qué clase entrega el contenedor cuando alguien pide una interfaz, y a dejar ese registro en el proyecto que conoce la clase, con un método `Add…` por capa que `Program.cs` sólo llama.

**Qué se necesita.** [U-N1.3](#u-n1-3) (la interfaz en el centro y el *composition root*), [T-N1.10.3](#t-n1-10-3) (registrar) y el método de extensión de [T-N1.0.2](#t-n1-0-2).

En [U-N1.3](#u-n1-3), el alta pasó a pedir interfaces en lugar de clases: allá, `AltaDeTramoHandler` pide `ITramoRepository`, asíncrona y en `Domain`, y la implementa `TramoRepositoryEnMemoria`. La versión 3 de EJ-N1.21 es una versión reducida: su `ITramoRepository` es síncrona y está en `Application`, el proyecto que la usa, uno de los dos lugares que admite U-N1.3 («en el proyecto que la usa, o más adentro»). El contenedor necesita saber qué clase entregar cuando alguien pide esa interfaz, y eso se registra en una línea. Pero si todas esas líneas viven en `Program.cs`, `Program.cs` termina conociendo cada clase de cada proyecto. La salida es que cada proyecto registre lo suyo en un método propio, `AddApplication` o `AddInfrastructure`, y que `Program.cs` llame a uno por capa. Esta sección muestra la versión 3 de EJ-N1.21, que hace eso con la misma salida que las otras dos, el registro por capa del laboratorio y lo que pasa cuando `Program.cs` se olvida de llamar a uno.

#### 2. Definición

**¿Cómo le digo al contenedor qué clase concreta entregar cuando una clase pide una interfaz?**

**Respuesta: registrando el par interfaz e implementación, `AddSingleton<ITramoRepository, TramosEnMemoria>()`, o una fábrica que la crea, `AddSingleton<IConsultaDeRutas>(sp => new RutasConocidas(rutas))`.**

Resuelve que la clase que pide (el alta, en Application) no nombre la que recibe (el repositorio en memoria, en Infrastructure). Microsoft da las dos formas: por interfaz, `builder.Services.AddScoped<IMyDependency, MyDependency>();`, y por fábrica, `builder.Services.AddSingleton<IService3>(sp => new Service3(key));` ([Microsoft Learn, *Dependency injection in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0)). La fábrica es una lambda que el contenedor llama cuando hace falta el objeto; `sp` es el propio contenedor, por si la fábrica necesita pedirle otra pieza. **Qué no es:** registrar la clase sola. Con `AddSingleton<TramosEnMemoria>()`, quien pida `ITramoRepository` no recibe nada: el contenedor busca por el tipo pedido, no por las interfaces que la clase implementa. Microsoft: «Registering a service with only an implementation type is equivalent to registering the service with the same implementation and service type» (misma página); el servicio registrado es `TramosEnMemoria`, no la interfaz. A diferencia del registro por instancia de [T-N1.10.3](#t-n1-10-3), en la fábrica el objeto lo crea el contenedor, cuando alguien lo pide.

**¿Dónde vive el registro de lo que aporta cada proyecto, para que `Program.cs` no sepa sus detalles?**

**Respuesta: en un método de extensión de cada proyecto, `AddApplication()` o `AddInfrastructure(...)`, que registra sus clases; `Program.cs` llama a uno por capa.**

Resuelve que agregar una clase a Infrastructure no obligue a tocar `Program.cs`. Es la convención que Microsoft usa para sus propias piezas, «a single `Add{GROUP NAME}` extension method» ([T-N1.10.3](#t-n1-10-3)), aplicada a cada capa, y la página recomienda poner esos métodos en el espacio de nombres `Microsoft.Extensions.DependencyInjection` (*Dependency injection in ASP.NET Core*); el caso de estudio y el laboratorio los dejan en el de su proyecto, y se importan con un `using`. **Qué no es:** esconder Infrastructure. `Program.cs` sigue siendo el único lugar que la nombra (`using Tramos.Infrastructure;` y `AddInfrastructure`), porque es el *composition root* ([T-N1.3.2](#t-n1-3-2)). El `Add…` ordena dónde se escriben los registros; no cambia quién decide qué implementación recibe cada interfaz.

```mermaid
flowchart LR
  W["WebAPI · Program.cs<br/>AddApplication()<br/>AddInfrastructure(rutas)"] --> A["Application<br/>AltaDeTramo, ConsultaDeTramos<br/>ITramoRepository, IConsultaDeRutas"]
  W --> I["Infrastructure<br/>TramosEnMemoria : ITramoRepository<br/>RutasConocidas : IConsultaDeRutas"]
  I --> A
  A --> D["Domain<br/>Tramo"]
```

Las flechas son las referencias de proyecto ([T-N1.1.2](#t-n1-1-2)). Infrastructure referencia a Application porque implementa las interfaces que Application declara. El artefacto de esta sección es una solución por capas en la que cada proyecto registra lo suyo. La pregunta siguiente es cómo se entera uno, antes de producción, de que un registro falta o tiene la vida equivocada ([T-N1.10.7](#t-n1-10-7)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo pide `ITramoRepository`; Infrastructure dice qué clase la cumple, y `Program.cs` sólo llama a `AddInfrastructure` | C2: en la variante del caso, el panel pasa por la API y no llama a `AddInfrastructure`; si dos aplicaciones compartieran el proyecto Application, las dos llamarían al mismo `AddApplication` |
| E2 | El bacheo suma sus casos de uso a `AddApplication` y su repositorio a `AddInfrastructure`; `Program.cs` no cambia | — |
| E3 | No aplica: QGIS escribe en la base sin pasar por las capas | — |
| E4 | Cambiar el repositorio en memoria por el de la base es cambiar `AddInfrastructure`; en otra computadora, el arranque es el mismo | C3: en I1 se registra en memoria; desde N2, con EF Core ([T-N2.7.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-1)) |
| E5, E6 · No aplica | No agregan capas propias a esta guía | — |
| E7 | La tarea de una clase nueva incluye su línea en el `Add…` de su capa | C1: con C, la constitución puede fijar qué registra cada capa |

En C1, B frente a C: con SDD, qué registra cada capa puede quedar en la constitución como restricción, y se verifica igual: arrancando la aplicación en Development ([T-N1.10.7](#t-n1-10-7)).

#### 4. Ejemplos concretos

**EJ-N1.21, versión 3 (AC; ejemplo base del capítulo).** Demuestra el mismo alta, repartido en cuatro proyectos (Domain, Application, Infrastructure y WebAPI), con un `Add…` por capa y la misma salida que las versiones 1 y 2. Precondiciones y dónde: los del ejemplo base. Las reglas del alta son las de las versiones 1 y 2; ahora piden interfaces. Los proyectos se crean con `dotnet new classlib` y `dotnet new web`; lo que se escribe a mano son los archivos de abajo y las referencias de cada `.csproj`.

`src/EJ-N1.21.V3.Tramos.Domain/Tramo.cs`:

```csharp
namespace Tramos.Domain;

// El tramo, tal como lo guarda el alta. Los datos son los de la historia HC-2 del caso (ILUSTRATIVO).
public record Tramo(string Codigo, string Superficie, decimal Desde, decimal Hasta);
```

`src/EJ-N1.21.V3.Tramos.Application/Puertos.cs`:

```csharp
using Tramos.Domain;

namespace Tramos.Application;

// Lo que el alta necesita de afuera, dicho como interfaz. Lo implementa Infrastructure.
public interface ITramoRepository
{
    bool Existe(string codigo);
    void Agregar(Tramo tramo);
    IReadOnlyList<Tramo> Todos();
}

public interface IConsultaDeRutas
{
    bool Existe(string ruta);
}
```

`src/EJ-N1.21.V3.Tramos.Application/AltaDeTramo.cs`:

```csharp
using Tramos.Domain;

namespace Tramos.Application;

public record AltaDeTramoRequest(string Codigo, string Superficie, decimal Desde, decimal Hasta);

public record ResultadoDelAlta(Tramo? Tramo, string? Error);

// Las mismas reglas que en las versiones 1 y 2; ahora pide interfaces, no clases concretas.
public class AltaDeTramo
{
    private readonly ITramoRepository _tramos;
    private readonly IConsultaDeRutas _rutas;

    public AltaDeTramo(ITramoRepository tramos, IConsultaDeRutas rutas)
    {
        _tramos = tramos;
        _rutas = rutas;
    }

    public ResultadoDelAlta Ejecutar(AltaDeTramoRequest pedido)
    {
        var codigo = pedido.Codigo.Trim().ToUpperInvariant();
        var ruta = codigo.Length >= 6 ? codigo[..6] : codigo;

        if (!_rutas.Existe(ruta))
            return new ResultadoDelAlta(null, $"La ruta {ruta} no existe.");
        if (_tramos.Existe(codigo))
            return new ResultadoDelAlta(null, $"El código {codigo} ya existe.");
        if (pedido.Hasta <= pedido.Desde)
            return new ResultadoDelAlta(null, "La progresiva de destino tiene que ser mayor que la de origen.");

        var tramo = new Tramo(codigo, pedido.Superficie, pedido.Desde, pedido.Hasta);
        _tramos.Agregar(tramo);
        return new ResultadoDelAlta(tramo, null);
    }
}

public class ConsultaDeTramos
{
    private readonly ITramoRepository _tramos;

    public ConsultaDeTramos(ITramoRepository tramos) => _tramos = tramos;

    public IReadOnlyList<Tramo> Todos() => _tramos.Todos();
}
```

`src/EJ-N1.21.V3.Tramos.Application/DependencyInjection.cs`:

```csharp
using Microsoft.Extensions.DependencyInjection;

namespace Tramos.Application;

// Application registra lo suyo: los casos de uso. Program.cs llama a AddApplication y no sabe cuáles son.
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AltaDeTramo>();
        services.AddScoped<ConsultaDeTramos>();
        return services;
    }
}
```

`src/EJ-N1.21.V3.Tramos.Infrastructure/TramosEnMemoria.cs`:

```csharp
using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure;

// Guarda los tramos mientras la aplicación está levantada (no hay base todavía).
public class TramosEnMemoria : ITramoRepository
{
    private readonly List<Tramo> _tramos = new();

    public bool Existe(string codigo) => _tramos.Any(t => t.Codigo == codigo);
    public void Agregar(Tramo tramo) => _tramos.Add(tramo);
    public IReadOnlyList<Tramo> Todos() => _tramos.ToList();
}

public class RutasConocidas : IConsultaDeRutas
{
    private readonly HashSet<string> _rutas;

    public RutasConocidas(IEnumerable<string> rutas) => _rutas = rutas.ToHashSet();

    public bool Existe(string ruta) => _rutas.Contains(ruta);
}
```

`src/EJ-N1.21.V3.Tramos.Infrastructure/DependencyInjection.cs`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;

namespace Tramos.Infrastructure;

// Infrastructure registra lo suyo: qué clase entrega el contenedor cuando alguien pide cada interfaz.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IEnumerable<string> rutas)
    {
        services.AddSingleton<ITramoRepository, TramosEnMemoria>();          // por interfaz
        services.AddSingleton<IConsultaDeRutas>(sp => new RutasConocidas(rutas)); // por fábrica
        return services;
    }
}
```

`src/EJ-N1.21.V3.Tramos.WebAPI/Program.cs`:

```csharp
// EJ-N1.21, versión 3: por capa. Cada proyecto registra lo suyo con su Add…;
// Program.cs sólo los compone y sigue siendo el único que nombra Infrastructure.
using Tramos.Application;
using Tramos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Primera mitad: registrar, una línea por capa.
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
builder.Services.AddApplication();
builder.Services.AddInfrastructure(rutas);

var app = builder.Build();

// Segunda mitad: lo que recorre cada pedido.
app.MapPost("/tramos", (AltaDeTramoRequest pedido, AltaDeTramo alta) =>
{
    var resultado = alta.Ejecutar(pedido);
    return resultado.Tramo is not null
        ? Results.Created($"/tramos/{resultado.Tramo.Codigo}", resultado.Tramo)
        : Results.UnprocessableEntity(new { error = resultado.Error });
});

app.MapGet("/tramos", (ConsultaDeTramos consulta) => consulta.Todos());

app.Run();
```

`appsettings.json` es el de las otras versiones ([T-N1.10.1](#t-n1-10-1)). Las referencias, en cada `.csproj`:

```xml
<!-- EJ-N1.21.V3.Tramos.Application.csproj: ve al dominio y trae los métodos Add… del contenedor -->
<ItemGroup>
  <ProjectReference Include="..\EJ-N1.21.V3.Tramos.Domain\EJ-N1.21.V3.Tramos.Domain.csproj" />
  <PackageReference Include="Microsoft.Extensions.DependencyInjection.Abstractions" />
</ItemGroup>

<!-- EJ-N1.21.V3.Tramos.Infrastructure.csproj: implementa las interfaces de Application -->
<ItemGroup>
  <ProjectReference Include="..\EJ-N1.21.V3.Tramos.Application\EJ-N1.21.V3.Tramos.Application.csproj" />
</ItemGroup>

<!-- EJ-N1.21.V3.Tramos.WebAPI.csproj: el composition root, el único que ve a Infrastructure -->
<ItemGroup>
  <ProjectReference Include="..\EJ-N1.21.V3.Tramos.Application\EJ-N1.21.V3.Tramos.Application.csproj" />
  <ProjectReference Include="..\EJ-N1.21.V3.Tramos.Infrastructure\EJ-N1.21.V3.Tramos.Infrastructure.csproj" />
</ItemGroup>
```

Una biblioteca de clases no trae ASP.NET Core: para escribir `IServiceCollection` y `AddScoped`, Application suma el paquete `Microsoft.Extensions.DependencyInjection.Abstractions`. Su versión no va en el `.csproj` sino en el `Directory.Packages.props` de la raíz del repositorio de guías, que la fija en 10.0.12 ([T-N1.7.3](#t-n1-7-3)): publicada en nuget.org el 2026-09-08, https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions/10.0.12. Infrastructure lo recibe a través de Application, porque las referencias son transitivas.

Resultado esperado, de la corrida del 2026-12-09: los seis pedidos responden lo mismo que en las versiones 1 y 2, y `diff /tmp/v1.txt /tmp/v3.txt` sale con código 0 (`SALIDA.md`, pasos 4 y 5). Lo que cambió es dónde se escribe cada registro, no lo que la aplicación hace.

**EJ-N1.3 (E; ver [T-N1.10.1](#t-n1-10-1)).** `AddInfrastructure` del laboratorio, en [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público), `…/MyProject/src/Backend/MyProject.Infrastructure/DependencyInjection.cs`, líneas 11 a 15, revisión `19fa5b9`:

```csharp
public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
{
    services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
    services.AddScoped<IProductoRepository, ProductoRepository>();
    return services;
}
```

Registra por interfaz (línea 14) y suma el contexto de la base con su propio `Add…` (línea 13, que es de [T-N2.7.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-1)). En su `Program.cs`, los casos de uso todavía se registran sueltos (líneas 16 a 18): el laboratorio no tiene `AddApplication`.

**EJ-N1.7 (E\*: código existente, salida capturada).** Demuestra el `Add…` de Application en la aplicación web del laboratorio, y qué pasa si `Program.cs` no lo llama. En [Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor) (repositorio público), `src/MovilidadUrbana.Web/Application/DependencyInjection.cs`, revisión `59399ba`, `AddApplication` registra `LocalidadService` y `EncuestaService` con `AddScoped` (líneas 12 y 13). Su comentario dice: «Registra los casos de uso. Lo invoca cada punto de composición: la web y la API» (línea 7). Es la intención del autor, no lo que hace el código: la API del laboratorio trae su propia copia de las capas y llama a su propio `AddApplication` (`src/MovilidadUrbana.ApiWeb/Program.cs`, línea 19), y el README lo dice: los proyectos «no comparten código». `Program.cs` lo llama en la línea 25, después de `AddInfrastructure` (línea 24) y antes de `builder.Build()` (línea 37). Corrido en Development el 2026-12-09, `/localidades` responde 200 con la lista.

**La falla provocada.** Sin la línea 25, la aplicación compila con 0 avisos y **arranca** en Development. `/` responde 200, pero `/localidades` responde 500, y el registro dice: «Cannot provide a value for property 'Servicio' on type 'MovilidadUrbana.Web.Components.Pages.Localidades'. There is no registered service of type 'MovilidadUrbana.Web.Application.Localidades.LocalidadService'.» (`Ejemplos/01-Clean/EJ-N1.7-AddApplication/SALIDA.md`, paso 4). Olvidar un `Add…` de capa no siempre frena el arranque: depende de quién pedía lo que falta, y eso es de [T-N1.10.7](#t-n1-10-7).

#### 5. Preguntas guía

- Sumás un `RepositorioDeBacheos : IBacheoRepository` en Infrastructure. ¿Qué archivos tocás, y por qué `Program.cs` no es uno de ellos?
  - *Pista:* la segunda respuesta de [T-N1.10.4, parte 2](#t-n1-10-4) y `AddInfrastructure` en la versión 3 (parte 4).
- ¿Qué pasa si dos `Add…` de capas distintas registran la misma interfaz? ¿Cuál gana, y cómo lo averiguás sin correrlo ([T-N1.10.3](#t-n1-10-3))?
  - *Pista:* el orden de las llamadas en el `Program.cs` de la versión 3, en [T-N1.10.4, parte 4](#t-n1-10-4).
- La WebAPI referencia a Infrastructure. ¿Rompe la regla de dependencia? ¿Qué uso de esa referencia sí la rompería ([T-N1.3.2](#t-n1-3-2))?
  - *Pista:* el segundo «Qué no es» de [T-N1.3.2, parte 2](#t-n1-3-2).
- ¿Cuándo no hace falta un `Add…` por proyecto? Cuando la solución tiene un solo proyecto o dos clases por capa, el `Add…` agrega un archivo sin ordenar nada; la decisión de cuántos proyectos tener es de [T-N1.7.1](#t-n1-7-1).
  - *Pista:* la escalera de [T-N1.7.1](#t-n1-7-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `Program.cs` con cuarenta `AddScoped` de clases de Infrastructure | `Program.cs` con `AddApplication()` y `AddInfrastructure(...)`; cada capa registra lo suyo |
| `AddSingleton<TramosEnMemoria>()` y el alta pide `ITramoRepository` | `AddSingleton<ITramoRepository, TramosEnMemoria>()` |
| «Con `AddInfrastructure` la WebAPI ya no depende de Infrastructure» | «La WebAPI sigue nombrando Infrastructure, sólo en `Program.cs`: es el composition root» |
| `AddApplication` que también registra repositorios | Cada `Add…` registra sólo las clases de su proyecto |

**Antipatrones.** Llamar a `AddInfrastructure` desde Application para «no ensuciar» `Program.cs`: la flecha saldría del centro. Un `Add…` que registra clases de otro proyecto. Registrar la clase y pedir la interfaz.

**Puntos clave.**
- Por interfaz: `Add…<IInterfaz, Clase>()`; por fábrica, una lambda que la crea.
- Cada proyecto expone su `Add…`; `Program.cs` llama a uno por capa.
- `Program.cs` sigue siendo el único que nombra Infrastructure.
- Olvidar un `Add…` compila; cuándo se nota depende del entorno y de quién pedía lo que falta.

#### 7. Anexo

Plantilla comentada del `Add…` de una capa:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application; // ¿Dónde están declaradas las interfaces que esta capa cumple?

namespace Tramos.Infrastructure;

public static class DependencyInjection
{
    // ¿Qué necesita esta capa que sólo Program.cs puede darle (la cadena de conexión, las rutas)?
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IEnumerable<string> rutas)
    {
        // ¿Qué interfaz declarada en Application cumple cada clase de esta capa? ¿Con qué vida (T-N1.3.3)?
        services.AddSingleton<ITramoRepository, TramosEnMemoria>();
        // ¿La clase necesita un dato al crearse? Entonces, una fábrica.
        services.AddSingleton<IConsultaDeRutas>(sp => new RutasConocidas(rutas));
        return services; // para poder encadenar: builder.Services.AddApplication().AddInfrastructure(...)
    }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Nombre `Add<Capa>` | ¿De qué proyecto son las clases que registra? |
| Parámetros | ¿Qué dato de la configuración necesita la capa, y quién se lo pasa? |
| Cada registro | ¿Qué interfaz, qué clase, qué vida? |
| `return services` | ¿Se puede encadenar con el `Add…` de otra capa? |

**Lista de verificación.**
- [ ] Cada proyecto con clases registrables tiene su `Add…`, y ese `Add…` sólo registra clases suyas.
- [ ] `Program.cs` llama a un `Add…` por capa y no registra clases de Infrastructure una por una.
- [ ] Cada interfaz que alguien pide tiene un registro por interfaz o por fábrica.
- [ ] Ningún proyecto de adentro llama al `Add…` de uno de afuera.

**Fuentes.** Microsoft Learn, *Dependency injection in ASP.NET Core* ([T-N1.10.3](#t-n1-10-3)). nuget.org, *Microsoft.Extensions.DependencyInjection.Abstractions* 10.0.12, https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions/10.0.12 (publicada el 2026-09-08; consultada el 2026-12-09, según `Directory.Packages.props`). Lab-Documentos, repositorio público, revisión `19fa5b9`: `…/MyProject.Infrastructure/DependencyInjection.cs` ([T-N1.10.2](#t-n1-10-2)) y `…/MyProject.WebAPI/Program.cs` ([T-N1.10.1](#t-n1-10-1)). Lab-E2E.WebBlazor, repositorio público, revisión `59399ba`: https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/59399ba/src/MovilidadUrbana.Web/Application/DependencyInjection.cs, https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/59399ba/src/MovilidadUrbana.Web/Program.cs, https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/59399ba/src/MovilidadUrbana.ApiWeb/Program.cs y https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/59399ba/README.md. `Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.7-AddApplication/SALIDA.md` del repositorio de guías (revisiones `aa7a889` y `264647b`). `Directory.Packages.props` de la raíz del repositorio de guías, revisión `264647b`.

<a id="t-n1-10-7"></a>
### T-N1.10.7 Diagnóstico (cierre)

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N1.22 (AC, con `SALIDA.md`: sus dos primeros casos; el tercero se estudia en [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4)); EJ-N1.7 (E\*, ver [T-N1.10.4](#t-n1-10-4)); EJ-N1.2 (E\*, ver [T-N1.10.3](#t-n1-10-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** A provocar y leer los dos errores de registro más comunes (un servicio sin registrar y un servicio de un pedido guardado dentro de uno de toda la aplicación), a saber en qué entorno los detecta .NET al arrancar y qué pasa si llegan a producción sin detectar.

**Qué se necesita.** [T-N1.10.3](#t-n1-10-3) y [T-N1.10.4](#t-n1-10-4) (registrar), [T-N1.10.6](#t-n1-10-6) (el entorno) y los ciclos de vida de [T-N1.3.3](#t-n1-3-3).

Un registro equivocado compila: el compilador no sabe qué va a pedir cada constructor en tiempo de ejecución. La pregunta es cuándo aparece el error: al arrancar, en el primer pedido, o nunca, con un dato mal guardado. Esta sección lo midió con EJ-N1.22, la versión 2 del alta del tramo más quién hizo el alta, con cada error provocado cambiando una línea y corrido en Development y en Production. El resultado responde lo que la documentación de `WebApplication.CreateBuilder` no decía: en Development, el arranque se detiene en `builder.Build()`; en Production, la aplicación arranca y el error queda adentro.

#### 2. Definición

**¿Cómo me entero, antes de que llegue el primer pedido, de que a un servicio le falta algo o quedó con una vida que no le corresponde?**

**Respuesta: arrancando en Development, donde el contenedor revisa todos los registros al construirse y detiene `builder.Build()` si encuentra uno que no puede crear o un servicio de pedido dentro de uno de aplicación.**

Resuelve encontrar el error en la máquina del practicante y no en el servidor. Microsoft describe dos revisiones. Para la validación de ámbitos: «When an app runs in the development environment and calls `CreateApplicationBuilder` to build the host, the default service provider performs checks to verify that: Scoped services aren't resolved from the root service provider. Scoped services aren't injected into singletons» ([Microsoft Learn, *Dependency injection - .NET*](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview), «Scope validation»). Y para el arranque genérico, `CreateDefaultBuilder` «Enables scope validation and dependency validation when the environment is `Development`», donde la validación de dependencias es `ValidateOnBuild` ([Microsoft Learn, *.NET Generic Host in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/generic-host?view=aspnetcore-10.0)). Ninguna de las dos páginas lo dice para `WebApplication.CreateBuilder`, que es lo que usa la guía. **Lo midió EJ-N1.22** con el SDK 10.0.403: en Development, los dos errores detienen la aplicación en `builder.Build()`, antes de atender un pedido; en Production, la aplicación arranca (`Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md`, pasos 3 y 4). **Qué no es:** un error de compilación. Las cinco compilaciones de EJ-N1.22 (la del arranque correcto, una por cada falla y la final, con `Program.cs` repuesto) dieron 0 avisos y 0 errores. Tampoco es la causa: que un servicio de pedido guardado en uno de aplicación se quede con el primer pedido (la dependencia cautiva) es de [T-N1.3.3](#t-n1-3-3). Este tema detecta; aquel explica.

**¿Qué no ve esa revisión?**

**Respuesta: un servicio que falta y que no pide ningún servicio registrado (como el que pide una página con `[Inject]`), lo que se pide a mano sin host, y el orden del middleware.**

Resuelve no confiar de más en «arrancó en Development». Medido en tres ejemplos:
- **Una página que pide un servicio sin registrar** (EJ-N1.7, [T-N1.10.4](#t-n1-10-4)): la aplicación arranca en Development y el error sale al pedir `/localidades`, con 500. Los componentes de Blazor no son servicios registrados: la revisión no tiene qué mirar.
- **Un contenedor sin host** (EJ-N1.2, [T-N1.10.3](#t-n1-10-3)): `BuildServiceProvider()` sin opciones no revisa nada, y el error sale en `GetRequiredService`.
- **El orden del middleware** (EJ-N1.22, tercer caso, [T-N1.10.2](#t-n1-10-2)): no es un error del contenedor, y Development no lo detecta.

**Qué no es:** una garantía. Que la aplicación arranque en Development dice que los servicios registrados se pueden crear y que ninguno de aplicación guarda uno de pedido; no dice que cada página o cada ruta funcione. Eso lo dicen las pruebas ([T-N1.3.3](#t-n1-3-3) muestra una que construye la aplicación con su registro real) y el recorrido de la definición de terminado.

```mermaid
flowchart TB
  F["Registro equivocado<br/>(compila: 0 errores)"] --> DEV{"¿Entorno?"}
  DEV -->|Development| B["builder.Build() se detiene<br/>el error dice qué falta o qué vida choca"]
  DEV -->|Production| P["la app arranca"]
  P --> F1["Falla 1, sin registrar:<br/>500 en cada pedido que lo necesita"]
  P --> F2["Falla 2, Scoped en Singleton:<br/>201, pero el dato queda mal guardado"]
```

El artefacto de esta sección es la costumbre de arrancar en Development antes de entregar y de leer el error de atrás para adelante. Con él se cierra el capítulo; el `Program.cs` del alta completa se escribe en [T-N3.1.2](Arquitectura-NET-Clean-3-API.md#t-n3-1-2), parte 4, con EJ-N1.20.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Un alta que guarda el tramo con el autor de otro pedido es el peor error posible: responde 201 y nadie se entera. Arrancar en Development lo detiene antes | C2: el panel tiene su propio arranque y su propia revisión; sus páginas con `[Inject]` no las revisa |
| E2 | El bacheo suma servicios; cada uno puede faltar o tener la vida equivocada | — |
| E3 | No aplica en esta guía: QGIS no pasa por el contenedor. Que la autoría quede bien desde QGIS es de [U-N3.6](Arquitectura-NET-Clean-3-API.md#u-n3-6) | — |
| E4 | «El sistema completo levanta con contenedores desde cero» (Plan de Trabajo de la PPS, Anexo B, definición de terminado, punto 4) se comprueba primero en Development: si `builder.Build()` se detiene, no levanta. En el servidor, en Production, ese mismo error no detiene nada | C3: igual en todo el compromiso |
| E5, E6 · No aplica | No agregan un arranque propio a esta guía | — |
| E7 | La tarea «el sistema levanta» incluye arrancar en Development y leer el registro antes de darla por terminada | C1: igual con B y con C |

En C1, B frente a C: con SDD, la constitución puede fijar qué registra cada capa, y se verifica igual, con EJ-N1.22 como modelo.

#### 4. Ejemplos concretos

**EJ-N1.22 (AC, con `SALIDA.md`).** Demuestra qué pasa, y cuándo se nota, si el arranque del alta tiene uno de tres errores. Es la versión 2 de EJ-N1.21 más quién hizo el alta: `UsuarioActual`, que es Scoped, toma el nombre del usuario del pedido. Precondiciones: las del ejemplo base, más `ASPNETCORE_ENVIRONMENT` para elegir el entorno. Dónde: `Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/` del repositorio de guías, con `README.md`, `pedidos.sh` y `SALIDA.md`; revisión `aa7a889`; corrida del 2026-12-09 con `mcr.microsoft.com/dotnet/sdk:10.0.403`. Datos: `ana` da de alta `RN99990040`, `beto` da de alta `RN99990050`, y un pedido sin usuario intenta `RN99990060` (historia HC-2; ILUSTRATIVOS).

**La autenticación del ejemplo es de juguete** (ILUSTRATIVO, no es seguridad): el usuario es lo que diga el encabezado `X-Usuario`. Sirve para que cada pedido tenga un autor sin tokens. La identidad de verdad es de [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3).

`src/EJ-N1.22.Arranque/Program.cs`, el arranque correcto; cada falla se provoca cambiando la línea que marca su comentario:

```csharp
// EJ-N1.22: el arranque correcto. Las tres fallas del ejemplo se provocan cambiando una sola línea
// de este archivo (ver README.md): las marcan los comentarios «Falla 1», «Falla 2» y «Falla 3».
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Primera mitad: registrar.
string[] rutas = builder.Configuration.GetSection("Rutas:Conocidas").Get<string[]>() ?? [];
builder.Services.AddSingleton(new RutasConocidas(rutas));
builder.Services.AddSingleton<TramosEnMemoria>();          // Falla 1: sin esta línea
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UsuarioActual>();               // una por pedido: quién lo hizo
builder.Services.AddScoped<AltaDeTramo>();                 // Falla 2: AddSingleton en vez de AddScoped
builder.Services.AddScoped<ConsultaDeTramos>();

builder.Services.AddAuthentication(EncabezadoDeUsuario.Esquema)
    .AddScheme<AuthenticationSchemeOptions, EncabezadoDeUsuario>(EncabezadoDeUsuario.Esquema, null);
builder.Services.AddAuthorization();

var app = builder.Build();

// Segunda mitad: el pipeline. El orden importa: primero quién sos, después qué podés.
app.UseAuthentication();                                   // Falla 3: estas dos líneas,
app.UseAuthorization();                                    //          en el orden inverso

app.MapPost("/tramos", (AltaDeTramoRequest pedido, AltaDeTramo alta) => alta.Ejecutar(pedido) switch
{
    { Tramo: { } tramo } => Results.Created($"/tramos/{tramo.Codigo}", tramo),
    var rechazo => Results.UnprocessableEntity(new { error = rechazo.Error }),
}).RequireAuthorization();

app.MapGet("/tramos", (ConsultaDeTramos consulta) => consulta.Todos());

app.Run();
```

`AddHttpContextAccessor()` registra un servicio que da acceso al pedido en curso; `UsuarioActual` lo usa para leer el nombre. `RequireAuthorization()` pide que el alta tenga un usuario autenticado. El `switch` de la lambda es un *switch expression* de C#: devuelve 201 si el resultado trae un tramo y 422 si no.

`src/EJ-N1.22.Arranque/Tramos.cs`:

```csharp
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

// El alta de EJ-N1.21 (versión 2), más quién la hizo. Datos de la historia HC-2 del caso (ILUSTRATIVO).

public record Tramo(string Codigo, string Superficie, decimal Desde, decimal Hasta, string RegistradoPor);

public record AltaDeTramoRequest(string Codigo, string Superficie, decimal Desde, decimal Hasta);

public record ResultadoDelAlta(Tramo? Tramo, string? Error);

public class TramosEnMemoria
{
    private readonly List<Tramo> _tramos = new();

    public bool Existe(string codigo) => _tramos.Any(t => t.Codigo == codigo);
    public void Agregar(Tramo tramo) => _tramos.Add(tramo);
    public IReadOnlyList<Tramo> Todos() => _tramos.ToList();
}

public class RutasConocidas
{
    private readonly HashSet<string> _rutas;

    public RutasConocidas(IEnumerable<string> rutas) => _rutas = rutas.ToHashSet();

    public bool Existe(string ruta) => _rutas.Contains(ruta);
}

// Quién hace el pedido. Se arma una vez por pedido (Scoped), con el usuario de ese pedido.
public class UsuarioActual
{
    public UsuarioActual(IHttpContextAccessor accesor) =>
        Nombre = accesor.HttpContext?.User.Identity?.Name ?? "anónimo";

    public string Nombre { get; }
}

public class AltaDeTramo
{
    private readonly TramosEnMemoria _tramos;
    private readonly RutasConocidas _rutas;
    private readonly UsuarioActual _usuario;

    public AltaDeTramo(TramosEnMemoria tramos, RutasConocidas rutas, UsuarioActual usuario)
    {
        _tramos = tramos;
        _rutas = rutas;
        _usuario = usuario;
    }

    public ResultadoDelAlta Ejecutar(AltaDeTramoRequest pedido)
    {
        var codigo = pedido.Codigo.Trim().ToUpperInvariant();
        var ruta = codigo.Length >= 6 ? codigo[..6] : codigo;

        if (!_rutas.Existe(ruta))
            return new ResultadoDelAlta(null, $"La ruta {ruta} no existe.");
        if (_tramos.Existe(codigo))
            return new ResultadoDelAlta(null, $"El código {codigo} ya existe.");
        if (pedido.Hasta <= pedido.Desde)
            return new ResultadoDelAlta(null, "La progresiva de destino tiene que ser mayor que la de origen.");

        var tramo = new Tramo(codigo, pedido.Superficie, pedido.Desde, pedido.Hasta, _usuario.Nombre);
        _tramos.Agregar(tramo);
        return new ResultadoDelAlta(tramo, null);
    }
}

public class ConsultaDeTramos
{
    private readonly TramosEnMemoria _tramos;

    public ConsultaDeTramos(TramosEnMemoria tramos) => _tramos = tramos;

    public IReadOnlyList<Tramo> Todos() => _tramos.Todos();
}

// Autenticación de juguete (ILUSTRATIVO, no es seguridad): el usuario es lo que diga el encabezado
// X-Usuario. Sirve para ver el orden del pipeline sin tokens; la identidad real es de U-N3.3.
public class EncabezadoDeUsuario : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string Esquema = "Encabezado";

    public EncabezadoDeUsuario(IOptionsMonitor<AuthenticationSchemeOptions> opciones,
        ILoggerFactory registro, UrlEncoder codificador)
        : base(opciones, registro, codificador) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var nombre = Request.Headers["X-Usuario"].ToString();
        if (string.IsNullOrWhiteSpace(nombre))
            return Task.FromResult(AuthenticateResult.NoResult());

        var identidad = new ClaimsIdentity([new Claim(ClaimTypes.Name, nombre)], Esquema);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identidad), Esquema);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
```

`appsettings.json` es el de EJ-N1.21 ([T-N1.10.1](#t-n1-10-1)). Los cuatro pedidos, en `pedidos.sh`:

```bash
#!/bin/bash
# Los pedidos de EJ-N1.22. Uso: ./pedidos.sh [url base]
# Cada línea: quién pide, el método y la ruta, la respuesta y, entre corchetes, el código HTTP.
B=${1:-http://localhost:5000}
p(){ printf '%-6s %s %s -> ' "${1:--}" "$2" "$3"; curl -s -X "$2" "$B$3" -H 'Content-Type: application/json' ${1:+-H "X-Usuario: $1"} ${4:+-d "$4"} -w ' [%{http_code}]\n'; }
p ana  POST /tramos '{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}'
p beto POST /tramos '{"codigo":"RN99990050","superficie":"NoPavimentada","desde":31.5,"hasta":40}'
p ""   POST /tramos '{"codigo":"RN99990060","superficie":"NoPavimentada","desde":40,"hasta":45}'
p ""   GET  /tramos
```

Cómo se corre, desde la carpeta del ejemplo (con el SDK o dentro del contenedor de Docker del ejemplo base, montando esta carpeta):

```bash
dotnet build EJ-N1.22-Errores-De-Arranque.slnx
cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000
# en otra terminal, desde la carpeta del ejemplo:
./pedidos.sh
```

**El arranque correcto**, en Development (`SALIDA.md`, paso 2): `ana` recibe 201 con `"registradoPor":"ana"`, `beto` recibe 201 con `"registradoPor":"beto"`, el pedido sin usuario recibe 401 y la consulta, 200 con los dos tramos.

**Falla 1: servicio sin registrar.** Se comenta la línea de `AddSingleton<TramosEnMemoria>()`, que `AltaDeTramo` y `ConsultaDeTramos` piden, se compila y se corre como arriba, una vez con `Development` y otra con `Production` (`SALIDA.md`, paso 3):

```bash
# desde la carpeta del ejemplo; la corrida, una vez con Development y otra con Production
sed -i 's|^builder.Services.AddSingleton<TramosEnMemoria>();|// builder.Services.AddSingleton<TramosEnMemoria>();|' src/EJ-N1.22.Arranque/Program.cs
dotnet build EJ-N1.22-Errores-De-Arranque.slnx -v q -clp:NoSummary
cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Production dotnet run --no-build --urls http://localhost:5000
```

Compila con 0 errores.
- **En Development, no arranca.** `dotnet run` termina con código 134, sin atender un pedido, y el registro empieza así (`SALIDA.md`, paso 3; «…» marca una línea que se saltea acá, y la traza completa está ahí):

```text
Unhandled exception. System.AggregateException: Some services are not able to be constructed (Error while validating the service descriptor 'ServiceType: AltaDeTramo Lifetime: Scoped ImplementationType: AltaDeTramo': Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'.) (Error while validating the service descriptor 'ServiceType: ConsultaDeTramos Lifetime: Scoped ImplementationType: ConsultaDeTramos': Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'ConsultaDeTramos'.)
…
 ---> System.InvalidOperationException: Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'.
```

  La misma frase aparece en el segundo paréntesis para `ConsultaDeTramos`: la revisión junta todos los registros que no puede crear en un solo `AggregateException`.
- **En Production, arranca.** El host escribe «Now listening on» como siempre. Los pedidos de `ana` y `beto` y la consulta reciben 500; el pedido sin usuario sigue recibiendo 401, porque la autorización lo corta antes de que haga falta el alta. El registro de cada 500 nombra el servicio que no pudo crear: en los dos altas, «Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'.»; en la consulta, «Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'ConsultaDeTramos'.»

**Falla 2: Scoped dentro de Singleton.** `AltaDeTramo` pasa de `AddScoped` a `AddSingleton`, y sigue pidiendo `UsuarioActual`, que es Scoped. Se compila y se corre como en la falla 1 (`SALIDA.md`, paso 4):

```bash
sed -i 's|^builder.Services.AddScoped<AltaDeTramo>();|builder.Services.AddSingleton<AltaDeTramo>();|' src/EJ-N1.22.Arranque/Program.cs
```

Compila con 0 errores.
- **En Development, no arranca.** Código 134 y:

```text
 ---> System.InvalidOperationException: Cannot consume scoped service 'UsuarioActual' from singleton 'AltaDeTramo'.
```

- **En Production, arranca y miente.** `ana` recibe 201 con `"registradoPor":"ana"`. `beto` recibe 201 con su tramo, `RN99990050`, pero con `"registradoPor":"ana"`. No hay excepción ni aviso en el registro (`SALIDA.md`, paso 4):

```text
ana    POST /tramos -> {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5,"registradoPor":"ana"} [201]
beto   POST /tramos -> {"codigo":"RN99990050","superficie":"NoPavimentada","desde":31.5,"hasta":40,"registradoPor":"ana"} [201]
```

  El contenedor creó un solo `AltaDeTramo`, en el pedido de `ana`, con el `UsuarioActual` de ese pedido, y lo reusó para `beto`. Por qué pasa esto es de [T-N1.3.3](#t-n1-3-3). En el caso de estudio, la fecha y el autor de cada escritura son un punto de la definición de terminado (Plan de Trabajo de la PPS, Anexo B, punto 5: «Toda escritura que produce queda con fecha y autor»): este error lo rompe sin que nadie lo note.

**Falla 3: autorización antes de autenticación.** Development no la detecta: `ana` y `beto` reciben 401 en los dos entornos (`SALIDA.md`, paso 5). Se estudia con la identidad, en [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4); acá sirve de contraste: no todo error de arranque es del contenedor ([T-N1.10.2](#t-n1-10-2)).

Al final de la corrida, `Program.cs` queda igual al original (`cmp`, código 0), y compila.

**Cómo leer el error.** De atrás para adelante. En «Unable to resolve service for type 'TramosEnMemoria' while attempting to activate 'AltaDeTramo'», lo que falta es el primer tipo y quien lo pedía es el segundo: se busca el registro del primero. En «Cannot consume scoped service 'UsuarioActual' from singleton 'AltaDeTramo'», el segundo vive más que el primero: se revisa la vida del segundo con [T-N1.3.3](#t-n1-3-3). El código 134 sólo dice que el proceso terminó por una excepción; el motivo está en el texto.

#### 5. Preguntas guía

- Sin correr nada: si se borra `builder.Services.AddSingleton(new RutasConocidas(rutas));` en EJ-N1.22, ¿quién se queja, cuándo y de qué, en Development y en Production? ¿Qué pedidos siguen respondiendo como antes?
  - *Pista:* «Falla 1» y «Cómo leer el error», en [T-N1.10.7, parte 4](#t-n1-10-7); quién pide `RutasConocidas`, en [T-N1.10.5, parte 2](#t-n1-10-5).
- La API arranca en el servidor y un usuario reporta que sus altas aparecen con el nombre de otra persona. ¿Qué registros revisás primero, y cómo lo reproducís sin escribir pruebas, sólo arrancando la aplicación?
  - *Pista:* «Falla 2», en [T-N1.10.7, parte 4](#t-n1-10-7), y la primera respuesta de la parte 2.
- ¿Por qué EJ-N1.7 arranca en Development sin `AddApplication`, si EJ-N1.22 no arranca sin `TramosEnMemoria`?
  - *Pista:* la segunda respuesta de [T-N1.10.7, parte 2](#t-n1-10-7) y la falla provocada de EJ-N1.7, en [T-N1.10.4, parte 4](#t-n1-10-4).
- ¿Qué parte de la definición de terminado deja sin comprobar «arrancó en Development»?
  - *Pista:* el «Qué no es» de [T-N1.10.7, parte 2](#t-n1-10-7) y la fila E4 de la parte 3.
- ¿Cuándo no aplica? En un programa sin host ni contenedor, como la versión 1 de EJ-N1.21, no hay registros que revisar: un `new` que falta es un error de compilación. Y en un contenedor armado a mano con `BuildServiceProvider()` sin opciones, la revisión no corre (EJ-N1.2).
  - *Pista:* la falla provocada de EJ-N1.2, en [T-N1.10.3, parte 4](#t-n1-10-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «En el servidor anda, así que el registro está bien» | «Arrancó en Development sin detenerse en `builder.Build()`: los servicios registrados se pueden crear y ninguno de aplicación guarda uno de pedido» |
| «Responde 201, el alta funciona» | «Responde 201 y el tramo de `beto` dice `registradoPor: ana`: hay una dependencia cautiva» |
| «Dio 134, se colgó» | «Dio 134 y el texto dice qué servicio faltaba y quién lo pedía» |
| «Arrancó en Development: está todo bien» | «Arrancó en Development; las páginas con `[Inject]` y el orden del middleware se prueban aparte» |

**Antipatrones.** Probar sólo en Production. Leer el primer renglón del error y no la frase de adentro. Cambiar a Singleton algo que «tarda en crearse» sin mirar qué pide. Confiar en el código 201 sin mirar el dato guardado.

**Puntos clave.**
- Un registro equivocado compila siempre.
- Con `WebApplication.CreateBuilder`, en Development, el arranque se detiene en `builder.Build()` si falta un servicio o si uno de aplicación guarda uno de pedido (medido con el SDK 10.0.403).
- En Production, la aplicación arranca: el primero da 500 y el segundo guarda datos equivocados sin avisar.
- La revisión no ve lo que piden las páginas, lo que se pide sin host ni el orden del middleware.

#### 7. Anexo

Plantilla comentada del registro de una corrida de diagnóstico:

| Campo | Pregunta que lo completa |
| --- | --- |
| Entorno | ¿`ASPNETCORE_ENVIRONMENT` vale Development? ¿Qué escribió «Hosting environment»? |
| ¿Arrancó? | ¿Apareció «Now listening on», o el proceso terminó con un código distinto de 0? |
| Frase del error | ¿«Unable to resolve service…» o «Cannot consume scoped service…»? |
| Tipo que falta o que choca | ¿Qué tipo nombra primero, y quién lo pedía? |
| Registro a revisar | ¿En qué `Add…` o línea de `Program.cs` está, o debería estar? |
| Lo que la revisión no ve | ¿Hay páginas con `[Inject]`, contenedores sin host o un cambio en la segunda mitad? |

**Lista de verificación.**
- [ ] La aplicación arranca en Development sin detenerse en `builder.Build()`.
- [ ] Después de arrancar, se recorre cada página y cada ruta al menos una vez.
- [ ] Ningún servicio Singleton pide en su constructor uno Scoped.
- [ ] Cada escritura guarda el autor del pedido que la hizo, comprobado con dos usuarios distintos.

**Fuentes.** Microsoft Learn, *Dependency injection - .NET* ([T-N1.10.5](#t-n1-10-5)). Microsoft Learn, *.NET Generic Host in ASP.NET Core* ([T-N1.10.1](#t-n1-10-1)). `Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md`, `Ejemplos/01-Clean/EJ-N1.7-AddApplication/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.2-Conceptos-DI/SALIDA.md` del repositorio de guías (revisión `264647b` la primera y `264647b` las otras dos). Plan de Trabajo de la PPS, Anexo B, «Definición de terminado», puntos 4 y 5.

<a id="u-n1-4"></a>
## U-N1.4 Domain: lo que es verdad del tramo

Marca PPS: esencial (Plan de Trabajo de la PPS, cuerpo: el compromiso incluye el «tramo con superficie»); la variante que rechaza devolviendo un resultado, opcional

**Qué es.** Un tramo del caso de estudio puede llegar por el panel, por la API o, en los Bloques 1 y 2, escrito directo en la base desde QGIS. Esta unidad decide qué tiene que ser cierto de un tramo llegue por donde llegue, lo escribe una sola vez en el proyecto `Domain`, la clase `Tramo`, con las reglas del diccionario de datos v1, y separa lo que esa clase puede garantizar de lo que sólo puede garantizar la base.

**Para quién.** El practicante que escribe el centro del alta del tramo (E1) y deja la fila que usa el alta del bacheo (E2). Los contextos que cambian algo aquí son dos: C4, la superficie, porque el tramo no existe sin ella, y C5, el estado de carga del dato (por ejemplo, el tramo incompleto, que existe sin código) ([T-N1.4.3](#t-n1-4-3)).

**Qué deja.** Escribir la entidad `Tramo` y el código de tramo con las reglas del diccionario v1, ver en verde sus pruebas sin base y ver fallar al compilar el atajo que las saltearía; y decir, para cada regla del tramo, si es invariante, si es del caso de uso o si la sostiene la base. Se comprueba con el punto 2 de la definición de terminado del Plan de Trabajo de la PPS, «regla en la capa de aplicación con pruebas unitarias» (anexos): aquí se cumple para las reglas del dominio, porque `Domain` es la parte de esa capa que no depende de nada, y [U-N1.5](#u-n1-5) lo completa con la del caso de uso. Y con la pregunta de identificación: dada una regla del diccionario, decir dónde vive y por qué.

**Qué hay que saber antes.**
- [U-N1.2](#u-n1-2) (guía 1, «Regla de dependencia y Clean»): `Domain` está en el centro y no referencia a nadie.
- [T-N1.1.3](#t-n1-1-3) (guía 1, «El C# de la arquitectura»): `record`, constructor privado, propiedades con `private set`.
- El diccionario de datos v1 y las historias del caso: se dan hechos en `Caso-De-Estudio.md` (§3 y §4); a traducir el diccionario a tablas se aprende en [T-N2.1.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4), y a escribir historias, en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).
- Qué es una excepción de C# y un bloque `try`/`catch`: lo enseña [T-N1.0.2](#t-n1-0-2) (guía 1, «El C# que el proyecto exige»); lo usa [T-N1.4.4](#t-n1-4-4).
- Correr `dotnet test` y leer su resumen: se da por sabido. Escribir una prueba unitaria no se pide aquí: las pruebas vienen en la carpeta del ejemplo, y se enseñan en [T-N1.5.3](#t-n1-5-3) y en la guía 2, [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2).

**Ejemplo base.** **EJ-N1.12 (AC, con `SALIDA.md`).** Demuestra una entidad con sus reglas adentro: `Tramo` sólo se crea con `Tramo.Crear`, que rechaza lo que no puede existir, nadie de afuera puede cambiar sus datos, y el código de tramo es un objeto de valor que valida su formato. Precondiciones: la carpeta de EJ-N1.11, el esqueleto de [U-N1.2](#u-n1-2), y el SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. Resultado esperado: 25 pruebas en verde (21 de `Domain`) y la falla provocada que no compila, con `CS0200` y `CS1729`. Dónde: `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/` del repositorio de guías, con `README.md` y `SALIDA.md` (corrido el 2026-12-09 con el SDK 10.0.403; revisión `aa7a889`). Las cuatro secciones lo usan: el código completo está en la parte 4 de [T-N1.4.1](#t-n1-4-1).

**Temas.** [T-N1.4.1 Entity, Value Object, regla, invariante](#t-n1-4-1) · [T-N1.4.2 Una regla del dominio vial](#t-n1-4-2) · [T-N1.4.3 Qué regla vive en la base](#t-n1-4-3) · [T-N1.4.4 Excepción o resultado](#t-n1-4-4)

<a id="t-n1-4-1"></a>
### T-N1.4.1 Entity, Value Object, regla, invariante

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.12 (AC, con `SALIDA.md`; ejemplo base del capítulo), EJ-N1.4 (E: capturas con el SDK 10.0.400)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir la clase `Tramo` de modo que ningún código de afuera pueda crear un tramo imposible ni cambiarle los datos sin pasar por sus reglas, y a distinguir la entidad, el objeto de valor y la regla de negocio.

**Qué se necesita.** La carpeta de EJ-N1.11, C# básico y [T-N1.1.3](#t-n1-1-3).

En el esquema que ya conocés, la regla «el destino va después del origen» suele estar en la pantalla, y otra pantalla o un proceso por lotes la puede saltear. Aquí la regla vive en la clase del tramo: el constructor es privado, el único camino para crear un tramo es un método que valida, y las propiedades se leen desde afuera pero sólo se cambian desde adentro. Así, el compilador impide el atajo antes de que el programa corra. Esta sección presenta los cuatro conceptos con que la bibliografía nombra estas piezas y los muestra en el código del caso.

#### 2. Definición

Los nombres de los patrones (*Entity*, *Value Object*, *Business Rule*) vienen de la bibliografía en inglés; la guía los usa en castellano y da el original la primera vez. *Entity* y *Value Object* vienen de DDD (*Domain-Driven Design*, diseño guiado por el dominio), de Evans (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`); *Business Rule*, de Martin, *Clean Architecture* (2017) (`ARQ` §3.2). De DDD se usan aquí sólo esos patrones de clases, y no la división de un sistema grande en partes (que DDD separe las dos cosas como «táctica» y «estratégica» no se verificó en una fuente abierta: SIN VERIFICAR).

**¿Qué es verdad de un tramo en cualquier pantalla y en cualquier vía?**

**Respuesta: en toda vía que pase por la aplicación (el panel, la API, un lote o las pruebas), lo que hace cumplir la entidad `Tramo`, un objeto del negocio con identidad propia y con los métodos que aplican sus reglas.**

Resuelve que la regla se escriba una vez y valga para el panel, la API, las pruebas y cualquier programa que use `Domain`. La identidad es el `Id`: el tramo sigue siendo el mismo aunque cambie su superficie. La guía de arquitectura .NET de Lab-Documentos lo define así: «Objeto del negocio con **identidad** propia (un `Id`) que se conserva aunque cambien sus datos, y con **comportamiento**: métodos que aplican las reglas» (`ARQ`). **Qué no es:** la fila de la tabla. La base guarda el tramo, pero cómo se guarda se declara afuera, en `Infrastructure`, y la entidad no se entera (`ARQ` §5.4, `L1731`; se ve en [T-N2.1.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-1)). Tampoco es el único guardián de las reglas: lo que entra a la base sin pasar por la entidad es de [T-N1.4.3](#t-n1-4-3).

**¿Cómo se representa un dato que vale lo mismo que otro con los mismos datos?**

**Respuesta: con un objeto de valor (*Value Object*), que no tiene identidad y se compara por su contenido.**

Resuelve que el código de tramo `RN99990020` sea un tipo con su regla de formato y no un `string` suelto que cualquiera arma mal. Dos `CodigoDeTramo` con el mismo texto son el mismo código: en C#, un `record` compara «los datos miembro a miembro en lugar de la referencia» (`ARQ`). **Qué no es:** una entidad, porque no tiene `Id` ni vida propia; y tampoco el `enum` `Superficie`, que enumera un conjunto cerrado pero no lleva comportamiento: la misma fuente separa el `enum` («es vocabulario, no comportamiento») del objeto de valor (`ARQ`).

**¿Qué condición seguiría valiendo si el registro de los tramos se llevara en papel?**

**Respuesta: una regla de negocio (*Business Rule*), que el negocio impone por sus propias razones.**

Resuelve qué va en `Domain` y qué no. Es la «prueba del papel»: en una planilla en papel, nadie anotaría un tramo que termina antes de empezar (`ARQ` §3.2). **Qué no es:** una restricción técnica. El largo de una columna o que el número llegue como número en el JSON son reales y hay que cumplirlas, pero las impone la tecnología, y van en la capa de esa tecnología (`ARQ` §3.2, tabla de cuatro preguntas). Si una restricción técnica se repite en `Domain` a propósito, se dice y se da el motivo: es el caso del tope de las progresivas ([T-N1.4.2](#t-n1-4-2)). JSON es el formato de texto en que viajan los datos de un pedido a la API.

**¿Qué regla de negocio se escribe en el método que crea el objeto, y no en el de una acción?**

**Respuesta: una invariante (*Invariant*), la regla de negocio que, si se rompe, deja un objeto que no debería existir.**

Resuelve dónde se escribe la regla: en el método que crea el objeto y en cada método que cambia el dato. La guía de arquitectura pide tres condiciones a la vez: vale toda la vida del objeto, se verifica mirando ese objeto solo y, si se rompe, el objeto no debería existir (`ARQ`). **Qué no es:** una precondición (*Precondition*), que vale sólo antes de una acción y va en el método de esa acción (`ARQ` §3.7). Cuáles reglas del tramo son invariantes y cuál no, en [T-N1.4.3](#t-n1-4-3).

Dos términos de apoyo. **Método de fábrica** (*Factory Method*): un método `static` que es el único camino para crear la clase desde afuera, como `Tramo.Crear` (`ARQ`). **Setter privado**: `{ get; private set; }`, la propiedad se lee desde cualquier lado y se cambia sólo desde adentro de la clase (`ARQ`).

```mermaid
classDiagram
  class Tramo {
    +Guid Id
    +CodigoDeTramo? Codigo
    +Superficie Superficie
    +decimal ProgresivaOrigenKm
    +decimal ProgresivaDestinoKm
    +decimal LongitudKm
    +bool EstaIncompleto
    +Crear(codigo, superficie, origen, destino)$ Tramo
  }
  class CodigoDeTramo {
    <<record>>
    +string Valor
    +string Ruta
    +Crear(valor)$ CodigoDeTramo
  }
  class Superficie {
    <<enumeration>>
    Pavimentada = 1
    NoPavimentada = 2
  }
  Tramo --> CodigoDeTramo : puede faltar
  Tramo --> Superficie
```

El artefacto que deja la sección, `Tramo` con sus reglas, es el que usa la pregunta siguiente: ¿qué regla del diccionario del caso escribe, y cómo se lee del diccionario al código? ([T-N1.4.2](#t-n1-4-2)).

#### 3. Aplicación por escenario

Los escenarios (E1 a E7) y los contextos (C1 a C5) de estas tablas son los del marco de referencia: [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos).

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | `Tramo.Crear` es lo que hace verdadero el alta: un tramo con superficie y progresivas en orden, o ninguno | C4: la superficie es obligatoria; sin elegirla, `Crear` rechaza |
| E2 | El bacheo cuelga de un tramo que ya pasó por estas reglas; el bacheo es otra entidad, con las suyas (EJ-N2.14, en [T-N2.7.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-3)) | — |
| E3 | Lo que QGIS escribe directo en la base no pasa por `Tramo.Crear`: es la razón de [T-N1.4.3](#t-n1-4-3) | C5: el tramo sin código existe, incompleto |
| E4 | Las reglas se prueban sin base: en otra computadora, `dotnet test` las corre igual, con el SDK de `global.json` | — |
| E5, E6 · No aplica | Fuera del compromiso: no agregan reglas al tramo | — |
| E7 | Las reglas del tramo salen del diccionario y de los criterios de la historia HC-2, antes de escribir código | — |

En C1 no cambia el resultado: con B, la regla sale de la historia y del diccionario; con C, de la especificación; la entidad es la misma.

#### 4. Ejemplos concretos

**EJ-N1.12 (AC, con `SALIDA.md`).** Los seis campos están en la apertura del capítulo, como ejemplo base. Se parte de una copia de la carpeta de EJ-N1.11 (cinco proyectos de capa, el panel y las pruebas por capa) con el prefijo cambiado a `EJ-N1.12`, y se suman archivos en `src/EJ-N1.12.Tramos.Domain/` y dos de pruebas, `TramoTests.cs` y `CodigoDeTramoTests.cs`, en `tests/EJ-N1.12.Tramos.Domain.Tests/`. Los de `Domain` son los que se escriben a mano, completos:

```csharp
// src/EJ-N1.12.Tramos.Domain/Superficie.cs
namespace Tramos.Domain;

/// <summary>
/// El tipo de superficie del tramo. Es el dato del tramo que cambia el cálculo (contexto C4).
/// Son los valores del catálogo v1 del caso de estudio (ILUSTRATIVOS: el organismo todavía no dio los suyos).
/// </summary>
public enum Superficie
{
    // Empieza en 1 a propósito: el 0 es el valor por omisión de un enum, y aquí quiere decir
    // «nadie eligió la superficie».
    Pavimentada = 1,
    NoPavimentada = 2,
}
```

```csharp
// src/EJ-N1.12.Tramos.Domain/DomainException.cs
namespace Tramos.Domain;

/// <summary>Se lanza cuando una operación violaría una regla del tramo.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
```

```csharp
// src/EJ-N1.12.Tramos.Domain/CodigoDeTramo.cs
namespace Tramos.Domain;

/// <summary>
/// El código de un tramo: la ruta (prefijo de dos letras y cuatro dígitos) y cuatro dígitos de
/// orden, diez caracteres en total. Por ejemplo, RN99990020 es el tramo 0020 de la ruta RN9999.
/// Es el formato del diccionario de datos v1 del caso de estudio.
/// Es un objeto de valor: no tiene identidad propia, y dos códigos con el mismo texto son iguales.
/// </summary>
public sealed record CodigoDeTramo
{
    private static readonly string[] Prefijos = ["RN", "RH", "RI"];

    public string Valor { get; }

    /// <summary>La ruta a la que pertenece el tramo: los seis primeros caracteres del código.</summary>
    public string Ruta => Valor[..6];

    // Constructor privado: un código sólo se obtiene con Crear, que comprueba el formato.
    private CodigoDeTramo(string valor) => Valor = valor;

    public static CodigoDeTramo Crear(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DomainException("El código de tramo es obligatorio.");

        var limpio = valor.Trim().ToUpperInvariant();
        var formatoValido = limpio.Length == 10
            && Prefijos.Contains(limpio[..2])
            && limpio[2..].All(char.IsAsciiDigit);

        if (!formatoValido)
            throw new DomainException(
                $"El código de tramo «{valor}» no tiene el formato esperado: RN, RH o RI, "
                + "cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).");

        return new CodigoDeTramo(limpio);
    }

    public override string ToString() => Valor;
}
```

```csharp
// src/EJ-N1.12.Tramos.Domain/Tramo.cs
namespace Tramos.Domain;

/// <summary>
/// Un segmento de una ruta entre dos progresivas: la unidad central del caso.
/// Es una entidad: la identifica su Id, no sus datos.
/// </summary>
public class Tramo
{
    public Guid Id { get; private set; }

    /// <summary>
    /// Puede faltar. Un tramo cargado desde QGIS sin código existe igual y queda «incompleto»
    /// hasta que alguien lo completa: por eso el código no es una invariante del tramo.
    /// Que el alta desde la aplicación lo exija es una regla del caso de uso (EJ-N1.13).
    /// </summary>
    public CodigoDeTramo? Codigo { get; private set; }

    public Superficie Superficie { get; private set; }

    /// <summary>Progresiva de origen, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaOrigenKm { get; private set; }

    /// <summary>Progresiva de destino, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaDestinoKm { get; private set; }

    public decimal LongitudKm => ProgresivaDestinoKm - ProgresivaOrigenKm;

    public bool EstaIncompleto => Codigo is null;

    /// <summary>
    /// La progresiva más grande que admite el diccionario de datos v1: precisión 9,3, es decir, hasta
    /// 999.999,999 km. La columna de la base tiene la misma precisión.
    /// </summary>
    public const decimal ProgresivaMaximaKm = 999_999.999m;

    /// <summary>Los decimales de una progresiva: tres, que en kilómetros son un metro (diccionario de datos v1).</summary>
    public const int DecimalesDeLaProgresiva = 3;

    // Constructor privado: la única forma de crear un tramo es Crear, que hace cumplir las reglas.
    private Tramo() { }

    /// <summary>
    /// Crea un tramo. Las reglas de este método son las que, si se rompen, hacen que el tramo
    /// no deba existir en ninguna pantalla ni en ninguna vía de carga.
    /// </summary>
    public static Tramo Crear(
        CodigoDeTramo? codigo,
        Superficie superficie,
        decimal progresivaOrigenKm,
        decimal progresivaDestinoKm)
    {
        if (!Enum.IsDefined(superficie))
            throw new DomainException("La superficie del tramo es obligatoria: pavimentada o no pavimentada.");
        if (progresivaOrigenKm < 0)
            throw new DomainException("La progresiva de origen no puede ser negativa.");
        RevisarPrecision(progresivaOrigenKm, "de origen");
        RevisarPrecision(progresivaDestinoKm, "de destino");
        if (progresivaDestinoKm <= progresivaOrigenKm)
            throw new DomainException("La progresiva de destino tiene que ser mayor que la de origen.");

        return new Tramo
        {
            Id = Guid.NewGuid(),
            Codigo = codigo,
            Superficie = superficie,
            ProgresivaOrigenKm = progresivaOrigenKm,
            ProgresivaDestinoKm = progresivaDestinoKm,
        };
    }

    /// <summary>
    /// La precisión 9,3 del diccionario. Sin esta regla, la base guarda 12.3456 como 12.346 sin avisar,
    /// y rechaza 1000000 con un error que la API devuelve como 500.
    /// </summary>
    private static void RevisarPrecision(decimal progresivaKm, string cual)
    {
        if (progresivaKm > ProgresivaMaximaKm)
            throw new DomainException($"La progresiva {cual} no puede pasar de 999999.999 km.");
        if (decimal.Round(progresivaKm, DecimalesDeLaProgresiva) != progresivaKm)
            throw new DomainException($"La progresiva {cual} admite hasta tres decimales: un metro.");
    }
}
```

El puerto, `src/EJ-N1.12.Tramos.Domain/ITramoRepository.cs`, es la interfaz de tres métodos que se leyó en [T-N1.1.3, parte 4](#t-n1-1-3) (`GetByIdAsync`, `ExistsByCodigoAsync` y `AddAsync`). `ITramoRepository` está en esta carpeta porque `Domain` la declara; por qué se declara en el centro se explica en [T-N1.3.1](#t-n1-3-1), y cómo la usa el alta, en [T-N1.5.2](#t-n1-5-2). Cómo se lee cada regla desde el diccionario está en [T-N1.4.2](#t-n1-4-2). Las pruebas (`TramoTests.cs` y `CodigoDeTramoTests.cs`, veinte casos) se copian de la carpeta del ejemplo.

Sobre el comentario de `RevisarPrecision`: los tres decimales son una regla del negocio (el diccionario mide las progresivas con resolución de un metro, y eso valdría en una planilla en papel). El tope de 999.999,999 km, en cambio, sale del tipo de la columna; el caso lo repite en el dominio para que la API responda 422 con el motivo y no 500 (**criterio de esta guía**; [T-N1.4.2](#t-n1-4-2)). Lo que el comentario dice de la base lo mide la sonda del final de `EJ-N1.12-Entidad-Tramo/SALIDA.md`, sobre una copia de EJ-N3.3 sin la regla: la API responde 500 a `1000000` y 201 a `12.3456`, y la base guarda el tramo con destino `12.346`. El tipo de la columna, solo, da esto (paso S5):

```text
 progresiva_km 
---------------
        12.346
    999999.999
(2 rows)

INSERT 0 2
ERROR:  22003: numeric field overflow
DETAIL:  A field with precision 9, scale 3 must round to an absolute value less than 10^6.
```

Con la regla, los dos pedidos responden 422 y no se escribe nada (`EJ-N3.3-Endpoints-Tramo/SALIDA.md`, paso 6).

Con el SDK instalado, desde la carpeta del ejemplo: `dotnet test EJ-N1.12-Entidad-Tramo.slnx`. Sin instalarlo, desde la raíz del repositorio de guías se abre un contenedor con la imagen fijada, y adentro se escriben las mismas órdenes (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Resultado capturado: `dotnet build` da 0 avisos y 0 errores, y `dotnet test` da 25 pruebas en verde, 21 de ellas en `Domain` (las veinte del tramo y la de la capa, que comprueba que `Domain` sigue sin referenciar a nadie): `Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21` (`SALIDA.md`, paso 2).

**La falla provocada.** Para ver que el atajo no existe, se escribe en el proyecto de pruebas un archivo que intenta los dos:

```csharp
// tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs — se borra después de compilar
namespace Tramos.Domain.Tests;

// Falla provocada: dos atajos que las reglas del tramo no dejan tomar.
public static class Intento
{
    public static void AcortarDesdeAfuera(Tramo tramo) => tramo.ProgresivaDestinoKm = 1m;

    public static Tramo CrearSinReglas() => new Tramo();
}
```

`dotnet build tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj` sale con código 1 y dos errores del compilador (`SALIDA.md`, paso 4; fragmento, con la ruta del archivo recortada):

```text
Intento.cs(6,59): error CS0200: Property or indexer 'Tramo.ProgresivaDestinoKm' cannot be assigned to -- it is read only
Intento.cs(8,49): error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments
```

Cómo leerla: desde otro proyecto, el `private set` se informa como «read only» y el constructor privado como «no hay constructor sin argumentos». Los códigos son los medidos, `CS0200` y `CS1729`, no otros que uno podría esperar por la palabra «privado». Después, `rm tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs` y `dotnet test` vuelve a dar 25 en verde (paso 5).

**EJ-N1.4 (E).** Demuestra lo mismo en otro dominio, el `Producto` del laboratorio de la guía de arquitectura: `L09` compila `Domain` solo, sin dependencias (`Build succeeded.`, 0 errores), y `L10` intenta `producto.Precio = -1m` desde `Application` y falla con `error CS0200: Property or indexer 'Producto.Precio' cannot be assigned to -- it is read only`. Precondiciones: el laboratorio de Lab-Documentos y la imagen `mcr.microsoft.com/dotnet/sdk:10.0` (SDK 10.0.400, digest `sha256:e1ffd2a9…a64c`; la etiqueta se mueve, el digest no). Resultado esperado: el de las capturas. Sirve para ver que el error no es del caso vial: es lo que hace el compilador con cualquier setter privado. Dónde: `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L09-domain.txt` y `L10-setter-privado.txt`, en el repositorio público Lab-Documentos (https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9` (las capturas no cambian desde `203ebd7`; corridas el 2026-09-18 con el SDK 10.0.400, no con el 10.0.403 de las guías).

#### 5. Preguntas guía

- ¿Qué línea de `Tramo` tendrías que cambiar para que otro proyecto pudiera crear un tramo con el destino antes del origen, y qué error del compilador dejaría de aparecer?
  - *Pista:* [T-N1.4.1, parte 4](#t-n1-4-1): el `Tramo` de EJ-N1.12 y «La falla provocada», con los dos errores del compilador.
- Te pasan una clase con todas sus propiedades `{ get; set; }` y las validaciones en el formulario: ¿qué entrada al sistema las saltea, y qué le cambiarías primero?
  - *Pista:* [T-N1.4.1, parte 2](#t-n1-4-1), el bloque «¿Qué es verdad de un tramo en cualquier pantalla y en cualquier vía?», y la primera fila de la parte 6.
- ¿Por qué `CodigoDeTramo` es un `record` y `Tramo` no?
  - *Pista:* [T-N1.4.1, parte 2](#t-n1-4-1): los bloques de la entidad y del objeto de valor, y cómo se compara cada uno.
- ¿Cuándo no aplica? Cuando la clase no tiene ninguna regla que proteger: un catálogo de valores con código y nombre. Ahí no hay invariante, y una clase con propiedades públicas es honesta (`ARQ` §3.5).
  - *Pista:* [T-N1.4.1, parte 2](#t-n1-4-1), el bloque de la invariante y sus tres condiciones.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `public decimal ProgresivaDestinoKm { get; set; }` y la validación en la pantalla | `private set` y la validación en `Tramo.Crear`, único camino para crear |
| El código del tramo como `string` que se valida en cada lugar que lo usa | `CodigoDeTramo`, un objeto de valor que valida una vez al crearse |
| `Superficie` que empieza en 0, y un tramo «pavimentado» que nadie eligió | El `enum` empieza en 1 y `Enum.IsDefined` rechaza el 0 (prueba `Crear_sin_elegir_la_superficie_se_rechaza`) |

**Antipatrones.** La entidad como bolsa de datos con las reglas repartidas en los handlers; validar en el caso de uso y dejar la entidad abierta, con la regla repetida en cada caso de uso (`ARQ` §3.4); quitar el `set` del todo para «endurecer» la propiedad, que deja de guardarse con EF Core (`ARQ` §3.4, captura `V07`).

**Puntos clave.**
- La entidad es lo que es verdad del tramo en toda vía que pase por la aplicación: identidad más reglas. Lo que escribe QGIS, en [T-N1.4.3](#t-n1-4-3).
- El objeto de valor no tiene identidad: se compara por su contenido.
- La regla de negocio pasa la prueba del papel; la invariante, además, vale siempre y se verifica al crear.
- El compilador protege la regla: `CS0200` y `CS1729` son la prueba.

#### 7. Anexo

Plantilla comentada de una entidad con reglas:

```csharp
public class <Entidad>
{
    // ¿Qué la identifica aunque cambien todos sus datos?
    public Guid Id { get; private set; }

    // ¿Qué datos tiene? ¿Puede faltar alguno sin que deje de existir? (si puede, es anulable)
    public <Tipo> <Dato> { get; private set; }

    // ¿Hay algún camino para crearla que no pase por las reglas? (debe responderse «no»)
    private <Entidad>() { }

    // ¿Qué tiene que ser cierto para que exista? Cada «si no…» es un rechazo.
    public static <Entidad> Crear(/* … */) { /* validar, después crear */ }
}
```

**Lista de verificación.**
- [ ] El constructor es privado y hay un solo método de fábrica.
- [ ] Ninguna propiedad tiene `set` público.
- [ ] Cada regla pasa la prueba del papel; las técnicas no están en `Domain`.
- [ ] La falla provocada no compila, y las pruebas sin base están en verde.

**Fuentes.**
- Lab-Documentos (repositorio público, https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`: [`Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md) (`ARQ`), §3.1 a §3.5, §3.7 y §5.4; las capturas `L09` y `L10` de `Examples/Dot-NET-Arquitectura-Lab/capturas/` y `V07` de `Examples/Dot-NET-Arquitectura-Lab/Variantes/capturas/` (SDK 10.0.400, digest `sha256:e1ffd2a9…a64c`).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/` (`README.md` y `SALIDA.md`, 2026-12-09) y `01-Marco-De-Referencia/Caso-De-Estudio.md`.

<a id="t-n1-4-2"></a>
### T-N1.4.2 Una regla del dominio vial

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.12 (ver [T-N1.4.1](#t-n1-4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer una fila del diccionario de datos v1 y decir qué parte es regla del dominio, qué parte es del caso de uso y qué parte de la base, y a encontrar cada una en el código de `Tramo` y `CodigoDeTramo`.

**Qué se necesita.** [T-N1.4.1](#t-n1-4-1) y la tabla del tramo del diccionario (`Caso-De-Estudio.md` §4.3).

Las reglas del tramo no se inventan en el código: salen del diccionario, que el Plan de Trabajo de la PPS pide como entregable («diccionario v1», cuerpo) y contra el cual se rechazan los datos («rechazo de datos inválidos según el diccionario», anexos, en la fila del bacheo, que vale igual para el tramo). En el caso de estudio el diccionario v1 está dado. Su última columna dice dónde valida cada regla el código de la guía 1, y esta sección recorre esa columna para el tramo: el formato del código, el orden y la precisión de las progresivas, y la superficie.

#### 2. Definición

**Pregunta: la de [T-N1.4.1](#t-n1-4-1)**, «¿Qué es verdad de un tramo en cualquier pantalla y en cualquier vía?», aplicada a una fila del diccionario.

**Respuesta: la parte de la fila que el diccionario asigna al dominio, escrita en `Tramo.Crear` o en `CodigoDeTramo.Crear`.**

Resuelve el paso del documento al código: cada regla con un dueño. **Qué no es:** el formato que usa el sistema de referencia del dominio. Que un sistema existente codifique sus tramos de cierta forma es comportamiento de ese sistema, no un requisito del caso; los prefijos `RH` y `RI` se tomaron de allí, sin otro sentido (`Caso-De-Estudio.md` §8). Tampoco es la validación de la forma del pedido en la API: que falte un campo o que la superficie no sea una palabra del catálogo lo rechaza el contrato, con 400, y no llega al dominio ([T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3)).

Un término de apoyo: **precisión 9,3**, un número de hasta 9 dígitos, 3 de ellos decimales; en kilómetros, hasta 999.999,999 km con resolución de un metro (`Caso-De-Estudio.md` §4, «Precisiones»). Las dos mitades tienen dueños distintos. Los tres decimales son del negocio: la progresiva se mide al metro, y eso pasa la prueba del papel. El tope de 999.999,999 km sale del tipo de la columna, una razón técnica que [T-N1.4.1](#t-n1-4-1) deja fuera de `Domain`; el caso lo repite en el dominio para que la API responda 422 con el motivo y no 500 (el 422 de `1000000` está corrido en EJ-N3.3, `SALIDA.md`, paso 6). **Criterio de esta guía**, declarado como la excepción a lo que dice la parte 5 sobre las restricciones técnicas. Por eso las progresivas son `decimal` y no `double`: Microsoft recomienda `decimal` cuando la precisión «is determined by the number of digits to the right of the decimal point», y avisa que 0.1 se representa exacto en `decimal` y en ningún `double` ([Microsoft Learn, *Floating-point numeric types*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types)).

**Del diccionario al código, fila por fila** (tramo, `Caso-De-Estudio.md` §4.3):

| Dato del diccionario | Regla | Dónde la valida el código | En EJ-N1.12 |
| --- | --- | --- | --- |
| Código | Diez caracteres: `RN`, `RH` o `RI`, cuatro dígitos de ruta y cuatro de orden; sin espacios y en mayúsculas | Dominio (formato) | `CodigoDeTramo.Crear`: `Trim().ToUpperInvariant()`, largo 10, prefijo de la lista, dígitos |
| Código | Obligatorio en el alta desde la aplicación; no se repite | Caso de uso; la base (único) | No está aquí: es de [U-N1.5](#u-n1-5) (EJ-N1.13) y de la base |
| Ruta del tramo | Los 6 primeros caracteres del código; la ruta tiene que existir | Caso de uso; la base (clave foránea) | `CodigoDeTramo.Ruta`; que exista, en [U-N1.5](#u-n1-5) |
| Superficie | Un valor del catálogo | Contrato (400); dominio; la base | `Enum.IsDefined(superficie)` en `Tramo.Crear` |
| Progresiva de origen | No negativa; precisión 9,3 | Contrato (obligatoria); dominio | `progresivaOrigenKm < 0`; `RevisarPrecision` |
| Progresiva de destino | Mayor que la de origen; precisión 9,3 | Contrato (obligatoria); dominio | `progresivaDestinoKm <= progresivaOrigenKm`; `RevisarPrecision` |
| Longitud | Destino menos origen; no se carga | Dominio | `LongitudKm`, sin `set` |

La segunda fila es la que más confunde: el código es obligatorio en el alta, pero el tramo puede existir sin él. Por qué, en [T-N1.4.3](#t-n1-4-3).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Los criterios de la historia HC-2 que rechazan `RX12` y el destino menor que el origen salen de estas reglas | C4: la superficie fuera del catálogo se rechaza |
| E2 | El bacheo valida su progresiva contra las del tramo: por eso las del tramo tienen que estar bien | El área y la progresiva del bacheo tienen su propia fila del diccionario (§4.4), con reglas en su entidad |
| E3 | El técnico que escribe en QGIS no pasa por estas reglas: la base sólo sostiene las que tiene ([T-N1.4.3](#t-n1-4-3)) | C5: datos parciales |
| E4 | Las pruebas de las reglas corren sin base, en cualquier computadora | — |
| E5, E6 · No aplica | Fuera del compromiso | — |
| E7 | Leer el diccionario antes de escribir código: la columna «Dónde se valida» reparte el trabajo por capa | — |

En C1, con B la regla sale de la historia y del diccionario; con C, de la especificación, que cita el diccionario. El código y las pruebas son los mismos.

#### 4. Ejemplos concretos

**EJ-N1.12 (ver [T-N1.4.1](#t-n1-4-1)).** De este ejemplo se usan las pruebas de las reglas del diccionario. Corren sin base, con un filtro por nombre (`SALIDA.md`, paso 3):

```bash
dotnet test tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj --no-build \
  --filter "FullyQualifiedName~fuera_de_rango|FullyQualifiedName~decimales|FullyQualifiedName~ceros|FullyQualifiedName~mas_grande|FullyQualifiedName~otro_formato" \
  --logger "console;verbosity=normal"
```

Salida capturada (las líneas de resultado, en el orden en que salieron):

```text
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002") [3 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002A") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX12") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RP99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN999A0020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("") [< 1 ms]
  Passed Crear_con_ceros_de_mas_a_la_derecha_se_acepta [1 ms]
  Passed Crear_con_la_progresiva_mas_grande_y_tres_decimales_se_acepta [< 1 ms]
  Passed Crear_con_mas_de_tres_decimales_se_rechaza("0","12.3456") [< 1 ms]
  Passed Crear_con_mas_de_tres_decimales_se_rechaza("0.0005","12.5") [< 1 ms]
  Passed Crear_con_una_progresiva_fuera_de_rango_se_rechaza("0","1000000") [< 1 ms]
  Passed Crear_con_una_progresiva_fuera_de_rango_se_rechaza("1000000","1000001") [< 1 ms]

Test Run Successful.
Total tests: 13
```

Cómo leerla: cada línea es un valor del diccionario puesto a prueba. `RX12` es el inválido que da el diccionario; `RP99990020` y `RN999A0020` rompen la parte de la ruta; `1000000` pasa del tope 999999.999; `12.3456` y `0.0005` tienen cuatro decimales. Las dos aceptadas muestran el borde: `999999.999` con origen `12.345`, y `12.5000`, que como `decimal` vale lo mismo que `12.5` y pasa, porque `RevisarPrecision` compara el valor con su redondeo a tres decimales. Dónde: `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/SALIDA.md`, paso 3, en el repositorio de guías (revisión `aa7a889`).

#### 5. Preguntas guía

- Tomá la fila «Progresiva de destino» del diccionario: ¿qué línea de `Tramo.Crear` la cumple, y qué prueba la vería fallar si la borrás?
  - *Pista:* la tabla «Del diccionario al código», en [T-N1.4.2, parte 2](#t-n1-4-2), y la salida del paso 3 en la parte 4.
- Un compañero valida el formato del código en el controlador: ¿qué vía de entrada queda sin la regla, y dónde la moverías?
  - *Pista:* el primer bloque de [T-N1.4.1, parte 2](#t-n1-4-1) (las vías que pasan por la aplicación) y el «Qué no es» de [T-N1.4.2, parte 2](#t-n1-4-2).
- ¿Por qué `rn99990020` se acepta y se guarda `RN99990020`, pero la superficie no se pasa a mayúsculas? (`Caso-De-Estudio.md` §4; el 400 de `pavimentada` está corrido en EJ-N3.3, `SALIDA.md`, paso 6)
  - *Pista:* las filas «Código» y «Superficie» de la tabla de [T-N1.4.2, parte 2](#t-n1-4-2): qué hace cada una con lo que llega y quién rechaza.
- ¿Cuándo no aplica? Cuando el dato no tiene regla de negocio, sólo una restricción técnica (el largo de una columna): esa va en la configuración de la base, no en `Domain` ([T-N2.1.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4)). La excepción declarada es el tope de las progresivas, que el caso repite en el dominio para responder 422 (parte 2).
  - *Pista:* el bloque de la regla de negocio («prueba del papel») de [T-N1.4.1, parte 2](#t-n1-4-1), y la precisión 9,3 de [T-N1.4.2, parte 2](#t-n1-4-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El código tiene 10 caracteres» en un `[MaxLength(10)]` del contrato y nada más | El formato completo en `CodigoDeTramo.Crear`; el largo de la columna, además, en la base |
| Progresivas `double`, y un tramo de 12,3456 km que la base redondea sin avisar | `decimal`; los tres decimales del diccionario, comprobados en el dominio, y el tope del tipo repetido allí para responder 422 (criterio de esta guía) |
| Una regla en el código que el diccionario no tiene | Cada regla del código remite a una fila del diccionario; si falta la fila, se pide antes de escribirla |

**Antipatrones.** Copiar el formato del sistema de referencia como si fuera requisito; poner en el dominio lo que el diccionario asigna al caso de uso (que el código no se repita pide mirar los demás tramos); probar sólo el valor válido y no los inválidos que da el diccionario.

**Puntos clave.**
- La columna «Dónde se valida» del diccionario reparte cada regla entre dominio, caso de uso, contrato y base.
- El dominio valida lo que puede saber mirando el tramo solo: formato, orden, precisión, superficie.
- Lo que pide mirar otros datos (código repetido, ruta existente) es del caso de uso.

#### 7. Anexo

Plantilla comentada para pasar una fila del diccionario al código:

| Campo | Pregunta que lo completa |
| --- | --- |
| Dato | ¿Qué dato del diccionario es, y de qué entidad? |
| Regla | ¿Qué dice la fila, con un valor válido y uno inválido? |
| Dueño | ¿Se sabe mirando la entidad sola (dominio), mirando otros datos (caso de uso) o es la forma del pedido (contrato)? |
| Línea | ¿En qué método y en qué línea queda escrita? |
| Prueba | ¿Qué prueba usa el valor inválido del diccionario y la ve rechazar? |

**Lista de verificación.**
- [ ] Cada regla del dominio tiene su fila en el diccionario.
- [ ] El valor inválido de cada fila tiene una prueba que lo rechaza.
- [ ] Lo que pide consultar otros datos no está en la entidad.

**Fuentes.**
- Microsoft Learn, [*Floating-point numeric types*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types), consultado el 2026-12-09.
- Repositorio de guías: `01-Marco-De-Referencia/Caso-De-Estudio.md` §4.3 y §8; `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/SALIDA.md` y `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/SALIDA.md`, paso 6 (2026-12-09).

<a id="t-n1-4-3"></a>
### T-N1.4.3 Qué regla vive en la base

Marca PPS: esencial · Escenarios: E1, E2, E3 · Ejemplos: EJ-N1.12 (ver [T-N1.4.1](#t-n1-4-1)); EJ-N2.7 (AC, guía 1: ver [T-N2.1.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir qué reglas del tramo son invariantes, por qué el código no lo es, y qué parte de las reglas sostiene la base para lo que no pasa por la aplicación.

**Qué se necesita.** [T-N1.4.1](#t-n1-4-1) y [T-N1.4.2](#t-n1-4-2).

En el proyecto, la aplicación no es la única que escribe tramos. El Plan de Trabajo de la PPS da al técnico una cuenta propia de la base con la que, desde QGIS, «da de alta tramos y cambia la geometría y, en tramos, ruta y código» (glosario), y define el «tramo incompleto»: el «dado de alta desde QGIS sin ruta o sin código; la base lo marca así hasta que se completa». En el caso, la ruta sale del código (`Caso-De-Estudio.md` §4.3): por eso `EstaIncompleto` mira sólo el código. Una fila de QGIS con código y sin ruta, o con una ruta que no es la de su código, es un límite de la v1 (`Caso-De-Estudio.md` §8), y en la v1 la base no marca nada: la marca es de los Bloques 1 y 2 ([T-N9.3.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-4)). Por eso el mismo Plan pide pruebas contra la base real, «porque parte de las reglas viven en la base» (cuerpo). Esta sección saca dos consecuencias: el código no es invariante del tramo, y una regla del dominio no protege lo que entra por otra puerta.

#### 2. Definición

**¿Qué regla, si se rompe, hace que el objeto no deba existir?**

**Respuesta: la invariante; en el tramo, las progresivas en orden y con sus tres decimales, y una superficie elegida (el tope de las progresivas lo comprueba `Tramo.Crear`, pero es del tipo, [T-N1.4.2](#t-n1-4-2)); el código no, porque un tramo sin código existe, incompleto.**

Resuelve qué va en `Tramo.Crear` y qué no. Si el tramo sin código existe en el proyecto, exigir el código al crearlo bloquearía un caso legítimo, el tramo que llega desde QGIS. La regla «si hay código, tiene el formato» sí es invariante, y la cumple `CodigoDeTramo.Crear`; la regla «el alta desde la aplicación trae código» es del caso de uso. Es la misma separación que hace la guía de arquitectura con el producto que puede no tener precio todavía: «si hay precio, es mayor a cero» es invariante, y «no se vende sin precio» es la precondición de vender (`ARQ` §3.7, tabla, `L783`). **Qué no es:** una regla obligatoria del alta. Obligatorio en un formulario no quiere decir invariante: el código es obligatorio en el alta y opcional en el tramo (`Caso-De-Estudio.md` §4.3, fila «Código»).

**¿Quién frena una fila que entra a la tabla sin pasar por la aplicación?**

**Respuesta: sólo la base, con las restricciones que tenga declaradas: valores admitidos (`CHECK`), índices únicos y claves foráneas.**

Términos de apoyo: **SQL**, el lenguaje con que se escriben y leen las filas de una base; **`CHECK`**, la restricción que limita los valores de una columna; **índice único**, el que impide dos filas con el mismo valor; **clave foránea**, la columna que tiene que apuntar a una fila que existe en otra tabla; **migración**, el archivo que crea o cambia las tablas, generado desde el código; **`SqlState`**, el código de cinco caracteres con que PostgreSQL informa un error. Se aprenden en [T-N2.1.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4).

Resuelve qué pasa con el tramo que escribe QGIS. **Qué no es:** la entidad. `Tramo.Crear` sólo frena lo que pasa por `Tramo.Crear`, y una fila escrita con SQL no pasa. Tampoco es «todas las reglas del diccionario»: en la versión 1 del caso, la base comprueba que el código no se repita, que la superficie esté en el catálogo, que la ruta exista y los largos, pero no el formato del código, que la ruta sea la de su código, ni las progresivas (`Caso-De-Estudio.md` §8, «Las reglas que no viven en la base»); de las progresivas, el tipo de la columna sólo frena los dígitos enteros de más (abajo). Llevar esas reglas a la base lo decide el capítulo que integra QGIS, en los Bloques 1 y 2 ([T-N9.3.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-4), del complemento de Mapas).

```mermaid
flowchart LR
  P["Panel o API"] --> CU["Caso de uso del alta<br/>(código obligatorio, no repetido, ruta existe)"]
  CU --> D["Tramo.Crear<br/>(invariantes: progresivas, superficie)"]
  D --> B[("Base<br/>CHECK superficie · código único · FK ruta")]
  Q["QGIS, cuenta de técnico"] -->|SQL directo| B
```

Las dos vías llegan a la base; sólo la de arriba pasa por el dominio.

Un dato de la base que conviene conocer: la columna de una progresiva es `numeric(9,3)`. Según la documentación de PostgreSQL, si un valor trae más decimales que la columna, «the system will round the value to the specified number of fractional digits», y si los dígitos enteros pasan de la precisión menos la escala, «an error is raised» ([PostgreSQL 18, *Numeric Types*](https://www.postgresql.org/docs/18/datatype-numeric.html)). Esto no es lo que pone la precisión en el dominio: los tres decimales están allí porque el diccionario mide al metro, y el tope, porque el caso quiere responder 422 y no 500 ([T-N1.4.2](#t-n1-4-2), criterio de esta guía). Lo que muestra es que, para una fila escrita por QGIS, la base redondea los decimales de más sin avisar y rechaza los enteros de más; el comportamiento sale de la documentación (`Caso-De-Estudio.md` §8), y la sonda de `EJ-N1.12-Entidad-Tramo/SALIDA.md` lo confirma: `12.3456` vuelve como `12.346`, y `1000000` da el error `22003` (paso S5).

El artefacto que deja la sección, la tabla de reglas por vía (parte 7), es el que usa la pregunta siguiente: cuando el dominio rechaza, ¿cómo se lo dice a quien lo llamó? ([T-N1.4.4](#t-n1-4-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta por la aplicación pasa por el caso de uso, el dominio y la base: tres defensas para el código | C4: la superficie la frenan el dominio y la base |
| E2 | El bacheo pide que su tramo exista (clave foránea); su área y su progresiva no las comprueba la base en la v1 | — |
| E3 | La cuenta de técnico escribe directo: sólo valen las restricciones de la base | C5: el tramo incompleto es un estado legítimo, no un error |
| E4 | Las restricciones viajan en la migración: en otra computadora, la base se crea con las mismas | — |
| E5, E6 · No aplica | Fuera del compromiso | — |
| E7 | Antes de codificar, decidir qué regla lleva la base, porque QGIS la necesita | — |

#### 4. Ejemplos concretos

**EJ-N1.12 (ver [T-N1.4.1](#t-n1-4-1)).** Usa de él dos líneas de `Tramo`, `CodigoDeTramo? Codigo` y `EstaIncompleto => Codigo is null`, y la prueba `Crear_sin_codigo_da_un_tramo_incompleto`, que crea un tramo con `Tramo.Crear(null, Superficie.NoPavimentada, 0m, 3m)` y comprueba que queda incompleto. Está entre las 21 pruebas en verde de `Domain` (`SALIDA.md`, paso 2).

**EJ-N2.7 (AC, guía 1: ver [T-N2.1.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4)).** Demuestra qué restricciones tiene la base del tramo y que frena una fila escrita con SQL sin pasar por `Tramo.Crear`. Precondiciones: la base PostgreSQL con PostGIS del complemento de Entorno y la primera migración, que se enseñan en los capítulos de EF Core. Resultado esperado: el de su `SALIDA.md`. De ella se usan dos cosas. El SQL de la tabla que genera la migración (paso 12; fragmento: falta el índice `IX_Tramos_RutaCodigo`, que no es una regla):

```text
CREATE TABLE "Tramos" (
    "Id" uuid NOT NULL,
    "Codigo" character varying(10),
    "Superficie" integer NOT NULL,
    "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
    "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
    "RutaCodigo" character varying(6),
    CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
    CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2)),
    CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
```

Cómo leerlo: `Codigo` y `RutaCodigo` admiten nulo, como el tramo incompleto; la superficie tiene su `CHECK`; el código, su índice único; la ruta, su clave foránea. Sobre las progresivas no hay ninguna restricción declarada, y lo que hace el tipo `numeric(9,3)` cambia según la regla: el orden no lo frena; un valor con más dígitos enteros lo rechaza con error, y uno con más decimales lo redondea sin avisar (documentación de PostgreSQL, parte 2; medido en la sonda de EJ-N1.12, paso S5). Y la falla provocada (paso 17): una fila con superficie 9 escrita con SQL, como lo haría QGIS, la rechaza la base:

```text
Superficie 9: SqlState 23514, restricción CK_Tramos_Superficie: new row for relation "Tramos" violates check constraint "CK_Tramos_Superficie"
```

Dónde: `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md`, segunda parte, pasos 12 y 17, en el repositorio de guías (corrido el 2026-12-09 con `postgis/postgis:18-3.7` y el SDK 10.0.403; revisión `aa7a889`). Una fila escrita por SQL con el destino antes del origen no se corrió: por el script, la base no tiene con qué rechazarla, y `Caso-De-Estudio.md` §8 lo declara como límite de la v1 (SIN VERIFICAR como corrida).

#### 5. Preguntas guía

- ¿Qué regla del tramo frenaría la base si el técnico escribe desde QGIS un tramo con superficie 9? ¿Y uno con el destino antes del origen?
  - *Pista:* [T-N1.4.3, parte 4](#t-n1-4-3): el SQL de EJ-N2.7 y su falla provocada; y la tabla de reglas por vía de la parte 7.
- Te proponen exigir el código en `Tramo.Crear` «para que nunca falte»: ¿qué vía deja de poder cargar un tramo, y qué dice el Plan de Trabajo de ese tramo?
  - *Pista:* la apertura de [T-N1.4.3](#t-n1-4-3), con el tramo incompleto del Plan, y el primer bloque de su parte 2.
- ¿Qué tendría que cambiar en la migración para que la base también sostenga el orden de las progresivas, y qué capítulo lo decide?
  - *Pista:* [T-N1.4.3, parte 2](#t-n1-4-3): los términos de apoyo (`CHECK`, migración) y el final del bloque «¿Quién frena una fila que entra a la tabla sin pasar por la aplicación?».
- ¿Cuándo no aplica? Cuando sólo la aplicación escribe en la base: entonces la base no es una segunda puerta, y sus restricciones son un respaldo, no la única defensa.
  - *Pista:* [T-N1.4.3, parte 2](#t-n1-4-3), el bloque «¿Quién frena una fila…?» y el diagrama de las dos vías.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El código es obligatorio» en `Tramo.Crear`, y QGIS no puede cargar un tramo incompleto | El código, anulable en el tramo; obligatorio sólo en el caso de uso del alta |
| «La regla está en el dominio, así que está garantizada» | «Está garantizada para lo que pasa por `Tramo.Crear`; para lo que escribe QGIS, sólo lo que tiene la base» |
| Las reglas de la base sin una lista | La lista de lo que la base sí y no comprueba, como en `Caso-De-Estudio.md` §8 |

**Antipatrones.** Tratar como invariante todo lo obligatorio de un formulario; creer que el dominio protege una tabla que otro programa escribe; esconder el tramo incompleto con un código inventado, que ocupa el índice único y parece completo.

**Puntos clave.**
- La invariante decide si el objeto puede existir; el código del tramo no la cumple, porque el tramo incompleto existe.
- Lo que entra por SQL sólo lo frena la base, y la base sólo frena lo que tiene declarado.
- En la v1, la base no comprueba el formato del código, ni el orden ni los decimales de las progresivas: es un límite declarado.

#### 7. Anexo

Plantilla comentada de la tabla de reglas por vía, una fila por regla del diccionario:

| Regla | ¿Invariante? | Dominio | Caso de uso | Base | ¿La frena si entra por QGIS? |
| --- | --- | --- | --- | --- | --- |
| ¿Qué dice la fila? | ¿Vale siempre, mirando el objeto solo? | ¿En qué método? | ¿Pide mirar otros datos? | ¿Qué restricción la declara? | Sólo si la columna «Base» no está vacía |

Completada para el tramo con lo que muestran EJ-N1.12 y el script de EJ-N2.7: superficie (sí · `Tramo.Crear` · — · `CK_Tramos_Superficie` · sí); progresivas en orden (sí · `Tramo.Crear` · — · ninguna · no); decimales de las progresivas (sí · `Tramo.Crear` · — · el tipo `numeric(9,3)` redondea sin avisar · no, la fila entra redondeada); tope de las progresivas (no, es del tipo; el dominio lo repite por criterio · `Tramo.Crear` · — · el tipo `numeric(9,3)`, con error · sí, con el error 22003, medido en la sonda de EJ-N1.12); formato del código (sí, si hay código · `CodigoDeTramo.Crear` · — · ninguna · no); código no repetido (no · — · alta · `IX_Tramos_Codigo` · sí); la ruta existe (no · — · alta · `FK_Tramos_Rutas_RutaCodigo` · sí).

**Lista de verificación.**
- [ ] Cada regla tiene su fila y su respuesta a «¿la frena si entra por QGIS?».
- [ ] Lo que la base no comprueba está declarado como límite.
- [ ] El tramo incompleto se puede crear y se reconoce (`EstaIncompleto`).

**Fuentes.**
- PostgreSQL, [*Numeric Types*](https://www.postgresql.org/docs/18/datatype-numeric.html), versión 18, consultado el 2026-12-09.
- Lab-Documentos, revisión `19fa5b9`: [`ARQ`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md) §3.7.
- Repositorio de guías: `01-Marco-De-Referencia/Caso-De-Estudio.md` §4.3 y §8; `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/SALIDA.md` y `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md` (2026-12-09).

<a id="t-n1-4-4"></a>
### T-N1.4.4 Excepción o resultado

Marca PPS: esencial; la variante que devuelve un resultado, opcional · Escenarios: E1, E2 · Ejemplos: EJ-N1.12 (ver [T-N1.4.1](#t-n1-4-1)); EJ-N3.3 (AC, guía 1: ver [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** A elegir cómo dice el dominio «no»: lanzando una excepción o devolviendo un resultado, con cuatro preguntas para decidir.

**Qué se necesita.** [T-N1.4.1](#t-n1-4-1). Qué es una excepción de C# y un bloque `try`/`catch` lo enseña [T-N1.0.2](#t-n1-0-2), como dice la apertura del capítulo; el inventario de [T-N1.0.1](#t-n1-0-1) registra dónde aparecen.

Cuando `Tramo.Crear` recibe un destino antes del origen tiene que avisarle a quien lo llamó. En los ejemplos de la guía lanza una `DomainException`, el caso de uso la deja pasar y el controlador de la API la traduce a una respuesta 422. La otra forma es que `Crear` devuelva un valor que diga «rechazado, por tal motivo», y que quien llama lo lea. Las dos son legítimas; esta sección da el criterio para elegir y muestra lo que cuesta cada una, medido en el laboratorio de la guía de arquitectura.

#### 2. Definición

**Pregunta: la de [T-N1.4.1](#t-n1-4-1)**, «¿Qué es verdad de un tramo en cualquier pantalla y en cualquier vía?», del lado de lo que no lo es: cómo se rechaza.

**Respuesta: el rechazo se lanza si señala algo que no debería pasar, y se devuelve como resultado si es esperable por la entrada que llega de afuera; es el punto de partida de la guía de arquitectura, construido sobre Fowler, y lo que decide es la cuenta de sus cuatro preguntas.**

Resuelve quién se entera del rechazo y cómo. La guía de arquitectura lo dice así: «si el rechazo es esperable por la entrada que llega, se devuelve como valor; si señala un defecto de programación del llamador, se lanza» (`ARQ` §3.8), y cita a Fowler: «if a failure is expected behavior, then you shouldn't be using exceptions», con la salvedad de que la excepción sigue siendo apropiada para datos «that you expect to have already been validated earlier in processing». **Qué no es:** la respuesta HTTP. El 422 o el 400 los elige el borde, la API, cuando traduce el rechazo ([T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3)); el dominio no sabe de HTTP. Tampoco es una notificación (*Notification*), el objeto que junta todos los motivos de una vez: un resultado con un solo motivo se queda corto en un alta de cinco campos (`ARQ` §3.8).

Las cuatro preguntas de la guía de arquitectura (`ARQ` §3.8), aplicadas al alta del tramo:

| # | Pregunta | En el alta del tramo |
| --- | --- | --- |
| 1 | ¿El rechazo es esperable por la entrada que llega de afuera? | Sí: lo que se carga en el panel o en la API puede venir mal |
| 2 | ¿La persona necesita ver todos los motivos a la vez? | En un formulario, convendría; hoy el dominio informa el primero que encuentra |
| 3 | ¿El llamador hace algo distinto según el motivo? | No: la historia HC-2 pide que el sistema rechace y «dice cuál es el formato esperado», y ninguna historia pide un camino distinto por motivo |
| 4 | ¿El motivo cruza un borde sin texto de presentación? | No: lo que la HC-2 pide mostrar es el motivo en palabras, para quien carga |

La guía de arquitectura dice que dos o más síes inclinan al resultado y que, sin razones fuertes, la excepción «es menos ceremonia y está bien». El alta del tramo da un sí claro y uno a medias; el controlador de EJ-N3.3, que traduce toda `DomainException` a 422, es la consecuencia de la decisión, no su razón. **Criterio de esta guía:** los ejemplos lanzan, porque hay un rechazo por pedido y nadie ramifica por el motivo; si el panel tuviera que mostrar todos los motivos juntos (pregunta 2), el cambio sería a una notificación, no a un resultado de un solo motivo.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta rechazada llega al panel o a quien llama a la API como 422 con el mensaje del dominio | C4: «La superficie del tramo es obligatoria…» es uno de esos mensajes |
| E2 | El bacheo rechaza igual, con `DomainException` (EJ-N2.14) | — |
| E3 | No aplica: lo que escribe QGIS no pasa por el dominio; el rechazo, si lo hay, es un error de la base | — |
| E4, E5, E6 · No aplica | No cambian cómo se rechaza | — |
| E7 | Decidir, antes de codificar, si un formulario necesita todos los motivos a la vez | — |

En C1 no hay diferencia: la forma del rechazo la fija la arquitectura, no el método.

#### 4. Ejemplos concretos

**EJ-N1.12 (ver [T-N1.4.1](#t-n1-4-1)).** Usa la forma que lanza: cada regla de `Tramo.Crear` y de `CodigoDeTramo.Crear` termina en `throw new DomainException(…)`, y las pruebas lo comprueban con `Assert.Throws<DomainException>` (por ejemplo, `Crear_con_el_destino_antes_del_origen_se_rechaza`, en verde, `SALIDA.md`, paso 2). La forma que devuelve un resultado no está construida en la cadena de ejemplos del caso.

**EJ-N3.3 (AC, guía 1: ver [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3)).** Muestra adónde llega la excepción: el controlador la captura y responde 422 con un `ProblemDetails` (el formato estándar de una respuesta de error HTTP en ASP.NET Core; se ve en [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3)), el `Message` en `detail`. Su `SALIDA.md`, paso 6, captura el 422 para el formato (`RX12`), las progresivas al revés, `1000000` y `12.3456`, que salen de `Tramo.Crear` y `CodigoDeTramo.Crear` sin cambios. Dónde: `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/SALIDA.md`, en el repositorio de guías (revisión `b2428a1`).

**La variante que devuelve un resultado (opcional).** El laboratorio de la guía de arquitectura compila el mismo `Producto` de las dos maneras y mide el par (`Variantes/FabricaYResultado/`). Precondiciones: Lab-Documentos y la imagen `mcr.microsoft.com/dotnet/sdk:10.0` (SDK 10.0.400, digest `sha256:e1ffd2a9…a64c`). La captura `V06-rechazos.txt` muestra, para el mismo pedido:

```text
   Create("", 3500) por excepción: DomainException: El nombre es obligatorio.
   Create("", 3500) por resultado: Aplicado = False, Codigo = NOMBRE_REQUERIDO
```

y el costo de un millón de rechazos en Release (la compilación optimizada, la que se publica):

```text
   por excepción:    4,559.2 ms     296.0 bytes por rechazo
   por resultado:       30.8 ms       0.0 bytes por rechazo
   factor: 148x a favor del resultado
   un millón de altas VÁLIDAS:      764.2 ms contra      848.1 ms
```

Cómo leerla: el resultado es mucho más barato cuando se rechaza en masa, y cuesta del mismo orden cuando todo es válido. La guía de arquitectura saca la consecuencia para una API: «en una API con un rechazo por petición, 4,6 µs no deciden nada y la elección es de diseño» (`ARQ`). La misma captura muestra el costo del otro lado: «El resultado se puede ignorar; la excepción no». Una línea que descarta el resultado compila sin avisos, y el rechazo por excepción sin `try`/`catch` corta el programa. Dónde: `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/Variantes/FabricaYResultado/` y `Variantes/capturas/V06-rechazos.txt`, repositorio público Lab-Documentos, revisión `19fa5b9` (corrida el 2026-09-21, SDK 10.0.400).

El artefacto que deja la sección, la decisión escrita con las cuatro respuestas, es el que usa la pregunta siguiente: ¿quién llama a `Tramo.Crear` en el alta, y qué pide antes de llamarlo? ([U-N1.5](#u-n1-5)).

#### 5. Preguntas guía

- Si el panel tuviera que mostrar a la vez «código mal formado» y «destino antes del origen», ¿qué cambiarías en `Tramo.Crear`, y por qué un resultado con un solo código no alcanza?
  - *Pista:* [T-N1.4.4, parte 2](#t-n1-4-4): la pregunta 2 de la tabla y el «Criterio de esta guía» que la sigue.
- Leé un `catch (Exception)` que devuelve 500 para todo: ¿qué rechazo del dominio queda disfrazado de error del servidor?
  - *Pista:* [T-N1.4.4, parte 4](#t-n1-4-4): EJ-N3.3, adónde llega la excepción y qué responde el controlador; y el «Qué no es» de la parte 2.
- ¿Qué pasa con un resultado de rechazo que nadie lee, y con una excepción que nadie captura?
  - *Pista:* [T-N1.4.4, parte 4](#t-n1-4-4), el «Cómo leerla» de la variante que devuelve un resultado.
- ¿Cuándo no aplica? Cuando la entrada ya llega validada y un rechazo sería un error de programación: ahí se lanza sin discutir (`ARQ` §3.8).
  - *Pista:* [T-N1.4.4, parte 2](#t-n1-4-4): la cita de Fowler y su salvedad.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `throw new Exception("error")` para una regla del tramo | `DomainException` con un mensaje que entiende quien carga |
| Un resultado de rechazo que el llamador descarta sin mirar | Si se devuelve, el llamador lo lee siempre; si no hay garantía, se lanza |
| El dominio devuelve «422» | El dominio dice qué regla se rompió; el borde elige el código HTTP |

**Antipatrones.** Mezclar las dos formas en una misma entidad sin criterio; usar excepciones para la lógica de control dentro de un lote grande, donde el costo medido sí pesa; capturar la excepción de dominio en el caso de uso para «arreglarla» en silencio.

**Puntos clave.**
- Se lanza lo que no debería pasar; se devuelve lo esperable que el llamador va a tratar.
- Los ejemplos lanzan `DomainException`, y la API la traduce a 422.
- Un resultado se puede ignorar; una excepción, no.
- Para mostrar todos los motivos juntos hace falta una notificación, no un resultado de un motivo.

#### 7. Anexo

Las cuatro preguntas, como plantilla para decidir en otra entidad:

| Pregunta | Sí / No | Comentario |
| --- | --- | --- |
| ¿El rechazo es esperable por la entrada de afuera? | | ¿Quién carga el dato, y puede equivocarse? |
| ¿Hacen falta todos los motivos a la vez? | | Si sí, notificación |
| ¿El llamador ramifica según el motivo? | | ¿Qué hace distinto con cada uno? |
| ¿El motivo cruza un borde sin texto? | | ¿Viaja un código o un mensaje? |
| Decisión | | Dos o más síes: resultado; si no, excepción (`ARQ` §3.8) |

**Lista de verificación.**
- [ ] Cada regla rechaza con un tipo propio del dominio, no con `Exception`.
- [ ] La decisión está escrita, con las cuatro respuestas.
- [ ] El borde traduce el rechazo a HTTP; el dominio no conoce códigos HTTP.

**Fuentes.**
- Lab-Documentos, revisión `19fa5b9`: [`ARQ`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md) §3.8 y `Examples/Dot-NET-Arquitectura-Lab/Variantes/capturas/V06-rechazos.txt`.
- Fowler, M. (2014). [*Replacing Throwing Exceptions with Notification in Validations*](https://martinfowler.com/articles/replaceThrowWithNotification.html), citado en `ARQ` §3.8.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/SALIDA.md` y `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/SALIDA.md` (2026-12-09).

<a id="u-n1-5"></a>
## U-N1.5 Application: caso de uso y prueba

Marca PPS: esencial (la salvedad de Martin 2017, en T-N1.5.2, opcional)

**Qué es.** La persona de carga quiere dar de alta un tramo (historia HC-2 del caso de estudio). [U-N1.4](#u-n1-4) dejó el `Tramo` con las reglas que valen siempre. Falta el lugar donde vive la intención, «dar de alta», con las reglas que necesitan preguntar afuera del tramo: si la ruta existe y si el código está libre. Falta también una manera de comprobar esas reglas sin levantar la base ni la pantalla. Esta unidad enseña las dos cosas, y después repite la intención con dos entidades, el bacheo sobre un tramo (HC-5). La prueba aparece aquí sólo para mostrar **que** la regla se prueba sin base. **Cómo** se escribe una prueba unitaria y cómo se elige un doble, lo enseña la guía 2, en [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2).

**Para quién.** El practicante que construye la porción A del compromiso, el tramo con superficie (escenario E1, etapa I2), y después la porción del bacheo con catálogo (E2, etapa I3). Lo hace como persona de carga, con el método tradicional (B) o con SDD (C): el resultado es el mismo (contexto C1). También quien llega con la pregunta «¿Cómo diseño la capa de aplicación?» (CON-1), que entra por aquí.

**Qué deja.** Escribir el caso de uso `AltaDeTramo`, con su command, su handler y sus puertos, y siete pruebas que lo ejercitan sin base; ver una de ellas en rojo al quitar una regla y en verde al reponerla. Se comprueba de dos maneras. Una es reproducir los pasos 2 a 4 de la salida de EJ-N1.13. La otra es el punto 2 de la definición de terminado del Plan de Trabajo de la PPS: «regla en la capa de aplicación con pruebas unitarias». Ver la prueba en rojo antes que en verde no lo pide esa definición: es criterio de esta guía.

**Qué hay que saber antes.**
- [U-N1.3](#u-n1-3) (esta guía, «Inversión e inyección de dependencias»): la interfaz se declara adentro, la implementación vive afuera y la clase recibe lo que necesita por su constructor.
- [U-N1.4](#u-n1-4) (esta guía, «Domain»): `Tramo`, `CodigoDeTramo`, `Superficie` y `DomainException`, de EJ-N1.12.
- [U-N1.0](#u-n1-0) (esta guía): `record`, `async`/`await` y `Task`.
- Las historias HC-2 y HC-5, con sus criterios: se dan hechas en `Caso-De-Estudio.md` §3.2. Cómo se escriben se aprende en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).
- Correr una orden en una terminal y abrir un contenedor con el SDK: [T-N1.1.2](#t-n1-1-2) y el complemento de Entorno, [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2).

**Temas.** [T-N1.5.1 Caso de uso, command, query, handler](#t-n1-5-1) · [T-N1.5.2 Repositorio como puerto](#t-n1-5-2) · [T-N1.5.3 Probar la regla sin base](#t-n1-5-3) · [T-N1.5.4 Caso de uso con dos entidades](#t-n1-5-4)

<a id="t-n1-5-1"></a>
### T-N1.5.1 Caso de uso, command, query, handler

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.13 (AC; construido y corrido el 2026-12-09, con `SALIDA.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A poner lo que el usuario quiere hacer en clases propias de `Application`: un command con los datos del pedido y un handler con los pasos. Y a decidir qué regla va en el handler y cuál en la entidad.

**Qué se necesita.** [U-N1.3](#u-n1-3), [U-N1.4](#u-n1-4) y la historia HC-2 de `Caso-De-Estudio.md`.

Hasta aquí el tramo sabe qué es verdad de sí mismo: que la progresiva de destino es mayor que la de origen, por ejemplo. Pero nadie dice todavía qué pasa cuando alguien **pide** un alta: dónde se arma el tramo, a quién se le pregunta si la ruta existe, cuándo queda guardado. Si eso se escribe en el endpoint de la API, el panel tiene que repetirlo, y al revés. Esta sección le da a esa intención una clase propia en `Application`, que la API y el panel llaman por igual. El resultado, `AltaDeTramo`, es lo que usan las tres secciones siguientes.

#### 2. Definición

`Application` es el proyecto `Tramos.Application` del esqueleto ([U-N1.2](#u-n1-2), EJ-N1.11). Referencia sólo a `Domain`, y una prueba lo comprueba en cada corrida (`ReferenciasDeApplicationTests`).

**¿Qué quiere hacer el usuario de carga?**

**Respuesta: un caso de uso, una intención concreta del usuario escrita como una unidad de código que orquesta los pasos y les deja las reglas del tramo a las entidades.**

Resuelve dónde vive el «dar de alta un tramo»: en un solo lugar, el mismo para la API y para el panel. Eso pide el Plan de Trabajo de la PPS: «reglas de negocio escritas una vez en el centro, probadas sin base ni pantalla, compartidas por panel y API». El laboratorio de la guía de arquitectura lo define como «Una intención concreta del usuario o del sistema […] implementada como una unidad de código. Orquesta: obtiene *Entities*, les pide que apliquen sus reglas y guarda el resultado» (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`, §4.1). Martin le da su lugar en el círculo de los casos de uso: «The software in this layer contains application specific business rules» ([Martin, 2012](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)). **Qué no es:** el endpoint ni la página. Ellos reciben el pedido y llaman al caso de uso, pero no deciden nada: el controlador «traduce entre contrato y mensajes, y delega en los handlers» (`ARQ` §5.1, L1610; [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1)). Tampoco es la entidad. `Tramo.Crear` dice qué es verdad de **todo** tramo, venga de donde venga; el caso de uso dice qué hace falta para **este** pedido.

**¿El pedido cambia algo, o sólo pide datos?**

**Respuesta: si cambia algo es un command; si sólo pide datos, una query. Los dos son mensajes: un `record` con los datos del pedido y nada más.**

Resuelve separar el *qué* se pide del *cómo* se hace. Un `record` es un tipo de C# pensado para llevar datos: se compara por sus valores y no se modifica después de creado ([U-N1.0](#u-n1-0)). El command se nombra con verbo y sustantivo, `AltaDeTramoCommand`, y «Lleva **solo lo que decide quien pide**»: no trae el `Id`, que lo pone `Tramo.Crear` (`ARQ` §4.3). La query del caso es `ObtenerTramoPorIdQuery`, de EJ-N3.16, y se ve en [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5). **Qué no es:** CQRS. Usar mensajes command y query sobre el mismo modelo no es separar un modelo de escritura de otro de lectura: «Llamar CQRS a eso induce a creer que se adoptó un patrón que no se adoptó» (`ARQ` §4.8).

**¿Qué clase recibe ese mensaje y ejecuta sus pasos, y con qué ayuda?**

**Respuesta: el handler, que recibe sus dependencias por el constructor y tiene un único método público, `Handle`.**

Resuelve quién hace el trabajo: el handler busca, pregunta, delega en las entidades, guarda y devuelve. Lo crea el contenedor de dependencias, no quien pide ([U-N1.10](#u-n1-10)). **Qué no es:** un servicio con muchas operaciones. «un Handler es un método del servicio convertido en clase» (`ARQ` §4.3). Tampoco necesita una biblioteca mediadora como MediatR: «Un handler es una clase que el contenedor de dependencias inyecta; una biblioteca mediadora es opcional» (`ARQ` §4.9).

**Qué regla va en el handler.** El laboratorio dice que el handler «No decide reglas; orquesta» (`ARQ` §4.1). Pero hay reglas que el tramo no puede verificar solo, porque piden datos que no tiene: ¿existe la ruta `RN9999`?, ¿hay otro tramo con este código? Esas son del alta, y van en el handler, que pregunta por un puerto ([T-N1.5.2](#t-n1-5-2)). El laboratorio lo hace igual con su extensión 2a, «La única regla que el *Use Case* decide: la que necesita un identificador de afuera» (`ARQ` §4.10). Las reglas que sólo piden los datos del tramo (progresivas, superficie, precisión) siguen en `Tramo.Crear`. Hay un caso fino: el código del tramo. Desde la aplicación es obligatorio, pero un tramo cargado desde QGIS puede no tenerlo y existe igual, «incompleto» ([T-N1.4.3](#t-n1-4-3)). Por eso `Tramo.Crear` acepta un código nulo y es el alta la que lo exige, llamando a `CodigoDeTramo.Crear`.

```mermaid
flowchart LR
  P["API o panel"] -->|"arma el command"| C["AltaDeTramoCommand<br/>(datos)"]
  C --> H["AltaDeTramoHandler<br/>(pasos)"]
  H -->|"Crear: reglas del tramo"| T["Tramo<br/>(Domain)"]
  H -->|"¿existe la ruta?"| R1["IConsultaDeRutas"]
  H -->|"¿código libre? guardar"| R2["ITramoRepository"]
  H -->|"confirmar una vez"| U["IUnidadDeTrabajo"]
```

El artefacto que deja esta sección es un handler que pregunta, guarda y confirma, y no sabe qué base hay detrás. Eso abre la pregunta siguiente, que es la de [T-N1.3.1](#t-n1-3-1): ¿cómo guarda el dominio un tramo si no puede nombrar la base? ([T-N1.5.2](#t-n1-5-2)).

#### 3. Aplicación por escenario

Los escenarios (E1 a E7) y los contextos (C1 a C5) de estas tablas son los del marco de referencia: [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos).

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | `AltaDeTramo` es el alta del tramo con superficie: HC-2 entera, salvo la consulta | C4: la superficie entra en el command y la valida `Tramo.Crear`. C5: desde la aplicación el código es obligatorio; el tramo incompleto sólo llega desde QGIS |
| E2 | El alta del bacheo es otro caso de uso con la misma forma, sobre un tramo que ya existe ([T-N1.5.4](#t-n1-5-4)) | — |
| E3 | QGIS escribe directo en la base y **no pasa por el caso de uso**: sus reglas no lo alcanzan. Por eso parte de las reglas vive también en la base ([T-N1.4.3](#t-n1-4-3)) | C5: el tramo incompleto |
| E4 | El caso de uso viaja en el repositorio y sus pruebas corren en otra computadora sin base | — |
| E5, E6 | No aplica: son de la extensión opcional y no tienen caso de uso en el compromiso | — |
| E7 | Cada historia «dado, cuando, entonces» se vuelve un caso de uso, y cada criterio, una regla del alta o de la entidad | C1, abajo |

En C1, la arquitectura y el resultado son los mismos. Con B, el practicante parte la historia en tareas por capa y escribe el command y el handler. Con C, la historia se vuelve una especificación con criterios, y el código lo propone un asistente. El caso de uso tiene que quedar igual de delgado en los dos (el temario de las guías). La comparación es EJ-N1.16 ([T-N1.5.4](#t-n1-5-4)).

#### 4. Ejemplos concretos

**EJ-N1.13 (AC; construido y corrido el 2026-12-09).** Demuestra el caso de uso `AltaDeTramo`. Recibe un command, pregunta por puertos si la ruta existe y si el código está libre, crea el tramo con sus reglas, lo guarda y confirma una sola vez. Precondiciones: Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, o el SDK que fija `global.json` (10.0.403); red para el primer restore; el repositorio de guías clonado. Resultado esperado: compila con 0 avisos y 0 errores, y las 32 pruebas de la solución pasan. Dónde: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/`, con `README.md` y `SALIDA.md` (corrida del 2026-12-09, 03:27). Los datos son los del conjunto de ejemplo del caso: las rutas `RN9999`, `RN9998` y `RH0001` existen, `RN1234` no. Son ILUSTRATIVO.

La carpeta es la solución completa en este paso: una copia de EJ-N1.12 a la que se suma el alta, sólo en `Application` y en sus pruebas. Los dos archivos de esta sección se escriben a mano:

```csharp
// src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoCommand.cs
using Tramos.Domain;

namespace Tramos.Application.AltaDeTramo;

/// <summary>Lo que la persona de carga quiere hacer: dar de alta un tramo, con estos datos.</summary>
public record AltaDeTramoCommand(
    string Codigo,
    Superficie Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm);
```

```csharp
// src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
using Tramos.Domain;

namespace Tramos.Application.AltaDeTramo;

/// <summary>
/// El caso de uso del alta de un tramo desde la aplicación (escenario E1).
/// Las reglas que hacen que un tramo pueda existir están en Tramo.Crear; aquí van las del alta.
/// </summary>
public class AltaDeTramoHandler
{
    private readonly ITramoRepository _repository;
    private readonly IConsultaDeRutas _rutas;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public AltaDeTramoHandler(ITramoRepository repository, IConsultaDeRutas rutas, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repository = repository;
        _rutas = rutas;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<Guid> Handle(AltaDeTramoCommand command, CancellationToken ct = default)
    {
        // Desde la aplicación el código es obligatorio: un tramo incompleto sólo llega desde QGIS.
        var codigo = CodigoDeTramo.Crear(command.Codigo);

        // Regla del alta: el tramo pertenece a una ruta que ya existe. Se le pregunta al puerto, no a la base.
        if (!await _rutas.ExisteAsync(codigo.Ruta, ct))
            throw new DomainException($"La ruta {codigo.Ruta} no existe.");

        // Regla del alta: dos tramos no comparten código. Se le pregunta al puerto, no a la base.
        if (await _repository.ExistsByCodigoAsync(codigo, ct))
            throw new DomainException($"Ya existe un tramo con el código {codigo}.");

        var tramo = Tramo.Crear(codigo, command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
        await _repository.AddAsync(tramo, ct);

        // Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return tramo.Id;
    }
}
```

`CancellationToken` es el aviso con el que quien llama puede cancelar una espera larga; el handler sólo lo pasa a los puertos. Los tres puertos se escriben en [T-N1.5.2](#t-n1-5-2) y las pruebas, en [T-N1.5.3](#t-n1-5-3). Para correrlo, desde la raíz del repositorio de guías se abre el contenedor y adentro se compila y se prueba (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
dotnet build EJ-N1.13-Alta-De-Tramo.slnx
dotnet test EJ-N1.13-Alta-De-Tramo.slnx --no-build
```

La salida capturada (`SALIDA.md`, pasos 1 y 2): el build termina con `Build succeeded.`, `0 Warning(s)` y `0 Error(s)`. Las pruebas pasan por proyecto: `Passed: 8` en `Tramos.Application.Tests.dll`, `21` en Domain, `1` en Infrastructure y `2` en WebAPI, con código de salida 0. Las duraciones en milisegundos cambian de una computadora a otra.

**Qué pasa cuando la regla no está en el caso de uso.** EJ-N3.3, la API del capítulo de [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1), lo provocó: quitó del caso de uso la pregunta por la ruta. La ruta que no existe llegó a la base, que la rechazó con `23503` (clave foránea), y la API respondió **500** en lugar de **422** (`Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/SALIDA.md`, paso 8, 2026-12-09). Con la regla en el alta, la misma ruta da 422, como el código repetido (paso 6). Son códigos de respuesta HTTP, que U-N3.1 enseña: 422 dice que el pedido se entendió pero no cumple una regla; 500, que el servidor falló por dentro.

#### 5. Preguntas guía

- En HC-2, ¿qué parte es la regla y qué parte es la pantalla? Marcá cada criterio: ¿lo decide `Tramo.Crear`, el alta o el formulario?
  - *Pista:* [T-N1.5.1, parte 2](#t-n1-5-1), el párrafo «Qué regla va en el handler», y la tabla «Del diccionario al código» de [T-N1.4.2](#t-n1-4-2). Los criterios de HC-2 están en `Caso-De-Estudio.md` §3.2.
- ¿Qué datos lleva `AltaDeTramoCommand` y cuáles no? ¿Por qué no lleva el `Id`?
  - *Pista:* [T-N1.5.1, parte 2](#t-n1-5-1), el bloque «¿El pedido cambia algo, o sólo pide datos?», y el command de la parte 4.
- Te pasan un handler con un `if (command.ProgresivaDestinoKm <= command.ProgresivaOrigenKm)`: ¿dónde debería estar esa regla, y qué se rompe si queda ahí?
  - *Pista:* la segunda fila de [T-N1.5.1, parte 6](#t-n1-5-1), y el bloque de la invariante en [T-N1.4.1, parte 2](#t-n1-4-1).
- ¿Cuándo no aplica? Cuando la operación es una lectura o escritura directa, sin reglas ni orquestación: «el handler solo reenvía la llamada al Repository, y una capa que solo reenvía es costo sin beneficio» (`ARQ` §4.12).
  - *Pista:* [T-N1.5.1, parte 2](#t-n1-5-1), el bloque del handler, y la señal «Una capa sólo reenvía» de [T-N1.7.1, parte 4](#t-n1-7-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El controlador pregunta si la ruta existe y después llama al repositorio | El controlador arma el command y llama al handler; la pregunta está en el alta, y el panel la recibe igual |
| `if (destino <= origen) throw …` dentro del handler | El handler llama a `Tramo.Crear`, que hace cumplir la regla; otro caso de uso que cree tramos la recibe sin copiarla (`ARQ` §4.3, contraejemplo) |
| `AltaDeTramoCommand` con `Id` y `FechaDeAlta` | Sólo lo que decide quien pide; el `Id` lo pone `Tramo.Crear` |
| «Usamos CQRS» porque hay clases `…Command` | «Casos de uso con mensajes command y query sobre un mismo modelo» |

**Antipatrones.** El handler que sólo reenvía al repositorio. La regla del tramo copiada en el handler. El handler que guarda antes de terminar de preguntar, y deja algo a medias si la regla siguiente falla. Sumar MediatR «porque los casos de uso lo llevan».

**Puntos clave.**
- Un caso de uso por intención: el command lleva los datos, el handler los pasos.
- El handler decide sólo las reglas que piden algo de afuera del tramo; las del tramo, en `Tramo.Crear`.
- La API y el panel llaman al mismo caso de uso: la regla está escrita una vez.

#### 7. Anexo

Plantilla comentada de un caso de uso, para el próximo pedido de la historia:

```csharp
// ¿Qué pide quien pide, y con qué datos? Verbo + sustantivo + Command; sin Id ni datos que pone el sistema.
public record <Intencion>Command(<datos que decide quien pide>);

public class <Intencion>Handler
{
    // ¿Qué necesita preguntar o guardar afuera? Un puerto por necesidad, recibido por constructor.
    public <Intencion>Handler(<puertos>) { … }

    public async Task<<resultado>> Handle(<Intencion>Command command, CancellationToken ct = default)
    {
        // 1. ¿Qué reglas piden datos de afuera? Preguntar al puerto y lanzar DomainException si no se cumplen.
        // 2. ¿Qué entidad se crea o se cambia? Que lo haga su método, con sus reglas.
        // 3. ¿Qué queda guardado? Prepararlo en el repositorio.
        // 4. Confirmar una vez, al final.
        // 5. ¿Qué necesita saber quien hizo el pedido? Devolverlo.
    }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Nombre | ¿Qué verbo de la historia es? (`Alta`, `Registrar`, `Corregir`) |
| Datos del command | ¿Qué decide quien pide, y qué pone el sistema? |
| Puertos del handler | ¿Qué tiene que preguntar o guardar el alta que la entidad no sabe? |
| Reglas del handler | ¿Qué criterio de la historia necesita un dato de afuera? |
| Resultado | ¿Qué necesita quien hizo el pedido para el paso siguiente? (el `Id`, para consultarlo) |

**Lista de verificación.**
- [ ] El command es un `record` sin dependencias ni lógica.
- [ ] El handler tiene un solo método público, `Handle`, y recibe todo por constructor.
- [ ] Ninguna regla que sólo usa datos del tramo está en el handler.
- [ ] Si una regla rechaza, no se guardó ni se confirmó nada.
- [ ] `Application` sigue referenciando sólo a `Domain`.

**Fuentes.** [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público, consultado el 2026-12-09), revisión `19fa5b9`: `Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md` (`ARQ`), §4.1, §4.3, §4.8, §4.9, §4.10, §4.12 y §5.1. Martin, R. C., [*The Clean Architecture*](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) (2012), consultado el 2026-12-09. Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/SALIDA.md` y `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/SALIDA.md`, 2026-12-09; `01-Marco-De-Referencia/Caso-De-Estudio.md`, HC-2.

<a id="t-n1-5-2"></a>
### T-N1.5.2 Repositorio como puerto

Marca PPS: esencial (el repositorio como puerto) · opcional (la salvedad de Martin 2017) · Escenarios: E1, E2 · Ejemplos: EJ-N1.13 (ver [T-N1.5.1](#t-n1-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A darle al caso de uso lo que necesita de afuera (guardar, buscar, preguntar, confirmar) por interfaces escritas con palabras del caso, sin nombrar la base. Y a decidir en qué proyecto se declara cada una.

**Qué se necesita.** [T-N1.3.1](#t-n1-3-1) (la interfaz adentro, la implementación afuera) y [T-N1.5.1](#t-n1-5-1).

El handler de `AltaDeTramo` tiene que guardar el tramo, saber si su código ya está usado, saber si la ruta existe y confirmar el alta. Las cuatro cosas pasan en una base PostgreSQL, pero `Application` no puede nombrarla: si lo hiciera, la regla del alta dependería de la base y no se podría probar sin ella. Esta sección muestra los tres puertos de EJ-N1.13. Cada uno es una interfaz chica, con métodos que se leen como el caso: `ExistsByCodigoAsync`, `ExisteAsync`, `ConfirmarAsync`. Quién la implementa queda para después: la base real llega en la guía 1, parte 2 ([U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1)), y los dobles de prueba, en [T-N1.5.3](#t-n1-5-3).

#### 2. Definición

**Pregunta: la de [T-N1.3.1](#t-n1-3-1)**, «¿Cómo guarda el dominio un tramo si no puede nombrar la base?».

**Respuesta: por un puerto, una interfaz que dice con palabras del caso qué hace falta guardar o preguntar, declarada del lado de adentro; su implementación, el adaptador, vive afuera, en `Infrastructure`.**

Resuelve que el caso de uso use la base sin depender de ella: la flecha del código apunta hacia adentro aunque la llamada vaya hacia afuera ([T-N1.3.1](#t-n1-3-1)). Los nombres *puerto* y *adaptador* vienen de la arquitectura hexagonal, «puertos y adaptadores», uno de los nombres de la regla de dependencia ([T-N1.2.3](#t-n1-2-3)). El repositorio es el puerto de guardar y buscar entidades. Fowler lo define así: «Mediates between the domain and data mapping layers using a collection-like interface for accessing domain objects» ([Fowler, *Repository*](https://martinfowler.com/eaaCatalog/repository.html)). Se le agregan y se le piden tramos, como a una lista. Puede responder la pregunta que una regla necesita, pero no decide: «Puede responder una pregunta que una regla necesita (¿existe otro producto con este nombre?), pero la decisión la toma el *Use Case* o la *Entity*» (`ARQ` §4.4). **Qué no es:**
- **Una tabla ni un DAO.** El objeto de acceso a datos habla de filas y de SQL; el repositorio, de objetos del caso: recibe y devuelve `Tramo` (`ARQ` §4.4).
- **Un servicio.** «El servicio **hace** cosas […]; el *Repository* **guarda y encuentra**» (`ARQ` §4.4).
- **Uno por tabla.** Hay uno por raíz de agregado, no uno por tabla. Un **agregado** es un grupo de entidades que se modifica como una unidad, con una entidad raíz que es la única que se referencia desde afuera (`ARQ` §4.1); el ejemplo, con el bacheo, está en [T-N1.5.4](#t-n1-5-4).

**No todo puerto es un repositorio.** El alta necesita saber si la ruta existe, y no necesita traer la ruta entera. `IConsultaDeRutas` es un **puerto de consulta**, de una sola pregunta, `ExisteAsync`. Como el repositorio, responde lo que una regla necesita y no decide (`ARQ` §4.4): la decisión, «la ruta no existe», la toma el alta. Se declara en `Application` por criterio de esta guía (la salvedad, abajo). No es lo que el laboratorio llama «Interfaz de servicio técnico», una capacidad técnica que no es del negocio, como confirmar los cambios (`ARQ` §4.1): de las tres interfaces de EJ-N1.13, esa es `IUnidadDeTrabajo`.

**¿Dónde se confirma la escritura?** (pregunta guía de la unidad; `ARQ` §4.11)

**Respuesta: en el caso de uso, una sola vez y al final, por la unidad de trabajo; el repositorio prepara el alta y no la confirma.**

Resuelve que un alta rechazada no deje nada a medias. La unidad de trabajo «Maintains a list of objects affected by a business transaction and coordinates the writing out of changes» ([Fowler, *Unit of Work*](https://martinfowler.com/eaaCatalog/unitOfWork.html)). En EJ-N1.13 es `IUnidadDeTrabajo`, con un método, `ConfirmarAsync`. El handler lo llama después de que pasaron todas las reglas. Si una regla lanza antes, no se confirmó nada, y las pruebas lo comprueban ([T-N1.5.3](#t-n1-5-3)). **Qué no es:** el `AddAsync` del repositorio. En el proyecto principal del laboratorio, el repositorio confirma en cada `AddAsync`, y eso alcanza «con una sola escritura» (`ARQ` §4.11). El caso eligió que confirme siempre el caso de uso: cuando el alta crezca, con el autor ([U-N3.6](Arquitectura-NET-Clean-3-API.md#u-n3-6)) o con el bacheo, la regla ya está en su lugar. Tampoco es el controlador: él no conoce la base y no confirma ([U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1)). Y no es la transacción de la base: la unidad de trabajo decide cuándo se escribe todo junto, y la base garantiza que esa escritura quede entera o no quede. El contraste con un DAO que propaga la transacción es de [U-N2.9](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-9).

**La salvedad (opcional): ¿en qué proyecto se declara cada puerto?** La guía de arquitectura declara la interfaz del repositorio en `Domain`, «a sabiendas». La razón es que la interfaz la declara quien la necesita, y aquí quien necesita no saber cómo se guarda es el dominio (`ARQ` §2.1). Según esa misma guía, Martin las ubica en el círculo de los casos de uso; la cita es de *Clean Architecture* (2017), sin texto literal: SIN VERIFICAR. Lo que no cambia con la elección es el grafo de referencias: `Domain` sin ninguna y `Application → Domain`. «la regla de dependencia no desempata acá» (`ARQ`). EJ-N1.13 usa las dos ubicaciones, con este criterio de esta guía:
- `ITramoRepository` va en `Domain`, como en el laboratorio, porque guarda y busca la entidad del dominio.
- `IConsultaDeRutas` y `IUnidadDeTrabajo` van en `Application`, porque sólo el alta las necesita.

Es una decisión, no una regla: si el equipo elige otra, la deja en un ADR, el registro de una decisión de arquitectura ([T-N1.7.2](#t-n1-7-2)).

**Si ya viste Spring.** Spring Data también parte de una interfaz de repositorio por entidad. Su objetivo declarado es «to significantly reduce the amount of boilerplate code required to implement data access layers for various persistence stores» ([Spring Data Commons 4.2.0, *Working with Spring Data Repositories*](https://docs.spring.io/spring-data/commons/reference/repositories.html)). La idea del puerto es la misma. En los ejemplos de esta guía, la implementación se escribe a mano, en `Infrastructure`, con EF Core (EJ-N2.7).

El artefacto que deja esta sección son tres interfaces que no nombran ninguna base. Eso hace posible la pregunta siguiente: ¿cómo sé que la regla vale sin levantar base ni pantalla? ([T-N1.5.3](#t-n1-5-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo usa `ITramoRepository`, `IConsultaDeRutas` e `IUnidadDeTrabajo` | C4: no cambia; la superficie es un dato del tramo, no del puerto |
| E2 | El alta del bacheo busca el tramo por el mismo `ITramoRepository` ([T-N1.5.4](#t-n1-5-4)) | — |
| E3 | QGIS no usa los puertos: escribe en la base. La base es la segunda defensa (clave foránea, índice único) | C5: el tramo incompleto entra por ahí |
| E4 | Al levantar desde cero, los puertos los implementa `Infrastructure` contra PostgreSQL; las pruebas sin base no cambian | — |
| E5, E6 | No aplica: no tienen caso de uso en el compromiso | — |
| E7 | La lista de puertos sale de leer la historia: cada «dado que existe…» es una pregunta a un puerto | — |

En C1 no hay diferencia de contenido. Con C, la especificación nombra los puertos como restricción del plan, y quien revisa comprueba que el código generado no nombre la base desde `Application`.

#### 4. Ejemplos concretos

**EJ-N1.13** (ver [T-N1.5.1](#t-n1-5-1)). De él, esta sección usa los tres puertos. `ITramoRepository` ya estaba en `Domain` desde EJ-N1.12; los otros dos se escriben a mano en `Application`.

`ITramoRepository` (`src/EJ-N1.13.Tramos.Domain/ITramoRepository.cs`) es la misma interfaz de tres métodos que se leyó en [T-N1.1.3, parte 4](#t-n1-1-3). Los otros dos puertos:

```csharp
// src/EJ-N1.13.Tramos.Application/IConsultaDeRutas.cs
namespace Tramos.Application;

/// <summary>
/// Lo que el alta necesita saber de las rutas, dicho sin nombrar la base: es un puerto de Application.
/// La implementación vive en Infrastructure; en las pruebas, una consulta falsa.
/// </summary>
public interface IConsultaDeRutas
{
    /// <summary>¿Existe la ruta con este código (por ejemplo, RN9999)?</summary>
    Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default);
}
```

```csharp
// src/EJ-N1.13.Tramos.Application/IUnidadDeTrabajo.cs
namespace Tramos.Application;

/// <summary>
/// Confirma, todos juntos, los cambios que el caso de uso dejó preparados. El repositorio prepara y no confirma:
/// el caso de uso confirma una vez, al final, cuando todas sus reglas pasaron.
/// Devuelve la cantidad de filas escritas, como DbContext.SaveChangesAsync.
/// </summary>
public interface IUnidadDeTrabajo
{
    Task<int> ConfirmarAsync(CancellationToken ct = default);
}
```

`IUnidadDeTrabajo` devuelve un `int` porque copia la firma de `SaveChangesAsync` de EF Core, como `IUnitOfWork` en el laboratorio (`ARQ` §4.11). Así, cuando llegue la base, el adaptador sólo pasa la llamada. El `.csproj` de `Application` sigue con una sola referencia, `<ProjectReference Include="..\EJ-N1.13.Tramos.Domain\EJ-N1.13.Tramos.Domain.csproj" />`. La prueba `Application_solo_depende_de_Domain` lo confirma en cada corrida: es una de las 8 de `Tramos.Application.Tests` en la salida del paso 2. Los adaptadores reales los escribe EJ-N2.7: `TramoRepository`, `ConsultaDeRutas` y `UnidadDeTrabajo`, que llama a `SaveChangesAsync` ([U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1)). Su salida es de ese capítulo y no se repite aquí.

#### 5. Preguntas guía

- Leé HC-2: ¿qué criterio necesita preguntarle algo a la base? Para cada uno, ¿qué método de qué puerto lo responde?
  - *Pista:* los dos puertos de [T-N1.5.2, parte 4](#t-n1-5-2) y el handler de [T-N1.5.1, parte 4](#t-n1-5-1).
- ¿Por qué `IConsultaDeRutas` tiene `ExisteAsync` y no `GetByCodigoAsync`? ¿Qué cambiaría si el alta necesitara el nombre de la ruta?
  - *Pista:* [T-N1.5.2, parte 2](#t-n1-5-2), el párrafo «No todo puerto es un repositorio».
- Te pasan un `ITramoRepository` con un método `EjecutarSql(string sql)`: ¿qué pregunta de la tabla de [T-N1.5.2](#t-n1-5-2) deja de cumplir?
  - *Pista:* la plantilla de un puerto, en [T-N1.5.2, parte 7](#t-n1-5-2), y la primera fila de la parte 6.
- ¿Cuándo no aplica? Cuando no hay regla que proteger de la base, una lectura directa por ejemplo: un puerto que sólo reenvía es costo sin beneficio (`ARQ` §4.12). Y la salvedad no aplica si el equipo no viene del libro de 2017: basta con la ubicación elegida y su ADR.
  - *Pista:* [T-N1.5.2, parte 2](#t-n1-5-2), «La salvedad (opcional)» y su cierre sobre el ADR.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `Task<DataTable> BuscarTramos(string sql)` | `Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, …)`: palabras del caso, objetos del caso |
| `AddAsync` llama a `SaveChangesAsync`, y el handler suma otra escritura después | El repositorio prepara; el caso de uso confirma una vez, al final |
| `Application` referencia el paquete de EF Core «para usar el contexto» | `Application` declara `IUnidadDeTrabajo`; EF Core queda en `Infrastructure` |
| Un repositorio por tabla, también para lo que no es raíz | Uno por raíz de agregado; para una pregunta suelta, un puerto de consulta |

**Antipatrones.** Un repositorio «genérico» con veinte métodos que el caso no usa. El puerto que devuelve tipos de EF Core (`IQueryable`, `DbSet`). La implementación con `new` dentro del handler, que vuelve a atar el alta a la base. Cambiar de proyecto una interfaz sin dejar el motivo en un ADR.

**Puntos clave.**
- El caso de uso pide lo de afuera por puertos con palabras del caso.
- El repositorio guarda y encuentra entidades; no decide reglas ni confirma.
- Confirma el caso de uso, una vez, al final.
- Dónde se declara el puerto es una decisión con su ADR; la regla de dependencia no la desempata.

#### 7. Anexo

Plantilla comentada de un puerto:

```csharp
// ¿Quién lo necesita? Ese proyecto lo declara: Domain si guarda o busca la entidad; Application si sólo lo usa un caso de uso.
public interface I<Nombre>
{
    // ¿Qué pregunta o acción del caso responde? Un método por necesidad, con nombre del caso.
    // ¿Qué tipos recibe y devuelve? Del dominio o de C#, nunca de la base.
    Task<<resultado>> <Accion>Async(<datos del caso>, CancellationToken ct = default);
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Proyecto donde se declara | ¿Quién lo necesita? |
| Nombre del método | ¿Qué dice la historia? («existe», «agregar», «confirmar») |
| Tipos | ¿Puede compilarse sin ningún paquete de base? |
| Implementación | ¿Dónde vive el adaptador real, y dónde el doble de prueba? |

**Lista de verificación.**
- [ ] Ninguna interfaz de `Domain` o de `Application` nombra un tipo de EF Core ni de Npgsql.
- [ ] Cada método responde una necesidad del caso de uso que existe hoy.
- [ ] El repositorio no confirma; el caso de uso confirma una vez.
- [ ] La ubicación de cada puerto está explicada (ADR o criterio declarado).

**Fuentes.** Fowler, M., [*Repository*](https://martinfowler.com/eaaCatalog/repository.html) y [*Unit of Work*](https://martinfowler.com/eaaCatalog/unitOfWork.html), catálogo de *Patterns of Enterprise Application Architecture*, consultados el 2026-12-09. Spring Data Commons 4.2.0, [*Working with Spring Data Repositories*](https://docs.spring.io/spring-data/commons/reference/repositories.html), consultado el 2026-12-09. [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`: `ARQ` §2.1 (L269), §4.1, §4.4, §4.11 y §4.12. Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/`, 2026-12-09.

<a id="t-n1-5-3"></a>
### T-N1.5.3 Probar la regla sin base

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.13 (ver [T-N1.5.1](#t-n1-5-1)) · EJ-N1.5 (E: SDK 10.0.400)

#### 1. Resumen ejecutivo

**Qué se aprende.** A comprobar en milisegundos, sin base ni pantalla, que las reglas del alta rechazan lo que tienen que rechazar y no guardan nada. Y a ver la prueba fallar antes de creerle.

**Qué se necesita.** [T-N1.5.1](#t-n1-5-1), [T-N1.5.2](#t-n1-5-2) y el contenedor del SDK de [T-N1.5.1](#t-n1-5-1), parte 4.

Si para saber si «dos tramos no comparten código» hay que levantar PostgreSQL, la API y el panel, nadie lo comprueba después de cada cambio. Como el handler recibe sus puertos por constructor, una prueba puede pasarle versiones en memoria: una lista en lugar de la tabla, un contador en lugar de la confirmación. Esta sección muestra esas versiones y las siete pruebas del alta de EJ-N1.13. Muestra también la prueba que se puso en rojo a propósito, y la misma idea en el laboratorio de la guía de arquitectura (EJ-N1.5). Cómo se escribe en general una prueba unitaria, y cómo se elige un doble, es de la guía 2 ([U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2)).

#### 2. Definición

Una **prueba unitaria** es un método marcado como prueba, `[Test]` en NUnit, que ejecuta una porción de código y verifica el resultado con `Assert`. NUnit es la biblioteca de pruebas que usan los ejemplos de esta guía. El laboratorio usa otra, xUnit, que marca la prueba con `[Fact]`; la idea es la misma (`ARQ` §4.6). Un **proyecto de pruebas** es un proyecto aparte, que referencia al proyecto que prueba y se corre con `dotnet test`. Los ejemplos de esta guía llevan uno por proyecto probado: es criterio de esta guía.

**¿Cómo sé que la regla vale sin levantar base ni pantalla?**

**Respuesta: con una prueba unitaria que le pasa al handler, por su constructor, dobles en memoria de sus puertos, escritos en el proyecto de pruebas.**

Así lo resume el laboratorio: «con un Repository falso escrito en el proyecto de pruebas, que el handler recibe igual que recibiría el real» (`ARQ` §4.6). Un **doble de prueba** es una clase que implementa el mismo puerto y que la prueba controla (su dueño es [T-N5.2.2](../02-Pruebas/Pruebas.md#t-n5-2-2), en la guía 2): `FakeTramoRepository` guarda en una lista; `FakeConsultaDeRutas` responde con las rutas que se le dan; `FakeUnidadDeTrabajo` cuenta cuántas veces se confirmó. Microsoft usa *fake* como el nombre general de estos objetos. Si la prueba no los mira, son *stubs*; si la prueba afirma sobre ellos, como cuando cuenta confirmaciones, son *mocks*. Advierte también que la literatura usa los tres términos de manera despareja ([Microsoft Learn, *Best practices for writing unit tests*](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices), «Unit testing terminology»). Elegir entre ellos es de [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2). Resuelve dos cosas. La regla se comprueba en cada cambio. Y la prueba cumple el punto 2 de la definición de terminado: «regla en la capa de aplicación con pruebas unitarias» (Plan de Trabajo de la PPS). **Qué no es:** una prueba de integración. La de integración corre contra PostgreSQL con PostGIS real y existe porque parte de las reglas vive en la base (Plan de Trabajo de la PPS; guía 2, [U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4)). Microsoft separa las dos: las dependencias de infraestructura «make the tests slow and brittle and should be reserved for integration tests» (misma página, «Avoid infrastructure dependencies»). Tampoco es una prueba con una base en memoria. El doble no simula una base: responde sólo lo que la regla pregunta.

**Una prueba en verde vale si se la vio fallar.** El laboratorio lo dice así: «Una prueba en verde vale solo si se la vio fallar» (`ARQ` §4.6). EJ-N1.13 lo hace: se quita la regla del handler, se ve la prueba en rojo y se repone. Es criterio de esta guía, no de la definición de terminado.

El artefacto que deja esta sección es un alta con sus reglas probadas, en verde y vista en rojo. Es lo que pide el cierre de [U-N1.9](#u-n1-9-cierre), el capítulo siguiente: comparar este alta con la del esquema clásico, donde probar la misma regla necesita la base ([T-N1.9.4](#t-n1-9-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Cada criterio de HC-2 que depende del alta tiene su prueba sin base | C4: el alta con superficie pavimentada es el caso feliz |
| E2 | El alta del bacheo se prueba igual, con un `FakeTramoRepository` que ya tiene el tramo ([T-N1.5.4](#t-n1-5-4)) | — |
| E3 | No aplica a esta prueba: lo que QGIS escribe no pasa por el handler. Se prueba contra la base, en la guía 2 | C5: el tramo incompleto |
| E4 | `dotnet test` corre en una computadora sin base y da lo mismo | — |
| E5, E6 | No aplica: no tienen caso de uso en el compromiso | — |
| E7 | Cada criterio «dado, cuando, entonces» de la historia se vuelve una prueba con su nombre | C1, abajo |

En C1 cambia quién escribe la prueba primero. Con B, el practicante la escribe a partir del criterio. Con C, el criterio de la especificación pide la prueba y el asistente la propone. En los dos casos, alguien tiene que verla fallar.

#### 4. Ejemplos concretos

**EJ-N1.13** (ver [T-N1.5.1](#t-n1-5-1)). Esta sección usa el proyecto `tests/EJ-N1.13.Tramos.Application.Tests/`, que se escribe a mano. El `.csproj` toma las versiones del `Directory.Packages.props` de la raíz del repositorio (NUnit 4.3.2, Microsoft.NET.Test.Sdk 17.14.0, NUnit3TestAdapter 5.0.0) y referencia sólo a `Application`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Application.Tests</RootNamespace>
    <AssemblyName>Tramos.Application.Tests</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <!-- Las versiones salen del Directory.Packages.props de la raíz del repo. -->
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="NUnit" />
    <PackageReference Include="NUnit3TestAdapter" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\EJ-N1.13.Tramos.Application\EJ-N1.13.Tramos.Application.csproj" />
  </ItemGroup>

</Project>
```

Los tres dobles, en el proyecto de pruebas y no en `Infrastructure`:

```csharp
// tests/EJ-N1.13.Tramos.Application.Tests/FakeTramoRepository.cs
using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>
/// Doble de prueba del puerto: guarda los tramos en una lista, en memoria.
/// Vive en el proyecto de pruebas, no en Infrastructure: no hay base que levantar.
/// </summary>
public class FakeTramoRepository : ITramoRepository
{
    public List<Tramo> Guardados { get; } = new();

    public Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Guardados.FirstOrDefault(t => t.Id == id));

    public Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        Task.FromResult(Guardados.Any(t => t.Codigo == codigo));

    public Task AddAsync(Tramo tramo, CancellationToken ct = default)
    {
        Guardados.Add(tramo);
        return Task.CompletedTask;
    }
}
```

```csharp
// tests/EJ-N1.13.Tramos.Application.Tests/FakeConsultaDeRutas.cs
namespace Tramos.Application.Tests;

/// <summary>Doble de prueba del puerto de rutas: las rutas que existen son las de una lista, en memoria.</summary>
public class FakeConsultaDeRutas : IConsultaDeRutas
{
    private readonly HashSet<string> _existentes;

    public FakeConsultaDeRutas(params string[] existentes) => _existentes = new HashSet<string>(existentes);

    public Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default) =>
        Task.FromResult(_existentes.Contains(codigoDeRuta));
}
```

```csharp
// tests/EJ-N1.13.Tramos.Application.Tests/FakeUnidadDeTrabajo.cs
namespace Tramos.Application.Tests;

/// <summary>Doble de prueba de la unidad de trabajo: cuenta cuántas veces se confirmó.</summary>
public class FakeUnidadDeTrabajo : IUnidadDeTrabajo
{
    public int Confirmaciones { get; private set; }

    public Task<int> ConfirmarAsync(CancellationToken ct = default)
    {
        Confirmaciones++;
        return Task.FromResult(1);
    }
}
```

Las siete pruebas del alta. `[SetUp]` arma, antes de cada prueba, un handler nuevo con dobles vacíos: la prueba hace a mano el trabajo del contenedor.

```csharp
// tests/EJ-N1.13.Tramos.Application.Tests/AltaDeTramoHandlerTests.cs
using Tramos.Application.AltaDeTramo;
using Tramos.Domain;

namespace Tramos.Application.Tests;

// Datos del conjunto de ejemplo del caso y de su historia del alta (ILUSTRATIVO): existen las rutas
// RN9999, RN9998 y RH0001; RN1234 no existe.
public class AltaDeTramoHandlerTests
{
    private FakeTramoRepository _repository = null!;
    private FakeUnidadDeTrabajo _unidadDeTrabajo = null!;
    private AltaDeTramoHandler _handler = null!;

    [SetUp]
    public void PrepararSinBase()
    {
        _repository = new FakeTramoRepository();
        _unidadDeTrabajo = new FakeUnidadDeTrabajo();
        _handler = new AltaDeTramoHandler(_repository, new FakeConsultaDeRutas("RN9999", "RN9998", "RH0001"), _unidadDeTrabajo);
    }

    [Test]
    public async Task El_alta_valida_guarda_el_tramo_confirma_una_vez_y_devuelve_su_id()
    {
        var id = await _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 20m, 31.5m));

        Assert.That(_repository.Guardados, Has.Count.EqualTo(1));
        Assert.That(_repository.Guardados[0].Id, Is.EqualTo(id));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public async Task El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada()
    {
        await _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 20m, 31.5m));

        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.NoPavimentada, 31.5m, 40m)));

        Assert.That(error!.Message, Does.Contain("Ya existe"));
        Assert.That(_repository.Guardados, Has.Count.EqualTo(1));
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1));
    }

    [Test]
    public void El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada()
    {
        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN12340010", Superficie.Pavimentada, 0m, 3m)));

        Assert.That(error!.Message, Does.Contain("RN1234 no existe"));
        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public void El_alta_sin_codigo_se_rechaza_y_no_guarda_nada()
    {
        Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("", Superficie.Pavimentada, 0m, 3m)));

        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public void El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada()
    {
        Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990030", Superficie.Pavimentada, 20m, 12.5m)));

        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public void El_alta_con_una_progresiva_fuera_de_rango_se_rechaza_y_no_guarda_nada()
    {
        // 1000000 no entra en la precisión 9,3 del diccionario: la base no lo guardaría.
        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 0m, 1_000_000m)));

        Assert.That(error!.Message, Does.Contain("no puede pasar de 999999.999 km"));
        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }

    [Test]
    public void El_alta_con_mas_de_tres_decimales_se_rechaza_y_no_guarda_nada()
    {
        // 12.3456 tiene un decimal de más: la base lo redondearía a 12.346 sin avisar.
        var error = Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AltaDeTramoCommand("RN99990040", Superficie.Pavimentada, 0m, 12.3456m)));

        Assert.That(error!.Message, Does.Contain("hasta tres decimales"));
        Assert.That(_repository.Guardados, Is.Empty);
        Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
    }
}
```

Cada nombre de prueba dice el escenario y lo que se espera, y cada prueba de rechazo comprueba dos cosas: que lanzó `DomainException` y que no se guardó ni se confirmó nada. La primera es el alta válida. La segunda a la cuarta son reglas del alta: el código repetido, la ruta y el código obligatorio. Las otras tres son de `Tramo.Crear`, vistas desde el alta. Dos detalles de C#. `Assert.ThrowsAsync` de NUnit espera ella misma a que el handler termine y devuelve la excepción que atrapó; por eso las pruebas de rechazo no llevan `await` y pueden ser `void`. El signo `!` le dice al compilador «esto no es nulo, me hago cargo»: en `null!`, porque `[SetUp]` llena los campos antes de cada prueba; en `error!`, porque si no hubo excepción la prueba ya falló en el `ThrowsAsync`. Resultado esperado: `Passed: 8` en `Tramos.Application.Tests.dll`, las siete del alta y la de la capa (`SALIDA.md`, paso 2).

**La falla provocada** (`SALIDA.md`, pasos 3 y 4). Se guarda una copia del handler, para reponerlo después, y se borra del handler la regla del código repetido: el comentario y las tres líneas que lo siguen.

```bash
cp src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs /tmp/AltaDeTramoHandler.cs
sed -i '/Regla del alta: dos tramos no comparten código/,+3d' src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
dotnet test tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj
```

Salida capturada, con el código de salida 1:

```text
  Failed El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada [73 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null
...
Failed!  - Failed:     1, Passed:     7, Skipped:     0, Total:     8, Duration: 94 ms - Tramos.Application.Tests.dll (net10.0)
```

Cómo leerla: falla una sola prueba, la que depende de la regla que se quitó. El mensaje dice qué se esperaba (`DomainException`) y qué pasó: ninguna excepción, `null`. Las otras siete siguen en verde, porque cada una responde una sola pregunta. En este paso se corrió sólo el proyecto de pruebas de `Application`. Se repone el archivo desde la copia, y `dotnet test EJ-N1.13-Alta-De-Tramo.slnx` vuelve a dar las 32 en verde (pasos 3 y 4):

```bash
cp /tmp/AltaDeTramoHandler.cs src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
dotnet test EJ-N1.13-Alta-De-Tramo.slnx
```

**EJ-N1.5 (E: SDK 10.0.400).** Demuestra lo mismo en el laboratorio de la guía de arquitectura, con xUnit y otro dominio, productos. Allí la regla que se rompe es de la entidad. Precondiciones: las del laboratorio (imagen `mcr.microsoft.com/dotnet/sdk:10.0`, que dio el SDK 10.0.400). No se volvió a correr: tiene salida registrada. Resultado registrado:
- `L11-tests.txt`: `Passed: 3` en `MyProject.Domain.Tests.dll` y `Passed: 2` en `MyProject.Application.Tests.dll`, código de salida 0.
- `L12-regresion.txt`: se borran de `Producto.Create` las dos líneas que validan el precio. Fallan `ProductoTests.Create_con_precio_negativo_lanza_DomainException` y `CrearProductoHandlerTests.Handle_con_precio_negativo_no_guarda_nada`, una por proyecto, con `Assert.Throws() Failure: No exception was thrown`, y el código de salida es 1.

La segunda muestra algo que EJ-N1.13 no muestra. La prueba del handler también falla cuando la regla que se quita es de la entidad, porque el handler delega en ella. Dónde: Lab-Documentos (repositorio público), `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L11-tests.txt` y `L12-regresion.txt`, revisión `203ebd7`; el código, en `…/MyProject/tests/Backend/`.

#### 5. Preguntas guía

- Antes de correr el paso 3, anotá: si se quita la regla de la ruta en lugar de la del código, ¿qué prueba falla, con qué mensaje, y cuántas siguen en verde? (la forma de la pregunta es la de `ARQ` §4.6).
  - *Pista:* la guía corrió sólo la falla del código repetido: la de la ruta se responde con la corrida de EJ-N1.13, con las órdenes del paso 3 de [T-N1.5.3, parte 4](#t-n1-5-3) aplicadas a la regla de la ruta. Para anticiparla, las siete pruebas de esa parte.
- ¿Por qué la prueba del código repetido afirma que `Confirmaciones` sigue en 1 y no en 0?
  - *Pista:* la prueba del código repetido, en [T-N1.5.3, parte 4](#t-n1-5-3): qué hace antes del alta que se rechaza.
- Te pasan una prueba de un caso de uso que necesita una cadena de conexión para correr: ¿qué es, y qué le falta para ser la de esta sección?
  - *Pista:* [T-N1.5.3, parte 2](#t-n1-5-3), el bloque «¿Cómo sé que la regla vale sin levantar base ni pantalla?» y su «Qué no es».
- ¿Cuándo no aplica? Cuando la regla vive en la base, como la clave foránea o el índice único, o cuando la escritura viene de QGIS sin pasar por el handler. Eso se prueba contra PostgreSQL real, en la guía 2 ([U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4)).
  - *Pista:* [T-N1.4.3, parte 2](#t-n1-4-3), el bloque «¿Quién frena una fila que entra a la tabla sin pasar por la aplicación?».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `Prueba1()`, que afirma sólo que no hubo excepción | `El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada`: escenario y resultado en el nombre, y la garantía de no guardar comprobada |
| El doble vive en `Infrastructure` «para reusarlo» | El doble vive en el proyecto de pruebas: `Infrastructure` no lo necesita |
| La prueba se escribió, dio verde y nunca se la vio fallar | Se quitó la regla, falló sólo esa prueba con el mensaje esperado, y se repuso |
| Una prueba que da de alta, consulta y modifica | Una pregunta por prueba: si falla, se sabe qué regla se rompió |

**Antipatrones.** Usar una base en memoria y llamarlo prueba sin base. Dobles con lógica propia que la prueba no controla. Afirmar el texto completo del mensaje, que cambia con una coma (EJ-N1.13 afirma un fragmento, `Does.Contain`). Creer que con estas pruebas ya están probadas las defensas de la base: la clave foránea y el índice único. La carrera de dos altas con el mismo código la frena el índice único, y en EJ-N3.3 quedó sin medir.

**Puntos clave.**
- El handler recibe puertos; la prueba le pasa dobles en memoria.
- Cada prueba de rechazo afirma dos cosas: la excepción y que no se guardó nada.
- Una prueba en verde vale si se la vio en rojo.
- Lo que vive en la base se prueba contra la base, no aquí.

#### 7. Anexo

Plantilla comentada de una prueba de una regla del alta:

```csharp
[Test]
// ¿Qué criterio de la historia prueba? <Escenario>_<resultado esperado>, en palabras del caso.
public void <Escenario>_se_rechaza_y_no_guarda_nada()
{
    // ¿Qué dato rompe la regla, y sólo esa? Los demás datos, válidos.
    var error = Assert.ThrowsAsync<DomainException>(
        () => _handler.Handle(new <Intencion>Command(<datos>)));

    // ¿Qué fragmento del mensaje identifica la regla?
    Assert.That(error!.Message, Does.Contain("<fragmento>"));
    // ¿Se cumplió la garantía mínima? Nada guardado, nada confirmado.
    Assert.That(_repository.Guardados, Is.Empty);
    Assert.That(_unidadDeTrabajo.Confirmaciones, Is.Zero);
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Nombre | ¿Qué criterio «dado, cuando, entonces» es? |
| Datos del command | ¿Qué dato rompe esta regla y ninguna otra? |
| Fragmento del mensaje | ¿Qué palabra distingue esta regla de las otras? |
| Garantía mínima | ¿Qué no debe haber pasado si la regla rechazó? |

**Lista de verificación.**
- [ ] Cada regla del alta tiene su prueba, con nombre en palabras del caso.
- [ ] Las pruebas corren con `dotnet test` sin base, sin red después del restore y sin la API.
- [ ] Vi fallar al menos una, quitando su regla, y la vi volver al verde.
- [ ] Los dobles están en el proyecto de pruebas.

**Fuentes.** Microsoft Learn, [*Best practices for writing unit tests*](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices), consultado el 2026-12-09. [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos): `ARQ` §4.6 (revisión `19fa5b9`) y capturas `L11-tests.txt` y `L12-regresion.txt` (revisión `203ebd7`, SDK 10.0.400). Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/SALIDA.md`, 2026-12-09, SDK 10.0.403.

<a id="t-n1-5-4"></a>
### T-N1.5.4 Caso de uso con dos entidades

Marca PPS: esencial · Escenarios: E2, E1 · Ejemplos: EJ-N1.16 (AC, integración ID-2)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir un caso de uso que toca dos entidades, el alta de un bacheo sobre un tramo que ya existe, y a repartir sus reglas entre el caso de uso y cada entidad.

**Qué se necesita.** [T-N1.5.1](#t-n1-5-1) a [T-N1.5.3](#t-n1-5-3) y la historia HC-5 de `Caso-De-Estudio.md`.

El alta del tramo creaba una sola entidad. El alta de un bacheo (escenario E2) usa dos: busca un tramo que ya existe y crea el bacheo sobre él. Aparecen preguntas nuevas: si el tramo no existe, ¿quién lo dice?; que el bacheo quede dentro del tramo, ¿es regla del bacheo o del alta?; ¿cuántas veces se confirma? Esta sección las responde con el modelo del laboratorio, `RegistrarPedido`, que registra un pedido con varios productos y está compilado y capturado. Después lo traslada al bacheo. El caso de uso del bacheo está construido en EJ-N4.11 ([U-N4.3](Arquitectura-NET-Clean-4-Panel.md#u-n4-3)), con su salida; aquí va como fragmento ILUSTRATIVO, en la forma de esta unidad.

#### 2. Definición

**Pregunta: la de [T-N1.5.1](#t-n1-5-1)**, «¿Qué quiere hacer el usuario de carga?», ahora con HC-5: registrar un bacheo sobre un tramo que ya existe.

**Respuesta: un caso de uso que busca por su puerto la entidad que ya existe, le pide a la nueva que se cree con sus reglas, guarda y confirma una sola vez.**

Resuelve que la intención siga siendo una sola, aunque toque dos entidades. Martin lo dice de los casos de uso: «These use cases orchestrate the flow of data to and from the entities» ([Martin, 2012](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)). El reparto de reglas es el de [T-N1.5.1](#t-n1-5-1):
- **Que el tramo exista** es del caso de uso. Sólo él recibe un identificador que puede no existir, como en la extensión 2a de `RegistrarPedido` (`ARQ` §4.10).
- **Que el bacheo esté entre las progresivas del tramo** es del bacheo. Necesita los datos del tramo, y por eso `Bacheo.Crear` recibe el tramo, no su `Id` (EJ-N2.14).
- **Que el área sea mayor que cero** es del bacheo, con sus propios datos.

**Qué no es:**
- **Dos casos de uso encadenados por la pantalla**, «buscar tramo» y después «crear bacheo». Si el tramo se borra en el medio, nadie lo nota, y la regla queda en el formulario.
- **Un repositorio por entidad tocada.** Hay uno por raíz de agregado ([T-N1.5.2](#t-n1-5-2) define el agregado). En el laboratorio, `Pedido` es la raíz y sus `ItemPedido` no tienen repositorio propio (`ARQ` §4.1 y §4.4). En el caso, el bacheo tiene identidad y estado propios, se consulta y se marca reparado (HC-6): es su propia raíz, y cuelga del tramo por su `TramoId`.

El artefacto que deja esta sección es la forma del alta del bacheo, con cada regla en su dueño. La usará EJ-N1.16 al sumar el bacheo como extensión, después de comparar el método tradicional con SDD sobre el alta del tramo.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El tramo es la entidad que se busca; su alta ya está ([T-N1.5.1](#t-n1-5-1)) | — |
| E2 | Es el alta del bacheo con catálogo: HC-5. El estado inicial, «detectado», lo pone `Bacheo.Crear`, no quien pide | — |
| E3 | No aplica: la geometría desde QGIS no pasa por este caso de uso | — |
| E4 | Igual que en el alta del tramo: las pruebas del caso de uso corren sin base | — |
| E5, E6 | No aplica en el compromiso. En la extensión, el hallazgo del camino es otro caso de uso | C2: cliente sin conexión, sólo en la extensión |
| E7 | La historia nombra dos sustantivos (tramo, bacheo) y un verbo (registrar): dos entidades y un caso de uso | C1, abajo |

En C1, EJ-N1.16 compara las dos líneas sobre la porción E1, el alta del tramo, con B y con C. El bacheo entra como extensión: es el cambio que llega después por la especificación.

#### 4. Ejemplos concretos

**EJ-N1.16 (AC, integración).** Demuestra la misma porción construida con el método tradicional (B) y con SDD (C): `AltaDeTramo` con B y con C, y el bacheo como extensión. Precondiciones: la cadena de ejemplos hasta el alta del tramo, y las guías 3 y 5 para los dos métodos. Resultado esperado: dos implementaciones con la misma arquitectura y el mismo resultado, comparadas en `Comparacion.md`. Dónde: [`Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md`](../../Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md) del repositorio de guías, con las dos implementaciones en `B-Tradicional/` y `C-Con-SDD/`. Esta guía no repite la salida.

**El modelo: `RegistrarPedido`** (Lab-Documentos, `ARQ` §4.10, compilado). El handler busca cada producto por su repositorio, delega las reglas en las entidades, guarda el pedido y confirma una vez:

```csharp
// Variantes/Pedidos/Application/Pedidos/Commands/RegistrarPedido/RegistrarPedidoHandler.cs, l. 19-34
public async Task<PedidoRegistrado> Handle(RegistrarPedidoCommand command, CancellationToken ct = default)
{
    var pedido = Pedido.Create(_reloj.GetUtcNow().UtcDateTime);

    foreach (var item in command.Items)                                    // pasos 2 y 3
    {
        var producto = await _productos.GetByIdAsync(item.ProductoId, ct)
            ?? throw new DomainException($"No existe el producto {item.ProductoId}."); // 2a
        pedido.AgregarItem(producto, item.Cantidad);                       // 3a y 3b, en Domain
    }

    pedido.Confirmar();                                                    // 4a, en Domain
    _pedidos.Add(pedido);
    await _unitOfWork.SaveChangesAsync(ct);                                // una sola confirmación
    return new PedidoRegistrado(pedido.Id, pedido.Total);                  // paso 5
}
```

Salida registrada (`Variantes/capturas/V02-registrar-pedido.txt`, revisión `203ebd7`), sus dos primeras escenas:

```text
Escenario principal: registrado, total 21000
   pedidos guardados: 1, confirmaciones: 1
2a producto inexistente: DomainException: No existe el producto 00000000-0000-0000-0000-000000000000.
   pedidos guardados: 1, confirmaciones: 1
```

Cómo leerla: el rechazo 2a no mueve los contadores. Es la garantía mínima del enunciado, «si el pedido se rechaza, no se guarda nada» (`ARQ` §4.10). Las otras tres extensiones (3a, 3b y 4a) terminan igual, en la misma captura.

**El traslado al bacheo** (ILUSTRATIVO, no compilado). El caso de uso construido es `AltaDeBacheoHandler`, en EJ-N4.11 ([U-N4.3](Arquitectura-NET-Clean-4-Panel.md#u-n4-3)), con su salida; este fragmento muestra sólo el traslado de la forma. Usa `ITramoRepository.GetByIdAsync` y `Bacheo.Crear(tramo, progresivaKm, areaM2)`, que existen en EJ-N2.14 ([U-N2.7](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7)). El puerto `IBacheoRepository` no está en EJ-N2.14, donde el bacheo se guarda por el contexto de EF Core, sin repositorio propio; lo suma EJ-N4.11. Este fragmento queda SIN VERIFICAR: lo que corre es el caso de uso de EJ-N4.11, que busca el tramo por su código.

```csharp
// ILUSTRATIVO, no compilado: la forma del alta del bacheo, trasladada de RegistrarPedido.
public record AltaDeBacheoCommand(Guid TramoId, decimal ProgresivaKm, decimal AreaM2);

public async Task<Guid> Handle(AltaDeBacheoCommand command, CancellationToken ct = default)
{
    var tramo = await _tramos.GetByIdAsync(command.TramoId, ct)
        ?? throw new DomainException("El tramo no existe.");                    // regla del alta (como 2a)
    var bacheo = Bacheo.Crear(tramo, command.ProgresivaKm, command.AreaM2);     // reglas del bacheo
    await _bacheos.AddAsync(bacheo, ct);                                        // IBacheoRepository: el de EJ-N4.11
    await _unidadDeTrabajo.ConfirmarAsync(ct);                                  // una sola confirmación
    return bacheo.Id;
}
```

#### 5. Preguntas guía

- En HC-5, ¿qué criterio decide el caso de uso, cuál `Bacheo.Crear` y cuál ninguno de los dos, porque es de la pantalla?
  - *Pista:* [T-N1.5.4, parte 2](#t-n1-5-4), el reparto de reglas en tres puntos. Los criterios de HC-5 están en `Caso-De-Estudio.md` §3.2.
- ¿Por qué `Bacheo.Crear` recibe el `Tramo` y no su `Id`? ¿Qué regla no podría hacer cumplir con el `Id` solo?
  - *Pista:* [T-N1.5.4, parte 2](#t-n1-5-4), el segundo punto del reparto, y la plantilla de la parte 7.
- Si el alta registrara tres bacheos de una vez y el tercero estuviera fuera del tramo, ¿cuántos quedan guardados? ¿Qué línea lo decide?
  - *Pista:* [T-N1.5.4, parte 4](#t-n1-5-4): `RegistrarPedido` y el «Cómo leerla» de su salida.
- ¿Cuándo no aplica? Cuando la segunda entidad no se busca ni se cambia, sólo se nombra por su `Id` y la base hace cumplir que exista. Entonces es un caso de uso de una entidad, y la existencia la prueba la base, contra PostgreSQL ([U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4)).
  - *Pista:* el primer punto del reparto de [T-N1.5.4, parte 2](#t-n1-5-4), y lo que frena la base en [T-N1.4.3, parte 2](#t-n1-4-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El formulario busca el tramo, y si lo encuentra llama a «crear bacheo» | Un caso de uso busca el tramo y crea el bacheo; la pantalla sólo arma el command |
| El handler compara la progresiva del bacheo con la del tramo | `Bacheo.Crear` recibe el tramo y hace cumplir la regla |
| Dos confirmaciones, una por entidad | Una sola, al final |
| `IItemDeAlgoRepository` para una parte que no existe fuera de su raíz | Un repositorio por raíz de agregado |

**Antipatrones.** Un caso de uso por entidad, que obliga a la pantalla a orquestar. La regla «dentro del tramo» escrita en el handler o en el formulario. Buscar la segunda entidad dentro de la primera, con el repositorio pasado como argumento a la entidad.

**Puntos clave.**
- Una intención, un caso de uso, aunque toque dos entidades.
- La existencia de lo que llega por identificador es del caso de uso; lo que pide datos de las dos entidades, de la que se crea.
- Se confirma una vez, al final.

#### 7. Anexo

La plantilla del caso de uso es la de [T-N1.5.1](#t-n1-5-1), parte 7. Con dos entidades se le suman tres campos:

| Campo | Pregunta que lo completa |
| --- | --- |
| Entidad que se busca | ¿Qué llega por identificador y puede no existir? Esa regla es del caso de uso |
| Entidad que se crea | ¿Qué datos de la otra necesita para sus reglas? Se los pasa la entidad, no el `Id` |
| Raíces de agregado | ¿Cuál se guarda por su propio repositorio, y cuál viaja dentro de otra? |

**Lista de verificación.**
- [ ] Cada criterio de HC-5 tiene un dueño: el caso de uso, `Bacheo.Crear` o la pantalla.
- [ ] El rechazo por tramo inexistente no guarda ni confirma nada.
- [ ] Hay una sola confirmación.
- [ ] Lo que no se compiló está marcado ILUSTRATIVO.

**Fuentes.** [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos): `ARQ` §4.1, §4.4 y §4.10 (revisión `19fa5b9`); captura `Variantes/capturas/V02-registrar-pedido.txt` (revisión `203ebd7`, SDK 10.0.400). Martin, [*The Clean Architecture*](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) (2012). Repositorio de guías: `01-Marco-De-Referencia/Caso-De-Estudio.md`, HC-5 y HC-6; `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/` (`Bacheo.Crear`).

<a id="u-n1-9-cierre"></a>
## U-N1.9 (cierre) Del esquema vista, servicio y DAL a Clean: problemas, preguntas y clases

Viene de [U-N1.9](#u-n1-9); se lee después de [U-N1.5](#u-n1-5). Los escenarios E1 a E7 y los contextos C1 a C5 están en el [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios).

<a id="t-n1-9-3"></a>
### T-N1.9.3 Las preguntas que ubican cada pieza

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.18 (AC, documento); EJ-N1.17 (AC; ejemplo base, ver [U-N1.9](#u-n1-9)); EJ-N1.12 (cadena, ver [U-N1.4](#u-n1-4)); EJ-N1.13 (cadena, ver [T-N1.5.1](#t-n1-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir en qué capa va una clase preguntándole por qué motivo cambiaría, con seis preguntas fijas que dan la pieza y la capa.

**Qué se necesita.** La apertura ([T-N1.9.1](#t-n1-9-1), [T-N1.9.2](#t-n1-9-2)), la entidad `Tramo` de [U-N1.4](#u-n1-4) y el caso de uso del alta de [U-N1.5](#u-n1-5).

En la apertura, una sola clase, `Models/Tramo.cs`, era la tabla, el formulario, la respuesta y el lugar de algunas reglas. En Clean esa misma información se reparte en varias clases que al principio se parecen mucho y por eso parecen duplicadas. Esta sección da el criterio para no separar de más ni de menos: cada clase responde una pregunta y cambia por un motivo. La tabla de las seis preguntas es también la lista de verificación que usa [T-N1.9.4](#t-n1-9-4) para traducir el alta clase por clase.

#### 2. Definición

**¿Por qué motivo cambiaría esta clase: porque cambia el negocio, lo que quiere hacer el usuario, la pantalla, el contrato o la tabla?**

**Respuesta: cada clase responde una sola pregunta y cambia por un solo motivo; la pregunta que responde da su pieza y su capa.**

Resuelve el «¿dónde pongo esto?» sin mirar carpetas ni copiar un ejemplo. La guía de arquitectura de referencia lo dice así: las clases que viajan entre capas «se parecen mucho al principio —tienen los mismos campos— y por eso parecen duplicadas. Se separan porque cada una responde una pregunta distinta y cambia por un motivo distinto. Cuando dos de ellas cambiarían siempre juntas y por el mismo motivo, sobra una» (`ARQ` §7). **Qué no es:** una clase por capa y por concepto siempre. Con una sola aplicación y sin reglas alcanza una clase; con reglas que proteger, dos (la entidad y lo que la pantalla enlaza); las demás aparecen cuando aparece su motivo, como una API que consume otro proceso (`ARQ` §7.6, tabla «Clases por concepto»). La última frase de la cita es el freno: si dos clases cambian siempre juntas, sobra una. La idea de «un solo motivo para cambiar» tiene nombre en la bibliografía: el principio de responsabilidad única, de Robert C. Martin. Acá se usa como criterio de esta guía, y la cita de Martin queda SIN VERIFICAR.

**¿Con qué lista corta se decide la capa de cualquier clase del alta?**

**Respuesta: seis, una por motivo de cambio: lo que quiere hacer el usuario, la regla que vale siempre, con qué se guarda, qué se le promete al consumidor, qué necesita la pantalla y qué forma tiene la tabla.**

| Pregunta | Pieza | Capa | Dónde se enseña |
| --- | --- | --- | --- |
| ¿Qué quiere hacer el usuario? | Caso de uso: command y handler | Application | [T-N1.5.1](#t-n1-5-1); `ARQ` §7.1 |
| ¿Qué regla vale siempre, se guarde como se guarde? | Entidad y su regla | Domain | [U-N1.4](#u-n1-4); `ARQ` §7.1 |
| ¿Con qué se guarda o se consulta? | Implementación del puerto (repositorio, consulta) | Infrastructure | [T-N1.5.2](#t-n1-5-2); el código, EJ-N2.7, en [U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1) y [U-N2.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3) |
| ¿Qué se le promete al consumidor de la API? | Request y response | WebAPI y `Contracts` | [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5) |
| ¿Qué necesita mostrar o editar esta pantalla? | ViewModel o form model | Cliente (el panel) | N4, la parte del panel de esta guía |
| ¿Qué forma tiene la tabla? | Configuración de EF Core con la Fluent API; un modelo de persistencia aparte sólo si la base es ajena | Infrastructure | [U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1); `ARQ` §7.2, L2238-L2240 |

La primera, la cuarta, la quinta y la sexta están en la tabla «Los objetos y su pregunta» de `ARQ` §7.1, que da también cuándo cambia cada objeto y cuándo existe; la segunda también, con otra redacción («¿Qué es verdad en el negocio?»). La tercera resume lo que Microsoft dice de ese proyecto: «The Infrastructure project typically includes data access implementations» (Microsoft Learn, *Common web application architectures*, `MS`, «Infrastructure»). La última pregunta tiene una respuesta corta: «casi nunca hace falta» un modelo de persistencia aparte, porque «EF Core mapea la Entity desde afuera con la configuración Fluent API»; se justifica cuando la base es heredada y tiene nombres «que no conviene arrastrar al dominio» (`ARQ` §7.2). Un **ViewModel** es la clase con lo que una pantalla muestra; un **form model**, la clase con lo que un formulario edita. Las dos se ubican aquí y se enseñan en N4. **Qué no es:** una lista de carpetas. La pregunta ubica la pieza aunque el proyecto no tenga todavía la carpeta, y una carpeta con el nombre correcto no garantiza nada si la clase responde dos preguntas.

**Los puertos.** La tercera fila ubica la implementación, no la interfaz. La interfaz del puerto vive con quien pregunta: en `Domain` si la necesita el dominio, como `ITramoRepository`, o en `Application` si la necesita sólo el caso de uso, como `IConsultaDeRutas` e `IUnidadDeTrabajo` (el criterio de esta guía, en [T-N1.5.2](#t-n1-5-2); la regla que lo permite, en [T-N1.2.1](#t-n1-2-1)). Su implementación es la que responde «¿Con qué se guarda o se consulta?» y va en Infrastructure. Por eso un puerto no necesita una séptima pregunta: se ubica con la pregunta de quien lo usa.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Ubicar cada clase del alta del tramo: command, handler, entidad, puertos, configuración, request y response | C1: con B la tabla es la lista de verificación de cada clase; con C entra como restricción de la constitución ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)). C2: la fila de la pantalla vale para el panel; la app móvil tiene sus propios modelos de pantalla |
| E2 | Las mismas seis preguntas ubican el alta del bacheo con catálogo ([T-N1.5.4](#t-n1-5-4)) | C5: que un dato pueda faltar es una regla del dominio, no de la pantalla |
| E3 | La pregunta «¿con qué se guarda?» separa la escritura desde QGIS de la del panel: las dos llegan a la misma tabla por caminos distintos | Criterio de esta guía; se trata en [U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) |
| E4 | No aplica: dónde va cada clase no cambia al levantar en otra computadora | — |
| E5, E6 | No aplica: fuera del compromiso de la guía 1 | — |
| E7 | La tabla sirve para estimar las clases de una historia antes de escribir código | Con B, en la partición de la historia en tareas (guía 3, [U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4)) |

#### 4. Ejemplos concretos

**EJ-N1.17 (AC; ejemplo base, ver [U-N1.9](#u-n1-9)).** Esta sección le hace las seis preguntas a `Models/Tramo.cs` (completo en [T-N1.9.1](#t-n1-9-1)). Responde cuatro a la vez, y por eso cambia por cuatro motivos:

| Pregunta | Qué de `Models/Tramo.cs` la responde | Medido |
| --- | --- | --- |
| ¿Qué forma tiene la tabla? | La clase entera, con `[Precision(9, 3)]` (L25, L29) | La base devuelve `12.500` y guarda `12.346` (pasos 3 y 4) |
| ¿Qué regla vale siempre? | `[Required]`, `[StringLength]`, `[Range]` (L15-L30), que sólo comprueba la página | Por el servicio no se cumplen (paso 3) |
| ¿Qué necesita editar esta pantalla? | `[BindProperty] public Tramo Tramo` en la página del alta | El formulario no se corrió: SIN VERIFICAR |
| ¿Qué se le promete al consumidor? | El JSON del listado, que es la clase tal cual | Una propiedad nueva aparece en el JSON (paso 7) |

**EJ-N1.12 y EJ-N1.13 (cadena; ver [U-N1.4](#u-n1-4) y [T-N1.5.1](#t-n1-5-1)), y los pasos siguientes de la cadena.** En Clean cada pregunta tiene su clase. El ejemplo más claro de «se parecen, pero cambian por motivos distintos» son el command del caso de uso y el request de la API, que llevan los mismos cuatro datos:

```csharp
// EJ-N1.13: src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoCommand.cs (sin el using)
/// <summary>Lo que la persona de carga quiere hacer: dar de alta un tramo, con estos datos.</summary>
public record AltaDeTramoCommand(
    string Codigo,
    Superficie Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm);
```

```csharp
// EJ-N3.3: src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs (sin el using ni el comentario)
public record AltaDeTramoRequest(
    string? Codigo,
    [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
    [Required] decimal? ProgresivaOrigenKm,
    [Required] decimal? ProgresivaDestinoKm);
```

El command responde «¿qué quiere hacer el usuario?» y cambia si cambia el caso de uso; ya trae la superficie como el `enum` del dominio. El request responde «¿qué se le promete al consumidor?» y cambia, con cuidado, si cambia el contrato: trae la superficie como palabra del catálogo y todo puede venir vacío, porque es lo que manda alguien de afuera. Sus atributos controlan la forma del pedido y no las reglas del tramo, como dice el comentario del mismo archivo (`AltaDeTramoRequest.cs:L9-L12`). Del lado de la respuesta, `TramoResponse` (EJ-N3.16) declara qué publica la API de un tramo: «Lo que no está aquí no sale, aunque la entidad lo tenga» (`TramoResponse.cs:L10`). Es la respuesta a P3: en EJ-N1.17, `cargadoPor` salía porque estaba en la tabla.

**EJ-N1.18 (AC, documento).** Demuestra las seis preguntas aplicadas al alta del tramo y la traducción de nombres de EJ-N1.17 a la cadena. Precondiciones: haber leído esta sección y [T-N1.9.4](#t-n1-9-4). Resultado esperado: dos tablas, «historia → clase → capa → pregunta» y «de EJ-N1.17 a EJ-N1.11, 1.12 y 1.13», donde cada clase nombrada existe en el ejemplo que se indica. Por ser un documento, su salida es una comprobación: un `git grep` por cada clase, método o línea que nombran las dos tablas, en el ejemplo que indican. Las 19 búsquedas encuentran lo que buscan (`03-Metodos-Y-Marcos/Historia-Clase-Capa-Pregunta.SALIDA.md`). Dónde: `03-Metodos-Y-Marcos/Historia-Clase-Capa-Pregunta.md` del repositorio de guías. Ese documento resume y remite: el comparativo lo enseña esta unidad, que es su dueña. Esta sección usa su §2, que es la tabla de la parte 2.

#### 5. Preguntas guía

- Tenés dos clases con los mismos campos, una en Application y otra en `Contracts`. ¿Qué pregunta harías para decidir si sobra una?
  - *Pista:* el command y el request de [T-N1.9.3, parte 4](#t-n1-9-3), con la tabla de la parte 2.
- ¿Por qué motivos cambiaría hoy `Models/Tramo.cs` de EJ-N1.17? Nombrá uno por fila de la tabla.
  - *Pista:* la tabla de EJ-N1.17 en [T-N1.9.3, parte 4](#t-n1-9-3).
- Un compañero agrega `CargadoPor` a `TramoResponse` «porque está en la tabla». ¿Qué pregunta le hacés, y qué dice el caso de estudio de ese dato?
  - *Pista:* la fila «¿Qué se le promete al consumidor de la API?» de [T-N1.9.3, parte 2](#t-n1-9-3) y el bloque P3 de [T-N1.9.2, parte 2](#t-n1-9-2).
- ¿Dónde va la regla «el código no se repite», si para saberlo hay que preguntarle a la base?
  - *Pista:* [T-N1.5.2](#t-n1-5-2), y «Los puertos», en [T-N1.9.3, parte 2](#t-n1-9-3).
- ¿Cuándo no aplica? Cuando no hay reglas que proteger ni otro cliente: una sola clase responde bien las preguntas que existen, y separar sería ceremonia (`ARQ` §7.6).
  - *Pista:* las filas «No aplica» de [T-N1.9.3, parte 3](#t-n1-9-3) y [T-N1.7.1](#t-n1-7-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «`AltaDeTramoRequest` y `AltaDeTramoCommand` son iguales: borro uno» | «Tienen los mismos campos, pero uno cambia con el contrato y el otro con el caso de uso; y ya difieren en la superficie» |
| «Creé `TramoDbModel` porque Clean pide un modelo de persistencia» | «La tabla se configura con `TramoConfiguration`; un modelo aparte sólo si la base es ajena» |
| «Va en Application porque está en esa carpeta» | «Va en Application porque responde qué quiere hacer el usuario» |
| Una clase por capa para cada concepto, desde el primer día | Una clase más cuando aparece un motivo de cambio distinto |

**Antipatrones.** Separar por simetría (cinco clases por concepto «porque así es Clean»); juntar por parecido (una clase para la tabla, la regla y el contrato «porque tienen los mismos campos»); ubicar por carpeta; inventar una séptima pregunta para justificar una clase.

**Puntos clave.**
- Cada clase responde una pregunta y cambia por un motivo.
- Seis preguntas dan la pieza y la capa de cualquier clase del alta.
- Si dos clases cambiarían siempre juntas y por el mismo motivo, sobra una.
- En el esquema clásico, `Models/Tramo.cs` respondía cuatro preguntas: por eso un cambio en la tabla llegaba a la pantalla.

#### 7. Anexo

La plantilla de la tabla de las preguntas es la §2 de `03-Metodos-Y-Marcos/Historia-Clase-Capa-Pregunta.md` (EJ-N1.18). Comentada:

| Columna | Pregunta que la completa |
| --- | --- |
| Pregunta | ¿Por qué motivo cambiaría esta clase? Se elige una de las seis; si caben dos, la clase se parte |
| Pieza | ¿Qué tipo de objeto responde esa pregunta en Clean? |
| Capa | ¿En qué proyecto vive esa pieza, según la regla de dependencia ([T-N1.2.1](#t-n1-2-1))? |

**Lista de verificación.**
- [ ] Cada clase nueva tiene una sola pregunta anotada.
- [ ] Ninguna pareja de clases cambia siempre junta por el mismo motivo.
- [ ] La clase de la tabla no es la respuesta de la API ni el modelo del formulario, salvo que el escenario lo justifique (`ARQ` §7.6).
- [ ] Lo que la API publica está decidido en el response, no heredado de la tabla.

**Fuentes.** [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público, consultado el 2026-12-09), revisión `19fa5b9`: [`ARQ`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md) §7 (L2111), §7.1, §7.2 (L2238-L2240) y §7.6. Microsoft Learn, [*Common web application architectures*](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures) (`MS`), apartado «Infrastructure», consultado el 2026-12-09. Repositorio de guías: `03-Metodos-Y-Marcos/Historia-Clase-Capa-Pregunta.md` (EJ-N1.18), §2; `Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/SALIDA.md`, 2026-12-09; `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/`, `EJ-N3.3-Endpoints-Tramo/` y `EJ-N3.16-DTO-Y-Mapeo/`.

<a id="t-n1-9-4"></a>
### T-N1.9.4 Del backlog a las clases: el alta del tramo en los dos esquemas

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.18 (AC, documento; ver [T-N1.9.3](#t-n1-9-3)); EJ-N1.17 (AC; ejemplo base, ver [U-N1.9](#u-n1-9)); EJ-N1.13 (cadena, ver [T-N1.5.1](#t-n1-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A partir de una historia del backlog y llegar a sus clases C#, cada una en su capa, y a hacer lo mismo con código que ya existe en el esquema clásico: partir un método que hace todo en las piezas que responden cada pregunta.

**Qué se necesita.** [T-N1.9.3](#t-n1-9-3) y el código de EJ-N1.13 ([U-N1.5](#u-n1-5)). La historia HC-2 está dada en `Caso-De-Estudio.md` §3.2.

Es la respuesta a una pregunta que trae casi todo el que empieza: «¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?». La respuesta tiene dos mitades. Desde la historia: cada intención es un caso de uso en Application, cada regla que vale siempre va a la entidad en Domain, y lo que hay que preguntar afuera va por un puerto. Desde el código clásico: `TramoService.Guardar` se parte por pregunta, y cada parte va a la pieza que la responde. Las dos mitades llegan al mismo lugar, y se comprueba con las mismas siete reglas del alta, que en Clean se prueban sin base.

#### 2. Definición

**«¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?»**

**Respuesta: un caso de uso por cada intención de la historia, en Application; las reglas que valen siempre, en la entidad de Domain; y lo que el caso de uso necesita saber o guardar, detrás de un puerto que Infrastructure implementa.**

La capa de aplicación es donde vive lo que el usuario quiere hacer. En HC-2, «quiero registrar un tramo» es una intención: un command (`AltaDeTramoCommand`) y su handler (`AltaDeTramoHandler`), como enseñó [T-N1.5.1](#t-n1-5-1). Sus criterios de aceptación se reparten con las preguntas de [T-N1.9.3](#t-n1-9-3): «la progresiva de destino tiene que ser mayor» vale para todo tramo y va a `Tramo.Crear`; «el código no se repite» y «la ruta existe» son reglas del alta y van al handler, que pregunta por puertos. **Qué no es:** mover archivos a carpetas con nombres de capa. «Separar en carpetas dentro de un mismo proyecto: una carpeta no restringe nada» (`ARQ` §2.3); lo que cambia es qué clase responde qué pregunta y qué referencias permite cada proyecto. Cómo se parte la historia en tareas técnicas es de la guía 3, [U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4).

**¿Cómo se llama la organización en que cada pedido de la pantalla es un procedimiento que valida, consulta y guarda de una vez?**

**Respuesta: *Transaction Script*: un procedimiento por pedido, con la lógica adentro.**

Fowler lo define así: «Organizes business logic by procedures where each procedure handles a single request from the presentation» ([Fowler, *Transaction Script*](https://martinfowler.com/eaaCatalog/transactionScript.html)). `TramoService.Guardar` es uno. La alternativa es el *Domain Model*, «An object model of the domain that incorporates both behavior and data» ([Fowler, *Domain Model*](https://martinfowler.com/eaaCatalog/domainModel.html)): `Tramo` con su método `Crear`, que guarda los datos y además decide qué tramo puede existir. **Qué no es:** un error de principiante. Con una sola aplicación y pocas reglas es la organización legítima, y el costo aparece «cuando se suma un segundo cliente» o «cuando las reglas empiezan a repetirse en varias páginas» (`ARQ` §7.6).

**¿Qué pasa con cada pieza del servicio clásico cuando el alta se escribe en Clean?**

**Respuesta: cada pieza recibe un nombre que dice su papel, y algunas sólo cambian si tienen un motivo.**

La guía de arquitectura de referencia lo traduce en una tabla (`ARQ` §7.4): el método `Add(...)` del servicio pasa a ser un handler, «El método pasa a ser una clase, con sus dependencias por constructor»; la clase plana de `Models/` que el ORM mapea pasa a ser entidad, pero «Solo cambia si tiene reglas»; y el `DbContext` inyectado en el servicio pasa a repositorio «Solo si hace falta una interfaz propia». **Qué no es:** una traducción uno a uno. `Guardar` no se convierte en una sola clase: se parte en cuatro lugares, como muestra la parte 4.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | HC-2 traducida a clases, desde la historia y desde el código clásico | C1: abajo. C4: la superficie pasa de `string` a un `enum` del dominio |
| E2 | La misma traducción para el bacheo: HC-5 da un caso de uso con dos entidades ([T-N1.5.4](#t-n1-5-4)) | C5: que un dato falte se decide en el dominio |
| E3 | No aplica en este tema: la edición desde QGIS no pasa por el caso de uso del alta | — |
| E4 | No aplica: la traducción no cambia cómo se levanta el sistema | — |
| E5, E6 | No aplica: fuera del compromiso de la guía 1 | — |
| E7 | De la historia a las clases es el último paso antes de escribir código; la tabla estima cuántas clases pide cada historia | Se apoya en las tareas de [U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4) |

**En C1, B frente a C.** Con B, la historia se parte en tareas por capa (guía 3, [U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4)), y la tabla de [T-N1.9.3](#t-n1-9-3) es la lista de verificación de cada clase. Con C, la misma tabla entra como restricción de la constitución y del plan de la especificación (guía 5, [T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)), y el código es asistido. La verificación es la misma en los dos: la prueba de la regla corre sin base.

#### 4. Ejemplos concretos

**EJ-N1.17 y EJ-N1.13 (ver [U-N1.9](#u-n1-9) y [T-N1.5.1](#t-n1-5-1)).** El alta del tramo en los dos esquemas. EJ-N1.17 tiene un proyecto; EJ-N1.13, seis proyectos (Domain, Application, Infrastructure, Contracts, WebAPI y Panel) con sus pruebas. Lo que en EJ-N1.17 es un método, `TramoService.Guardar` (completo en [T-N1.9.1](#t-n1-9-1)), en EJ-N1.13 es el handler, que delega las reglas que valen siempre en el dominio y pregunta lo demás por sus puertos. El handler completo está en [T-N1.5.1](#t-n1-5-1); aquí va su método:

```csharp
// EJ-N1.13: src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs, L22-L41
public async Task<Guid> Handle(AltaDeTramoCommand command, CancellationToken ct = default)
{
    // Desde la aplicación el código es obligatorio: un tramo incompleto sólo llega desde QGIS.
    var codigo = CodigoDeTramo.Crear(command.Codigo);

    // Regla del alta: el tramo pertenece a una ruta que ya existe. Se le pregunta al puerto, no a la base.
    if (!await _rutas.ExisteAsync(codigo.Ruta, ct))
        throw new DomainException($"La ruta {codigo.Ruta} no existe.");

    // Regla del alta: dos tramos no comparten código. Se le pregunta al puerto, no a la base.
    if (await _repository.ExistsByCodigoAsync(codigo, ct))
        throw new DomainException($"Ya existe un tramo con el código {codigo}.");

    var tramo = Tramo.Crear(codigo, command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
    await _repository.AddAsync(tramo, ct);

    // Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
    await _unidadDeTrabajo.ConfirmarAsync(ct);
    return tramo.Id;
}
```

**El ejercicio: partir `Guardar` por pregunta.** Cada línea del método clásico va a la pieza que responde su pregunta. El resultado es la §4 de EJ-N1.18; éstas son sus filas principales:

| En EJ-N1.17 | Pasa a | Capa | Pregunta |
| --- | --- | --- | --- |
| `TramoService.Guardar` (la intención) | `AltaDeTramoHandler.Handle`, con `AltaDeTramoCommand` | Application | ¿Qué quiere hacer el usuario? |
| La comparación de progresivas (L16) | `Tramo.Crear` | Domain | ¿Qué regla vale siempre? |
| `[Required]` y `[StringLength]` del código | `CodigoDeTramo.Crear` (formato) y el handler (obligatorio en el alta) | Domain y Application | ¿Qué regla vale siempre? ¿Qué quiere hacer el usuario? |
| `[Range]` de las progresivas, y los decimales que nadie revisaba | `Tramo.Crear` (rango y tres decimales) | Domain | ¿Qué regla vale siempre? |
| `db.Rutas.AnyAsync(...)` (L22) | `IConsultaDeRutas.ExisteAsync` (el puerto) | Application | ¿Qué quiere hacer el usuario? Puerto de quien pregunta: sólo el alta |
| `db.Tramos.AnyAsync(...)` (L26) | `ITramoRepository.ExistsByCodigoAsync` (el puerto) | Domain | ¿Qué quiere hacer el usuario? (la regla es del alta). Puerto de quien pregunta: el repositorio de la entidad, en Domain |
| `db.Tramos.Add` y `db.SaveChangesAsync()` (L33-L34) | `ITramoRepository.AddAsync` y `IUnidadDeTrabajo.ConfirmarAsync` | Domain y Application | ¿Qué quiere hacer el usuario? Confirmar una vez, al final del alta. Puertos de quien pregunta: el repositorio en Domain, la unidad de trabajo en Application |
| `Data/TramosContext.cs` | `TramosDbContext` y `TramoConfiguration`, detrás de los puertos (EJ-N2.7) | Infrastructure | ¿Con qué se guarda? ¿Qué forma tiene la tabla? |
| `FechaDeCarga` y `CargadoPor` | Los datos de autoría, que el diccionario v1 todavía no fija | — | Se construyen en [U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) |

Las tres filas de los puertos se ubican con la pregunta de quien los usa ([T-N1.9.3](#t-n1-9-3), «Los puertos»); sus implementaciones están en la fila de `TramosContext` y responden «¿Con qué se guarda?». `IConsultaDeRutas` no es un repositorio de rutas: para saber si una ruta existe le alcanza un puerto de consulta. Es el «Solo si hace falta una interfaz propia» de `ARQ` §7.4.

```mermaid
flowchart LR
  W["WebAPI<br/>TramosController.Alta"] --> A["Application<br/>AltaDeTramoHandler<br/>IConsultaDeRutas, IUnidadDeTrabajo"]
  W --> I["Infrastructure<br/>TramoRepository, ConsultaDeRutas,<br/>UnidadDeTrabajo, TramosDbContext"]
  W --> C["Contracts"]
  P["Panel"] --> C
  I --> A
  A --> D["Domain<br/>Tramo.Crear, CodigoDeTramo<br/>ITramoRepository"]
```

Las flechas son las seis referencias entre proyectos que declaran los `.csproj` de la cadena (las mismas en EJ-N1.13 y en EJ-N3.3): ninguna sale de Domain ni de Application hacia afuera. Infrastructure no referencia a Domain: los tipos de Domain le llegan a través de Application. Infrastructure y la WebAPI con sus clases son de los pasos siguientes de la cadena (EJ-N2.7 y EJ-N3.3); en EJ-N1.13 esos proyectos todavía no tienen esas clases.

**La comprobación: las mismas siete reglas en los dos esquemas.** La columna de EJ-N1.17 es su paso 3, contra PostgreSQL; la de EJ-N1.13, las siete pruebas de `AltaDeTramoHandlerTests`, que en el paso 6 de la salida de EJ-N1.17 pasaron con la base apagada en 87 ms.

| Regla del alta (HC-2) | EJ-N1.17: quién la comprueba y qué pasó | EJ-N1.13: quién la comprueba |
| --- | --- | --- |
| El alta válida guarda el tramo | El servicio, con la base: `Guardado: RN99990040, ruta RN9999, km 20.000 a 31.500` | El handler; confirma una vez |
| El código repetido se rechaza | El servicio, preguntándole a la base | El handler, por `ITramoRepository` |
| La ruta que no existe se rechaza | El servicio, preguntándole a la base | El handler, por `IConsultaDeRutas` |
| El código vacío se rechaza | La página; por el servicio, `ArgumentOutOfRangeException` | `CodigoDeTramo.Crear`, desde el handler |
| El destino antes del origen se rechaza | El servicio | `Tramo.Crear` |
| La progresiva fuera de rango se rechaza | La página; por el servicio, la base (`22003`) | `Tramo.Crear` |
| Más de tres decimales se rechaza | Nadie: la base guarda `12.346` | `Tramo.Crear` |

Al pasar a Clean cambian de dueño el destino antes del origen (del servicio a `Tramo.Crear`), el código vacío (de la página a `CodigoDeTramo.Crear`, llamado desde el handler), el rango (de la página y la columna a `Tramo.Crear`) y los decimales (de nadie a `Tramo.Crear`); la ruta que no existe y el código repetido siguen en quien atiende el alta, ahora el handler. Y las siete pueden comprobarse sin base. El punto 2 de la definición de terminado del Plan de Trabajo de la PPS (Anexo B; [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3)) pide: «Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias». Criterio de esta guía para leerlo en Clean: las reglas del alta quedan en el handler, en Application, y las que valen siempre en la entidad, en Domain, a la que el handler llama; las dos se prueban sin base, y eso es lo que el punto pide comprobar. La misma porción del caso hecha con B y con C se compara en la integración EJ-N1.16 ([T-N1.5.4](#t-n1-5-4); [`Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md`](../../Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md)).

**EJ-N1.18 (AC, documento; ver [T-N1.9.3](#t-n1-9-3)).** Esta sección usa su §3, «Historia → clase → capa → pregunta», que recorre HC-2 criterio por criterio, y su §5, que da los cuatro pasos para una historia nueva (anexo).

#### 5. Preguntas guía

- Tomá el criterio de HC-2 «Dado un código que no respeta el formato, como `RX12`, […] el sistema lo rechaza». ¿Qué pregunta le hacés, y a qué clase va?
  - *Pista:* la fila del código en la tabla «El ejercicio» de [T-N1.9.4, parte 4](#t-n1-9-4); las preguntas, en [T-N1.9.3, parte 2](#t-n1-9-3).
- En `TramoService.Guardar`, `tramo.RutaCodigo = tramo.Codigo[..6]` saca la ruta del código. ¿Dónde vive eso en EJ-N1.13, y por qué ahí?
  - *Pista:* el handler de [T-N1.9.4, parte 4](#t-n1-9-4) y `CodigoDeTramo` en [T-N1.1.3, parte 4](#t-n1-1-3).
- Te dan una historia nueva: «Como persona de carga, quiero dar de baja un tramo». ¿Cuántos casos de uso salen, y qué regla preguntarías primero si vale siempre o sólo en la baja?
  - *Pista:* el primer bloque de [T-N1.9.4, parte 2](#t-n1-9-4) y los cuatro pasos de EJ-N1.18, en la parte 7.
- Un compañero mueve `TramoService` a una carpeta `Application/` y dice que ya es Clean. ¿Qué le pedís que muestre?
  - *Pista:* el «Qué no es» del primer bloque de [T-N1.9.4, parte 2](#t-n1-9-4) y el diagrama de la parte 4.
- ¿Cuándo no aplica? Cuando la aplicación es una sola, sin API aparte y con pocas reglas: el *Transaction Script* es la organización correcta, y traducirlo sería ceremonia (`ARQ` §7.6; [T-N1.7.1](#t-n1-7-1)).
  - *Pista:* el segundo bloque de [T-N1.9.4, parte 2](#t-n1-9-4).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «`TramoService` pasa a llamarse `AltaDeTramoHandler`» | «`Guardar` se parte: la intención va al handler, la regla de progresivas a `Tramo.Crear`, y las consultas a dos puertos» |
| «Cada tabla tiene su repositorio» | «Para saber si una ruta existe alcanza un puerto de consulta; un repositorio, sólo si hace falta una interfaz propia» |
| «El controlador guarda los cambios al final» | «El caso de uso confirma una sola vez, con `IUnidadDeTrabajo`, cuando pasaron todas sus reglas» |
| «Las siete reglas están probadas» (contra la base) | «Las siete corren sin base; la integración contra PostgreSQL prueba otra cosa: que se guarda bien» |

**Antipatrones.** Renombrar sin partir; crear una clase por capa para cada concepto «por las dudas»; dejar la regla en el atributo del formulario y llamarla dominio; poner la consulta a la base adentro de la entidad; confirmar desde el controlador.

**Puntos clave.**
- Cada intención de la historia es un caso de uso en Application; cada regla que vale siempre, una regla de la entidad en Domain.
- Lo que el caso de uso necesita de afuera lo pide por un puerto, sin nombrar la base.
- Un método clásico que hace todo se parte por pregunta, no se renombra.
- La prueba de que la traducción está bien: las reglas se comprueban sin base.

#### 7. Anexo

La plantilla es la tabla «Historia → clase → capa → pregunta» de `03-Metodos-Y-Marcos/Historia-Clase-Capa-Pregunta.md` (EJ-N1.18), §3. Comentada:

| Columna | Pregunta que la completa |
| --- | --- |
| Lo que pide la historia | ¿Qué intención o qué criterio de aceptación de la historia, con sus palabras? |
| Clase | ¿Qué clase (o método) lo responde? Si todavía no existe, su nombre propuesto |
| Capa | ¿En qué proyecto vive esa clase? |
| Pregunta que la ubicó | ¿Cuál de las seis preguntas de [T-N1.9.3](#t-n1-9-3) respondió? Si responde dos, la clase se parte |
| Dónde está | ¿En qué ejemplo o en qué archivo se ve? Si falta, A CONSTRUIR |

Para una historia nueva (EJ-N1.18, §5): se parte la historia en lo que pide (la intención, las reglas de sus criterios y lo que el usuario ve); a cada parte se le hace la pregunta de la tabla; si una clase del esquema clásico hace varias cosas, se parte por pregunta; y se comprueba con la prueba: la regla del negocio se prueba sin base.

**Lista de verificación.**
- [ ] Cada criterio de aceptación de la historia tiene una fila y una clase.
- [ ] Cada intención tiene un solo caso de uso, con su command y su handler.
- [ ] Ninguna regla que vale siempre quedó en el handler, ni una regla del alta en la entidad.
- [ ] Ninguna clase de Application o de Domain nombra la base.
- [ ] Las reglas tienen prueba sin base, y la confirmación la hace el caso de uso.

**Fuentes.** Fowler, M., [*Transaction Script*](https://martinfowler.com/eaaCatalog/transactionScript.html) y [*Domain Model*](https://martinfowler.com/eaaCatalog/domainModel.html), catálogo de *Patterns of Enterprise Application Architecture*, consultados el 2026-12-09. [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`: [`ARQ`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md) §2.3 (L423), §7.4 (L2277-L2280) y §7.6 (L2352). Repositorio de guías: `03-Metodos-Y-Marcos/Historia-Clase-Capa-Pregunta.md` (EJ-N1.18), §3 a §5; `Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/`, 2026-12-09, SDK 10.0.403; `01-Marco-De-Referencia/Caso-De-Estudio.md`, HC-2.

<a id="u-n1-6"></a>
## U-N1.6 Estructura física

Marca PPS: esencial; la prueba de arquitectura, esencial (decisión del temario de las guías); [T-N1.6.3](#t-n1-6-3), esencial en la variante de los ejemplos (el panel consume la API)

**Qué es.** El caso de estudio ya tiene sus capas en el papel ([U-N1.2](#u-n1-2)) y sus primeras clases ([U-N1.4](#u-n1-4), [U-N1.5](#u-n1-5)). Esta unidad las lleva al disco: un proyecto por capa, las referencias que cada uno puede tener y lo que pasa cuando alguien agrega una que no debe. El ejemplo vivo es el esqueleto de la guía, EJ-N1.11, el primer paso de la cadena de código que crece de capítulo en capítulo. Que el esqueleto «levanta desde cero» en otra computadora (punto 4 de la definición de terminado) no se evalúa aquí: llega con [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5), en el complemento de Entorno, después de esta guía.

**Para quién.** El practicante que arma el esqueleto del caso en el incremento I1 (E1, el alta del tramo; C2, el cliente web), y quien revisa un cambio ajeno y tiene que decidir si una referencia nueva se acepta.

**Qué deja.** Leer el árbol de una solución y su tabla de referencias permitidas, decir qué proyecto alcanza a cuál (también por transitividad) y provocar y reconocer una referencia prohibida: la que el compilador frena y la que sólo frena una prueba. Se comprueba reproduciendo los pasos 2, 5, 6 y 7 de la salida de EJ-N1.11 y explicando cada código de salida; es la parte de la arquitectura del punto 4 de la definición de terminado: «revisada (…), integrada, y el sistema levanta desde cero» (Plan de Trabajo de la PPS).

**Qué hay que saber antes.**
- [U-N1.2](#u-n1-2) (guía 1, «Regla de dependencia y Clean»): hacia dónde apuntan las referencias.
- [U-N1.3](#u-n1-3) (guía 1, «Inversión e inyección»): por qué la WebAPI referencia a Infrastructure sólo para registrar servicios.
- [U-N1.4](#u-n1-4) y [U-N1.5](#u-n1-5) (guía 1): qué clases van en `Domain` y en `Application`.
- [T-N1.1.2](#t-n1-1-2) (guía 1): proyecto, solución y referencia de proyecto.

**Temas.** [T-N1.6.1 Árbol y referencias permitidas](#t-n1-6-1) · [T-N1.6.2 Carpetas frente a proyectos](#t-n1-6-2) · [T-N1.6.3 `Contracts` y cliente remoto](#t-n1-6-3)

<a id="t-n1-6-1"></a>
### T-N1.6.1 Árbol y referencias permitidas

Marca PPS: esencial · Escenarios: E1 · Ejemplos: EJ-N1.6 (E, SDK 10.0.400) · EJ-N1.11 (AC, con su salida; ver [T-N1.2.1](#t-n1-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer el árbol de carpetas de una solución, a escribir la tabla de qué proyecto puede referenciar a cuál y a explicar por qué un proyecto alcanza los tipos de otro que no referencia.

**Qué se necesita.** La referencia de proyecto ([T-N1.1.2](#t-n1-1-2)) y la regla de dependencia ([T-N1.2.1](#t-n1-2-1)); una terminal con el SDK de `global.json`, o Docker.

En [U-N1.2](#u-n1-2) la regla de dependencia era un dibujo de flechas. Aquí pasa a ser archivos: una carpeta por proyecto, un `.csproj` por carpeta y, en cada `.csproj`, las líneas `<ProjectReference>` que la tabla permite. La tabla es la que se consulta cada vez que alguien quiere sumar una referencia, y por eso vive en un solo lugar. Hay un matiz que sorprende al principio: un proyecto puede usar tipos de otro que no referencia, si los alcanza a través de una referencia que sí tiene. Saberlo evita tomar por violación lo que no lo es.

#### 2. Definición

**¿Qué dice la carpeta de primer nivel de una solución?**

**Respuesta: qué se despliega junto; el árbol de la solución agrupa los proyectos por unidad de despliegue.**

Resuelve dónde buscar cada pieza: en el laboratorio de referencia, `src/Backend/` es lo que se despliega como una unidad, la API; `src/Clients/`, cada cliente, que se despliega por su cuenta; y `src/Contracts/`, el acuerdo entre los dos, que no pertenece a ninguno (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`, §8.1). **Qué no es:** la regla de dependencia. «La regla de dependencia no la dicen las carpetas sino las referencias» (`ARQ`); anidar carpetas por círculos (`src/Backend/Core/Domain/…`) «vuelve a leer la cebolla como contención» (`ARQ` §8.1).

**¿Dónde queda escrito, en un solo lugar, qué proyecto puede apuntar a cuál?**

**Respuesta: en la tabla de referencias permitidas, que da para cada proyecto lo que puede referenciar y lo que no.**

Resuelve la discusión de cada referencia nueva: se mira la tabla, no se opina. En la guía de referencia, «Esta tabla es la única fuente de la regla en la guía; los demás capítulos remiten a ella» (`ARQ`). La de esta guía, con los nombres del caso:

| Proyecto | Puede referenciar | No puede referenciar |
| --- | --- | --- |
| `Tramos.Domain` | nada | todo lo demás |
| `Tramos.Application` | `Domain` | `Infrastructure`, `WebAPI`, `Contracts`, `Panel` |
| `Tramos.Infrastructure` | `Application` (y `Domain`, por transitividad) | `WebAPI`, `Contracts`, `Panel` |
| `Tramos.WebAPI` | `Application`, `Infrastructure` (sólo para registrar servicios), `Contracts` | `Panel` |
| `Tramos.Contracts` | nada | todo lo demás |
| `Tramos.Panel` (cliente remoto) | `Contracts` | `Domain`, `Application`, `Infrastructure`, `WebAPI` |

Sale de `ARQ` §8.3 (L2413-L2421), adaptada al caso en cinco puntos: los proyectos llevan el prefijo `Tramos.`; el cliente remoto es el panel del caso, que consume la API ([T-N1.6.3](#t-n1-6-3)); `Infrastructure` referencia sólo `Application` y alcanza `Domain` por transitividad, como en el código de EJ-N1.11 (`ARQ` admite las dos referencias directas); la WebAPI referencia `Infrastructure` «solo para el contenedor», que aquí se dice «sólo para registrar servicios» ([U-N1.3](#u-n1-3)); y no está la fila del cliente en el mismo proceso, que trata [T-N1.6.3](#t-n1-6-3). **Qué no es:** la lista de `<ProjectReference>` de un proyecto. Esa lista dice lo que el proyecto *tiene*; la tabla dice lo que *puede tener*. Se comparan: lo que aparece en la lista y no en la columna «Puede referenciar» sobra.

**¿Por qué la WebAPI puede usar tipos de `Domain` sin referenciarlo?**

**Respuesta: porque las referencias de proyecto son transitivas: la WebAPI alcanza `Domain` a través de `Application`.**

Resuelve una confusión frecuente: en la tabla, `WebAPI` no tiene a `Domain` en su columna y aun así lo usa. La guía de referencia lo dice así: «las referencias de proyecto son **transitivas**, así que la WebAPI puede usar tipos de `Domain` porque los alcanza a través de `Application`»; en el laboratorio «eso es deseado» (`ARQ`). En EJ-N1.11 se ve medido: la WebAPI no tiene referencia a `Domain` y su ruta `/capas` responde `Domain` igual (parte 4). **Qué no es:** una violación de la regla. La flecha sigue apuntando hacia adentro: lo que llega por transitividad está más adentro que quien lo usa. Si un proyecto no debe ver lo que ven sus referencias, MSBuild permite apagar la transitividad con la propiedad `DisableTransitiveProjectReferences`. La documentación de Microsoft lo dice así: «Set this property to `true` to disable implicit `ProjectReference` items» ([*MSBuild reference for .NET SDK projects*](https://learn.microsoft.com/en-us/dotnet/core/project-sdk/msbuild-props#disabletransitiveprojectreferences), actualizada el 2026-11-19). La guía de referencia aclara que «no se ejercitó en el laboratorio» (`ARQ`), y en esta guía tampoco se corrió.

```mermaid
flowchart LR
  P["Tramos.Panel"] --> K["Tramos.Contracts"]
  W["Tramos.WebAPI"] --> A["Tramos.Application"]
  W --> I["Tramos.Infrastructure"]
  W --> K
  I --> A
  A --> D["Tramos.Domain"]
  W -.->|transitiva| D
```

Las flechas llenas son las `<ProjectReference>` del esqueleto; la punteada es la que la WebAPI recibe sin escribirla. El artefacto que deja esta sección, el esqueleto con su tabla, es el que usa la pregunta siguiente: ¿quién hace cumplir esa tabla, las carpetas o las referencias? ([T-N1.6.2](#t-n1-6-2)).

#### 3. Aplicación por escenario

Los escenarios (E1 a E7) y los contextos (C1 a C5) de estas tablas son los del marco de referencia: [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos).

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo se reparte en el esqueleto: la entidad en `Domain`, el caso de uso en `Application`, el repositorio en `Infrastructure`, el endpoint en `WebAPI` y la pantalla en el panel | C2: el panel es Blazor Interactive Server y es un cliente remoto de la API (C3: en I1 con una entidad de ejemplo; en I2, con el tramo) |
| E2 | El bacheo suma clases a los mismos proyectos; la tabla no cambia | Ninguno: no se agrega un proyecto |
| E4 | El árbol y las referencias viajan en el repositorio: en otra computadora `dotnet build` los sigue sin pasos a mano. La evaluación desde cero es de [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) | C3: cierre del compromiso (I5) |
| E5 | Fuera del compromiso: una app de captura sin conexión sería otro cliente remoto, en `src/Clients/`, con la misma fila de la tabla que el panel | C2: cliente MAUI |
| E7 | Decidir cuántos proyectos hacen falta antes de crearlos: la escalera de [T-N1.7.1](#t-n1-7-1) | C1: con C, la tabla entra en la especificación como restricción |
| E3, E6 | No aplica: la geometría se corrige desde QGIS contra la base, y la revisión en oficina no agrega proyectos | — |

En C1 no hay diferencia de contenido: con B o con C el árbol y la tabla son los mismos; con C, la tabla se escribe antes del código, en la especificación (el temario de las guías).

#### 4. Ejemplos concretos

**EJ-N1.6 (E).** Demuestra el árbol de una solución con proyectos por unidad de despliegue: lo que lista `dotnet sln list`, las carpetas reales y el archivo `.slnx` con sus *solution folders* (carpetas de la solución, que agrupan proyectos en la vista del editor). Precondiciones: ninguna para leerlo; es una captura del laboratorio de referencia, no se vuelve a correr. Resultado registrado: ocho proyectos (`src/Backend/` con Domain, Application, Infrastructure y WebAPI; `src/Clients/` con ConsoleClient; `src/Contracts/`; `tests/Backend/` con dos de pruebas), el mismo orden en las carpetas del disco y en los `<Folder>` del `.slnx`, código de salida 0. Dónde: en el repositorio público Lab-Documentos, la captura `L23-estructura.txt` del laboratorio de la guía de arquitectura, [`Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L23-estructura.txt`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L23-estructura.txt) (revisión `19fa5b9`; el archivo cambió por última vez en `203ebd7`; SDK 10.0.400, 2026-09-18; consultada el 2026-12-09).

**EJ-N1.11 (ver [T-N1.2.1](#t-n1-2-1)).** De este ejemplo, esta sección usa dos pasos: las referencias de cada proyecto y la transitividad. Dónde: `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md` del repositorio de guías, revisión `aa7a889`, pasos 2 y 4 (SDK 10.0.403, 2026-12-09). El árbol es más simple que el de EJ-N1.6: todo en `src/` y `tests/`, porque el esqueleto todavía no despliega nada por separado; la regla no cambia, porque no la dicen las carpetas.

Las referencias, tal como las lista el paso 2 de la salida (se muestra la línea de cada proyecto; la salida completa está en `SALIDA.md`):

```text
$ dotnet list src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference
There are no Project to Project references in project src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj.
$ dotnet list src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj reference
../EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
$ dotnet list src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj reference
../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
$ dotnet list src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj reference
../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
../EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
$ dotnet list src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj reference
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
```

`Contracts` tampoco tiene referencias. Cada línea coincide con la columna «Puede referenciar» de la tabla de la parte 2.

La transitividad, en el archivo que se escribe a mano. Cada capa tiene una sola clase, `Capa`, con una constante `Nombre` («Domain», «Application»…): no es lógica del caso, sirve para ver qué alcanza cada proyecto. El `Program.cs` de la WebAPI:

```csharp
// src/EJ-N1.11.Tramos.WebAPI/Program.cs
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Las capas que la WebAPI alcanza por sus referencias. Domain no está referenciado
// directamente: llega a través de Application, porque las referencias son transitivas.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

app.Run();
```

Resultado registrado (paso 4, con la WebAPI corriendo en `http://127.0.0.1:5080`):

```text
$ curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5080/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200
```

`Domain` está en la lista aunque el `.csproj` de la WebAPI no lo nombra. La prueba `Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI` comprueba lo mismo con la API corriendo dentro de la prueba (paso 3: 5 pruebas en verde).

#### 5. Preguntas guía

- Te piden sumar la referencia `Application → Contracts` para devolver directamente el tipo de respuesta: ¿qué fila de la tabla mirás, y qué cuesta aceptarla?
  - *Pista:* la fila de `Tramos.Application` en la tabla de [T-N1.6.1, parte 2](#t-n1-6-1), y el campo «Nota» de la plantilla de la parte 7.
- En la salida de `dotnet list … reference` de la WebAPI no aparece `Domain`: ¿es un error? ¿Cómo lo comprobás sin leer el código?
  - *Pista:* [T-N1.6.1, parte 2](#t-n1-6-1), el bloque «¿Por qué la WebAPI puede usar tipos de `Domain` sin referenciarlo?», y el resultado del paso 4 en la parte 4.
- ¿Sobra alguna referencia en el esqueleto? Compará cada lista con la tabla.
  - *Pista:* la salida del paso 2 en [T-N1.6.1, parte 4](#t-n1-6-1), contra la tabla de la parte 2.
- ¿Cuándo no aplica? Cuando la solución tiene un solo proyecto: no hay nada que se despliegue por separado ni un contrato compartido, y el árbol completo no hace falta (`ARQ` §8.6). La tabla vuelve a servir en cuanto se suma el segundo proyecto.
  - *Pista:* [T-N1.6.1, parte 2](#t-n1-6-1), el bloque «¿Qué dice la carpeta de primer nivel de una solución?».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una tabla de referencias en cada documento, con diferencias | Una sola tabla; los demás remiten a ella |
| «La WebAPI usa `Domain` sin referencia: hay que agregarla» | «La alcanza por `Application`; agregarla no cambia nada y ensucia la lista» |
| Carpetas `Core/Domain/…` anidadas por círculos | Carpetas por unidad de despliegue; la regla, en las referencias |

**Antipatrones.** Copiar la tabla en cada capítulo; agregar referencias «por las dudas»; leer la transitividad como una violación; organizar el disco para que «se vea» la cebolla.

**Puntos clave.**
- La carpeta de primer nivel dice qué se despliega junto; la regla la dicen las referencias.
- La tabla de referencias permitidas vive en un solo lugar y se compara con lo que lista `dotnet list … reference`.
- Las referencias de proyecto son transitivas: alcanzar una capa interior a través de otra no viola la regla.

#### 7. Anexo

Plantilla comentada de la tabla de referencias permitidas (el artefacto de esta sección; no tiene archivo propio en la guía):

| Campo | Pregunta que lo completa |
| --- | --- |
| Proyecto | ¿Qué unidad compila por separado, y en qué capa está? |
| Puede referenciar | ¿Qué capas más adentro necesita usar, y alguna llega ya por transitividad? |
| No puede referenciar | ¿Qué capas están más afuera, o son clientes? |
| Nota | ¿Hay un apartamiento aceptado (como `Application → Contracts`), y qué cuesta? |

**Lista de verificación.**
- [ ] La tabla nombra todos los proyectos que lista `dotnet sln list`.
- [ ] Cada `dotnet list <proyecto> reference` muestra sólo lo que su fila permite.
- [ ] Ninguna referencia repite lo que ya llega por transitividad, salvo que esté anotado por qué.
- [ ] Ningún cliente referencia `Infrastructure` (`ARQ` §8.3, nota 2).

**Fuentes.**
- `ARQ`, guía de arquitectura .NET de Lab-Documentos (público), revisión `19fa5b9`: §8.1 a §8.3 (L2369-L2425) y §8.6 (L2452). https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md, consultada el 2026-12-09.
- Lab-Documentos, revisión `19fa5b9`: la captura `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L23-estructura.txt` (último cambio en `203ebd7`).
- Microsoft Learn, *MSBuild reference for .NET SDK projects*, `DisableTransitiveProjectReferences`: https://learn.microsoft.com/en-us/dotnet/core/project-sdk/msbuild-props#disabletransitiveprojectreferences (actualizada el 2026-11-19, consultada el 2026-12-09).
- Repositorio de guías, revisión `aa7a889`: `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md` (2026-12-09).

<a id="t-n1-6-2"></a>
### T-N1.6.2 Carpetas frente a proyectos

Marca PPS: esencial; la prueba de arquitectura, esencial (el temario de las guías) · Escenarios: E1 · Ejemplos: EJ-N1.11 (AC, con su salida; ver [T-N1.2.1](#t-n1-2-1)) · EJ-N1.8 (Er, contraste: Lab-E2E.WebBlazor en `1f02f40`)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué hace cumplir la tabla de referencias y qué no: las carpetas no la hacen cumplir, los proyectos sí, y ni siquiera ellos frenan toda referencia prohibida.

**Qué se necesita.** [T-N1.6.1](#t-n1-6-1) y la salida de EJ-N1.11.

Poner las capas en carpetas da orden a la vista, pero no impide nada: dentro de un mismo proyecto todo ve a todo. Con un proyecto por capa, el compilador sólo deja usar lo que la referencia permite, y por eso esta guía elige proyectos. Pero el compilador tiene un límite que conviene ver con los propios ojos: acepta una referencia prohibida si no forma un ciclo. Esa la detecta una prueba de arquitectura, que el Plan de Trabajo pide como métrica: «dirección de dependencias entre capas (…) con pruebas en verde en cada integración». Cómo se diseña esa prueba es tema de la guía 2 ([T-N5.7.3](../02-Pruebas/Pruebas.md#t-n5-7-3)); aquí se ve por qué hace falta.

#### 2. Definición

**Pregunta: la de [T-N1.6.1](#t-n1-6-1)** (¿por qué la WebAPI puede usar tipos de `Domain` sin referenciarlo?). La respuesta de allá, «porque la alcanza por una referencia», deja a la vista lo que esta sección trata: lo que ve cada proyecto lo deciden sus referencias, y no sus carpetas.

**Respuesta: sólo las referencias entre proyectos hacen cumplir la regla al compilar; las carpetas, no, y una referencia prohibida que no forma ciclo la detecta una prueba de arquitectura.**

Resuelve con qué se vigila la tabla. La guía de referencia lo contesta así: «Solo las referencias entre proyectos la hacen cumplir; las carpetas y las *solution folders* ordenan la vista» (`ARQ`); «Mover un proyecto de carpeta no cambia qué puede usar» (`ARQ`). **Qué no es:** una garantía completa. Las referencias entre proyectos hacen cumplir la regla al compilar, pero no impiden que alguien agregue una referencia prohibida: eso lo detecta la prueba de arquitectura (el temario de las guías). Tampoco es lo mismo que las carpetas dentro de un proyecto: con carpetas, nada falla al compilar, y la única defensa es la prueba.

Un **ensamblado** es el archivo `.dll` en el que el compilador convierte cada proyecto ([T-N1.1.2](#t-n1-1-2)). Una **prueba de arquitectura** es una prueba automática que mira el código o el ensamblado y falla si una capa usa a otra que la tabla no le permite. Lo que el compilador frena y lo que no, medido en EJ-N1.11:

| Qué hizo alguien | Qué lo frena | Por qué |
| --- | --- | --- |
| Usa en `Domain` un tipo de `Infrastructure` sin referencia | el compilador (`CS0234`) | sin referencia, el tipo no existe para el compilador |
| «Lo arregla» agregando `Domain → Infrastructure` | MSBuild (`MSB4006`), en el build | forma un ciclo: `Infrastructure` ya llega a `Domain` |
| Agrega `Domain → Contracts` y lo usa | sólo la prueba de la capa | no hay ciclo: `Contracts` no referencia nada |

```mermaid
flowchart LR
  R["referencia nueva"] --> Q{"¿forma ciclo?"}
  Q -- sí --> M["MSB4006: no compila"]
  Q -- no --> C["compila"]
  C --> T{"¿la prueba de la capa<br/>la mira?"}
  T -- sí --> F["la prueba falla"]
  T -- no --> N["pasa sin que nadie la vea"]
```

El artefacto que deja esta sección, el esqueleto con una prueba por capa, es el que usa la pregunta siguiente: si el panel no puede referenciar el backend, ¿cómo comparte tipos con la API? ([T-N1.6.3](#t-n1-6-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El esqueleto del alta del tramo se arma con un proyecto por capa y una prueba por capa; la prueba en verde es la métrica de mantenibilidad del Plan | C3: la prueba entra en I1 («prueba de dirección de dependencias en verde») |
| E2 | Las mismas pruebas cuidan las clases del bacheo: la de `Domain` sólo admite ensamblados `System.*`, así que un `Bacheo` que use Entity Framework desde `Domain` no debería pasarla (lectura del código de la prueba; SIN VERIFICAR: no se corrió). Las pruebas de `Application` e `Infrastructure` sólo miran los ensamblados `Tramos.*`: Entity Framework usado desde `Application` no lo vería su prueba | Ninguno |
| E4 | En otra computadora, `dotnet test` corre las mismas pruebas | Con el SDK de `global.json` |
| E7 | La elección entre carpetas y proyectos se registra en un ADR ([T-N1.7.2](#t-n1-7-2)) | C1: con C, la prueba sale de la especificación |
| E3, E5, E6 | No aplica: no agregan capas ni referencias en el compromiso | — |

En C1, la diferencia está en el momento: con B, la prueba se escribe al armar el esqueleto; con C, la tabla de referencias está en la especificación antes del código y la prueba la traduce.

#### 4. Ejemplos concretos

**EJ-N1.11 (ver [T-N1.2.1](#t-n1-2-1)).** De este ejemplo, esta sección usa las tres fallas provocadas y la prueba de `Domain`. Precondiciones: la carpeta del ejemplo y el SDK 10.0.403, o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; las órdenes de cada falla van con ella, y el contenedor se abre como abajo. Dónde: `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md` del repositorio de guías, revisión `aa7a889`, pasos 5 a 8 (SDK 10.0.403, 2026-12-09).

Sin el SDK instalado, el contenedor se abre desde la raíz del repositorio de guías, y las órdenes de cada falla se escriben adentro (`SALIDA.md`, «Qué se corrió»; las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

La prueba de `Domain`, que se escribe a mano en `tests/EJ-N1.11.Tramos.Domain.Tests/` (el proyecto de pruebas usa NUnit 4.3.2, con las versiones de `Directory.Packages.props` de la raíz del repositorio):

```csharp
// tests/EJ-N1.11.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs
namespace Tramos.Domain.Tests;

/// <summary>
/// La regla de dependencia, comprobada sobre lo compilado. El compilador sólo frena una referencia prohibida
/// cuando forma un ciclo; esta prueba frena también las demás. Mira los ensamblados que Domain nombra en su
/// metadato: el compilador sólo nombra los que el código usa de verdad.
/// </summary>
public class ReferenciasDelDominioTests
{
    [Test]
    public void El_dominio_solo_usa_la_biblioteca_base_de_NET()
    {
        var referencias = typeof(Tramos.Domain.Capa).Assembly.GetReferencedAssemblies()
            .Select(r => r.Name!);

        // Ni otra capa (Tramos.*) ni un paquete (EF Core, ASP.NET Core): sólo System.*.
        Assert.That(referencias.Where(nombre => !nombre.StartsWith("System")), Is.Empty);
    }
}
```

`GetReferencedAssemblies()` devuelve los ensamblados que el `.dll` de `Domain` nombra en su metadato, los datos que el compilador guarda junto al código. Las pruebas de `Application` e `Infrastructure` no son iguales: sólo miran los ensamblados que empiezan con `Tramos.` y comprueban que estén en su lista (`Is.SubsetOf`): `Application` sólo puede nombrar `Tramos.Domain`; `Infrastructure`, `Tramos.Application` y `Tramos.Domain` (`ReferenciasDeApplicationTests.cs` y `ReferenciasDeInfrastructureTests.cs`; README del ejemplo). Un paquete como Entity Framework no lo rechazan, y en `Infrastructure` está bien que aparezca; la de `Domain`, en cambio, rechaza todo lo que no sea `System.*`.

**Falla 1, sin referencia** (paso 5). Un archivo `Atajo.cs` en `Domain` con `typeof(Tramos.Infrastructure.Capa)` (`typeof` pide el tipo sin crear ningún objeto: alcanza para que el compilador tenga que encontrarlo). El archivo, `src/EJ-N1.11.Tramos.Domain/Atajo.cs`, tal como lo muestra `SALIDA.md`, y la orden:

```csharp
namespace Tramos.Domain;

// Falla provocada: el dominio quiere usar algo de Infrastructure.
public static class Atajo
{
    public static readonly Type Destino = typeof(Tramos.Infrastructure.Capa);
}
```

```bash
dotnet build EJ-N1.11-Esqueleto.slnx
```

Resultado registrado: código de salida 1 y (con las rutas acortadas en `…`)

```text
/repo/…/src/EJ-N1.11.Tramos.Domain/Atajo.cs(6,57): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) […/EJ-N1.11.Tramos.Domain.csproj]
```

**Falla 2, la referencia prohibida con ciclo** (paso 6). Se «arregla» con la referencia, y se vuelve a compilar:

```bash
dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
dotnet build EJ-N1.11-Esqueleto.slnx
```

`dotnet add` responde `Reference … added to the project.` y sale con **0**; el build siguiente sale con 1 (el prefijo `/usr/share/dotnet/sdk/10.0.403/NuGet.targets(1298,5):` y la ruta, acortados en `…`):

```text
…: error MSB4006: There is a circular dependency in the target dependency graph involving target "_GenerateRestoreProjectPathWalk". [/repo/…/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj]
```

⚠ **Trampa:** `dotnet add … reference` no conoce la tabla; acepta cualquier referencia. Y el error no señala el proyecto que se tocó (`Domain`) sino otro del ciclo (`Infrastructure` en esta corrida; en otra forma del ejemplo, con otros proyectos, señalaba `Application`; por qué cambia no se midió). Se busca la referencia nueva, no el proyecto que nombra el mensaje.

Antes de la falla 3 se deshace la 2 (`SALIDA.md`, paso 6):

```bash
dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
rm src/EJ-N1.11.Tramos.Domain/Atajo.cs
```

**Falla 3, la que el compilador no ve** (paso 7). Se agrega `Domain → Contracts` y `Atajo.cs` usa `typeof(Tramos.Contracts.Capa)`. El archivo, tal como lo muestra `SALIDA.md`, y las órdenes:

```csharp
namespace Tramos.Domain;

// Falla provocada: el dominio usa un tipo de Contracts. No hay ciclo: Contracts no referencia nada.
public static class Atajo
{
    public static readonly Type Destino = typeof(Tramos.Contracts.Capa);
}
```

```bash
dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
dotnet build EJ-N1.11-Esqueleto.slnx
dotnet test tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj --no-build
```

Resultado registrado: el build sale con **0** (`Build succeeded.`, 0 errores) y la prueba de `Domain` sale con 1:

```text
  Failed El_dominio_solo_usa_la_biblioteca_base_de_NET [21 ms]
  Error Message:
     Assert.That(referencias.Where(nombre => !nombre.StartsWith("System")), Is.Empty)
  Expected: <empty>
  But was:  < "Tramos.Contracts" >
```

Al deshacer los cambios, las 5 pruebas vuelven a verde (pasos 7 y 8):

```bash
dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
rm src/EJ-N1.11.Tramos.Domain/Atajo.cs
dotnet test EJ-N1.11-Esqueleto.slnx
```

**El límite de esta prueba:** mira el metadato, y el compilador sólo nombra allí los ensamblados que el código usa; por eso, una `<ProjectReference>` que nadie usa no aparece. El paso 9 lo mide: con `Domain → Contracts` y sin `Atajo.cs`, el build sale con **0** y la prueba de `Domain` también (`Passed: 1`). Esa referencia sí la muestra `dotnet list … reference` ([T-N1.6.1](#t-n1-6-1)):

```text
$ dotnet list src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
```

Al quitarla con `dotnet remove … reference`, las 5 pruebas siguen en verde.

**EJ-N1.8 (Er, contraste).** Demuestra la otra opción: capas como carpetas de un solo proyecto, vigiladas por una prueba. Precondiciones: el repositorio público Lab-E2E.WebBlazor en el commit `1f02f40` (los archivos no están en versiones anteriores). Resultado esperado: no se corrió; es lectura, y esta guía no da ningún resultado de esas pruebas. Dónde: `docs/adr/0003-capas.md` y `tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs`, en `1f02f40`.

Lo que dicen los archivos:
- El ADR se titula «Capas como carpetas de un ensamblado, vigiladas por una prueba», con estado «propuesta» (`0003-capas.md:L4`, `L8`). Su decisión: «El asistente vive entero en `src/MovilidadUrbana.Web`», un solo proyecto, con carpetas `Domain/`, `Application/`, `Infrastructure/` y `Components/`, y «Lo que el compilador no impide lo impide `ArquitecturaTests`» (L12). La alternativa descartada, proyectos por capa, «rompería la regla del repositorio (un proyecto por aplicación, tres aplicaciones independientes)» (L16).
- La prueba `Application_SinInfrastructure` (L42-L44) busca, en los archivos de código de la carpeta `Application`, el texto `MovilidadUrbana.Web.Infrastructure` y `Microsoft.EntityFrameworkCore`, y falla si lo encuentra. No mira el ensamblado: mira el texto, saltando las líneas de comentario.

El contraste: allá la única defensa es la prueba, porque dentro de un proyecto el compilador deja que todo vea a todo; aquí la primera defensa es el compilador y la prueba cubre lo que él no ve. El motivo de Lab-E2E es una regla de su propio repositorio, que no rige en el caso.

#### 5. Preguntas guía

- Un compañero agrega `Domain → Contracts` «porque el dominio necesita el tipo de respuesta». Compila. ¿Qué te avisa, y qué le respondés con la tabla?
  - *Pista:* la falla 3 de [T-N1.6.2, parte 4](#t-n1-6-2), y la fila de `Tramos.Domain` en la tabla de [T-N1.6.1](#t-n1-6-1).
- `dotnet add … reference` terminó con 0: ¿qué orden corrés después para saber si la referencia es aceptable?
  - *Pista:* la «Trampa» de [T-N1.6.2, parte 4](#t-n1-6-2) y la lista de verificación de la parte 7.
- El `.csproj` de `Domain` tiene una `<ProjectReference>` a `Contracts` que ningún archivo usa, y el build termina bien: ¿la vería la prueba de `Domain`, que mira el metadato? ¿Qué orden la vería seguro?
  - *Pista:* «El límite de esta prueba», al final de [T-N1.6.2, parte 4](#t-n1-6-2).
- Y si esa referencia sin uso fuera a `Infrastructure`, ¿llegaría a correr la prueba?
  - *Pista:* la falla 2 de [T-N1.6.2, parte 4](#t-n1-6-2), y la tabla de lo que frena cada cosa en la parte 2.
- ¿Cuándo no aplica? Con un solo proyecto (escalón 1 de [T-N1.7.1](#t-n1-7-1)) no hay referencias entre capas: si hay capas, son carpetas y la prueba es la única defensa, como en EJ-N1.8.
  - *Pista:* EJ-N1.8 y «El contraste», en [T-N1.6.2, parte 4](#t-n1-6-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Puse cada capa en su carpeta, así no se mezclan» | «Cada capa es un proyecto; la carpeta sólo ordena la vista» |
| «Compiló, entonces la referencia está permitida» | «Compiló; la tabla dice que no, y la prueba de la capa lo confirma» |
| Una prueba que lista los ensamblados permitidos «de memoria» | Una prueba por capa con la misma lista que la tabla |

**Antipatrones.** Confiar en el código de salida de `dotnet add`; buscar el error en el proyecto que nombra `MSB4006`; dar por cumplida la regla porque compila; borrar la prueba de arquitectura porque «el compilador ya controla».

**Puntos clave.**
- Las carpetas ordenan; las referencias entre proyectos hacen cumplir la regla.
- El compilador frena el tipo sin referencia y el ciclo; no frena una referencia prohibida sin ciclo.
- Esa la detecta una prueba de arquitectura, que el Plan pide en verde en cada integración; su diseño es de la guía 2.

#### 7. Anexo

Plantilla comentada de la prueba de una capa (el artefacto; su forma general es de [T-N5.7.3](../02-Pruebas/Pruebas.md#t-n5-7-3)):

```csharp
[Test]
public void <Capa>_solo_depende_de_<lista>()          // ¿Qué capa vigila esta prueba? Una por proyecto de capa.
{
    var capas = typeof(<Capa>.Capa).Assembly          // ¿Qué tipo de la capa sirve de ancla? Uno estable.
        .GetReferencedAssemblies()
        .Select(r => r.Name!)
        .Where(nombre => nombre.StartsWith("Tramos.")); // ¿Qué ensamblados son capas del caso?

    Assert.That(capas, Is.SubsetOf(new[] { /* ¿Qué permite su fila de la tabla? Copiar de T-N1.6.1. */ }));
}
```

**Lista de verificación.**
- [ ] Hay una prueba por proyecto de capa, y su lista es la de su fila en la tabla.
- [ ] La falla 3 (`Domain → Contracts`) pone en rojo la prueba de `Domain`.
- [ ] `dotnet list … reference` se revisa además de la prueba: una referencia sin uso no está en el metadato, y la prueba no la ve (EJ-N1.11, `SALIDA.md`, paso 9).
- [ ] Si se eligen carpetas en lugar de proyectos, está el ADR que lo justifica y la prueba es obligatoria.

**Fuentes.** `ARQ`, revisión `19fa5b9`: §8.2 (L2403-L2408); repositorio de guías, revisión `aa7a889`: `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md` (2026-12-09) y sus pruebas en `tests/`; Lab-E2E.WebBlazor, `docs/adr/0003-capas.md` y `tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs` en `1f02f40` (https://github.com/hdcm-dev/Lab-E2E.WebBlazor, consultado el 2026-12-09); Plan de Trabajo de la PPS.

<a id="t-n1-6-3"></a>
### T-N1.6.3 `Contracts` y cliente remoto

Marca PPS: esencial en la variante de los ejemplos, en la que el panel consume la API (el temario de las guías); en el proyecto, la fija su ADR ([T-N1.7.2](#t-n1-7-2)) · Escenarios: E1 · Ejemplos: EJ-N1.11 (AC, con su salida; ver [T-N1.2.1](#t-n1-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Para qué existe un proyecto `Contracts`, cuándo aparece y por qué el panel del caso referencia sólo a él.

**Qué se necesita.** [T-N1.6.1](#t-n1-6-1) y [T-N1.6.2](#t-n1-6-2).

La API y el panel tienen que ponerse de acuerdo en la forma de lo que se mandan: qué campos tiene un pedido de alta de tramo y qué campos tiene la respuesta. Si el panel referenciara el backend para tomar esos tipos, arrastraría consigo el dominio y la persistencia, y la tabla se rompería. `Contracts` es el proyecto chico que los dos comparten: sólo tipos de pedido y respuesta, sin referencias a nada. En los ejemplos de esta guía el panel es otra aplicación que le pide los datos a la API, así que `Contracts` está desde el esqueleto.

#### 2. Definición

**¿Cómo comparten tipos la API y un cliente .NET sin que el cliente referencie el backend?**

**Respuesta: con `Contracts`, un proyecto que sólo tiene los tipos de pedido y de respuesta, y que referencian la API y sus clientes .NET.**

Resuelve el acuerdo sin dependencia: «`Contracts` existe para que la API y sus clientes .NET compartan los mismos tipos de petición y respuesta sin que el cliente referencie el backend» (`ARQ`). Aparece «cuando aparece el primer cliente .NET que consume la API» (`ARQ`). **Qué no es:** el documento OpenAPI, que describe la API (sus rutas, sus pedidos y sus respuestas) en un formato que no depende del lenguaje: la especificación lo define como «a standard, language-agnostic interface to HTTP APIs» ([OpenAPI Specification](https://spec.openapis.org/oas/latest.html), versión 3.2.1). Si los consumidores están escritos en otro lenguaje, un proyecto .NET no les sirve, y su contrato es el documento que publica la API (`ARQ`); eso es [T-N3.2.1](Arquitectura-NET-Clean-3-API.md#t-n3-2-1). Tampoco es el lugar de las entidades: `Tramo` sigue en `Domain`, y lo que la API publica de él es otro tipo, en `Contracts` ([T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)).

Un **cliente remoto** es una aplicación que usa la API por la red (HTTP), aunque corra en la misma computadora; uno **en el mismo proceso** llama a `Application` directamente, sin HTTP.

**¿Qué decide si el panel usa los casos de uso directamente o pasa por la API?**

**Respuesta: si el panel es el único cliente y corre en el mismo proceso; si hay o habrá otro, el panel es un cliente remoto y comparte con la API sólo `Contracts`.**

Resuelve qué fila de la tabla le toca al panel. La guía de referencia admite el cliente en el mismo proceso con `Application` «Solo si el cliente corre en el mismo proceso que el backend (Blazor en el servidor) y es el único. La señal para dejar de hacerlo es la aparición de un cliente remoto» (`ARQ`). El caso tiene una API desde el principio, porque el Plan de Trabajo pide que «cada caso de uso se expone y se prueba antes de su pantalla»; por eso los ejemplos de esta guía toman la variante en que el panel consume la API (el temario de las guías). Es una decisión de los ejemplos, no del proyecto: el proyecto la registra en su ADR, con las dos variantes, en [T-N1.7.2](#t-n1-7-2). **Qué no es:** una regla de Blazor. Blazor Interactive Server puede llamar a `Application` en el mismo proceso; lo que lo impide en los ejemplos es la tabla, no la tecnología.

El artefacto que deja esta sección, el panel con su única referencia a `Contracts`, es el que usa la pregunta siguiente de la guía: ¿cuánta estructura necesita el problema, y dónde queda la decisión? ([U-N1.7](#u-n1-7)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo viaja del panel a la API con un tipo de `Contracts`, y la respuesta vuelve con otro | C2: panel web Blazor Interactive Server, cliente remoto por loopback (la misma computadora) |
| E2 | El alta del bacheo suma sus tipos de pedido y respuesta a `Contracts` | Ninguno |
| E5 | Fuera del compromiso: la app de captura sin conexión sería un segundo cliente .NET que reusa `Contracts` sin cambios | C2: cliente MAUI |
| E7 | La variante del panel (mismo proceso o API) es la pregunta del ADR de la estructura ([T-N1.7.2](#t-n1-7-2)) | C3: el ADR es del proyecto |
| E3, E4, E6 | No aplica: QGIS va contra la base, no contra `Contracts`; levantar desde cero no cambia el contrato; la revisión en oficina está fuera del compromiso | — |

En C1, con C el contrato puede escribirse en la especificación antes que el código ([T-N3.2.3](Arquitectura-NET-Clean-3-API.md#t-n3-2-3)); con B sale del código. `Contracts` es el mismo en los dos.

#### 4. Ejemplos concretos

**EJ-N1.11 (ver [T-N1.2.1](#t-n1-2-1)).** De este ejemplo, esta sección usa el panel y `Contracts`. Precondiciones: las de [T-N1.6.2](#t-n1-6-2). Dónde: `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md` del repositorio de guías, revisión `aa7a889`, pasos 2 y 4 (SDK 10.0.403, 2026-12-09).

- **El panel referencia sólo `Contracts`** (paso 2): `dotnet list src/EJ-N1.11.Tramos.Panel/… reference` responde `../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj`, y nada más.
- **`Contracts` no referencia nada** (paso 2), y la prueba `Contracts_no_depende_de_ninguna_capa` lo vigila (paso 3, en verde): si nombrara una capa, cada cliente la arrastraría.
- **El panel es otra aplicación** (paso 4): corre en su propio puerto, `http://127.0.0.1:5081`, y responde su página de inicio (`<title>Home</title>`, HTTP 200). En el esqueleto es la plantilla vacía de Blazor (`dotnet new blazor --empty --interactivity Server`) y todavía no le pide nada a la API; en el esqueleto, `Contracts` sólo tiene su clase `Capa`.

El `.csproj` del panel, que se escribe con `dotnet new` y una sola referencia:

```xml
<!-- src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj (fragmento) -->
<ItemGroup>
  <ProjectReference Include="..\EJ-N1.11.Tramos.Contracts\EJ-N1.11.Tramos.Contracts.csproj" />
</ItemGroup>
```

**Cómo crece en la cadena.** `Contracts` recibe sus primeros tipos del caso en EJ-N3.3 (`AltaDeTramoRequest`, el cuerpo del alta) y en EJ-N3.16 (`TramoResponse`, lo que la API publica de un tramo); los dos se enseñan en [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1) ([T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)). El panel conserva su única referencia a `Contracts` en los siete pasos de la cadena, de EJ-N1.11 a EJ-N3.16 (cada `.csproj` del panel en `Ejemplos/01-Clean/`).

#### 5. Preguntas guía

- Mañana se suma una app de captura sin conexión (C2): ¿qué proyectos cambian, y cuál no debería cambiar?
  - *Pista:* la fila E5 de [T-N1.6.3, parte 3](#t-n1-6-3) y la plantilla de la fila de un cliente, en la parte 7.
- El panel necesita mostrar la superficie de un tramo: ¿la toma de `Tramo` (en `Domain`) o de un tipo de `Contracts`? ¿Qué referencia le faltaría en el primer caso, y qué fila de la tabla la prohíbe?
  - *Pista:* la fila de `Tramos.Panel` en la tabla de [T-N1.6.1, parte 2](#t-n1-6-1), y la parte 6 de [T-N1.6.3](#t-n1-6-3).
- Un cliente escrito en otro lenguaje quiere usar la API: ¿le sirve `Contracts`? ¿Qué le sirve?
  - *Pista:* [T-N1.6.3, parte 2](#t-n1-6-3), el «Qué no es» del primer bloque.
- ¿Cuándo no aplica? Cuando no hay ningún cliente .NET que consuma la API: el contrato es el documento OpenAPI (`ARQ`). Y cuando el ADR del proyecto elige el panel en el mismo proceso como único cliente: el panel referencia `Application` y `Contracts` espera al primer cliente remoto.
  - *Pista:* [T-N1.6.3, parte 2](#t-n1-6-3), el bloque «¿Qué decide si el panel usa los casos de uso directamente o pasa por la API?».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El panel referencia `Application` «para no duplicar tipos», teniendo una API | El panel referencia `Contracts` y pide los datos a la API |
| `Contracts` con una referencia a `Domain` «para reusar la entidad» | `Contracts` sin referencias; la respuesta es un tipo propio |
| La entidad `Tramo` como respuesta de la API | `TramoResponse` con los campos que pide la historia |

**Antipatrones.** Poner entidades o lógica en `Contracts`; crear `Contracts` vacío «por si acaso» cuando no hay cliente .NET ni lo habrá; que un cliente referencie `Infrastructure`.

**Puntos clave.**
- `Contracts` es el acuerdo entre la API y sus clientes .NET: sólo tipos de pedido y respuesta, sin referencias.
- Aparece con el primer cliente .NET remoto; en los ejemplos, el panel lo es desde el esqueleto.
- Para clientes en otro lenguaje, el contrato es el documento OpenAPI.
- La variante del panel (mismo proceso o API) se decide en el ADR del proyecto.

#### 7. Anexo

Plantilla comentada de la fila de un cliente en la tabla de [T-N1.6.1](#t-n1-6-1):

| Campo | Pregunta que lo completa |
| --- | --- |
| Cliente | ¿Está escrito en .NET? Si no, su contrato es el documento OpenAPI y no va en esta tabla |
| Proceso | ¿Corre en el mismo proceso que el backend, o pide por HTTP? |
| ¿Único? | ¿Hay o habrá otro cliente? Si sí, es remoto ([T-N1.7.2](#t-n1-7-2)) |
| Puede referenciar | Remoto: sólo `Contracts`. Mismo proceso y único: `Application` |
| Nunca | `Infrastructure` |

**Lista de verificación.**
- [ ] `dotnet list` del cliente muestra sólo `Contracts` (o sólo `Application`, si el ADR eligió el mismo proceso).
- [ ] `Contracts` no tiene referencias, y una prueba lo vigila.
- [ ] Ningún tipo de `Contracts` es una entidad de `Domain`.
- [ ] El ADR del proyecto nombra la variante elegida.

**Fuentes.** `ARQ`, revisión `19fa5b9`: §8.3, nota 2 (L2424), y §8.5 (L2446-L2450); OpenAPI Specification 3.2.1, https://spec.openapis.org/oas/latest.html, consultada el 2026-12-09; repositorio de guías, revisión `aa7a889`: `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md` (2026-12-09) y los `.csproj` del panel en `Ejemplos/01-Clean/`; Plan de Trabajo de la PPS.

<a id="u-n1-7"></a>
## U-N1.7 Escalera, ADR y dependencias

Marca PPS: esencial (el ADR, en la tarea 3 del Plan de Trabajo de la PPS; las versiones fijadas, en la tarea 5); T-N1.7.4, complementario; Central Package Management, opcional

**Qué es.** El esqueleto del caso de estudio ya tiene cinco proyectos y un panel aparte ([U-N1.6](#u-n1-6)). Alguien va a preguntar por qué tantos, y el Plan de Trabajo de la PPS pide la respuesta por escrito: en la tarea 3, «justificar la plataforma con fuentes oficiales y ADR». Esta unidad enseña a decidir cuánta estructura necesita el problema, a dejar esa decisión en un documento que otro pueda revisar, y a decidir si un paquete de terceros puede entrar al proyecto.

**Para quién.** El practicante de cualquier perfil, en dos momentos. En E7 (del problema a las tareas, antes de escribir código), cuando el equipo escribe el ADR de la tarea 3; en E1, cuando el esqueleto del alta del tramo necesita un paquete. En la ruta de la PPS, [T-N1.7.1](#t-n1-7-1) y [T-N1.7.2](#t-n1-7-2) se leen en I0, después de [U-N1.2](#u-n1-2), y [T-N1.7.3](#t-n1-7-3) en I1, después de [U-N1.6](#u-n1-6); [T-N1.7.4](#t-n1-7-4), cuando se recibe un sistema hecho ([U-N7.8](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-8)) (el temario de las guías).

**Qué deja.** Un ADR de la estructura del caso, con su decisión, su contexto, sus alternativas y sus consecuencias, revisado por un compañero; y la ficha de un paquete con su versión, su licencia y sus vulnerabilidades conocidas. Se comprueba con el punto 4 de la definición de terminado, «revisada (por los dos cuando corresponde, D.3), integrada, y el sistema levanta desde cero» (Plan de Trabajo de la PPS), en su parte de revisión: un compañero lee el ADR y lo acepta o lo devuelve. Para practicar antes, se reproducen los pasos 3 a 5 de la salida de EJ-N1.15, con los tres archivos que transcribe [T-N1.7.2](#t-n1-7-2), y se explica qué demuestra cada uno.

**Qué hay que saber antes.**
- [U-N1.2](#u-n1-2) (guía 1, «Regla de dependencia y Clean»): hacia dónde apuntan las referencias. Alcanza para el ADR.
- [U-N1.6](#u-n1-6) (guía 1, «Estructura física»), sobre todo [T-N1.6.2](#t-n1-6-2): carpetas frente a proyectos. Lo usan EJ-N1.15 y la ficha de paquete.
- [T-N1.1.2](#t-n1-1-2) (guía 1): la diferencia entre una referencia de proyecto y un paquete NuGet.

**Temas.** [T-N1.7.1 Escalera de opciones](#t-n1-7-1) · [T-N1.7.2 ADR](#t-n1-7-2) · [T-N1.7.3 Evaluar un paquete NuGet](#t-n1-7-3) · [T-N1.7.4 Leer un ADR heredado y aceptarlo o reemplazarlo](#t-n1-7-4)

<a id="t-n1-7-1"></a>
### T-N1.7.1 Escalera de opciones

Marca PPS: esencial · Escenarios: E7, E1 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir cuántas piezas separadas necesita un problema leyendo señales que se pueden observar en el caso, y a reconocer una pieza que sobra.

**Qué se necesita.** [U-N1.2](#u-n1-2) y las historias del caso de estudio, HC-1 a HC-9 (`Caso-De-Estudio.md`, sección 3).

Una solución puede ser un solo proyecto, o cinco proyectos con una API y un contrato. Ninguna de las dos es «la correcta» en abstracto: depende de lo que el problema pide. La guía de arquitectura .NET de Lab-Documentos ordena las opciones en una escalera de cuatro escalones, y dice qué hecho concreto obliga a subir cada uno. Esta sección aplica esa escalera al caso de estudio, para que el esqueleto de [U-N1.6](#u-n1-6) tenga un porqué que se pueda escribir y revisar.

#### 2. Definición

**¿Cuánta estructura necesita este problema, y dónde queda la decisión?**

**Respuesta: la que pide la escalera de opciones, cuatro escalones de piezas separadas en los que se sube uno sólo cuando aparece una señal observable; la decisión queda escrita en un ADR ([T-N1.7.2](#t-n1-7-2)).**

Resuelve el «¿y por qué tantos proyectos?» con algo que se puede comprobar. La guía de referencia lo dice así: «Cada flecha es una señal observable, no una fecha. Se sube un escalón cuando aparece la señal, y no antes» (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`). Los escalones «cuentan **piezas separadas**, no tecnología» (`ARQ`): tener base de datos o no, o correr en el servidor o en el celular, son otras decisiones. **Qué no es:** sobreingeniería, que es subir sin señal: «es sobreingeniería cuando una capa solo reenvía» (`ARQ`). Tampoco es «siempre cuatro proyectos»: un guion descartable se queda en el escalón 1.

```mermaid
flowchart LR
    S1["1. Un proyecto<br/>pantalla → servicio → almacenamiento"] -->|"una regla se repite<br/>o se necesita probarla"| S2["2. Término medio<br/>Entity + form model"]
    S2 -->|"reglas ricas"| S3["3. Domain + Application<br/>casos de uso"]
    S3 -->|"segundo cliente"| S4["4. + WebAPI + Contracts<br/>clientes remotos"]
```

*La escalera de `ARQ` §9.2 (`ARQ`), con los rótulos en castellano. El «form model» es la clase que llena la pantalla, separada de la Entity que tiene la regla.*

**¿Qué hecho del caso obliga a agregar una pieza?**

**Respuesta: una señal, un hecho que se ve en el problema o en el código: una regla que se repite, una regla que se quiere probar sin levantar la base, o una segunda aplicación que necesita los mismos datos.**

Resuelve cuándo subir sin discutir gustos. La guía de referencia da la tabla: «La misma validación aparece en dos pantallas» pide una Entity con comportamiento; «Se quiere probar una regla y hace falta levantar la base» pide una Entity que se pruebe sola, y «si además hace falta que el compilador impida que la regla dependa de EF Core», separar `Domain`; «Otra aplicación necesita los mismos datos» pide «una API y un contrato (escalón 4)» (`ARQ`). **Qué no es:** una fecha, una moda ni «tener buenas clases»: «tener un modelo con comportamiento no obliga a subir de escalón» (`ARQ`). Y la señal también sirve para bajar: «Un handler solo llama al Repository y devuelve» quiere decir «Capa sin trabajo: sobra en ese Use Case» (`ARQ`).

El artefacto que deja esta sección es una línea: «escalón N, por las señales S1, S2…», con el lugar del caso donde aparece cada señal. Esa línea es la que la pregunta siguiente tiene que guardar: ¿dónde queda escrita la decisión, para que otro la revise y sepa cuándo deja de valer? ([T-N1.7.2](#t-n1-7-2)).

#### 3. Aplicación por escenario

Los escenarios (E1 a E7) y los contextos (C1 a C5) de estas tablas son los del marco de referencia: [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos).

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las señales del alta del tramo ubican el caso en el escalón 4 (parte 4). En I0 se decide en papel; en I1 se construye el esqueleto | C3: en el compromiso |
| E2 | El bacheo no sube de escalón: usa las mismas capas. La señal que hay que vigilar es una regla que se repita entre el tramo y el bacheo | Ninguno |
| E3 | QGIS escribe directo en la base (Plan de Trabajo de la PPS): es un segundo escritor que no pasa por el código. No sube un escalón; obliga a que algunas reglas vivan también en la base (`Caso-De-Estudio.md`, sección 8) y deja una pregunta abierta, el autor ([T-N1.7.2](#t-n1-7-2), parte 4) | C3: Bloque 1 (I6) |
| E5 | La carga desde el celular «necesitará otro cliente» (Plan de Trabajo de la PPS): en el escalón 4, otro cliente es una fila más, no un escalón más | C2: cliente MAUI sin conexión |
| E7 | Es el momento de la decisión: antes de escribir código, en la tarea 3 del Plan | C1, abajo |
| E4, E6 | No aplica: levantar el sistema en otra computadora o agrupar observaciones en la oficina no cambian cuántas piezas hay | — |

En C1 la metodología es común (así la marca el temario en la tabla de temas del núcleo 1, fila de T-N1.7.1): con B o con C se sube por la misma señal. Cambia dónde queda escrita la decisión: con B, en el ADR que revisa un compañero; con C, el escalón elegido entra también en la constitución como restricción ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)). Criterio de esta guía.

#### 4. Ejemplos concretos

Ningún ejemplo con código es de este tema, porque la escalera se aplica en papel, antes del código. Su versión en código está en dos lugares: la alternativa B de EJ-N1.15, el escalón 1 descartado por el ADR ([T-N1.7.2](#t-n1-7-2)), y el recorrido de siete pasos de la guía de referencia, que lleva un alta de personas desde el escalón 1 hasta Domain y Application (`ARQ` §9.6, L2531, de lectura; no es un ejemplo de esta guía).

El ejercicio del tema es leer las señales del caso. La tabla siguiente es la lectura de esta guía (criterio de esta guía): cada fila pone una señal de `ARQ` §9.3 junto al lugar del caso donde aparece.

| Señal (`ARQ` §9.3) | Dónde aparece en el caso | Qué pide |
| --- | --- | --- |
| Se quiere probar una regla sin levantar la base | El Plan pide reglas «probadas sin base ni pantalla»; la regla del código del tramo, exactamente 10 caracteres, se valida en el dominio (`Caso-De-Estudio.md`, sección 4.3) | Escalón 2; escalón 3 si además el compilador tiene que impedir que la regla dependa de EF Core (`ARQ`) |
| Otra aplicación necesita los mismos datos | Reglas «compartidas por panel y API» y «cada caso de uso se expone y se prueba antes de su pantalla» (Plan de Trabajo de la PPS). En los ejemplos de esta guía, el panel es otra aplicación que consume la API (decisión del temario para sus ejemplos) | Escalón 4: API y `Contracts` |
| Un segundo escritor fuera del código | QGIS, «con cuenta individual y conexión directa a la base» (Plan de Trabajo de la PPS) | Ningún escalón: reglas también en la base |
| Una capa sólo reenvía | Todavía no: se vigila al escribir cada caso de uso ([U-N1.5](#u-n1-5)) | Quitarla de ese caso de uso |

Resultado: escalón 4, por dos señales que el Plan ya escribe. Es la línea que el ADR 0001 de EJ-N1.15 usa para descartar el escalón 1.

#### 5. Preguntas guía

- ¿Qué señal del caso justifica cada proyecto del esqueleto de [U-N1.6](#u-n1-6)? Si un proyecto no tiene señal, ¿qué harías con él?
  - *Pista:* la tabla de señales de [T-N1.7.1, parte 4](#t-n1-7-1), y la tabla de referencias de [T-N1.6.1](#t-n1-6-1).
- Te muestran un caso de uso que sólo llama al repositorio y devuelve lo que recibe: ¿sobra esa capa en todo el sistema, o sólo en ese caso de uso?
  - *Pista:* [T-N1.7.1, parte 2](#t-n1-7-1), el final del bloque «¿Qué hecho del caso obliga a agregar una pieza?».
- El panel pasa a ser el único cliente y la API desaparece del pedido: ¿qué escalón queda, y qué parte del esqueleto sobra?
  - *Pista:* la fila «Otra aplicación necesita los mismos datos» de [T-N1.7.1, parte 4](#t-n1-7-1), y el segundo bloque de [T-N1.6.3, parte 2](#t-n1-6-3).
- ¿Cuándo no aplica? Cuando la estructura no es decisión del equipo: si el organismo la fija, se cumple y no se discute en la escalera (Plan de Trabajo de la PPS). Tampoco hace falta en un guion descartable, que se queda en el escalón 1.
  - *Pista:* [T-N1.7.2, parte 2](#t-n1-7-2), la definición del Plan y su «Qué no es».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Usamos cuatro capas porque es Clean» | «Escalón 4: reglas probadas sin base y un segundo cliente, el panel, que consume la API» |
| «Por las dudas, agregamos un repositorio encima de EF Core» | «El repositorio está porque la regla se prueba sin base ([T-N1.5.3](#t-n1-5-3)); donde no hay regla, no hay repositorio» |
| «Cuando el sistema crezca, separamos» | «Separamos cuando aparezca la señal: una regla repetida en dos pantallas» |

**Antipatrones.** Subir por una fecha o por una moda; contar tecnología como escalón; dejar una capa que sólo reenvía «para que quede prolijo»; decidir el escalón sin escribir la señal.

**Puntos clave.**
- La escalera cuenta piezas separadas, no tecnología.
- Se sube cuando aparece una señal observable, y no antes; una capa que sólo reenvía sobra.
- El caso está en el escalón 4 por dos señales del Plan: reglas probadas sin base y un segundo cliente.
- La decisión, con sus señales, se escribe en un ADR.

#### 7. Anexo

La tabla de señales es el artefacto de este tema. No tiene archivo propio: va dentro del contexto del ADR ([T-N1.7.2](#t-n1-7-2)).

| Columna | Pregunta que la completa |
| --- | --- |
| Señal | ¿Qué hecho observable, de la tabla de `ARQ` §9.3, aparece? |
| Dónde aparece en el caso | ¿En qué historia, línea del Plan o regla del diccionario se ve, con su ancla? |
| Qué pide | ¿Qué escalón o qué pieza pide, y qué pieza sobra si la señal no está? |

**Lista de verificación.**
- [ ] Cada proyecto de la solución tiene al menos una señal con ancla.
- [ ] Ninguna señal es una fecha ni una tecnología.
- [ ] Se buscó la capa que sólo reenvía, y se dice qué se hizo con ella.
- [ ] La línea «escalón N, por las señales…» está en el contexto del ADR.

**Fuentes.**
- `ARQ`, guía de arquitectura .NET de Lab-Documentos (público), revisión `19fa5b9`: §9.2 (L2473-L2484), §9.3 (L2486-L2498) y §9.6 (L2531). https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md, consultada el 2026-12-09.
- `Caso-De-Estudio.md`, en `01-Marco-De-Referencia/`: secciones 4.3 y 8.

<a id="t-n1-7-2"></a>
### T-N1.7.2 ADR

Marca PPS: esencial · Escenarios: E7, E1 · Ejemplos: EJ-N1.15 (AC, con su salida) · EJ-N1.11 (AC, con su salida; ver [T-N1.2.1](#t-n1-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir un ADR con sus cuatro partes, a descartar una alternativa con una corrida y no con una opinión, y a dejar un ADR abierto cuando falta un dato para decidir.

**Qué se necesita.** [T-N1.7.1](#t-n1-7-1), [T-N1.6.2](#t-n1-6-2) y la salida de EJ-N1.11.

La tarea 3 del Plan de Trabajo de la PPS es «Arquitectura y ADR», y se presenta en el encuentro 2, a las 32 horas. ADR quiere decir *architecture decision record*, registro de una decisión de arquitectura. Esta sección muestra uno completo del caso, el ADR 0001 de EJ-N1.15, que decide que cada capa sea un proyecto y descarta la alternativa de las carpetas con una corrida. Muestra también uno abierto: quién firma un cambio hecho desde QGIS, que el caso todavía no puede decidir. Y deja planteado el que el practicante escribe en la tarea 3: si el panel usa `Application` en el mismo proceso o consume la API.

#### 2. Definición

**Pregunta: la de [T-N1.7.1](#t-n1-7-1)** (¿cuánta estructura necesita este problema, y dónde queda la decisión?). Allá se respondió la primera mitad; esta sección responde la segunda.

**Respuesta: en un ADR, que el Plan de Trabajo de la PPS define como un «Documento breve con una decisión de diseño propia, su contexto, alternativas y consecuencias; no abarca las decisiones fijadas por el organismo».**

Resuelve dos problemas: que la decisión se pueda revisar antes de construir, y que quien llegue después sepa por qué se tomó y cuándo deja de valer. **Qué no es:** el registro de lo que fijó el organismo, porque eso no es una decisión propia: la plataforma .NET 10 la fija el Plan y no lleva ADR. Tampoco es el acta de una reunión ni el `README.md`: el acta cuenta lo que se habló, y el README cuenta cómo se usa; el ADR guarda una sola decisión con sus alternativas.

**¿Qué muestra que la opción que no se eligió se consideró de verdad?**

**Respuesta: la alternativa descartada, con su motivo y, cuando se puede, con la corrida que lo prueba.**

Resuelve el ADR de una sola opción, que no deja nada que revisar. **Qué no es:** una lista de opciones sin motivo, ni un motivo que sólo es gusto («es más prolijo»). En EJ-N1.15, la alternativa de las carpetas se descarta porque una falla provocada compila (parte 4), no porque «los proyectos son mejores».

Dos partes que no están en la definición del Plan, y que se suman (criterio de esta guía, tomado del ADR 0003 de Lab-E2E.WebBlazor, que las usa): **«Deja de valer si»**, la señal que obligaría a revisar la decisión, y **«Pruebas que la sostienen»**, las pruebas o salidas que fallarían si alguien la rompe. La primera es la escalera de [T-N1.7.1](#t-n1-7-1) leída al revés; la segunda conecta el documento con el código. Un ADR lleva además un **estado**: «abierta» mientras falta decidir y «aceptada» cuando se decidió. El ADR 0003 de Lab-E2E.WebBlazor usa «propuesta»; esta guía usa «abierta» para la que todavía no tiene decisión (criterio de esta guía).

El ADR aceptado deja una decisión con sus consecuencias. Una de ellas lleva a la pregunta siguiente: si la estructura ya está decidida, ¿qué hace falta para que un paquete de terceros entre en ella? ([T-N1.7.3](#t-n1-7-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | El ADR de la tarea 3, escrito en I0, antes del código, y revisado por un compañero | C3: en el compromiso |
| E1 | El ADR 0001 sostiene el esqueleto del alta del tramo: un proyecto por capa, que se construye en I1 | C3: en el compromiso |
| E2 | No aplica: el bacheo no trae una decisión de estructura nueva; usa la del ADR 0001 | — |
| E3 | El ADR abierto del autor desde QGIS (parte 4) | C3: hace falta antes del Bloque 1 (I6) |
| E5 | Un cliente sin conexión pediría su propio ADR: dónde guarda los datos y cómo los sube. Fuera del compromiso | C2: cliente MAUI |
| E4, E6 | No aplica: no traen una decisión de estructura | — |

En C1, el ADR es el mismo con B y con C. Con B, lo escribe el equipo y lo revisa un compañero (punto 4 de la definición de terminado del Plan); con C, la decisión aceptada se suma a la constitución, que la hace cumplir en cada especificación ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)). Criterio de esta guía.

#### 4. Ejemplos concretos

**EJ-N1.15 (AC).** Demuestra cómo se escribe un ADR del caso con sus cuatro partes y cómo una alternativa se descarta con una corrida. Precondiciones: el SDK que fija `global.json` (10.0.403), o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; red para el primer restore; la carpeta de EJ-N1.11 para el contraste, que no se modifica. Resultado esperado: con las capas como carpetas, el compilador no ve la regla y la prueba sólo ve lo que mira; con una capa por proyecto, una falla equivalente no compila. Dónde: `Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/` (el ADR en `docs/adr/0001-capas-como-proyectos.md`; la corrida en `SALIDA.md`, SDK 10.0.403, 2026-12-09).

El ADR, tal como está en la carpeta:

~~~markdown
---
adr: 0001
titulo: Capas como proyectos
estado: aceptada para los ejemplos de las guías (el proyecto real la confirma o la cambia en su propio ADR)
fecha: 2026-12-09
---

# ADR 0001 · Cada capa del backend es un proyecto

Un ADR (registro de decisión de arquitectura) es, como lo define el glosario del Plan de Trabajo de la PPS, un «Documento breve con una decisión de diseño propia, su contexto, alternativas y consecuencias; no abarca las decisiones fijadas por el organismo». Éste tiene esas cuatro partes, y dos más que ayudan a mantenerlo vivo: cuándo deja de valer y qué pruebas lo sostienen.

## Contexto

- El caso de las guías es el registro de tramos de ruta y sus activos. El backend tiene cuatro capas: dominio, aplicación, infraestructura y la API. El panel es otra aplicación, que consume la API por HTTP y comparte con ella sólo los tipos del contrato (`Contracts`).
- El Plan de Trabajo de la PPS pide «Arquitectura limpia: reglas de negocio escritas una vez en el centro, probadas sin base ni pantalla, compartidas por panel y API», y en la tarea 3, las capas «(dominio, aplicación, infraestructura, API, panel)» y «justificar la plataforma con fuentes oficiales y ADR».
- La regla de dependencia dice que el dominio no nombra a las capas de afuera. La pregunta de este ADR es quién la hace cumplir: el compilador o una prueba.

## Decisión

Cada capa es un proyecto de la solución, con las referencias permitidas y nada más:

| Proyecto | Referencia a |
| --- | --- |
| `Tramos.Domain` | nada |
| `Tramos.Application` | `Domain` |
| `Tramos.Infrastructure` | `Application` (y `Domain`, por transitividad) |
| `Tramos.Contracts` | nada |
| `Tramos.WebAPI` | `Application`, `Infrastructure` (sólo para registrar servicios), `Contracts` |
| `Tramos.Panel` | `Contracts` |

Además, una prueba por capa vigila lo que el compilador no ve (ver «Consecuencias»).

## Alternativas

**A. Las capas como carpetas de un solo proyecto, vigiladas por una prueba.** Es la decisión del ADR 0003 de Lab-E2E.WebBlazor, «Capas como carpetas de un ensamblado, vigiladas por una prueba» ([`docs/adr/0003-capas.md`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/1f02f402054f8b256489e875e10879852dcfc16d/docs/adr/0003-capas.md), revisión `1f02f40`). Ese repositorio descartó los proyectos por capa con este motivo: «rompería la regla del repositorio (un proyecto por aplicación, tres aplicaciones independientes)». **Descartada:**
- esa regla es de aquel repositorio y no rige en este caso;
- con carpetas, el compilador no ve la regla: un tipo del dominio que nombra a `Infrastructure` compila (`SALIDA.md`, pasos 3 y 4);
- todo queda a cargo de la prueba, que ve sólo lo que mira: la de este ejemplo encuentra el tipo prohibido en una propiedad (paso 3) y no lo encuentra dentro de un método (paso 4).

**B. Un solo proyecto, sin separar las capas.** Es el primer escalón de la escalera de opciones de la guía de arquitectura .NET de Lab-Documentos (§9.2), y alcanza mientras no aparezca una señal para subir. **Descartada:** las señales ya están en el caso. Las flechas de esa escalera dicen «una regla se repite o se necesita probarla» y «segundo cliente»; el Plan pide reglas «probadas sin base ni pantalla», y el panel consume la API desde otra aplicación, como cliente remoto (la fila del cliente remoto en §8.3 de la misma guía).

## Consecuencias

- **A favor.** El compilador hace cumplir la regla: si el dominio nombra a `Infrastructure`, el build falla con `error CS0234` (`SALIDA.md`, paso 5, y `EJ-N1.11-Esqueleto/SALIDA.md`, paso 5). Agregar la referencia prohibida no lo arregla: forma un ciclo y el build falla con `error MSB4006` (EJ-N1.11, paso 6).
- **En contra.** Hay más proyectos que mantener, uno de pruebas por capa incluido.
- **Lo que el compilador no ve.** Una referencia prohibida que no forma ciclo, como `Domain → Contracts`, compila; la detecta la prueba de la capa (EJ-N1.11, paso 7). Por eso la decisión lleva igual una prueba por capa, pero la prueba ya no carga con toda la regla.

## Deja de valer si

- una regla del repositorio obliga a un proyecto por aplicación, que es el motivo de la alternativa A;
- o el organismo fija la estructura: un ADR no abarca las decisiones fijadas por el organismo.

## Pruebas que la sostienen

- `EJ-N1.11-Esqueleto/SALIDA.md`: pasos 5 (CS0234), 6 (MSB4006) y 7 (la prueba de la capa).
- `EJ-N1.15-ADR-Capas/SALIDA.md`: pasos 3 y 4 (con carpetas, la falla compila) y paso 5 (una falla equivalente, con proyectos, no compila).

## Fuentes

- Guía de arquitectura .NET de Lab-Documentos, §8.2: «Solo las referencias entre proyectos la hacen cumplir; las carpetas y las *solution folders* ordenan la vista» ([L2405](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md#L2405)); §8.3, las referencias permitidas ([L2409](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md#L2409)); §9.2, la escalera ([L2473](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md#L2473)). Revisión `19fa5b9`, consultada el 2026-12-09.
- Lab-E2E.WebBlazor, ADR 0003, revisión `1f02f40` (enlace arriba), consultado el 2026-12-09.
- Plan de Trabajo de la PPS: el glosario (definición de ADR) y el cuerpo del plan (la estructura y la tarea 3), citados textualmente arriba.
~~~

**La corrida que descarta la alternativa A.** La teoría de carpetas frente a proyectos es de [T-N1.6.2](#t-n1-6-2); aquí se usa para probar un ADR. La alternativa está armada en `alternativa-carpetas/`: un solo proyecto, `EJ-N1.15.Tramos.Carpetas`, con las carpetas `Domain/`, `Application/` e `Infrastructure/`, y un proyecto de pruebas. La prueba de arquitectura es la que vigila la regla, y conviene leerla entera, porque el resultado depende de lo que mira:

```csharp
// alternativa-carpetas/tests/EJ-N1.15.Tramos.Carpetas.Tests/ArquitecturaTests.cs
using System.Reflection;
using Tramos.Carpetas.Domain;

namespace Tramos.Carpetas.Tests;

// Con las capas como carpetas, el compilador no hace cumplir la regla de dependencia:
// la vigila esta prueba. Mira la firma de cada tipo del dominio (campos, propiedades,
// parámetros y valores de retorno) y falla si alguna nombra un tipo de Application o
// de Infrastructure. Lo que no está en una firma, por ejemplo una variable dentro de
// un método, esta prueba no lo ve.
public class ArquitecturaTests
{
    private const BindingFlags Todos =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [Test]
    public void El_dominio_no_nombra_Application_ni_Infrastructure()
    {
        var ensamblado = typeof(Tramo).Assembly;
        var delDominio = ensamblado.GetTypes()
            .Where(t => t.Namespace == "Tramos.Carpetas.Domain");

        var prohibidos = new List<string>();
        foreach (var tipo in delDominio)
        {
            foreach (var usado in TiposEnLaFirma(tipo))
            {
                var espacio = usado.Namespace ?? "";
                if (espacio.StartsWith("Tramos.Carpetas.Application") ||
                    espacio.StartsWith("Tramos.Carpetas.Infrastructure"))
                {
                    prohibidos.Add($"{tipo.Name} -> {usado.FullName}");
                }
            }
        }

        Assert.That(prohibidos, Is.Empty);
    }

    private static IEnumerable<Type> TiposEnLaFirma(Type tipo)
    {
        foreach (var campo in tipo.GetFields(Todos))
            yield return campo.FieldType;
        foreach (var propiedad in tipo.GetProperties(Todos))
            yield return propiedad.PropertyType;
        foreach (var metodo in tipo.GetMethods(Todos))
        {
            yield return metodo.ReturnType;
            foreach (var parametro in metodo.GetParameters())
                yield return parametro.ParameterType;
        }
        foreach (var constructor in tipo.GetConstructors(Todos))
            foreach (var parametro in constructor.GetParameters())
                yield return parametro.ParameterType;
    }
}
```

La **reflexión** es la manera de .NET de leer, mientras el programa corre, qué tipos, campos y métodos tiene un ensamblado compilado. Esta prueba lee las firmas, no el cuerpo de los métodos.

Las dos fallas provocadas escriben, cada una por turno, el archivo `src/EJ-N1.15.Tramos.Carpetas/Domain/TramoQueSeGuarda.cs`. La primera nombra a `Infrastructure` en una propiedad:

```csharp
namespace Tramos.Carpetas.Domain;

public class TramoQueSeGuarda
{
    public Infrastructure.RepositorioDeTramosEnMemoria? Repositorio { get; set; }
}
```

La segunda, dentro de un método:

```csharp
namespace Tramos.Carpetas.Domain;

public class TramoQueSeGuarda
{
    public void Guardar(Tramo tramo)
    {
        var repositorio = new Infrastructure.RepositorioDeTramosEnMemoria();
        repositorio.Guardar(tramo);
    }
}
```

El contraste del paso 5 no repite ese archivo: el repositorio en memoria es de la alternativa y no existe en EJ-N1.11. Es una falla equivalente, en el mismo lugar: el dominio nombra un tipo de `Tramos.Infrastructure` dentro de un método. Se escribe en una copia de EJ-N1.11 (la carpeta original no se toca), como `src/EJ-N1.11.Tramos.Domain/TramoQueSeGuarda.cs`, y usa la clase `Capa` que ya trae el proyecto de infraestructura del esqueleto:

```csharp
namespace Tramos.Domain;

public class TramoQueSeGuarda
{
    public string Guardar()
    {
        return Tramos.Infrastructure.Capa.Nombre;
    }
}
```

Las órdenes, copiadas de `SALIDA.md`. El contenedor se abre desde la raíz del repositorio de guías, ya en `alternativa-carpetas/` (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/alternativa-carpetas \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Adentro, los pasos 3 y 4, cada uno con su `TramoQueSeGuarda.cs` escrito:

```bash
dotnet build EJ-N1.15-Alternativa-Carpetas.slnx
dotnet test EJ-N1.15-Alternativa-Carpetas.slnx --no-build
```

Para el paso 5 se borra ese archivo, se copia EJ-N1.11 en `/tmp` del contenedor y, con el archivo del contraste escrito en la copia, se compila su `Domain`:

```bash
rm src/EJ-N1.15.Tramos.Carpetas/Domain/TramoQueSeGuarda.cs
cp -r ../../EJ-N1.11-Esqueleto /tmp/EJ-N1.11-copia && rm -rf /tmp/EJ-N1.11-copia/src/*/bin /tmp/EJ-N1.11-copia/src/*/obj
dotnet build /tmp/EJ-N1.11-copia/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
```

La salida registrada da:

| Paso | Qué | Código de salida | Resultado |
| --- | --- | --- | --- |
| 1 y 2 | La alternativa sin fallas | 0 y 0 | 0 avisos, 0 errores; las 2 pruebas en verde |
| 3 | El tipo prohibido en una propiedad | build 0, prueba 1 | compila; la prueba falla con `But was: < "TramoQueSeGuarda -> Tramos.Carpetas.Infrastructure.RepositorioDeTramosEnMemoria", … >`, cuatro veces |
| 4 | El tipo prohibido dentro de un método | build 0, prueba 0 | compila y las 2 pruebas pasan: la regla está rota y nadie lo ve |
| 5 | Una falla equivalente (el dominio nombra `Tramos.Infrastructure.Capa` dentro de un método), en una copia de EJ-N1.11 | build 1 | `error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos'` |

Por qué el paso 3 muestra el mismo tipo cuatro veces: la propiedad automática deja el tipo en más de un lugar de la firma, y la prueba cuenta cada uno. Qué cuatro lugares son no se imprimió en la corrida: SIN VERIFICAR. Una prueba que leyera el código compilado de los métodos vería el paso 4; ésa no se construyó ni se corrió.

**Lo que demuestra para el ADR.** Con carpetas, la regla vale lo que vale la prueba; con proyectos, el compilador frena una falla equivalente, también dentro de un método, y la prueba de cada capa queda para lo que el compilador no ve: `Domain → Contracts` (EJ-N1.11, paso 7, ver [T-N1.6.2](#t-n1-6-2)). Es la consecuencia que registra el ADR 0001.

**El ADR que queda abierto: el autor desde QGIS.** Este caso todavía no se puede decidir, y por eso el ADR se deja abierto, con sus opciones y lo que falta. No es un ejemplo con id ni tiene corrida: es el texto del ADR, que se completa cuando se decida.

~~~markdown
---
adr: 0002
titulo: Quién pone el autor de un cambio hecho desde QGIS
estado: abierta
vence: antes del Bloque 1 (I6), cuando el caso suma la geometría
---

# ADR 0002 · El autor de un cambio hecho desde QGIS

## Contexto

- Los técnicos del organismo, «con cuenta individual y conexión directa a la base, crean y corrigen la geometría» (Plan de Trabajo de la PPS).
- El Plan pide «Fecha y autor en toda edición, de la aplicación o de QGIS, sin depender de que cada cliente los informe». En el compromiso alcanza la vía de la aplicación; la vía de QGIS entra en el Bloque 1.
- En el caso, el autor «Sale de la identidad, nunca del cuerpo del pedido» (Caso-De-Estudio.md, sección 4.5; historia HC-8). Pero QGIS no pasa por la API: escribe en la tabla.

## Pregunta

¿Quién pone el autor y la fecha de una fila que QGIS escribe directo en la base, sin que el técnico pueda firmar a nombre de otro?

## Opciones

**1. La base los pone** (criterio de esta guía en el detalle). La columna del autor toma por omisión el usuario de la conexión, lo que cubre sólo el alta. Para que al modificar una fila la base lo vuelva a poner hace falta un disparador (*trigger*): una función que la base ejecuta sola en cada alta o modificación de la tabla, antes de guardar la fila. Cómo se escribe y qué cuesta mantenerlo: SIN VERIFICAR hasta T-N2.5.1. En PostgreSQL, `current_user` «Returns the user name of the current execution context». Pide una cuenta de base por técnico, que el Plan ya prevé. Su costo: la aplicación entra a la base con una sola cuenta, así que la base tiene que distinguir esa cuenta, cuyo autor llega de la identidad, de las cuentas de los técnicos. Y `current_user` «can be changed with SET ROLE»: los permisos de cada cuenta tienen que impedirlo.

**2. Sólo la aplicación escribe.** QGIS lee la base y la geometría entra por la API, que pone el autor desde la identidad. Su costo: el Plan traduce el requisito con la «vía de edición de la geometría fijada por el organismo», y un ADR no abarca lo que fija el organismo. Cómo editaría QGIS a través de la API: SIN VERIFICAR.

## Lo que falta para decidir

1. Confirmar con el organismo si la conexión directa de QGIS es una decisión suya. Si lo es, la opción 2 sale de este ADR.
2. Una corrida con dos cuentas de base: la fila que edita un técnico queda firmada con su cuenta, y la que escribe la aplicación, con el usuario de la identidad.
3. Los permisos de las cuentas de los técnicos: que no puedan cambiar de rol ni escribir la columna del autor.

## Consecuencias de dejarla abierta

En el compromiso no frena nada: el autor sale de la identidad, por la vía de la aplicación.
~~~


Ninguna de las dos opciones se corrió en el caso, y su comportamiento queda SIN VERIFICAR hasta que lo mida [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1), dueña de la fecha y el autor en la guía 1. Desde QGIS se comprueba en el complemento de Mapas, donde se conecta QGIS y se comprueba el autor ([U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3)); el diseño de las cuentas de base que pide el punto 3 es de [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2).

En la tarea 3 este ADR se escribe abierto. Mientras tanto, [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1) construye la fecha y el autor por la vía de la aplicación, la que pide el compromiso del Plan; el ADR tiene que cerrarse antes de I6, cuando QGIS entra al caso.

**El ADR que escribe el practicante en la tarea 3.** El caso que propone el temario para ese ADR es éste: ¿el panel usa `Application` en el mismo proceso o consume la API? El criterio está en la guía de referencia, en la nota de la tabla de referencias permitidas: un cliente referencia `Application` «Solo si el cliente corre en el mismo proceso que el backend (Blazor en el servidor) y es el único. La señal para dejar de hacerlo es la aparición de un cliente remoto» (`ARQ`). Los ejemplos de esta guía eligieron que el panel consuma la API, y por eso en EJ-N1.11 el panel referencia sólo `Contracts`; es una decisión del temario para sus ejemplos, no del proyecto. El ADR del proyecto la confirma o la cambia, con las dos variantes como alternativas. Su plantilla está en la parte 7.

#### 5. Preguntas guía

- ¿Qué decisión de esta solución no es nuestra y no va en un ADR?
  - *Pista:* [T-N1.7.2, parte 2](#t-n1-7-2), el «Qué no es» del primer bloque.
- ¿Qué corrida o qué prueba descartaría tu alternativa, en lugar de una opinión?
  - *Pista:* [T-N1.7.2, parte 4](#t-n1-7-2): «La corrida que descarta la alternativa A» y «Lo que demuestra para el ADR».
- Leés el ADR 0001: ¿qué tendría que pasar en el caso para que deje de valer?
  - *Pista:* la sección «Deja de valer si» del ADR 0001, en [T-N1.7.2, parte 4](#t-n1-7-2), y la escalera de [T-N1.7.1](#t-n1-7-1).
- Un compañero te devuelve tu ADR del panel con «falta la otra variante»: ¿qué agregás, y con qué ancla?
  - *Pista:* «El ADR que escribe el practicante en la tarea 3», en [T-N1.7.2, parte 4](#t-n1-7-2), y la plantilla de la parte 7.
- ¿Cuándo no aplica? Cuando la decisión la fija el organismo, y cuando no es de arquitectura: el nombre de una variable o el orden de dos líneas no llevan ADR.
  - *Pista:* [T-N1.7.2, parte 2](#t-n1-7-2), la respuesta del primer bloque.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Elegimos proyectos porque es la buena práctica» | «Proyectos: con carpetas, un dominio que nombra a `Infrastructure` compila (EJ-N1.15, pasos 3 y 4)» |
| «Alternativas: carpetas, un proyecto» | Cada alternativa con su motivo de descarte y su ancla |
| Un ADR que «decide» usar .NET 10 | .NET 10 lo fija el Plan: no lleva ADR |
| «Decidimos más adelante» | Estado «abierta», con las opciones, lo que falta y cuándo vence |

**Antipatrones.** Escribir el ADR después del código, para justificarlo; no decir cuándo deja de valer; copiar el motivo de otro repositorio sin ver si rige en éste (es lo que descarta la alternativa A); dar por cerrada una decisión a la que le falta un dato.

**Puntos clave.**
- Un ADR guarda una decisión propia con su contexto, sus alternativas y sus consecuencias; lo que fija el organismo no va.
- Una alternativa se descarta con un motivo comprobable, mejor si es una corrida.
- «Deja de valer si» y «Pruebas que la sostienen» lo mantienen vivo.
- Si falta un dato, el ADR queda abierto, con sus opciones y lo que falta.

#### 7. Anexo

Plantilla comentada del ADR. Se publica como [`Plantilla-ADR.md`](Plantilla-ADR.md), la plantilla de la guía 1, para copiar y adaptar; su texto es éste. Para leer un ADR heredado, la misma plantilla y [T-N1.7.4](#t-n1-7-4). Cada comentario es la pregunta que completa el campo.

~~~markdown
---
adr: <número correlativo; no se reutiliza>
titulo: <la decisión, en pocas palabras>
estado: <abierta | aceptada | reemplazada por el ADR n>
fecha: <AAAA-MM-DD>
vence: <sólo si está abierta: ¿antes de qué incremento o de qué hecho hay que decidir?>
---

# ADR <n> · <la decisión, como frase>

## Contexto
<!-- ¿Qué problema obliga a decidir, con qué señales (T-N1.7.1), y qué dice el Plan, con su ancla? -->
<!-- ¿Es una decisión propia? Si la fijó el organismo, no va en un ADR. -->

<!-- Si el estado es «abierta», estas cuatro secciones reemplazan a Decisión y Alternativas
     (como el ADR 0002 de T-N1.7.2):
## Pregunta
     ¿Qué hay que decidir, dicho en una pregunta?
## Opciones
     ¿Qué opciones hay, y qué cuesta cada una?
## Lo que falta para decidir
     ¿Qué dato, qué corrida o qué respuesta falta, y quién la da?
## Consecuencias de dejarla abierta
     ¿Qué frena, y qué no, mientras no se decida?
-->

## Decisión
<!-- ¿Qué se decidió, dicho para que se pueda comprobar (una tabla, una regla)? -->

## Alternativas
<!-- ¿Qué otras opciones había, y por qué se descartó cada una? ¿Qué corrida o fuente lo muestra? -->
<!-- En el ADR del panel: variante 1, el panel usa Application en el mismo proceso; variante 2, el panel
     consume la API. Criterio: ¿el panel corre en el mismo proceso y es el único cliente? (ARQ L2424) -->

## Consecuencias
<!-- ¿Qué se gana, qué se paga y qué queda sin cubrir? -->

## Deja de valer si
<!-- ¿Qué señal obligaría a revisar esta decisión? -->

## Pruebas que la sostienen
<!-- ¿Qué prueba o qué salida fallaría si alguien rompe la decisión? -->

## Fuentes
<!-- ¿Qué fuentes oficiales y qué salidas se citan, con su revisión y su fecha? -->
~~~

**Lista de verificación.**
- [ ] La decisión es propia: no repite algo fijado por el organismo.
- [ ] El contexto nombra las señales, con ancla.
- [ ] Hay al menos una alternativa, con su motivo de descarte comprobable.
- [ ] Las consecuencias dicen también lo que la decisión no cubre.
- [ ] «Deja de valer si» y «Pruebas que la sostienen» están completos.
- [ ] Si falta un dato, el estado es «abierta» y dice qué falta y cuándo vence.
- [ ] Lo revisó un compañero.

**Fuentes.**
- EJ-N1.15, `Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/` (`docs/adr/0001-capas-como-proyectos.md` y `SALIDA.md`, SDK 10.0.403, 2026-12-09); EJ-N1.11, `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md`, pasos 5 a 7.
- `ARQ`, revisión `19fa5b9`: §8.3 (L2409-L2424).
- Lab-E2E.WebBlazor (público), ADR 0003, revisión `1f02f40`. https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/1f02f40/docs/adr/0003-capas.md, consultado el 2026-12-09.
- PostgreSQL Global Development Group. *System Information Functions and Operators*, PostgreSQL 18, tabla 9.71 y su nota. https://www.postgresql.org/docs/18/functions-info.html, consultada el 2026-12-09.

<a id="t-n1-7-3"></a>
### T-N1.7.3 Evaluar un paquete NuGet

Marca PPS: esencial; Central Package Management, opcional · Escenarios: E1 · Ejemplos: EJ-N1.9 (E: captura L24, SDK 10.0.400, imagen `mcr.microsoft.com/dotnet/sdk:10.0@sha256:e1ffd2a92ae8…`, 2026-09-18)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir si un paquete de terceros puede entrar al proyecto con cinco preguntas, dos de ellas comprobables desde la terminal, y a fijar su versión en un solo lugar.

**Qué se necesita.** [T-N1.1.2](#t-n1-1-2) (qué es un paquete NuGet y en qué se diferencia de una referencia de proyecto), [U-N1.6](#u-n1-6), una terminal y red.

Un paquete NuGet trae código de afuera de la solución: alguien más lo escribió, lo mantiene y le pone una licencia. Sumarlo cuesta una línea en el `.csproj`, y sacarlo después puede costar mucho más. El Plan pide las «versiones fijadas» en la tarea 5. Esta sección enseña la ficha que se completa antes de la primera línea de código que dependa del paquete, con un caso real: AutoMapper, que cambió de licencia y tenía una vulnerabilidad conocida en su última versión de licencia MIT.

#### 2. Definición

**¿Puedo sumar este paquete al proyecto?**

**Respuesta: sí, si pasa cinco preguntas, «soporte, licencia, vulnerabilidades conocidas, alternativa nativa y costo de salida; las cinco antes de agregar la primera línea que dependa del paquete» (`ARQ`).**

Resuelve el «lo agrego y vemos» que deja al proyecto atado a un paquete que no puede usar. **Qué no es:** elegir «el más descargado», ni comprobar que compila: un paquete popular puede tener una licencia que el organismo no puede aceptar, y uno que compila puede tener un aviso de seguridad. Tampoco es una referencia de proyecto: la referencia une dos proyectos propios ([T-N1.1.2](#t-n1-1-2)); el paquete trae código ajeno.

Cinco términos de apoyo, en una frase cada uno. La **licencia** es el permiso con que el autor deja usar su código, y sus condiciones. Una **licencia dual** ofrece dos licencias a elegir, por ejemplo una abierta con obligaciones y una comercial paga. Un **aviso de seguridad** es la publicación de una vulnerabilidad conocida: GitHub los numera `GHSA-…` y el registro común los numera `CVE-…`. La **alternativa nativa** es hacer lo mismo con la plataforma o con código propio, sin el paquete. El **costo de salida** es lo que hay que reescribir si el paquete se saca.

**¿Qué pide el Plan sobre las licencias, y hasta dónde llega?**

**Respuesta: código abierto «Sin excepciones: lenguaje, marco de trabajo y librería de mapa», no para todo paquete; la licencia de cada paquete se evalúa igual en la ficha.**

Resuelve leer el Plan con su alcance. **Qué no es:** una regla que prohíba todo paquete con licencia comercial, ni un permiso para cualquier licencia en lo que no es lenguaje, marco ni mapa. El caso que enseña la guía de referencia: MediatR, «12.5.0 Apache-2.0; desde 13.0.0 RPL-1.5 o comercial», y AutoMapper, «14.0.0 es la última MIT» y «desde 15.0.0 RPL-1.5 o comercial» (`ARQ`). La licencia comercial tiene una versión comunitaria gratuita, que la misma guía registra como «No disponible para agencias de gobierno ni cuasi gubernamentales» (`ARQ`): ése es el motivo que pesa para el organismo. La otra opción, RPL-1.5, es una licencia abierta: la Open Source Initiative la lista como aprobada («Approved: September 1, 2009»), pero obliga a publicar el código de las extensiones también en el uso interno, salvo la investigación y el uso personal: su «Deploy» incluye «any and all internal use or distribution of Licensed Software within Your business or organization other than for Research and/or Personal Use», y «You must make available, under the terms of this License, the Source Code of any Extensions that You Deploy» (OSI). Si esa obligación es aceptable para el organismo es una pregunta legal: SIN VERIFICAR. Los datos de licencias de la guía de referencia son de 2026-09-18, y ella misma advierte: «Antes de usarlos en una decisión, volver a verificarlos en la fuente» (`ARQ`); aquí sólo se volvió a verificar RPL-1.5.

**¿Dónde se fija una sola vez la versión de cada paquete, para que todos los proyectos usen la misma?**

**Respuesta: en Central Package Management (CPM), un archivo `Directory.Packages.props` en la raíz del repositorio con la propiedad `ManagePackageVersionsCentrally` en `true` (opcional).**

Resuelve que dos proyectos de la misma solución terminen con versiones distintas del mismo paquete. Microsoft lo explica así: «create a `Directory.Packages.props` file at the root of your repository and set the MSBuild property `ManagePackageVersionsCentrally` to `true`», y en cada proyecto se escribe el `<PackageReference />` «without the `Version` attribute» (Microsoft Learn, *Central Package Management*, actualizada el 2026-03-03). El repositorio de los ejemplos de esta guía lo usa: su `Directory.Packages.props` fija, por ejemplo, NUnit para todas las pruebas. **Qué no es:** `global.json`, que fija la versión del SDK y no la de los paquetes ([T-N1.1.1](#t-n1-1-1)).

La ficha completa deja una decisión, «entra con la versión X» o «no entra: alternativa nativa», y una línea en `Directory.Packages.props` si entra. Con eso termina la parte de N1 que se construye. Lo que queda, la pregunta «¿qué estilos voy a oír nombrar y por qué todavía no los necesito?», es de reconocimiento y la responde [U-N1.8](#u-n1-8).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Todo paquete del esqueleto del alta del tramo sale de `Directory.Packages.props`; uno nuevo pasa antes por la ficha. El mapeo, por ejemplo, tiene su alternativa nativa (constructores y métodos escritos a mano, `ARQ` §9.4). La ficha entra en I1, con las versiones fijadas de la tarea 5 | C3: en el compromiso |
| E2 | El bacheo usa los mismos paquetes; no agrega ficha si no agrega paquete | Ninguno |
| E4 | Con las versiones fijas, otra computadora restaura los mismos paquetes | Con el SDK de `global.json` ([T-N1.1.1](#t-n1-1-1)) |
| E5 | Los paquetes de un cliente MAUI pasan la misma ficha | C2; fuera del compromiso |
| E3, E6, E7 | No aplica: QGIS no es un paquete del proyecto, la revisión en oficina no suma código, y en E7 todavía no se suma ningún paquete | — |

En C1 no hay diferencia: la ficha es la misma con B y con C. Con C, si un asistente propone un paquete, la ficha se completa igual antes de aceptarlo (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N1.9 (E).** Demuestra las dos comprobaciones que se hacen desde la terminal: la vulnerabilidad conocida con `dotnet list package --vulnerable`, que consulta la base de avisos de nuget.org, y la licencia que declara cada versión en su archivo de metadatos, el `.nuspec` (`ARQ`). Precondiciones: un proyecto descartable (en la captura, `EvaluarDependencia`; por ejemplo, una consola de `dotnet new console`), red y `curl`, el programa de terminal que descarga una URL. Dónde: `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L24-evaluar-dependencia.txt` de Lab-Documentos, último cambio en `203ebd7` (revisión del repositorio `19fa5b9`); SDK 10.0.400, imagen `mcr.microsoft.com/dotnet/sdk:10.0` con el digest `sha256:e1ffd2a92ae84c1291bc1b6887501f8af98e6331e7af6d4c8d37168c5e87a64c` (la etiqueta `10.0` se mueve; el digest fija la imagen que corrió), 2026-09-18. No se volvió a correr con el SDK 10.0.403.

La orden de la captura, partida en líneas para leerla:

```bash
dotnet add package AutoMapper --version 14.0.0 | tail -3
dotnet list package --vulnerable
for v in automapper/14.0.0 automapper/15.0.0 mediatr/12.5.0 mediatr/13.0.0; do
  echo "== $v"
  curl -s https://api.nuget.org/v3-flatcontainer/$v/$(basename $(dirname $v)).nuspec \
    | grep -o "<license[^>]*>[^<]*</license>"
done
```

Resultado esperado, tal como quedó registrado. La salida de `dotnet add` está cortada por `tail -3` y no trae avisos. El aviso aparece en la restauración que hace `dotnet list package --vulnerable` antes de listar:

```text
/tmp/work/EvaluarDependencia/EvaluarDependencia.csproj : warning NU1903: Package 'AutoMapper' 14.0.0 has a known high severity vulnerability, https://github.com/advisories/GHSA-rvv3-g6hj-g44x
```

y la lista de vulnerables y las licencias:

```text
Project `EvaluarDependencia` has the following vulnerable packages
   [net10.0]: 
   Top-level Package      Requested   Resolved   Severity   Advisory URL                                     
   > AutoMapper           14.0.0      14.0.0     High       https://github.com/advisories/GHSA-rvv3-g6hj-g44x

== automapper/14.0.0
<license type="expression">MIT</license>
== automapper/15.0.0
<license type="file">LICENSE.md</license>
== mediatr/12.5.0
<license type="expression">Apache-2.0</license>
== mediatr/13.0.0
<license type="file">LICENSE.md</license>
```

Cómo se lee. En 14.0.0 la licencia es una **expresión**, `MIT`, que se reconoce sin abrir nada; en 15.0.0 pasa a ser un **archivo**, `LICENSE.md`, que hay que abrir para saber qué dice. Según la guía de referencia, ese archivo es la licencia dual (`ARQ`). El aviso GHSA-rvv3-g6hj-g44x (CVE-2026-32933, severidad alta) es una denegación de servicio, y está corregido en 15.1.1 y 16.1.1 (`ARQ`): la versión sin la falla es una versión con licencia dual. La base de avisos cambia con el tiempo, así que una corrida de hoy puede listar otros avisos: SIN VERIFICAR.

La ficha que sale de la captura, con los datos de la guía de referencia a 2026-09 (`ARQ` §9.4):

| Pregunta | AutoMapper | Mapeo a mano |
| --- | --- | --- |
| ¿Tiene soporte? | Sí, en la rama con licencia dual | No aplica |
| ¿Qué licencia? | MIT hasta 14.0.0; RPL-1.5 o comercial desde 15.0.0 | Código propio |
| ¿Vulnerabilidades conocidas? | Alta (denegación de servicio) en toda versión menor que 15.1.1 y en 16.0.0 a 16.1.0 | Ninguna agregada |
| ¿Hay alternativa nativa? | Constructores y métodos `From` escritos a mano | — |
| ¿Cuánto cuesta salir? | Reescribir cada perfil de mapeo | — |

Decisión: no entra. La guía de referencia no adopta AutoMapper ni MediatR, porque «el caso no necesita lo que aportan» (`ARQ`), y el caso de estudio tampoco: [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5) recomienda el mapeo a mano o la proyección, y nombra AutoMapper sólo por su licencia (el temario de las guías).

**CPM en los ejemplos (opcional).** Cada proyecto de los ejemplos nombra el paquete sin versión, como el de pruebas de EJ-N1.15: `<PackageReference Include="NUnit" />`. La versión está una sola vez, en `Directory.Packages.props`, en la raíz del repositorio de las guías.

#### 5. Preguntas guía

- ¿Qué mirarías antes de agregar un paquete, y cuáles de esas cosas podés comprobar desde la terminal?
  - *Pista:* [T-N1.7.3, parte 2](#t-n1-7-3), el primer bloque, y EJ-N1.9 en la parte 4.
- Te proponen sumar MediatR «para ordenar los casos de uso»: ¿qué responde cada fila de la ficha, y cuál es la alternativa nativa ([T-N1.5.1](#t-n1-5-1))?
  - *Pista:* el bloque de las licencias en [T-N1.7.3, parte 2](#t-n1-7-3), que trae el caso de MediatR, y la ficha de la parte 7; la alternativa nativa, en [T-N1.5.1, parte 2](#t-n1-5-1).
- La única versión sin la vulnerabilidad tiene otra licencia: ¿qué decidís, y a quién se lo preguntás?
  - *Pista:* «Cómo se lee», en [T-N1.7.3, parte 4](#t-n1-7-3), y el bloque «¿Qué pide el Plan sobre las licencias, y hasta dónde llega?» de la parte 2.
- ¿Por qué una licencia `LICENSE.md` pide más trabajo que una expresión `MIT`?
  - *Pista:* «Cómo se lee», en [T-N1.7.3, parte 4](#t-n1-7-3).
- ¿Cuándo no aplica? A lo que el Plan ya fijó como plataforma: .NET 10 no se evalúa con la ficha; de eso sólo se fija la versión. Tampoco a un experimento descartable que nunca llega al repositorio (criterio de esta guía).
  - *Pista:* [T-N1.7.2, parte 2](#t-n1-7-2), el «Qué no es» del primer bloque.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Tiene millones de descargas, es confiable» | La ficha con las cinco filas y su fuente |
| «Licencia: ver nuget.org» | «14.0.0: expresión `MIT`; 15.0.0: archivo `LICENSE.md` con licencia dual (L24)» |
| La versión escrita en cada `.csproj` | Una sola vez, en `Directory.Packages.props` |
| «Actualizamos a la última» | «Actualizamos a 15.1.1 porque corrige GHSA-rvv3-g6hj-g44x; cambia la licencia: se revisa la ficha» |

**Antipatrones.** Agregar el paquete y evaluarlo después; confiar en un dato de licencia sin fecha; leer el Plan como si exigiera código abierto para todo paquete, o como si no exigiera nada; actualizar una versión sin volver a mirar su licencia.

**Puntos clave.**
- Cinco preguntas antes de la primera línea que dependa del paquete: soporte, licencia, vulnerabilidades, alternativa nativa y costo de salida.
- La vulnerabilidad y la licencia se comprueban desde la terminal; los datos de licencias son volátiles y llevan fecha.
- El Plan exige código abierto para el lenguaje, el marco y la librería de mapa; la licencia de todo paquete se evalúa igual.
- Las versiones se fijan una vez, en `Directory.Packages.props` (CPM, opcional).

#### 7. Anexo

La ficha de paquete no tiene archivo propio: se comenta aquí y se guarda junto al ADR o en la descripción del cambio que suma el paquete (criterio de esta guía).

| Campo | Pregunta que lo completa |
| --- | --- |
| Paquete y versión | ¿Qué paquete, en qué versión exacta, y para qué lo necesita el caso? |
| Soporte | ¿Quién lo mantiene, y la versión elegida sigue recibiendo correcciones? |
| Licencia | ¿Es una expresión o un archivo? ¿Qué dice el archivo? ¿Qué obliga, y lo puede aceptar el organismo? Con la fecha de la consulta |
| Vulnerabilidades conocidas | ¿Qué da `dotnet list package --vulnerable` hoy? ¿En qué versión se corrige cada aviso, y con qué licencia viene esa versión? |
| Alternativa nativa | ¿Lo resuelve la plataforma o un código propio corto? |
| Costo de salida | ¿Cuántos archivos habría que reescribir si se saca? |
| Decisión | ¿Entra, con qué versión fijada en `Directory.Packages.props`, o queda afuera y por qué? |

**Lista de verificación.**
- [ ] Las cinco preguntas respondidas, cada una con su fuente y su fecha.
- [ ] La licencia leída en el `.nuspec` de la versión elegida, no de otra.
- [ ] `dotnet list package --vulnerable` corrido con la versión elegida.
- [ ] Si la decisión es «entra», la versión está en `Directory.Packages.props` y el `.csproj` no la repite.
- [ ] Si la decisión cambia la estructura, se escribió o actualizó el ADR ([T-N1.7.2](#t-n1-7-2)).

**Fuentes.**
- `ARQ`, revisión `19fa5b9`: §9.4 (L2500-L2525) y anexo C (L2713-L2724).
- EJ-N1.9, captura L24 del laboratorio de `ARQ` (público), último cambio en `203ebd7`, SDK 10.0.400, 2026-09-18. https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/L24-evaluar-dependencia.txt, consultada el 2026-12-09.
- Open Source Initiative. *Reciprocal Public License 1.5 (RPL-1.5)*. https://opensource.org/license/rpl-1-5, consultada el 2026-12-09.
- Microsoft Learn. *Central Package Management*, actualizada el 2026-03-03. https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management, consultada el 2026-12-09.
- `Directory.Packages.props`, en la raíz del repositorio de las guías.

<a id="t-n1-7-4"></a>
### T-N1.7.4 Leer un ADR heredado y aceptarlo o reemplazarlo

Marca PPS: complementario · Escenarios: E7, E1 · Ejemplos: EJ-N1.15 (AC, el ADR 0001 transcripto en [T-N1.7.2](#t-n1-7-2)) · EJ-N7.14 (el traspaso desde `id1-i5`, en [U-N7.8](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-8))

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer un ADR que escribió otro grupo, comprobar si su decisión todavía vale con lo que el mismo ADR dice («Deja de valer si» y «Pruebas que la sostienen»), y decidir entre seguirlo y reemplazarlo con un ADR nuevo, sin editar el viejo.

**Qué se necesita.** [T-N1.7.2](#t-n1-7-2) (las partes de un ADR y sus estados) y el sistema levantado desde la etiqueta que se recibió ([T-N7.8.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-2)).

Quien recibe un sistema hecho ([U-N7.8](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-8)) recibe también sus decisiones. Algunas le van a parecer raras, y la tentación es cambiarlas en la primera semana. Esta sección enseña a leerlas antes: un ADR heredado no es una opinión del grupo anterior, es la respuesta a un problema que ese grupo tenía, con las señales que lo obligarían a cambiar.

#### 2. Definición

**Pregunta: recibí un ADR que no escribí: ¿lo sigo o lo cambio?**

**Respuesta: lo sigo mientras ninguna de sus señales de «Deja de valer si» se haya cumplido y sus «Pruebas que la sostienen» pasen; si una señal se cumplió, o hay un hecho nuevo que el contexto no consideró, escribo un ADR nuevo que lo reemplaza, y el viejo queda marcado como reemplazado.**

Resuelve dos errores opuestos: obedecer una decisión que ya no vale, y deshacer una que sí vale porque no se entendió su porqué. La guía del Servicio Digital del gobierno del Reino Unido nombra el caso: «This is especially true as new people join the projects when those involved in the early stages are no longer around.», es decir, el porqué se pierde sobre todo cuando llega gente nueva y los que decidieron ya no están ([GDS Way, *Architecture decisions*](https://gds-way.digital.cabinet-office.gov.uk/standards/architecture-decisions.html)). **Qué no es:** editar el ADR viejo para que diga otra cosa. Martin Fowler: «Once an ADR is accepted, it should never be reopened or changed - instead it should be superseded.» ([Architecture Decision Record](https://www.martinfowler.com/bliki/ArchitectureDecisionRecord.html)). La misma guía del Reino Unido pide que el viejo quede «clearly marked as “superseded”», marcado a la vista como reemplazado.

**¿En qué orden se lee un ADR heredado?**

**Respuesta: estado y fecha; contexto; «Deja de valer si»; «Pruebas que la sostienen», corridas sobre la etiqueta recibida; recién después, la decisión y las alternativas.**

Resuelve leer sólo la decisión y juzgarla por gusto. El estado dice si hay algo que seguir: uno «abierto» es trabajo heredado, con su vencimiento, y va a la lista de lo pendiente ([T-N7.8.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-3)); uno «reemplazado» remite al que rige. El contexto dice qué problema había. Las dos partes del final dicen si el problema sigue igual. **Qué no es:** una auditoría de todo el registro: se leen primero los ADR que tocan la pieza que se va a construir.

**¿Qué queda escrito después de leerlo?**

**Respuesta: una de tres cosas: «aceptado, sin cambios» (una línea en el traspaso recibido o en la descripción del primer cambio), un ADR nuevo con estado «aceptada» que dice en su contexto a cuál reemplaza, o una pregunta abierta, con su vencimiento, si falta un dato para decidir.**

Resuelve que la decisión de seguir también se pierda. El ADR nuevo se escribe con la misma plantilla, [`Plantilla-ADR.md`](Plantilla-ADR.md), y el viejo cambia sólo su estado a «reemplazado por el ADR n» (criterio de esta guía, sobre las dos fuentes de arriba).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Antes de planificar el incremento que se hereda, se leen los ADR que lo tocan | C3: lo pendiente del caso define cuáles se leen primero |
| E1 | La pieza nueva del alta del tramo respeta la estructura decidida en el ADR 0001, salvo que una de sus señales se haya cumplido | Ninguno |
| E2 a E6 | No agregan nada propio: se aplica cuando el cambio toca una decisión registrada | — |

En C1 no hay diferencia de fondo. Con C, si un asistente propone «simplificar» una estructura decidida, se le pide que lea el ADR y diga qué señal de «Deja de valer si» se cumplió (criterio de esta guía).

#### 4. Ejemplos concretos

**El ADR 0001, leído por quien llega.** Es el de EJ-N1.15 que transcribe [T-N1.7.2](#t-n1-7-2): cada capa del backend es un proyecto. Quien recibe el sistema en I5 lo lee en el orden de la parte 2. Estado: aceptada. «Deja de valer si»: se revisa la escalera de [T-N1.7.1](#t-n1-7-1) leída al revés; si ninguna señal se cumplió, la decisión sigue. «Pruebas que la sostienen»: se corren sobre la etiqueta recibida; si pasan, queda «aceptado, sin cambios», en una línea.

**El ADR 0002, abierto.** Quién firma un cambio hecho desde QGIS. Llega abierto, con lo que falta para decidir: no se sigue ni se reemplaza; pasa a la lista de trabajo heredada, con su vencimiento ([T-N7.8.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-3)).

**Un reemplazo.** Si el grupo que llega suma un segundo cliente de la API además del panel, se cumple la condición que el ADR del panel puso para consumir la API en vez de usar `Application` en el mismo proceso (la variante 2 del Anexo de [T-N1.7.2](#t-n1-7-2)). Se escribe un ADR nuevo con esa señal en su contexto, y el viejo pasa a «reemplazado por el ADR n».

#### 5. Preguntas guía

- Te parece que el ADR 0001 tiene demasiados proyectos: ¿qué parte del ADR mirás antes de proponer cambiarlo?
  - *Pista:* el segundo bloque de [T-N1.7.4, parte 2](#t-n1-7-4).
- ¿Por qué no se corrige el ADR viejo para que diga lo nuevo?
  - *Pista:* la cita de Fowler en [T-N1.7.4, parte 2](#t-n1-7-4).
- Recibiste un ADR «abierto» con el vencimiento pasado: ¿qué hacés con él?
  - *Pista:* [T-N7.8.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-3), lo pendiente como lista de trabajo.
- ¿Cuándo no aplica? Cuando el sistema lo hizo el mismo grupo y la decisión es de este incremento: ahí se revisa el ADR propio con [T-N1.7.2](#t-n1-7-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «No entendemos por qué son cinco proyectos, los juntamos» | «El ADR 0001 sigue: ninguna señal de "Deja de valer si" se cumplió y sus pruebas pasan en la etiqueta recibida» |
| Editar el ADR 0001 para que diga la decisión nueva | ADR nuevo que nombra al 0001 en su contexto; el 0001 queda «reemplazado por el ADR n» |
| El ADR abierto, olvidado | El ADR abierto en la lista de lo pendiente, con dueño y vencimiento |

**Antipatrones.** Cambiar una decisión heredada antes de levantar el sistema y correr sus pruebas; reemplazar por gusto, sin una señal; borrar el ADR viejo.

**Puntos clave.**
- Un ADR heredado se lee por estado, contexto, «Deja de valer si» y sus pruebas, antes que por su decisión.
- Se sigue mientras ninguna señal se cumplió y sus pruebas pasan.
- Se reemplaza con un ADR nuevo; el viejo no se edita, sólo cambia su estado.
- La decisión de seguirlo también queda escrita.

#### 7. Anexo

La plantilla es la misma de [T-N1.7.2](#t-n1-7-2): [`Plantilla-ADR.md`](Plantilla-ADR.md). Para leer uno heredado, esta lista.

**Lista de verificación.**
- [ ] El sistema está levantado desde la etiqueta recibida.
- [ ] Leí estado, contexto, «Deja de valer si» y «Pruebas que la sostienen» antes que la decisión.
- [ ] Corrí sus pruebas sobre la etiqueta.
- [ ] Quedó escrito «aceptado, sin cambios», un ADR nuevo que lo reemplaza o una pregunta abierta con vencimiento.
- [ ] Si lo reemplacé, el viejo sólo cambió su estado y remite al nuevo.

**Fuentes.**
- Martin Fowler. *Architecture Decision Record*. https://www.martinfowler.com/bliki/ArchitectureDecisionRecord.html, consultada el 2026-12-21.
- Government Digital Service. *The GDS Way: Architecture decisions*. https://gds-way.digital.cabinet-office.gov.uk/standards/architecture-decisions.html, consultada el 2026-12-21.
- EJ-N1.15, `Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/` (`docs/adr/0001-capas-como-proyectos.md`).

<a id="u-n1-8"></a>
## U-N1.8 Estilos que no hacen falta todavía

Marca PPS: opcional · Escenarios: sin escenario propio · Ejemplos: ninguno

**Qué es.** Mientras se construyen el alta del tramo (E1) y la del bacheo (E2), van a aparecer nombres de otros estilos de arquitectura: Vertical Slice, monolito modular, CQRS, microservicios, arquitectura dirigida por eventos y DDD estratégico. Esta unidad no enseña a construir ninguno. Es una tabla para reconocerlos: qué problema resuelve cada uno, con qué concepto de esta guía se confunde y qué señal tendría que aparecer en el caso de estudio para que hiciera falta.

**Para quién.** El practicante de cualquier perfil que ya leyó [U-N1.7](#u-n1-7) y quiere ubicar esos nombres cuando los oye en una charla, en una oferta de trabajo o en otro proyecto. Es de lectura opcional: el Plan de Trabajo de la PPS no la pide (el temario de las guías) y ninguna unidad de la guía la tiene como prerrequisito.

**Qué deja.** Reconocer los seis estilos de la tabla y, para cada uno, decir qué señal del caso lo justificaría y qué parte de la solución actual sólo reenviaría si se adoptara hoy. No tiene evaluación en el compromiso de la PPS (el temario de las guías): el lector se comprueba solo con las dos primeras preguntas guía del final.

**Qué hay que saber antes.**
- [U-N1.7](#u-n1-7) (guía 1, «Escalera, ADR y dependencias»), sobre todo [T-N1.7.1](#t-n1-7-1): la escalera de opciones.
- [U-N1.2](#u-n1-2): la regla de dependencia.
- [T-N1.4.1](#t-n1-4-1): Entity y Value Object.
- [T-N1.5.1](#t-n1-5-1): los mensajes command y query.
- [T-N1.6.3](#t-n1-6-3): el panel como cliente de la API.

**Temas.** Ninguno: la unidad es una sola tabla de reconocimiento, sin secciones (el temario no le asigna temas).

**El criterio que ordena la tabla**

La escalera de [T-N1.7.1](#t-n1-7-1) dice cuándo agregar una pieza: «se sube cuando el escalón actual obliga a repetir una regla o a romper un contrato; es sobreingeniería cuando una capa solo reenvía» (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`, §9.3), y «se sube un escalón cuando aparece la señal, y no antes» (`ARQ` §9.2). Criterio de esta guía: la misma regla vale para un estilo entero. Cada estilo de la tabla resuelve un problema real y tiene un costo; si el problema no está en el caso, sólo queda el costo.

Las palabras que usa la tabla, en una frase cada una:
- **Monolito:** un sistema que se construye y se pone en marcha como una sola pieza, aunque por dentro tenga capas o proyectos.
- **Desplegar:** poner en marcha una versión del sistema en el lugar donde corre. Un sistema de «un solo despliegue» se pone en marcha entero, de una vez.
- **Escalar:** darle a una parte del sistema más recursos (más máquinas, más memoria) para que atienda más pedidos.
- **Sincrónico:** quien hace un pedido espera la respuesta antes de seguir, como el panel cuando da de alta un tramo.
- **Asincrónico:** quien manda un mensaje sigue con lo suyo sin esperar la respuesta.
- **Consistencia eventual:** durante un rato, dos partes del sistema pueden ver datos distintos, y se ponen de acuerdo después.
- **Contexto delimitado** (*bounded context*): el borde dentro del cual un modelo del negocio y sus palabras significan una sola cosa.

Y tres siglas: **DDD** (*Domain-Driven Design*, diseño guiado por el dominio); **CQRS** (*Command Query Responsibility Segregation*, separar la responsabilidad de las órdenes que cambian datos de la de las consultas que los leen); **MVP** (*Minimum Viable Product*, producto mínimo viable: la primera versión que ya sirve para algo).

**La tabla de reconocimiento**

| Estilo | Qué resuelve | Qué no es (el vecino de esta guía) | Señal que lo justificaría | Por qué en el caso todavía no |
| --- | --- | --- | --- | --- |
| **Vertical Slice** (rebanada vertical) | Ordena el código por pedido y no por capa técnica: cada funcionalidad junta lo suyo, de la pantalla a la base. Su regla: poco acoplamiento entre rebanadas y mucho dentro de cada una («Minimize coupling between slices, and maximize coupling in a slice», Bogard, 2018) | No es «no tener capas»: cada rebanada decide por sí misma cómo resolver su pedido, con capas o sin ellas («can decide for itself how to best fulfill the request», Bogard, 2018). Tampoco es el caso de uso de [T-N1.5.1](#t-n1-5-1), que vive dentro de la capa `Application` | Criterio de esta guía: cambiar una funcionalidad obliga a tocar todas las capas, y en varias la clase sólo reenvía, como el handler que «solo llama al Repository y devuelve» (`ARQ` §9.3) | La señal no aparece hoy: el `AltaDeTramoHandler` de la cadena (EJ-N1.13, [U-N1.5](#u-n1-5)) no sólo reenvía, porque comprueba que la ruta exista y que el código no se repita, y confirma con `IUnidadDeTrabajo`. Las reglas del diccionario de E1 y E2 viven en el dominio ([U-N1.4](#u-n1-4)) y las comparten el panel y la API (Plan de Trabajo de la PPS). Criterio de esta guía, además: su objeto de estudio es la regla de dependencia comprobada al compilar, con un proyecto por capa ([U-N1.2](#u-n1-2), [U-N1.6](#u-n1-6)) |
| **Monolito modular** | Un solo despliegue, partido por dentro en módulos con límites entre ellos. La guía de microservicios de Lab-Documentos (en adelante, `LD`) lo pone como el punto medio de su tabla de backend, entre el monolito y los microservicios (§10.1, L521-L531). Su frase más clara está en la parte de frontend, donde cada módulo es una biblioteca de Razor: «Desde afuera parece un monolito, por dentro cada módulo es independiente» (§6.4, L373) | No son las capas de Clean. Criterio de esta guía: la capa parte el sistema por responsabilidad técnica (dominio, aplicación, infraestructura); el módulo lo parte por área del negocio, y cada módulo puede tener sus propias capas | Varias áreas del negocio con fronteras claras. Esa misma guía ubica el monolito modular entre 2 y 5 «dominios de negocio» (§10.1, L526): es un criterio suyo, no una medida | Hoy hay un área conducida, E1 → E2: el bacheo usa la fila que dejó el alta del tramo (marco de referencia, §1, «El hilo conducido»). El Plan de Trabajo de la PPS prevé que «las etapas se suman como módulos»: la señal que hay que vigilar es una etapa nueva con sus propias reglas y sus propios datos. La guía de `LD` no es pareja en esto: su matriz de madurez pone el «Monolito modular (un solo deploy, separación por carpetas)» ya en la etapa MVP, de 1 a 3 desarrolladores (§10.4, L563), mientras que §6.4 pide un proyecto por módulo |
| **CQRS** (*Command Query Responsibility Segregation*) | Usa un modelo para escribir y otro distinto para leer («a different model to update information than the model you use to read information», Fowler, 2011). Fowler advierte que agrega complejidad y que conviene sólo en partes de un sistema y no en todo («CQRS should only be used on specific portions of a system», Fowler, 2011; `ARQ` §4.8, L1359) | No son los mensajes command y query de [T-N1.5.1](#t-n1-5-1) sobre un mismo modelo: «Llamar CQRS a eso induce a creer que se adoptó un patrón que no se adoptó» (`ARQ` §4.8). Tampoco es la consulta que devuelve un DTO armado en la misma consulta, como la de los tramos de una ruta en EJ-N3.16 ([T-N2.7.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-5), [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)): lee de la misma base y del mismo esquema. Criterio de esta guía: hay CQRS cuando la lectura tiene un modelo propio que se diseña y se mantiene aparte del de escritura | Criterio de esta guía: la consulta necesita una forma de los datos que la entidad de escritura no puede dar sin deformarse | En E1, el alta y la consulta de sólo lectura trabajan sobre el mismo tramo ([marco de referencia, §2, E1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)) |
| **Microservicios** | Parte la aplicación en servicios chicos y autónomos («a collection of small, autonomous services»), cada uno con una sola capacidad del negocio dentro de un contexto delimitado («a single business capability within a bounded context»), que se despliegan por separado y guardan sus propios datos (Microsoft, *Microservices architecture style*) | No es tener un panel que llama a una API: el panel es un cliente ([T-N1.6.3](#t-n1-6-3)), y el dominio, las reglas y la base siguen siendo uno solo | Equipos que necesitan desplegar cada uno por su lado, o partes con necesidades de escala distintas (`LD`, §2.1). Microsoft pide además evaluar si el equipo tiene la formación y la experiencia para llevarlo adelante («whether the team has the skills and experience to be successful») | La misma guía de `LD` desaconseja el estilo para un «Producto pequeño con un solo equipo de 1-3 personas», para un «MVP o prototipo» y para un «Dominio de negocio cohesivo sin fronteras claras» (§2.1, L122-L124), que es lo que muestra el caso. Microsoft advierte que tiene más piezas en movimiento que el monolito equivalente («more moving parts than the equivalent monolithic application»). El caso es el compromiso de una PPS ([marco de referencia, §3, C3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)) |
| **Arquitectura dirigida por eventos** (*event-driven*) | Unos componentes publican eventos (los productores, «event producers») y otros los escuchan (los consumidores, «event consumers»); el que publica no sabe quién lo escucha («doesn't know which consumers are listening», Microsoft, *Event-driven architecture style*) | No es el evento de la interfaz, como el clic de un botón en el panel, ni la llamada a un caso de uso: el alta del tramo es un pedido que espera su respuesta. Tampoco son los eventos de dominio, que avisan dentro de un mismo sistema que algo pasó en el negocio («se dio de alta un tramo») y pueden vivir dentro de un monolito: oír «eventos» no quiere decir este estilo (criterio de esta guía) | Varios subsistemas tienen que procesar los mismos eventos («Multiple subsystems must process the same events», Microsoft, *Event-driven architecture style*, «When to use») | Microsoft la desaconseja cuando el trabajo tiene «simple request-response workflows» que las llamadas sincrónicas resuelven, y cuando el equipo no tiene experiencia operando sistemas distribuidos asincrónicos. E1 y E2 son altas de pedido y respuesta |
| **DDD estratégico** | Divide el negocio en contextos delimitados: divisiones naturales del negocio, cada una con un borde explícito dentro del cual vive un modelo del dominio («A bounded context is a natural division within a business and provides an explicit boundary within which a domain model exists», Microsoft, *Microservices architecture style*) | No es lo que usa [T-N1.4.1](#t-n1-4-1): Entity, Value Object e invariante son piezas tácticas, que modelan dentro de un contexto; el estratégico decide dónde termina cada modelo. Para diseñar microservicios, Microsoft lista tres pasos: el análisis del dominio, el «tactical DDD» y la identificación de los límites de cada servicio; «estratégico» es el nombre que esta guía le da al primero, la página no lo usa. Tampoco es el monolito modular: el contexto delimitado es un borde del modelo y de sus palabras, no del código ni del despliegue, y puede terminar en un módulo, en un servicio o en ninguno de los dos (criterio de esta guía) | Criterio de esta guía: una misma palabra empieza a significar cosas distintas para dos áreas del organismo, y un solo modelo no conforma a las dos | El caso usa un solo diccionario de datos v1 para todo (`Caso-De-Estudio.md`; marco de referencia, §1, «Los datos del caso») |

Dos estilos se tocan entre sí, y conviene saberlo para no contarlos dos veces: los microservicios suelen comunicarse con eventos, y Microsoft nombra a los microservicios entre las combinaciones típicas de la arquitectura dirigida por eventos (*Event-driven architecture style*, «Other considerations»). Bogard, por su lado, cuenta que pasar a rebanadas verticales le da CQRS «out of the gate» (Bogard, 2018): los dos estilos se pueden combinar.

**Preguntas guía**

- ¿Qué señal tendría que aparecer en el caso para subir a uno de estos estilos? Para cada fila, la respuesta es una situación que se puede observar, no una fecha ni un deseo.
  - *Pista:* la columna «Señal que lo justificaría» de [la tabla de reconocimiento](#u-n1-8), y la escalera de [T-N1.7.1](#t-n1-7-1).
- ¿Qué capa o qué pieza de ese estilo sólo reenviaría hoy? Si la respuesta es «casi todas», el estilo es sobreingeniería en este caso (`ARQ` §9.3).
  - *Pista:* la columna «Por qué en el caso todavía no» de [la tabla](#u-n1-8), y la señal «Una capa sólo reenvía» de [T-N1.7.1, parte 4](#t-n1-7-1).
- ¿Cuándo no aplica esta tabla? Cuando hay que decidir. Reconocer un estilo no alcanza para adoptarlo: la decisión va en un ADR ([T-N1.7.2](#t-n1-7-2)), con la señal observada y la alternativa descartada.
  - *Pista:* la plantilla del ADR, en [T-N1.7.2, parte 7](#t-n1-7-2).

**Cómo se nota un estilo adoptado antes de tiempo**

| Malo | Bueno |
| --- | --- |
| «Usamos CQRS» porque hay clases que se llaman `…Command` y `…Query` (`ARQ` §4.8) | «Casos de uso con mensajes command y query» para describir lo que hace esta guía (`ARQ` §4.8) |
| Separar en dos bases de datos una aplicación simple para «hacer CQRS» (`ARQ` §4.8) | Un ADR que nombra la señal observada, el estilo elegido y la alternativa que se descartó ([T-N1.7.2](#t-n1-7-2)) |
| Partir el alta del tramo en servicios «porque escala mejor», sin decir qué parte necesita escalar distinto (ILUSTRATIVO) | Nombrar la parte que necesita escalar o desplegarse por su lado, y medirla antes de partir (criterio de esta guía) |

**Antipatrones.** Adoptar el estilo por el nombre y no por el problema; agregar un estilo y dejar la regla de negocio fuera del dominio (criterio de esta guía); elegir un estilo distribuido sin el equipo que lo opere (Microsoft, *Microservices architecture style*, «Skill set»).

**Puntos clave.**
- Cada estilo resuelve un problema; si el problema no está en el caso, sólo queda su costo.
- La señal se observa en el caso (una regla repetida, un contrato roto, una capa que sólo reenvía); no es una fecha ni una moda.
- Command y query sobre un mismo modelo no es CQRS; un panel que llama a una API no es microservicios; Entity y Value Object no son DDD estratégico.
- La decisión de subir va en un ADR, con su señal.

**Fuentes.**
- `ARQ`, guía de arquitectura .NET de Lab-Documentos (público), revisión `19fa5b9`: §4.8 (L1355-L1365), §9.2 (L2482) y §9.3 (L2486-L2498). https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md, consultada el 2026-12-09.
- `LD`, guía de microservicios de Lab-Documentos (público), revisión `19fa5b9`: §2.1 (L107-L124), §6.4 (L369-L383), §10.1 (L521-L531) y §10.4 (L557-L566). https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Microservicios-Guide.md, consultada el 2026-12-09. Es una guía de criterio: sus cifras de equipo y de dominios son recomendaciones, no medidas.
- Bogard, J. (2018, 19 de abril). *Vertical Slice Architecture*. https://www.jimmybogard.com/vertical-slice-architecture/, consultada el 2026-12-09.
- Microsoft. *Microservices architecture style*. Azure Architecture Center, actualizada el 2026-08-06. https://learn.microsoft.com/en-us/azure/architecture/guide/architecture-styles/microservices, consultada el 2026-12-09.
- Microsoft. *Event-driven architecture style*. Azure Architecture Center, actualizada el 2026-11-17. https://learn.microsoft.com/en-us/azure/architecture/guide/architecture-styles/event-driven, consultada el 2026-12-09.
- Fowler, M. (2011, 14 de julio). *CQRS*. https://martinfowler.com/bliki/CQRS.html, consultada el 2026-12-09 (también la cita `ARQ` §4.8).
