---
doc_id: guia-02-pruebas
doc_type: study-guide
title: "Guía 2 · Pruebas: unitarias, de integración y E2E"
version: 0.1.0
status: borrador
origin: ai-assisted
confidence: "alta en lo capturado en SALIDA.md (cada ejemplo construido o corrido, con su verde y su rojo provocado); media en lo rotulado como criterio de esta guía (entre otros, la regla de T-N5.8.2 sobre las pruebas generadas con IA) y en los datos de la sesión de usabilidad de EJ-N5.10, que son ILUSTRATIVOS; las salidas de EJ-N5.3 y de la suite Appium de EJ-N5.5 son registros del laboratorio (2026-09-12 y 2026-09-13), no corridas de esta guía, y correr EJ-N5.3 en 59399ba queda SIN VERIFICAR"
owner: "<responsable del repo de guías>"
last_review: 2026-12-09
audience: [desarrollador que recién empieza, con C# básico, y que ya construyó las capas de la guía 1 y tiene que demostrar que lo construido cumple]
prerequisites: ["Guía 1: T-N1.1.2, U-N1.2 a U-N1.5, T-N1.9.2, U-N2.1 a U-N2.5, U-N3.1, U-N3.4, U-N3.6, U-N4.1, U-N4.2 y U-N4.7; U-N1.6 para T-N5.7.3", "Complemento de Entorno: U-N6.1, U-N6.2 y U-N6.5; U-N6.6 para U-N5.8", "Guía 3: U-N7.3, dada hecha en el caso de estudio (las historias y sus criterios)"]
sdk_validado: "SDK 10.0.403 (global.json; mcr.microsoft.com/dotnet/sdk:10.0.403, sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e; EJ-N5.4, EJ-N5.7 a EJ-N5.14, 2026-12-09); PostgreSQL 18.7 con PostGIS 3.7.0 (postgis/postgis:18-3.7, sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269; EJ-N5.8, EJ-N5.9, EJ-N5.11, EJ-N5.12, EJ-N5.13); Testcontainers.PostgreSql 4.17.0 con testcontainers/ryuk:0.14.0 (sha256:7c1a8a9a47c780ed0f983770a662f80deb115d95cce3e2daa3d12115b8cd28f0; variante de EJ-N5.8); navegador: mcr.microsoft.com/playwright:v1.62.1-noble (sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e), Chromium 151.0.7922.34 (revisión 1234) y Node v24.18.1, con el servidor playwright@1.62.0 y el cliente Microsoft.Playwright 1.62.0 (EJ-N5.11); Docker Engine 29.10.1 y Docker Compose v5.8.1 (2026-12-09). La corrida de EJ-N5.12 en GitHub Actions: SIN VERIFICAR, se captura con la publicación; la parte de la matriz de EJ-N5.12: está en EJ-N8.9 (AC, guía 5), corrido el 2026-12-09"
traces: [U-N5.1, U-N5.2, U-N5.3, U-N5.4, U-N5.5, U-N5.6, U-N5.7, U-N5.8,
         T-N5.1.1, T-N5.1.2, T-N5.1.3, T-N5.1.4,
         T-N5.2.1, T-N5.2.2, T-N5.2.3,
         T-N5.3.1,
         T-N5.4.1, T-N5.4.2, T-N5.4.3,
         T-N5.5.1, T-N5.5.4, T-N5.5.2, T-N5.5.3,
         T-N5.6.1, T-N5.6.2, T-N5.6.3, T-N5.6.4,
         T-N5.7.1, T-N5.7.2, T-N5.7.3,
         T-N5.8.1, T-N5.8.2,
         EJ-N5.1, EJ-N5.2, EJ-N5.3, EJ-N5.4, EJ-N5.5, EJ-N5.6, EJ-N5.7,
         EJ-N5.8, EJ-N5.9, EJ-N5.10, EJ-N5.11, EJ-N5.12, EJ-N5.13, EJ-N5.14]
related: [Guias/01-Arquitectura-NET-Clean/, Guias/03-Desarrollo-Tradicional/, Guias/05-Desarrollo-Con-SDD/, Guias/06-Capa-IA/, Guias/07-Aplicaciones-Moviles-UICascaron/, Guias/Complemento-Entorno-Contenedores-Git-CI/, Guias/Complemento-Mapas-Y-GIS/, Ejemplos/02-Pruebas/, Integracion/ID-1-Compromiso-Desde-Cero/, "Lab-E2E.WebBlazor en 59399ba y 1f02f40 (EJ-N5.1 a EJ-N5.5, EJ-N5.14)", "Lab-Documentos en 82b2fe1 (EJ-N5.6)"]
guia: 2
nucleos: [N5]
escenarios: [E1, E2, E3, E4, E7]
---

# Guía 2 · Pruebas: unitarias, de integración y E2E

<a id="indice"></a>
## Índice

- [U-N5.1 Qué es una prueba y sus tipos](#u-n5-1)
  - [T-N5.1.1 La pregunta de la prueba](#t-n5-1-1)
  - [T-N5.1.2 Los tres niveles](#t-n5-1-2)
  - [T-N5.1.3 Pirámide y trofeo](#t-n5-1-3)
  - [T-N5.1.4 La prueba depende de la capa](#t-n5-1-4)
- [U-N5.2 Unitarias y dobles](#u-n5-2)
  - [T-N5.2.1 Unitaria pura](#t-n5-2-1)
  - [T-N5.2.2 Stub, fake y mock](#t-n5-2-2)
  - [T-N5.2.3 Unitarias de autorización](#t-n5-2-3)
- [U-N5.3 Integración en proceso de la API](#u-n5-3)
  - [T-N5.3.1 `WebApplicationFactory`](#t-n5-3-1)
- [U-N5.4 Integración contra PostGIS real](#u-n5-4)
  - [T-N5.4.1 Por qué base real](#t-n5-4-1)
  - [T-N5.4.2 Casos del Plan por alcance](#t-n5-4-2)
  - [T-N5.4.3 Aislar la base](#t-n5-4-3)
- [U-N5.5 E2E y componentes](#u-n5-5)
  - [T-N5.5.1 E2E con Playwright](#t-n5-5-1)
  - [T-N5.5.4 Escribir y estabilizar un caso E2E en Blazor Server](#t-n5-5-4)
  - [T-N5.5.2 Componentes con bUnit](#t-n5-5-2)
  - [T-N5.5.3 Móvil (C2)](#t-n5-5-3)
- [U-N5.6 Del criterio al caso; terminado](#u-n5-6)
  - [T-N5.6.1 Criterio y caso](#t-n5-6-1)
  - [T-N5.6.2 Del requerimiento al caso](#t-n5-6-2)
  - [T-N5.6.3 Definición de terminado](#t-n5-6-3)
  - [T-N5.6.4 Aceptación del compromiso](#t-n5-6-4)
- [U-N5.7 Plan, usabilidad y defectos](#u-n5-7)
  - [T-N5.7.1 Plan de pruebas](#t-n5-7-1)
  - [T-N5.7.2 Usabilidad breve](#t-n5-7-2)
  - [T-N5.7.3 Requisitos no funcionales](#t-n5-7-3)
- [U-N5.8 Prueba en CI y como verificación de la spec](#u-n5-8)
  - [T-N5.8.1 Suites en el pipeline](#t-n5-8-1)
  - [T-N5.8.2 Pruebas generadas con IA](#t-n5-8-2)

<a id="lamina"></a>
## La lámina de la guía

![LG-02](LG-02-pantalla.png)

Es una sola hoja, de arriba abajo, que reúne **todos los capítulos y todos los temas** de la guía 2 con el lenguaje del mapa-simple. Arriba están el arco de la guía y la pregunta que la abre. Debajo, la guía baja en **ocho pasos**, uno por unidad (U-N5.1 a U-N5.8). Cada paso tiene tres columnas:

Archivos: [LG-02-pantalla.png](LG-02-pantalla.png) (pantalla), [LG-02.png](LG-02.png) (impresión), [LG-02.svg](LG-02.svg) y su definición, [LG-02.def.json](LG-02.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

<a id="u-n5-1"></a>
## U-N5.1 Qué es una prueba y sus tipos

Marca PPS: esencial

**De qué va.** El alta de un tramo tiene reglas, y cada una vive en un lugar distinto: el formato del código lo controla el dominio; el código repetido, el caso de uso; la superficie que no está en el catálogo, el contrato de la API, y la clave única, la base (la columna «Dónde se valida» del diccionario del tramo, [Caso de estudio, §4.3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-tramo)). Este capítulo responde cómo se sabe, después de cada cambio y sin abrir el panel, que esas promesas se siguen cumpliendo, y cuánto del sistema hay que levantar para saberlo. El Plan de Trabajo de la PPS (la práctica profesional supervisada para la que se escriben estas guías) lo pide así: «Unitarias de las reglas y de integración contra PostgreSQL con PostGIS real, con la cuenta de cada vía, porque parte de las reglas viven en la base». Aquí no se escribe ninguna prueba nueva: se aprende a decidir cuál corresponde. Cómo se escribe cada clase de prueba es de los capítulos que siguen, de [U-N5.2](#u-n5-2) a [U-N5.5](#u-n5-5).

**Para quién.** El practicante de cualquiera de los tres perfiles del Plan (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) que ya armó las capas de la guía 1 y ahora tiene que demostrar que lo construido cumple. Al perfil B el Plan lo nombra «referente de pruebas» en la tarea 8. Sirve en dos escenarios del marco: E1, el alta del tramo con su superficie, y E2, el alta de un bacheo sobre ese tramo ([Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). Vale igual con los dos métodos del contexto C1, el tradicional y SDD ([Marco de referencia, §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Palabras del marco que se usan aquí.** Los otros contextos son C2, el cliente (web, o la app de campo que captura sin conexión, hecha con .NET MAUI, el marco de Microsoft para apps de teléfono); C3, el alcance; C4, la superficie del tramo, y C5, el estado de carga del dato. En C3, *el compromiso* son los incrementos I2 a I5, lo que la práctica se compromete a entregar, y *los Bloques 1 y 2* son I6 e I7: la edición desde QGIS y el tramo incompleto ([Marco de referencia, §3 y §5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). «La cuenta de cada vía», en la cita del Plan, es la cuenta de la base con que escribe cada entrada: la API, con la cuenta de la aplicación, y QGIS, con la del técnico.

**Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; esta guía la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para esta guía, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan.

**Qué deja.** Reescribir una afirmación del caso como la pregunta de una prueba y elegir su nivel, con el sistema más chico que pueda responderla. Se comprueba con el ejercicio de cierre de [T-N5.1.4](#t-n5-1-4): clasificar cinco afirmaciones del caso por nivel y por capa, y decir qué ve cada nivel que el otro no. Es la base del punto 2 de la [definición de terminado](#t-n5-6-3) del Plan, «regla en la capa de aplicación con pruebas unitarias», que se ejercita en [U-N5.2](#u-n5-2).

**Qué hay que saber antes.**
- [U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2) (guía 1, «Regla de dependencia y Clean»): las capas y hacia dónde apuntan sus referencias.
- Sólo para [T-N5.1.1](#t-n5-1-1): [U-N1.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) (guía 1, «Domain: lo que es verdad del tramo»), qué es una regla del dominio.
- Sólo para [T-N5.1.4](#t-n5-1-4): [U-N1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3) (guía 1, «Inversión e inyección»), [U-N1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (guía 1, «Application: caso de uso y prueba», donde se presenta EJ-N1.13) y [T-N1.9.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2) (guía 1, «Las cuatro problemáticas», donde se mide EJ-N1.17).
- Las historias del alta del tramo (HC-2) y del bacheo (HC-5) se dan hechas en el [Caso de estudio, §3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias); se aprende a escribirlas en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Temas.** [T-N5.1.1 La pregunta de la prueba](#t-n5-1-1) · [T-N5.1.2 Los tres niveles](#t-n5-1-2) · [T-N5.1.3 Pirámide y trofeo](#t-n5-1-3) · [T-N5.1.4 La prueba depende de la capa](#t-n5-1-4)

<a id="t-n5-1-1"></a>
### T-N5.1.1 La pregunta de la prueba

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.13 (AC, guía 1: ver [T-N1.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-1)) · EJ-N5.1 (E; se presenta en [T-N5.2.1](#t-n5-2-1)) · EJ-N5.7 (AC, con `SALIDA.md`; se presenta en [T-N5.2.1](#t-n5-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A convertir una promesa del caso en la pregunta de una prueba automatizada: una sola pregunta, que una máquina contesta con sí o no cada vez que alguien cambia el código.

**Qué se necesita.** Haber leído las historias del alta del tramo (HC-2) en el caso de estudio, y saber qué es una regla del dominio ([U-N1.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4)).

Cada cambio en el código puede romper algo que ya andaba. Microsoft llama a esas fallas *regression defects*, «errors that are introduced when a change is made to the application», y recuerda que comprobarlas a mano, abriendo la aplicación, es un proceso que «must be repeated for every change that you make in the system» (Microsoft Learn, *Best practices for writing unit tests*). Una prueba automatizada hace esa comprobación sin una persona mirando. Pero sólo sirve si, cuando se pone en rojo, dice qué promesa se rompió, y para eso tiene que responder una sola pregunta. La pregunta escrita es el artefacto de esta sección, y es lo que necesita la siguiente para decidir cuánto del sistema hay que levantar ([T-N5.1.2](#t-n5-1-2)).

#### 2. Definición

Cuatro términos de apoyo. Una **prueba** es un método marcado con `[Test]` (en NUnit, el marco de pruebas que usan los ejemplos de la guía); «caso de prueba» queda para el caso con id `TC-`, que se presenta en [T-N5.6.1](#t-n5-6-1). Una **aserción** es la línea que compara lo que pasó con lo esperado (`Assert.That(…)`). Una prueba está **en verde** cuando todas sus aserciones se cumplen y **en rojo** cuando alguna falla; la **suite** es el conjunto de pruebas que se corre junto.

**¿Cómo sé, sin abrir la pantalla, que lo prometido sigue siendo cierto después de cada cambio?**

**Respuesta: con una prueba automatizada, un programa que ejercita otro programa y decide solo si el resultado es el esperado.**

Resuelve no tener que repetir a mano, después de cada cambio, lo que ya se comprobó una vez. Microsoft lo pide como una propiedad de toda buena prueba unitaria, *self-checking*: «The test should automatically detect if it passed or failed without any human interaction» (*Best practices for writing unit tests*). **Qué no es:** una demostración. Si para saber si salió bien hace falta alguien mirando la pantalla o leyendo lo que el programa imprimió, no es una prueba automatizada: «Lo que necesita a una persona mirando no es una prueba automatizada; es una demostración» (`PAN` §1, L54-L57; `PAN` es el *Panorama de pruebas automatizadas* de Lab-Documentos, una guía pública que se cita en todo el capítulo). Tampoco es la sesión de usabilidad de [U-N5.7](#u-n5-7), que sí necesita una persona, porque su pregunta es otra: si alguien puede usar la pantalla sin ayuda.

**¿Qué tiene que decir una prueba cuando se pone en rojo, para que nadie tenga que investigar qué se rompió?**

**Respuesta: una sola cosa, la promesa que dejó de cumplirse; por eso cada prueba responde una sola pregunta.**

Es el primer criterio de diseño de `PAN`: la pregunta que responde una prueba es «una sola» (`PAN` §7.1, L728). La pregunta se escribe de modo que se conteste con sí o no, y el nombre de la prueba la repite. `PAN` da tres formas de preguntar, que acá se pasan al tramo:

| | Pregunta | Qué pasa |
| --- | --- | --- |
| ✅ | «¿El alta con un código que ya existe se rechaza y no guarda nada?» | Una promesa; si falla, se sabe cuál |
| ⚠️ | «¿Funciona el alta?» | «cierto, pero abarca» varias cosas a la vez: hay que partirla (`PAN` §7.1, L734) |
| ❌ | «¿Está bien la aplicación?» | «no es una pregunta que una prueba pueda responder» (`PAN` §7.1, L735) |

**Qué no es:** la cantidad de aserciones. Una pregunta puede pedir varias: la del código repetido mira el error, que no se guardó el segundo tramo y que no se confirmó nada, y las tres juntas son una sola promesa, «se rechaza y no guarda nada». Lo que no tiene que haber es más de una acción bajo prueba; Microsoft lo dice de las unitarias: «try to include only one Act task per test» (*Act* es la acción, el paso que ejecuta lo que se prueba) (*Best practices for writing unit tests*, «Avoid multiple Act tasks»). Tampoco es el criterio de la historia: un criterio «dado, cuando, entonces» de HC-2 puede dar más de una pregunta, y una pregunta puede necesitar más de un caso (el destino igual al origen y el destino menor, en el mismo criterio).

```mermaid
flowchart LR
  C["Criterio de HC-2<br/>dado, cuando, entonces"] --> P["Una pregunta<br/>que se contesta sí o no"]
  P --> T["Una prueba<br/>con ese nombre"]
  T -->|verde| V["La promesa se cumple"]
  T -->|rojo| R["Se sabe cuál se rompió"]
  P -.->|siguiente pregunta| N["¿Cuánto de lo real tiene que participar?<br/>T-N5.1.2"]
```

Una prueba que responde bien su pregunta todavía tiene que demostrar que puede ponerse en rojo: «Una prueba que nunca se vio en rojo no demostró nada» (`PAN` §7.6, L924). Cómo se la hace fallar a propósito se enseña en [U-N5.2](#u-n5-2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Cada criterio del alta del tramo (HC-2) se vuelve una o más preguntas: el formato del código, la ruta que no existe, el código repetido, las progresivas, la superficie fuera del catálogo | C4: la superficie es un dato del alta, y su pregunta es una más («¿una superficie que no está en el catálogo se rechaza sin guardar nada?») |
| E2 | Los criterios del bacheo (HC-5) dan las suyas: la progresiva fuera del tramo, el área de cero o negativa, el tramo que no existe | C5: un tramo incompleto (sin código) es un dato válido que sólo llega desde QGIS; su pregunta es de EJ-N5.7 |
| E3 | La pregunta con la cuenta del técnico de QGIS se escribe con la base real, en [U-N5.4](#u-n5-4) | C3: es de los Bloques 1 y 2, no del compromiso |
| E4 | La pregunta no cambia en otra computadora; cambia dónde corre: HC-9 pide que, con el sistema recién levantado, «cada escritura» se pruebe contra la base real ([Caso de estudio, HC-9](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)) | — |
| E5 | Fuera del compromiso: las preguntas de la app de campo las escribe la guía 7, en [U-N13.7](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7) | C2: cliente MAUI sin conexión |
| E6 | No aplica: la revisión en oficina no tiene una historia en el caso | — |
| E7 | El criterio «dado, cuando, entonces» se escribe en E7 (guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3)); este tema lo consume | — |

En C1 hay una diferencia de origen, no de forma. Con el método tradicional, la pregunta sale del criterio de la historia; con SDD, del criterio de la especificación, que la guía 5 traza a pruebas en su matriz ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)). En los dos casos, el criterio se reescribe como pregunta antes de escribir la prueba.

#### 4. Ejemplos concretos

**EJ-N1.13 (AC, guía 1).** Demuestra que, con una pregunta por prueba, el rojo nombra la regla rota y deja en verde a las demás. Precondiciones: el repositorio de guías clonado y Docker; adentro del contenedor, el SDK de .NET 10.0.403 que fija `global.json`, con NUnit 4.3.2, Microsoft.NET.Test.Sdk 17.14.0 y NUnit3TestAdapter 5.0.0, las versiones de `Directory.Packages.props`. Resultado esperado: con el handler del alta sin la regla del código repetido, una sola prueba en rojo, la que lleva esa pregunta en su nombre. Dónde: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/SALIDA.md`, paso 3, corrida del 2026-12-09 con `mcr.microsoft.com/dotnet/sdk:10.0.403`. Los datos (el código `RN99990040`, la ruta `RN9999` y sus progresivas) son los del conjunto de ejemplo del caso: ILUSTRATIVO.

La prueba que se va a poner en rojo es ésta (`tests/EJ-N1.13.Tramos.Application.Tests/AltaDeTramoHandlerTests.cs`). El nombre es la pregunta; la primera alta prepara el dato, la segunda es la acción bajo prueba, y las tres aserciones del final comprueban la misma promesa:

```csharp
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
```

Para reproducirlo, desde la raíz del repositorio de guías se abre el contenedor del SDK, y las órdenes siguientes se escriben adentro:

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# se guarda el handler, se le borran las cuatro líneas de la regla y se corren las pruebas de Application
cp src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs /tmp/AltaDeTramoHandler.cs
sed -i '/Regla del alta: dos tramos no comparten código/,+3d' src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
dotnet test tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj

# se repone el handler y se corre la solución entera (paso 4)
cp /tmp/AltaDeTramoHandler.cs src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
dotnet test EJ-N1.13-Alta-De-Tramo.slnx
```

El tramo de la salida que importa (paso 3; la traza completa, en `SALIDA.md`):

```text
  Failed El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada [73 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null
...
Failed!  - Failed:     1, Passed:     7, Skipped:     0, Total:     8, Duration: 94 ms - Tramos.Application.Tests.dll (net10.0)
```

Se lee así. La línea `Failed` trae el nombre de la prueba, y el nombre es la pregunta: no hace falta abrir el código para saber qué promesa se rompió. `Expected` y `But was` dicen la diferencia: se esperaba que la segunda alta lanzara `DomainException` y no lanzó nada (`null`). Las otras siete siguen en verde, porque cada una pregunta por otra regla. De las ocho, siete son las pruebas del alta y la octava comprueba las referencias del proyecto ([T-N5.1.3](#t-n5-1-3) las cuenta).

Con el handler repuesto, el paso 4 compila la solución entera y vuelve todo a verde, 32 pruebas en cuatro proyectos (de `SALIDA.md`, paso 4, sólo las líneas del resultado):

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 5 ms - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 23 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 19 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 294 ms - Tramos.WebAPI.Tests.dll (net10.0)
```

**EJ-N5.1 (E).** Las reglas de una localidad en el laboratorio público Lab-E2E.WebBlazor, `tests/MovilidadUrbana.UnitTests/LocalidadRulesTests.cs`, revisión `59399ba`. Se anuncia aquí por sus preguntas, sin el código: cada `[TestCase]` es una pregunta de sí o no, como «¿`NombreValido("Ab")` da falso?» o «¿`CodigoPostalValido("34O0")` da falso?» (con una letra O donde va un cero). Sus casos se comentan en [T-N5.2.1](#t-n5-2-1).

**EJ-N5.7 (AC, con `SALIDA.md`).** La prueba unitaria de la regla del tramo incompleto: un tramo sin código «está **incompleto**» y «sólo puede llegar desde QGIS» ([Caso de estudio, §4.3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-tramo)). Se presenta, y se la ve en rojo, en [T-N5.2.1](#t-n5-2-1).

#### 5. Preguntas guía

- Tomá el criterio de HC-2 «Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza». ¿Qué pregunta de prueba escribís, y cuántos casos necesita para que la respuesta no dependa de un solo valor?
  *Pista:* parte 2, el segundo bloque («Tampoco es el criterio de la historia»), y la columna «Válido / inválido» del diccionario del tramo.
- Un compañero escribió una prueba llamada `AltaFunciona` que da de alta un tramo, pide la lista, cambia la superficie y mira el panel. Se pone en rojo. ¿Qué sabés y qué no sabés? ¿En qué preguntas la partís?
  *Pista:* parte 2, la tabla de ✅, ⚠️ y ❌, y la parte 6.
- En el paso 3 de EJ-N1.13, ¿qué te diría la salida si en lugar de `Failed: 1, Passed: 7` hubiera dicho `Failed: 8`?
  *Pista:* parte 4, el párrafo «Se lee así»; pensá qué tienen en común ocho pruebas que fallan juntas.
- ¿Qué diferencia hay entre una prueba que imprime el tramo guardado y una que compara el tramo guardado con lo esperado?
  *Pista:* parte 2, el primer bloque, y su «Qué no es».
- ¿Cuándo no aplica? Cuando la pregunta sólo la puede contestar una persona: si se entiende la pantalla, si alguien puede cargar un tramo sin ayuda (la usabilidad, [U-N5.7](#u-n5-7)). Y, como criterio de esta guía, cuando lo que se comprueba es un guion de una sola vez que se borra después: automatizarlo cuesta más que mirarlo.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `Test1`, `AltaFunciona` | `El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada`: el nombre es la pregunta |
| Una prueba que imprime el resultado para que alguien lo lea | Una aserción que compara con lo esperado y decide sola |
| «¿Funciona el alta?», con el alta, la consulta y la modificación en el mismo método | Una prueba por promesa; el criterio de HC-2 partido en sus preguntas |
| Una pregunta que no se contesta con sí o no («¿anda bien el código?») | «¿Una progresiva de destino igual a la de origen se rechaza?» |

**Antipatrones.** La prueba que hay que mirar: corre sola, pero alguien tiene que leer lo que imprime para saber si salió bien. La prueba-historia, que recorre un criterio entero con varias acciones y, cuando falla, obliga a depurar para saber cuál. Las pruebas que dependen unas de otras: una prueba no tiene que necesitar el resultado ni los restos de otra (`PAN` §1, «Aislamiento»); cómo se aísla la base es de [U-N5.4](#u-n5-4).

**Puntos clave.**
- Una prueba automatizada decide sola si pasó; si hace falta una persona mirando, es una demostración.
- Cada prueba responde una sola pregunta, que se contesta con sí o no, y su nombre la repite.
- Una pregunta puede llevar varias aserciones si todas comprueban la misma promesa; lo que no lleva es más de una acción bajo prueba.
- El rojo tiene que decir qué se rompió sin abrir el código.

#### 7. Anexo

El artefacto de esta sección es la pregunta escrita. Se anota en una tabla de tres columnas, que después alimenta el campo «título» de `Plantilla-Caso-De-Prueba.md`; esa plantilla se comenta entera en [T-N5.6.1](#t-n5-6-1).

| Campo | Pregunta que lo completa |
| --- | --- |
| Criterio | ¿Qué criterio de la historia (o de la especificación, con SDD) estoy cubriendo, con su id? |
| Pregunta | ¿Qué promesa, una sola, se contesta con sí o no? |
| Nombre de la prueba | ¿El nombre dice la pregunta, de modo que la línea `Failed` alcance para saber qué se rompió? |

Ejemplo, con el criterio del código repetido de HC-2: criterio «Dado que `RN99990040` ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza […]»; pregunta «¿El alta con un código que ya existe se rechaza y no guarda nada?»; nombre `El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada`.

**Lista de verificación.**
- [ ] Cada criterio de la historia tiene al menos una pregunta.
- [ ] Cada pregunta se contesta con sí o no, sin que una persona mire.
- [ ] Cada prueba tiene una sola acción bajo prueba, y su nombre dice la pregunta.
- [ ] Si la prueba se pone en rojo, la línea `Failed` alcanza para saber qué promesa se rompió.

**Fuentes.** Microsoft Learn, [*Best practices for writing unit tests*](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices), apartados «Benefits of unit testing», «Characteristics of good unit tests» y «Avoid multiple Act tasks», consultado el 2026-12-09. [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público, consultado el 2026-12-09), revisión `82b2fe1`: [`Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/Panorama-De-Pruebas-Automatizadas.md`](https://github.com/hdcm-dev/Lab-Documentos/blob/82b2fe1/Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/Panorama-De-Pruebas-Automatizadas.md) (`PAN`), §1 (L54-L57), §7.1 (L728-L735) y §7.6 (L924). [Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor) (repositorio público), revisión `59399ba`: `tests/MovilidadUrbana.UnitTests/LocalidadRulesTests.cs`. Repositorio de guías: `01-Marco-De-Referencia/Caso-De-Estudio.md` (§3.2 y §4.3); `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/SALIDA.md`, pasos 3 y 4, corrida del 2026-12-09, SDK 10.0.403.

<a id="t-n5-1-2"></a>
### T-N5.1.2 Los tres niveles

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.13 (ver [T-N5.1.1](#t-n5-1-1)) · EJ-N5.1 (ver [T-N5.1.1](#t-n5-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir cuánto del sistema tiene que participar para responder la pregunta de una prueba: sólo el código de una regla, varias piezas juntas, o la aplicación entera usada desde afuera.

**Qué se necesita.** Una pregunta escrita como en [T-N5.1.1](#t-n5-1-1).

Con la pregunta escrita queda decidir qué se pone en marcha para contestarla. La industria usa tres niveles, unitaria, integración y de punta a punta (E2E, de *end to end*), y cada uno es una respuesta distinta a la misma pregunta: cuánto de lo real participa. Ninguno es «mejor» que otro: cada nivel ve algo que los otros no ven, y deja de ver algo. Esta sección los define con las palabras de Microsoft y de `PAN`, y los ubica en las pruebas que ya existen en la guía 1. Lo que deja, el nivel elegido para cada pregunta, es lo que [T-N5.1.4](#t-n5-1-4) convierte en una regla por capa.

#### 2. Definición

Dos términos de apoyo. El **sistema bajo prueba** (en inglés *system under test*, SUT) es «Lo que la prueba ejercita, delimitado»: un método, una clase con sus colaboradores, un proceso entero (`PAN` §1, L59). La **infraestructura** es lo que está fuera del código propio y se toca por un protocolo; Microsoft la enumera: «interacting with databases, file systems, and network resources» (Microsoft Learn, *Testing in .NET*).

**¿Cuánto de lo real tiene que participar para responderla?**

**Respuesta: lo que fija el nivel de la prueba, y hay tres: unitaria, integración y de punta a punta (E2E), «las tres respuestas posibles a "¿cuánto de lo real participa?"» (`PAN` §3.1, L466).**

Resuelve elegir qué levantar antes de escribir la prueba. Microsoft define los dos primeros. La unitaria «is a test that exercises individual software components or methods», y «They don't test infrastructure concerns». La de integración «exercises two or more software components' ability to function together», y «Often, integration tests do include infrastructure concerns» (*Testing in .NET*). La E2E es la integración llevada al borde: todo real, incluida la interfaz (`PAN` §1, «Nivel de prueba»). **Qué no es:** una escalera de calidad, donde la E2E valdría más que la unitaria. «La tabla no es una escalera de calidad. Cada fila ve algo que las otras no ven, y cada fila deja de ver algo» (`PAN` §3.1, L474):

| Nivel | Qué se levanta | Qué ve que los otros no | Qué deja de ver |
| --- | --- | --- | --- |
| Unitaria | Un método o una clase; nada de infraestructura | Cuál regla, exactamente, falló | Si las piezas encajan; si la base acepta lo que el dominio aceptó |
| Integración | Dos o más piezas juntas; a veces la base o la API dentro del proceso | Un mapeo, una configuración, una restricción de la base | Qué regla produjo el error, si hay varias detrás |
| E2E | La aplicación entera, usada desde afuera como la usa una persona | Que la promesa hecha a la persona se cumple en la pantalla | Cuál de las reglas de abajo la rompió |

La tabla toma las columnas de `PAN` §3.1 y las aplica al tramo. Las dos últimas columnas son la razón de tener más de un nivel: una unitaria de la regla del formato no sabe si el formulario muestra el error, y una E2E que ve el error no sabe qué regla lo produjo (`PAN` §3.1, L475-L476, con las reglas de su laboratorio).

**¿Qué separa a dos pruebas que usan las dos la base real, si sólo una es de punta a punta?**

**Respuesta: desde dónde se entra: la integración entra por el código; la E2E entra por donde entra la persona (`PAN` §3.3, L514).**

Resuelve no confundir los dos niveles de arriba. Una prueba que levanta la API dentro de su propio proceso y le habla por memoria, sin red, ejercita controladores, servicios y base, y sigue siendo de integración: nadie la usa como la usaría un cliente por la red. Una E2E arranca la aplicación como proceso aparte y entra con un navegador por su dirección, el mismo camino que en producción (`PAN` §3.3). **Qué no es:** «usar la base real». `PAN` marca como error llamar E2E a una prueba en proceso porque usa la base: «la base es real, el camino de entrada no» (`PAN` §3.3, L529). En la guía, la integración en proceso es [U-N5.3](#u-n5-3); la integración contra la base, [U-N5.4](#u-n5-4); la E2E, [U-N5.5](#u-n5-5).

```mermaid
flowchart LR
  E["Prueba E2E"] -->|"entra por donde entra la persona"| N["Navegador y panel"]
  N --> A["API"]
  I["Prueba de integración"] -->|"entra por el código, sin red"| A
  A --> S["Caso de uso"]
  S --> R["Regla del dominio"]
  S --> B[("Base")]
  U["Prueba unitaria"] -->|"sin infraestructura"| R
```

Cuanto más a la izquierda entra la prueba, más piezas reales participan; la unitaria entra directo a la regla.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El formato del código y las progresivas se responden en unitaria; el 201 o el 400 de la API, en integración en proceso; la clave única del código, en integración contra la base; que el panel muestre el error, en E2E | C4: la superficie fuera del catálogo tiene tres respuestas, en tres niveles: el contrato de la API, el dominio y la base (diccionario, «Dónde se valida») |
| E2 | La progresiva del bacheo dentro del tramo y el área positiva son reglas del dominio: unitaria. Que el tramo exista lo garantiza la base (clave foránea): integración | C5: un tramo incompleto es un dato que el dominio admite; su pregunta es unitaria (EJ-N5.7) |
| E3 | Con la cuenta del técnico se escribe en la base desde QGIS, sin pasar por la API: sólo la integración contra la base lo ve ([U-N5.4](#u-n5-4)) | C3: Bloques 1 y 2 |
| E4 | En otra computadora corren los tres niveles; la integración contra la base es la que necesita los contenedores levantados (HC-9) | — |
| E5 | Fuera del compromiso: en la app de campo el nivel E2E cambia de herramienta, porque no hay navegador ([T-N5.5.3](#t-n5-5-3)) | C2: cliente MAUI |
| E6, E7 | No aplica: E6 no tiene historia en el caso, y E7 produce el criterio, no la prueba | — |

En C1 no hay diferencia: con B o con C, los niveles y lo que cada uno levanta son los mismos.

#### 4. Ejemplos concretos

**EJ-N1.13 (ver [T-N5.1.1](#t-n5-1-1)).** Lo que se usa aquí son sus cuatro proyectos de prueba, que separan las pruebas por capa y, con eso, por nivel. Resultado: los pasos 1 y 2 de su `SALIDA.md`, el build y `dotnet test` sobre la solución entera, con las mismas versiones y el mismo contenedor de [T-N5.1.1](#t-n5-1-1) (el build compila los cuatro proyectos de prueba; sin él, `--no-build` no encuentra los que no se compilaron antes):

```bash
dotnet build EJ-N1.13-Alta-De-Tramo.slnx
dotnet test EJ-N1.13-Alta-De-Tramo.slnx --no-build
```

```text
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 60 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 14 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 328 ms - Tramos.WebAPI.Tests.dll (net10.0)
```

Leídas por nivel:
- **`Tramos.Domain.Tests`, unitarias puras.** Llaman a `Tramo.Crear` y a `CodigoDeTramo.Crear` con una entrada y miran la salida. No hay base, ni red, ni otro objeto en lugar de nada.
- **`Tramos.Application.Tests`, unitarias con dobles.** El handler del alta necesita tres colaboradores (el repositorio, la consulta de rutas y la unidad de trabajo), y la prueba le da versiones en memoria escritas para la prueba, como `FakeConsultaDeRutas`. Siguen siendo unitarias, porque no tocan infraestructura. Qué es un doble y de qué clase es cada uno se enseña en [T-N5.2.2](#t-n5-2-2).
- **`Tramos.WebAPI.Tests`, una de integración en proceso.** `Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI` levanta la API dentro de la prueba con `WebApplicationFactory` y le pide `/capas` sin red. La otra prueba del proyecto lee las referencias de un ensamblado; las pruebas de referencias, una en cada proyecto, se cuentan aparte en [T-N5.1.3](#t-n5-1-3).

Las duraciones (14 ms el dominio, 328 ms el proyecto que levanta la API) son de una sola corrida y no se generalizan; lo que muestran es la dirección: levantar más cuesta más.

**EJ-N5.1 (ver [T-N5.1.1](#t-n5-1-1)).** Sus casos son unitarias puras: `LocalidadRules.NombreValido("Ab")` no necesita ni base ni pantalla. Sus casos se comentan en [T-N5.2.1](#t-n5-2-1).

**Dos afirmaciones del caso, clasificadas** (el ejercicio de cierre, en [T-N5.1.4](#t-n5-1-4), pide cinco más):

| Afirmación (fuente) | Pregunta de la prueba | Nivel | Qué ve que el otro no |
| --- | --- | --- | --- |
| «Dado un código que no respeta el formato, como `RX12` […] el sistema lo rechaza […]» (HC-2) | ¿`CodigoDeTramo.Crear("RX12")` se rechaza? | Unitaria | Que la regla del formato, y sólo ella, decide |
| El código «No se repite» y lo controla también la base, con una clave única (diccionario del tramo, §4.3) | ¿La base rechaza un segundo tramo con el mismo código, aunque se saltee el caso de uso? | Integración contra la base | Que la segunda defensa existe en el motor real; la unitaria del handler no lo puede ver |

#### 5. Preguntas guía

- ¿Qué ve esta prueba que otra más barata no ve? Respondelo para la prueba en proceso de `Tramos.WebAPI.Tests` frente a las de `Tramos.Domain.Tests`.
  *Pista:* parte 2, la tabla de los tres niveles, columnas «Qué ve» y «Qué deja de ver», y la lista de la parte 4.
- Un compañero dice: «Mi prueba usa la base real y la API completa, así que es E2E». ¿Qué le preguntás para saber si tiene razón?
  *Pista:* parte 2, el segundo bloque y su «Qué no es».
- La superficie que no está en el catálogo se rechaza en tres lugares (diccionario del tramo, «Dónde se valida»). ¿Qué nivel de prueba responde por cada uno?
  *Pista:* parte 3, la fila E1, y la tabla de los tres niveles.
- ¿Por qué las pruebas del handler siguen siendo unitarias si el handler usa un repositorio?
  *Pista:* parte 4, la segunda viñeta, y la definición de infraestructura al comienzo de la parte 2.
- ¿Cuándo no aplica? Cuando la pregunta no depende de cuánto participa: una prueba que lee las referencias de un ensamblado no ejercita ni reglas ni infraestructura, y su nivel no aporta nada a la decisión (es una prueba de arquitectura, de [T-N5.7.3](#t-n5-7-3)).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La E2E es la prueba de verdad; las unitarias son de práctica» | Cada nivel ve algo que los otros no; se elige por la pregunta |
| Llamar E2E a una prueba con `WebApplicationFactory` porque usa la base | Integración en proceso: se entra por el código, no por donde entra la persona |
| «Es unitaria porque prueba una sola clase», con la base levantada detrás | Si toca infraestructura, es de integración, aunque el método sea uno |
| Elegir el nivel por la herramienta que ya se sabe usar | Elegir el nivel por lo que la pregunta necesita ver |

**Antipatrones.** Subir todas las preguntas a la E2E «para estar seguros», y quedarse sin saber qué regla falló. Llamar «unitaria» a cualquier prueba escrita con NUnit: el marco es el mismo en los tres niveles. Discutir el nombre del nivel en lugar de lo que la prueba levanta.

**Puntos clave.**
- Hay tres niveles: unitaria, integración y E2E; son tres respuestas a cuánto de lo real participa.
- La unitaria no toca infraestructura; la de integración junta piezas y suele tocarla; la E2E entra por donde entra la persona.
- No es una escalera: cada nivel ve algo y deja de ver algo.
- Lo que separa integración de E2E es el camino de entrada, no la base.

#### 7. Anexo

El artefacto es el nivel elegido para cada pregunta. Completa el campo «nivel» de `Plantilla-Caso-De-Prueba.md`, que se comenta entera en [T-N5.6.1](#t-n5-6-1). Su pregunta, y las tres que ayudan a contestarla:

| Campo | Pregunta que lo completa |
| --- | --- |
| Nivel | ¿Cuánto de lo real tiene que participar para responder la pregunta? |
| — infraestructura | ¿La pregunta necesita la base, un archivo o la red? Si no, unitaria |
| — entrada | ¿Se entra por el código o por donde entra la persona? |
| — qué no ve | ¿Qué deja de ver este nivel, y qué otra prueba lo cubre? |

**Lista de verificación.**
- [ ] Cada pregunta tiene su nivel, elegido por lo que necesita ver.
- [ ] Ninguna prueba que toca la base está anotada como unitaria.
- [ ] Ninguna prueba en proceso está anotada como E2E.
- [ ] Para cada nivel elegido está dicho qué deja de ver.

**Fuentes.** Microsoft Learn, [*Testing in .NET*](https://learn.microsoft.com/en-us/dotnet/core/testing/), apartados «Unit tests» e «Integration tests», consultado el 2026-12-09. `PAN` (ver [T-N5.1.1](#t-n5-1-1)), §1 (L59 y «Nivel de prueba»), §3.1 (L466, L474-L476) y §3.3 (L514, L529). Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/SALIDA.md`, pasos 1 y 2, y `tests/`; `01-Marco-De-Referencia/Caso-De-Estudio.md` (§3.2 y §4.3).

<a id="t-n5-1-3"></a>
### T-N5.1.3 Pirámide y trofeo

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.13 (ver [T-N5.1.1](#t-n5-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué dicen los dos dibujos más citados sobre cuántas pruebas de cada nivel conviene tener, en qué coinciden y por qué ninguno es una cuota.

**Qué se necesita.** Los tres niveles de [T-N5.1.2](#t-n5-1-2).

Elegido el nivel de cada pregunta, queda la suma: cuántas pruebas de cada nivel tiene el proyecto. Dos figuras discuten esa proporción. La pirámide pone muchas unitarias abajo y pocas de interfaz arriba; el trofeo engorda la integración y agrega abajo el análisis estático. Las dos coinciden en lo que importa: la prueba de interfaz es la más cara y no puede ser la única. Esta sección las presenta con sus fuentes y muestra la forma que ya tienen las pruebas de EJ-N1.13.

#### 2. Definición

**Pregunta: la de [T-N5.1.1](#t-n5-1-1) y la de [T-N5.1.2](#t-n5-1-2).** Este tema no tiene pregunta propia: mira la suma de las respuestas a «¿qué pregunta responde esta prueba?» y «¿cuánto de lo real tiene que participar?».

**¿Cuántas pruebas de cada nivel conviene tener, si la de interfaz es la más cara de escribir y de correr?**

**Respuesta: muchas unitarias en la base, menos de servicio en el medio y pocas de interfaz arriba, porque las de interfaz son las más caras.**

La figura es de Mike Cohn: «Most people know about the the Test Pyramid due to Mike Cohn, when he described it in his 2009 book Succeeding with Agile» (Fowler, *TestPyramid*, 2012; la palabra repetida está en el original). El argumento es el costo de la cúspide: «tests that run end-to-end through the UI are: brittle, expensive to write, and time consuming to run» (Fowler, *TestPyramid*). *Brittle* quiere decir que se rompen por cambios que no tienen que ver con lo que prueban. **Qué no es:** una cantidad fija por nivel ni una orden de no escribir pruebas de interfaz; dice dónde conviene que esté el grueso.

**¿Y si lo que se busca es la confianza de que el sistema anda como lo usa la gente?**

**Respuesta: el grueso en integración, con unitarias debajo, pocas E2E arriba y, en la base, el análisis estático.**

La figura es de Kent C. Dodds, que nombra sus cuatro capas *Static*, *Unit*, *Integration* y *End to End* (Dodds, *The Testing Trophy and Testing Classifications*, 2021). El análisis estático es lo que se comprueba sin correr el programa: en C#, el compilador, que ya rechaza en la guía 1 una referencia que falta con el error `CS0234` ([T-N1.2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)). El argumento del trofeo es la confianza: «The more your tests resemble the way your software is used, the more confidence they can give you» (Dodds). **Qué no es:** un permiso para saltear las unitarias; el trofeo las conserva y mueve el peso hacia la integración.

**¿Qué dicen igual las dos figuras, aunque repartan distinto?**

**Respuesta: en que la prueba de interfaz es la más cara y no puede ser la única (`PAN` §3.2, L480).**

`PAN` lo muestra con tres suites posibles: ✅ «Una suite donde cada regla tiene su unitaria, cada caso de uso su prueba con base real, y cada promesa de superficie una E2E»; ⚠️ «Solo E2E: verde hasta que una regla cambia y hay que rastrear cuál […] falló y por qué»; ❌ «Solo unitarias con todo simulado: cada pieza funciona y el producto no» (`PAN` §3.2, L504-L506). **Qué no es:** una regla de proporción. En el laboratorio de `PAN`, «la distribución no se eligió por la figura sino por lo que había que verificar en cada capa» (`PAN` §3.2, L509-L510): primero la pregunta y su nivel, después la suma. Es el criterio que sigue esta guía.

```mermaid
flowchart LR
  subgraph P["Pirámide (Cohn, resumida por Fowler)"]
    direction TB
    P3["Interfaz: pocas"] --- P2["Servicio"] --- P1["Unitarias: muchas"]
  end
  subgraph T["Trofeo (Dodds)"]
    direction TB
    T4["E2E: pocas"] --- T3["Integración: el grueso"] --- T2["Unitarias"] --- T1["Estático: compilador"]
  end
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las reglas del tramo son muchas y baratas de probar abajo; la promesa de la pantalla del alta, una sola arriba | C3: en el compromiso, la E2E es opcional ([U-N5.5](#u-n5-5)); la suma cambia sin que cambie ninguna pregunta |
| E2 | El bacheo suma reglas del dominio (unitarias) y una clave foránea (integración); no suma pantallas nuevas que probar | — |
| E3, E5 | Fuera del compromiso: QGIS (E3) agrega integración contra la base; la app de campo (E5), pruebas de pantalla con otra herramienta | C2 y C3 |
| E4 | La suma decide cuánto tarda correr todo en otra computadora: lo que está arriba es lo más lento | — |
| E6, E7 | No aplica: no producen pruebas propias | — |

En C1 no hay diferencia: la forma de la suite sale de las preguntas, y las preguntas son las mismas con B y con C.

#### 4. Ejemplos concretos

**EJ-N1.13 (ver [T-N5.1.1](#t-n5-1-1)).** Demuestra qué forma tienen las pruebas de la cadena en el punto en que la guía 1 deja el alta. Precondiciones: la salida del paso 2 ya leída en [T-N5.1.2](#t-n5-1-2). Las 32 pruebas, contadas por nivel con los nombres de `tests/`:

| Nivel | Pruebas | Dónde |
| --- | --- | --- |
| Unitarias puras de las reglas | 20 | `Tramos.Domain.Tests`: `TramoTests` y `CodigoDeTramoTests` |
| Unitarias con dobles | 7 | `Tramos.Application.Tests`: `AltaDeTramoHandlerTests` |
| Integración en proceso | 1 | `Tramos.WebAPI.Tests`: `Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI` |
| Integración contra la base | 0 | Llega con [U-N5.4](#u-n5-4) |
| E2E | 0 | Llega con [U-N5.5](#u-n5-5) |
| Pruebas de referencias entre capas | 4 | Una en cada proyecto de prueba; no ejercitan reglas: son pruebas de arquitectura ([T-N5.7.3](#t-n5-7-3)) |

La forma es una base ancha sin cúspide, y es lo esperable en este punto de la cadena: la prueba contra la base y la de pantalla todavía no se escribieron. La tabla no dice que la proporción sea buena ni mala; dice qué preguntas faltan responder.

#### 5. Preguntas guía

- Si mañana las 20 unitarias de las reglas se reemplazaran por E2E que cargan cada valor inválido en el formulario, ¿qué perderías cuando una falle?
  *Pista:* parte 2, el ⚠️ del bloque «En qué coinciden», y la tabla de [T-N5.1.2](#t-n5-1-2), columna «Qué deja de ver».
- ¿Por qué la tabla de la parte 4 no prueba que EJ-N1.13 tenga «la proporción correcta»?
  *Pista:* parte 2, el «Qué no es» del bloque «En qué coinciden».
- ¿Qué figura describe mejor una suite con 20 unitarias, 7 con dobles y una sola prueba en proceso, y qué falta para que se parezca a la otra?
  *Pista:* parte 2, los dos primeros bloques, y la parte 4.
- ¿Cuándo no aplica? Cuando se usa la figura para decidir una prueba suelta: las figuras describen la suma, y una prueba se decide por su pregunta ([T-N5.1.4](#t-n5-1-4)).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Nos faltan E2E para que sea una pirámide» | «Falta responder la promesa de la pantalla del alta; va una E2E» |
| Una suite sólo de E2E | Cada regla con su unitaria, cada caso de uso con su prueba con base real, cada promesa de superficie con una E2E |
| Todo simulado, ninguna prueba con la base | Al menos una prueba contra el motor real por cada regla que vive en la base |

**Antipatrones.** Copiar la proporción de un dibujo como meta numérica. Leer la falta de E2E como un defecto cuando la E2E es opcional en el compromiso. La pirámide invertida, que Fowler llama *ice-cream cone* (cono de helado): casi todo por la interfaz, y probar así «is slow, increasing build times» (*TestPyramid*).

**Puntos clave.**
- Pirámide (Cohn, 2009): muchas unitarias, pocas de interfaz. Trofeo (Dodds, 2021): el grueso en integración, con el análisis estático abajo.
- Coinciden en que la de interfaz es la más cara y no puede ser la única.
- La forma de la suite sale de las preguntas; no es una cuota.

#### 7. Anexo

Este tema no tiene artefacto propio con plantilla: produce una cuenta. Se arma con una tabla como la de la parte 4.

| Campo | Pregunta que lo completa |
| --- | --- |
| Nivel | ¿Qué nivel le tocó a cada pregunta en [T-N5.1.2](#t-n5-1-2)? |
| Pruebas | ¿Cuántas hay, contadas por sus nombres en `tests/` o en la salida de `dotnet test`? |
| Lo que falta | ¿Qué pregunta de ese nivel todavía no tiene prueba, y en qué capítulo llega? |

**Lista de verificación.**
- [ ] La cuenta sale de los nombres de las pruebas o de la salida, no de memoria.
- [ ] Las pruebas que no ejercitan reglas (las de referencias) están aparte.
- [ ] Cada nivel en cero dice si es un hueco o algo que llega después.

**Fuentes.** Fowler, M., [*TestPyramid*](https://martinfowler.com/bliki/TestPyramid.html) (2012), consultado el 2026-12-09. Dodds, K. C., [*The Testing Trophy and Testing Classifications*](https://kentcdodds.com/blog/the-testing-trophy-and-testing-classifications) (2021), consultado el 2026-12-09. `PAN` (ver [T-N5.1.1](#t-n5-1-1)), §3.2 (L480, L504-L510). Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/` y `SALIDA.md`, paso 2.

<a id="t-n5-1-4"></a>
### T-N5.1.4 La prueba depende de la capa

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N1.13 (ver [T-N5.1.1](#t-n5-1-1)) · EJ-N1.17 (AC, guía 1: ver [U-N1.9](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9))

#### 1. Resumen ejecutivo

**Qué se aprende.** A elegir la prueba de una regla por la capa donde vive la regla, sin levantar más de lo que la pregunta pide, y a reconocer cuándo la arquitectura no deja elegir.

**Qué se necesita.** Los niveles de [T-N5.1.2](#t-n5-1-2); las capas y la regla de dependencia ([U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)); el repositorio como puerto ([U-N1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5)) y la inyección de lo que el caso de uso necesita ([U-N1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3)); el esquema clásico y su segunda problemática, «comprobar la regla exige base» ([T-N1.9.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2)).

La regla de dependencia de la guía 1 tiene una consecuencia que esta sección vuelve regla de trabajo: si el dominio no conoce nada de afuera, sus reglas se prueban sin nada de afuera. Cada capa admite una clase de prueba, y la pregunta de cada prueba se contesta en la capa más adentro donde vive lo que pregunta. No es una preferencia: con la misma regla escrita en el esquema clásico, la única prueba posible necesita la base. EJ-N1.13 y EJ-N1.17 lo miden con las mismas siete situaciones del alta. Lo que deja esta sección, la tabla que dice qué prueba lleva cada capa, la usan los capítulos de pruebas de las guías 3, 5 y 7, que la aplican sin repetirla.

#### 2. Definición

**¿Cuál es la capa más adentro donde puedo responder la pregunta de esta prueba?**

**Respuesta: la capa donde vive lo que la pregunta comprueba, y esa capa decide la prueba: dominio, unitaria pura sin dobles; aplicación, unitaria con dobles de sus puertos o integración; infraestructura, integración contra el motor real; superficie, E2E.**

Resuelve elegir la prueba sin levantar más de lo que su pregunta pide. La tabla de `PAN` lo dice capa por capa (`PAN` §4.2, L568-L577), y su criterio final lo resume: «Cada prueba responde una sola pregunta, con el sistema bajo prueba más chico que pueda responderla; la arquitectura decide qué tan chico puede ser» (`PAN` §11, L1030). La razón está en la regla de dependencia: «source code dependencies can only point inwards», y de ella sale que «The business rules can be tested without the UI, Database, Web Server, or any other external element» (Martin, *The Clean Architecture*, 2012). Aplicado al tramo:

| Capa | Qué vive ahí, en el caso | Prueba | Capítulo |
| --- | --- | --- | --- |
| Dominio | El formato del código, las progresivas, el tramo incompleto | Unitaria pura: entrada y salida, sin dobles | [U-N5.2](#u-n5-2) |
| Aplicación | La ruta que tiene que existir y el código que no se repite, preguntados por puertos | Unitaria con dobles de los puertos, o integración | [U-N5.2](#u-n5-2) |
| Superficie de la API | El contrato: 201, 400 y, con la identidad, 403 | Integración en proceso | [U-N5.3](#u-n5-3) |
| Infraestructura y base | La clave única, la clave foránea, la restricción de la superficie, la fecha y el autor con la cuenta de la aplicación | Integración contra PostgreSQL con PostGIS real | [U-N5.4](#u-n5-4) |
| Superficie de la pantalla | La promesa del panel a la persona | bUnit (el componente de la pantalla, sin navegador) o E2E | [U-N5.5](#u-n5-5) |

La columna «Qué vive ahí» sale de la columna «Dónde se valida» del diccionario del tramo ([Caso de estudio, §4.3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-tramo)) y de la fecha y el autor de HC-8. **Qué no es:** una preferencia del equipo. Si la regla vive en otro lugar, la prueba posible cambia. En el esquema clásico de N capas, donde la lógica de negocio depende del acceso a datos concreto, «Hace falta un doble de la DAL, o una base de prueba» (`PAN` §4.3, L592; DAL es la capa de acceso a datos). Y si la regla vive en la vista, «Solo se alcanzan por la interfaz: E2E o refactor» (`PAN` §4.3, L594). La guía 1 nombra este problema en una línea ([T-N1.9.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2), P2); esta sección es dueña de la explicación.

**¿Por qué no subir siempre a la prueba que levanta todo, si ésa ve más?**

**Respuesta: porque cada dependencia real que se agrega compra realismo y paga velocidad y diagnóstico; se elige el sistema bajo prueba más chico que responda la pregunta (`PAN` §7.2, L739).**

Resuelve el costo. Subir a la API para preguntar por el formato del código pregunta lo mismo, más lento, y cuando falla deja varios sospechosos en lugar de uno (`PAN` §7.2). **Qué no es:** «siempre lo más barato». Una regla que vive en la base no se alcanza más abajo, y su pregunta sube hasta el motor real: por eso el Plan de Trabajo pide «integración contra PostgreSQL con PostGIS real […] porque parte de las reglas viven en la base». Cuando una regla tiene dos defensas, como el código que no se repite (el caso de uso lo pregunta por un puerto y la base lo impide con una clave única), son dos preguntas y van dos pruebas, una en cada capa.

```mermaid
flowchart TD
  Q["La pregunta de la prueba"] --> D{"¿Dónde vive lo que pregunta?"}
  D -->|"en el dominio"| U["Unitaria pura, sin dobles"]
  D -->|"en el caso de uso, con puertos"| UD["Unitaria con dobles de los puertos"]
  D -->|"en el contrato de la API"| IP["Integración en proceso"]
  D -->|"en la base"| IB["Integración contra el motor real"]
  D -->|"en la pantalla"| E["bUnit o E2E"]
  D -->|"en un servicio atado a la base<br/>(esquema clásico)"| X["Sólo con base de prueba,<br/>o mover la regla"]
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Cada regla del alta del tramo tiene su capa y, con ella, su prueba (tabla de la parte 2) | C4: la superficie se rechaza en el contrato (400), en el dominio y en la base (restricción de valores): tres capas, tres pruebas |
| E2 | La progresiva del bacheo dentro del tramo y el área positiva son del dominio; que el tramo exista lo garantiza la base: unitaria y prueba contra la base. El estado del bacheo se controla sólo en el dominio, porque «La base no restringe sus valores» (diccionario, §4.4): ahí no hay segunda defensa que probar | — |
| E3 | La escritura desde QGIS no pasa por ninguna capa de la aplicación: lo que deba cumplirse ahí sólo lo ve una prueba contra la base ([U-N5.4](#u-n5-4)) | C3: Bloques 1 y 2 |
| E4 | Las pruebas contra la base son las que necesitan los contenedores en otra computadora; las unitarias corren sin ellos | — |
| E5 | Fuera del compromiso: la guía 7 aplica esta tabla a la app de campo y remite aquí ([T-N13.7.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-7-1)) | C2: el cliente MAUI suma la capa del ViewModel, que [T-N5.5.3](#t-n5-5-3) define y prueba con dobles de la plataforma |
| E6 | No aplica: no tiene historia en el caso | — |
| E7 | Al partir una historia en tareas por capa (guía 3), cada tarea ya sabe qué prueba lleva | — |

En C1 la tabla es la misma con B y con C. Cambia cuándo se usa: con B, al partir la historia en tareas por capa; con C, al trazar cada criterio de la especificación a su prueba ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

Los dos ejemplos son de la guía 1, que los presenta y los mide; aquí se usan para lo que esta sección pregunta: qué hubo que levantar para probar la misma regla.

**EJ-N1.13 (ver [T-N5.1.1](#t-n5-1-1)).** Las siete reglas del alta, en el caso de uso de una solución Clean. Demuestra que, con la regla en Application y sus colaboradores detrás de puertos, la prueba no necesita la base aunque la conexión apunte a un puerto donde no escucha nadie.

**EJ-N1.17 (AC, guía 1).** Las mismas siete situaciones del alta en el esquema clásico (tres se comportan distinto que en EJ-N1.13: el código vacío falla en el servicio porque la regla está en la página, la progresiva con más de tres decimales se guarda redondeada sin aviso, y la que está fuera de rango la rechaza la base, no el servicio): un solo proyecto con la página, el servicio `TramoService` y el contexto de EF Core. Demuestra que, cuando el servicio recibe el contexto en su constructor, la única prueba posible de la regla necesita una base PostgreSQL. Precondiciones: Docker, la imagen `postgis/postgis:18-3.7` (PostgreSQL 18 con PostGIS 3.7; el ejemplo usa sólo PostgreSQL) y la del SDK de [T-N5.1.1](#t-n5-1-1). Resultado esperado: con la base, las ocho pruebas en verde; con la conexión apuntada a un puerto vacío, las siete del alta en rojo. Dónde: `Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/SALIDA.md`, corrida del 2026-12-09; digest de la base `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`. Los datos son los del conjunto de ejemplo del caso (las rutas `RN9999`, `RN9998` y `RH0001`, y la cuenta `carga.norte`): ILUSTRATIVO.

Las órdenes que levantan la base y el SDK, y las salidas de la comparación (pasos 5, 6 y 9 de su `SALIDA.md`), están en la guía 1, que la mide ([T-N1.9.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2)). Los tres resultados: con la conexión apuntada al puerto 5433, donde no hay base, las siete pruebas del alta de EJ-N1.17 caen (`Failed: 7`, por `Failed to connect to 127.0.0.1:5433`); con la misma conexión apagada, las siete de EJ-N1.13 pasan (`Passed: 7`); y con la base, las ocho de EJ-N1.17 pasan (`Passed: 8`).

Se lee así. En EJ-N1.17 cae también la prueba del destino antes del origen, una regla que no le pregunta nada a la base: la prueba no llega a llamar al servicio, porque antes tiene que preparar su base (la traza pasa por `BaseDePrueba.Preparar`). En EJ-N1.13, las siete pruebas de su alta pasan con la conexión apagada, porque sus dobles reemplazan a los puertos y la base no participa. La regla es la misma; lo que cambia es la capa donde vive, y con ella la prueba posible. La progresiva fuera de rango lo muestra al revés: en EJ-N1.17 la frena la columna de la base, con `22003: numeric field overflow` (paso 3), así que esa regla vive en la base y sólo una prueba contra la base la ve. Por qué el esquema clásico obliga a eso lo explica esta sección, en la parte 2; la guía 1 lo nombra y mide la corrida ([T-N1.9.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2)).

Una tercera salida de EJ-N1.17 sirve de advertencia (paso 8; la orden va adentro del contenedor del SDK, abierto como en la guía 1). Sin la variable de la conexión, sus pruebas no fallan: quedan ignoradas, y la orden termina con código 0.

```bash
ConnectionStrings__TramosPruebas= dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx
```

```text
Skipped! - Failed:     0, Passed:     0, Skipped:     8, Total:     8, Duration: 21 ms - AltaDeTramo.Tests.dll (net10.0)
[rc=0]
```

Un código 0 con todo en `Skipped` no respondió ninguna pregunta. Hay que leer el conteo, no sólo el código de salida.

**La actividad.** Clasificar las pruebas de los dos ejemplos por la capa que tocan y por lo que levantan. Resuelta para EJ-N1.13 en [T-N5.1.3](#t-n5-1-3); para EJ-N1.17, con lo que dice su `SALIDA.md`:

| Pruebas de EJ-N1.17 | Capa que tocan | Qué levantan | Si la regla estuviera en Clean |
| --- | --- | --- | --- |
| Las 7 de `ReglasDelAltaConBaseTests` | Servicio, contexto y base, juntos | PostgreSQL | El destino, unitaria pura del dominio (`TramoTests`); la ruta y el código, unitarias con dobles del caso de uso, como en EJ-N1.13; el código, además, contra la base, por su clave única |
| `El_listado_devuelve_todas_las_columnas_de_la_tabla` | Página, servicio y base | La aplicación dentro del proceso (`WebApplicationFactory`) y PostgreSQL | Integración en proceso del contrato de la API, con una respuesta elegida a propósito ([U-N5.3](#u-n5-3)) |

#### 5. Preguntas guía

- ¿Qué hay que levantar para correr esta prueba, y hace falta para lo que pregunta? Respondelo para la prueba del destino antes del origen en EJ-N1.17 y en EJ-N1.13.
  *Pista:* parte 4, el párrafo «Se lee así».
- Si la regla de la ruta que tiene que existir viviera en el `TramoService` de EJ-N1.17, ¿qué prueba la alcanzaría? ¿Y si viviera en el atributo de la página?
  *Pista:* parte 2, el «Qué no es» del primer bloque, y las dos filas de `PAN` §4.3 que cita.
- Si alguien rompiera la regla más importante del tramo, ¿qué prueba fallaría? Elegí la regla, decí por qué es la más importante y nombrá la prueba de EJ-N1.13 que se pondría en rojo.
  *Pista:* la tabla de la parte 2 y los nombres de las pruebas en `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/`, en `TramoTests.cs` y `AltaDeTramoHandlerTests.cs` ([T-N5.1.3](#t-n5-1-3) da sus clases).
- Un compañero corre `dotnet test`, ve código 0 y dice «todo en verde». ¿Qué línea de la salida le pedís antes de creerle?
  *Pista:* parte 4, la salida del paso 8.
- **Ejercicio de cierre del capítulo.** Para cada afirmación del caso, escribí la pregunta de su prueba ([T-N5.1.1](#t-n5-1-1)), el nivel ([T-N5.1.2](#t-n5-1-2)), la capa más adentro donde se responde y qué ve ese nivel que otro no:
  1. «Dado un código que no respeta el formato, como `RX12`, cuando intento el alta, entonces el sistema lo rechaza […]» (HC-2).
  2. «Dado un pedido […] con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada» (HC-2).
  3. «Dado un usuario de nivel 1, cuando intenta dar de alta un tramo o un bacheo por la API, entonces el sistema responde que no tiene permiso» (HC-7).
  4. «Dado un pedido de alta que trae en el cuerpo otro autor, cuando se guarda, entonces el autor que queda es el de la identidad, no el del cuerpo» (HC-8).
  5. «Dado un usuario de nivel 1 en el panel, cuando intenta la misma operación, entonces recibe la misma negativa, porque el panel pasa por la API» (HC-7).

  *Pista:* la tabla de la parte 2; para la 2, la columna «Dónde se valida» del diccionario del tramo; para la 3 y la 5, la matriz nivel × operación ([Caso de estudio, §6](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-matriz)) y la diferencia de entrada de [T-N5.1.2](#t-n5-1-2); para la 4, la fila «Infraestructura y base» de la tabla de la parte 2, y la de la API para la identidad.
- ¿Cuándo no aplica? Cuando la arquitectura no separa capas, como en EJ-N1.17: la tabla dice qué prueba sería posible, y la que hay es la que la arquitectura deja. Antes de discutir el nivel, se discute dónde vive la regla (`PAN` §4.3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Probamos todo contra la base, por las dudas» | La regla del dominio, unitaria; la de la base, contra la base; cada una con su capa |
| «Usamos bUnit porque es lo que el equipo conoce» | La prueba sale de la capa donde vive la regla |
| Una sola prueba para el código repetido, en el handler | Dos: el caso de uso con dobles y la clave única contra la base |
| «Pasó: dio código 0» | «Pasó: 7 de 7 en verde, ninguna ignorada» |

**Antipatrones.** Probar por la pantalla una regla del dominio, que va «Abajo, no acá» (*Mapa del conjunto*, de la serie de guías E2E de Lab-Documentos, L94). Escribir la regla en un servicio atado a la base y después pedir una unitaria. Dar por cubierta una regla que vive en la base porque su unitaria está en verde. Confiar en el código de salida sin mirar cuántas pruebas quedaron ignoradas.

**Puntos clave.**
- La regla de dependencia decide qué prueba es posible: dominio, unitaria pura; aplicación, unitaria con dobles o integración; infraestructura, contra el motor real; superficie, E2E.
- Se elige el sistema bajo prueba más chico que responda la pregunta, y nunca uno más chico que la capa donde vive la regla.
- Una regla con dos defensas lleva dos pruebas.
- En el esquema clásico, la misma regla necesita la base: no lo decide el equipo, lo decide la arquitectura.

#### 7. Anexo

El artefacto es la tabla de pruebas por capa de una historia: completa el campo «capa» de `Plantilla-Caso-De-Prueba.md`, que esta guía suma a la plantilla y que se comenta entera en [T-N5.6.1](#t-n5-6-1).

```markdown
| Regla (criterio y fuente) | Dónde vive | Prueba | Qué levanta | Nombre de la prueba |
| --- | --- | --- | --- | --- |
<!-- ¿Qué criterio de la historia cubre? Con su id (HC-2, HC-5…). -->
<!-- ¿En qué capa se decide? Mirá «Dónde se valida» en el diccionario; si dice dos, son dos filas. -->
<!-- ¿Qué prueba admite esa capa? La tabla de la parte 2. -->
<!-- ¿Qué hay que poner en marcha para correrla? Si es más que lo que la capa pide, revisá. -->
<!-- ¿El nombre dice la pregunta? (T-N5.1.1) -->
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Regla | ¿Qué criterio de la historia cubre, con su id? |
| Dónde vive | ¿En qué capa se decide esa regla? Si se decide en dos, ¿cuáles? |
| Prueba | ¿Qué clase de prueba admite esa capa? |
| Qué levanta | ¿Qué hay que poner en marcha para correrla, y hace falta para la pregunta? |
| Nombre | ¿El nombre de la prueba dice su pregunta? |

**Lista de verificación.**
- [ ] Cada regla de la historia tiene su fila, y las de dos defensas, dos filas.
- [ ] Ninguna prueba levanta más de lo que su capa pide.
- [ ] Cada regla que vive en la base tiene una prueba contra la base.
- [ ] La corrida muestra cuántas pasaron, fallaron y quedaron ignoradas.

**Fuentes.** Martin, R. C., [*The Clean Architecture*](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) (2012), consultado el 2026-12-09. `PAN` (ver [T-N5.1.1](#t-n5-1-1)), §4.2 (L568-L577), §4.3 (L592, L594), §7.2 (L739) y §11 (L1030). Lab-Documentos (ver [T-N5.1.1](#t-n5-1-1)), revisión `82b2fe1`: [`Guides/Testing/Lab-E2E.WebBlazor-Guides/E2E-Guide/Mapa-Del-Conjunto.md`](https://github.com/hdcm-dev/Lab-Documentos/blob/82b2fe1/Guides/Testing/Lab-E2E.WebBlazor-Guides/E2E-Guide/Mapa-Del-Conjunto.md), L94. Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/SALIDA.md` (pasos 3, 5, 6, 8 y 9, y la espera de `pg_isready`) y `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/`, corridas del 2026-12-09, SDK 10.0.403 y `postgis/postgis:18-3.7`; `01-Marco-De-Referencia/Caso-De-Estudio.md` (§3.2, §4.3, §4.4 y §6).

<a id="u-n5-2"></a>
## U-N5.2 Unitarias y dobles

Marca PPS: esencial (punto 2 de la [definición de terminado](#t-n5-6-3))

**De qué va.** El tramo tiene reglas que no pueden romperse sin que nadie se entere: un tramo sin código queda incompleto, la progresiva de destino va después de la de origen, el código tiene diez caracteres. Este capítulo enseña a comprobar cada una de esas reglas en milisegundos, sin base de datos ni pantalla, y a saber que la prueba sirve porque se la vio fallar. Cuando la regla necesita preguntar algo afuera, enseña qué se pone en lugar de ese «afuera» y cómo se elige. Responde: ¿cómo verifico una regla del tramo sin base ni pantalla?

**Para quién.** El practicante que construye el tramo con superficie (escenario E1 del marco de referencia, el alta del tramo) y después el bacheo (E2), y que en el Plan de Trabajo de la PPS tiene a cargo las «unitarias de reglas y autorización» de la tarea 8. Los escenarios E1 a E7 y los contextos C1 a C5, más CTX-EXISTENTE (la aplicación que ya existe, a la que la guía 6 le agrega la IA), están definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); aquí se usan por su id. Sirve también a quien lee las guías 5, 6 y 7, cuyos capítulos de pruebas piden este.

**Qué deja.** Escribir la prueba unitaria de una regla del tramo con preparar, actuar y verificar; verla en rojo al romper la regla a propósito y en verde al reponerla; y elegir, para cada colaborador que la regla necesita, qué clase de doble lo reemplaza. Se comprueba con un caso en verde y uno en rojo, con la falla registrada: reproducir los pasos 2 a 4 de la salida de EJ-N5.7. Es el punto 2 de la definición de terminado del Plan: «regla en la capa de aplicación con pruebas unitarias». Aquí ese punto se ejercita por dos lados: con la regla de la entidad, en el dominio ([T-N5.2.1](#t-n5-2-1)), y con la del caso de uso, en la capa de aplicación (EJ-N1.13, en [T-N5.2.2](#t-n5-2-2)).

**Qué hay que saber antes.**
- [U-N1.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) (guía 1, «Domain»): `Tramo`, `CodigoDeTramo`, `Superficie` y `DomainException`, y por qué las reglas que valen siempre viven en la entidad.
- [U-N1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (guía 1, «Application: caso de uso y prueba»): el caso de uso `AltaDeTramo`, sus puertos y las siete pruebas sin base de [T-N1.5.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3), que este capítulo clasifica.
- [U-N5.1](#u-n5-1) (esta guía): la pregunta de una prueba y los tres niveles (unitaria, integración y de punta a punta).
- Abrir un contenedor con el SDK de .NET y correr una orden adentro: complemento de Entorno, [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2).
- Las reglas del tramo se dan hechas en el diccionario de datos v1 del [Caso de estudio, §4.3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-tramo); cómo se lee un diccionario lo enseña la guía 1, [U-N2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1).

**Temas.** [T-N5.2.1 Unitaria pura](#t-n5-2-1) · [T-N5.2.2 Stub, fake y mock](#t-n5-2-2) · [T-N5.2.3 Unitarias de autorización](#t-n5-2-3)

<a id="t-n5-2-1"></a>
### T-N5.2.1 Unitaria pura

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N5.7 (AC, con `SALIDA.md`) · EJ-N5.1 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir la prueba de una sola regla del tramo dándole una entrada y mirando una salida, sin base, sin pantalla y sin nada que la reemplace; y a romper la regla a propósito para ver que la prueba se da cuenta.

**Qué se necesita.** C# básico, el `Tramo` de [U-N1.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) y un contenedor con el SDK de .NET 10.0.403, o ese SDK instalado.

La regla «un tramo sin código está incompleto» decide si un tramo cargado desde QGIS aparece en la lista de los que hay que completar. Si se rompe, nadie lo nota en la pantalla del alta, porque el alta desde la aplicación exige código. Esta sección muestra la prueba más chica que puede responder si la regla sigue en pie: crea un tramo, mira una propiedad, y nada más. La prueba vive en el dominio, la capa más adentro, donde la regla no conoce ni la base ni la pantalla. Por eso no hace falta reemplazar nada. La sección termina con la prueba en rojo: sin esa falla vista, una prueba en verde no demuestra que mire algo.

#### 2. Definición

Términos de apoyo, en una frase cada uno. El **sistema bajo prueba** ([T-N5.1.2](#t-n5-1-2)) es aquí el método `Tramo.Crear` y la propiedad `EstaIncompleto`. Un **colaborador** es un objeto del que el sistema bajo prueba depende para hacer su trabajo, como el repositorio de un caso de uso (*Pruebas unitarias y arquitectura*, la guía del laboratorio Lab-Documentos; en adelante, `TUA`, §1). **NUnit** es la biblioteca de pruebas de los ejemplos: marca cada prueba con `[Test]` y la verifica con `Assert.That`. La prueba unitaria y el proyecto de pruebas ya se presentaron en la guía 1, [T-N1.5.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3).

**¿Qué prueba ve fallar una sola regla del tramo con sólo darle una entrada y mirar la salida, sin dobles, base ni pantalla?**

**Respuesta: la unitaria pura, que llama a la regla con un dato y compara lo que devuelve con lo esperado.**

Resuelve dónde está el error cuando algo se rompe. `PAN`, el *Panorama de pruebas automatizadas* ([T-N5.1.1](#t-n5-1-1)), dice qué detecta la unitaria que los otros niveles no ven: «Un error en una regla, en el lugar exacto» (`PAN` §3.1). Para la capa de dominio, `PAN` fija la forma: «Unitaria pura: entrada → salida», y los dobles: «Ninguno; no hay colaboradores» (`PAN` §4.2, fila Dominio). `TUA` da el motivo: el dominio «es la capa más adentro, y la regla de dependencia le prohíbe conocer nada de afuera» (`TUA` §3.2). Si nada de afuera entra, nada hay que reemplazar. El Plan de Trabajo de la PPS pide lo mismo para el caso: reglas de negocio «probadas sin base ni pantalla».

**Qué no es:** una prueba que necesita a otro objeto para responder. Si para probar la regla hay que pasarle un repositorio, aunque sea una lista en memoria, la prueba ya no es pura: es la de [T-N5.2.2](#t-n5-2-2), que elige ese reemplazo. Tampoco es una prueba con base, ni siquiera con SQLite (una base en un archivo) o una base en memoria: «si para probar una regla hace falta construir un `DbContext`, un `HttpClient` o un `ViewModel`, la regla no está en el dominio» (`TUA` §3.2). Y no es la prueba del repositorio falso de la guía 1 ([T-N1.5.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3)): esa prueba el caso de uso, que sí tiene colaboradores.

**¿Cómo sé que mi prueba prueba algo?**

**Respuesta: viéndola en rojo una vez, con la regla rota a propósito, antes de creerle el verde.**

Resuelve la prueba que pasa siempre. Una prueba mal escrita (que compara la salida consigo misma, o que mira otra propiedad) pasa con la regla buena y con la rota, y la suite queda en verde sin cuidar nada. `PAN` lo dice así: «Una prueba que nunca se vio en rojo no demostró nada» (`PAN` §7.6). Se rompe la regla en el código de producción, se corre la prueba, se lee qué falló y por qué, y se repone. Ese cambio hecho a propósito para ver la prueba en rojo una vez es la **falla provocada**. **Qué no es:** una suite en verde. El verde dice que las pruebas pasan; no dice que alguna de ellas mire la regla. Tampoco es escribir la prueba antes que el código, el desarrollo guiado por pruebas: ese orden es otra práctica, que `TUA` deja fuera de su alcance (§9) y que esta guía no exige. Lo que se exige es la falla vista, escrita la prueba antes o después.

**La forma de la prueba: preparar, actuar, verificar.** Es el patrón «Arrange, Act, Assert», que Microsoft describe en tres pasos: «Arrange your objects, create, and configure them as necessary», «Act on an object» y «Assert that something is as expected» (Microsoft Learn, *Best practices for writing unit tests*; en adelante, *Best practices*). Una sola acción por prueba: con dos, «you can't guarantee that all Assert tasks execute» (*Best practices*, «Avoid multiple Act tasks»). Por eso EJ-N5.7 tiene dos pruebas y no una con dos afirmaciones.

**Qué valores se prueban.** Los bordes: «Un valor de cada lado de cada límite, y los valores que no son valores: vacío, blancos, nulo» (`TUA` §3.1). En la regla del tramo incompleto, el límite es tener código o no tenerlo, y el valor que no es valor es el nulo: por eso EJ-N5.7 prueba un tramo sin código y uno con código.

El artefacto que deja esta sección, una regla con su unitaria en verde y vista en rojo, es el que necesita la pregunta siguiente: cuando la regla no está sola, como el alta que pregunta si la ruta existe, ¿qué se pone en lugar de lo que pregunta? ([T-N5.2.2](#t-n5-2-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Cada regla del tramo del diccionario que vive en la entidad tiene su unitaria pura: el código incompleto, el formato del código, el orden y la precisión de las progresivas | C4: la superficie es una entrada de `Tramo.Crear`; un valor fuera del catálogo es otra unitaria de la misma creación |
| E2 | Las reglas del bacheo que viven en su entidad se prueban igual; la cadena de la guía 1 trae `BacheoTests` en el proyecto de pruebas del dominio | — |
| E3 | La regla de EJ-N5.7 es la del tramo que llega desde QGIS sin código. La unitaria prueba la regla de la entidad, pero QGIS escribe directo en la base y no pasa por ella: esa vía se prueba contra la base, en [U-N5.4](#u-n5-4) | C5, estado de carga del dato: el tramo incompleto es justamente un dato parcial |
| E4 | La unitaria corre en una computadora sin base, con el SDK o con el contenedor, y da lo mismo en cada corrida | — |
| E5, E6 | No aplica: son de la extensión opcional y el compromiso no tiene reglas propias para ellos | — |
| E7 | Al partir la historia en tareas, cada regla del diccionario que se va a escribir anota su unitaria y el caso que la rompe | Ver el párrafo de abajo |

En C1, el método, cambia de dónde sale la regla y cuándo se escribe la prueba. Con el método tradicional, la regla sale del diccionario y de la historia, y la prueba se escribe con el código. Con SDD, el desarrollo guiado por especificaciones, sale de la especificación, y la unitaria se escribe antes que el código, en la guía 5 ([U-N8.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3)). En los dos: escribir, ver en rojo, corregir.

#### 4. Ejemplos concretos

**EJ-N5.7 (AC, con `SALIDA.md`).** Demuestra la unitaria pura de una sola regla del tramo, «un tramo sin código está incompleto», con la falla provocada. Precondiciones: Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, o el SDK 10.0.403 que fija `global.json`; el repositorio de guías clonado; red para el primer restore. Paquetes, del `Directory.Packages.props` de la raíz, las versiones del laboratorio de pruebas, con su fecha de publicación en nuget.org: NUnit 4.3.2 (2024-12-28; la vigente, 5.0.0, del 2026-09-27, es un salto de versión mayor que no se corrió), NUnit3TestAdapter 5.0.0 (2025-02-07) y Microsoft.NET.Test.Sdk 17.14.0 (2025-05-20). Resultado esperado: dos pruebas en verde; con la regla rota, una sola en rojo. Dónde: `Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/`, con `README.md` y `SALIDA.md` (corrida del 2026-12-09, 20:29). Los datos, `RN99990020` del km 0 al 12,5 y un tramo sin código del km 0 al 3, son ILUSTRATIVO, del conjunto de ejemplo del caso.

El ejemplo no copia el dominio: referencia por ruta relativa el `Domain` del último paso de la cadena del tramo de la guía 1, `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/`. La regla que prueba es una línea de su `Tramo.cs`, que se escribió en [U-N1.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4):

```csharp
// Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs, línea 28
public bool EstaIncompleto => Codigo is null;
```

El código puede faltar a propósito: un tramo cargado desde QGIS sin código existe igual y queda incompleto; que el alta desde la aplicación lo exija es una regla del caso de uso, no de la entidad (el comentario de `Codigo` en ese mismo archivo). Por eso esta regla vive en el dominio y se prueba sin colaboradores.

Los tres archivos que se escriben a mano. El proyecto de pruebas:

```xml
<!-- tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Domain.UnitTests</RootNamespace>
    <AssemblyName>Tramos.Domain.UnitTests</AssemblyName>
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

  <!-- El Domain del último paso de la cadena del tramo (guía 1), por ruta relativa: no se copia. -->
  <ItemGroup>
    <ProjectReference Include="..\..\..\..\01-Clean\EJ-N3.16-DTO-Y-Mapeo\src\EJ-N3.16.Tramos.Domain\EJ-N3.16.Tramos.Domain.csproj" />
  </ItemGroup>

</Project>
```

Las dos pruebas:

```csharp
// tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs
namespace Tramos.Domain.UnitTests;

// La regla, del diccionario de datos v1 (campo «Código»): un tramo sin código está incompleto.
// Cada prueba da una entrada a Tramo.Crear y mira una salida, EstaIncompleto: una prueba por cada lado
// del límite (sin código y con código). Sin base, sin pantalla y sin dobles.
// Datos del conjunto de ejemplo del caso: RN99990020, del km 0 al 12,5 (ILUSTRATIVO).
public class TramoIncompletoTests
{
    [Test]
    public void Un_tramo_sin_codigo_esta_incompleto()
    {
        // Preparar: la entrada es un tramo sin código, como llega desde QGIS.
        CodigoDeTramo? sinCodigo = null;

        // Actuar
        var tramo = Tramo.Crear(sinCodigo, Superficie.NoPavimentada, 0m, 3m);

        // Verificar: una sola salida, la de la regla.
        Assert.That(tramo.EstaIncompleto, Is.True);
    }

    [Test]
    public void Un_tramo_con_codigo_no_esta_incompleto()
    {
        var codigo = CodigoDeTramo.Crear("RN99990020");

        var tramo = Tramo.Crear(codigo, Superficie.Pavimentada, 0m, 12.5m);

        Assert.That(tramo.EstaIncompleto, Is.False);
    }
}
```

La solución del ejemplo, que sólo lista el proyecto de pruebas:

```xml
<!-- EJ-N5.7-Tramo-Incompleto.slnx -->
<Solution>
  <Folder Name="/tests/">
    <Project Path="tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj" />
  </Folder>
</Solution>
```

Los nombres dicen la regla y el resultado, y se leen en la salida sin abrir el código. Microsoft propone otra forma, con tres partes: el método, el escenario y el comportamiento esperado (*Best practices*, «Follow test naming standards»). Los ejemplos de la guía usan frases en español con guiones bajos: es criterio de esta guía, porque el lector ve la regla entera en la línea `Failed`.

**Paso 1: abrir el contenedor**, desde la raíz del repositorio de guías (las órdenes de los pasos siguientes se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

**Paso 2: compilar y correr las pruebas.**

```bash
dotnet build EJ-N5.7-Tramo-Incompleto.slnx
dotnet test EJ-N5.7-Tramo-Incompleto.slnx --no-build --logger "console;verbosity=normal"
```

El build da `0 Warning(s)` y `0 Error(s)`, y compila también el `Domain` de EJ-N3.16 por la referencia. Las pruebas:

```text
  Passed Un_tramo_con_codigo_no_esta_incompleto [4 ms]
  Passed Un_tramo_sin_codigo_esta_incompleto [< 1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
```

**Paso 3: la falla provocada.** Se cambia una línea de `Tramo.cs` para que la regla diga siempre «completo», se corren las pruebas, y se guarda antes una copia para reponerla:

```bash
D=../../01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain
cp $D/Tramo.cs /tmp/Tramo.cs.orig
sed -i 's/public bool EstaIncompleto => Codigo is null;/public bool EstaIncompleto => false;/' $D/Tramo.cs
grep -n EstaIncompleto $D/Tramo.cs
dotnet test EJ-N5.7-Tramo-Incompleto.slnx --logger "console;verbosity=normal"
```

El cambio, visto como diferencia:

```diff
--- Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
+++ (la regla rota, sólo para ver el rojo)
-    public bool EstaIncompleto => Codigo is null;
+    public bool EstaIncompleto => false;
```

La salida:

```text
  Passed Un_tramo_con_codigo_no_esta_incompleto [3 ms]
  Failed Un_tramo_sin_codigo_esta_incompleto [20 ms]
  Error Message:
     Assert.That(tramo.EstaIncompleto, Is.True)
  Expected: True
  But was:  False

[…]
Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
```

La orden sale con código 1. Falla una sola prueba, la que mira la regla rota, y el mensaje dice qué esperaba y qué recibió. La prueba del tramo con código sigue en verde: con la regla rota, ese tramo sigue «completo», así que esa prueba sola no habría visto el daño. Es el motivo de probar los dos lados del límite.

**Paso 4: reponer la regla y volver al verde.**

```bash
cp /tmp/Tramo.cs.orig $D/Tramo.cs
grep -n EstaIncompleto $D/Tramo.cs
dotnet test EJ-N5.7-Tramo-Incompleto.slnx --logger "console;verbosity=normal"
```

El `grep` muestra `28:    public bool EstaIncompleto => Codigo is null;` y vuelven las dos en verde (`Passed: 2`). La copia de `/tmp` vive dentro del contenedor: si se sale antes del paso 4, `Tramo.cs` queda roto en el repositorio, y se repone desde git, porque es un archivo versionado. La salida completa de los cuatro pasos está en `SALIDA.md`.

La cadena de la guía 1 ya trae una prueba de la misma regla, `Crear_sin_codigo_da_un_tramo_incompleto`, entre las pruebas del dominio que acompañan a `Tramo` desde EJ-N1.12. EJ-N5.7 la toma aparte para mirarla con los ojos de esta guía: una sola regla, una entrada, una salida y el rojo provocado.

**EJ-N5.1 (E).** Demuestra cómo se eligen los casos de una regla: los bordes. Precondiciones: ninguna para leerlo. Resultado esperado, según `TUA` §3.1: seis casos para la regla del nombre de una localidad, que exige al menos tres caracteres después de recortar los espacios. Son el válido, el válido que parece inválido (con espacios), el corto, el corto disfrazado de largo (con espacios), el vacío y el nulo; cada uno «tiene un motivo» (`TUA` §3.1). Usa `[TestCase(..., ExpectedResult = ...)]` de NUnit: una línea por caso, y la prueba devuelve el valor que se compara. Dónde: Lab-E2E.WebBlazor (repositorio público), `tests/MovilidadUrbana.UnitTests/LocalidadRulesTests.cs`, líneas 13 a 19, revisión `59399ba` (último cambio del archivo, `946d023`). Según el registro del laboratorio, 49 casos de reglas corrieron en 25 ms el 2026-09-12 (`TUA` §2.1), y el mensaje del commit `946d023` (2026-09-18) repite «49+13+18 unitarias/API/VM». Aquí no se volvió a correr, pero el recuento se puede contar en el código: en `59399ba`, los dos archivos de `tests/MovilidadUrbana.UnitTests/` declaran 49 casos, 46 `[TestCase]` y 3 `[Test]` sin argumentos (leídos con `git show 59399ba:<archivo>`), los mismos que en la revisión anterior a `946d023`.

#### 5. Preguntas guía

- En EJ-N5.7, si la regla rota fuera `EstaIncompleto => true`, ¿qué prueba se pondría en rojo, y cuántas seguirían en verde? Anotalo antes de correrlo. *Pista:* el paso 3 de la parte 4 y el comentario que sigue a la salida: cada prueba mira un lado del límite.
- Si alguien rompiera la regla más importante del tramo, ¿qué prueba fallaría? Elegí una regla del diccionario del tramo y nombrá la prueba. *Pista:* la tabla del tramo en `Caso-De-Estudio.md` §4.3, columna «Dónde se valida»: las que dicen «Dominio» son de esta sección.
- Te pasan una «unitaria» del tramo que necesita una cadena de conexión para correr: ¿qué es, y qué le falta para ser la de esta sección? *Pista:* el segundo «qué no es» de la parte 2 y la señal de alarma que cita de `TUA` §3.2.
- ¿Qué casos le faltan a una regla probada con un solo valor válido? *Pista:* «Qué valores se prueban», en la parte 2, y EJ-N5.1 en la parte 4.
- ¿Cuándo no aplica? Cuando la regla necesita preguntar algo afuera de la entidad, como si la ruta existe; cuando vive en la base, como el código único; o cuando la promesa es de la pantalla. *Pista:* la primera es [T-N5.2.2](#t-n5-2-2), la segunda [U-N5.4](#u-n5-4) y la tercera [U-N5.5](#u-n5-5); el criterio para elegir es el de [T-N5.1.4](#t-n5-1-4).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una prueba que crea un tramo con código y afirma que no está incompleto, y nada más | Las dos: con código, completo; sin código, incompleto. La primera sola pasa también con la regla rota a `false` |
| `Assert.That(tramo, Is.Not.Null)` | `Assert.That(tramo.EstaIncompleto, Is.True)`: afirma sobre la salida de la regla |
| Tres acciones y tres afirmaciones en una sola prueba | Una prueba por acción; el nombre de la que falla dice qué regla se rompió |
| «La suite está en verde, la regla está probada» | «Rompí la regla, falló `Un_tramo_sin_codigo_esta_incompleto` con `Expected: True But was: False`, y la repuse» |
| La «unitaria» del dominio abre SQLite «por las dudas» | Sin base: si la regla necesita algo de afuera, no está en el dominio |

**Antipatrones.** Probar sólo el caso feliz; afirmar que el objeto existe en lugar de afirmar la regla; meter un `if` o un bucle dentro de la prueba («avoid manual string concatenation, logical conditions, such as `if`, `while`, `for`, and `switch`», *Best practices*); dar por buena una prueba que nunca se vio en rojo; copiar el código de producción al proyecto de pruebas en lugar de referenciarlo; dejar la regla rota después de ver el rojo.

**Puntos clave.**
- Una regla del dominio se prueba con una entrada y una salida, sin base, sin pantalla y sin dobles.
- Se prueban los dos lados de cada límite, y el valor que no es valor.
- Una acción y una afirmación de la regla por prueba; el nombre dice la regla.
- Una prueba vale cuando se la vio fallar con la regla rota, y volver al verde al reponerla.

#### 7. Anexo

Plantilla comentada de una unitaria pura, con la pregunta de cada parte:

```csharp
// ¿Qué regla del diccionario prueba, y en qué entidad vive? (una sola por prueba)
[Test]
public void <La_regla_y_el_resultado_en_una_frase>()
{
    // Preparar: ¿cuál es la entrada más chica que pone a la regla en uno de sus lados?
    // Actuar: ¿qué método de la entidad se llama, una sola vez?
    // Verificar: ¿qué salida de la regla se compara, y con qué valor?
}
// ¿Qué línea del código de producción se rompe para verla en rojo, y qué mensaje se espera?
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Nombre | ¿Qué regla y qué resultado se leen en la línea `Passed` o `Failed`, sin abrir el código? |
| Preparar | ¿Qué valor está en el borde: el de un lado, el del otro, o el que no es valor? |
| Actuar | ¿Cuál es la única llamada al sistema bajo prueba? |
| Verificar | ¿Qué salida de la regla mira, y no otra cosa del objeto? |
| Vista en rojo | ¿Qué cambio de una línea rompe la regla, y qué prueba tiene que fallar? |

La plantilla del caso de prueba de la guía, `Plantilla-Caso-De-Prueba.md`, trae un campo «vista en rojo» con la misma pregunta; se presenta en [T-N5.6.1](#t-n5-6-1).

**Lista de verificación.**
- [ ] La prueba no referencia Infrastructure, la API, el panel ni ningún paquete de base.
- [ ] Cada prueba tiene una sola acción y afirma sobre la salida de la regla.
- [ ] Están los dos lados del límite, y el nulo o vacío si la regla los admite.
- [ ] Se vio en rojo con la regla rota, con el mensaje anotado, y volvió al verde.
- [ ] El código de producción se referencia; no se copió.

**Fuentes.** [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público), revisión `82b2fe1` (último cambio de `Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/`): `Pruebas-Unitarias-Y-Arquitectura.md` (`TUA`), §1, §2.1, §3.1, §3.2 y §9; `Panorama-De-Pruebas-Automatizadas.md` (`PAN`), §3.1, §4.2 y §7.6; consultados el 2026-12-09. [Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor) (repositorio público), `tests/MovilidadUrbana.UnitTests/LocalidadRulesTests.cs`, revisión `59399ba`, consultado el 2026-12-09. Microsoft Learn, [*Best practices for writing unit tests*](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices) (actualizada el 2026-12-04), consultada el 2026-12-09. nuget.org, [NUnit 4.3.2](https://www.nuget.org/packages/NUnit/4.3.2), [NUnit3TestAdapter 5.0.0](https://www.nuget.org/packages/NUnit3TestAdapter/5.0.0) y [Microsoft.NET.Test.Sdk 17.14.0](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.14.0), consultado el 2026-12-09. Repositorio de guías: `Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/SALIDA.md` (2026-12-09) y `01-Marco-De-Referencia/Caso-De-Estudio.md`, §4.3.

<a id="t-n5-2-2"></a>
### T-N5.2.2 Stub, fake y mock

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N5.5 (E) · EJ-N1.13 (AC, guía 1: ver [T-N1.5.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** A elegir qué se pone en lugar de un colaborador que la prueba no quiere ejercitar, a nombrar esa pieza por lo que hace (stub, fake, spy o mock), y a reconocer lo que no conviene reemplazar.

**Qué se necesita.** [T-N5.2.1](#t-n5-2-1), y el caso de uso `AltaDeTramo` con sus tres puertos y sus pruebas, de la guía 1 ([T-N1.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2) y [T-N1.5.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3)).

El alta de un tramo no puede decidir sola: pregunta si la ruta existe y si el código está libre, guarda y confirma. Para probar esas reglas sin base, la guía 1 le pasó al caso de uso tres clases escritas en el proyecto de pruebas, y dijo que elegir entre ellas era tarea de esta guía. Esta sección les pone nombre. Cada una hace un trabajo distinto: una contesta lo que se le pide, otra funciona de verdad pero atajando, y otra anota lo que le pasó para que la prueba lo pregunte después. El nombre no es un detalle: dice sobre qué afirma la prueba, y quien la lee sabe qué está verificando. La sección termina con lo que no se reemplaza nunca: lo que se está probando, y lo que vive en la base.

#### 2. Definición

**¿Qué pongo en lugar de un colaborador que no quiero ejercitar?**

**Respuesta: un doble de prueba, un objeto que lo reemplaza durante la prueba y que la prueba controla.**

Resuelve dos cosas. Deja probar la regla del caso de uso sin levantar lo que el colaborador real necesita, como la base. Y deja elegir qué responde el colaborador, para llevar la regla a cada uno de sus lados. El nombre viene de Gerard Meszaros: «Meszaros uses the term Test Double as the generic term for any kind of pretend object», como lo cuenta Martin Fowler en *Mocks Aren't Stubs* (en adelante, Fowler). Sin una costura no hay doble: el colaborador tiene que llegar desde afuera, por una interfaz recibida en el constructor (`TUA` §1, «Costura»), que es lo que la guía 1 armó con los puertos ([U-N1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3)). **Qué no es:** un sustituto de la base para lo que vive en la base. El código único o la clave foránea los hace cumplir PostgreSQL, y un doble del repositorio responde lo que la prueba le dice, no lo que la base haría: eso se prueba contra la base real, en [U-N5.4](#u-n5-4). Tampoco es un colaborador real configurado para la prueba, como una base SQLite en un archivo: eso es una integración chica (`TUA` §4.2).

Fowler resume las cinco clases de Meszaros. Cada una es un bloque de abajo; el dummy, el que «passed around but never actually used», sólo rellena un parámetro que el caso no toca, y no se trata aparte (Fowler).

**¿Qué reemplazo alcanza cuando la prueba sólo necesita que el colaborador conteste algo fijo?**

**Respuesta: un stub, que devuelve respuestas preparadas y no hace nada más.**

En palabras de Fowler, los stubs «provide canned answers to calls made during the test». Resuelve controlar lo que el colaborador responde: que la ruta `RN9999` exista y la `RN1234` no, sin una tabla de rutas. **Qué no es:** un fake. El stub no trabaja: no guarda, no busca, no recuerda; si se le agrega un dato, no lo ve después. Tampoco es un mock: la prueba no le pregunta nada al stub; afirma sobre el resultado del sistema bajo prueba (`TUA` §5.2).

**¿Qué reemplazo hace falta cuando el colaborador tiene que funcionar de verdad, pero sin lo caro?**

**Respuesta: un fake, una implementación que funciona pero ataja.**

Fowler: los fakes «actually have working implementations, but usually take some shortcut». El atajo típico es la lista en memoria en lugar de la tabla. Resuelve las reglas que dependen de lo que se hizo antes en la misma prueba: si se guardó un tramo con `RN99990020`, el segundo alta con el mismo código tiene que encontrarlo. **Qué no es:** una base en memoria. El fake no simula SQL ni transacciones: implementa sólo lo que el puerto promete. Y no es el proveedor *in-memory* de EF Core, que el equipo de EF Core desaconseja como doble de la base (`PAN` §5.1).

**¿Qué reemplazo deja preguntar, al final, qué le pidió el sistema bajo prueba?**

**Respuesta: un spy, que contesta como un stub y además anota cómo lo llamaron.**

Fowler: los spies son «stubs that also record some information based on how they were called». Resuelve las reglas cuya promesa es una llamada: «confirma una sola vez», «vuelve a la lista». La prueba actúa, y después le pregunta al spy cuántas veces lo llamaron. **Qué no es:** un mock. El spy no sabe de antemano qué tiene que pasar; anota, y la afirmación la escribe la prueba.

**¿Qué reemplazo trae escrito de antemano lo que el sistema bajo prueba tiene que pedirle, y falla si no lo pide?**

**Respuesta: un mock, un objeto programado con expectativas.**

Fowler: los mocks son «objects pre-programmed with expectations». Es el único que verifica el comportamiento y no el estado: «Of these kinds of doubles, only mocks insist upon behavior verification. The other doubles can, and usually do, use state verification» (Fowler). Resuelve las reglas donde importa el orden de las llamadas o que algo no se llame. Se arma casi siempre con una biblioteca; en .NET, Moq, NSubstitute y FakeItEasy son las más usadas (`TUA` §5.1). **Qué no es:** cualquier doble. «Mock» se usa en el habla para todos, y eso confunde: Microsoft llama *fake* a cualquier doble, *stub* al que no entra en el `Assert` y *mock* al que sí, y advierte que esa es la costumbre de .NET y que Fowler y Meszaros usan las palabras «more narrowly» (*Best practices*, «Unit testing terminology»). Esta guía usa las de Meszaros, en la versión de Fowler. Tampoco lo hace un mock la biblioteca con que se arma: «Un `Mock<T>` sobre el que no se hace `Verify` es un stub con otro nombre» (`PAN` §7.4).

**Cómo se elige.** Por lo que se va a afirmar: «Si se afirma sobre el SUT, alcanza un stub o un fake; si se afirma sobre el doble, es un spy o un mock» (`TUA` §5.2). `TUA` agrega cuándo conviene cada uno: el stub o el fake, «casi siempre», porque el estado «es lo que la persona vería»; el spy, «cuando la llamada *es* la promesa»; el mock, «cuando el orden o la ausencia importa» (`TUA` §5.2).

Una precisión que la regla necesita: «sobre el doble» quiere decir sobre cómo lo llamaron, no sobre lo que guarda. Fowler define la verificación de estado como la que decide «whether the exercised method worked correctly by examining the state of the SUT and its collaborators after the method was exercised» (Fowler, «Regular Tests»). Mirar qué quedó en la lista de un fake es mirar ese estado, y el fake sigue siendo un fake; contar cuántas veces se confirmó es mirar la llamada, y eso pide un spy.

```mermaid
flowchart TD
  A["¿Sobre qué afirma la prueba?"] -->|"sobre el estado que quedó: el del sistema bajo prueba o el que guarda el colaborador"| B{"¿El colaborador tiene que recordar lo que pasó en la prueba?"}
  B -->|"no: alcanzan respuestas fijas"| ST["stub"]
  B -->|"sí: funciona, pero en memoria"| FK["fake"]
  A -->|"sobre cómo se llamó al colaborador"| C{"¿La expectativa se escribe antes o se pregunta después?"}
  C -->|"se pregunta después"| SP["spy"]
  C -->|"antes, y falla solo si no se cumple"| MK["mock"]
  A -->|"el colaborador ni se usa"| DM["dummy"]
```

**Qué no se reemplaza.** «Lo que se está probando, y lo que se probaría mejor real» (`TUA` §5.3). Un doble del sistema bajo prueba deja una prueba que verifica el doble. Un doble del `DbSet` de EF Core para las consultas tampoco sirve: «properly mocking DbSet query functionality is not possible» (`TUA` §5.3, que cita a EF Core). Si la capa de datos se reemplaza, se reemplaza por la interfaz del repositorio, que EF Core llama «the only approach allowing the comprehensive and reliable stubbing/mocking of the data layer» (`PAN` §5.1).

El artefacto que deja esta sección, cada colaborador del alta con su doble nombrado y el motivo, es el que usa la pregunta siguiente: ¿se puede probar igual, sin host ni base, la regla de quién puede qué? ([T-N5.2.3](#t-n5-2-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | El alta del tramo pregunta afuera si la ruta existe y si el código está libre: un stub y un fake de sus puertos dejan probar esas reglas sin base | C4: la superficie no pide doble; es un dato de la entrada |
| E2 | El alta del bacheo se prueba con un fake del repositorio que ya tiene el tramo guardado: EJ-N4.11, `AltaDeBacheoHandlerTests.cs`, con `FakeTramoRepository` y `FakeBacheoRepository` y su `SALIDA.md` (guía 1, [T-N4.3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-3-1)) | — |
| E3 | No aplica: lo que escribe QGIS vive en la base, con la cuenta del técnico, y ningún doble lo reemplaza. Se prueba en [U-N5.4](#u-n5-4) | — |
| E4 | Las pruebas con dobles corren en cualquier computadora sin base; no reemplazan la prueba contra la base que levanta Docker Compose (la herramienta que arranca juntos, desde un archivo, los contenedores del caso) | — |
| E5 | No aplica en el compromiso: la app de campo se prueba en la guía 7 ([U-N13.7](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7)). La técnica, reemplazar la plataforma (navegación, avisos) con dobles, se ve en EJ-N5.5, abajo, y se retoma en [T-N5.5.3](#t-n5-5-3) | C2: cliente MAUI (la app de teléfono), fuera del compromiso |
| E6 | No aplica: la extensión opcional no tiene casos de uso en el compromiso | — |
| E7 | El plan de pruebas decide qué colaboradores van reales en cada nivel ([T-N5.7.1](#t-n5-7-1)) | — |

#### 4. Ejemplos concretos

**EJ-N1.13 (AC, guía 1: ver [T-N1.5.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3)).** Esta sección usa sus tres dobles para nombrarlos; el ejemplo completo, con sus seis campos, está en la guía 1. Dónde: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/`, con `SALIDA.md` (corrida del 2026-12-09, 03:27). Los tres archivos se escribieron en [T-N1.5.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3); aquí se clasifican:

| Clase del ejemplo | Qué hace | Qué es, según Meszaros | Por qué |
| --- | --- | --- | --- |
| `FakeConsultaDeRutas` | Contesta si una ruta existe mirando una lista fija que se le da al crearlo | **Stub** | Respuestas preparadas; la prueba nunca le pregunta nada |
| `FakeTramoRepository` | Guarda en una lista y busca en ella si un código ya existe | **Fake** | Funciona: el segundo alta con el mismo código encuentra el primero. El atajo es la lista |
| `FakeUnidadDeTrabajo` | Cuenta cuántas veces se confirmó | **Spy** | Anota cómo lo llamaron, y la prueba lo pregunta: `Assert.That(_unidadDeTrabajo.Confirmaciones, Is.EqualTo(1))` |

Los tres se llaman `Fake…`, como recomienda Microsoft para el nombre genérico (*Best practices*): el nombre de la clase no dice el papel, y el papel lo decide la prueba. Las pruebas también afirman sobre la lista del fake (`Assert.That(_repository.Guardados, Is.Empty)` en las de rechazo): eso es verificar el estado del colaborador, el de la definición de Fowler citada en «Cómo se elige», y por eso `FakeTramoRepository` sigue siendo un fake y no un spy. Ninguno es un mock en el sentido de Meszaros: ninguno trae escrito de antemano qué tiene que pasar. En el habla de Microsoft, en cambio, `FakeUnidadDeTrabajo` y `FakeTramoRepository` serían *mocks*, porque entran en un `Assert`.

Para verlos trabajar, desde la raíz del repositorio de guías:

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

y adentro, `dotnet build EJ-N1.13-Alta-De-Tramo.slnx` y después `dotnet test EJ-N1.13-Alta-De-Tramo.slnx --no-build`. La línea de las pruebas del caso de uso:

```text
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 60 ms - Tramos.Application.Tests.dll (net10.0)
```

Las órdenes de su falla provocada (se quita del handler la regla del código repetido) están en el paso 3 de esa `SALIDA.md`. Con la regla quitada, el fake guarda el segundo tramo sin quejarse, y falla `El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada` con `Expected: <Tramos.Domain.DomainException> But was: null`; las otras siete siguen en verde. El fake no protege la regla: sólo le da al caso de uso algo que funciona, y la regla tiene que estar en el handler.

**EJ-N5.5 (E).** Demuestra dobles de la plataforma en un cliente móvil: `FakeNavigationService` y `FakeAlertService`, dos clases de pocas líneas escritas a mano, sin biblioteca. Precondiciones: ninguna para leerlo. Resultado esperado: el mismo `FakeNavigationService` hace de spy y el `FakeAlertService` hace de stub, según la prueba. Dónde: Lab-E2E.WebBlazor (repositorio público), `tests/MovilidadUrbana.MAUI.Tests/TestEnvironment.cs`, líneas 55 a 71, revisión `59399ba` (último cambio del archivo, `946d023`); las pruebas que los usan, en `tests/MovilidadUrbana.MAUI.Tests/LocalidadEditorViewModelTests.cs`, misma revisión. Según el registro del laboratorio, sus 18 casos de ViewModel pasaron el 2026-09-12 (`PAN` §4.2; el mismo «18» está en el mensaje de `946d023`). No se volvió a correr, pero el recuento se puede contar en el código: en `59399ba`, los tres archivos de pruebas de `tests/MovilidadUrbana.MAUI.Tests/` declaran 18 `[Test]` (7 en `EncuestaViewModelTests.cs`, 6 en `LocalidadEditorViewModelTests.cs` y 5 en `LocalidadesViewModelTests.cs`; leídos con `git show`), los mismos que en la revisión anterior a `946d023`.

Cómo leerlo:
- **Spy.** `FakeNavigationService` anota cuántas veces se volvió atrás, en `GoBackCount`. La prueba del formulario inválido afirma `Assert.That(_entorno.Navegador.GoBackCount, Is.Zero)` (`LocalidadEditorViewModelTests.cs`, línea 27): la promesa es «no vuelve a la lista», y es una llamada que no ocurrió.
- **Stub.** `FakeAlertService` tiene `ConfirmResult`, que la prueba pone en `false` para que el diálogo de confirmación conteste «cancelar» (línea 83). La prueba afirma sobre la base, que sigue con dos localidades (línea 87), no sobre el aviso.
- **Lo que no se reemplaza.** `TestEnvironment` compone las capas reales sobre «un archivo SQLite propio del caso» (su comentario de clase): el servicio y el repositorio son los reales. Sólo se reemplaza la plataforma, que en la prueba no existe. Por eso esas pruebas no son unitarias en sentido estricto: «tocan un archivo» (`TUA` §4.2), y el laboratorio las llama por lo que son.

#### 5. Preguntas guía

- En EJ-N1.13, ¿qué pasaría con la prueba del código repetido si `FakeTramoRepository` fuera un stub que siempre contesta «el código no existe»? *Pista:* el bloque del fake en la parte 2 y el renglón de `FakeTramoRepository` en la tabla de la parte 4.
- ¿Qué doble usaste en tu prueba, y por qué no otro? Respondelo diciendo sobre qué afirma la prueba. *Pista:* «Cómo se elige», en la parte 2, y el diagrama.
- Te pasan una prueba donde cada colaborador es un mock de biblioteca con `Setup` para cada llamada, y la prueba sólo afirma el resultado del caso de uso. ¿Qué clase de doble hace falta en realidad, y qué se gana al cambiarlo? *Pista:* el bloque del stub en la parte 2 y la cita de `PAN` §7.4 en el «qué no es» del mock.
- Un compañero «prueba» el código único del tramo con un fake del repositorio. ¿Qué prueba, y qué no? *Pista:* el «qué no es» del doble, en la parte 2, y la fila E3 de la parte 3.
- ¿Cuándo no aplica? Cuando la regla no tiene colaboradores, y la prueba es la pura de [T-N5.2.1](#t-n5-2-1); cuando lo que se quiere saber es lo que hace la base o el host HTTP, y la prueba es de integración ([U-N5.3](#u-n5-3), [U-N5.4](#u-n5-4)). *Pista:* la fila Aplicación de la tabla de `PAN` §4.2, que da las dos salidas.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `MockTramoRepository`, que nunca entra en un `Assert` | El nombre y el papel coinciden con lo que la prueba afirma; si es un stub, se lo llama así o se lo llama `Fake…` y se dice su papel |
| Un mock de biblioteca con veinte `Setup` para una interfaz de la que la prueba usa un método | Un fake o un stub a mano de diez líneas, que se lee entero en la prueba (`TUA` §5.1) |
| El doble del repositorio «prueba» el código único | El código único se prueba contra la base real ([U-N5.4](#u-n5-4)); el doble sólo prueba que el caso de uso pregunta |
| Doblar el caso de uso en la prueba del caso de uso | Se doblan sus colaboradores; el sistema bajo prueba va real |
| La prueba afirma que se llamó a `AddAsync` y nada más | Afirma el resultado (qué quedó guardado, qué se devolvió) y, si la promesa es una llamada, cuántas veces |

**Antipatrones.** Llamar «mock» a todo; afirmar sobre las llamadas cuando lo que importa es el resultado, y atar la prueba a cómo está escrito el código; doblar `DbSet`; doblar todo «para que sea unitaria» y perder la única verificación de las consultas (`TUA` §4.2); un fake con lógica propia tan larga que necesita sus propias pruebas.

**Puntos clave.**
- Un doble reemplaza a un colaborador; se elige por lo que la prueba va a afirmar.
- Stub: respuestas fijas. Fake: funciona, atajando. Spy: anota y se le pregunta. Mock: trae la expectativa escrita.
- Lo que se prueba y lo que vive en la base no se doblan.
- El nombre de la clase no decide su papel: lo decide la prueba.

#### 7. Anexo

Plantilla comentada para elegir y declarar un doble, en el proyecto de pruebas:

```csharp
// ¿Qué puerto reemplaza? (la interfaz que el sistema bajo prueba recibe por constructor)
// ¿Sobre qué afirma la prueba: el resultado del sistema bajo prueba, o lo que se le pidió a este doble?
// ¿Qué clase es, entonces: stub, fake, spy o mock? Decilo en el comentario de la clase.
public class Fake<Puerto> : I<Puerto>
{
    // Stub: ¿qué respuestas fijas necesita el caso?
    // Fake: ¿qué guarda, y dónde (una lista)?
    // Spy: ¿qué anota de cada llamada, y qué propiedad lo expone?
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Puerto | ¿Qué interfaz del caso de uso reemplaza, y por qué no se usa la real en esta prueba? |
| Papel | ¿La prueba afirma sobre el sistema bajo prueba o sobre el doble? |
| Respuestas | ¿Qué contesta, y quién se lo fija: el constructor o la prueba? |
| Registro | Si es spy, ¿qué anota, y qué prueba lo pregunta? |
| Lo que no hace | ¿Qué regla de la base no simula, y en qué prueba de integración se cubre? |

**Lista de verificación.**
- [ ] Cada doble reemplaza un puerto recibido por constructor, no el sistema bajo prueba.
- [ ] El comentario de la clase dice su papel (stub, fake, spy o mock).
- [ ] Ninguna regla que vive en la base se da por probada con un doble.
- [ ] Si el doble es un spy o un mock, la llamada que verifica es la promesa de la regla.
- [ ] El doble se lee entero; si necesita pruebas propias, sobra.

**Fuentes.** Fowler, M., [*Mocks Aren't Stubs*](https://martinfowler.com/articles/mocksArentStubs.html), secciones «Regular Tests» y «The Difference Between Mocks and Stubs», consultado el 2026-12-09. Microsoft Learn, [*Best practices for writing unit tests*](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices), «Unit testing terminology», consultada el 2026-12-09. [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público), revisión `82b2fe1`: `TUA` §1, §4.2, §5.1, §5.2 y §5.3; `PAN` §4.2, §5.1 y §7.4; consultados el 2026-12-09. [Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor) (repositorio público), revisión `59399ba`: `tests/MovilidadUrbana.MAUI.Tests/TestEnvironment.cs` y `LocalidadEditorViewModelTests.cs`, consultados el 2026-12-09. Repositorio de guías: `Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/AltaDeBacheoHandlerTests.cs`, con su `SALIDA.md` (2026-12-09).

<a id="t-n5-2-3"></a>
### T-N5.2.3 Unitarias de autorización

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: ninguno propio (A CONSTRUIR) · EJ-N3.12 (AC, guía 1: ver [T-N3.4.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-4-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A separar, en una regla de permisos, la decisión («esta cuenta puede, con este recurso») de todo lo que la rodea (el host HTTP, la sesión, la base), para probarla como una regla más.

**Qué se necesita.** [T-N5.2.1](#t-n5-2-1) y [T-N5.2.2](#t-n5-2-2); la matriz nivel × operación y las políticas por nivel de la guía 1 ([U-N3.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4)).

El Plan de Trabajo de la PPS pide, en la tarea 8, «unitarias de reglas y autorización». Las de reglas son las de las dos secciones anteriores. Las de autorización tienen un problema: en ASP.NET Core la decisión de permisos vive en el borde, junto al host y a la sesión, y la cadena de la guía 1 la prueba entera, con la aplicación levantada y la base. Esta sección muestra qué parte de esa decisión es una regla con entrada y salida, y por lo tanto se puede probar sin host ni base. El ejemplo de esta guía está A CONSTRUIR; la sección dice qué tiene que demostrar y con qué se compara.

#### 2. Definición

**Pregunta: la de [T-N5.2.1](#t-n5-2-1)**, aplicada a la regla de quién puede qué: ¿qué prueba ve fallar una sola regla de permisos con sólo darle una entrada y mirar la salida, sin base ni pantalla?

**Respuesta: la unitaria de autorización, que le da a la regla una cuenta y un recurso y mira si la deja pasar.**

Resuelve el lugar exacto del error de permisos. Si una cuenta de carga de la zona 1 puede dar de alta en una ruta de la zona 2, la prueba que entra por HTTP lo ve como un 201 que debió ser 403, pero no dice si falló la regla, la configuración de la política o la lectura del recurso. La unitaria mira sólo la regla. En ASP.NET Core la regla con lógica propia se escribe en un manejador de autorización, que recibe un `AuthorizationHandlerContext`: el objeto que «contains authorization information used by IAuthorizationHandler» (Microsoft Learn, API de ASP.NET Core 10.0). Se construye con los requisitos, el usuario (`ClaimsPrincipal`, la cuenta con sus reclamos, como el nivel y la zona) y el recurso; el manejador marca el requisito con `Succeed`, y la propiedad `HasSucceeded` es el «flag indicating whether the current authorization processing has succeeded» (misma página). Esa es la entrada y la salida: una cuenta y un recurso, y verdadero o falso.

**Qué no es:** la prueba de la matriz nivel × operación por HTTP. Esa prueba entra como un cliente, con la aplicación levantada en el proceso y la base, y responde si el endpoint devuelve 403; es de [U-N5.3](#u-n5-3). Tampoco es la prueba de las cuentas de la base, la de la aplicación, la del técnico y la de consulta, que la base hace cumplir y se prueban en [U-N5.4](#u-n5-4). Y no toda la autorización es una regla con lógica: las políticas por nivel de la guía 1 se declaran en la configuración ([T-N3.4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-4-3)), y lo que hay que probar de ellas es que estén aplicadas al endpoint, que es una pregunta de integración. Es criterio de esta guía: la unitaria de autorización va donde hay una decisión escrita en código, como un manejador.

**Una regla con entrada y salida, como la del tramo.** La misma pregunta de [T-N5.2.1](#t-n5-2-1) vale aquí: ¿cuál es la entrada más chica que pone a la regla en cada lado? Para una regla de zona, la cuenta de la zona del recurso, la de otra zona, la cuenta sin zona y la que pasa por otra rama de la condición. En `MismaZonaHandler` esa rama es el administrador, que no tiene zona y pasa por su rol (`MismaZona.cs`): «sin zona» pasa siendo nivel 4 y queda afuera siendo nivel 2 (los niveles de cuenta del caso: 2, carga; 4, administrador; [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) (EJ-N3.12, `SALIDA.md`, paso 5). Y la misma prueba vista en rojo: se rompe la condición del manejador y tiene que fallar la prueba del lado que cuida. La regla de dependencia ubica el manejador en la API, la capa de afuera ([T-N3.4.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-4-4)); que sea de afuera no le impide tener una unitaria, porque el manejador no pide base ni host: pide un contexto que la prueba arma.

El artefacto que deja esta sección es la lista de reglas de permisos del caso que tienen lógica propia, cada una con los casos de sus dos lados. Es lo que usa la pregunta del capítulo siguiente: ¿cómo se prueba el endpoint entero, con sus políticas y sus 403, sin red? ([U-N5.3](#u-n5-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La consulta (nivel 1) no da de alta y la carga (nivel 2) sí: la regla está en la matriz del caso; si se escribe como manejador, tiene su unitaria | C3: el compromiso construye los niveles 1 y 2 |
| E2 | La misma matriz para el bacheo; cada operación nueva suma sus casos | — |
| E3 | No aplica: la cuenta del técnico es una cuenta de la base, y sus límites los prueba [U-N5.4](#u-n5-4) | — |
| E4 | La unitaria corre sin base ni host, en cualquier computadora | — |
| E5, E6 | No aplica: la extensión opcional no tiene reglas de permisos en el compromiso | — |
| E7 | La matriz nivel × operación da, desde el principio, la lista de casos de permisos: una fila por nivel y operación | — |

#### 4. Ejemplos concretos

**Ejemplo propio: A CONSTRUIR.** Lo que tiene que demostrar: la regla de un manejador de autorización, probada con un contexto armado en la prueba, en verde por sus dos lados y vista en rojo con la condición rota, sin host ni base. Ningún ejemplo de las fuentes leídas lo trae, y por eso esta sección no muestra código: su forma y su salida quedan SIN VERIFICAR hasta que se construya y se corra.

Qué se buscó para afirmarlo. En la guía de pruebas del laboratorio, `grep -rli 'autoriz'` sobre `Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/` de Lab-Documentos, revisión `82b2fe1`, la última que cambia esa carpeta, no encuentra ningún archivo; tampoco `authoriz`, en esa carpeta ni en `tests/` de Lab-E2E.WebBlazor. En la cadena de la guía 1, los proyectos de prueba de EJ-N3.11, EJ-N3.12, EJ-N3.15 y EJ-N3.16 se listaron con `find -name '*Tests.cs'`, y se buscó `AuthorizationHandlerContext` en todo `Ejemplos/`. Las pruebas de autorización que aparecen levantan la aplicación en el proceso, con base (`MatrizNivelPorOperacionTests`, `AutorizacionPorRecursoTests`, marcadas `[Category("Base")]`) o sin base pero con el host (`SeguroPorDefectoTests`, con `WebApplicationFactory`). Ninguna construye un contexto de autorización a mano.

**EJ-N3.12 (AC, guía 1: ver [T-N3.4.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-4-4)).** Es el contraste: la regla de zona probada entera, por HTTP y con base. Demuestra que una cuenta de carga sólo da de alta tramos en las rutas de su zona; la regla es ILUSTRATIVA, porque el caso de estudio no la tiene. Precondiciones: las de su `README.md`, que remite a EJ-N3.9: el contenedor del SDK y la base PostGIS levantada, con la cadena de conexión de pruebas en una variable de entorno. Resultado esperado: seis pruebas en verde, entre ellas `Alta_en_una_ruta_de_otra_zona_403_sin_escribir`; con la falla provocada (la acción pregunta y no hace caso de la respuesta), 2 de 6 en rojo. Dónde: `Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/`, con `SALIDA.md` (2026-12-09). El manejador está en `src/EJ-N3.12.Tramos.WebAPI/Autorizacion/MismaZona.cs`: `MismaZonaHandler` deja pasar al administrador o a la cuenta cuyo reclamo «zona» coincide con la zona del recurso. Es el candidato natural para la unitaria A CONSTRUIR: su entrada es una cuenta y una `ZonaDelRecurso`, y su salida, si el requisito quedó marcado.

La orden que corre sus pruebas de autorización, tomada de su `SALIDA.md` (paso 5; dentro del contenedor del SDK, con la base levantada y la solución ya compilada en el paso 1):

```bash
dotnet test tests/EJ-N3.12.Tramos.WebAPI.Tests --no-build --filter FullyQualifiedName~AutorizacionPorRecursoTests --logger "console;verbosity=normal"
```

Cuando se construya la unitaria, la comparación con esta salida es la lección: cada prueba ve en rojo una rotura distinta. La falla provocada de EJ-N3.12 quita de la acción el `return Forbid();` (su `SALIDA.md`, paso 6): el manejador sigue diciendo que no, y una unitaria de `MismaZonaHandler` quedaría en verde. Sólo la prueba por HTTP ve la acción que no hace caso. La unitaria ve la otra rotura, la condición del manejador, y dice cuál fue sin levantar nada.

#### 5. Preguntas guía

- De las reglas de permisos del caso, ¿cuáles son una decisión escrita en código y cuáles una configuración? *Pista:* el tercer «qué no es» de la parte 2 y la matriz de `Caso-De-Estudio.md` §6.
- Para `MismaZonaHandler`, ¿qué cuentas pondrías en la entrada, y qué salida esperás de cada una? *Pista:* «Una regla con entrada y salida», en la parte 2, y el comentario de clase de `MismaZona.cs`.
- Si la unitaria del manejador está en verde y la prueba por HTTP de EJ-N3.12 da 201 donde esperaba 403, ¿dónde buscás el error? *Pista:* el primer «qué no es» de la parte 2 (lo que la prueba por HTTP mira y la unitaria no) y el párrafo que sigue a la orden de EJ-N3.12 en la parte 4.
- ¿Cuándo no aplica? Cuando la autorización es sólo una política declarada sobre el endpoint, sin lógica propia: ahí la pregunta es si está aplicada, y se responde en proceso. *Pista:* [U-N5.3](#u-n5-3) y la matriz 200 y 403.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La autorización está probada» porque el endpoint da 403 a una cuenta | La regla con lógica tiene su unitaria por los dos lados, y el endpoint tiene su prueba en proceso: cada una dice algo distinto |
| Una unitaria que arma una política por nivel y prueba que la política existe | La configuración se prueba aplicada, en proceso; la unitaria va donde hay una decisión |
| Probar el manejador sólo con la cuenta que pasa | La que pasa, la que no, la que no tiene el dato (sin zona) y la que pasa por otra rama (el administrador) |

**Antipatrones.** Levantar la aplicación entera para probar una condición de una línea; probar los permisos sólo desde la pantalla, que esconde los botones pero no impide la llamada; dar por probada la regla de zona con un doble del servicio de autorización que siempre dice «sí».

**Puntos clave.**
- La decisión de permisos con lógica propia es una regla con entrada (cuenta y recurso) y salida (pasa o no), y se prueba como tal.
- La matriz por HTTP y las cuentas de la base son otras pruebas, en [U-N5.3](#u-n5-3) y [U-N5.4](#u-n5-4).
- El ejemplo propio está A CONSTRUIR: hasta entonces, la regla de zona se ve probada sólo por HTTP, en EJ-N3.12.

#### 7. Anexo

Lista de casos de una regla de permisos, para completar por regla (comentada; no tiene archivo propio):

| Campo | Pregunta que lo completa |
| --- | --- |
| Regla | ¿Qué decide, en una frase, y en qué manejador está escrita? |
| Entrada | ¿Qué reclamos de la cuenta y qué dato del recurso mira? |
| Lado que pasa | ¿Qué cuenta y qué recurso la dejan pasar? |
| Lado que no pasa | ¿Qué cuenta, con qué recurso, tiene que quedar afuera? |
| Dato que falta | ¿Qué pasa si la cuenta no trae el reclamo? |
| Vista en rojo | ¿Qué cambio de la condición pone en rojo el lado que no pasa? |
| Prueba en proceso | ¿Qué prueba de [U-N5.3](#u-n5-3) cubre el mismo permiso desde el endpoint? |

**Lista de verificación.**
- [ ] Cada regla de permisos con lógica propia tiene sus casos por los dos lados y el del dato que falta.
- [ ] La unitaria no levanta host ni base: arma el contexto con la cuenta y el recurso.
- [ ] Se vio en rojo con la condición rota.
- [ ] Las políticas declaradas tienen su prueba en proceso, no una unitaria.

**Fuentes.** Microsoft Learn, [*AuthorizationHandlerContext Class*](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authorization.authorizationhandlercontext) (API de ASP.NET Core, actualizada el 2026-04-15), consultada el 2026-12-09. Repositorio de guías: `Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/SALIDA.md` y `src/EJ-N3.12.Tramos.WebAPI/Autorizacion/MismaZona.cs` (2026-12-09); `01-Marco-De-Referencia/Caso-De-Estudio.md`, §6. [Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos) (repositorio público), revisión `82b2fe1`, `Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/`, y [Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor) (repositorio público), `tests/`, revisión `59399ba`, consultados el 2026-12-09.

<a id="u-n5-3"></a>
## U-N5.3 Integración en proceso de la API

Marca PPS: esencial (punto 3 de la [definición de terminado](#t-n5-6-3) del Plan de Trabajo de la PPS: la regla, «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla»)

**De qué va.** En [U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) la API del tramo ya responde 201 al alta válida, 400 al pedido mal formado y 422 a la regla del alta que no se cumple; falta comprobarlo en cada cambio, sin navegador, sin levantar el programa a mano y sin red. Esta unidad enseña a levantar la API entera dentro del proceso de la prueba y a hablarle como un cliente, con pedidos HTTP que viajan por memoria. Se recorre en dos pasos del caso de estudio: el alta, con su 201 y su 400 (incremento I2), y la matriz nivel × operación, con su 200 y su 403, cuando la API ya tiene niveles (incremento I4; los incrementos I0 a I7 están en la [sección 5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos) del marco de referencia).

**Para quién.** Quien construye o revisa un endpoint de la API: el practicante de cualquiera de los tres perfiles del Plan, porque el punto 3 de la definición de terminado vale para toda historia que se expone en la API. Sirve al alta del tramo (escenario E1) y del bacheo (E2). Los escenarios E1 a E7 y los contextos C1 a C5 están definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); las cuentas del caso, consulta (nivel 1) y carga (nivel 2), en su [sección 4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores).

**Qué deja.** Escribir una prueba que levanta la API dentro del proceso, le manda el alta y comprueba el código, los encabezados y el cuerpo de la respuesta: 201 con `Location` para el alta válida y 400 para el pedido mal formado, cada una vista en rojo una vez con una falla provocada. Después, leer la matriz nivel × operación como un conjunto de pruebas en proceso, una por celda. Se comprueba con la evaluación que pide el temario para esta unidad, «201 y 400 con falla provocada», y con el punto 3 de la definición de terminado del Plan de Trabajo de la PPS.

**Qué hay que saber antes.**
- [U-N5.2](#u-n5-2) (esta guía): la prueba unitaria, el doble y por qué una prueba que nunca se vio en rojo no demostró nada.
- [T-N5.1.2](#t-n5-1-2) (esta guía): los tres niveles de prueba; esta unidad es el nivel del medio.
- [U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) (guía 1, la API como adaptador de entrada): el controlador del alta, `Program.cs` y qué responde cada pedido. Allí está la tabla de códigos (201, 400, 422, 404, 405) de [T-N3.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-3).
- [U-N3.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4) (guía 1, la autorización por niveles): las políticas y las pruebas de la matriz, que el segundo paso usa.
- La historia HC-2 (dar de alta un tramo) y la matriz nivel × operación se dan hechas en el [Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias) y [§6](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-matriz); escribir historias se aprende en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).
- Se da por sabido: levantar un contenedor con `docker run` y abrir una terminal adentro; se enseña en el complemento de Entorno, [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2).

**Temas.** [T-N5.3.1 `WebApplicationFactory`](#t-n5-3-1)

<a id="t-n5-3-1"></a>
### T-N5.3.1 `WebApplicationFactory`

Marca PPS: esencial (definición de terminado, punto 3) · Escenarios: E1, E2 · Ejemplos: EJ-N5.2 (E, Lab-E2E.WebBlazor, revisión `59399ba`: el mecanismo, sobre SQLite); EJ-N3.3 (AC, guía 1: ver [T-N3.1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-2)); EJ-N3.16 (AC, guía 1: ver [T-N3.1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-5)); EJ-N3.15 (AC, guía 1: ver [T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1)); EJ-N3.11 (AC, guía 1: ver [T-N3.4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A levantar la API del tramo entera dentro de la prueba, con una clase de la plataforma, y a comprobar lo que responde a un pedido HTTP sin abrir un puerto ni un navegador. A elegir con qué base corre esa API y a ver la prueba en rojo una vez.

**Qué se necesita.** La API del tramo de la guía 1 (la carpeta de EJ-N3.3), el SDK de .NET 10 que fija `global.json` (10.0.403), un motor de contenedores para la base y [U-N5.2](#u-n5-2).

Una prueba unitaria llama a un método; una prueba de punta a punta (E2E) abre un navegador y entra por donde entra la persona. Entre las dos está la prueba de integración en proceso: arranca el programa de la API con su `Program.cs` dentro del proceso de la prueba, le da un cliente HTTP que habla por memoria y deja que el pedido recorra todo lo que recorrería en producción, el enlace del JSON, la validación del contrato, el controlador, el caso de uso y la base. Lo que comprueba es lo que ve un cliente de la API: un código, unos encabezados y un cuerpo. En .NET la clase que hace ese trabajo es `WebApplicationFactory`, del paquete `Microsoft.AspNetCore.Mvc.Testing`. El sistema bajo prueba ([T-N5.1.2](#t-n5-1-2)) es aquí la API entera; por eso la prueba es más lenta que una unitaria, y por eso alcanza a ver lo que una unitaria no ve: que las piezas encajan.

#### 2. Definición

**¿Cómo entro como un cliente, pero sin red?**

**Respuesta: con una prueba de integración en proceso: la API entera arranca dentro del proceso de la prueba y recibe los pedidos por memoria.**

Resuelve el punto 3 de la definición de terminado: la regla, «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla». Microsoft la describe así: «Integration tests confirm that two or more app components work together to produce an expected result, possibly including every component required to fully process a request» (Microsoft Learn, *Integration tests in ASP.NET Core*, `MS-IT` en adelante). La guía de pruebas del laboratorio Lab-Documentos lo dice en una línea: es la integración que «entra por el código» y no por la red (`PAN` §3.3). **Qué no es:** una prueba E2E. Las dos pueden usar una base real; lo que cambia es el camino de entrada: «la base es real, el camino de entrada no» (`PAN` §3.3). La E2E arranca el programa como un proceso aparte y entra por el navegador ([T-N5.5.1](#t-n5-5-1)). Tampoco es la prueba unitaria del controlador: el controlador solo no sabe si `Program.cs` lo registró, si el JSON se enlaza o si la validación del contrato corre antes de la acción.

**¿Qué pieza arranca el programa de la API dentro de la prueba y le entrega un cliente HTTP que no sale a la red?**

**Respuesta: `WebApplicationFactory<Program>`, del paquete `Microsoft.AspNetCore.Mvc.Testing`: arranca el `Program.cs` de la API sobre un servidor en memoria y su `CreateClient()` devuelve el cliente.**

Resuelve el arranque sin puerto: «`WebApplicationFactory<TEntryPoint>` is used to create a `TestServer` for the integration tests. `TEntryPoint` is the entry point class of the SUT, usually `Program.cs`» (`MS-IT`). `TestServer` es el servidor en memoria: en lugar de Kestrel, el servidor web que escucha un puerto, los pedidos llegan por una llamada de método. El cliente que se obtiene «automatically follows redirects and handles cookies» (`MS-IT`), lo que importa en el segundo paso, cuando la sesión viaja en una cookie. El proyecto de pruebas referencia al de la API y nombra su clase `Program`; en los ejemplos de esta guía, `Program.cs` no declara nada para eso, y la prueba compila (EJ-N3.3, paso 1 de su `SALIDA.md`). Lo resuelve la plataforma: «In .NET 10, a source generator is used to generate the public partial class Program declaration if the programmer didn't declare it explicitly» (Microsoft Learn, *What's new in ASP.NET Core in .NET 10*). Un tutorial anterior a .NET 10 pide sumar `public partial class Program { }` al final de `Program.cs`; aquí no hace falta. **Qué no es:** levantar la API con `dotnet run` y pegarle con `curl`. Eso es una corrida a mano, con un puerto y una persona que mira la respuesta; sirve para explorar, no para repetir en cada cambio. La guía 1 la usa en EJ-N3.2 para leer la API del laboratorio.

**¿Cómo hago que la API de la prueba use otra base, desde la propia prueba, sin tocar su código ni las variables de la aplicación?**

**Respuesta: dándole a la fábrica otra configuración antes de arrancar: `WithWebHostBuilder` con `UseSetting` para una prueba, o una clase propia que hereda de la fábrica y sobrescribe `ConfigureWebHost`.**

Resuelve que la prueba no toque la base de la aplicación y que cada corrida parta del mismo estado. Microsoft: «`WithWebHostBuilder` creates a new `WebApplicationFactory` with an `IWebHostBuilder` that is further customized by configuration» (`MS-IT`). La cadena de conexión es una entrada de configuración como cualquier otra: la prueba pisa la de la aplicación y la API no se entera. **Qué no es:** cambiar de motor para que la prueba sea más fácil. El ejemplo de Microsoft cambia la base por SQLite en memoria («the SQLite provider is the recommended choice for in-memory testing», `MS-IT`), y el laboratorio usa SQLite porque es su motor de producción: no hay reemplazo (`PAN` §5.2). En el caso de estudio el motor es PostgreSQL con PostGIS: SQLite sería un doble, un *fake*, y no respondería lo que sólo la base sabe ([U-N5.4](#u-n5-4)). Por eso, y porque el punto 3 de la definición de terminado pide, si escribe, «integración contra PostGIS», las pruebas de la API del caso corren contra el motor real, en un contenedor.

```mermaid
flowchart LR
  subgraph P[Proceso de la prueba]
    T[Prueba NUnit] -->|HttpClient<br/>por memoria| S[TestServer]
    S --> A[Program.cs: validación,<br/>controlador, caso de uso]
  end
  A -->|cadena de las pruebas| B[(PostgreSQL con PostGIS<br/>en un contenedor)]
  N[Navegador o curl] -.->|red: no se usa aquí| K[Kestrel]
```

Un término de apoyo. **Código de estado:** el número de tres cifras con que la API responde; en el caso, 201 es «creado», 400 «el pedido no tiene la forma del contrato», 422 «el pedido tiene forma, pero rompe una regla del alta», 403 «identificado, sin permiso» y 401 «sin identificar» ([Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias) y [§6](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-matriz); la tabla completa es de [T-N3.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-3)). La **falla provocada** es la de [T-N5.2.1](#t-n5-2-1): un cambio hecho a propósito para ver la prueba en rojo una vez.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo y su consulta, probadas como las ve un cliente: 201 con `Location`, 400 sin llegar a la acción, 422 de las reglas del alta, 200 de la consulta; después, 403 para la cuenta de consulta | C3 (alcance): el 201 y el 400 entran en I2; la matriz, con el 403, en I4, cuando hay niveles. C4 (superficie): la superficie fuera del catálogo es un 400 del contrato |
| E2 | El mismo mecanismo para el alta del bacheo: el pedido que no respeta el diccionario da 400 o 422 según sea forma o regla | Los ejemplos de esta guía todavía no publican el endpoint del bacheo (EJ-N3.15, `SALIDA.md`, «Lo que no se midió aquí»): su prueba en proceso queda para cuando exista |
| E3 | No aplica: el técnico de QGIS entra a la base, no a la API (`Caso-De-Estudio.md` §6, «Lo que la matriz no cubre») | Lo prueba [U-N5.4](#u-n5-4), contra la base |
| E4 | No aplica como demostración: la prueba en proceso no muestra que el sistema levanta desde cero en otra computadora; eso lo hace el sistema con Compose (complemento de Entorno, [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)) | La base de estas pruebas sí corre en un contenedor, y nada más |
| E5, E6 | No aplica: son la extensión opcional sin conexión (cliente MAUI, contexto C2) y la revisión en oficina | La prueba del cliente móvil es de [T-N5.5.3](#t-n5-5-3) |
| E7 | No aplica: va antes del código | El criterio de HC-2 que esta prueba demuestra sale de [U-N5.6](#u-n5-6) |

En C1 (el método) la prueba es la misma; cambia de dónde sale el caso: de los criterios de la historia en el desarrollo tradicional, o de la matriz criterio → prueba de la spec en SDD ([U-N5.6](#u-n5-6); la guía 5, [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

El paso del caso conducido es el alta del tramo de la historia HC-2. Primero el alta en proceso, con su 201 y su 400; después la matriz, con su 200 y su 403. Entra la API de la guía 1; sale una prueba que la guía 1 ya corrió en cada paso y que la guía 5 vuelve a usar para verificar contra la spec.

**EJ-N5.2 (E).** Demuestra el mecanismo en el laboratorio Lab-E2E.WebBlazor: una fábrica propia, `ApiWebApplicationFactory`, que hereda de `WebApplicationFactory<Program>`, sobrescribe `ConfigureWebHost` y apunta la cadena de conexión a un archivo SQLite nuevo por corrida (líneas 10 a 18), que borra al terminar (líneas 20 a 24); y la clase `LocalidadesTests`, que da de alta una localidad y espera 201 con `Location` (líneas 43 a 57) y manda campos inválidos y espera 400 con un error por campo (líneas 59 a 69). Precondiciones: el repositorio público `hdcm-dev/Lab-E2E.WebBlazor` en la revisión `59399ba`. Resultado esperado, registrado en el laboratorio (esta guía no lo volvió a correr): las pruebas de la API, 13 de 13 en verde (`evidencia/2026-09-12-capas-y-api/api-tests.log`, revisión `3b53d14`), y una falsificación, responder 200 en lugar de 201, que pone un caso en rojo (1 de 11, `api-falsificacion-201.log`, revisión `88e5caa`). Los dos registros son anteriores a la revisión `946d023`, que en las pruebas sólo cambia nombres (la fábrica se llamaba `FabricaDeApi`); de esa revisión el laboratorio deja el total en el mensaje del commit («49+13+18 unitarias/API/VM»), sin la salida de la corrida. Dónde: `tests/MovilidadUrbana.ApiWeb.Tests/ApiWebApplicationFactory.cs` y `LocalidadesTests.cs`, en `59399ba`. SQLite es aquí el motor del laboratorio, no un doble (`PAN` §5.2); para el caso, ver la tercera pregunta de la parte 2.

**EJ-N3.3 (AC, guía 1).** Demuestra la prueba en proceso del alta del tramo contra el motor real: 201 con `Location`, 400 al pedido que no tiene la forma del contrato, 422 a la regla del alta, sin escribir nada, y la falla provocada que la prueba ve aunque el programa compile. Precondiciones: la carpeta de la API del tramo, el SDK de la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403` y una base `postgis/postgis:18-3.7` en un contenedor; el paquete `Microsoft.AspNetCore.Mvc.Testing` 10.0.11 y NUnit 4.3.2, del `Directory.Packages.props` de la raíz. Resultado esperado, medido: las 15 pruebas de la API en verde (paso 6 de su `SALIDA.md`); con la falla provocada, 14 de 15 en rojo (paso 7). Dónde: `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/`, con su `SALIDA.md` (corrida del 2026-12-09), código en la revisión `b2428a1`. EJ-N3.16, el paso siguiente de la cadena, trae la misma `ApiConBase.cs` y el mismo `AltaYConsultaTests.cs`, salvo un comentario y una prueba de la consulta, y suma la compuerta del contrato de salida, con su propia falla provocada: la enseña [T-N3.1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-5).

**El proyecto de pruebas.** `tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj`, completo:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.WebAPI.Tests</RootNamespace>
    <AssemblyName>Tramos.WebAPI.Tests</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <!-- Las versiones salen del Directory.Packages.props de la raíz del repo. -->
  <ItemGroup>
    <!-- Mvc.Testing levanta la API dentro del proceso de la prueba (WebApplicationFactory): la guía 2 la enseña. -->
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="NUnit" />
    <PackageReference Include="NUnit3TestAdapter" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\EJ-N3.3.Tramos.WebAPI\EJ-N3.3.Tramos.WebAPI.csproj" />
  </ItemGroup>

</Project>
```

Cuatro cosas que importan aquí. Los `PackageReference` no llevan versión: la fija el `Directory.Packages.props` de la raíz, que reúne las versiones de todo el repositorio (`Microsoft.AspNetCore.Mvc.Testing` 10.0.11 y NUnit 4.3.2). `Microsoft.AspNetCore.Mvc.Testing` es el paquete que trae la fábrica. `RootNamespace` y `AssemblyName` le sacan al proyecto el prefijo del ejemplo: por eso la salida nombra `Tramos.WebAPI.Tests.dll`. Y la `ProjectReference` a la API es la que deja nombrar su `Program`; `<Using Include="NUnit.Framework" />` ahorra ese `using` en cada archivo de pruebas.

**La base de las pruebas de la API.** `tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/ApiConBase.cs`, completo (el de EJ-N3.16 es idéntico). Es el archivo que enseña este tema: cada clase de pruebas de la API hereda de él.

```csharp
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La API entera dentro del proceso de la prueba (WebApplicationFactory), contra PostgreSQL. Cada prueba parte de
/// la base del conjunto de ejemplo del caso: borrada, migrada y sembrada (zonas 1 y 2; rutas RN9999, RN9998 y
/// RH0001; tramos RN99990020 y RN99990030).
///
/// La conexión sale de la variable ConnectionStrings__TramosPruebas, propia de las pruebas, con «_api» al final del
/// nombre de la base: así no choca con las pruebas de Infrastructure, que usan la misma variable y pueden correr a
/// la vez. Se le pasa a la API como su cadena «Tramos», y la base de la aplicación no se toca aunque su variable
/// esté puesta. Sin la variable de las pruebas, quedan ignoradas, no fallan. Cada clase que hereda lleva la
/// categoría «Base».
/// </summary>
public abstract class ApiConBase
{
    public const string Variable = "ConnectionStrings__TramosPruebas";

    private string _conexion = "";
    private WebApplicationFactory<Program> _fabrica = null!;
    protected HttpClient Cliente { get; private set; } = null!;

    [OneTimeSetUp]
    public void LevantarLaApi()
    {
        var variable = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (variable == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");

        var cadena = new NpgsqlConnectionStringBuilder(variable);
        cadena.Database = (cadena.Database ?? cadena.Username) + "_api";
        _conexion = cadena.ConnectionString;

        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("ConnectionStrings:Tramos", _conexion);
            web.UseSetting("Logging:LogLevel:Microsoft.EntityFrameworkCore", "Warning");
        });
        Cliente = _fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Apagar()
    {
        Cliente?.Dispose();
        _fabrica?.Dispose();
    }

    [SetUp]
    public async Task BaseDelConjuntoDeEjemplo()
    {
        await using var ambito = _fabrica.Services.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();

        // La API de la prueba trabaja sobre la base de las pruebas, no sobre la de la aplicación.
        Assert.That(db.Database.GetDbConnection().Database,
            Is.EqualTo(new NpgsqlConnectionStringBuilder(_conexion).Database));

        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
        db.Rutas.AddRange(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));
        var tramos = ambito.ServiceProvider.GetRequiredService<ITramoRepository>();
        await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
        await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
        await db.SaveChangesAsync();
    }

    /// <summary>Cuántos tramos con ese código hay en la base, leído aparte de la API.</summary>
    protected async Task<int> TramosConCodigoAsync(string codigo)
    {
        await using var ambito = _fabrica.Services.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var valor = CodigoDeTramo.Crear(codigo);
        return await db.Tramos.CountAsync(t => t.Codigo == valor);
    }

    /// <summary>Un pedido HTTP: lo imprime, con la respuesta entera (estado, encabezados y cuerpo).</summary>
    protected async Task<(HttpStatusCode Estado, HttpResponseMessage Respuesta, string Cuerpo)> PedirAsync(
        HttpMethod metodo, string ruta, string? json = null)
    {
        using var pedido = new HttpRequestMessage(metodo, ruta);
        if (json is not null)
            pedido.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var respuesta = await Cliente.SendAsync(pedido);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();

        TestContext.Out.WriteLine($"> {metodo} {ruta}");
        if (json is not null)
            TestContext.Out.WriteLine($"> {json}");
        TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}");
        foreach (var (nombre, valores) in respuesta.Headers.Concat(respuesta.Content.Headers)
                     .Where(h => h.Key is "Location" or "Allow" or "Content-Type"))
            TestContext.Out.WriteLine($"< {nombre}: {string.Join(", ", valores)}");
        if (cuerpo != "")
            TestContext.Out.WriteLine($"< {cuerpo}");
        TestContext.Out.WriteLine("");

        return (respuesta.StatusCode, respuesta, cuerpo);
    }
}
```

Cómo se lee, de arriba abajo:
- **La fábrica** (`LevantarLaApi`): una sola vez por clase (`[OneTimeSetUp]`), crea la fábrica con `WithWebHostBuilder`, le pasa la cadena de las pruebas como la cadena `Tramos` de la aplicación y pide el cliente. La aplicación lee `Tramos` con `GetConnectionString("Tramos")` y no sabe que está dentro de una prueba (`src/EJ-N3.3.Tramos.WebAPI/Program.cs`, línea 9).
- **Sin variable, ignorada:** `Assert.Ignore` deja la prueba como `Skipped`, no en rojo. Es una decisión del ejemplo, para que las pruebas sin base corran en cualquier computadora; la parte 6 dice qué riesgo trae.
- **La base de cada prueba** (`BaseDelConjuntoDeEjemplo`): antes de cada prueba (`[SetUp]`) comprueba que la API apunta a la base de las pruebas, la borra, le aplica las migraciones y siembra el conjunto de ejemplo del caso (ILUSTRATIVO). La fábrica expone el contenedor de servicios de la API (`_fabrica.Services`): la prueba usa el mismo `TramosDbContext` que usa la API.
- **La lectura aparte** (`TramosConCodigoAsync`): cuenta en la base, sin pasar por la API, lo que quedó escrito. Así una prueba puede comprobar que un rechazo no escribió nada.
- **El pedido** (`PedirAsync`): manda el pedido por el cliente de la fábrica e imprime el pedido y la respuesta entera. Esa impresión es la salida que se ve abajo.

**Las pruebas del paso 1.** `tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs`, en la carpeta del ejemplo, tiene 15 pruebas; aquí van tres, las que muestra la salida de abajo, y el archivo entero está en esa ruta. Hereda de `ApiConBase`; cada prueba manda un pedido y espera el código que fija la historia HC-2, y las de un rechazo leen la base aparte para comprobar que no se escribió nada:

```csharp
using System.Net;
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// El alta (POST /api/tramos) y la consulta (GET /api/tramos/{id}) con cada código de respuesta: los criterios de
/// HC-2 del caso, los del diccionario de datos y los del contrato. El controlador no tiene reglas: los 422 salen del
/// dominio y del caso de uso, y los 400 del contrato de entrada, antes de llegar a la acción.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AltaYConsultaTests : ApiConBase
{
    private const string AltaValida =
        """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""";

    [Test]
    public async Task Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200()
    {
        var (estado, respuesta, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos", AltaValida);
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(cuerpo, Is.Empty);

        var (consulta, _, json) = await PedirAsync(HttpMethod.Get, respuesta.Headers.Location!.AbsolutePath);
        Assert.That(consulta, Is.EqualTo(HttpStatusCode.OK));

        // La consulta devuelve la entidad tal cual (a propósito; EJ-N3.16 lo corrige): los campos que salen.
        using var documento = JsonDocument.Parse(json);
        var campos = documento.RootElement.EnumerateObject().Select(p => $"{p.Name} ({p.Value.ValueKind})");
        TestContext.Out.WriteLine($"Campos publicados: {string.Join(", ", campos)}");
    }

    // … (el mismo código otra vez: 422)

    [Test]
    public async Task Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        Assert.That(cuerpo, Does.Contain("La ruta RN1234 no existe."));
        Assert.That(await TramosConCodigoAsync("RN12340010"), Is.Zero);
    }

    // … (seis pruebas más de 422: el formato del código, el destino, el rango, los decimales y, con dos casos, el código que falta)

    [Test]
    public async Task Falta_un_dato_400_sin_llegar_a_la_accion()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(cuerpo, Does.Contain("ProgresivaDestinoKm"));
    }

    // … (las de la superficie, el cuerpo que no es JSON, el 404 y el 405)
}
```

`[Category("Base")]` marca las pruebas que piden base, para poder correrlas aparte ([U-N5.8](#u-n5-8) decide qué categoría corre en cada integración). NUnit no corre pruebas en paralelo si nadie se lo pide («By default, tests are not parallel», documentación de NUnit, `[Parallelizable]`); `[NonParallelizable]` deja dicho que éstas no pueden, porque cada una borra la base. Lo que las separa de las pruebas de Infrastructure, que pueden correr a la vez, es la base con `_api` al final del nombre (`LevantarLaApi`, en `ApiConBase`).

**Para reproducirlo.** Desde la raíz del repositorio de guías, se abren dos contenedores: la base, sin puertos publicados y con los datos en memoria, y el SDK, en la red de la base (`SALIDA.md` de EJ-N3.3, «Qué se corrió»). La clave `guias` es la del contenedor de prueba, ILUSTRATIVA:

```bash
docker run -d --rm --name ej-n3-3-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-3-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Adentro del segundo:

```bash
dotnet build EJ-N3.3-Endpoints-Tramo.slnx
dotnet test EJ-N3.3-Endpoints-Tramo.slnx --no-build --filter "Category!=Base"
dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --no-build \
  --filter "Category=Base" --logger "console;verbosity=detailed"
```

Al terminar, `docker stop ej-n3-3-pg` desde otra terminal.

La segunda orden corre sin base: en la API pasan 2 pruebas (paso 3), las de `SuperficieTests.cs`; una de ellas, `Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI`, ya es una prueba en proceso, con `new WebApplicationFactory<Program>()` y un `GET /capas` que no toca la base. La tercera corre las 15 de `AltaYConsultaTests`. Resultado, medido (`SALIDA.md`, paso 6: tres de las quince, y `[…]` marca lo que se omite; el Id y el `traceId` cambian en cada corrida):

```text
  Passed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758
 
 > GET /api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"339a4822-24d6-4f86-b615-bbc4c239e758","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}
[…]
  Passed Falta_un_dato_400_sin_llegar_a_la_accion [164 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-1640e4303216d3d0560e8361c4350d0d-34dce35c52fc42bd-00"}
[…]
  Passed Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [467 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-ede8ea1cbb9e81584b269228446380c9-a850b8f9be26af1d-00"}
[…]
Test Run Successful.
Total tests: 15
     Passed: 15
```

Cuatro cosas que se leen en esa salida. El `Location` dice `http://localhost`: no hay puerto, porque no hay red. El 201 no viene con cuerpo: el alta devuelve sólo la dirección del tramo nuevo, y la consulta de esa dirección da el 200. El 400 llega en `application/problem+json`, el formato de error de HTTP que presenta [T-N3.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-3), con el campo que falta en `errors`, y lo da la validación del contrato antes de la acción; el 422 llega en el mismo formato, con la regla rota en `detail`. Y la consulta devuelve todavía la entidad tal cual (`"superficie":1`, el código como objeto): es el atajo que corrige EJ-N3.16.

**El 400 del alta, frente al 422.** La historia HC-2 lo fija así: «Una regla del alta responde 422, y la forma del pedido, 400» (`Caso-De-Estudio.md` §3.2). En `AltaYConsultaTests` se ve prueba por prueba: 400 por una progresiva que falta, por la superficie `Ripio`, por `pavimentada` en minúscula y por un JSON cortado; 422 por el código repetido, la ruta que no existe, el formato del código, las progresivas al revés, la progresiva fuera de rango, los decimales de más y el código vacío o ausente. Qué responde cada código y quién lo produce lo enseña [T-N3.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-3); aquí importa que la prueba en proceso ve los dos, porque el pedido recorre la validación del contrato y el caso de uso.

**La falla provocada: `Program.cs` sin `app.MapControllers()`** (EJ-N3.3, paso 7). Las órdenes, adentro del contenedor del SDK; la primera guarda una copia, y la última deshace el cambio:

```bash
cp src/EJ-N3.3.Tramos.WebAPI/Program.cs /tmp/Program.cs
sed -i '/app.MapControllers();/d' src/EJ-N3.3.Tramos.WebAPI/Program.cs
diff /tmp/Program.cs src/EJ-N3.3.Tramos.WebAPI/Program.cs
dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --filter "Category=Base"
cp /tmp/Program.cs src/EJ-N3.3.Tramos.WebAPI/Program.cs
```

Resultado, medido (el cambio, dos de las catorce pruebas en rojo y el total; `[…]` marca lo que se omite):

```text
31d30
< app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

  Failed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [1 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.Created))
  Expected: Created
  But was:  NotFound
[…]
  Failed Falta_un_dato_400_sin_llegar_a_la_accion [409 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound
[…]
Failed!  - Failed:    14, Passed:     1, Skipped:     0, Total:    15, Duration: 4 s - Tramos.WebAPI.Tests.dll (net10.0)
```

Compila y arranca, y cada pedido da 404: sólo pasa la prueba del Id inexistente, que esperaba 404. El compilador no lo ve; la prueba en proceso sí, porque recorre `Program.cs` entero.

**El límite de esta falla.** Sin `MapControllers` todo da 404, y cualquier prueba que espere otro código se pone roja: muestra que se mira el 201 y el 400, no que el 400 separe la forma de la regla. Esa frontera la pone a prueba otra falla de EJ-N3.3 (paso 12, salida en la revisión `b2428a1`): con `[Required]` en el código del contrato, el código vacío y el que falta dan 400 en lugar de 422, y las dos pruebas `Sin_codigo_422_lo_rechaza_el_caso_de_uso` se ponen rojas con `Expected: UnprocessableEntity` y `But was:  BadRequest`.

**La falla que pone en rojo sólo el 400: la progresiva de destino sin `[Required]`.** Es la falla del otro lado de la frontera: la forma del pedido deja de mirarse. Las órdenes, adentro del contenedor del SDK y en la carpeta de EJ-N3.3, como las de `MapControllers`; la última deshace el cambio:

```bash
cp src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs /tmp/AltaDeTramoRequest.cs
sed -i 's/^    \[Required\] decimal? ProgresivaDestinoKm);/    decimal? ProgresivaDestinoKm);/' src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs
diff /tmp/AltaDeTramoRequest.cs src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs
dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --filter "Category=Base" --logger "console;verbosity=detailed"
cp /tmp/AltaDeTramoRequest.cs src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs
```

Resultado, medido el 2026-12-09 (el cambio, la única prueba en rojo, su pedido y el total; `[…]` marca lo que se omite, y el `traceId` cambia en cada corrida):

```text
18c18
<     [Required] decimal? ProgresivaDestinoKm);
---
>     decimal? ProgresivaDestinoKm);
[…]
  Failed Falta_un_dato_400_sin_llegar_a_la_accion [108 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError
[…]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-686b74367901518e362c2fc4f01cb8e6-a808bf31f17f8e6a-00"}
[…]
Test Run Failed.
Total tests: 15
     Passed: 14
     Failed: 1
```

Con el contrato repuesto, la misma orden sin `--logger` da `Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15`. Se pone roja una sola prueba, la del 400, y las otras catorce siguen en verde: los 422 de las reglas y los 400 de la superficie no dependen de ese atributo. El rojo, además, no dice 422 sino 500. Según el código del controlador (la salida no muestra la excepción), sin el atributo el pedido entra a la acción, y la acción da por hecho que la validación ya lo había rechazado («Los ! son seguros: [ApiController] ya rechazó el pedido si faltaba la superficie o una progresiva», `TramosController.cs`): lee `request.ProgresivaDestinoKm!.Value` sobre un nulo, y la regla del destino mayor que el origen nunca llega a mirarse. Si el contrato pierde un `[Required]`, ninguna regla del alta ocupa su lugar: la frontera del lado del 400 la cuida esta prueba sola.

**Otra falla de la cadena que sólo ve la prueba en proceso.** Sin quien diga el autor (EJ-N3.15, paso 8, revisión `aa7a889`): con la línea que registra el autor borrada de `Program.cs`, la prueba del alta válida espera `Created` y recibe `InternalServerError`, y no queda ninguna fila escrita (paso 8b).

**EJ-N3.15 y EJ-N3.11 (AC, guía 1): el paso 2, la matriz.** Demuestran la matriz nivel × operación del caso, una prueba en proceso por celda: la cuenta de consulta (nivel 1), la de carga (nivel 2) y quien no se identificó, contra cada operación que la API publica. Precondiciones: las de EJ-N3.3 más la identidad de [U-N3.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3) y los niveles de [U-N3.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4). La base de las pruebas suma a la de arriba el ingreso con la cookie y las cuentas de ejemplo, con las que ingresa antes de pedir: la base con la cookie está completa en [T-N3.3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-3-1), lo que suma para las cuentas de la matriz (`ClienteDe`, `ClienteSinSesion`) va como `diff` en [T-N3.4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-4-3), y la clase de la matriz, `MatrizNivelPorOperacionTests.cs`, completa y comentada, en [T-N3.4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-4-1). La de EJ-N3.15 es la misma clase que la de EJ-N3.11, sin cambios. Resultado esperado, medido en EJ-N3.11 (`SALIDA.md`, paso 5, revisión `aa7a889`), que imprime cada celda con su pedido y su respuesta:

| Operación | Nivel 1 · Consulta | Nivel 2 · Carga | Sin identificar |
| --- | --- | --- | --- |
| Consultar un tramo | 200 | 200 | 401 |
| Consultar los tramos de una ruta | 200 | 200 | 401 |
| Dar de alta un tramo | 403 | 201 (y sólo éste escribe) | 401 |

Para ver cada celda con su pedido y su respuesta, la carpeta es la de EJ-N3.11, y la base y el SDK se abren con el nombre de ese ejemplo (su `SALIDA.md`, «Qué se corrió», trae las dos órdenes `docker run` completas). Adentro:

```bash
dotnet build EJ-N3.11-Politicas-Por-Nivel.slnx -v q -nologo
export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --no-build \
  --filter "FullyQualifiedName~MatrizNivelPorOperacionTests|FullyQualifiedName~SeguroPorDefectoTests|FullyQualifiedName~PrimerAdministradorTests|FullyQualifiedName~DocumentoDeLaSesionTests" \
  --logger "console;verbosity=normal"
```

Resultado, medido (`SALIDA.md` de EJ-N3.11, paso 5: la celda «nivel 1 · dar de alta»; el `traceId` cambia en cada corrida):

```text
# Dar de alta un tramo · Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-82d7b5e473a9714c4333b08a682a8120-b2864c87334de593-00"}
```

El 403 llega como `403 Forbidden` en `application/problem+json`, sin `Location`: la API no manda a una página de «acceso denegado». Con un cuerpo inválido, el nivel 1 recibe 403 sin que se mire el cuerpo, y el nivel 2 recibe el 422 o el 400 de la validación: la autorización va antes. En EJ-N3.15 las mismas pruebas corren dentro de la suite con base: 61 de 61 en la API (paso 5). **Su falla provocada** es la del alta sin su política de nivel (EJ-N3.11, paso 6): 4 de 6 en rojo, y el nivel 1 da de alta (201) y el tramo queda escrito. La suite completa de EJ-N3.15 corre en su carpeta, con la misma variable y `dotnet test EJ-N3.15-Autor-Sin-Suplantacion.slnx`, y da sólo los totales por proyecto.

**Lo que no mide este tema.** Con qué cuenta de la base escribe la API: las pruebas de la API entran como `postgres`, el superusuario del contenedor (EJ-N3.15, `SALIDA.md`, «Lo que sirve a quien escribe»). Qué puede y qué no puede la cuenta de la aplicación, y la fecha y el autor que escribe la base, son de [U-N5.4](#u-n5-4).

#### 5. Preguntas guía

- ¿Qué entra por memoria en esta prueba y qué entraría por la red si el mismo pedido lo hiciera un cliente real?
  *Pista:* el diagrama de la parte 2 y el `Location` de la salida del paso 1, en la parte 4.
- ¿Qué base usa la fábrica, de dónde sale su cadena y qué no puede verificar con ella?
  *Pista:* `LevantarLaApi` en `ApiConBase.cs`, la tercera pregunta de la parte 2 y «Lo que no mide este tema», en la parte 4.
- Si un compañero borra `app.MapControllers()`, ¿por qué el compilador no se queja y qué prueba lo nota?
  *Pista:* «La falla provocada» y «El límite de esta falla», en la parte 4.
- Un pedido de alta sin `progresivaDestinoKm` y otro con un código repetido: ¿qué código espera cada prueba y quién produce cada respuesta?
  *Pista:* «El 400 del alta, frente al 422», en la parte 4, y la historia HC-2 de `Caso-De-Estudio.md` §3.2.
- Corrés las pruebas de la API en una computadora sin la variable `ConnectionStrings__TramosPruebas`. ¿Qué ves, y por qué no es un verde?
  *Pista:* `Assert.Ignore` en `ApiConBase.cs` y el segundo antipatrón de la parte 6.
- Para escribir la celda «nivel 1 · dar de alta», ¿qué tiene que cambiar en la base de las pruebas, y qué sigue igual?
  *Pista:* el paso 2, en la parte 4.
- ¿Cuándo no aplica? Cuando la pregunta es una regla que se responde con entrada y salida (va unitaria, [U-N5.2](#u-n5-2)), cuando sólo la base la sabe ([U-N5.4](#u-n5-4)) o cuando la promesa es de la pantalla ([U-N5.5](#u-n5-5)).
  *Pista:* la regla de [T-N5.1.4](#t-n5-1-4), «la capa más adentro donde puedo responder la pregunta».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La prueba llama al método del controlador y compara lo que devuelve | La prueba manda un pedido HTTP a la API entera, por el cliente de la fábrica, y compara código, encabezados y cuerpo |
| El alta se da por buena si responde 201 | El 201 con su `Location`, y la consulta de esa dirección; un rechazo, además, se comprueba leyendo la base aparte (`TramosConCodigoAsync`) |
| Las pruebas de la API usan la cadena de la aplicación | La fábrica recibe la cadena de las pruebas y la prueba comprueba que la API apunta a esa base |
| Las pruebas comparten la base y dependen del orden | Cada prueba borra, migra y siembra su base; las clases que la borran no corren en paralelo |
| La API de la prueba corre sobre SQLite «porque es más rápido» y el proyecto usa PostgreSQL | La API de la prueba corre sobre el motor del proyecto, en un contenedor |

**Antipatrones.**
- *Llamarla E2E porque usa la base real:* el camino de entrada es el código, no la red (`PAN` §3.3).
- *El verde que no corrió:* sin la variable, las pruebas con base quedan `Skipped`, no en rojo (EJ-N3.3, paso 9: las 15 ignoradas). Quien integra tiene que mirar cuántas se saltearon; [U-N5.8](#u-n5-8) decide dónde corren.
- *Probar todo por la API:* una regla del dominio que se responde con entrada y salida va en una unitaria ([U-N5.2](#u-n5-2)); por la API se prueba que las piezas encajan.
- *Mirar sólo el código:* en EJ-N3.16, la consulta que devuelve la entidad sin traducirla al contrato sigue dando 200, y sólo la prueba que mira el cuerpo lo nota ([T-N3.1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-5)).
- *Una prueba que nunca se vio en rojo.*

**Puntos clave.**
- La prueba en proceso arranca `Program.cs` entero dentro de la prueba y le habla por memoria: ve lo que ve un cliente, sin red.
- `WebApplicationFactory<Program>` arranca la API; `WithWebHostBuilder` le cambia la configuración; `CreateClient` da el cliente.
- La base de la prueba es la del motor del proyecto, propia de las pruebas y sembrada en cada prueba.
- 201 y 400 primero; 200 y 403 cuando hay niveles; cada uno visto en rojo una vez.

#### 7. Anexo

La prueba en proceso de un endpoint es el artefacto de este tema. Comentada, por partes:

| Parte de la prueba | Pregunta que la guía |
| --- | --- |
| La fábrica y su configuración | ¿Qué `Program` arranco, y qué configuración le cambio para que no toque lo de la aplicación? |
| La base de la prueba | ¿Es el motor del proyecto? ¿Cada prueba parte del mismo estado? ¿Compruebo que la API apunta a ella? |
| Quién llama | ¿Con qué cuenta, o sin ninguna? ¿Esa cuenta puede hacer la operación, o lo que pruebo es el rechazo? |
| El pedido | ¿Qué verbo, qué ruta y qué cuerpo, y de qué criterio de la historia sale? |
| El código esperado | ¿Es el que fija el caso (201, 400, 422, 403…), y no el que devolvió la primera corrida? |
| Los encabezados y el cuerpo | ¿Qué otra cosa promete la respuesta: `Location`, `application/problem+json`, los campos decididos? |
| La lectura aparte | Si la prueba es de un rechazo, ¿compruebo en la base que no se escribió nada? |
| La falla provocada | ¿Qué cambio en el código la pone en rojo, y lo deshice después? |

**Lista de verificación.**
- [ ] La prueba arranca la API con `WebApplicationFactory<Program>` y le habla con el cliente de la fábrica.
- [ ] La cadena de conexión de la prueba es propia de las pruebas y la prueba comprueba que la API la usa.
- [ ] La base es el motor del proyecto, en un contenedor, y cada prueba la deja en el mismo estado.
- [ ] Cada código esperado sale del caso de estudio (HC-2 o la matriz), no de una corrida.
- [ ] El alta válida comprueba el 201 y su `Location`; el rechazo, su código y que no se escribió nada.
- [ ] Cada prueba se vio en rojo una vez, con la falla provocada anotada.
- [ ] Las pruebas que piden base llevan su categoría, y la corrida dice cuántas se saltearon.

**Fuentes.**
- Microsoft Learn, [*Integration tests in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0) (`MS-IT`), actualizada el 2026-12-03, consultada el 2026-12-09.
- Microsoft Learn, [*What's new in ASP.NET Core in .NET 10*](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0), actualizada el 2026-11-03, consultada el 2026-12-09.
- NUnit, [*Parallelizable*](https://docs.nunit.org/articles/nunit/writing-tests/attributes/parallelizable.html), consultada el 2026-12-09.
- NuGet, [`Microsoft.AspNetCore.Mvc.Testing` 10.0.11](https://www.nuget.org/packages/Microsoft.AspNetCore.Mvc.Testing/10.0.11), publicada el 2026-08-11; la vigente es 11.0.1 (2026-12-08), un salto de versión mayor que esta guía no corrió. [`NUnit` 4.3.2](https://www.nuget.org/packages/NUnit/4.3.2), publicada el 2024-12-28. Consultadas el 2026-12-09.
- `PAN`: *Panorama de pruebas automatizadas*, del repositorio público `hdcm-dev/Lab-Documentos`, `Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/Panorama-De-Pruebas-Automatizadas.md`, §3.3, §5.2 y §7.6, en la revisión `82b2fe1` (2026-09-28), consultada el 2026-12-09.
- EJ-N5.2: repositorio público `hdcm-dev/Lab-E2E.WebBlazor`, `tests/MovilidadUrbana.ApiWeb.Tests/`, en `59399ba`; sus registros, en `evidencia/2026-09-12-capas-y-api/` (`3b53d14` y `88e5caa`).
- En este repositorio: `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/` y `EJ-N3.16-DTO-Y-Mapeo/` (código en `883da15`; los pasos 11 y 12 de sus `SALIDA.md`, en `b2428a1`), `EJ-N3.15-Autor-Sin-Suplantacion/` y `EJ-N3.11-Politicas-Por-Nivel/` (en `aa7a889`), cada uno con su `SALIDA.md`; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2 y §6.

<a id="u-n5-4"></a>
## U-N5.4 Integración contra PostGIS real

Marca PPS: esencial (con la cuenta de la aplicación) · complementario (las demás cuentas, en los Bloques 1 y 2) · opcional (Testcontainers)

**De qué va.** En la guía 1 la base ya pone la fecha de cada escritura del tramo y le cree el autor sólo a la cuenta de la aplicación ([T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)), y la API saca ese autor de la sesión ([T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1)). La guía 1 midió las dos mitades por separado: EJ-N2.11 probó el disparador escribiendo con SQL, con una cuenta del rol de la aplicación y con la de QGIS; EJ-N3.15 probó el autor de la sesión por la API, entrando a la base como `postgres`, el superusuario del contenedor, con el que una parte de lo que la base decide no se ve ([T-N3.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-2)). Esta unidad enseña a probar lo que sólo la base sabe (la fecha, el autor y lo que la cuenta no puede hacer) contra PostgreSQL con PostGIS de verdad, con la cuenta con que escribe la aplicación, sobre una base levantada desde cero para las pruebas. Es un paso del incremento I4 (la porción C del compromiso: niveles y autor sin suplantación) y vuelve en los Bloques 1 y 2 (I6 e I7) con las demás cuentas; los incrementos I0 a I7 están en la [sección 5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos) del marco de referencia.

**Para quién.** Quien escribe o revisa una escritura que llega a la base, en cualquiera de los tres perfiles del Plan de Trabajo de la PPS, porque su [definición de terminado](#t-n5-6-3) pide para cada historia que, «si escribe, integración contra PostGIS antes de construir la pantalla», y «fecha y autor en toda escritura» (puntos 3 y 5). Le toca en especial al perfil C, el de acceso y trazabilidad ([Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). Sirve al alta del bacheo (escenario E2) y a la demostración desde cero (E4), y en los Bloques a la edición desde QGIS (E3). Los escenarios E1 a E7 y los contextos C1 a C5 están definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Escribir pruebas que entran a la base con la cuenta de la aplicación y comprueban que la fecha la pone la base, que una modificación no reescribe el autor ni la fecha del alta, y que la cuenta no puede borrar, ni apagar el disparador de la fecha y del autor, ni actuar como la dueña de las tablas; y ver esas pruebas en rojo con dos fallas provocadas: otra cuenta, y la misma cuenta sin su rol. Se comprueba con la evaluación que pide el temario para esta unidad, «contra la base desde cero», y con los puntos 3 y 5 de la definición de terminado.

**Qué hay que saber antes.**
- [U-N5.3](#u-n5-3) (esta guía): la prueba de integración, la variable propia de las pruebas con base y por qué una prueba sin esa variable queda ignorada y no en verde.
- [U-N2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2) (guía 1), con [T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2): qué es una cuenta de la base y un permiso sobre una tabla, y por qué cada vía entra con la suya.
- [U-N2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3) (guía 1): las migraciones y el script de SQL que se genera con ellas.
- [U-N2.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4) (guía 1): la semilla y el conjunto de datos de ejemplo.
- [U-N2.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) (guía 1), con [T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1): el disparador que pone la fecha y decide a quién le cree el autor.
- [U-N3.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6) (guía 1): el autor desde la sesión y las cuentas separadas.
- [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) (complemento de Entorno): el sistema desde cero con Compose, sus guiones de inicio y la espera hasta que la base está lista.
- Las historias HC-2 (alta de un tramo), HC-5 (alta de un bacheo) y HC-8 (fecha y autor sin suplantación) se dan hechas en el [Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias); escribir historias se aprende en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Ejemplo base: EJ-N5.8, las pruebas de escritura contra PostGIS real con la cuenta de la aplicación.** Atraviesa el capítulo: [T-N5.4.1](#t-n5-4-1) usa sus cuentas y lo que la cuenta no puede hacer, [T-N5.4.2](#t-n5-4-2) sus escrituras del tramo y del bacheo, y [T-N5.4.3](#t-n5-4-3) su `compose.yaml` y la variante con Testcontainers.

**EJ-N5.8 (AC, construido, con `SALIDA.md`).** Demuestra lo que sólo la base sabe de la fecha y del autor, probado contra PostgreSQL con PostGIS y con la cuenta con que escribe la aplicación, `tramos_app`: la fecha la pone el reloj de la base aunque quien escribe mande otra; una modificación no reescribe el autor ni la fecha del alta; el bacheo se da de alta colgado de su tramo; la cuenta no puede borrar, ni apagar el disparador, ni actuar como la dueña de las tablas; y un límite: con esa cuenta, la base guarda el autor que le mandan. Las pruebas escriben como la API (con el caso de uso del alta, el interceptor del autor y el contexto de EF Core de EJ-N3.15, sin HTTP) y leen después la fila con SQL. En EJ-N2.11 la cuenta de la aplicación se llamaba `app_tramos`; aquí lleva el nombre del sistema del caso con Compose, `tramos_app` ([T-N6.5.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-1)). Precondiciones: Docker con Compose; las imágenes `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`; la base dice PostgreSQL 18.7 y PostGIS 3.7.0) y `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); el repositorio de guías entero, porque las pruebas usan por su ruta el código de EJ-N3.15 y el conjunto de datos de EJ-N2.12; y un archivo con las claves fuera del clon, copia de `.env.example`. Los paquetes salen del `Directory.Packages.props` de la raíz: NUnit 4.3.2, NUnit3TestAdapter 5.0.0, Microsoft.NET.Test.Sdk 17.14.0, EF Core 10.0.12 con Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3 (por EJ-N3.15) y Testcontainers.PostgreSql 4.17.0 (sólo la variante opcional). Corrió con Docker 29.10.1 y Compose v5.8.1. Resultado esperado, medido: con `tramos_app`, 10 de 10 en verde y la variante opcional ignorada (`Skipped`) (paso 5 de su `SALIDA.md`); con la cuenta de administración, 5 de 10 en rojo (paso 7c); con `tramos_app` sin su rol, 5 de 10 en rojo (paso 8). Dónde: `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/`, con su `SALIDA.md` (corrida del 2026-12-09); el código de EJ-N3.15 y los datos de EJ-N2.12, en la revisión `e06c32b`.

No es una copia de la cadena de la guía 1. De dónde sale cada pieza:

| Pieza | De dónde |
| --- | --- |
| El código que escribe: dominio, caso de uso del alta, contexto, interceptor del autor | EJ-N3.15, referenciado por ruta relativa desde el proyecto de pruebas, sin copiarlo |
| El esquema: tablas, permisos del rol `tramos_aplicacion` sin `DELETE`, disparador `TR_Tramos_Trazabilidad` | `db/esquema.sql`, el script de las tres migraciones de EJ-N3.15 (Inicial, Bacheos y Trazabilidad), generado con `dotnet ef` sobre una copia (`db/generar-esquema.sh`, en [T-N5.4.3](#t-n5-4-3)) |
| Las cuentas: `tramos_duenio`, dueña de las tablas, y `tramos_app`, la de la aplicación, dentro del rol `tramos_aplicacion` | `db/20-cuentas.sh` ([T-N5.4.3](#t-n5-4-3)) |
| Las zonas y las rutas | El conjunto de datos de ejemplo, `Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/datos.sql`, montado por su ruta |
| La imagen de la base | `postgis/postgis:18-3.7`, la misma del sistema del caso con Compose ([U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)) |

La integración ID-1, el sistema del caso desde cero, parte de un paso anterior de la cadena, que todavía no tiene las columnas de fecha y autor; las suma en su incremento de identidad, I4.

La carpeta:

```text
EJ-N5.8-PostGIS-Cuenta-App/
├── compose.yaml                  la base y el contenedor de las pruebas (T-N5.4.3)
├── .env.example                  las variables; la copia con las claves va fuera del clon
├── .gitignore
├── EJ-N5.8-PostGIS-Cuenta-App.slnx
├── db/
│   ├── 20-cuentas.sh             las cuentas y los roles (T-N5.4.3)
│   ├── 30-esquema.sh             el esquema, aplicado como la dueña (T-N5.4.3)
│   ├── esquema.sql               el script de las migraciones de EJ-N3.15
│   └── generar-esquema.sh        cómo se vuelve a generar (T-N5.4.3)
├── pruebas/
│   ├── cuentas-y-permisos.sql    lo que la base dice de sus cuentas (T-N5.4.1)
│   └── sin-el-rol.sql            la falla provocada 2 (T-N5.4.2)
└── tests/EJ-N5.8.Tramos.PostGIS.Tests/
    ├── EJ-N5.8.Tramos.PostGIS.Tests.csproj, AutorFijo.cs, BaseDeLaPrueba.cs (T-N5.4.1)
    ├── LoQueLaCuentaDeLaAppNoPuedeTests.cs (T-N5.4.1)
    ├── EscriturasConLaCuentaDeLaAppTests.cs (T-N5.4.2)
    └── ConTestcontainers/BaseDeUnSoloUsoTests.cs (T-N5.4.3)
```

**Cómo se corre**, desde la carpeta del ejemplo. Primero se copia `.env.example` fuera del clon, por ejemplo a `../../../../pruebas.env` (al lado de la carpeta del repositorio), y se completan las tres claves. Después:

```bash
docker compose --env-file ../../../../pruebas.env up -d --wait db     # la base: vacía, con cuentas, esquema y datos
docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos < pruebas/cuentas-y-permisos.sql
docker compose --env-file ../../../../pruebas.env run --rm pruebas    # las pruebas, con la cuenta tramos_app
docker compose --env-file ../../../../pruebas.env down -v             # todo abajo, también el volumen
```

La cuenta de la aplicación no borra, así que las pruebas no limpian lo que escriben: cada corrida empieza con una base nueva y termina con `down -v` ([T-N5.4.3](#t-n5-4-3)). Los contenedores y volúmenes de las salidas que siguen llevan el nombre del proyecto de Compose de esa corrida, `guias-g2a-n58-…`; en tu corrida llevan el tuyo. En los extractos, `[…]` marca líneas omitidas; la salida entera está en `SALIDA.md`.

**Temas.** [T-N5.4.1 Por qué base real](#t-n5-4-1) · [T-N5.4.2 Casos del Plan por alcance](#t-n5-4-2) · [T-N5.4.3 Aislar la base](#t-n5-4-3)

<a id="t-n5-4-1"></a>
### T-N5.4.1 Por qué base real

Marca PPS: esencial (con la cuenta de la aplicación) · Escenarios: E2, E4 · Ejemplos: EJ-N5.8 (AC, construido, con `SALIDA.md`; ver la apertura); EJ-N3.15 (AC, guía 1: ver [T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1)); EJ-N2.11 (AC, guía 1: ver [T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer una regla que vive en la base y no en el código, a probarla contra el mismo motor que usa el sistema y a elegir con qué cuenta entra la prueba, porque la cuenta cambia lo que la base hace.

**Qué se necesita.** EJ-N5.8 con lo que pide la apertura y [U-N5.3](#u-n5-3).

Una parte de las reglas del caso no está en C#: está en la base. El disparador de la trazabilidad pone la fecha con el reloj del servidor y decide a quién le cree el autor; los permisos dicen qué puede hacer cada cuenta; la clave foránea no deja un bacheo sin tramo (`Caso-De-Estudio.md` §4.4). Ninguna prueba unitaria ni ningún doble ve esas reglas, porque no corren en el proceso de la prueba. Para verlas hace falta una prueba de integración que escriba en PostgreSQL con PostGIS, el motor del sistema, y que lea después lo que quedó. Y hace falta que entre con la cuenta de la aplicación: con la de administración, la mitad de esas reglas no se aplica y la prueba pasa igual. Este tema arma esa prueba y la ve fallar cambiando sólo la cuenta.

#### 2. Definición

**¿Cómo verifico lo que sólo la base sabe?**

**Respuesta: con una prueba de integración contra el mismo motor del sistema, PostgreSQL con PostGIS en un contenedor, que escribe como lo hace la aplicación y después lee con SQL lo que la base guardó.**

Resuelve la pregunta que el código no puede responder: qué hace la base con lo que le llega. El Plan de Trabajo de la PPS lo pide así: «Unitarias de las reglas y de integración contra PostgreSQL con PostGIS real, con la cuenta de cada vía, porque parte de las reglas viven en la base». La guía de pruebas del laboratorio Lab-Documentos (*Panorama de pruebas automatizadas*, `PAN` en adelante; citada completa en «Fuentes») da la misma respuesta: «base real, salvo que sea imposible o que se quiera simular una falla», con la recomendación literal del equipo de EF Core: «We recommend that developers have good test coverage of their application running against their actual production database system» (`PAN` §5.1), es decir, buena cobertura contra el motor de producción. **Qué no es:** cambiar de motor para la prueba. SQLite en lugar de PostgreSQL es un doble, un *fake*, y «testing against SQLite does not guarantee the same results as against SQL Server» (`PAN` §5.1, citando a EF Core): no garantiza los mismos resultados, y en el caso no tiene el disparador, ni las cuentas, ni PostGIS. Tampoco es el repositorio falso de [T-N5.2.2](#t-n5-2-2), que sirve para probar el caso de uso sin base y no sustituye la base para lo que vive en ella.

```mermaid
flowchart LR
  subgraph P[Contenedor de las pruebas]
    T[Prueba NUnit] --> H[Caso de uso del alta<br/>interceptor del autor<br/>contexto de EF Core]
    T -->|SQL| L[Lectura de la fila]
  end
  H -->|cuenta tramos_app| B[(PostgreSQL con PostGIS<br/>rol tramos_aplicacion<br/>disparador de la fecha y del autor<br/>sin DELETE)]
  L -->|cuenta tramos_app| B
```

**¿Con qué usuario de PostgreSQL tiene que conectarse esa prueba para que lo que mide sea lo que vive la API?**

**Respuesta: con la cuenta de la aplicación, la misma con que escribe la API, dentro de su rol y sin privilegios de administración; nunca con el superusuario.**

Resuelve que la base decide por la cuenta. El disparador de [T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1) le cree el autor a una cuenta sólo si pertenece al rol `tramos_aplicacion`, y a cualquier otra le pone su propio nombre; los permisos de la tabla dicen qué puede hacer. Si la prueba entra con otra cuenta, mide otra base. El Plan lo fija en su tabla de cuentas: la de la aplicación «lee y escribe según nivel; no toca geometría, no borra físicamente, no cambia estructura». **Qué no es:** el autor. El autor es la persona de la sesión (`ana.carga`), que la API saca de la identidad ([T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1)); la cuenta de la aplicación es una sola para todas las personas y es el usuario de PostgreSQL con que la API abre la conexión (el glosario del marco, sección 9, la define: «la cuenta de la base de datos con que escribe la API»). Tampoco es la cuenta de administración, `postgres`, que la imagen crea y que puede todo.

Tres términos de apoyo. **Superusuario:** la cuenta de PostgreSQL que saltea todos los controles de permisos; en la imagen, `postgres`. Para la función `pg_has_role`, que pregunta si una cuenta pertenece a un rol, el superusuario cuenta como miembro ([T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1); la falla provocada 1 lo muestra con los dos roles del caso: `en tramos_aplicacion: True; en tramos_duenio: True`). **Rol:** un grupo de permisos de la base ([T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)); una cuenta que entra al rol recibe sus permisos (`GRANT tramos_aplicacion TO tramos_app`). **SQLSTATE:** el código de cinco caracteres con que PostgreSQL clasifica un error; `42501` es `insufficient_privilege`, falta de permiso (documentación de PostgreSQL, apéndice A).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El tramo de HC-2 es lo que escriben las pruebas: la base le pone la fecha y le cree el autor a la cuenta de la aplicación. La sostiene HC-8, que el caso asigna a E1 y E2 ([Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)) | Ningún contexto cambia lo que la base hace con la fila |
| E2 | El bacheo de HC-5 entra con la misma cuenta, y la base le niega borrarlo igual que al tramo | C3 (alcance): en el compromiso, sólo con la cuenta de la aplicación |
| E3 | En los Bloques, la cuenta de técnico de QGIS no está en el rol de la aplicación: la base firma con su nombre | C3: es del Bloque 1; su prueba es EJ-N5.13 ([T-N5.4.2](#t-n5-4-2)) |
| E4 | La base de las pruebas se levanta desde cero, con las mismas cuentas y el mismo esquema que la del sistema | Cómo se aísla es de [T-N5.4.3](#t-n5-4-3) |
| E5, E6 | No aplica: la captura sin conexión y la revisión en oficina son de la extensión opcional y no escriben en esta base | — |
| E7 | No aplica: va antes del código | Los criterios que se prueban salen de HC-8 |

En C1 (el método) la prueba es la misma; cambia de dónde sale el caso: de la tarea 8 del Plan y de los criterios de la historia en el desarrollo tradicional, o de la matriz criterio → prueba de la spec en SDD, el desarrollo guiado por especificaciones (la guía 5, [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

El paso del caso conducido es la trazabilidad de HC-8 sobre el alta de HC-2. Entra la base del sistema con el esquema de EJ-N3.15; sale una suite que dice con qué cuenta entró y qué le niega la base a esa cuenta, y que [U-N5.8](#u-n5-8) corre en cada integración.

**EJ-N5.8 (ver la apertura).** Este tema usa el proyecto de pruebas, lo que la base dice de sus cuentas, las cuatro pruebas de lo que la cuenta no puede hacer y la falla provocada 1.

**El proyecto de pruebas.** `tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj`, completo. No referencia la API: referencia Infrastructure de EJ-N3.15, y con él Application, Domain, EF Core y el proveedor de PostgreSQL.

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.PostGIS.Tests</RootNamespace>
    <AssemblyName>Tramos.PostGIS.Tests</AssemblyName>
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
    <!-- Sólo para la variante opcional (ConTestcontainers/): una base por corrida, levantada desde la prueba. -->
    <PackageReference Include="Testcontainers.PostgreSql" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

  <!--
    Infrastructure de EJ-N3.15 (y con él Application, Domain, EF Core y el proveedor de PostgreSQL), por ruta relativa:
    las pruebas escriben con el caso de uso, el interceptor del autor y el contexto de la aplicación. No se copia.
  -->
  <ItemGroup>
    <ProjectReference Include="..\..\..\..\01-Clean\EJ-N3.15-Autor-Sin-Suplantacion\src\EJ-N3.15.Tramos.Infrastructure\EJ-N3.15.Tramos.Infrastructure.csproj" />
  </ItemGroup>

</Project>
```

La solución del ejemplo, `EJ-N5.8-PostGIS-Cuenta-App.slnx`, tiene sólo ese proyecto:

```xml
<Solution>
  <Folder Name="/tests/">
    <Project Path="tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj" />
  </Folder>
</Solution>
```

**El autor de las pruebas.** `AutorFijo.cs`, completo. En la API el autor lo da la sesión; aquí no hay pedido ni sesión, y la prueba dice quién escribe con la misma interfaz, `IAutorActual`.

```csharp
using Tramos.Application;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// El autor de las pruebas: un nombre de cuenta dado. En la API lo da la persona de la sesión (EJ-N3.15,
/// AutorDeLaSesion); aquí no hay pedido ni sesión, y la prueba dice quién escribe. Nombres ILUSTRATIVOS.
/// </summary>
public class AutorFijo(string nombreDeCuenta) : IAutorActual
{
    public string NombreDeCuenta { get; } = nombreDeCuenta;
}
```

**El ayudante de las pruebas.** `BaseDeLaPrueba.cs`, completo. Lee la variable propia de las pruebas con base (sin ella, `Assert.Ignore` deja las pruebas ignoradas, como en [U-N5.3](#u-n5-3)), arma el contexto de la aplicación con el interceptor del autor, da de alta un tramo con el caso de uso y sus adaptadores reales, y lee la hora de la base y las cuatro columnas de la trazabilidad con SQL, porque la API no las publica.

```csharp
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Application.AltaDeTramo;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// La base de las pruebas y las piezas de la aplicación con que se escribe en ella.
///
/// La conexión sale de la variable propia de las pruebas con base, ConnectionStrings__TramosPruebas, nunca de la de la
/// API. En compose.yaml apunta a la cuenta de la aplicación, tramos_app: la prueba escribe con la misma cuenta y los
/// mismos permisos que la API. Sin la variable, las pruebas quedan ignoradas, no fallan.
/// </summary>
public static class BaseDeLaPrueba
{
    public const string Variable = "ConnectionStrings__TramosPruebas";

    public static string Conexion()
    {
        var conexion = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (conexion == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");
        return conexion;
    }

    /// <summary>El contexto de la aplicación, con el interceptor que anota el autor: el que registra AddInfrastructure.</summary>
    public static TramosDbContext Contexto(string conexion, string autor) =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(conexion)
            .AddInterceptors(new AutorInterceptor(new AutorFijo(autor)))
            .Options);

    /// <summary>El alta de un tramo por el caso de uso, con los adaptadores reales, como la hace la API.</summary>
    public static async Task<Guid> DarDeAltaAsync(string conexion, string autor, string codigo,
        decimal origenKm, decimal destinoKm, Superficie superficie = Superficie.Pavimentada)
    {
        await using var db = Contexto(conexion, autor);
        var alta = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
        return await alta.Handle(new AltaDeTramoCommand(codigo, superficie, origenKm, destinoKm));
    }

    public static async Task<NpgsqlConnection> AbrirAsync(string conexion)
    {
        var c = new NpgsqlConnection(conexion);
        await c.OpenAsync();
        return c;
    }

    /// <summary>La hora del servidor de la base, en el instante en que se pregunta (clock_timestamp, no now()).</summary>
    public static async Task<DateTimeOffset> RelojDeLaBaseAsync(string conexion)
    {
        await using var c = await AbrirAsync(conexion);
        await using var cmd = new NpgsqlCommand("SELECT clock_timestamp()", c);
        await using var fila = await cmd.ExecuteReaderAsync();
        await fila.ReadAsync();
        // Npgsql entrega timestamptz como DateTime en UTC; se lee como DateTimeOffset para compararla con las columnas.
        return fila.GetFieldValue<DateTimeOffset>(0);
    }

    /// <summary>Las cuatro columnas de la trazabilidad del tramo, leídas con SQL: la API no las publica.</summary>
    public static async Task<Trazabilidad> TrazabilidadAsync(string conexion, string codigo)
    {
        await using var c = await AbrirAsync(conexion);
        await using var cmd = new NpgsqlCommand("""
            SELECT "AutorDelAlta", "FechaDeAlta", "AutorDeLaModificacion", "FechaDeModificacion"
            FROM "Tramos" WHERE "Codigo" = @codigo
            """, c);
        cmd.Parameters.AddWithValue("codigo", codigo);
        await using var fila = await cmd.ExecuteReaderAsync();
        if (!await fila.ReadAsync())
            throw new InvalidOperationException($"No hay ningún tramo {codigo} en la base.");
        return new Trazabilidad(fila.GetString(0), fila.GetFieldValue<DateTimeOffset>(1),
            fila.GetString(2), fila.GetFieldValue<DateTimeOffset>(3));
    }

    public static void Linea(string texto) => TestContext.Out.WriteLine(texto);
}

public record Trazabilidad(string AutorDelAlta, DateTimeOffset FechaDeAlta,
    string AutorDeLaModificacion, DateTimeOffset FechaDeModificacion)
{
    public override string ToString() =>
        $"AutorDelAlta = {AutorDelAlta}, FechaDeAlta = {FechaDeAlta:O}, " +
        $"AutorDeLaModificacion = {AutorDeLaModificacion}, FechaDeModificacion = {FechaDeModificacion:O}";
}
```

`RelojDeLaBaseAsync` pregunta la hora al servidor de la base, no a la computadora de la prueba. La prueba la toma antes y después del alta, cada vez en su propia conexión, y exige que la fecha guardada caiga entre las dos ([T-N5.4.2](#t-n5-4-2)).

**Lo que la base dice de sus cuentas.** Antes de las pruebas, una consulta con la cuenta de administración muestra quién entra, quién es superusuario, en qué rol está cada cuenta, qué puede hacer `tramos_app` con cada tabla y de quién es la tabla del disparador. `pruebas/cuentas-y-permisos.sql`, completo:

```sql
-- cuentas-y-permisos.sql · lo que la base dice de sus cuentas: quién entra, quién es superusuario, en qué rol está cada
-- una, qué puede hacer la cuenta de la aplicación con cada tabla y de quién son las tablas con disparador.
-- Se corre con la cuenta de administración, sobre la base levantada (la orden está en el README.md).
SELECT r.rolname AS cuenta, r.rolcanlogin AS entra, r.rolsuper AS superusuario,
       coalesce((SELECT string_agg(g.rolname, ', ') FROM pg_auth_members m JOIN pg_roles g ON g.oid = m.roleid
                 WHERE m.member = r.oid), '') AS en_los_roles
FROM pg_roles r WHERE r.rolname LIKE 'tramos%' ORDER BY 1;

SELECT t AS tabla, p AS permiso, has_table_privilege('tramos_app', format('%I', t), p) AS tramos_app
FROM unnest(ARRAY['Tramos', 'Bacheos']) t, unnest(ARRAY['SELECT', 'INSERT', 'UPDATE', 'DELETE']) p
ORDER BY 1, 2;

SELECT t.tgname AS disparador, t.tgrelid::regclass AS tabla, pg_get_userbyid(c.relowner) AS duenia_de_la_tabla
FROM pg_trigger t JOIN pg_class c ON c.oid = t.tgrelid WHERE NOT t.tgisinternal;
```

Con la base levantada (paso 3 de `SALIDA.md`), el paso 4:

```text
$ docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos < pruebas/cuentas-y-permisos.sql
      cuenta       | entra | superusuario |   en_los_roles    
-------------------+-------+--------------+-------------------
 tramos_aplicacion | f     | f            | 
 tramos_app        | t     | f            | tramos_aplicacion
 tramos_duenio     | t     | f            | 
 tramos_qgis       | f     | f            | 
(4 rows)

  tabla  | permiso | tramos_app 
---------+---------+------------
 Bacheos | DELETE  | f
 Bacheos | INSERT  | t
 Bacheos | SELECT  | t
 Bacheos | UPDATE  | t
 Tramos  | DELETE  | f
 Tramos  | INSERT  | t
 Tramos  | SELECT  | t
 Tramos  | UPDATE  | t
(8 rows)

       disparador       |  tabla   | duenia_de_la_tabla 
------------------------+----------+--------------------
 layer_integrity_checks | layer    | postgres
 TR_Tramos_Trazabilidad | "Tramos" | tramos_duenio
(2 rows)

[rc=0]
```

Se lee así. `tramos_app` entra, no es superusuario y está en `tramos_aplicacion`; `tramos_aplicacion` y `tramos_qgis` no entran: son roles, no personas ni programas. `tramos_app` puede leer, dar de alta y modificar en las dos tablas, y no borrar. El disparador cuelga de una tabla de `tramos_duenio`, y sólo la dueña puede apagarlo. El otro, `layer_integrity_checks`, cuelga de la tabla `layer`, de `postgres`, y ninguna prueba lo toca.

**El disparador que decide.** Es el de [T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1), explicado allí línea por línea. Este es su tramo en `db/esquema.sql` (líneas 91 a 110), del que dependen las salidas de este capítulo:

```sql
CREATE FUNCTION tramos_trazabilidad() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
  IF TG_OP = 'INSERT' THEN
    NEW."FechaDeAlta" := now();
  ELSE
    NEW."FechaDeAlta" := OLD."FechaDeAlta";
    NEW."AutorDelAlta" := OLD."AutorDelAlta";
  END IF;
  NEW."FechaDeModificacion" := now();
  IF NOT pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER') THEN
    IF TG_OP = 'INSERT' THEN
      NEW."AutorDelAlta" := session_user;
    END IF;
    NEW."AutorDeLaModificacion" := session_user;
  END IF;
  RETURN NEW;
END $$;

CREATE TRIGGER "TR_Tramos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Tramos"
  FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();
```

`session_user` es la cuenta con que se abrió la conexión. Si esa cuenta no está en el rol de la aplicación, el autor que manda no cuenta y queda su nombre. La fecha, en cambio, la pone siempre: no depende de la cuenta.

**Lo que la cuenta no puede hacer.** `LoQueLaCuentaDeLaAppNoPuedeTests.cs`, completo. Cuatro casos de una misma prueba (`[TestCase]` repite la prueba con cada orden y le da un nombre). Cada intento va en su propia transacción, que no se confirma ([T-N5.4.3](#t-n5-4-3) explica por qué y su límite).

```csharp
using Npgsql;
using static Tramos.PostGIS.Tests.BaseDeLaPrueba;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// Lo que la cuenta de la aplicación no puede hacer en la base, aunque el código lo intente: borrar, apagar el
/// disparador de la fecha y del autor, o actuar como la dueña de las tablas. Cada intento va en su transacción, que se
/// deshace siempre: si la cuenta pudiera, la prueba falla y la base no queda cambiada.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class LoQueLaCuentaDeLaAppNoPuedeTests
{
    private string _conexion = "";

    [OneTimeSetUp]
    public async Task LeerLaConexionYDarDeAltaUnTramo()
    {
        _conexion = Conexion();
        await DarDeAltaAsync(_conexion, "ana.carga", "RN99990070", 0m, 6m);
    }

    [TestCase("""DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070'""", TestName = "No_borra_un_tramo")]
    [TestCase("""DELETE FROM "Bacheos" """, TestName = "No_borra_bacheos")]
    [TestCase("""ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" """, TestName = "No_apaga_el_disparador_de_la_fecha_y_del_autor")]
    [TestCase("""SET ROLE tramos_duenio""", TestName = "No_actua_como_la_duenia_de_las_tablas")]
    public async Task La_base_rechaza_con_42501(string orden)
    {
        await using var c = await AbrirAsync(_conexion);
        await using var transaccion = await c.BeginTransactionAsync();
        await using var cmd = new NpgsqlCommand(orden, c, transaccion);

        try
        {
            var error = Assert.ThrowsAsync<PostgresException>(async () =>
                Linea($"{orden.Trim()} → la base lo aceptó: {await cmd.ExecuteNonQueryAsync()} filas (se deshace)"));
            if (error is not null)
                Linea($"{orden.Trim()} → SqlState {error.SqlState}: {error.MessageText}");

            Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
        }
        finally
        {
            // También cuando la base acepta y la aserción falla: el intento no se confirma nunca.
            await transaccion.RollbackAsync();
        }
    }
}
```

La prueba no se conforma con «dio error»: exige el código `42501`. Una tabla mal escrita o una sintaxis rota dan otro código, y la prueba queda en rojo. `[Category("Base")]` marca las pruebas que piden base, para que una corrida pueda separarlas ([U-N5.8](#u-n5-8)); `[NonParallelizable]` evita que corran a la vez dos que escriben en la misma base.

La primera prueba de la clase de escrituras, `La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion` (el archivo entero va en [T-N5.4.2](#t-n5-4-2)), le pregunta a la base con qué cuenta entró y falla si es superusuario, si no está en `tramos_aplicacion` o si puede actuar como `tramos_duenio`. Es la que dice qué pasó cuando las demás dan resultados raros.

**La corrida en verde.** El paso 12b de `SALIDA.md`, con lo que importa a este tema:

```text
$ docker compose --env-file ../../../../pruebas.env run --rm pruebas
[…]
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba y pide acceso a Docker.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [7 ms]
[…]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [10 ms]
  Standard Output Messages:
 Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0
[…]
  Passed No_borra_un_tramo [22 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos


  Passed No_borra_bacheos [1 ms]
  Standard Output Messages:
 DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos


  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [< 1 ms]
  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos


  Passed No_actua_como_la_duenia_de_las_tablas [< 1 ms]
  Standard Output Messages:
 SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"
[…]
Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 4.7751 Seconds
[rc=0]
```

El caso ignorado es la variante opcional ([T-N5.4.3](#t-n5-4-3)): lleva `[Explicit]` y no corre si nadie la pide. Las cuatro negativas pasan porque la base rechazó cada orden con `42501`, cada una con su mensaje: sin permiso sobre la tabla, sólo la dueña puede cambiarla, no puede tomar el rol de la dueña.

**La falla provocada 1: la cuenta de administración.** Las mismas pruebas, sin tocar ningún archivo, con la variable apuntando a `postgres`. Sobre una base nueva, con la clave de `postgres` en la variable `POSTGRES_PASSWORD` de la terminal:

```bash
docker compose --env-file ../../../../pruebas.env up -d --wait db
docker compose --env-file ../../../../pruebas.env run --rm -e "ConnectionStrings__TramosPruebas=Host=db;Port=5432;Database=tramos;Username=postgres;Password=$POSTGRES_PASSWORD" pruebas
docker compose --env-file ../../../../pruebas.env down -v
```

El paso 7c de `SALIDA.md`:

```text
$ docker compose --env-file ../../../../pruebas.env run --rm -e "ConnectionStrings__TramosPruebas=Host=db;Port=5432;Database=tramos;Username=postgres;Password=$POSTGRES_PASSWORD" pruebas
[…]
Cuenta: postgres; superusuario: True; en tramos_aplicacion: True; en tramos_duenio: True
[…]
DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → la base lo aceptó: 1 filas (se deshace)

DELETE FROM "Bacheos" → la base lo aceptó: 1 filas (se deshace)

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → la base lo aceptó: -1 filas (se deshace)
[…]
  Failed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [75 ms]
  Error Message:
     la prueba se conecta con una cuenta de administración
Assert.That(superusuario, Is.False)
  Expected: False
  But was:  True
[…]
  Failed No_borra_un_tramo [17 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null
[…]
SET ROLE tramos_duenio → la base lo aceptó: -1 filas (se deshace)
[…]
Test Run Failed.
Total tests: 10
     Passed: 5
     Failed: 5
 Total time: 3.5448 Seconds
[rc=1]
```

El «(se deshace)» de esas líneas no lo dice la base: es texto fijo de la prueba (`La_base_rechaza_con_42501`), que se imprime antes de que la transacción se cierre. Lo que la base dijo es «la aceptó» y cuántas filas; qué pasa después con el intento se ve en [T-N5.4.3](#t-n5-4-3).

| Prueba | Con `tramos_app` (paso 5) | Con `postgres` (paso 7c) |
| --- | --- | --- |
| La cuenta: no superusuario, en el rol, no la dueña | verde | **rojo**: superusuario |
| No borra un tramo · No borra bacheos | verde (`42501`) | **rojo**: la base aceptó el `DELETE` (1 fila) |
| No apaga el disparador | verde (`42501`) | **rojo**: la base aceptó el `ALTER TABLE` |
| No actúa como la dueña | verde (`42501`) | **rojo**: la base aceptó el `SET ROLE` |
| Alta con autor y fecha del servidor · La fecha que manda quien escribe no cuenta · La modificación no reescribe el alta · El bacheo · El límite | verde | verde: **pasan igual** |

Lo que enseña está en la última fila. Con la cuenta de administración, las cinco pruebas de fecha y autor siguen en verde, porque `postgres`, para `pg_has_role`, está en el rol de la aplicación y el disparador le cree. Una suite que entra como administrador da verde y no midió los permisos: la base deja borrar, apagar el disparador y actuar como la dueña, y nadie se entera. Sólo la prueba de la cuenta y las cuatro negativas lo ven. Por eso la variable de las pruebas apunta a `tramos_app`, y por eso las pruebas de la API de [U-N5.3](#u-n5-3), que entran como `postgres`, no alcanzan para este tema.

**La regla de la fecha en rojo.** La prueba de la fecha no se pone en rojo con ninguna de las dos fallas provocadas del capítulo: la fecha no depende de la cuenta. La regla se vio fallar en la guía 1, en EJ-N2.11, apagando el disparador dentro de la prueba ([T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)).

#### 5. Preguntas guía

- ¿Qué tres cosas de EJ-N5.8 sabe sólo la base, y qué parte del esquema o de las cuentas decide cada una?
  *Pista:* el tramo del disparador y la salida de `cuentas-y-permisos.sql`, en la parte 4.
- Una compañera corre la suite con la cadena de `postgres` porque no tiene la otra clave, y ve cinco pruebas en verde y cinco en rojo. ¿Qué puede concluir de las cinco en verde, y qué no?
  *Pista:* la tabla de la falla provocada 1 y el párrafo que la sigue, en la parte 4.
- Si `No_borra_un_tramo` recibiera un error de otra clase, por ejemplo porque la tabla se escribió mal, ¿la prueba quedaría en verde?
  *Pista:* la última aserción de `La_base_rechaza_con_42501` y el término SQLSTATE, en la parte 2.
- ¿Por qué SQLite no puede responder la pregunta de este tema en el caso, aunque sea más rápido?
  *Pista:* el «Qué no es» del primer bloque de la parte 2 y `PAN` §5.1.
- ¿Qué falla provocada pondría en rojo la prueba de la fecha, y por qué ninguna de las dos del capítulo lo hace?
  *Pista:* el tramo del disparador, en la parte 4, y «La regla de la fecha en rojo».
- ¿Cuándo no aplica? Cuando la regla se responde con entrada y salida en el código: va unitaria ([U-N5.2](#u-n5-2)); o cuando la pregunta es qué responde la API: va en proceso ([U-N5.3](#u-n5-3)).
  *Pista:* la regla de [T-N5.1.4](#t-n5-1-4), «la capa más adentro donde puedo responder la pregunta».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La prueba de la base corre sobre SQLite «porque es más rápido» y el proyecto usa PostgreSQL | La prueba corre sobre PostgreSQL con PostGIS, en un contenedor con la imagen fija del sistema |
| La cadena de las pruebas usa `postgres` «porque anda» | La cadena usa la cuenta de la aplicación, y una prueba comprueba con qué cuenta entró |
| La prueba negativa pasa con cualquier excepción | La prueba exige el código `42501`, y muestra el mensaje de la base |
| La prueba confía en que el autor quedó porque el código lo puso | La prueba lee la fila con SQL después de escribir |
| Una suite en verde se da por buena sin mirar con qué cuenta corrió | La salida dice la cuenta, si es superusuario y si está en el rol |

**Antipatrones.**
- *El verde del administrador:* con `postgres`, las pruebas de fecha y autor pasan y los permisos no se miden (falla provocada 1).
- *Probar el disparador con un doble:* el disparador no corre fuera de la base.
- *La negativa que acepta cualquier error:* un `catch` general convierte una tabla mal escrita en un verde.
- *Leer lo escrito con la entidad en memoria:* lo que muestra es lo que mandó la aplicación, no lo que guardó la base.
- *Una prueba que nunca se vio en rojo.*

**Puntos clave.**
- Lo que vive en la base (fecha, autor, permisos) sólo lo prueba una prueba contra el motor real.
- La prueba entra con la cuenta de la aplicación, en su rol; con el superusuario, mide otra base.
- La prueba escribe como la aplicación y lee con SQL lo que quedó.
- Cada negativa exige su código, `42501`, y cada prueba se vio en rojo una vez, o se dice por qué no.

#### 7. Anexo

La prueba contra la base real es el artefacto de este tema. Comentada, por partes:

| Parte de la prueba | Pregunta que la guía |
| --- | --- |
| El motor | ¿Es el del sistema, con su versión y su imagen fija? |
| La cuenta | ¿Con qué cuenta entra? ¿Es la de la aplicación, en su rol, sin privilegios de administración? ¿Alguna prueba lo comprueba? |
| La variable | ¿La cadena sale de una variable propia de las pruebas, y no de la de la aplicación? ¿Qué pasa si falta? |
| La escritura | ¿Escribe como la aplicación (caso de uso, interceptor, contexto) o con SQL, y por qué? |
| La lectura | ¿Lee con SQL lo que la base guardó, después de escribir? |
| La negativa | ¿Qué orden intenta, en qué transacción, y qué código exige? |
| La falla provocada | ¿Qué cambio la pone en rojo: otra cuenta, otro rol, otro esquema? ¿Se anotó? |

**Lista de verificación.**
- [ ] La base es PostgreSQL con PostGIS, con la imagen fija del sistema.
- [ ] La cadena de las pruebas es propia y entra con la cuenta de la aplicación.
- [ ] Una prueba comprueba la cuenta: no superusuario, en su rol, sin el rol de la dueña.
- [ ] Lo escrito se lee con SQL, no con la entidad en memoria.
- [ ] Cada prueba negativa exige `42501` y deshace su intento.
- [ ] Las pruebas que piden base llevan su categoría.
- [ ] La suite se vio en rojo con otra cuenta, y la salida lo muestra.

**Fuentes.**
- `PAN`: *Panorama de pruebas automatizadas*, del repositorio público `hdcm-dev/Lab-Documentos`, `Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/Panorama-De-Pruebas-Automatizadas.md`, §5.1, en la revisión `82b2fe1` (2026-09-28). Su cita de EF Core sale de Microsoft Learn, [*Choosing a testing strategy*](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy), según la bibliografía de `PAN` (§10, fila 3); esta guía la toma de `PAN` y no la volvió a abrir.
- PostgreSQL, [*Appendix A. PostgreSQL Error Codes*](https://www.postgresql.org/docs/18/errcodes-appendix.html), documentación de la versión 18: «42501 insufficient_privilege».
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/`, con su `SALIDA.md` (corrida del 2026-12-09); `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/` y `EJ-N2.12-Volcado-Y-Restauracion/`, en `aa7a889`; `01-Marco-De-Referencia/Marco-De-Referencia.md`, secciones 4 y 9.
- Consultadas el 2026-12-09.

<a id="t-n5-4-2"></a>
### T-N5.4.2 Casos del Plan por alcance

Marca PPS: esencial (las escrituras del tramo y del bacheo con la cuenta de la aplicación) · complementario (técnico, QGIS, provincia, código repetido, tramo incompleto y consulta, en los Bloques 1 y 2) · Escenarios: E2, E4; E3 en los Bloques · Ejemplos: EJ-N5.8 (ver la apertura); EJ-N3.15 (AC, guía 1: ver [T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1)); EJ-N5.13 (AC, construido, complementario, con `SALIDA.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A sacar de la tarea de pruebas del Plan los casos que van en el compromiso y los que van en los Bloques, a escribir los del compromiso contra la base con la cuenta de la aplicación y a ver en rojo las pruebas de autor con una falla que compila y no da ningún error.

**Qué se necesita.** [T-N5.4.1](#t-n5-4-1) y las historias HC-2, HC-5 y HC-8 del [Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias).

La tarea 8 del Plan de Trabajo de la PPS enumera las pruebas contra la base de todas las vías, y dice cuáles van primero. Al compromiso le tocan las escrituras del tramo y del bacheo con la cuenta de la aplicación, con la fecha, el autor y el rechazo de la suplantación por esa vía; el resto (las otras cuentas, QGIS, la geometría, el código repetido, el tramo incompleto, la consulta) va a los Bloques. Este tema escribe los casos del compromiso, dice cuál de los criterios de HC-8 todavía no se puede probar y muestra los casos de los Bloques en un ejemplo complementario, EJ-N5.13. La suplantación se reparte entre la API y la base, y el tema muestra qué parte le toca a cada una.

#### 2. Definición

**Pregunta: la de [T-N5.4.1](#t-n5-4-1).** ¿Cómo verifico lo que sólo la base sabe?

**Respuesta: en el compromiso, con las escrituras del tramo y del bacheo hechas con la cuenta de la aplicación, que comprueban la fecha, el autor y el rechazo de la suplantación por esa vía; los casos de las demás cuentas y de las reglas espaciales, en los Bloques 1 y 2.**

Resuelve el alcance: qué casos de base se escriben en el compromiso y cuáles después. El Plan los reparte en su tarea 8: «En el compromiso, las de las escrituras del tramo y del bacheo con la cuenta de la aplicación, incluidos la fecha, el autor y el rechazo de la suplantación por esa vía; las demás, en los Bloques 1 y 2». Las demás son las de la misma lista: «lo que la cuenta de técnico no puede modificar ni borrar; que la aplicación no pisa una corrección hecha desde QGIS; el rechazo de una geometría fuera de la provincia y de un código repetido dentro de la ruta; el tramo incompleto; y la prueba de acceso de consulta sobre toda la base». La geometría no entra antes porque el primer incremento es «sin datos espaciales». **Qué no es:** la lista entera de la tarea 8 en el compromiso, ni un caso por cada fila de la matriz nivel × operación, que se prueba en la API ([U-N5.3](#u-n5-3)). Es el contexto C3 del marco: el alcance cambia cuántos casos hay, no cómo se escribe cada uno.

**¿Qué parte de «nadie registra a nombre de otro» le toca a la base, y qué parte a la aplicación?**

**Respuesta: la aplicación pone el autor de la sesión y no el del pedido; la base le cree ese autor sólo a una cuenta del rol de la aplicación, firma con su propio nombre a cualquier otra, no deja reescribir el autor ni la fecha del alta, y no deja a la cuenta apagar esa regla.**

Resuelve dónde se prueba cada mitad. El criterio 2 de HC-8 («Dado un pedido de alta que trae en el cuerpo otro autor, cuando se guarda, entonces el autor que queda es el de la identidad, no el del cuerpo») es de la API: lo prueba EJ-N3.15, en proceso ([T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1)). La base no sabe quién está frente a la pantalla: con la cuenta de la aplicación guarda el autor que le mandan (el límite de EJ-N5.8). Lo que sí cuida la base, y sólo la base lo prueba, es que la fecha sea la suya, que el alta no se reescriba y que la cuenta no pueda saltear esas reglas. **Qué no es:** una sola prueba que demuestre todo. Probar el autor sólo en la API deja sin medir lo que pasa si la cuenta pierde su rol (la falla provocada 2), y probarlo sólo en la base deja sin medir de dónde saca la API el autor.

```mermaid
flowchart LR
  S[Sesión: ana.carga] --> A[API: el autor sale<br/>de la identidad<br/>EJ-N3.15]
  C[Cuerpo del pedido:<br/>otro autor] -. no cuenta .-> A
  A -->|tramos_app, en el rol| B[(Base: cree el autor,<br/>pone la fecha,<br/>no deja reescribir el alta<br/>EJ-N5.8)]
  Q[Otra cuenta, fuera del rol] -->|firma con su nombre| B
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo de HC-2, con la fecha y el autor de HC-8 | C3 (alcance): en el compromiso, con la cuenta de la aplicación |
| E2 | El alta del bacheo de HC-5, con la misma cuenta | C3: la fecha y el autor del bacheo (criterio 4 de HC-8) todavía no tienen columnas en la cadena |
| E3 | Los casos de la cuenta de técnico y de QGIS (el técnico no borra; la aplicación no pisa su corrección) | C3: son del Bloque 1, en EJ-N5.13 |
| E4 | Los casos corren contra la base levantada desde cero | El aislamiento es de [T-N5.4.3](#t-n5-4-3) |
| E5, E6 | No aplica: extensión opcional; no escriben en esta base | — |
| E7 | No aplica: va antes del código; de ahí salen los criterios | — |

C5 (estado de carga del dato) entra con el tramo incompleto del Bloque 2 (I7): un tramo al que le falta un dato no prueba que falte la función, y su caso es de EJ-N5.13. En C1 los casos son los mismos; en SDD salen de la matriz de la spec ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

El paso del caso conducido es HC-8 sobre HC-2 y HC-5: la persona de carga da de alta un tramo y un bacheo, y el organismo quiere saber quién y cuándo, sin que nadie firme por otro. Entra la suite de [T-N5.4.1](#t-n5-4-1); sale la parte de base de la prueba de aceptación de HC-8, que [U-N5.6](#u-n5-6) traza criterio por criterio.

**EJ-N5.8 (ver la apertura).** Este tema usa sus escrituras y la falla provocada 2. Los casos, contra los criterios:

| Criterio | Prueba de EJ-N5.8 | Qué afirma | La pone en rojo |
| --- | --- | --- | --- |
| HC-8, 1: el alta guarda como autor el nombre de usuario de la persona (`ana.carga`) y la fecha del servidor | `El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor` | autor `ana.carga`; la fecha, entre dos lecturas del reloj de la base | falla 2 |
| HC-8, 1: la fecha la pone el servidor, «nunca quien carga» (diccionario, [Caso de estudio, §4.5](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-diccionario)) | `La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base` | un `INSERT` con 2000-01-01 guarda la hora de la base | ninguna de las dos ([T-N5.4.1](#t-n5-4-1)) |
| HC-8, 2: el autor del cuerpo no cuenta | en la API, EJ-N3.15; en la base, `Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan` | documenta el límite (la base le cree a la cuenta del rol); no verifica el criterio, que cubre EJ-N3.15 | falla 2 |
| HC-8, 3, en la base: la modificación deja su fecha y su autor, sin tocar los del alta | `Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta` | un `UPDATE` que intenta firmar el alta deja el autor y la fecha del alta como estaban | falla 2 |
| HC-5, 1: el bacheo queda detectado y colgado de su tramo | `El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo` | estado 1 (Detectado), tramo `RN99990020` | falla 2 |
| HC-8, 4: el bacheo guarda su autor y su fecha | ninguna | la tabla `Bacheos` no tiene esas columnas en este paso de la cadena | — |
| Plan, cuenta de la aplicación: no borra, no cambia estructura | las cuatro de [T-N5.4.1](#t-n5-4-1) | `42501` | falla 1 |

**Las escrituras.** `EscriturasConLaCuentaDeLaAppTests.cs`, completo. Cada prueba escribe un tramo con su propio código (`RN99990020` a `RN99990060`, ILUSTRATIVOS): la cuenta no borra, y la base tiene que estar recién levantada. El alta del tramo pasa por el caso de uso (`DarDeAltaAsync`, en [T-N5.4.1](#t-n5-4-1)); la fecha y la modificación se escriben con SQL, como lo haría un error en el código o un programa que no pasa por EF Core.

```csharp
using Npgsql;
using Tramos.Domain;
using static Tramos.PostGIS.Tests.BaseDeLaPrueba;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// Las escrituras del tramo y del bacheo contra PostGIS real, con la cuenta de la aplicación: lo que sólo la base sabe
/// de la fecha y del autor. Cada prueba escribe un tramo con su propio código; la cuenta de la aplicación no borra, así
/// que la base tiene que estar recién levantada (compose.yaml: down -v al terminar).
/// </summary>
[Category("Base")]
[NonParallelizable]
public class EscriturasConLaCuentaDeLaAppTests
{
    private string _conexion = "";

    [OneTimeSetUp]
    public void LeerLaConexion() => _conexion = Conexion();

    [Test]
    public async Task La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion()
    {
        await using var c = await AbrirAsync(_conexion);
        await using var cmd = new NpgsqlCommand("""
            SELECT session_user, r.rolsuper,
                   pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER'),
                   pg_has_role(session_user, 'tramos_duenio', 'MEMBER'),
                   current_setting('server_version'), postgis_lib_version()
            FROM pg_roles r WHERE r.rolname = session_user
            """, c);
        await using var fila = await cmd.ExecuteReaderAsync();
        await fila.ReadAsync();
        var cuenta = fila.GetString(0);
        var superusuario = fila.GetBoolean(1);
        var enElRolDeLaAplicacion = fila.GetBoolean(2);
        var enElRolDeLaDuenia = fila.GetBoolean(3);
        Linea($"Cuenta: {cuenta}; superusuario: {superusuario}; en tramos_aplicacion: {enElRolDeLaAplicacion}; " +
              $"en tramos_duenio: {enElRolDeLaDuenia}");
        Linea($"PostgreSQL {fila.GetString(4)}, PostGIS {fila.GetString(5)}");

        Assert.That(superusuario, Is.False, "la prueba se conecta con una cuenta de administración");
        Assert.That(enElRolDeLaAplicacion, Is.True, "la cuenta no está en el rol de la aplicación");
        Assert.That(enElRolDeLaDuenia, Is.False, "la cuenta puede actuar como la dueña de las tablas");
    }

    [Test]
    public async Task El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor()
    {
        var antes = await RelojDeLaBaseAsync(_conexion);
        await DarDeAltaAsync(_conexion, "ana.carga", "RN99990030", 0m, 12.5m);
        var despues = await RelojDeLaBaseAsync(_conexion);

        var t = await TrazabilidadAsync(_conexion, "RN99990030");
        Linea($"Reloj de la base antes del alta:   {antes:O}");
        Linea($"RN99990030 en la base: {t}");
        Linea($"Reloj de la base después del alta: {despues:O}");

        Assert.That(t.AutorDelAlta, Is.EqualTo("ana.carga"));
        Assert.That(t.AutorDeLaModificacion, Is.EqualTo("ana.carga"));
        Assert.That(t.FechaDeAlta, Is.InRange(antes, despues));
        Assert.That(t.FechaDeModificacion, Is.EqualTo(t.FechaDeAlta));
    }

    [Test]
    public async Task La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base()
    {
        // Una fila escrita con SQL por la cuenta de la aplicación, con las fechas en el INSERT: como lo haría un error en
        // el código, o un programa que no pasa por EF Core.
        var antes = await RelojDeLaBaseAsync(_conexion);
        await using (var c = await AbrirAsync(_conexion))
        await using (var cmd = new NpgsqlCommand("""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                                  "AutorDelAlta", "AutorDeLaModificacion", "FechaDeAlta", "FechaDeModificacion")
            VALUES (@id, 'RN99990040', 1, 0, 8, 'RN9999', 'ana.carga', 'ana.carga',
                    '2000-01-01T00:00:00Z', '2000-01-01T00:00:00Z')
            """, c))
        {
            cmd.Parameters.AddWithValue("id", Guid.NewGuid());
            Linea($"INSERT con FechaDeAlta = 2000-01-01: {await cmd.ExecuteNonQueryAsync()} fila");
        }
        var despues = await RelojDeLaBaseAsync(_conexion);

        var t = await TrazabilidadAsync(_conexion, "RN99990040");
        Linea($"RN99990040 en la base: {t}");

        Assert.That(t.FechaDeAlta, Is.InRange(antes, despues));
        Assert.That(t.FechaDeModificacion, Is.InRange(antes, despues));
    }

    [Test]
    public async Task Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta()
    {
        await DarDeAltaAsync(_conexion, "ana.carga", "RN99990050", 0m, 10m);
        var alta = await TrazabilidadAsync(_conexion, "RN99990050");
        Linea($"Después del alta:         {alta}");

        // Otra persona de carga modifica el tramo y, en la misma orden, intenta firmar el alta y cambiar su fecha.
        await using (var c = await AbrirAsync(_conexion))
        await using (var cmd = new NpgsqlCommand("""
            UPDATE "Tramos"
            SET "ProgresivaDestinoKm" = 11, "AutorDeLaModificacion" = 'beto.carga',
                "AutorDelAlta" = 'beto.carga', "FechaDeAlta" = '2000-01-01T00:00:00Z'
            WHERE "Codigo" = 'RN99990050'
            """, c))
            Linea($"UPDATE que también trae AutorDelAlta y FechaDeAlta: {await cmd.ExecuteNonQueryAsync()} fila");

        var t = await TrazabilidadAsync(_conexion, "RN99990050");
        Linea($"Después de la modificación: {t}");

        Assert.That(t.AutorDelAlta, Is.EqualTo("ana.carga"));
        Assert.That(t.FechaDeAlta, Is.EqualTo(alta.FechaDeAlta));
        Assert.That(t.AutorDeLaModificacion, Is.EqualTo("beto.carga"));
        Assert.That(t.FechaDeModificacion, Is.GreaterThan(alta.FechaDeModificacion));
    }

    [Test]
    public async Task El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo()
    {
        // HC-5: el tramo RN99990020, de 0 a 12,5 km; un bacheo en el km 3,25 con 1,80 m².
        var tramoId = await DarDeAltaAsync(_conexion, "ana.carga", "RN99990020", 0m, 12.5m);
        Guid bacheoId;
        await using (var db = Contexto(_conexion, "ana.carga"))
        {
            var tramo = await db.Tramos.FindAsync(tramoId);
            var bacheo = Bacheo.Crear(tramo!, 3.25m, 1.80m);
            db.Bacheos.Add(bacheo);
            Linea($"SaveChangesAsync del bacheo: {await db.SaveChangesAsync()} fila");
            bacheoId = bacheo.Id;
        }

        await using var c = await AbrirAsync(_conexion);
        await using (var cmd = new NpgsqlCommand("""
            SELECT t."Codigo", b."ProgresivaKm", b."AreaM2", b."Estado"
            FROM "Bacheos" b JOIN "Tramos" t ON t."Id" = b."TramoId" WHERE b."Id" = @id
            """, c))
        {
            cmd.Parameters.AddWithValue("id", bacheoId);
            await using var fila = await cmd.ExecuteReaderAsync();
            Assert.That(await fila.ReadAsync(), Is.True);
            Linea($"En la base: tramo {fila.GetString(0)}, km {fila.GetDecimal(1)}, {fila.GetDecimal(2)} m², " +
                  $"estado {fila.GetInt32(3)} ({(EstadoDeBacheo)fila.GetInt32(3)})");
            Assert.That(fila.GetString(0), Is.EqualTo("RN99990020"));
            Assert.That(fila.GetInt32(3), Is.EqualTo((int)EstadoDeBacheo.Detectado));
        }

        // Lo que la tabla del bacheo guarda en este paso de la cadena: todavía sin fecha ni autor (HC-8, el bacheo).
        await using (var cmd = new NpgsqlCommand("""
            SELECT string_agg(column_name, ', ' ORDER BY ordinal_position)
            FROM information_schema.columns WHERE table_name = 'Bacheos'
            """, c))
            Linea($"Columnas de Bacheos: {await cmd.ExecuteScalarAsync()}");
    }

    [Test]
    public async Task Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan()
    {
        // La base cree el autor que manda una cuenta del rol de la aplicación: no puede saber quién está frente a la
        // pantalla. Que ese autor sea el de la sesión lo cuida la API (EJ-N3.15), no la base.
        await using (var c = await AbrirAsync(_conexion))
        await using (var cmd = new NpgsqlCommand("""
            INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                                  "AutorDelAlta", "AutorDeLaModificacion")
            VALUES (@id, 'RN99990060', 2, 0, 4, 'RN9999', 'otra.persona', 'otra.persona')
            """, c))
        {
            cmd.Parameters.AddWithValue("id", Guid.NewGuid());
            await cmd.ExecuteNonQueryAsync();
        }

        var t = await TrazabilidadAsync(_conexion, "RN99990060");
        Linea($"RN99990060, escrito por tramos_app con el autor «otra.persona»: {t}");
        Assert.That(t.AutorDelAlta, Is.EqualTo("otra.persona"));
    }
}
```

`[OneTimeSetUp]` corre una vez antes de las pruebas de la clase; aquí lee la variable. `Is.InRange(antes, despues)` exige que la fecha guardada caiga entre las dos lecturas del reloj de la base: no compara con el reloj de la computadora de la prueba.

**La corrida en verde.** El paso 5 de `SALIDA.md`, con las escrituras:

```text
$ docker compose --env-file ../../../../pruebas.env run --rm pruebas
[…]
  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [3 s]
  Standard Output Messages:
 SaveChangesAsync del bacheo: 1 fila
 En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
 Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado
[…]
  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [24 ms]
  Standard Output Messages:
 Reloj de la base antes del alta:   2026-12-09T14:30:31.6672480+00:00
 RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.6797440+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.6797440+00:00
 Reloj de la base después del alta: 2026-12-09T14:30:31.6812590+00:00


  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [6 ms]
  Standard Output Messages:
 INSERT con FechaDeAlta = 2000-01-01: 1 fila
 RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.6928290+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.6928290+00:00
[…]
  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [2 ms]
  Standard Output Messages:
 RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T14:30:31.7094620+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T14:30:31.7094620+00:00


  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [10 ms]
  Standard Output Messages:
 Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.7164890+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.7164890+00:00
 UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
 Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.7164890+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T14:30:31.7192970+00:00
[…]
Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 4.9910 Seconds
[rc=0]
```

Se lee así. El alta de `RN99990030` guarda `ana.carga` y una fecha entre las dos lecturas del reloj. `RN99990040` se escribió con fecha del año 2000 y quedó con la hora de la base. Después del `UPDATE` que intentó firmar el alta como `beto.carga` y llevar su fecha al 2000, el alta de `RN99990050` sigue de `ana.carga` con su fecha, y sólo la modificación cambió: `beto.carga`, con una fecha posterior. El bacheo queda en el km 3,25, con 1,80 m², detectado. Y el límite: con la cuenta de la aplicación, `RN99990060` quedó a nombre de `otra.persona`, el autor que se mandó. La última línea del bacheo dice qué columnas tiene `Bacheos` en este paso: ninguna de fecha ni de autor.

**La falla provocada 2: la cuenta sin su rol.** Los mismos permisos de tabla, dados a la cuenta uno por uno en lugar de por el rol. Es el error de quien suma la fecha y el autor a una base que ya daba permisos tabla por tabla: compila, escribe y no da ningún error. `pruebas/sin-el-rol.sql`, completo:

```sql
-- sin-el-rol.sql · la falla provocada 2 (SALIDA.md): la cuenta de la aplicación con los permisos sueltos que le da
-- hoy la base del sistema (ID-1, db/30-esquema.sh) en lugar del rol tramos_aplicacion. Se corre con la cuenta de
-- administración, sobre la base ya levantada, y se deshace con «down -v».
REVOKE tramos_aplicacion FROM tramos_app;
GRANT SELECT ON ALL TABLES IN SCHEMA public TO tramos_app;
GRANT INSERT, UPDATE ON "Tramos" TO tramos_app;
SELECT r.rolname AS cuenta,
       pg_has_role('tramos_app', 'tramos_aplicacion', 'MEMBER') AS en_el_rol_de_la_aplicacion,
       has_table_privilege('tramos_app', '"Tramos"', 'INSERT') AS inserta_tramos,
       has_table_privilege('tramos_app', '"Bacheos"', 'INSERT') AS inserta_bacheos
FROM pg_roles r WHERE r.rolname = 'tramos_app';
```

Sobre una base nueva, sin tocar ningún archivo del repositorio:

```bash
docker compose --env-file ../../../../pruebas.env up -d --wait db
docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos -v ON_ERROR_STOP=1 < pruebas/sin-el-rol.sql
docker compose --env-file ../../../../pruebas.env run --rm pruebas
docker compose --env-file ../../../../pruebas.env down -v
```

El paso 8 de `SALIDA.md`:

```text
$ docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos -v ON_ERROR_STOP=1 < pruebas/sin-el-rol.sql
REVOKE ROLE
GRANT
GRANT
   cuenta   | en_el_rol_de_la_aplicacion | inserta_tramos | inserta_bacheos 
------------+----------------------------+----------------+-----------------
 tramos_app | f                          | t              | f
(1 row)

[rc=0]
$ docker compose --env-file ../../../../pruebas.env run --rm pruebas
[…]
  Failed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [3 s]
  Error Message:
   Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 42501: permission denied for table Bacheos
[…]
Reloj de la base antes del alta:   2026-12-09T14:38:30.6541650+00:00
RN99990030 en la base: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7020560+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7020560+00:00
Reloj de la base después del alta: 2026-12-09T14:38:30.7036960+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7441300+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7441300+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: False; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7656380+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7656380+00:00

Después del alta:         AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7752920+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7752920+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7752920+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7766550+00:00
[…]
  Failed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [91 ms]
  Error Message:
     Assert.That(t.AutorDelAlta, Is.EqualTo("ana.carga"))
  Expected string length 9 but was 10. Strings differ at index 0.
  Expected: "ana.carga"
  But was:  "tramos_app"
[…]
  Failed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [15 ms]
  Error Message:
     la cuenta no está en el rol de la aplicación
Assert.That(enElRolDeLaAplicacion, Is.True)
  Expected: True
  But was:  False
[…]
  Failed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [7 ms]
  Error Message:
     Assert.That(t.AutorDelAlta, Is.EqualTo("otra.persona"))
  Expected string length 12 but was 10. Strings differ at index 0.
  Expected: "otra.persona"
  But was:  "tramos_app"
[…]
  Failed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [8 ms]
  Error Message:
     Assert.That(t.AutorDelAlta, Is.EqualTo("ana.carga"))
  Expected string length 9 but was 10. Strings differ at index 0.
  Expected: "ana.carga"
  But was:  "tramos_app"
[…]
Test Run Failed.
Total tests: 10
     Passed: 5
     Failed: 5
 Total time: 5.5117 Seconds
[rc=1]
```

| Prueba | Con el rol (paso 5) | Sin el rol, con permisos sueltos (paso 8) |
| --- | --- | --- |
| La cuenta | verde | **rojo**: no está en el rol |
| Alta del tramo con autor y fecha del servidor | verde: `ana.carga` | **rojo**: `tramos_app` |
| La modificación no reescribe el alta | verde | **rojo**: el alta quedó a nombre de `tramos_app` |
| El límite | verde: `otra.persona` | **rojo**: `tramos_app` |
| El bacheo | verde | **rojo**: `42501` sobre `Bacheos` |
| La fecha que manda quien escribe no cuenta · las cuatro negativas | verde | verde |

Se lee así. Sin el rol, la base deja de creerle el autor a la aplicación y firma cada fila con el nombre de la cuenta: `tramos_app` donde tenía que decir `ana.carga`, y también como autor de la modificación. Nada avisa: el `INSERT` y el `UPDATE` dicen «1 fila». Sólo las pruebas de autor lo detectan. El bacheo, en cambio, se rompe a la vista: los permisos sueltos no incluían `Bacheos`, que el rol sí tenía. La fecha y las cuatro negativas siguen en verde: no dependen del rol.

**Lo que este ejemplo no prueba todavía.** La fecha y el autor del bacheo (criterio 4 de HC-8), porque `Bacheos` no tiene esas columnas en este paso de la cadena; la modificación de un tramo por la API con sesión (criterio 3 de HC-8), porque la API del caso todavía no tiene la operación de cambio (HC-4, `Caso-De-Estudio.md` §3.2); y la vía entera, por HTTP y con `tramos_app`, que juntan las pruebas de concepto del caso (PdC-3, autor sin suplantación; marco, sección 6).

**EJ-N5.13 (AC, construido, complementario, con `SALIDA.md`) · los casos de los Bloques.** Demuestra las pruebas de base de los Bloques 1 y 2, cada una con la cuenta con que entra su vía: la de consulta (`tramos_consulta`), la del técnico que edita desde QGIS (`tramos_tecnico`, en el rol `tramos_qgis`) y la de la aplicación (`tramos_app`). Son 19 pruebas en cinco clases, una por caso, con la misma forma que EJ-N5.8; la geometría entra en el Bloque 1 (incremento I6) y el tramo incompleto en el Bloque 2 (I7). Los criterios de la capa y de la regla son los que escribe el complemento de Mapas y GIS en [U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3): la capa publicada no muestra las bajas ([T-N9.3.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-3)), y la base rechaza la línea que sale de la provincia, venga de la cuenta que venga, y marca sola el tramo sin código o sin ruta ([T-N9.3.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-4)). Su ejemplo, EJ-N9.5, los comprueba con consultas y no repite estas pruebas. Precondiciones: las de EJ-N5.8 (ver la apertura), con las mismas imágenes; los paquetes, los de EJ-N5.8 sin Testcontainers, y el código de EJ-N3.15 por su ruta; el repositorio de guías entero, porque la base se arma con los archivos de EJ-N5.8, EJ-N9.4, EJ-N2.12 y EJ-N9.5, por su ruta y sin copiarlos, en el orden de EJ-N9.5 (pasos de inicio 20 a 70); y un archivo con cinco claves fuera del clon, copia de `.env.example`. Resultado esperado, medido: sobre la base sin las reglas, 19 de 19 en rojo (paso 3 de su `SALIDA.md`); sobre la base como la deja EJ-N9.5, 19 de 19 en verde (paso 6). Dónde: `Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/`, con su `SALIDA.md` (corrida del 2026-12-09). El límite de la provincia (un rectángulo), las líneas, los tramos y las personas son ILUSTRATIVOS.

**Qué hay que saber antes.** [T-N5.4.1](#t-n5-4-1) y este tema; [T-N2.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-2) (la baja lógica), [T-N3.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-2) (las cuentas separadas) y [T-N9.3.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-2) (qué puede cada cuenta de QGIS).

**La escritura de QGIS se simula.** Las pruebas no abren QGIS: mandan por SQL, con la cuenta del técnico, la orden que QGIS manda al guardar. Lo que se prueba es la base, y la base no distingue quién arma la orden, sino con qué cuenta llega. QGIS frente a la misma base está en EJ-N9.5: la captura de la capa publicada, abierta con la cuenta de consulta ([T-N9.3.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-3)), y el guardado del técnico que la regla frena ([T-N9.3.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-4), paso 6 de su `SALIDA.md`).

**Los casos, contra la lista del Plan.**

| Caso de la tarea 8 (Bloques) | Pruebas de EJ-N5.13 | Cuenta | Qué afirman (paso 6) | Sin las reglas (paso 3) |
| --- | --- | --- | --- | --- |
| La prueba de acceso de consulta | `LaCuentaDeConsultaTests`: `No_da_de_alta_un_tramo`, `No_deshace_una_baja`, `No_borra_un_tramo`, `No_cambia_un_bacheo` | `tramos_consulta` | `42501` sobre `Tramos` y `Bacheos` | la base lo acepta |
| La capa publicada sin bajas ([T-N9.3.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-3)) | `La_capa_publicada_no_muestra_la_baja_y_la_tabla_si` | `tramos_consulta` | la baja: 0 en la capa, 1 en la tabla | 1 en la capa |
| El tramo incompleto (C5) | `La_capa_marca_el_tramo_al_que_le_falta_un_dato` | `tramos_consulta` | `Incompleto` vale `True` para el tramo sin código ni ruta | `False` |
| Lo que la cuenta de técnico no puede modificar ni borrar | `LaCuentaDeTecnicoTests`: `No_borra_un_tramo`, `No_da_de_baja`, `No_cambia_la_superficie`, `No_firma_por_otro`, `No_carga_bacheos`, `No_apaga_la_regla_de_la_provincia` | `tramos_tecnico` | `42501`; el último, «must be owner of table Tramos» | la base lo acepta |
| La aplicación no pisa una corrección hecha desde QGIS | `QgisYLaAplicacionConvivenTests`: `La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico`, `La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS` | `tramos_tecnico` y `tramos_app` | la corrección, firmada `tramos_tecnico`; la aplicación no cambia la línea: `42501` | firmada `ana.carga`; la base acepta la orden de la aplicación (se deshace) |
| La geometría fuera de la provincia ([T-N9.3.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-4)) | `LaReglaDeLaProvinciaTests`: `QGIS_no_mueve_una_linea_afuera`, `QGIS_no_dibuja_un_tramo_afuera`, `La_aplicacion_no_da_de_alta_un_tramo_afuera` | `tramos_tecnico` y `tramos_app` | `23514`: «el tramo … queda fuera de la provincia» | la base lo acepta |
| El código repetido | `ElCodigoRepetidoTests`: `QGIS_no_da_de_alta_un_codigo_que_ya_existe`, `QGIS_no_le_pone_a_un_tramo_el_codigo_de_otro` | `tramos_tecnico` | `23505`: «duplicate key value violates unique constraint "IX_Tramos_Codigo"» | la base lo acepta |

El código repetido tiene dos puertas. Desde la aplicación lo frena el caso de uso del alta antes de llegar a la base (EJ-N3.15); QGIS no pasa por la aplicación, y lo frena el índice único de la base, que no deja dos filas con el mismo código. El Plan dice «un código repetido dentro de la ruta»; la base declara el código único en toda la tabla, que es más estricto y lo cubre. Que el código empiece por su ruta no lo controla esta base: es la regla que [T-N9.3.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-4) propone sin correrla.

**El ayudante.** `BaseDeLaPrueba.cs`, en `tests/EJ-N5.13.Tramos.Bloques.Tests/` de EJ-N5.13: de él salen las líneas que se pegan más abajo (`→ 0`, `→ True`, «la base lo aceptó»). Lee una variable propia por cuenta (`ConnectionStrings__TramosPruebas`, la misma de EJ-N5.8, `…TramosPruebasTecnico` y `…TramosPruebasConsulta`; sin ella, la prueba queda ignorada), define las tres líneas ILUSTRATIVAS (dos adentro del límite, `LineaAdentro` y `OtraLineaAdentro`, y una que sale, `LineaQueSale`) y da de alta un tramo por el caso de uso, como en EJ-N5.8. Las órdenes que tienen que quedar hechas pasan por `EjecutarAsync`; las lecturas, por `LeerAsync`, que imprime cada consulta con su valor; los intentos negativos, por `IntentarAsync`. `ST_GeomFromText('LINESTRING(…)', 4326)` arma una línea a partir de su texto WKT, en longitud y latitud, en grados, del sistema EPSG:4326: los dos términos los explica el complemento de Mapas y GIS, en [T-N9.2.1](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-1) y [T-N9.2.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-3).

Del archivo, aquí va sólo `IntentarAsync`; lo demás se lee en esa ruta.

```csharp
// BaseDeLaPrueba.cs (fragmento): los intentos negativos
    /// <summary>
    /// Un intento que la base tiene que rechazar. Va en una transacción que se deshace siempre: si la base lo acepta, la
    /// prueba falla y la base no queda cambiada. Devuelve el error de la base, o null si lo aceptó.
    /// </summary>
    public static async Task<PostgresException?> IntentarAsync(string conexion, string orden)
    {
        await using var c = await AbrirAsync(conexion);
        await using var transaccion = await c.BeginTransactionAsync();
        await using var cmd = new NpgsqlCommand(orden, c, transaccion);
        try
        {
            var filas = await cmd.ExecuteNonQueryAsync();
            Linea($"{orden.Trim()} → la base lo aceptó: {filas} filas (se deshace)");
            return null;
        }
        catch (PostgresException error)
        {
            Linea($"{orden.Trim()} → SqlState {error.SqlState}: {error.MessageText}");
            return error;
        }
        finally
        {
            await transaccion.RollbackAsync();
        }
    }
```

`IntentarAsync` es la transacción que se deshace de [T-N5.4.3](#t-n5-4-3), como en `LoQueLaCuentaDeLaAppNoPuedeTests`: el `RollbackAsync` va en el `finally`, así que se deshace también cuando la base acepta, que es lo que pasa en la corrida en rojo.

**Un caso entero: QGIS y la aplicación conviven.** `QgisYLaAplicacionConvivenTests.cs`, completo. El `[OneTimeSetUp]` arma la escena: la aplicación da de alta `RN99990310` a nombre de `ana.carga`, y el técnico le corrige la línea con su cuenta. Las dos pruebas miran qué firmó la base y si la aplicación puede pisar esa línea.

```csharp
using Npgsql;
using static Tramos.Bloques.Tests.BaseDeLaPrueba;

namespace Tramos.Bloques.Tests;

/// <summary>
/// QGIS y la aplicación escriben en la misma tabla. La escritura de QGIS se simula con la cuenta del técnico, por SQL:
/// es la misma cuenta y la misma orden que manda QGIS al guardar la línea (EJ-N9.4 y EJ-N9.5 lo muestran en QGIS).
/// La corrección del técnico queda firmada con su cuenta, y la aplicación no la puede pisar.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class QgisYLaAplicacionConvivenTests
{
    private const string Codigo = "RN99990310";
    private string _app = "";
    private string _tecnico = "";

    [OneTimeSetUp]
    public async Task LaAplicacionDaDeAltaYElTecnicoCorrigeLaLinea()
    {
        _app = Conexion(App);
        _tecnico = Conexion(Tecnico);
        await DarDeAltaAsync(_app, "ana.carga", Codigo, 50m, 53m);
        await EjecutarAsync(_tecnico, $"""UPDATE "Tramos" SET "Geometria" = {LineaAdentro} WHERE "Codigo" = '{Codigo}'""");
    }

    [Test]
    public async Task La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico()
    {
        var alta = await LeerAsync<string>(_tecnico, $"""SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = '{Codigo}'""");
        var modificacion = await LeerAsync<string>(_tecnico, $"""SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = '{Codigo}'""");

        Assert.Multiple(() =>
        {
            Assert.That(alta, Is.EqualTo("ana.carga"), "el alta sigue siendo de quien la hizo");
            Assert.That(modificacion, Is.EqualTo("tramos_tecnico"), "la base no firma la corrección con la cuenta del técnico");
        });
    }

    [Test]
    public async Task La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS()
    {
        var error = await IntentarAsync(_app, $"""UPDATE "Tramos" SET "Geometria" = {OtraLineaAdentro} WHERE "Codigo" = '{Codigo}'""");
        var linea = await LeerAsync<string>(_tecnico, $"""SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = '{Codigo}'""");

        Assert.Multiple(() =>
        {
            Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
            Assert.That(linea, Is.EqualTo("LINESTRING(-58.45 -34.5,-58.42 -34.55)"), "la línea no es la que guardó el técnico");
        });
    }
}
```

Las otras cuatro clases siguen la misma idea. Los intentos negativos van en un solo método con un `[TestCase]` por orden, y el nombre de cada prueba en `TestName`; las clases que necesitan datos propios los escriben en su `[OneTimeSetUp]` (la de consulta da de alta un tramo, le da la baja y hace dibujar al técnico un tramo sin código ni ruta). Cada orden se lee entera en la salida.

**La falla provocada: la base sin las reglas.** `pruebas/sin-las-reglas.sql`, completo. Se corre con la cuenta de administración, sobre una base nueva y antes de las pruebas; cada punto quita una regla que alguna prueba mira.

```sql
-- sin-las-reglas.sql · EJ-N5.13 · La falla provocada: la misma base, sin las reglas que prueban las pruebas de los Bloques.
-- Se corre con la cuenta de administración, sobre una base nueva, ANTES de las pruebas: cada prueba tiene que verse en
-- rojo. Después la base se tira (down -v). Nunca sobre una base que se use.
\set ON_ERROR_STOP 1
BEGIN;
-- 1 · Las cuentas de consulta y de QGIS y la aplicación, con todos los permisos sobre las tablas (también DELETE).
GRANT SELECT, INSERT, UPDATE, DELETE ON "Tramos", "Bacheos" TO tramos_consulta, tramos_qgis, tramos_aplicacion;
-- 2 · El técnico, dentro del rol de la dueña (puede apagar disparadores) y del de la aplicación (la base le cree el autor).
GRANT tramos_duenio TO tramos_tecnico;
GRANT tramos_aplicacion TO tramos_tecnico;
-- 3 · La regla de la provincia apagada (el disparador queda, sin efecto) y sin el índice único del código.
ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia";
DROP INDEX "IX_Tramos_Codigo";
-- 4 · La capa publicada como la tabla tal cual: con las bajas y sin marcar los incompletos (mismas columnas).
CREATE OR REPLACE VIEW capa_tramos AS
SELECT t."Id", t."Codigo", t."RutaCodigo", r."Nombre" AS "Ruta", z."Nombre" AS "Zona",
       t."ProgresivaOrigenKm", t."ProgresivaDestinoKm",
       CASE t."Superficie" WHEN 1 THEN 'pavimentada' WHEN 2 THEN 'no pavimentada' END AS "Superficie",
       false AS "Incompleto",
       round(ST_Length(t."Geometria"::geography)::numeric, 1) AS "LargoDelDibujoM",
       t."Geometria"
FROM "Tramos" t
LEFT JOIN "Rutas" r ON r."Codigo" = t."RutaCodigo"
LEFT JOIN "Zonas" z ON z."Id" = r."ZonaId";
COMMIT;
\echo 'la base quedó sin las reglas: las pruebas tienen que dar rojo'
```

**Primero en rojo, después en verde.** Desde la carpeta del ejemplo, con las claves en `../../../../pruebas-bloques.env`; cada corrida, sobre una base nueva:

```bash
# en rojo: la base sin las reglas
docker compose --env-file ../../../../pruebas-bloques.env up -d --wait db
docker compose --env-file ../../../../pruebas-bloques.env exec -T db psql -U postgres -d tramos -f /pruebas/sin-las-reglas.sql
docker compose --env-file ../../../../pruebas-bloques.env run --rm pruebas
docker compose --env-file ../../../../pruebas-bloques.env down -v
# en verde: la base como la deja EJ-N9.5
docker compose --env-file ../../../../pruebas-bloques.env up -d --wait db
docker compose --env-file ../../../../pruebas-bloques.env run --rm pruebas
docker compose --env-file ../../../../pruebas-bloques.env down -v
```

El `compose.yaml` es el de EJ-N5.8 ([T-N5.4.3](#t-n5-4-3)) con lo que suma el caso: los pasos de inicio de EJ-N5.8, EJ-N9.4 y EJ-N9.5, montados de a uno por su ruta; la carpeta `pruebas/`, para la falla; las claves del técnico y de la consulta; una variable por cuenta en el servicio `pruebas`; la espera, que pregunta con la cuenta de consulta; y un `start_period` de 180 s en lugar de 60, porque la base hace siete pasos de inicio (el `10_postgis` de la imagen y del 20 al 70). Si en tu computadora tarda más, se amplía, como allí.

La corrida en rojo (paso 3 de `SALIDA.md`), dos de las 19:

```text
  Failed No_apaga_la_regla_de_la_provincia [1 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null
[…]
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → la base lo aceptó: -1 filas (se deshace)
[…]
  Failed La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico [4 ms]
  Error Message:
     la base no firma la corrección con la cuenta del técnico
Assert.That(modificacion, Is.EqualTo("tramos_tecnico"))
  Expected string length 14 but was 9. Strings differ at index 0.
  Expected: "tramos_tecnico"
  But was:  "ana.carga"
[…]
Test Run Failed.
Total tests: 19
     Failed: 19
```

Se lee así. Ninguna prueba falla por un error de la base: fallan porque la base acepta lo que tenía que rechazar (`null` donde se esperaba un código) o porque la capa muestra lo que no debe. Ése es el rojo que cuenta, el que falla por lo que la prueba mira ([T-N5.2.1](#t-n5-2-1)); por eso se lee el mensaje y no sólo el recuento. Si una prueba cae por otra cosa (un error de la base que no es el que mira), ese rojo no cuenta: se corrige la prueba o la falla y se vuelve a correr desde una base nueva. Dos detalles: el `-1 filas` es lo que devolvió `ALTER TABLE`, que no toca filas; y `No_cambia_un_bacheo` da en rojo `0 filas`, porque `Bacheos` está vacía (la orden, sin `WHERE`, no tocó ninguna), y aun así es rojo: la prueba mira el permiso, no las filas.

La corrida en verde (paso 6), cuatro de las 19; los mensajes de `23514` y `23505` están en la tabla de arriba:

```text
   NUnit3TestExecutor discovered 19 of 19 NUnit test cases using Current Discovery mode, Non-Explicit run
[…]
  Passed La_capa_publicada_no_muestra_la_baja_y_la_tabla_si [6 ms]
  Standard Output Messages:
 SELECT count(*) FROM capa_tramos WHERE "Codigo" = 'RN99980510' → 0
 SELECT count(*) FROM "Tramos" WHERE "Codigo" = 'RN99980510' → 1
[…]
  Passed No_apaga_la_regla_de_la_provincia [< 1 ms]
  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → SqlState 42501: must be owner of table Tramos
[…]
  Passed La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS [4 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → SqlState 42501: permission denied for table Tramos
 SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)
[…]
  Passed La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico [1 ms]
  Standard Output Messages:
 SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
 SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → tramos_tecnico
[…]
Test Run Successful.
Total tests: 19
     Passed: 19
```

Se lee así. La cuenta del técnico no apaga la regla: para eso habría que ser la dueña de las tablas (`must be owner`), y la falla lo muestra al meterla en ese rol. La corrección de QGIS queda firmada `tramos_tecnico` aunque el alta siga siendo de `ana.carga`, porque la cuenta del técnico no está en el rol de la aplicación y la base firma con su nombre (la fila E3 de [T-N5.4.1](#t-n5-4-1)). Sin las reglas, con el técnico dentro del rol, la corrección quedó a nombre de `ana.carga`: es la falla provocada 2 de EJ-N5.8 al revés; allí la aplicación salía del rol, aquí el técnico entra. La aplicación no pisa la línea porque su cuenta no tiene permiso sobre la columna `Geometria` (los permisos por columna de EJ-N9.4, [T-N9.3.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-2)). Ese permiso falta para todos los tramos, corregidos o no, y el alta de EJ-N3.15 no manda línea: lo que la prueba demuestra es que la cuenta de la aplicación no escribe la geometría, y por eso no puede pisar la línea que corrigió el técnico. La segunda aserción, la línea igual a la del técnico, no se pone en rojo: `IntentarAsync` deshace siempre, y en la corrida en rojo la base aceptó la orden y la línea siguió igual. Lo que muestra es otra cosa: un intento aceptado no deja rastro en la base. La regla de la provincia no mira quién escribe: rechaza igual al técnico y a la aplicación. Y la cuenta de consulta ve la baja en la tabla y no en la capa: lo que no aparece en el mapa no se borró.

**Lo que este ejemplo no prueba.** QGIS mismo, que está en EJ-N9.4 y EJ-N9.5; la edición simultánea de dos técnicos, que la base no frena: queda la última que guarda ([T-N9.3.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-4)); el tramo incompleto en el dominio de la aplicación, que es de EJ-N5.7 ([T-N5.2.1](#t-n5-2-1)); y el formato del código. De la convivencia con QGIS, prueba sólo la línea: la cuenta del técnico cambia también el código y la ruta de un tramo, y la base no le impide a la cuenta de la aplicación cambiar esas dos columnas (los permisos por columna de EJ-N9.4); ninguna prueba mira esa corrección, ni la de la aplicación que cambia otra columna, como la superficie, de un tramo que el técnico ya corrigió. Del tramo incompleto, la prueba usa un tramo sin código y sin ruta: una capa que marcara sólo los que no tienen ninguno de los dos también pasaría, y la falla, que pone `false` en todos, no lo distingue. La prueba de acceso de consulta cubre la escritura sobre `Tramos` y `Bacheos`. «Sobre toda la base», como la pide el Plan, le falta la escritura en las demás tablas (`Zonas`, `Rutas`, `limite_provincia` y la historia de las migraciones) y la lectura: que la cuenta de consulta no lea más de lo que se le dio. Tampoco lo comprueba EJ-N9.5.

#### 5. Preguntas guía

- De la lista de la tarea 8, ¿qué casos escribís en el compromiso y cuáles dejás para los Bloques? ¿Qué frase del Plan lo decide?
  *Pista:* el primer bloque de la parte 2.
- Para el criterio 2 de HC-8, ¿qué prueba la API y qué prueba la base? ¿Qué quedaría sin medir si sólo existiera una de las dos?
  *Pista:* el segundo bloque de la parte 2 y su diagrama.
- La falla provocada 2 no da ningún error al escribir. ¿Qué prueba la detecta, y qué tendría que pasar para que la detectara una persona?
  *Pista:* la tabla de la falla provocada 2 y el párrafo «Se lee así» que la sigue.
- ¿Por qué el bacheo falla de otra manera que el tramo en la falla 2?
  *Pista:* `sin-el-rol.sql` y la salida de su consulta (`inserta_bacheos`), en la parte 4.
- ¿Por qué la prueba del límite está en verde con la cuenta de la aplicación, y por qué eso no es un agujero?
  *Pista:* el segundo bloque de la parte 2 y la fila de HC-8, 2 en la tabla de criterios.
- ¿Qué criterio de HC-8 no tiene prueba en EJ-N5.8, y qué le falta a la cadena para tenerla?
  *Pista:* «Lo que este ejemplo no prueba todavía», en la parte 4.
- Sin las reglas, la corrección del técnico quedó a nombre de `ana.carga`. ¿Qué cambió en la base, y qué prueba lo vio?
  *Pista:* el último «Se lee así» de EJ-N5.13, en la parte 4.
- ¿Cuándo no aplica? Cuando el caso no escribe en la base (una consulta sin reglas propias va en [U-N5.3](#u-n5-3)), o cuando es de un Bloque que el compromiso no construye.
  *Pista:* el bloque de EJ-N5.13 en la parte 4 y el contexto C3 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una prueba «de trazabilidad» que da de alta y mira que no haya error | La prueba lee el autor y la fecha con SQL y los compara con la persona y con el reloj de la base |
| La fecha se compara con `DateTime.Now` de la computadora de la prueba | La fecha se compara con dos lecturas del reloj de la base, antes y después |
| La modificación se prueba sólo con lo que la aplicación manda | La modificación intenta, además, reescribir el autor y la fecha del alta, y la prueba comprueba que no cambiaron |
| El compromiso intenta todos los casos de la tarea 8 | El compromiso escribe los de su alcance y deja los demás en la lista de casos de los Bloques (EJ-N5.13) |
| El criterio que no se puede probar se omite | El criterio que no se puede probar se nombra, con lo que falta |

**Antipatrones.**
- *El autor por omisión:* una prueba que no fija el autor y acepta el que venga no ve la falla 2.
- *Dar por probada la suplantación en la base* porque la API la rechaza, o al revés.
- *Limpiar con la cuenta de la aplicación:* no puede borrar; si la prueba lo necesita, está entrando con otra cuenta.
- *Códigos que se repiten entre pruebas:* con una cuenta que no borra, la segunda escritura choca con la primera.

**Puntos clave.**
- En el compromiso: el tramo y el bacheo con la cuenta de la aplicación, con fecha, autor y rechazo de la suplantación; lo demás, en los Bloques.
- La API pone el autor de la sesión; la base le cree sólo a la cuenta del rol, pone la fecha y no deja reescribir el alta.
- Sin el rol, nada da error y todo queda firmado por la cuenta: sólo las pruebas de autor lo ven.
- El criterio que la cadena todavía no permite probar se nombra.

#### 7. Anexo

El caso de prueba de base usa la plantilla de la guía, `Plantilla-Caso-De-Prueba.md`: una tabla por caso, con la pregunta que completa cada campo, que se presenta entera en [T-N5.6.1](#t-n5-6-1). Aquí, su campo propio de este capítulo, «Cuenta con que escribe», en un caso completo:

| Campo | Pregunta que lo completa | TC-801 |
| --- | --- | --- |
| `TC-` | ¿Qué id estable lo nombra? | TC-801 |
| Título | ¿Qué verifica? | El alta guarda el autor de la persona y la fecha del reloj de la base |
| Traza | ¿Qué criterio, de qué historia? | HC-8, 1 |
| Nivel | ¿Cuánto de lo real participa? ([T-N5.1.2](#t-n5-1-2)) | integración: caso de uso, EF Core y PostGIS |
| Capa | ¿Cuál es la capa más adentro donde se responde? ([T-N5.1.4](#t-n5-1-4)) | la base: el disparador |
| Prioridad | ¿Qué tan grave es que falle? | alta (ILUSTRATIVO: el caso no fija prioridades) |
| Tipo | ¿Positivo, negativo o borde? | positivo |
| Automatizado | ¿Dónde está la prueba? | `EscriturasConLaCuentaDeLaAppTests.cs`, `El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor` |
| Cuenta con que escribe | ¿Con qué cuenta de la base escribe? | `tramos_app`, en el rol `tramos_aplicacion` |
| Precondiciones | ¿Qué estado hace falta? | base recién levantada, con el esquema de EJ-N3.15 y el conjunto de ejemplo; ningún tramo `RN99990030` |
| Datos | ¿Qué valores? Siempre inventados | autor `ana.carga`; tramo `RN99990030`, de 0 a 12,5 km |
| Pasos | ¿Qué acciones? | 1. leer el reloj de la base · 2. dar de alta por el caso de uso · 3. leer el reloj · 4. leer la fila con SQL |
| Resultado esperado | ¿Qué se observa? | autor del alta y de la modificación `ana.carga`; fecha del alta entre las dos lecturas, igual a la de la modificación |
| Vista en rojo | ¿Qué falla provocada la pone en rojo? | la cuenta sin su rol (falla provocada 2): autor `tramos_app` |
| Origen | ¿Quién la escribió: a mano, generada con IA o desde la spec? ([T-N5.8.2](#t-n5-8-2)) | a mano |
| Poscondiciones | ¿En qué estado queda, y quién lo restaura? | el tramo queda escrito; `down -v` tira la base |

**Lista de verificación.**
- [ ] Cada caso del compromiso escribe con la cuenta de la aplicación y lee con SQL.
- [ ] El autor esperado es una persona fija, y la fecha se compara con el reloj de la base.
- [ ] La modificación intenta reescribir el alta, y la prueba comprueba que no cambió.
- [ ] Cada prueba de autor se vio en rojo con la cuenta sin su rol.
- [ ] El criterio que no se puede probar todavía está nombrado, con lo que falta.
- [ ] Los casos de los Bloques están en su lista (EJ-N5.13), con sus criterios.

**Fuentes.**
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/`, con su `SALIDA.md` (corrida del 2026-12-09); `Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/`, con su `SALIDA.md` (corrida del 2026-12-09); `Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada/`, que EJ-N5.13 usa por su ruta; `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/`, en `aa7a889`; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2 y §4.5. Consultadas el 2026-12-09.

<a id="t-n5-4-3"></a>
### T-N5.4.3 Aislar la base

Marca PPS: esencial (la base del Compose) · opcional (Testcontainers) · Escenarios: E4 · Ejemplos: EJ-N5.8 (ver la apertura): su `compose.yaml`; su variante con Testcontainers (AC, opcional, con `SALIDA-Testcontainers.md`); EJ-N6.11 (AC, complemento de Entorno: ver [T-N6.5.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A darle a las pruebas una base propia, que empieza en un estado conocido en cada corrida y no toca la de nadie: la del Compose del sistema, levantada desde cero y tirada al terminar. A dejar cada intento negativo en una transacción que se deshace. Y a reconocer la variante con un contenedor por corrida, levantado desde la prueba.

**Qué se necesita.** [T-N5.4.1](#t-n5-4-1) y el `compose.yaml` del sistema ([U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)).

Una prueba que escribe en la base deja rastro, y la siguiente lo encuentra. `PAN` lo resuelve sobre SQLite con un archivo por prueba o una sesión por caso; en el caso, el motor es PostgreSQL con PostGIS y la cuenta de la aplicación no puede borrar, así que ninguna prueba puede limpiar lo que escribió. La salida es una base para las pruebas, desde cero en cada corrida: la misma del sistema, con las mismas cuentas, el mismo esquema y la misma imagen, levantada con Compose antes de las pruebas y tirada con su volumen después. El Plan ya pide esa base: «Docker: base, API y panel en contenedores levantados juntos». La alternativa, un contenedor que la propia prueba levanta con Testcontainers, es opcional y corrió aparte, con su propia salida.

#### 2. Definición

**Pregunta: la de [T-N5.4.1](#t-n5-4-1).** ¿Cómo verifico lo que sólo la base sabe?

**Respuesta: sobre una base propia de las pruebas, que se levanta desde cero en cada corrida con el Compose del sistema (las mismas cuentas, el mismo esquema y la misma imagen) y se tira con su volumen al terminar.**

Resuelve que cada corrida parta del mismo estado y no dependa de la anterior ni de la base de nadie. `PAN` da el principio para una base compartida: «o un archivo por prueba, o un espacio de datos por prueba dentro del mismo archivo» (`PAN` §5.3), sobre SQLite. En PostgreSQL con PostGIS, un archivo por prueba no existe, y la cuenta de la aplicación no puede borrar para dejar un espacio limpio; lo que queda es una base nueva por corrida. Es, además, lo que el punto 4 de la definición de terminado pide del sistema: «el sistema levanta desde cero». **Qué no es:** limpiar al final con una cuenta que puede borrar, que obliga a entrar con otra cuenta y vuelve a la falla provocada 1; ni correr las pruebas contra la base de desarrollo de alguien, que tiene datos que la prueba no conoce.

**¿Cómo pruebo que la cuenta no puede hacer algo sin que la base quede cambiada si resulta que puede?**

**Respuesta: haciendo el intento dentro de una transacción que la prueba deshace siempre.**

Resuelve el aislamiento de las pruebas negativas, que son las que podrían romper la base para las demás. Así lo hace `LoQueLaCuentaDeLaAppNoPuedeTests` ([T-N5.4.1](#t-n5-4-1)): abre la transacción, intenta la orden y la deshace con `RollbackAsync` en el `finally`, así que la deshace también cuando la base la acepta y la aserción falla (la falla provocada 1). Sin el `finally`, en ese caso lo que descartaría el intento sería el cierre de la transacción sin confirmar al salir del `await using`; la documentación de Npgsql lo dice así de `NpgsqlTransaction`: «Disposes the transaction, rolling it back if it is still pending» (deshace la transacción si sigue pendiente). Lo que se observó, con el `finally`, es la segunda corrida de la falla 1: la base aceptó borrar el tramo y el bacheo y apagar el disparador, y después de la corrida el tramo y el bacheo seguían y el disparador seguía habilitado (`SALIDA.md`, paso 10c):

```text
$ docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos -c "SELECT (SELECT count(*) FROM \"Tramos\" WHERE \"Codigo\" = 'RN99990070') AS tramo_rn99990070, (SELECT count(*) FROM \"Bacheos\") AS bacheos, (SELECT tgenabled FROM pg_trigger WHERE tgname = 'TR_Tramos_Trazabilidad') AS disparador;"
 tramo_rn99990070 | bacheos | disparador 
------------------+---------+------------
                1 |       1 | O
(1 row)
```

`O` es «trigger fires in "origin" and "local" modes» (el disparador funciona), y un disparador apagado diría `D`, «trigger is disabled» (documentación de PostgreSQL 18, catálogo `pg_trigger`, columna `tgenabled`). **Qué no es:** el aislamiento de las escrituras. Las pruebas de [T-N5.4.2](#t-n5-4-2) confirman lo que escriben, porque lo que comprueban es justamente lo que queda guardado; para ellas, el aislamiento es la base nueva.

Un término de apoyo. **Testcontainers:** una biblioteca que crea, desde el código de la prueba, los contenedores que la prueba necesita, y los borra al terminar; su paquete para PostgreSQL es `Testcontainers.PostgreSql`.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo corre cada vez sobre una base recién sembrada con el conjunto de ejemplo; la fecha y el autor que mira son los de HC-8, que el caso asigna a E1 y E2 | — |
| E2 | El alta del bacheo, igual, sobre el tramo que la misma prueba acaba de dar de alta | — |
| E3 | En los Bloques, la misma base sirve a las pruebas de las otras cuentas (EJ-N5.13) | C3: Bloque 1 |
| E4 | Es la demostración desde cero aplicada a las pruebas: la base se crea, se migra y se siembra sin pasos a mano, y se tira al terminar | El pipeline que la levanta en cada integración es del complemento de Entorno ([U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)); qué suites corren, de [U-N5.8](#u-n5-8) |
| E5, E6 | No aplica: extensión opcional | — |
| E7 | No aplica: va antes del código | — |

#### 4. Ejemplos concretos

El paso del caso conducido es la demostración desde cero de E4 (HC-9: «cuando corro las pruebas de integración, entonces cada escritura … se prueba contra PostgreSQL con PostGIS real, no contra una base simulada»), aplicada a la suite de este capítulo. Entra el Compose del sistema ([T-N6.5.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-1)); sale un `compose.yaml` de las pruebas, que [U-N5.8](#u-n5-8) puede correr en cada integración.

**EJ-N5.8 (ver la apertura).** Este tema usa su `compose.yaml`, sus guiones de inicio, el generador del esquema, la espera hasta que la base está lista y la variante con Testcontainers.

**La base y las pruebas, juntas.** `compose.yaml`, completo. El servicio `db` es el del sistema del caso ([T-N6.5.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-1): la misma imagen, sus dos cuentas, los guiones de inicio montados de a uno y la misma espera; `20-cuentas.sh` suma los roles de la trazabilidad), con el esquema de EJ-N3.15 en lugar del de la integración. Lo que suma es el servicio `pruebas`.

```yaml
# EJ-N5.8 · Las pruebas de escritura contra PostGIS real, con la cuenta de la aplicación.
# La base es la del sistema (misma imagen y mismo arranque que ID-1, con sus dos cuentas) con el esquema de EJ-N3.15,
# que ya tiene la fecha y el autor del tramo. A las cuentas de ID-1 se suman los dos roles de la trazabilidad y
# tramos_app dentro de tramos_aplicacion (db/20-cuentas.sh). Se corre desde esta carpeta, con las claves en un archivo
# FUERA del repositorio (copia de .env.example):
#   docker compose --env-file ../../../../pruebas.env up -d --wait db     # la base, vacía, migrada y sembrada
#   docker compose --env-file ../../../../pruebas.env run --rm pruebas    # las pruebas, con la cuenta tramos_app
#   docker compose --env-file ../../../../pruebas.env down -v             # todo abajo, también el volumen
# La cuenta de la aplicación no borra: las pruebas no pueden limpiar lo que escriben. Cada corrida empieza con una
# base nueva (down -v al terminar).

name: ej-n5-8

services:
  db:
    image: postgis/postgis:18-3.7          # etiqueta fija, nunca latest; la misma de la base del sistema
    environment:
      POSTGRES_DB: tramos
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:?falta POSTGRES_PASSWORD en el archivo de variables}
      TRAMOS_DUENIO_CLAVE: ${TRAMOS_DUENIO_CLAVE:?falta TRAMOS_DUENIO_CLAVE en el archivo de variables}
      TRAMOS_APP_CLAVE: ${TRAMOS_APP_CLAVE:?falta TRAMOS_APP_CLAVE en el archivo de variables}
    volumes:
      # Con PostgreSQL 18 el volumen va en /var/lib/postgresql, nunca en /var/lib/postgresql/data.
      - datos:/var/lib/postgresql
      # Lo que la imagen corre una sola vez, cuando el volumen está vacío, en orden alfabético.
      # Se montan de a uno: montar la carpeta entera taparía el 10_postgis.sh que trae la imagen.
      - ./db/20-cuentas.sh:/docker-entrypoint-initdb.d/20-cuentas.sh:ro
      - ./db/30-esquema.sh:/docker-entrypoint-initdb.d/30-esquema.sh:ro
      - ./db/esquema.sql:/esquema/esquema.sql:ro
      # Las zonas y las rutas del conjunto de datos de ejemplo, por su ruta en el repositorio, sin copiarlas.
      - ../../01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/datos.sql:/docker-entrypoint-initdb.d/50-datos.sql:ro
    healthcheck:
      # «Lista», no «corriendo»: por TCP (-h 127.0.0.1) sólo contesta el servidor definitivo, no el temporal del inicio.
      test: ["CMD", "pg_isready", "-h", "127.0.0.1", "-U", "tramos_app", "-d", "tramos"]
      interval: 10s
      timeout: 3s
      retries: 5
      start_period: 60s
      start_interval: 1s
    # Sin «ports»: la base no se publica en el equipo; las pruebas la alcanzan por la red del proyecto, como «db».

  pruebas:
    image: mcr.microsoft.com/dotnet/sdk:10.0.403
    profiles: ["pruebas"]                   # «up» no lo levanta; corre con «run --rm pruebas»
    user: ${PRUEBAS_USUARIO:-1000:1000}
    working_dir: /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App
    volumes:
      # El repositorio entero, sólo lectura: el proyecto de pruebas usa el código de EJ-N3.15 por su ruta.
      - ../../..:/repo:ro
    environment:
      HOME: /tmp
      DOTNET_NOLOGO: "1"
      DOTNET_CLI_TELEMETRY_OPTOUT: "1"
      # La variable propia de las pruebas con base (nunca la de la API), con la cuenta de la aplicación.
      ConnectionStrings__TramosPruebas: Host=db;Port=5432;Database=tramos;Username=tramos_app;Password=${TRAMOS_APP_CLAVE:?falta TRAMOS_APP_CLAVE en el archivo de variables}
    depends_on:
      db:
        condition: service_healthy
    # bin/ y obj/ van a /tmp (--artifacts-path): el repositorio queda como estaba.
    command: ["dotnet", "test", "EJ-N5.8-PostGIS-Cuenta-App.slnx", "--artifacts-path", "/tmp/artefactos",
              "--logger", "console;verbosity=detailed"]

volumes:
  datos:
```

Lo que decide el aislamiento, línea por línea:
- **`datos:/var/lib/postgresql`**, un volumen con nombre: la base vive ahí, y `down -v` lo borra. Con PostgreSQL 18, el volumen va en `/var/lib/postgresql`, nunca en `…/data` ([T-N6.5.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-1)); el registro de la base, en el paso 7b de `SALIDA.md`, muestra dónde quedan los datos: `/var/lib/postgresql/18/docker`.
- **Los guiones de `/docker-entrypoint-initdb.d`** corren una sola vez, cuando el volumen está vacío ([T-N6.5.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-1)). Por eso cada corrida con volumen nuevo crea las cuentas, aplica el esquema y siembra los datos, y una corrida sobre un volumen viejo no lo hace.
- **Sin `ports`:** la base no se publica en la computadora; el contenedor de las pruebas la alcanza por la red del proyecto, con el nombre `db`.
- **`ConnectionStrings__TramosPruebas`:** la variable propia de las pruebas, con `tramos_app`. Es la que la falla provocada 1 cambia con `-e`.
- **`profiles: ["pruebas"]`:** `up` no levanta el contenedor de las pruebas; corre sólo con `run --rm pruebas`, y se borra al terminar.
- **El repositorio en sólo lectura y `--artifacts-path /tmp/artefactos`:** la compilación deja `bin/` y `obj/` dentro del contenedor, y el repositorio queda como estaba.
- **`depends_on` con `service_healthy`:** las pruebas esperan a que la base esté lista, no sólo corriendo ([T-N6.5.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-2)).

**Las variables.** `.env.example`, completo. Las claves van en un `.env` que no se versiona; en este ejemplo, una copia fuera del clon, como dice el archivo. Los valores de ejemplo son ILUSTRATIVOS. Las líneas `${…:?falta …}` de `compose.yaml` llevan el mensaje para cuando una clave falta. Con un archivo de variables sin `TRAMOS_APP_CLAVE`, `up` sale con 1 antes de crear nada y dice `required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables`, una vez por la base y otra por la cadena de conexión de las pruebas (`SALIDA.md`, paso 12a).

```text
# Plantilla de las variables de EJ-N5.8. Copiala FUERA del repositorio (por ejemplo, a ../../../../pruebas.env,
# al lado de la carpeta del clon) y completá las claves. La copia con las claves nunca se versiona.
# Compose la lee con --env-file. Si una clave queda vacía, Compose se detiene y dice cuál falta.

# La cuenta de administración de PostgreSQL (postgres). Sólo la usan la imagen y quien administra.
POSTGRES_PASSWORD=
# La dueña de las tablas (tramos_duenio): con ella se aplica el esquema.
TRAMOS_DUENIO_CLAVE=
# La cuenta de la aplicación (tramos_app): con ella escriben la API y estas pruebas.
TRAMOS_APP_CLAVE=

# Con qué usuario corre el contenedor de las pruebas: el tuyo, el que dan «id -u» e «id -g».
PRUEBAS_USUARIO=1000:1000
```

Y `.gitignore`, para que una copia con claves que alguien deje en la carpeta no entre al repositorio:

```text
# Las claves no entran al repositorio: la copia de .env.example va fuera de la carpeta del clon.
# Por si alguien la deja aquí, tampoco entra.
.env
*.env
```

**Las cuentas.** `db/20-cuentas.sh`, completo. Crea las cuentas como la base del sistema y suma los dos roles de la trazabilidad, con la cuenta de administración, porque la dueña no puede crear roles. La línea que la falla provocada 2 deshace es `GRANT tramos_aplicacion TO tramos_app`.

```bash
#!/bin/bash
# 20-cuentas.sh · lo corre la imagen de PostGIS una sola vez: cuando el volumen está vacío y crea la base.
# Las cuentas, como en la base del sistema (ID-1): la dueña de las tablas y la de la aplicación. Las claves llegan
# del entorno del servicio (compose.yaml las toma del archivo de variables, que no está en el repositorio).
#
# Lo que se suma a ID-1: los dos roles de la trazabilidad, que la migración Trazabilidad de EJ-N3.15 usa
# (tramos_aplicacion y tramos_qgis), se crean aquí, con la cuenta de administración, porque la dueña no puede crear
# roles; la migración los encuentra y no los vuelve a crear. Y la cuenta de la aplicación entra en el rol
# tramos_aplicacion: de ese rol saca sus permisos, y por ese rol la base le cree el autor que manda.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  -v clave_duenio="$TRAMOS_DUENIO_CLAVE" -v clave_app="$TRAMOS_APP_CLAVE" <<'SQL'
CREATE ROLE tramos_duenio LOGIN PASSWORD :'clave_duenio';  -- dueña de las tablas: aplica el esquema
CREATE ROLE tramos_app    LOGIN PASSWORD :'clave_app';     -- la API: lee, da de alta y modifica; no borra
CREATE ROLE tramos_aplicacion NOLOGIN;                     -- los permisos de la vía de la aplicación
CREATE ROLE tramos_qgis       NOLOGIN;                     -- los de la vía de QGIS (aquí no escribe nadie con él)
GRANT tramos_aplicacion TO tramos_app;
-- La base pasa a ser de la dueña; con PostgreSQL 15 o más, el esquema public es de quien es dueño de la base.
ALTER DATABASE tramos OWNER TO tramos_duenio;
SQL
```

**El esquema, como la dueña.** `db/30-esquema.sh`, completo. Aplica `esquema.sql` con `SET ROLE tramos_duenio`, así las tablas quedan de la dueña y no de `postgres`; por eso la cuenta de la aplicación no puede apagar el disparador («must be owner of table Tramos»).

```bash
#!/bin/bash
# 30-esquema.sh · lo corre la imagen de PostGIS una sola vez, después de 20-cuentas.sh.
# Aplica el esquema como la dueña (SET ROLE). esquema.sql es el script de las tres migraciones del caso de EJ-N3.15
# (Inicial, Bacheos y Trazabilidad), generado con dotnet ef (generar-esquema.sh): trae las tablas, los permisos de
# tramos_aplicacion sin DELETE y el disparador de la fecha y del autor. La cuenta de la aplicación no recibe ningún
# permiso suelto: los tiene por el rol (20-cuentas.sh).
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
SET ROLE tramos_duenio;
\i /esquema/esquema.sql
SQL
```

**De dónde sale el esquema.** `db/esquema.sql` no se escribe a mano: es el script de las migraciones de EJ-N3.15, generado con `dotnet ef migrations script` ([U-N2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3)) sobre una copia de la carpeta, sin tocar el repositorio. `db/generar-esquema.sh`, completo:

```bash
#!/bin/bash
# generar-esquema.sh · vuelve a generar db/esquema.sql desde las migraciones de EJ-N3.15 (el paso de la cadena que ya
# tiene la fecha y el autor del tramo). Corre dentro del contenedor del SDK, con el repositorio en /repo (sólo lectura)
# y la carpeta db/ en /salida (la orden está en el README.md). Copia lo que necesita a /tmp, sin bin/ ni obj/, y
# compila ahí: el repositorio no se toca.
set -euo pipefail
EJ=Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion
mkdir -p /tmp/repo
cd /repo
cp -r global.json Directory.Packages.props .config /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$EJ" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$EJ"
# dotnet ef arma el contexto con la configuración de la API, que pide la cadena aunque no se conecte.
export ConnectionStrings__Tramos="Host=localhost;Database=sin_conexion"
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet tool restore"; dotnet tool restore
echo "\$ dotnet build src/EJ-N3.15.Tramos.WebAPI"; dotnet build src/EJ-N3.15.Tramos.WebAPI -v q -nologo
echo "\$ dotnet ef migrations script --context TramosDbContext ..."
dotnet ef migrations script --context TramosDbContext --project src/EJ-N3.15.Tramos.Infrastructure \
  --startup-project src/EJ-N3.15.Tramos.WebAPI --no-build -o /salida/esquema.sql
wc -l /salida/esquema.sql
```

Desde la raíz del repositorio:

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro \
  -v "$PWD/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db":/salida \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/generar-esquema.sh
```

El paso 1 de `SALIDA.md`:

```text
$ docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro -v "$PWD/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db":/salida mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/generar-esquema.sh   # desde la raíz del repositorio
$ dotnet --version
10.0.403
$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
$ dotnet build src/EJ-N3.15.Tramos.WebAPI

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:16.91
$ dotnet ef migrations script --context TramosDbContext ...
116 /salida/esquema.sql
[rc=0]
```

El script sale sin `--idempotent`, porque la imagen lo aplica una sola vez, sobre una base vacía. Si la migración de EJ-N3.15 cambia, el esquema de las pruebas se vuelve a generar con la misma orden.

**Una base que no llegó a estar lista no es una prueba en rojo.** En la computadora donde corrió, un segundo archivo de Compose, que no está en el repositorio, limitó la CPU de la base. Con media CPU, la base estuvo lista a tiempo en los pasos 3 y 8, y no en dos intentos de la falla provocada 1, con la computadora cargada (pasos 7a y 7b de `SALIDA.md`; la prueba que pasa una vez y falla otra es de [T-N5.5.4](#t-n5-5-4)):

```text
2026-12-09T11:40:19-03:00
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Volume guias-g2a-n58_datos Creating 
 Network guias-g2a-n58_default Creating 
 Volume guias-g2a-n58_datos Created 
 Network guias-g2a-n58_default Created 
 Container guias-g2a-n58-db-1 Creating 
 Container guias-g2a-n58-db-1 Created 
 Container guias-g2a-n58-db-1 Starting 
 Container guias-g2a-n58-db-1 Started 
 Container guias-g2a-n58-db-1 Waiting 
container guias-g2a-n58-db-1 is unhealthy
[rc=1]
2026-12-09T11:42:40-03:00
$ docker compose --env-file ../../../../pruebas.env logs db
[…]
db-1  | running bootstrap script ... ok
db-1  | performing post-bootstrap initialization ... ok
[rc=0]
[…]
$ docker compose --env-file ../../../../pruebas.env run --rm -e "ConnectionStrings__TramosPruebas=Host=db;Port=5432;Database=tramos;Username=postgres;Password=$POSTGRES_PASSWORD" pruebas
 Container guias-g2a-n58-db-1 Running 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Error dependency db failed to start
dependency failed to start: container guias-g2a-n58-db-1 is unhealthy
[rc=1]
```

La base seguía inicializándose (el registro termina en `performing post-bootstrap initialization ... ok`) y `pg_isready` respondía `no response` cinco veces seguidas. Compose la dio por no sana y no corrió las pruebas: `dependency failed to start`, código de salida 1. Con una CPU, la base llegó a lista en 107 segundos (paso 7c):

```text
2026-12-09T11:44:04-03:00
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Network guias-g2a-n58_default Creating 
 Volume guias-g2a-n58_datos Creating 
 Volume guias-g2a-n58_datos Created 
 Network guias-g2a-n58_default Created 
 Container guias-g2a-n58-db-1 Creating 
 Container guias-g2a-n58-db-1 Created 
 Container guias-g2a-n58-db-1 Starting 
 Container guias-g2a-n58-db-1 Started 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Healthy 
[rc=0]
2026-12-09T11:45:51-03:00
```

Dos lecturas. La primera: el código 1 de esa corrida no es una prueba en rojo, porque las pruebas no corrieron; quien mira sólo el código de salida confunde las dos cosas, y la salida de `dotnet test` («Total tests») es la que dice si hubo pruebas. La segunda: la espera hasta `service_healthy` es la que impidió que las pruebas corrieran sobre una base a medio crear, sin cuentas ni esquema; los parámetros de esa espera (`start_period`, `interval`, `retries`) se explican en [T-N6.5.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-2).

Si te pasa, se sigue como en `SALIDA.md` (pasos 7a a 7c): se mira el registro de la base, se la tira con su volumen (a medio crear, la imagen no vuelve a correr sus guiones sobre un volumen que ya tiene datos) y se la levanta de nuevo:

```bash
docker compose --env-file ../../../../pruebas.env logs db
docker compose --env-file ../../../../pruebas.env down -v
docker compose --env-file ../../../../pruebas.env up -d --wait db
```

Si en tu computadora la base tarda más que la espera, se amplía `start_period` en `compose.yaml`, como explica [T-N6.5.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-2).

**Lo que quedó encendido.** Nada: el paso 9 de `SALIDA.md` busca contenedores y volúmenes con el nombre del proyecto y no encuentra ninguno. Comprobarlo es parte de aislar: un volumen viejo hace que la siguiente corrida no cree las cuentas ni el esquema.

**La variante opcional: un contenedor por corrida, desde la prueba.** `ConTestcontainers/BaseDeUnSoloUsoTests.cs`, en la carpeta de pruebas de EJ-N5.8; aquí va el armado de la base y lo demás se lee en esa ruta. Levanta su propia base con `Testcontainers.PostgreSql` 4.17.0, con la imagen del proyecto y los mismos guiones de `db/`, y entra con la cuenta de la aplicación.

```csharp
// ConTestcontainers/BaseDeUnSoloUsoTests.cs (fragmento)
[Explicit("Variante opcional: levanta su propio contenedor desde la prueba y pide acceso a Docker.")]
[Category("Testcontainers")]
public class BaseDeUnSoloUsoTests
{
    private const string Imagen = "postgis/postgis:18-3.7";
    // …
        _base = new PostgreSqlBuilder(Imagen)
            .WithDatabase("tramos")
            .WithEnvironment("TRAMOS_DUENIO_CLAVE", _claveDeLaDuenia)
            .WithEnvironment("TRAMOS_APP_CLAVE", _claveDeLaApp)
            // Los mismos guiones que monta compose.yaml, copiados al contenedor antes de arrancar.
            .WithResourceMapping(File.ReadAllBytes(Path.Combine(ejemplo, "db", "20-cuentas.sh")),
                FilePath.Of("/docker-entrypoint-initdb.d/20-cuentas.sh"))
            .WithResourceMapping(File.ReadAllBytes(Path.Combine(ejemplo, "db", "30-esquema.sh")),
                FilePath.Of("/docker-entrypoint-initdb.d/30-esquema.sh"))
            .WithResourceMapping(File.ReadAllBytes(Path.Combine(ejemplo, "db", "esquema.sql")),
                FilePath.Of("/esquema/esquema.sql"))
            .WithResourceMapping(File.ReadAllBytes(datos), FilePath.Of("/docker-entrypoint-initdb.d/50-datos.sql"))
            .Build();
```

Compila con el resto, y `dotnet test` sin filtro no la corre: `[Explicit]` la deja afuera. En la corrida del paso 12b, con el motivo de hoy:

```text
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba y pide acceso a Docker.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [7 ms]
```

**La variante, corrida.** Se pide por su categoría, y la prueba tiene que poder manejar Docker. En el servicio `pruebas` no correría, porque ese contenedor no tiene acceso a Docker. La corrida usó el contenedor del SDK con el socket de Docker de la computadora montado (`/var/run/docker.sock`, la entrada por la que se le dan órdenes a Docker), sólo para esa orden: el contenedor sale con `--rm` y el socket se desmonta con él. Quien recibe el socket manda sobre el Docker de la computadora, que corre como `root` salvo en su modo sin root: puede, por ejemplo, levantar otro contenedor con la carpeta raíz de la computadora montada. La documentación de Docker lo resume así: «only trusted users should be allowed to control your Docker daemon» (sólo usuarios de confianza deberían poder manejar Docker). Por eso el socket se monta sólo con una imagen de confianza, con su etiqueta fija, y sólo en la orden que lo necesita. Desde la raíz del repositorio:

```bash
docker run --rm --user "$(id -u):$(id -g)" --group-add "$(getent group docker | cut -d: -f3)" -e HOME=/tmp \
  -v /var/run/docker.sock:/var/run/docker.sock -v "$PWD":/repo:ro \
  -w /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App mcr.microsoft.com/dotnet/sdk:10.0.403 \
  dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --artifacts-path /tmp/artefactos \
  --filter "Category=Testcontainers" --logger "console;verbosity=detailed"
```

Con Docker en tu computadora y sin contenedor, la orden equivalente es `dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --filter "Category=Testcontainers"`, desde la carpeta del ejemplo; así no se corrió (SIN VERIFICAR). Lo que pasa sin acceso a Docker sí se corrió: la misma orden, sin el socket ni el grupo `docker`, termina en rojo (`[rc=1]`, `Failed: 1`) con `OneTimeSetUp: DotNet.Testcontainers.Builders.DockerUnavailableException : Docker is either not running or misconfigured.` y `Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'` (`SALIDA-Testcontainers.md`, «Falla provocada»). No se saltea: falla, y por eso la CI la deja afuera con su categoría ([U-N5.8](#u-n5-8)). La salida, de `SALIDA-Testcontainers.md`, con los contenedores de Testcontainers antes, al terminar y diez segundos después (`[fin]` cierra cada lista):

```text
$ docker ps -a --filter label=org.testcontainers (antes)
[fin]
[…]
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Explicit run
Cuenta: tramos_app; en tramos_aplicacion: True

  Passed La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [165 ms]
[…]
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 50.1655 Seconds
[rc=0]
[…]
$ docker ps -a --filter label=org.testcontainers (al terminar)
testcontainers-ryuk-dcf801b8-7c64-4524-929c-9c0f1414dce5 testcontainers/ryuk:0.14.0 Up About a minute
[fin]
[…]
$ docker ps -a --filter label=org.testcontainers (segunda mirada)
[fin]
```

Se lee así. El filtro por categoría elige la prueba aunque lleve `[Explicit]` («Explicit run»). La base que levantó la prueba, con `postgis/postgis:18-3.7`, corrió los guiones de `db/`, y la cuenta de la aplicación entró en su rol. La página del módulo de PostgreSQL de Testcontainers muestra la imagen `postgres:15.1` («`new PostgreSqlBuilder("postgres:15.1").Build()`») y no nombra PostGIS (se buscó «postgis» en la página entera); la corrida muestra que la imagen de PostGIS del proyecto también sirve. Al terminar, la base ya no estaba y quedaba Ryuk, el contenedor auxiliar de Testcontainers, que según su documentación borra lo que quedó: «After the tests are finished — whether they are successful or not — Moby Ryuk will take care of the remaining Docker resources and removes them». Diez segundos después se había ido solo. Su imagen es la que pide `Testcontainers` 4.17.0, `testcontainers/ryuk:0.14.0` (digest `sha256:7c1a8a9a47c780ed0f983770a662f80deb115d95cce3e2daa3d12115b8cd28f0`): una imagen más que la del proyecto. El motivo de `[Explicit]` y el comentario del archivo dicen que la variante pide acceso a Docker, y el comentario remite a esta corrida, en `SALIDA-Testcontainers.md`.

| | Base del Compose (esencial) | Testcontainers (opcional) |
| --- | --- | --- |
| Quién levanta la base | Compose, antes de las pruebas | la prueba, en su `OneTimeSetUp` |
| Cuándo se tira | `down -v`, al terminar | al terminar la clase; y Ryuk, si queda algo |
| Qué base es | la del sistema: mismas cuentas, esquema, imagen y espera | la misma imagen y los mismos guiones, copiados al contenedor |
| Qué pide | Docker con Compose | que la prueba maneje Docker; la imagen de Ryuk |
| Estado en esta guía | corrida: 10 de 10 y dos fallas provocadas | corrida: 1 de 1; falla provocada: sin acceso a Docker, en rojo |

Las versiones: PostgreSQL 18.7 con PostGIS 3.7.0, de la imagen fija `postgis/postgis:18-3.7`. La versión 19 de PostgreSQL salió el 2026-11-19, según el sitio de PostgreSQL; esta guía no la corrió, y que Npgsql 10.0.3 la soporte está SIN VERIFICAR. La etiqueta fija evita que una corrida reciba otra versión sin que nadie lo decida.

#### 5. Preguntas guía

- ¿Por qué las pruebas de EJ-N5.8 no pueden limpiar la base, y qué hace el ejemplo en su lugar?
  *Pista:* el primer bloque de la parte 2 y la línea `datos:/var/lib/postgresql` del `compose.yaml`, en la parte 4.
- Corrés las pruebas dos veces seguidas sin `down -v`. ¿Qué pasa con los guiones de inicio en la segunda corrida, y por qué las escrituras se van a encontrar con lo que dejó la primera?
  *Pista:* «Los guiones de `/docker-entrypoint-initdb.d`», en la parte 4, y los códigos fijos de [T-N5.4.2](#t-n5-4-2).
- ¿Por qué las pruebas negativas deshacen su transacción y las de escritura confirman la suya?
  *Pista:* el segundo bloque de la parte 2.
- Una corrida termina con código 1 y no hay ninguna línea `Failed`. ¿Qué pasó, y dónde lo mirás?
  *Pista:* «Una base que no llegó a estar lista no es una prueba en rojo», en la parte 4.
- ¿Qué necesita la variante con Testcontainers que la base del Compose no necesita, y cómo comprobás que no dejó nada encendido?
  *Pista:* «La variante, corrida», en la parte 4, su salida y la tabla que la sigue.
- ¿Por qué el esquema de las pruebas se genera desde las migraciones y no se escribe a mano?
  *Pista:* «De dónde sale el esquema», en la parte 4, y [U-N2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3).
- ¿Cuándo no aplica? Cuando la prueba no toca la base ([U-N5.2](#u-n5-2)), o cuando el motor del sistema es un archivo que la prueba puede crear y borrar, como el SQLite del laboratorio (`PAN` §5.2 y §5.3).
  *Pista:* el primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Las pruebas usan la base de desarrollo de quien las corre | Las pruebas tienen su base, levantada desde cero y tirada con su volumen |
| La base de las pruebas tiene su propio esquema, escrito a mano | El esquema sale de las migraciones del sistema, con un script que lo vuelve a generar |
| La base se publica en un puerto de la computadora «para probar» | La base no se publica; las pruebas la alcanzan por la red del proyecto |
| Las pruebas arrancan apenas el contenedor está corriendo | Las pruebas esperan a que la base esté lista (`service_healthy`) |
| Las claves van en `compose.yaml` | Las claves van en un archivo fuera del clon, con `.env.example` en el repositorio |
| La imagen va con `latest` | La imagen va con su etiqueta fija, y la salida anota su digest |

**Antipatrones.**
- *Limpiar con el superusuario* para que la cuenta de la aplicación pueda volver a escribir: vuelve la falla provocada 1.
- *El volumen que sobrevive:* sin `down -v`, la segunda corrida no crea cuentas ni esquema y encuentra los datos de la primera.
- *Leer el código de salida como resultado de las pruebas:* una base que no llegó a estar lista también da 1.
- *Dar por corrida una variante compilada.*

**Puntos clave.**
- La base de las pruebas es la del sistema, desde cero en cada corrida, y se tira con su volumen.
- Los intentos negativos van en una transacción que se deshace; las escrituras confirman y el aislamiento es la base nueva.
- Las pruebas esperan a la base lista; un código 1 sin `Total tests` no es un rojo.
- Testcontainers es opcional: corrió con la imagen de PostGIS, pide que la prueba maneje Docker y suma la imagen de Ryuk.

#### 7. Anexo

El servicio de las pruebas en `compose.yaml` es el artefacto de este tema. Comentado, por partes:

| Parte | Pregunta que la guía |
| --- | --- |
| `image` de la base | ¿Es la del sistema, con su etiqueta fija? ¿La salida anota su digest? |
| `volumes` de la base | ¿El volumen es con nombre, en la ruta que pide la versión, y se tira con `down -v`? ¿Los guiones se montan de a uno? |
| Los guiones de inicio | ¿Crean las mismas cuentas que el sistema, y la de la aplicación entra en su rol? ¿El esquema se aplica como la dueña? |
| `healthcheck` | ¿Pregunta si la base está lista, no sólo si corre? |
| `ports` | ¿Hace falta publicar la base? |
| El servicio `pruebas` | ¿Usa la imagen del SDK fijada? ¿Monta el repositorio en sólo lectura? ¿Deja `bin/` y `obj/` fuera? |
| La variable | ¿Es la propia de las pruebas, con la cuenta de la aplicación? |
| `depends_on` | ¿Espera a `service_healthy`? |
| Las claves | ¿Salen de un archivo fuera del clon? ¿Compose se detiene si falta una? |

**Lista de verificación.**
- [ ] Cada corrida empieza con un volumen nuevo y termina con `down -v`.
- [ ] Al terminar, no queda ningún contenedor ni volumen del proyecto.
- [ ] El esquema sale de las migraciones, con su script de generación.
- [ ] La base no se publica en la computadora.
- [ ] Las pruebas esperan a la base lista, y la salida muestra `Total tests`.
- [ ] Las claves no están en el repositorio.
- [ ] La variante con Testcontainers, si se usa, tiene su propia `SALIDA.md`.

**Fuentes.**
- `PAN`, §5.2 y §5.3 (ver [T-N5.4.1](#t-n5-4-1)).
- Testcontainers for .NET, [*PostgreSQL*](https://dotnet.testcontainers.org/modules/postgres/) y [*Resource Reaper*](https://dotnet.testcontainers.org/api/resource_reaper/).
- NuGet: [`Testcontainers.PostgreSql` 4.17.0](https://www.nuget.org/packages/Testcontainers.PostgreSql/4.17.0), publicada el 2026-11-16, la vigente; [`NUnit` 4.3.2](https://www.nuget.org/packages/NUnit/4.3.2), publicada el 2024-12-28; [`NUnit3TestAdapter` 5.0.0](https://www.nuget.org/packages/NUnit3TestAdapter/5.0.0), publicada el 2025-02-07; [`Microsoft.NET.Test.Sdk` 17.14.0](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.14.0), publicada el 2025-05-20; [`Microsoft.EntityFrameworkCore` 10.0.12](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/10.0.12), publicada el 2026-09-08; [`Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3](https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL/10.0.3), publicada el 2026-07-10.
- Npgsql, [*NpgsqlTransaction*](https://www.npgsql.org/doc/api/Npgsql.NpgsqlTransaction.html), referencia de la API (la página no indica versión).
- PostgreSQL 18, [*pg_trigger*](https://www.postgresql.org/docs/18/catalog-pg-trigger.html), documentación oficial: la columna `tgenabled` (consultada el 2026-12-09).
- Docker, [*Docker Engine security*](https://docs.docker.com/engine/security/): «only trusted users should be allowed to control your Docker daemon» y «This daemon requires `root` privileges unless you opt-in to Rootless mode».
- PostgreSQL, [*Appendix A. PostgreSQL Error Codes*](https://www.postgresql.org/docs/18/errcodes-appendix.html), donde la página anuncia «November 19, 2026: PostgreSQL 19 Released!».
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/`, con su `SALIDA.md` y su `SALIDA-Testcontainers.md` (corridas del 2026-12-09 y del 2026-12-10); `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/`, en `aa7a889`.
- Consultadas el 2026-12-09.

<a id="u-n5-5"></a>
## U-N5.5 E2E y componentes

Marca PPS: opcional (el Plan de Trabajo de la PPS no nombra las pruebas de punta a punta; la unidad va completa en la guía)

**De qué va.** El alta de un tramo ya tiene una prueba de su regla ([U-N5.2](#u-n5-2)) y otra de su endpoint ([U-N5.3](#u-n5-3)), y la pantalla de alta de la guía 1 tiene pruebas que la dibujan sin navegador. Falta lo que sólo se ve con un navegador real contra la aplicación levantada: que la persona de carga, haciendo lo que hace, termine con el tramo registrado. Este capítulo enseña ese nivel, la prueba **de punta a punta** (E2E, del inglés *end to end*), cómo se vuelve estable en Blazor Server, y sus dos vecinos: la prueba de componente con bUnit, más barata, y la del cliente móvil, donde no hay navegador.

**Para quién.** El practicante (perfiles A, B y C) que construyó el panel de la guía 1 y tiene que demostrar que la pantalla cumple lo que promete, en el alta del tramo (escenario E1) y con los dos clientes del contexto C2: el web, Blazor Server, y el móvil, MAUI, que en el caso es la captura sin conexión (E5, extensión opcional). Los escenarios y contextos están definidos en el marco de referencia ([MR §2 y §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). También sirve a quien lee la guía 7: su capítulo de pruebas aplica [T-N5.5.3](#t-n5-5-3) a la app de campo.

**Qué deja.** Escribir un caso E2E de una promesa del alta del tramo, con localizadores que no dependen del diseño y esperas por condición, y decidir qué parte de una pantalla se prueba con bUnit y qué parte necesita el navegador. Se comprueba con la evaluación que el temario fija para la unidad: el caso falla si la promesa no se cumple, y se lo vio fallar una vez ([U-N5.2](#u-n5-2), la falla provocada). No ejercita un punto de la [definición de terminado](#t-n5-6-3) del Plan, que no pide pruebas de punta a punta: por eso la marca es opcional.

**Qué hay que saber antes.**
- [U-N5.3](#u-n5-3) (esta guía, integración en proceso): la prueba que entra por el código; la E2E se define contra ella.
- [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) (guía 1, «Página Interactive Server»): el modo Interactive Server y el **circuito**, la conexión en tiempo real entre el navegador y el servidor. Aquí no se vuelve a explicar.
- [U-N4.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2) (guía 1, «Flujo e inventario de estados»): el flujo del alta del tramo (EJ-N4.10) y su tabla de estados, de donde salen las promesas que se prueban.
- [T-N5.2.2](#t-n5-2-2) (esta guía): qué es un **doble** de prueba, el objeto que ocupa el lugar de uno real.
- La historia HC-2, «Dar de alta un tramo con su superficie», con sus criterios: se da hecha en el [Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias); se aprende a escribirla en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).
- Correr un contenedor con Docker: [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno).

**Versiones y entorno de todo el capítulo.** Se dan una vez; las secciones las nombran en forma corta. Las del laboratorio público Lab-E2E.WebBlazor, en su proyecto de pruebas; la fecha es la de publicación en nuget.org.

| Paquete o imagen | Versión | Publicada | Dónde se usa |
| --- | --- | --- | --- |
| Microsoft.Playwright.NUnit | 1.62.0 | 2026-08-11 | E2E web ([T-N5.5.1](#t-n5-5-1), [T-N5.5.4](#t-n5-5-4)) |
| bunit | 2.15.2 | 2026-11-10 | Componentes ([T-N5.5.2](#t-n5-5-2)) |
| NUnit | 4.3.2 | 2024-12-28 | Todas |
| NUnit3TestAdapter | 5.0.0 | 2025-02-07 | Todas |
| NUnit.Analyzers | 4.7.0 | 2025-04-01 | Todas |
| Microsoft.NET.Test.Sdk | 17.14.0 | 2025-05-20 | Todas |
| coverlet.collector | 6.0.4 | 2025-01-19 | E2E web |
| Appium.WebDriver | 8.0.0 | 2025-05-31 | Móvil ([T-N5.5.3](#t-n5-5-3)) |
| `mcr.microsoft.com/dotnet/sdk` | 10.0.403 | — | Corridas de este capítulo (EJ-N5.4, EJ-N5.11) |
| `mcr.microsoft.com/playwright` | `v1.62.1-noble` | — | El navegador del laboratorio, de la guía 1 y de EJ-N5.11 |
| `postgis/postgis` | `18-3.7` | — | La base de EJ-N5.11 |
| `playwright` (paquete de npm) | 1.62.0 | — | El servidor del navegador de EJ-N5.11 |

Hay versiones más nuevas (Microsoft.Playwright.NUnit 1.65.2, NUnit 5.0.0, Appium.WebDriver 9.1.0); el capítulo fija las del laboratorio porque son las que produjeron las salidas que cita, y una versión nueva entra sólo con una corrida que la pruebe.

**Fuentes que el capítulo nombra por sigla.** Todas son públicas. `LE` es el laboratorio Lab-E2E.WebBlazor, una aplicación Blazor Server con SQLite y sus pruebas; se cita en dos revisiones: `59399ba`, la del clon que usan las guías, y `1f02f40`, la de su rama principal, que suma las pruebas de componentes. `E2G` es la guía E2E de ese laboratorio, «Pruebas E2E en .NET con Playwright — guía para empezar» (`Beginner-Guide.md`), con su serie del método, de `E2E-00` a `E2E-04`; `PAN`, `TUA` y `PIP` son tres guías del mismo conjunto: el panorama de pruebas automatizadas, la de unitarias y arquitectura, y la de pruebas de interfaz por pantalla. Las cuatro viven en el repositorio Lab-Documentos, revisión `82b2fe1`. Las rutas completas están en la parte 7 de cada sección.

**Temas.** [T-N5.5.1 E2E con Playwright](#t-n5-5-1) · [T-N5.5.4 Escribir y estabilizar un caso E2E en Blazor Server](#t-n5-5-4) · [T-N5.5.2 Componentes con bUnit](#t-n5-5-2) · [T-N5.5.3 Móvil (C2)](#t-n5-5-3)

El orden no es el de los números: [T-N5.5.4](#t-n5-5-4) va después de [T-N5.5.1](#t-n5-5-1) porque profundiza el mismo caso, y bUnit y el móvil cierran como contraste.

<a id="t-n5-5-1"></a>
### T-N5.5.1 E2E con Playwright

Marca PPS: opcional (heredada de la unidad) · Escenarios: E1, E2, E4, E7 · C2 · Ejemplos: EJ-N5.3 (Er, `LE@59399ba`; corrido el 2026-12-09); EJ-N5.11 (AC, opcional, con `SALIDA.md`); EJ-N4.10 (AC, guía 1: ver [U-N4.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué agrega una prueba de punta a punta que no dan la unitaria, la integración en proceso ni la prueba de componente; a escribir la promesa que el caso comprueba, tomada de la historia; y a leer un caso E2E de Playwright para .NET: dónde se llega, qué se hace y qué se verifica.

**Qué se necesita.** [U-N5.3](#u-n5-3), el circuito de [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) y el flujo del alta de [U-N4.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2); Docker, para correr el ejemplo sin instalar nada.

Una prueba E2E abre un navegador de verdad contra la aplicación de verdad y hace lo que haría la persona: escribe en los campos, aprieta el botón y mira lo que aparece. Es la única que responde, sin que nadie abra la pantalla, si el recorrido entero sigue funcionando después de un cambio. Es también la más lenta y la que menos dice cuando falla: avisa que el recorrido se rompió, no qué pieza. Por eso se escribe poco y sobre lo que no se puede perder: en el caso, que la persona de carga dé de alta un tramo y lo encuentre registrado.

#### 2. Definición

**¿Cómo compruebo en cada cambio, sin una persona, que la pantalla cumple?**

**Respuesta: con una prueba de punta a punta (E2E), que entra por donde entra la persona: un navegador real, manejado por un programa, contra la aplicación publicada y levantada.**

Resuelve lo que ninguna prueba de más abajo ve: que el campo, el botón, el circuito, el caso de uso y la base estén conectados como la persona los usa. `E2G` lo define así: la E2E «ejercita un recorrido completo de usuario sobre el sistema desplegado y ensamblado, a través de la misma interfaz que usa una persona», y si cualquier eslabón está roto, la prueba falla (`E2G`, §1.1). **Qué no es:**
- **La integración en proceso** de [U-N5.3](#u-n5-3): «La integración entra por el código; la E2E entra por donde entra la persona» (`PAN`, §3.3). Las dos usan piezas reales; cambia la puerta.
- **La prueba de usabilidad** de [T-N5.7.2](#t-n5-7-2): ésa necesita una persona real que intente la tarea; la E2E repite sin persona un recorrido que ya se sabe hacer. Descubrir lo desconocido «sigue siendo trabajo humano» (`E2G`, §1.2).
- **La prueba de componente** de [T-N5.5.2](#t-n5-5-2): dibuja una pieza de la pantalla en memoria, sin navegador.

**¿Qué pieza abre el navegador, lo maneja desde C# y espera por mí a que la página responda?**

**Respuesta: Playwright, una biblioteca de Microsoft que automatiza Chromium, Firefox y WebKit; en .NET se usa con el paquete Microsoft.Playwright.NUnit, cuya clase `PageTest` le da a cada prueba una página nueva en su propio contexto.**

Resuelve tres cosas que una prueba escrita a mano con pausas no resuelve: antes de hacer clic espera a que el elemento exista, sea visible y esté habilitado; sus aserciones reintentan hasta que se cumplen o vence el tiempo; y cada prueba recibe un **contexto de navegador** propio (cookies, los datos chicos que el sitio guarda en el navegador, y almacenamiento nuevos) sin arrancar otro navegador (`E2G`, §1.4). El paquete trae una jerarquía de clases base: `PageTest` es la del caso normal y la que hereda el laboratorio (`E2G`, §4.2). **Qué no es:** no es el navegador, que se descarga aparte (el laboratorio lo instala desde la prueba, o lo trae la imagen `mcr.microsoft.com/playwright`); ni el ejecutor de pruebas, que sigue siendo NUnit con `dotnet test`.

**¿Qué afirma un caso de pantalla, si no es una regla del dominio?**

**Respuesta: una promesa: lo que la persona va a poder hacer y ver, dicho con un verbo y su desenlace («cargo el tramo y queda registrado»); el caso la ejercita y verifica lo que la persona vería.**

Resuelve qué escribir en el `[Test]`. El método de `E2G` separa la **promesa del acto**, que sale del acto mismo («cargo mis datos y queda registrada») y sobrevive si la pantalla cambia de forma, de las **promesas del recurso**, que agrega el diálogo elegido («vuelvo atrás y no pierdo nada») y cambian con él (`E2G`, `Del-Requerimiento-Al-Caso.md`, §6.1). En el caso, la promesa del acto sale del primer criterio de HC-2: «queda registrado y puedo consultarlo». **Qué no es:**
- **Un estado**, como «Enviando» o «ErrorDeEntrada»: un estado no lleva caso propio, se observa con una aserción dentro de un caso (`Del-Requerimiento-Al-Caso.md`, §6.3).
- **Una regla del dominio**, como «la progresiva de destino tiene que ser mayor que la de origen»: va «Abajo, no acá», en una unitaria (`E2G`, `Mapa-Del-Conjunto.md`, tabla de §2.1, fila «Regla de dominio»). La E2E comprueba que el rechazo llega a la pantalla, no los bordes de la regla.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto |
| --- | --- | --- |
| E1 | La promesa del alta del tramo: la persona de carga completa el formulario, guarda, ve el aviso de éxito y, al recargar, el tramo sigue ahí | C2: sólo en el cliente web; el móvil no tiene navegador y va a [T-N5.5.3](#t-n5-5-3). C5: un tramo con datos que faltan es una promesa de rechazo, no un caso aparte por cada dato |
| E2 | La misma forma sirve para el alta del bacheo, que usa la fila que dejó E1 | El catálogo vive en la base: el caso verifica que el rechazo llega a la pantalla, no la lista de valores |
| E4 | La corrida desde cero: la imagen oficial de Playwright trae las bibliotecas que el navegador necesita, y la suite corre en un contenedor sin instalar nada | C3: en el compromiso hay un solo servidor; la suite se puede apuntar a un entorno ya desplegado (variable `URL_BASE` del laboratorio) |
| E7 | Las promesas se escriben desde los criterios de la historia, antes de que exista la pantalla (`Del-Requerimiento-Al-Caso.md`) | — |
| E3, E5, E6 | No aplica: E3 se trabaja en QGIS, fuera del panel; E5 y E6 son de la extensión opcional, y la app de campo se prueba en la guía 7 | — |

En C1 la diferencia está en de dónde sale la promesa: con el método tradicional, de los criterios de la historia; con SDD, de los criterios verificables de la especificación de interfaz, como la tabla «Criterios de aceptación, verificados» de `E2G` (`Template-SDD-Aplicado.md`, §3). El caso se escribe igual.

#### 4. Ejemplos concretos

**EJ-N5.3 (Er, `LE@59399ba`).** Demuestra una suite E2E completa en Blazor Server con Playwright para .NET: 22 casos en tres clases (9 del ABM de localidades, 4 de navegación y 9 de una encuesta en tres pasos). Precondiciones: Docker; el script del laboratorio usa la imagen `mcr.microsoft.com/playwright:v1.62.1-noble` y descarga el SDK y el navegador la primera vez. El SDK no queda fijo: el script pide el canal 10.0 y baja la última versión de ese canal (en la corrida, la 10.0.405). Resultado esperado: 22 de 22 en verde; con el alta de la localidad sin guardar, 2 en rojo. Dónde: https://github.com/hdcm-dev/Lab-E2E.WebBlazor, `tests/MovilidadUrbana.E2ETests/`, en `59399ba`; la salida, en `Ejemplos/02-Pruebas/EJ-N5.3-E2E-Laboratorio/SALIDA.md` (2026-12-09). Las salidas que registró el laboratorio están en el mismo repositorio, `evidencia/2026-09-12-capas-y-api/movilidad-e2e-tras-extraer-capas.log` y `evidencia/2026-09-12-unificacion/movilidad-script-por-defecto.log`, las dos con «Passed: 22» (2026-09-12).

Las salidas del laboratorio son anteriores al último cambio de la carpeta de pruebas (`946d023`, 2026-09-18, que renombró clases); la de esta guía es de la revisión `59399ba` exacta: 22 de 22 en verde. La falla provocada borra, en una copia, el guardado del alta (`SaveChangesAsync`, en `LocalidadRepository.cs`): el aviso igual dice «Se agregó la localidad Goya.» y su aserción pasa, y el caso cae en la línea siguiente, la de las filas (`SALIDA.md`, paso 2):

```text
  Failed DaDeAltaUnaLocalidadYLaPersisteTrasRecargar [5 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have count '3'
But was: '2' 
[…]
   at MovilidadUrbana.E2ETests.LocalidadesTests.DaDeAltaUnaLocalidadYLaPersisteTrasRecargar() in /trabajo/tests/MovilidadUrbana.E2ETests/LocalidadesTests.cs:line 59
[…]
Failed!  - Failed:     2, Passed:    20, Skipped:     0, Total:    22, Duration: 27 s - MovilidadUrbana.E2ETests.dll (net10.0)
```

La orden del laboratorio, desde un clon, con sólo Docker (`E2G`, §7.9):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor && git checkout 59399ba
scripts/pruebas.sh chromium
```

La promesa del acto, en el laboratorio: dar de alta una localidad y que persista. Es el caso que más enseña de la suite (`LocalidadesTests.cs`, líneas 48-75, en `59399ba`):

```csharp
[Test]
[Description("Da de alta una localidad y la persiste tras recargar")]
public async Task DaDeAltaUnaLocalidadYLaPersisteTrasRecargar()
{
    await Page.GetByTestId("campo-nombre").FillAsync("Goya");
    await Page.GetByTestId("campo-provincia").SelectOptionAsync("Corrientes");
    await Page.GetByTestId("campo-codigo-postal").FillAsync("3450");
    await Page.GetByTestId("campo-habitantes").FillAsync("89000");
    await Page.GetByTestId("boton-guardar").ClickAsync();

    await Expect(Page.GetByTestId("aviso")).ToHaveTextAsync("Se agregó la localidad Goya.");
    await Expect(Page.GetByTestId("fila")).ToHaveCountAsync(3);
    await Expect(Page.GetByTestId("contador")).ToHaveTextAsync("3");

    var fila = Page.GetByTestId("fila").Filter(new() { HasText = "Goya" });
    await Expect(fila.GetByTestId("celda-codigo-postal")).ToHaveTextAsync("3450");
    // El número se formatea en el servidor con la cultura es-AR.
    await Expect(fila.GetByTestId("celda-habitantes")).ToHaveTextAsync("89.000");

    // El formulario vuelve a modo alta.
    await Expect(Page.GetByTestId("titulo-formulario")).ToHaveTextAsync("Alta de localidad");
    await Expect(Page.GetByTestId("campo-nombre")).ToHaveValueAsync("");

    // Recargar prueba que el dato quedó en la base y no en el estado del circuito anterior.
    await Page.ReloadAsync();
    await Expect(Page.GetByTestId("fila")).ToHaveCountAsync(3);
    await Expect(Page.GetByTestId("cuerpo-tabla")).ToContainTextAsync("Goya");
}
```

Se lee en las tres partes de todo caso (`E2G`, §6.1): **llegar** a un estado conocido (el `[SetUp]` de la clase abre `/localidades` y espera a que la página responda), **actuar** (`FillAsync`, `SelectOptionAsync`, `ClickAsync`) y **verificar** lo que la persona vería (`Expect(…)`). Dos líneas valen el caso entero. La recarga: sin ella pasaría igual un dato que vive sólo en la memoria del circuito y nunca llegó a la base. Y `"89.000"`: el formato de la cultura argentina lo pone el servidor, y ninguna unitaria de la regla se entera si se rompe. La clase base, `E2ETestBase`, y por qué el caso no falla al azar son de [T-N5.5.4](#t-n5-5-4).

**Lo que la pantalla del caso ya tiene probado sin navegador.** La pantalla de alta del tramo de la guía 1, EJ-N4.10, tiene 15 pruebas del flujo que la dibujan con bUnit y una API falsa, y 7 contra la API real; todas pasaron, y una falla provocada (borrar la rama del 422) puso en rojo las cuatro que la miran (`Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md`, pasos 4, 9 y 11; cómo se escriben, en [T-N5.5.2](#t-n5-5-2)). Esa misma salida declara lo que no ve, SIN VERIFICAR: «el foco, el anuncio del aviso por un lector de pantalla y el aspecto de los avisos, que piden navegador; el circuito cortado durante `Enviando`». Eso es lo que una E2E del alta agrega.

**EJ-N5.11 (AC, opcional, con `SALIDA.md`).** Demuestra la promesa del acto del alta del tramo en un navegador: en el panel de EJ-N4.10, la persona carga el tramo `RN99990040`, pavimentado, de 20 a 31,5 km; aprieta «Guardar»; lee «Tramo RN99990040 guardado.»; y, al volver a consultar, el tramo sigue ahí. El mismo caso se ve en rojo cuando la promesa no se cumple. Precondiciones: Docker con Compose; red en cada `up`, porque ningún contenedor guarda su caché en un volumen: el restore de NuGet vuelve a bajar los paquetes, y `npx` (la orden de Node que baja un paquete de npm y lo ejecuta) vuelve a bajar el servidor de Playwright; la clave de la base en un archivo fuera del repositorio, copia de `.env.example`. Imágenes: `postgis/postgis:18-3.7`, `mcr.microsoft.com/dotnet/sdk:10.0.403` y `mcr.microsoft.com/playwright:v1.62.1-noble`; el servidor de Playwright es el paquete de npm `playwright@1.62.0`. Resultado esperado: el caso en verde con la base recién sembrada, y en rojo con el código ya usado y con la API apagada (la falla provocada). Dónde: `Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/`, corrido el 2026-12-09 (su `SALIDA.md`, con el digest de cada imagen: la huella `sha256:…` que identifica el contenido exacto, aunque la etiqueta se vuelva a publicar).

El sistema es el de EJ-N4.10 sin cambios: la base, la API y el panel se compilan desde su carpeta, por su ruta en el repositorio (`EJ-N5.11-E2E-Alta-Tramo.slnx`), sin copiar su código. El ejemplo suma la prueba y dos archivos de apoyo para levantarlo todo junto, `compose.yaml` y `sistema.sh`, que van enteros después del caso:

| Servicio | Imagen | Qué hace |
| --- | --- | --- |
| `base` | `postgis/postgis:18-3.7` | PostgreSQL con PostGIS, vacía en cada `up` |
| `sistema` | `mcr.microsoft.com/dotnet/sdk:10.0.403` | Compila, siembra la base con la semilla de EJ-N4.10, levanta la API y el panel, y corre la prueba |
| `navegador` | `mcr.microsoft.com/playwright:v1.62.1-noble` | Chromium, con el servidor de Playwright escuchando en el puerto 3000 |

Ningún puerto se publica en el equipo: los tres se hablan por la red del proyecto.

El navegador corre en otro contenedor, así que la prueba no lo lanza: se conecta a él. La documentación de Playwright lo pide con una condición: «When running tests remotely, ensure the Playwright version in your tests matches the version running in the Docker container» (Playwright para .NET, «Docker», «Remote Connection»). Por eso el servidor es el 1.62.0 (`SALIDA.md`, paso 1, muestra `"version": "1.62.0"`). El cliente es el paquete Microsoft.Playwright, que llega con Microsoft.Playwright.NUnit 1.62.0: su ficha de nuget.org declara «Microsoft.Playwright (>= 1.62.0)», y NuGet elige, de un rango así, la versión más baja que lo cumple (regla «Lowest applicable version», documentación de NuGet). La restauración lo resuelve así: `dotnet list package --include-transitive` muestra `Microsoft.Playwright` 1.62.0 entre los paquetes transitivos (`SALIDA.md`, paso 7). La imagen es la de la 1.62.1, y trae la revisión 1234 de Chromium, la que pide la 1.62.0 (`SALIDA.md`, paso 1).

La promesa dice «al recargar la consulta», pero la lista de tramos del panel de EJ-N4.10 todavía muestra datos de ejemplo: la pantalla lo anuncia con la marca «datos de ejemplo». Por eso la última verificación le pregunta a la API (`GET api/tramos?ruta=RN9999`). Es una concesión, y conviene verla como tal: esa línea comprueba que el tramo llegó a la base, no que la persona lo vea en su lista. Criterio de esta guía: cuando la lista lea de la API, la verificación vuelve a la pantalla.

Los tres archivos que se escriben a mano. El proyecto de pruebas:

```xml
<!-- tests/EJ-N5.11.Tramos.E2E/EJ-N5.11.Tramos.E2E.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.E2E</RootNamespace>
    <AssemblyName>Tramos.E2E</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <!--
    Las versiones salen del Directory.Packages.props de la raíz del repo. Microsoft.Playwright.NUnit trae el cliente,
    Microsoft.Playwright, en la misma versión. La prueba no referencia ningún proyecto del sistema: le habla al panel
    por el navegador y a la API por HTTP, como lo harían una persona y otro programa.
  -->
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="NUnit" />
    <PackageReference Include="NUnit3TestAdapter" />
    <PackageReference Include="Microsoft.Playwright.NUnit" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

</Project>
```

El caso, en sus tres partes (su clase base, `E2EBase.cs`, se lee en [T-N5.5.4](#t-n5-5-4), parte 4):

```csharp
// tests/EJ-N5.11.Tramos.E2E/AltaDelTramoTests.cs
using System.Net.Http.Json;
using Microsoft.Playwright;

namespace Tramos.E2E;

/// <summary>
/// La promesa del alta del tramo (HC-2), en un navegador: «cargo un tramo pavimentado, lo guardo, leo que se guardó, y
/// cuando vuelvo a consultar, el tramo sigue ahí». El sistema es el de EJ-N4.10 (la base, la API y el panel), levantado
/// con compose sobre una base recién sembrada: el código RN99990040 no existe todavía.
/// La consulta se le pide a la API (E2E__Api): la lista de tramos del panel todavía muestra datos de ejemplo.
/// </summary>
[Category("E2E")]
[NonParallelizable]
public class AltaDelTramoTests : E2EBase
{
    public const string VariableDeLaApi = "E2E__Api";

    private sealed record TramoPublicado(string Codigo, string Superficie, decimal ProgresivaOrigenKm, decimal ProgresivaDestinoKm);

    [Test]
    public async Task ElTramoGuardadoSigueEnLaConsulta()
    {
        // Llegar: la pantalla de alta, con el circuito ya dibujado.
        await AbrirAsync("tramos/nuevo");

        // Actuar: lo que haría la persona, buscando cada control por su etiqueta y el botón por su rol y su nombre.
        await Page.GetByLabel("Código").FillAsync("RN99990040");
        await Page.GetByLabel("Superficie").SelectOptionAsync("Pavimentada");
        await Page.GetByLabel("Progresiva de origen (km)").FillAsync("20");
        await Page.GetByLabel("Progresiva de destino (km)").FillAsync("31.5");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar", Exact = true }).ClickAsync();

        // Verificar lo que ve la persona: la pantalla pasó a «Exito» y el aviso lo dice con el código.
        await Expect(Page.Locator(".alta")).ToHaveAttributeAsync("data-estado", "Exito");
        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Tramo RN99990040 guardado.");

        // Y la recarga: se vuelve a consultar, desde afuera del panel. Un tramo que vivió sólo en la memoria del
        // circuito no aparecería aquí.
        using var api = new HttpClient { BaseAddress = new Uri(Environment.GetEnvironmentVariable(VariableDeLaApi)
            ?? throw new InvalidOperationException($"Falta la variable {VariableDeLaApi}.")) };
        var tramos = await api.GetFromJsonAsync<List<TramoPublicado>>("api/tramos?ruta=RN9999") ?? [];
        TestContext.Out.WriteLine("GET api/tramos?ruta=RN9999 -> " +
            string.Join(", ", tramos.Select(t => $"{t.Codigo} {t.Superficie} {t.ProgresivaOrigenKm}-{t.ProgresivaDestinoKm}")));

        Assert.That(tramos, Has.One.EqualTo(new TramoPublicado("RN99990040", "Pavimentada", 20m, 31.5m)));
    }
}
```

Se lee en las mismas tres partes que el caso del laboratorio. **Llegar:** `AbrirAsync`, de la clase base, espera el primer dibujo del circuito; por qué y cómo, en [T-N5.5.4](#t-n5-5-4), parte 4. **Actuar:** los campos se buscan por su etiqueta y el botón, por su rol y su nombre; por defecto, Playwright busca el nombre como parte del texto y sin distinguir mayúsculas, y `Exact = true` pide el nombre entero, tal cual (Playwright para .NET, `Page.GetByRole`, opciones `Name` y `Exact`). **Verificar:** el estado que la pantalla publica en `data-estado`, el mismo que miran las pruebas sin navegador de EJ-N4.10 (`tests/EJ-N4.10.Tramos.Panel.Tests/Alta/Pantalla.cs`, línea 27), y el texto del aviso, buscado por su rol de estado. `data-estado` es un testigo de la vista: un atributo que la persona no ve y que la pantalla publica para las pruebas. Es otra concesión, como la consulta a la API: la primera aserción mira el testigo, y lo que la persona ve llega recién con el aviso. El contenedor del estado se encuentra por su clase, `.alta`, porque el panel no le da un `data-testid`; un `data-testid` escrito con la vista sería el contrato ([T-N5.5.4](#t-n5-5-4), parte 2). Sin las variables `E2E__Panel` y `E2E__Navegador`, el caso queda ignorado y no falla, y un paso que filtra `Category!=E2E` no lo corre (`SALIDA.md`, paso 5).

Los dos archivos de apoyo están en la carpeta del ejemplo y se leen allí: `compose.yaml` declara los tres servicios, la espera de cada uno hasta que está listo (`healthcheck`) y el volumen de la base; `sistema.sh` compila, siembra, levanta y corre la prueba, y tiene la orden `apagar-api` de la falla provocada.

Las órdenes, desde la carpeta del ejemplo. La `SALIDA.md` las escribe sin `--env-file`; el archivo con la clave es el que se copió de `.env.example`. Las claves van en un `.env` que no se versiona (aquí, `e2e.env`, fuera del clon); los valores de ejemplo son ILUSTRATIVOS:

```bash
cp .env.example ../../../../e2e.env        # y completá POSTGRES_PASSWORD y E2E_USUARIO: los números que dan id -u e id -g, por ejemplo 1000:1000
docker compose --env-file ../../../../e2e.env up -d --wait
docker compose --env-file ../../../../e2e.env exec sistema bash sistema.sh probar
docker compose --env-file ../../../../e2e.env exec sistema bash sistema.sh probar        # otra vez, sin bajar nada
docker compose --env-file ../../../../e2e.env exec sistema bash sistema.sh apagar-api   # la falla provocada
docker compose --env-file ../../../../e2e.env exec sistema bash sistema.sh probar
docker compose --env-file ../../../../e2e.env down -v
```

Lo que dio cada `probar`, en orden (`SALIDA.md`, pasos 2 a 4). El verde, con la base recién sembrada:

```text
GET api/tramos?ruta=RN9999 -> RN99990020 Pavimentada 0.000-12.500, RN99990030 NoPavimentada 12.500-20.000, RN99990040 Pavimentada 20.000-31.500
  Passed ElTramoGuardadoSigueEnLaConsulta [4 s]
```

El mismo caso, sin bajar el sistema. El tramo ya existe, y la pantalla lo rechaza:

```text
Lo que veía la persona: estado «ErrorDeEntrada».
  aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
  aviso: «Ya existe un tramo con el código RN99990040.»
  Failed ElTramoGuardadoSigueEnLaConsulta [7 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have attribute 'data-estado' 'Exito'
But was: 'ErrorDeEntrada'
```

Y la falla provocada, con la API apagada (`la API responde: 000`):

```text
Lo que veía la persona: estado «Indisponible».
  aviso: «No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.»
  Failed ElTramoGuardadoSigueEnLaConsulta [7 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have attribute 'data-estado' 'Exito'
But was: 'Indisponible'
```

Los dos rojos dicen cosas distintas. El de la API apagada es el que la evaluación de la unidad pide: el caso que daba verde se vio fallar cuando la promesa no se cumplió. El mensaje dice qué esperaba y qué encontró, y la `SALIDA.md` muestra además el árbol accesible de la página en ese momento (la página como la recibe un lector de pantalla: cada elemento con su rol y su nombre), con el aviso bajo el rol `alert`. Los dos rojos caen en la misma línea, la del testigo `data-estado`. La consulta a la API, la última verificación, se vio fallar en otra corrida: con el caso de uso de EJ-N4.10 sin `ConfirmarAsync` (en una copia), la pantalla quedó en `Exito` con «Tramo RN99990040 guardado.», y el caso cayó en la consulta, «Expected: exactly one item equal to …RN99990040… But was: 0 matching items», con 0 filas de ese código en la base (`SALIDA.md`, corrida del 2026-12-10, paso 3). Todo lo que veía la persona decía que se guardó; sólo la consulta lo desmintió. El rojo del código repetido no es un defecto del sistema. El caso usa siempre el mismo código, y la base no se volvió a sembrar entre una corrida y otra: es estado compartido entre corridas, la segunda causa del catálogo de [T-N5.5.4](#t-n5-5-4), y desaparece con `down -v` y otro `up`. De lo que EJ-N4.10 no veía sin navegador, este caso tampoco comprueba el foco ni lo que anuncia un lector de pantalla: mira el estado, el texto y el rol del aviso.

Frente a la lista de verificación de la parte 7, el caso cumple tres casillas: la promesa sale del primer criterio de HC-2; ningún borde de la regla se prueba por la pantalla; y se lo vio fallar. Dos quedan a medias, y conviene saber por qué. «Tiene llegar, actuar y verificar, y verifica lo que la persona ve»: tiene las tres partes, pero de lo que ve la persona verifica sólo el aviso; el testigo y la consulta a la API son las dos concesiones de arriba. «Si la promesa es "queda registrado", el caso recarga»: no recarga la pantalla, porque la lista muestra datos de ejemplo; consulta a la API. Y una no la cumple: ninguna aserción mira en la pantalla lo que no tenía que pasar, como que no aparezca un aviso de error.

#### 5. Preguntas guía

- **¿Qué promesa le hago a la persona en esta pantalla?** Escribila con un verbo en primera persona y su desenlace. *Pista:* parte 2, tercer bloque; los criterios de HC-2 en el [Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias); `Del-Requerimiento-Al-Caso.md`, §6.1.
- **¿Qué ve la persona cuando no pudo?** Nombrá el estado y su texto exacto antes de escribir la aserción. *Pista:* la tabla de estados de `FLU-ALTA-TRAMO.md` (EJ-N4.10) y [T-N4.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-2-2).
- **Si borro este caso, ¿qué defecto deja de detectarse?** *Pista:* parte 4, la recarga y el `"89.000"`; `E2G`, §5, primera pregunta guía y su reparo.
- **¿Qué de este caso estaría mejor en una prueba de más abajo?** *Pista:* parte 2, tercer bloque, «Qué no es»; [T-N5.1.4](#t-n5-1-4).
- **¿Cuándo no aplica?** Cuando lo que se quiere verificar es una regla del dominio o un borde de validación, cuando una unitaria o una prueba de componente lo cubre igual, y cuando la pantalla no existe todavía. *Pista:* `E2G`, §5.1, el tercer filtro; `Mapa-Del-Conjunto.md`, fila «Regla de dominio».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El caso guarda y verifica que apareció el aviso | El caso guarda, verifica el aviso, la fila y su contenido, **y recarga** para ver que el dato no vivía sólo en el circuito |
| Un caso por cada borde de la regla («código de 9 letras», «progresiva negativa»…) | Un caso que confirma que un rechazo llega a la pantalla y no guarda nada; los bordes, en unitarias |
| «Prueba el alta» como descripción | `[Description("Da de alta una localidad y la persiste tras recargar")]`: la frase que se le diría a alguien del negocio, porque es la que aparece en el informe |
| Un caso que recorre toda la aplicación | Un caso por promesa, con un solo objetivo |

**Antipatrones** (`E2G`, §5.4). Cubrir cada combinación de validación por E2E; una prueba larguísima que, cuando falla, no dice dónde; casos que dependen del orden de ejecución; verificar en la base o en el almacenamiento del navegador en lugar de lo que la persona ve, con lo que la prueba deja de ser de punta a punta.

**Puntos clave.**
- La E2E entra por donde entra la persona; la integración en proceso, por el código.
- Un caso por promesa, escrita con verbo y desenlace; los estados se observan dentro del caso.
- Verificar también lo que no tenía que pasar, y recargar cuando la promesa es «queda registrado».
- Pocas y sobre lo que no se puede perder: el resto va abajo.

#### 7. Anexo

**Plantilla comentada de un caso E2E.** El esqueleto es ILUSTRATIVO: sale de la forma de `E2G`, Anexo B, y de la clase del laboratorio, sin corrida propia. Cada parte lleva la pregunta que la completa.

```csharp
[TestFixture]
public class AltaDeTramoTests : E2ETestBase        // ¿Qué superficie prueba esta clase? Una por pantalla con promesa propia.
{
    [SetUp]
    public async Task AbrirAsync() =>
        await IrAAsync("/tramos/nuevo");           // ¿Desde qué estado de partida? Siempre el mismo, y ya interactivo.

    [Test]
    [Description("Da de alta un tramo y queda registrado")]   // ¿Qué le diría a alguien del negocio?
    public async Task DaDeAltaUnTramoYQuedaRegistrado()
    {
        // Actuar: ¿qué hace la persona, con qué datos del caso (ILUSTRATIVOS)?
        // Verificar: ¿qué ve si cumplió? ¿Qué no tenía que pasar? ¿Sigue ahí al recargar?
    }
}
```

| Parte | Pregunta que la completa |
| --- | --- |
| Clase | ¿Qué superficie, con qué promesa propia? |
| `[SetUp]` | ¿Desde qué estado conocido arranca cada caso? |
| `[Description]` | ¿Cómo se lo explicaría a alguien del negocio? |
| Actuar | ¿Qué hace la persona, en el orden en que lo hace? |
| Verificar | ¿Qué ve si se cumplió, qué no tenía que pasar y qué queda al recargar? |

**Lista de verificación.**
- [ ] La promesa está escrita con verbo y desenlace, y sale de un criterio de la historia.
- [ ] El caso tiene llegar, actuar y verificar, y verifica lo que la persona ve.
- [ ] Hay al menos una aserción positiva y una sobre lo que no tenía que pasar.
- [ ] Si la promesa es «queda registrado», el caso recarga.
- [ ] Ningún borde de una regla del dominio se prueba por la pantalla.
- [ ] Se lo vio fallar una vez.

**Fuentes.** `E2G`: https://github.com/hdcm-dev/Lab-Documentos, `Guides/Testing/Lab-E2E.WebBlazor-Guides/E2E-Guide/` (`Beginner-Guide.md`, `Del-Requerimiento-Al-Caso.md`, `Mapa-Del-Conjunto.md`, `Template-SDD-Aplicado.md`), en `82b2fe1`. `PAN`: el mismo repositorio, `Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/Panorama-De-Pruebas-Automatizadas.md`. `LE`: https://github.com/hdcm-dev/Lab-E2E.WebBlazor, en `59399ba`. EJ-N4.10: `Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/`. EJ-N5.11: `Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/`. Playwright para .NET, «Docker», «Remote Connection»: https://playwright.dev/dotnet/docs/docker; y `Page.GetByRole`: https://playwright.dev/dotnet/docs/api/class-page. ASP.NET Core, `RemoteRenderer.cs`: https://github.com/dotnet/aspnetcore/blob/release/10.0/src/Components/Server/src/Circuits/RemoteRenderer.cs. NuGet, «Dependency resolution»: https://learn.microsoft.com/en-us/nuget/concepts/dependency-resolution; la dependencia de Microsoft.Playwright.NUnit 1.62.0: https://www.nuget.org/packages/Microsoft.Playwright.NUnit/1.62.0. Versiones, en nuget.org: https://www.nuget.org/packages/Microsoft.Playwright.NUnit, https://www.nuget.org/packages/NUnit/4.3.2, https://www.nuget.org/packages/NUnit3TestAdapter/5.0.0, https://www.nuget.org/packages/NUnit.Analyzers/4.7.0, https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.14.0 y https://www.nuget.org/packages/coverlet.collector/6.0.4. Consultados el 2026-12-09.

<a id="t-n5-5-4"></a>
### T-N5.5.4 Escribir y estabilizar un caso E2E en Blazor Server

Marca PPS: opcional · Escenarios: E1, E2, E4 · C2 · Ejemplos: EJ-N5.3 (ver [T-N5.5.1](#t-n5-5-1)); EJ-N5.11 (ver [T-N5.5.1](#t-n5-5-1)); EJ-N4.4 (E\*, guía 1: ver [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer una prueba intermitente y sus causas en una aplicación Blazor Server; a elegir localizadores que funcionan como contrato con la interfaz; a esperar por una condición, nunca por un tiempo; y a aislar los datos de cada caso cuando viven en el servidor.

**Qué se necesita.** [T-N5.5.1](#t-n5-5-1) y el circuito de [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1).

Un caso E2E que pasa en la máquina propia puede fallar en otra sin que nadie haya tocado el código. En Blazor Server hay dos razones de fondo: la página se ve antes de responder, y su estado vive en el servidor. Esta sección muestra las cuatro técnicas con que el laboratorio las resuelve, cada una con su código, y el orden para diagnosticar un caso en rojo. Lo que hace el circuito y qué pasa cuando se corta no se vuelve a explicar: es de [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1).

#### 2. Definición

**¿Por qué esta prueba pasa una vez y falla otra sin que nadie haya tocado el código?**

**Respuesta: porque es intermitente: depende de algo que la prueba no controla, como el tiempo, el orden, los datos de otra prueba o la máquina; se corrige quitando esa dependencia, no reintentando.**

Resuelve el costo más alto de una suite E2E: una prueba intermitente (*flaky*, en inglés) «entrena al equipo a reintentar la corrida en lugar de leerla» (`E2G`, §7.6). El catálogo de causas de `E2G` está en la parte 7. **Qué no es:**
- **Una prueba que falla siempre:** ésa encontró un defecto, o está mal escrita; se lee el mensaje y se corrige.
- **Algo que se arregla reintentando hasta que pase:** el reintento esconde la causa; la próxima vez falla otra prueba por lo mismo.

**¿Cómo le digo a la prueba qué control tocar, de modo que un cambio de diseño no la rompa?**

**Respuesta: con un localizador, la descripción de cómo encontrar el elemento, que se resuelve recién al usarlo; los buenos se apoyan en lo que la persona percibe (el rol y el nombre accesible del control) o en un identificador de prueba declarado en la vista.**

Resuelve dos cosas. Como se resuelve al usarlo, sobrevive a que Blazor vuelva a pintar un fragmento de la página (`E2G`, §6.2). Y como apunta a un contrato, no a la forma, un cambio de diseño no lo rompe. Playwright lo recomienda así: «To make tests resilient, we recommend prioritizing user-facing attributes and explicit contracts such as Page.GetByRole()», y para el contrato explícito, «define explicit test ids and query them with Page.GetByTestId()», que por defecto busca el atributo `data-testid` (documentación de Playwright para .NET, «Locators»). Los localizadores de Playwright son estrictos: si encuentran más de un elemento, la acción falla en vez de elegir uno. El laboratorio usa `data-testid` en todos sus casos, y la regla de `E2G` es que «el `data-testid` se escribe junto con la vista, por quien escribe la vista» (§5.3). **Qué no es:**
- **Un selector por clase de CSS o por texto de diseño:** un retoque visual rompe la suite (`E2G`, §5.4).
- **El elemento ya encontrado:** guardar el elemento y usarlo después de que la página se volvió a pintar es justamente lo que el localizador evita.

Un **localizador accesible** busca el control como lo encuentra un lector de pantalla: por su rol («botón», «campo») y su nombre visible («Guardar», la etiqueta «Código»). Si la prueba lo encuentra así, la persona que usa un lector de pantalla también; qué hace accesible un control es de [T-N4.7.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-7-4). El laboratorio no lo usa en `59399ba`; `E2G` lo admite «cuando el rol es parte del contrato» (§5.4). Criterio de esta guía: el rol y el nombre primero, para los controles que la persona nombra; `data-testid` para lo que no tiene nombre visible, como una fila o un contador.

**¿Cómo espero a que la pantalla esté lista sin adivinar cuánto tarda?**

**Respuesta: por una condición observable: antes de tocar, que la página sea interactiva (un testigo que la aplicación publica); después de actuar, una aserción que reintenta hasta que la pantalla muestra lo esperado o vence el tiempo.**

Resuelve las dos ventanas de Blazor Server. La primera: la página llega como HTML ya pintado por el servidor y recién después abre el circuito, así que hay un momento en que se ve y no responde; «un click que llega antes de que el circuito esté conectado se pierde sin dejar rastro» (`E2G`, §7.2). La segunda: después de un clic, el servidor recalcula y manda el cambio, y la tabla se repinta un instante más tarde. Para la primera, la vista publica un **testigo de interactividad**, un elemento oculto cuyo atributo cambia cuando el circuito queda establecido, y la clase base lo espera al navegar. Para la segunda, `Expect(…)` reintenta hasta el `ExpectTimeout` (5 segundos en el laboratorio). La regla de `E2G`: «en una prueba E2E, verificar siempre con `Expect`, nunca con un `Assert` sobre un valor leído» (§6.3). **Qué no es:**
- **Una pausa fija** (`Thread.Sleep(2000)`): lenta cuando anda e intermitente cuando la máquina está cargada.
- **Esperar el evento `load` de la página:** la página cargó, pero el circuito puede no estar abierto todavía.
- **Una aserción negada sola** (`Not.ToBeVisibleAsync()`): se cumple también si el elemento nunca apareció; va con al menos una positiva (`E2G`, §6.3).

**¿Cómo evito que dos pruebas se pisen si los datos viven en el servidor?**

**Respuesta: dándole a cada prueba su propio conjunto de datos: el laboratorio reparte los datos por sesión, con una cookie nueva por prueba, y la aplicación siembra el mismo juego inicial la primera vez que esa sesión los pide.**

Resuelve el paralelismo: con una sola instancia de la aplicación y una sola base, cada prueba ve sólo lo suyo y todas pueden correr a la vez (`E2G`, §7.3). La prueba no crea los datos ni los borra: recibe un espacio limpio por construcción, siempre con las mismas dos localidades (`E2G`, §6.4). **Qué no es:**
- **Limpiar en el `[TearDown]`:** si el caso falla a mitad, la limpieza también puede fallar y contamina al siguiente; `E2G` lo deja como último recurso.
- **Depender del orden de las pruebas:** rompe el paralelismo y esconde acoplamientos.

Esta técnica pide un cambio en la aplicación, no sólo en las pruebas: un middleware (una pieza que atiende cada pedido antes de que llegue a la página; en Spring, un filtro) emite la cookie y los repositorios filtran por ella. En el panel del caso no existe, y EJ-N5.11 no la agrega: tiene un solo caso, que no corre en paralelo, sobre una base que se siembra de nuevo en cada `up`, con un código fijo. Su `SALIDA.md` muestra lo que cuesta: corrido dos veces sin volver a sembrar, el mismo caso da rojo con «Ya existe un tramo con el código RN99990040.» ([T-N5.5.1](#t-n5-5-1), parte 4).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto |
| --- | --- | --- |
| E1 | El caso del alta deja de fallar al azar: espera el testigo, verifica con `Expect`, y cada corrida tiene su tramo sin chocar con «el código ya existe» | C2: es propio de Blazor Server. En la app móvil no hay circuito: el testigo es que el elemento exista en el árbol y el teclado esté cerrado ([T-N5.5.3](#t-n5-5-3)) |
| E2 | El bacheo cuelga de un tramo sembrado: el estado de partida lo deja la siembra, no otra prueba | — |
| E4 | En una máquina nueva o en un contenedor, las causas por cultura, zona horaria y memoria compartida aparecen por primera vez | Fijar cultura y zona horaria en el contexto del navegador |
| E3, E5, E6, E7 | No aplica: no hay pantalla del panel que estabilizar (QGIS, la extensión opcional y el trabajo previo al código) | — |

En C1 no hay diferencia: un caso intermitente lo es igual con B o con C.

#### 4. Ejemplos concretos

**EJ-N5.3 (ver [T-N5.5.1](#t-n5-5-1)).** De él, aquí se usa la clase base `E2ETestBase` y una prueba de la infraestructura misma. Todo en `tests/MovilidadUrbana.E2ETests/`, en `59399ba`.

**El testigo y su espera.** La vista lo publica en el layout, que envuelve a todas las páginas (`src/MovilidadUrbana.Web/Components/Layout/MainLayout.razor`, líneas 22-23):

```razor
<div hidden data-testid="estado-app"
     data-interactivo="@RendererInfo.IsInteractive.ToString().ToLowerInvariant()"></div>
```

`RendererInfo.IsInteractive` vale `false` mientras la página es el HTML del servidor y `true` cuando el circuito quedó establecido. La clase base lo espera dentro de la navegación, para que ningún caso tenga que acordarse (`Infrastructure/E2ETestBase.cs`, líneas 142-157, sin los comentarios):

```csharp
protected async Task IrAAsync(string ruta)
{
    await Page.GotoAsync(ruta);
    await WaitForInteractiveAsync();
}

protected async Task WaitForInteractiveAsync() =>
    await Expect(Page.GetByTestId("estado-app")).ToHaveAttributeAsync("data-interactivo", "true");
```

**El estado aislado.** Cada prueba estrena su cookie de sesión antes de navegar (líneas 68-85, sin las líneas de la traza):

```csharp
[SetUp]
public async Task StartFreshSessionAsync()
{
    await Context.AddCookiesAsync(
    [
        new Cookie
        {
            Name = CookieDeSesion,
            Value = Guid.NewGuid().ToString("n"),
            Url = TestAppServer.UrlBase
        }
    ]);
}
```

Y el supuesto se prueba: `CadaPruebaTrabajaSobreSuPropioConjuntoDeDatos` (`LocalidadesTests.cs`, líneas 157-174) agrega una localidad, abre otra página con otra sesión y verifica que ésa ve las dos sembradas y no la nueva. No detecta un defecto del producto: protege el supuesto del que depende el paralelismo (`E2G`, §5, reparo de la primera pregunta guía).

**Cultura, zona horaria y móvil sin trampa.** El contexto del navegador fija `Locale = "es-AR"` y `TimezoneId = "America/Argentina/Buenos_Aires"` (líneas 57-58), porque los separadores de miles son parte de lo que se verifica. Y si se pide emular un teléfono y Playwright no conoce el dispositivo, la prueba lanza una excepción en lugar de seguir en escritorio (líneas 42-46): la peor prueba es la que pasa sin haber probado lo que decía (`E2G`, §7.6).

**La traza del caso fallido.** La clase graba la traza de Playwright en cada caso y la guarda sólo si el caso falló (líneas 87-127): un `.zip` con el DOM (el árbol de elementos de la página que arma el navegador) paso a paso, la red y la consola. Que esa traza se abre con el visor de Playwright, el propio `E2G` lo declara no verificado (§9.2).

**EJ-N5.11 (ver [T-N5.5.1](#t-n5-5-1)): la clase base de sus casos y la espera del circuito.** `E2EBase.cs` hereda de `PageTest`, se conecta al navegador del otro contenedor, fija la dirección del panel y la cultura argentina, y cuenta lo que veía la persona cuando un caso falla:

```csharp
// tests/EJ-N5.11.Tramos.E2E/E2EBase.cs
using System.Text;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Tramos.E2E;

/// <summary>
/// La base de los casos E2E. Hereda de <see cref="PageTest"/>, que le da a cada caso una página nueva en su propio
/// contexto de navegador. Agrega tres cosas:
/// - el navegador no se lanza aquí: se conecta al servidor de Playwright que corre en otro contenedor
///   (la variable E2E__Navegador, por ejemplo ws://navegador:3000/);
/// - la dirección del panel (E2E__Panel) es la base de cada GotoAsync, con la cultura argentina;
/// - <see cref="AbrirAsync"/> devuelve el control recién cuando el circuito de Blazor dibujó la página.
/// Sin las dos variables, los casos quedan ignorados: no fallan.
/// </summary>
public abstract class E2EBase : PageTest
{
    public const string VariableDelPanel = "E2E__Panel";
    public const string VariableDelNavegador = "E2E__Navegador";

    private static string Variable(string nombre)
    {
        var valor = Environment.GetEnvironmentVariable(nombre) ?? "";
        if (valor == "")
            Assert.Ignore($"Sin sistema: falta la variable {nombre}.");
        return valor;
    }

    /// <summary>El navegador está en otro contenedor: Playwright se conecta a su servidor en vez de lanzarlo.</summary>
    public override Task<(string, BrowserTypeConnectOptions?)?> ConnectOptionsAsync() =>
        Task.FromResult<(string, BrowserTypeConnectOptions?)?>((Variable(VariableDelNavegador), null));

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = Variable(VariableDelPanel),
        // Los números se muestran con la cultura del panel; el navegador habla como una persona de aquí.
        Locale = "es-AR",
        TimezoneId = "America/Argentina/Buenos_Aires",
    };

    /// <summary>
    /// Abre una ruta del panel y espera a que el circuito de Blazor haya dibujado la página.
    ///
    /// El panel es Interactive Server: primero llega el HTML prerenderizado, con el formulario ya visible pero sin nadie
    /// del otro lado; después el navegador abre el circuito (un WebSocket a /_blazor) y el servidor manda el primer
    /// dibujo (un mensaje JS.RenderBatch). Lo que se escriba antes de ese dibujo se pierde, porque el componente vuelve
    /// a empezar. El panel de EJ-N4.10 no publica un testigo de «listo», así que la prueba mira el circuito mismo: se
    /// suscribe antes de navegar, para no perder el mensaje.
    /// </summary>
    protected async Task AbrirAsync(string ruta)
    {
        var dibujado = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void AlAbrirUnWebSocket(object? _, IWebSocket ws)
        {
            if (!ws.Url.Contains("/_blazor")) return;
            ws.FrameReceived += (_, mensaje) =>
            {
                if (Texto(mensaje).Contains("JS.RenderBatch")) dibujado.TrySetResult();
            };
        }

        Page.WebSocket += AlAbrirUnWebSocket;
        try
        {
            await Page.GotoAsync(ruta);
            await dibujado.Task.WaitAsync(TimeSpan.FromSeconds(15));
        }
        finally
        {
            Page.WebSocket -= AlAbrirUnWebSocket;
        }
    }

    // El circuito habla en binario (MessagePack): el nombre del mensaje viaja como texto dentro de los bytes.
    private static string Texto(IWebSocketFrame mensaje) =>
        mensaje.Text ?? Encoding.UTF8.GetString(mensaje.Binary ?? []);

    /// <summary>
    /// Si el caso falló, deja en la salida lo que veía la persona en ese momento: el estado de la pantalla y los avisos.
    /// Es lo primero que se mira para saber si falló el sistema o la prueba.
    /// </summary>
    [TearDown]
    public async Task ContarLoQueSeVeia()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status != NUnit.Framework.Interfaces.TestStatus.Failed) return;
        var estado = await Page.Locator(".alta").GetAttributeAsync("data-estado", new() { Timeout = 2000 });
        TestContext.Out.WriteLine($"Lo que veía la persona: estado «{estado}».");
        foreach (var aviso in await Page.Locator("[role=alert], [role=status], .validation-message").AllInnerTextsAsync())
            if (!string.IsNullOrWhiteSpace(aviso))
                TestContext.Out.WriteLine($"  aviso: «{aviso.Trim()}»");
    }
}
```

`AbrirAsync` espera el primer dibujo del circuito. El panel de EJ-N4.10 no publica un testigo como el del laboratorio, así que la base mira el circuito mismo; por qué hace falta esperarlo es de la parte 2 de esta sección. Tres piezas del código, para quien no las vio: el circuito viaja por un **WebSocket**, una conexión que queda abierta entre el navegador y el servidor ([U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1)); sus mensajes van en **MessagePack**, un formato binario, por eso `Texto` busca el nombre dentro de los bytes; y un **`TaskCompletionSource`** es una tarea que el código completa a mano, aquí cuando llega el mensaje, y que `WaitAsync` espera con un tiempo máximo. Esa espera es un recurso de este ejemplo, no el camino de la guía. Se apoya en un nombre interno de ASP.NET Core: «JS.RenderBatch» lo envía la clase `RemoteRenderer`, declarada `internal` (dotnet/aspnetcore, rama `release/10.0`, `src/Components/Server/src/Circuits/RemoteRenderer.cs`), sin contrato público, así que una versión nueva puede cambiarlo sin aviso. Además espera que el mensaje llegue, no que el navegador lo haya aplicado. El camino de la guía es el testigo que publica la vista, el de EJ-N5.3, arriba. Sin esa espera (la línea de `WaitAsync` borrada en una copia), el caso falló 4 de 5 veces: la pantalla quedó en `ErrorDeEntrada` porque se perdió un dato ya escrito, el código («El código de tramo es obligatorio.») o la superficie; la quinta pasó (`SALIDA.md` de EJ-N5.11, corrida del 2026-12-10, paso 2). Una corrida en verde sin la espera no prueba que sobre.

**Lo que ya se vio en un navegador en la cadena.** En la guía 1, EJ-N4.4 (el aviso de reconexión) se corrió en Chromium con la imagen `mcr.microsoft.com/playwright:v1.62.1-noble`: con el servidor detenido, un clic en «Sumar» no cambió nada, y al volver otro proceso la página se recargó con los datos de antes («Hay 3 tramos»), porque lo que vivía en la memoria del circuito se perdió (`Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/SALIDA.md`, «En un navegador», bloque 3). Es la misma ventana que el testigo cubre: un clic sin circuito no deja rastro.

**Buscar una intermitencia.** El script del laboratorio repite la suite: `REPETIR=8 PROYECTO=login scripts/pruebas.sh` la corre ocho veces seguidas, porque «una prueba que pasó una vez no probó nada» (comentario de `scripts/pruebas.sh`). Lo que registró el laboratorio con sus dos superficies chicas, Hola Mundo y Login, al sumar el testigo: «0 de 8 en rojo» en cada una (`evidencia/2026-09-03-testigo-de-hidratacion/corrida.log`). En la lista de archivos de `evidencia/` en `59399ba`, las únicas corridas repetidas son de esas dos superficies (`2026-09-03-testigo-de-hidratacion/corrida.log` y `2026-09-12-unificacion/holamundo-script-3-corridas.log` y `login-script-3-corridas.log`); de la suite de EJ-N5.3 repetida no hay ninguna.

**Diagnosticar un caso en rojo,** del paso más barato al más caro (`E2G`, §7.10):
1. Leer el mensaje: Playwright dice qué localizador esperaba, qué encontró y cuánto esperó.
2. Correr sólo ese caso. Si pasa solo y falla en grupo, es estado compartido o paralelismo. `E2G` (§7.10) da la orden así, para una máquina con el SDK 10. En `59399ba` un caso de `MovilidadUrbana.ApiWeb.Tests` tiene el mismo nombre, así que conviene correrla desde la carpeta del proyecto E2E, `tests/MovilidadUrbana.E2ETests/`. Corrida así, con el SDK 10.0.403, eligió ese caso solo y lo dio en verde: «Total tests: 1», «Passed: 1», en 29,6 s con la publicación de la aplicación (`Ejemplos/02-Pruebas/EJ-N5.3-E2E-Laboratorio/SALIDA.md`, corrida del 2026-12-10):

```bash
dotnet test --filter "FullyQualifiedName~RechazaElAltaConCamposInvalidos"
```

3. Ver el navegador: `<Headless>false</Headless>` en `pruebas.runsettings`, en la máquina propia.
4. Abrir la traza del caso fallido, en `resultados/trazas/`.

#### 5. Preguntas guía

- **¿De qué depende este caso que el caso no controla?** Revisá tiempo, orden, datos, cultura y máquina. *Pista:* la tabla de causas de la parte 7.
- **¿Qué localizador elegirías para el botón «Guardar» del alta del tramo, y cuál para la fila del tramo en la consulta?** *Pista:* parte 2, segundo bloque y el párrafo del localizador accesible.
- **¿Por qué la espera del testigo va en `IrAAsync` y no en cada caso?** *Pista:* parte 4, «El testigo y su espera»; `E2G`, §7.2, último párrafo.
- **Un caso verifica sólo que un aviso desapareció. ¿Qué le falta?** *Pista:* parte 2, tercer bloque, la aserción negada.
- **¿Qué prueba protege el aislamiento, y qué defecto del producto detecta?** *Pista:* parte 4, «El estado aislado».
- **¿Cuándo no aplica?** Cuando el caso falla siempre (es un defecto, no una intermitencia) y cuando no hay servidor con estado: en una página estática o en la app móvil, las causas son otras. *Pista:* parte 2, primer bloque, «Qué no es»; [T-N5.5.3](#t-n5-5-3).

#### 6. Criterios de calidad

El código de la tabla es ILUSTRATIVO: muestra la forma, sin corrida propia.

| Malo | Bueno |
| --- | --- |
| `await Task.Delay(2000);` antes del clic | `IrAAsync` espera el testigo; después, `Expect(…)` con reintento |
| `Assert.That(await filas.CountAsync(), Is.EqualTo(3))` | `await Expect(filas).ToHaveCountAsync(3)` |
| `Page.Locator(".btn-primary")` | `Page.GetByRole(AriaRole.Button, new() { Name = "Guardar" })`, o `GetByTestId` declarado en la vista |
| Reintentar la corrida hasta que pase | Correr el caso solo, leer el mensaje y la traza, y quitar la dependencia |
| Las pruebas comparten la base y se limpian en el `[TearDown]` | Cada prueba con su conjunto de datos, por sesión o con datos únicos |

**Antipatrones.** Esperas fijas; selectores de diseño; aserciones sobre valores leídos; pruebas que dependen del orden; una configuración que cae en silencio a otra (escritorio en lugar de móvil); declarar el mismo parámetro en dos lugares (`E2G`, §9.3, «una configuración duplicada no es redundancia, es una contradicción esperando fecha»).

**Puntos clave.**
- En Blazor Server la página se ve antes de responder: se espera el testigo antes de tocar.
- Se verifica con `Expect`, que reintenta; nunca con una pausa.
- El localizador es un contrato: rol y nombre, o `data-testid` escrito con la vista.
- Cada prueba tiene sus datos; el aislamiento también se prueba.
- Una intermitencia se diagnostica, no se reintenta.

#### 7. Anexo

**Catálogo de intermitencias** (de `E2G`, §7.6, con la corrección que aplica el laboratorio). Se usa como lista de diagnóstico: se recorre de arriba abajo con el caso en rojo. CI es la integración continua, el servidor que compila y corre las pruebas en cada cambio; un runner es la máquina que ejecuta esa corrida.

| Causa | Cómo se manifiesta | Corrección |
| --- | --- | --- |
| Interacción antes de la interactividad | Falla en CI, pasa localmente | Testigo de interactividad |
| Estado compartido entre pruebas | Falla sólo en paralelo | Aislamiento por sesión |
| Espera fija demasiado corta | Falla en máquinas cargadas | Aserción con reintento |
| Clic durante una animación | Falla al azar en modales y desplegables | Estado del componente en vez de JavaScript de terceros |
| Cultura o zona horaria de la máquina | Falla en un runner y pasa en otro | `Locale` y `TimezoneId` en el contexto |
| Emulación móvil que cae a escritorio | Pasa, pero no probó lo que decía | Fallar si falta el descriptor |
| Causa desconocida, sólo en CI | Falla una vez cada tantas | Abrir la traza del caso |
| Memoria compartida chica en un contenedor | Chromium muere a mitad de la corrida | `--disable-dev-shm-usage` o más `--shm-size`; medido innecesario a esta escala |

**Lista de verificación** (frente a una prueba intermitente; sobre `E2G`, Anexo C.3).
- [ ] El caso navega con el ayudante que espera el testigo.
- [ ] Ninguna pausa fija; toda verificación es `Expect(…)`.
- [ ] Los localizadores son rol y nombre, o `data-testid`; ninguno por clase de CSS.
- [ ] El caso no depende de datos ni del orden de otro.
- [ ] Cultura y zona horaria fijadas.
- [ ] Se lo corrió solo y repetido, y se leyó la traza del fallo.

**Fuentes.** `E2G` (§5.3, §5.4, §6.2 a §6.4, §7.1 a §7.3, §7.6, §7.10, §9.2, §9.3, Anexo C). `LE`, en `59399ba`: `tests/MovilidadUrbana.E2ETests/Infrastructure/E2ETestBase.cs`, `LocalidadesTests.cs`, `src/MovilidadUrbana.Web/Components/Layout/MainLayout.razor`, `scripts/pruebas.sh`, `evidencia/2026-09-03-testigo-de-hidratacion/`. Playwright para .NET, «Locators»: https://playwright.dev/dotnet/docs/locators. EJ-N4.4: `Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/SALIDA.md`. Consultados el 2026-12-09.

<a id="t-n5-5-2"></a>
### T-N5.5.2 Componentes con bUnit

Marca PPS: opcional (heredada de la unidad) · Escenarios: E1, E2 · Ejemplos: EJ-N5.4 (Er, `LE@1f02f40`; corrido el 2026-12-09); EJ-N4.10 (AC, guía 1: ver [U-N4.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir y leer una prueba de componente con bUnit: dibujar el componente con sus parámetros y servicios, buscar elementos, actuar sobre ellos, esperar lo asíncrono y verificar el marcado; y a saber qué queda fuera de su alcance y necesita el navegador.

**Qué se necesita.** [T-N5.5.1](#t-n5-5-1); qué es un componente Razor y un parámetro ([T-N4.1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-2)); qué es un doble ([T-N5.2.2](#t-n5-2-2)).

Las pruebas de las pantallas de la guía 1 se escriben con bUnit, y aquí se enseña cómo. bUnit dibuja un componente Razor en la memoria del proceso de la prueba, sin navegador ni circuito, y le da a la prueba el marcado resultante para buscar, tocar y verificar. Corre en milisegundos y no necesita levantar la aplicación, por eso conviene para todo lo que una pantalla promete y se puede leer en su marcado: qué se muestra en cada estado, qué texto aparece, qué pide a sus servicios. Lo que depende del navegador real (el foco, el estilo, el circuito) se queda para la E2E.

#### 2. Definición

**Pregunta: la de [T-N5.5.1](#t-n5-5-1)**, «¿Cómo compruebo en cada cambio, sin una persona, que la pantalla cumple?», para la parte de la pantalla que se puede comprobar sin navegador.

**Respuesta: con una prueba de componente: bUnit dibuja el componente en memoria, con los parámetros y los servicios que la prueba le da, y la prueba actúa sobre su marcado y verifica lo que quedó.**

Resuelve el costo de la E2E para lo que no necesita navegador. La página oficial lo dice así: «bUnit is a testing library for Blazor Components», que se apoya en marcos de prueba existentes, «such as xUnit, NUnit, MSTest and TUnit», y «runs a test in milliseconds, compared to browser-based UI tests which usually take seconds to run» (https://bunit.dev/). Para buscar elementos y leer el marcado usa AngleSharp, una biblioteca que interpreta HTML en .NET: los tipos `AngleSharp.Html.Dom.…` aparecen en los mensajes de la falla provocada de EJ-N5.4. **Qué no es:**
- **Una E2E:** no abre un navegador ni pasa por el circuito; no ve el CSS, el foco ni lo que anuncia un lector de pantalla. `PAN`, escrito sobre una revisión anterior del laboratorio, la nombra como «un nivel intermedio —componentes Razor renderizados en proceso, sin navegador—» que el laboratorio todavía no usaba (§9, «Lo que este documento no cubre»); en `1f02f40` ya la usa.
- **Una unitaria pura:** si la prueba llama a una función sin dibujar nada, es una unitaria aunque viva en la carpeta de componentes, como `TextoConMarcasTests` en EJ-N5.4.

Tres términos de apoyo. **Marcado** es el HTML que produce el componente. **Contexto de bUnit** (`BunitContext`) es el objeto que dibuja los componentes y guarda los servicios que reciben; una clase de prueba puede heredar de él o crearlo en el `[SetUp]`. **Componente bajo prueba** es el que se dibuja; bUnit devuelve un `IRenderedComponent<T>` para buscar en él.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto |
| --- | --- | --- |
| E1 | Cada estado del alta del tramo (vacío, enviando, rechazo por campo, éxito, sin permiso, sin servicio) se prueba sin navegador, con una API falsa que contesta lo que cada caso necesita | C2: sólo Blazor; los componentes de una app MAUI con XAML no se dibujan con bUnit. C5: un 422 por un dato que falta se prueba como un estado más |
| E2 | La pantalla del bacheo, con el catálogo: los valores llegan de un servicio que la prueba reemplaza | — |
| E3, E4, E5, E6, E7 | No aplica: no hay un componente del panel que probar (QGIS, la corrida desde cero, la extensión opcional y el trabajo previo al código) | — |

En C1 no hay diferencia: con B o con C, la pantalla tiene los mismos estados y se prueba igual.

#### 4. Ejemplos concretos

**EJ-N5.4 (Er, `LE@1f02f40`).** Demuestra las pruebas de componentes del laboratorio: 22 pruebas en cinco clases (el panel del asistente, el alta y la baja de localidades que llegan por la dirección, la página de resultados y el texto con negrita), con una falla provocada. Precondiciones: Git y Docker; no hace falta base, navegador ni modelo. Resultado esperado: 22 de 22 en verde; con la negrita sin escapar, las 3 de `TextoMarcadoTests` en rojo; de vuelta al original, en verde. Dónde: https://github.com/hdcm-dev/Lab-E2E.WebBlazor, `tests/MovilidadUrbana.UnitTests/Componentes/`, en `1f02f40`; la salida, en `Ejemplos/02-Pruebas/EJ-N5.4-Componentes-bUnit/SALIDA.md` (2026-12-09, SDK 10.0.403).

La orden, como la registra su `SALIDA.md`:

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
mkdir lab && git -C Lab-E2E.WebBlazor archive 1f02f40 | tar -x -C lab
cd lab
docker run --rm -it -v "$PWD":/w/lab -w /w/lab --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj \
  --filter "FullyQualifiedName~MovilidadUrbana.UnitTests.Componentes" --logger "console;verbosity=normal"
```

El archivo `Componentes/TextoConMarcasTests.cs` tiene dos clases: `TextoConMarcasTests`, la unitaria de la función que no pinta nada, y `TextoMarcadoTests`, que pinta el componente con bUnit (`SALIDA.md` de EJ-N5.4, paso 1). El caso más chico muestra la forma entera (líneas 27-46): el componente `TextoMarcado` pinta en negrita lo que va entre `**…**`, y la prueba comprueba que lo que llega ahí se escribe como texto, nunca como marcado.

```csharp
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class TextoMarcadoTests : BunitContext
{
    [TestCase("Tocá **<script>alert(1)</script>** ahora.", "<script>alert(1)</script>")]
    [TestCase("Tocá **<b>Guardar</b>** [1].", "<b>Guardar</b>")]
    [TestCase("**<img src=x onerror=alert(1)>**", "<img src=x onerror=alert(1)>")]
    public void DentroDeLaNegrita_SeEscapa(string texto, string crudo)
    {
        var c = Render<TextoMarcado>(p => p.Add(x => x.Texto, texto));
        var strong = c.Find("strong");
        Assert.Multiple(() =>
        {
            Assert.That(strong.TextContent, Is.EqualTo(crudo), "el contenido llega como texto");
            Assert.That(strong.Children, Is.Empty, "ningún elemento dentro de la negrita");
            Assert.That(c.FindAll("script, b, img"), Is.Empty);
            Assert.That(c.Markup, Does.Contain("&lt;"));
        });
    }
}
```

Se lee así. La clase hereda de `BunitContext`, y `InstancePerTestCase` le da un contexto nuevo a cada caso. `Render<TextoMarcado>(p => p.Add(x => x.Texto, texto))` dibuja el componente con su parámetro. `Find("strong")` busca con un selector CSS sobre el marcado y falla si no hay ninguno; `FindAll` devuelve todos. `c.Markup` es el HTML entero. La falla provocada cambia una línea del componente para que la negrita deje de escapar, y las tres pruebas quedan en rojo con el motivo a la vista (`SALIDA.md`, paso 2):

```text
  1)   el contenido llega como texto
Assert.That(strong.TextContent, Is.EqualTo(crudo))
  Expected string length 25 but was 8. Strings differ at index 0.
  Expected: "<script>alert(1)</script>"
  But was:  "alert(1)"
...
  4)   Assert.That(c.Markup, Does.Contain("&lt;"))
  Expected: String containing "&lt;"
  But was:  "Tocá <strong><script>alert(1)</script></strong> ahora."
...
Failed!  - Failed:     3, Passed:     0, Skipped:     0, Total:     3, Duration: 654 ms - MovilidadUrbana.UnitTests.dll (net10.0)
```

Las órdenes de la falla y de la vuelta al original están en el mismo `SALIDA.md`. Las demás clases suman tres piezas que una pantalla real necesita (`Componentes/ContextoDeComponentes.cs`, líneas 24-38; `PanelTests.cs`, líneas 27-29 y 62):
- **Servicios.** `Services.AddSingleton(…)` registra lo que el componente recibe con `@inject`; ahí se ponen los dobles.
- **Interacción.** `Find(…).Input("…")` escribe en un campo, `Click()` aprieta, `Submit()` envía el formulario; cada acción vuelve a dibujar el componente.
- **Lo asíncrono.** `WaitForAssertion(() => …)` reintenta la aserción hasta que se cumple o vence el tiempo, como `Expect` en Playwright. Dos detalles del contexto: `JSInterop.Mode = JSRuntimeMode.Loose` deja que el componente llame a JavaScript sin que la prueba lo prepare, y `SetRendererInfo(new RendererInfo("Server", isInteractive: true))` le dice al componente que es interactivo, porque en bUnit no hay circuito que lo diga.

**EJ-N4.10 (AC, guía 1: ver [U-N4.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2)).** De él, aquí se usan las pruebas de la pantalla de alta del tramo, que la guía 1 deja para esta sección: el flujo del alta probado estado por estado con bUnit y una API falsa. Las pruebas están en `Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/tests/EJ-N4.10.Tramos.Panel.Tests/Alta/`. Un ayudante, `Pantalla.cs`, nombra lo que hace la persona (líneas 10-25):

```csharp
public static void Cargar(IRenderedComponent<AltaDeTramo> cut, string codigo, string superficie, string origen, string destino)
{
    cut.Find("#codigo").Change(codigo);
    cut.Find("#superficie").Change(superficie);
    cut.Find("#origen").Change(origen);
    cut.Find("#destino").Change(destino);
}

public static void Guardar(IRenderedComponent<AltaDeTramo> cut) => cut.Find("form").Submit();

public static void Esperar(IRenderedComponent<AltaDeTramo> cut) =>
    cut.WaitForState(() => Estado(cut) != "Enviando", TimeSpan.FromSeconds(15));
```

Y la prueba del éxito dibuja la pantalla con un `HttpClient` cuyo manejador es falso, carga el tramo y verifica el aviso con el código como lo guardó la API, no como se tipeó (`Alta/FlujoDelAltaTests.cs`, líneas 31-36 y 87-99; fragmento, el caso sigue con más aserciones):

```csharp
private IRenderedComponent<AltaDeTramo> Dibujar(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder)
{
    manejador = new ManejadorFalso(responder);
    ctx.Services.AddSingleton(new ClienteDeTramos(new HttpClient(manejador) { BaseAddress = ManejadorFalso.Base }));
    return ctx.Render<AltaDeTramo>();
}

[Test]
public void Exito_201_dice_Tramo_guardado_y_muestra_el_tramo_que_publica_la_API()
{
    var cut = Dibujar(ManejadorFalso.Creado(TramoNuevo));
    Cargar(cut, "rn99990040", "Pavimentada", "20", "31.5");

    Guardar(cut);
    Esperar(cut);
    Assert.That(Estado(cut), Is.EqualTo("Exito"));
    Ver(cut, "después del 201:");

    Assert.That(cut.Find("[role=status]").TextContent.Trim(), Is.EqualTo("Tramo RN99990040 guardado."),
        "el código como lo guardó la API, no como se tipeó");
```

Dos diferencias con el laboratorio: busca los campos por su `id` y los avisos por su rol (`[role=status]`, `[role=alert]`), que es lo que usa un lector de pantalla; y espera por el estado que la pantalla publica en `data-estado`, no por un tiempo. Los 15 casos del flujo pasaron, y al borrar la rama del 422 en el cliente los cuatro que la miran quedaron en rojo (`SALIDA.md`, paso 11):

```text
  Failed Un_422_va_debajo_del_campo_que_nombra_y_lo_cargado_queda("Codigo","codigo","RN12340010","La ruta RN1234 no existe.") [359 ms]
  Error Message:
     Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"))
  Expected: "ErrorDeEntrada"
  But was:  "ErrorInesperado"
...
Total tests: 4
     Failed: 4
```

La orden para correr sólo el flujo, dentro del contenedor del SDK que abre su `SALIDA.md` y desde la carpeta del ejemplo:

```bash
dotnet test tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj \
  --filter "FullyQualifiedName~FlujoDelAlta" --logger "console;verbosity=detailed"
```

#### 5. Preguntas guía

- **¿Qué servicios recibe el componente, y cuáles reemplazás por un doble?** *Pista:* parte 4, `Services.AddSingleton` y el `HttpClient` con manejador falso de EJ-N4.10; [T-N5.2.2](#t-n5-2-2).
- **¿Cómo esperás a que la pantalla termine de responder?** *Pista:* parte 4, `WaitForAssertion` y `WaitForState`; compará con `Expect` en [T-N5.5.4](#t-n5-5-4).
- **¿Esta prueba dibuja algo, o es una unitaria en la carpeta equivocada?** *Pista:* parte 2, «Qué no es»; `TextoConMarcasTests`.
- **¿Qué promesa de la pantalla de alta no puede comprobar bUnit?** *Pista:* el párrafo «Lo que la pantalla del caso ya tiene probado sin navegador», en [T-N5.5.1](#t-n5-5-1), parte 4.
- **¿Cuándo no aplica?** Cuando la promesa depende del navegador real (foco, estilo, lector de pantalla, circuito cortado), cuando la pantalla no es Blazor (MAUI con XAML) y cuando lo que se prueba es una función sin marcado. *Pista:* parte 2 y parte 3, fila E1.

#### 6. Criterios de calidad

El código de la tabla es ILUSTRATIVO: muestra la forma, sin corrida propia.

| Malo | Bueno |
| --- | --- |
| `Assert.That(c.Markup, Does.Contain("guardado"))` sobre todo el HTML | `c.Find("[role=status]").TextContent` con el texto exacto |
| `await Task.Delay(100);` para dar tiempo al componente | `WaitForAssertion(…)` o `WaitForState(…)`, que esperan por la condición |
| La prueba dibuja la pantalla contra la API real para probar un 422 | Un manejador falso que contesta el 422; contra la API, una prueba aparte que lo confirma |
| Afirmar que se llamó un método privado del componente | Afirmar lo que la persona vería en el marcado |

**Antipatrones.** Esperas fijas también en bUnit: el laboratorio todavía tiene una, `await Task.Delay(100)` en `LocalidadesDeeplinkTests.cs`, línea 50, en `1f02f40` (criterio de esta guía: cambiarla por `WaitForAssertion`); verificar contra el marcado entero en vez del elemento; selectores por clase de diseño; probar con bUnit lo que sólo el navegador puede mostrar.

**Puntos clave.**
- bUnit dibuja el componente en memoria: rápido, sin navegador ni circuito.
- Render, buscar, actuar, esperar por condición, verificar el marcado.
- Los servicios se reemplazan por dobles en el contexto; la API, con un manejador falso.
- Lo que depende del navegador real queda para la E2E.

#### 7. Anexo

**Plantilla comentada de una prueba de componente.** Es ILUSTRATIVA: junta la forma de EJ-N5.4 y EJ-N4.10, sin corrida propia.

```csharp
public class AltaDeTramoComponenteTests
{
    private BunitContext ctx = null!;

    [SetUp] public void Preparar() => ctx = new BunitContext();   // ¿Un contexto nuevo por caso?
    [TearDown] public void Limpiar() => ctx.Dispose();

    [Test]
    public void Nombre_que_dice_la_promesa()                       // ¿Qué promesa de la pantalla?
    {
        // ¿Qué servicios recibe el componente, y qué doble va en cada uno?
        // var cut = ctx.Render<AltaDeTramo>();                      ¿Con qué parámetros?
        // Actuar: Find(...).Change / Input / Click / Submit         ¿Qué hace la persona?
        // Esperar: WaitForState / WaitForAssertion                  ¿Por qué condición?
        // Verificar: Find(...).TextContent, FindAll(...)            ¿Qué vería la persona?
    }
}
```

| Parte | Pregunta que la completa |
| --- | --- |
| Contexto | ¿Comparte estado con otro caso? |
| Servicios | ¿Qué recibe el componente y qué doble lo reemplaza? |
| Render | ¿Con qué parámetros se dibuja? |
| Actuar | ¿Qué hace la persona? |
| Esperar | ¿Qué condición dice que terminó? |
| Verificar | ¿Qué texto o elemento vería la persona, y qué no tenía que aparecer? |

**Lista de verificación.**
- [ ] La prueba dibuja el componente; si no, es una unitaria.
- [ ] Los servicios externos son dobles declarados.
- [ ] Ninguna espera fija.
- [ ] Busca por rol, `id` o `data-testid`, no por clase de diseño.
- [ ] Verifica el elemento, no el marcado entero.
- [ ] Se la vio fallar una vez.
- [ ] Lo que pide navegador está anotado para la E2E.

**Fuentes.** bUnit: https://bunit.dev/ y https://www.nuget.org/packages/bunit/2.15.2. `LE`, en `1f02f40`: `tests/MovilidadUrbana.UnitTests/Componentes/`, `src/MovilidadUrbana.Web/Components/Shared/Asistente/TextoMarcado.razor`. EJ-N5.4: `Ejemplos/02-Pruebas/EJ-N5.4-Componentes-bUnit/`. EJ-N4.10: `Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/`. `PAN`, §9. Consultados el 2026-12-09.

<a id="t-n5-5-3"></a>
### T-N5.5.3 Móvil (C2)

Marca PPS: opcional (heredada de la unidad) · Escenarios: E1 · C2 · Ejemplos: EJ-N5.5 (E: ViewModel, ver [T-N5.2.2](#t-n5-2-2); E: suite Appium, `LE@59399ba`, `tests/MovilidadUrbana.MAUI.UITests/`, corrida el 2026-09-13)

#### 1. Resumen ejecutivo

**Qué se aprende.** A probar la pantalla de una app MAUI en dos niveles: su lógica en el ViewModel, con dobles de la plataforma y sin dispositivo; y lo que sólo se ve en el teléfono, con Appium. Y a decidir qué va a cada nivel.

**Qué se necesita.** [T-N5.5.1](#t-n5-5-1) y [T-N5.2.2](#t-n5-2-2). MAUI y el patrón MVVM (*Model-View-ViewModel*) se enseñan en la guía 1, [U-N4.8](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-8).

En una app móvil no hay navegador ni documento HTML: hay un árbol de controles nativos, una pantalla y un dispositivo. Playwright no sirve. La pantalla se prueba en dos niveles. El **ViewModel** es la clase que guarda lo que la pantalla muestra y los comandos que ejecuta; no conoce la pantalla, así que se prueba con NUnit como una clase común, reemplazando la navegación y los diálogos de la plataforma por dobles. Lo demás (el enlace con la vista, el teclado, el diálogo real) sólo se ve en el dispositivo, y para eso está Appium. La guía 7 aplica este tema a su app de campo con UICascaron y remite aquí.

#### 2. Definición

**Pregunta: la de [T-N5.5.1](#t-n5-5-1)**, «¿Cómo compruebo en cada cambio, sin una persona, que la pantalla cumple?», sobre la superficie móvil.

**Respuesta: en dos niveles: el ViewModel con dobles de la plataforma, para toda la lógica, y una prueba en el dispositivo con Appium, que localiza los controles por su `AutomationId`, para lo que depende de la pantalla y de la plataforma.**

Resuelve que, sin DOM, la mayor parte de la pantalla se pueda probar igual en segundos y sin teléfono. La regla para repartir es de `PIP`: «si la pregunta se puede formular sin la palabra "se ve", "toca", "teclado" o "dispositivo", va al ViewModel» (§7.1). Para el dispositivo, Microsoft recomienda Appium, y pide que todo control que la prueba toque tenga la propiedad `AutomationId` con un valor único, que Appium usa para encontrarlo (`PIP`, §4.1, con la cita de la guía oficial de MAUI). **Qué no es:**
- **Playwright con otro nombre:** Appium no ve un DOM; ve el **árbol de accesibilidad**, la lista de controles que la plataforma expone con su identificador, y lo maneja con un **driver** por plataforma (UIAutomator2 en Android).
- **La prueba de un componente Blazor:** bUnit no dibuja XAML.
- **La prueba de la app de campo de la guía 7:** ésa aplica este tema a UICascaron, con su puente; este tema es dueño de la prueba genérica del cliente MAUI.

Un término de apoyo: **`AutomationId`**, la propiedad de un control MAUI que se traduce al identificador de accesibilidad de cada plataforma; cumple el papel del `data-testid` de la web.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto |
| --- | --- | --- |
| E1 | En el caso, el alta del tramo es sólo web. El ABM móvil del laboratorio ilustra la técnica: la validación y la navegación, en el ViewModel; que el error se vea junto al campo y que «Guardar» no quede bajo el teclado, en el dispositivo | C2: el cliente web va a [T-N5.5.1](#t-n5-5-1) |
| E2 | En el caso, el bacheo también es web; en un cliente móvil valdría la misma división | — |
| E5 | La pantalla de un toque de [U-N4.8](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-8): su lógica, en el ViewModel con dobles; el toque, el teclado y la falta de señal, en el dispositivo. La guía 7 lo aplica a UICascaron ([U-N13.7](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7)) | C2: es el contexto del tema, la captura MAUI sin conexión |
| E3, E4, E6, E7 | No aplica: QGIS, la corrida desde cero de la aplicación web, la revisión en oficina y el trabajo previo al código no tienen pantalla móvil | — |

En C1 no hay diferencia: el reparto entre ViewModel y dispositivo es el mismo con B o con C.

#### 4. Ejemplos concretos

**EJ-N5.5 (ver [T-N5.2.2](#t-n5-2-2)).** De él, aquí se usa cómo se prueba el ViewModel sin dispositivo. `TestEnvironment.cs` compone las capas reales de la app sobre una base SQLite propia de cada caso y pone dos dobles en lugar de la plataforma: `FakeNavigationService`, que anota las navegaciones, y `FakeAlertService`, que anota los avisos y contesta las confirmaciones (`tests/MovilidadUrbana.MAUI.Tests/TestEnvironment.cs`, en `59399ba`). La prueba del editor con datos inválidos verifica un error por campo y que no volvió a la lista (`LocalidadEditorViewModelTests.cs`, líneas 11-28):

```csharp
[Test]
[Description("Con campos inválidos muestra un error por campo y no vuelve a la lista")]
public async Task GuardarInvalidoMuestraErrores()
{
    var vm = _entorno.Editor();
    vm.Initialize(null);
    vm.Nombre = "Go";
    vm.CodigoPostal = "12";

    await vm.SaveCommand.ExecuteAsync(null);

    Assert.That(vm.NombreError, Is.Not.Null);
    Assert.That(vm.ProvinciaError, Is.Not.Null);
    Assert.That(vm.CodigoPostalError, Is.Not.Null);
    Assert.That(vm.HabitantesError, Is.Not.Null);
    Assert.That(vm.Notice, Is.Not.Null);
    Assert.That(_entorno.Navegador.GoBackCount, Is.Zero);
}
```

La última línea es la promesa negativa: con datos inválidos no se vuelve. El proyecto de pruebas apunta a `net10.0` y no referencia el proyecto MAUI, cuyo único destino es Android: un proyecto `net10.0` no puede referenciar un ensamblado de Android sin su *workload* (el componente del SDK que agrega una plataforma, aquí Android) y sin dispositivo (`TUA`, §7.1). Por eso la lógica que se prueba vive en capas que no dependen de MAUI, y el proyecto de pruebas compila sus archivos directamente, como archivos enlazados: una línea por carpeta, para `Domain/`, `Application/`, `Infrastructure/` y `Presentation/` de la app (`MovilidadUrbana.MAUI.Tests.csproj`, líneas 27-30, en `59399ba`). La primera:

```xml
<Compile Include="..\..\src\MovilidadUrbana.MAUI\Domain\**\*.cs" LinkBase="MAUI\Domain" />
```

**EJ-N5.5, la suite Appium (E, `LE@59399ba`).** Demuestra cinco casos en un teléfono Android físico: el filtro sin coincidencias, el alta inválida con su aviso, el alta, edición y baja, el paso 1 vacío que no avanza, y la encuesta completa. Precondiciones: un teléfono conectado por USB, Appium con el driver UIAutomator2 y el entorno de desarrollo del laboratorio; no corre en CI, porque los servidores de integración no traen emulador ni dispositivo. Resultado registrado: dos corridas seguidas 5 de 5 en verde (3 min 21 s y 3 min 5 s, 2026-09-13), y una falsificación que puso en rojo exactamente la prueba cambiada (`PIP`, §5.5). Dónde: https://github.com/hdcm-dev/Lab-E2E.WebBlazor, `tests/MovilidadUrbana.MAUI.UITests/`; las salidas, en `evidencia/2026-09-13-uitests/` (`corrida-a-5-de-5.log`, `corrida-b-5-de-5.log`, `falsificacion.log` y una captura por prueba). Appium.WebDriver 8.0.0.

La falsificación esperó «Paso 2 de 3» donde la app dice «Paso 1 de 3» (`falsificacion.log`, en el idioma del sistema en que corrió):

```text
  Con error NoAvanzaConElPaso1Vacio [5 s]
  Mensaje de error:
     Assert.That(Texto("etiqueta-paso"), Is.EqualTo("Paso 2 de 3"))
  Expected: "Paso 2 de 3"
  But was:  "Paso 1 de 3"
...
Con error! - Con error:     1, Superado:     4, Omitido:     0, Total:     5, Duración: 3 m 3 s - MovilidadUrbana.MAUI.UITests.dll (net10.0)
```

Lo que la suite tuvo que agregar respecto de la web dice qué cambia en un dispositivo (`PIP`, §5.5 y §6.2): esperas por condición de hasta 60 segundos, porque guardar y volver a la lista puede tardar más de 30 en un teléfono modesto; cerrar el teclado **y esperar a que se cierre** antes de tocar, porque un toque durante la animación aterriza en otro lugar; desplazar hasta que el control esté en pantalla; volver a la barra de pestañas en cada `[SetUp]`; y un nombre único por corrida en el alta, porque el dispositivo conserva los datos entre corridas. Sin paralelismo: hay una sola pantalla. Reproducir la corrida pide el teléfono y el entorno del laboratorio; esta guía no la volvió a correr.

#### 5. Preguntas guía

- **Para esta verificación, ¿ViewModel o dispositivo?** Formulala en una frase y buscá las palabras «se ve», «toca», «teclado» o «dispositivo». *Pista:* parte 2, la regla de `PIP` §7.1, y su tabla de ejemplos.
- **¿Qué queda sin probar acá, y dónde se prueba?** *Pista:* `TUA`, §6.3: el enlace, el diseño y la plataforma, en el dispositivo.
- **¿Por qué no se puede referenciar el proyecto MAUI desde una prueba?** *Pista:* parte 4, el párrafo después del código; `TUA`, §7.1.
- **¿Qué identificadores declarás en el XAML de la pantalla de alta?** *Pista:* parte 2, `AutomationId`; `PIP`, §7.2.
- **¿Cuándo no aplica?** Cuando el cliente es web (va a [T-N5.5.1](#t-n5-5-1) y [T-N5.5.2](#t-n5-5-2)), y la parte de dispositivo, cuando no hay teléfono ni emulador disponible en la integración continua: queda local y declarada. *Pista:* parte 4, precondiciones de la suite Appium.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una prueba en el teléfono para cada borde de validación | Los bordes en el ViewModel (segundos, sin dispositivo); en el teléfono, una prueba por estado visible |
| Tocar por coordenadas o por texto visible | Tocar por `AutomationId`, que no cambia con el idioma ni el tamaño de letra |
| `Task.Delay` fijo antes del toque | Esperar una condición: que el control exista en el árbol y el teclado esté cerrado |
| La evidencia dice «pasó en el teléfono» | La evidencia nombra el dispositivo y adjunta la captura de cada prueba |

**Antipatrones.** Referenciar el proyecto MAUI desde las pruebas; afirmar sobre el mecanismo de enlace («se disparó `PropertyChanged` tres veces») en vez de la promesa (`TUA`, §6.2); una prueba que deja el editor abierto y tumba a las siguientes; confiar en una suite de dispositivo que nunca se vio fallar.

**Puntos clave.**
- Sin DOM, la lógica va al ViewModel con dobles; al dispositivo, lo que se ve y se toca.
- Appium localiza por `AutomationId` en el árbol de accesibilidad.
- En el dispositivo: esperas por condición, teclado cerrado, una sola pantalla, datos únicos.
- La guía 7 aplica este tema a su app y remite aquí.

#### 7. Anexo

**Tabla de reparto** (de `PIP`, §7.1), para completar con cada pantalla: una fila por verificación.

| Verificación | ¿ViewModel o dispositivo? | ¿Por qué? |
| --- | --- | --- |
| Con un nombre de dos letras, ¿aparece el error en el nombre? | ViewModel | Es lógica |
| ¿El error se ve junto al campo, en rojo? | Dispositivo | Es enlace y estilo |
| ¿«12,5» llega como 12,5? | Dispositivo | Es el teclado del sistema |
| ¿Cancelar la confirmación no borra? | ViewModel, con el doble de avisos | Es lógica; el diálogo real es de la plataforma |
| ¿«Guardar» queda visible con el teclado abierto? | Dispositivo | Es la plataforma |

**Lista de verificación.**
- [ ] Cada verificación está en la tabla de reparto, con su motivo.
- [ ] El ViewModel se prueba sin referenciar el proyecto MAUI, con dobles de navegación y de avisos.
- [ ] Todo control que toca la prueba de dispositivo tiene `AutomationId` único.
- [ ] Las esperas son por condición; el teclado se cierra antes de tocar.
- [ ] La evidencia nombra el dispositivo y trae una captura por prueba.
- [ ] La suite de dispositivo se vio fallar una vez.

**Fuentes.** `PIP`: https://github.com/hdcm-dev/Lab-Documentos, `Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/Pruebas-De-Interfaz-Por-Pantalla.md`; `TUA`: el mismo repositorio, `…/Test-Guide/Pruebas-Unitarias-Y-Arquitectura.md`, en `82b2fe1`. `LE`, en `59399ba`: `tests/MovilidadUrbana.MAUI.Tests/`, `tests/MovilidadUrbana.MAUI.UITests/`, `evidencia/2026-09-13-uitests/`. Appium.WebDriver: https://www.nuget.org/packages/Appium.WebDriver/8.0.0. Consultados el 2026-12-09.

<a id="u-n5-6"></a>
## U-N5.6 Del criterio al caso; terminado

Marca PPS: esencial (T-N5.6.2, complementario)

**De qué va.** Las historias del caso llegan con sus criterios de aceptación escritos: el alta de un tramo (HC-2) trae seis y el alta de un bacheo (HC-5), cuatro ([Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)). Las pruebas de la guía 1 que ejercitan esas dos altas pasan todas. ¿Alcanza con eso para decir que las dos historias están hechas? Este capítulo responde que no, y lo muestra con una corrida: pone cada criterio al lado de las pruebas que lo verifican, encuentra cuatro criterios que esas pruebas miraban sólo a medias, escribe los casos que faltaban, arma el informe de aceptación desde los resultados y recorre los seis puntos de la definición de terminado del Plan de Trabajo de la PPS. Al final, las dos historias quedan aceptadas y todavía no terminadas, y el capítulo dice por qué.

**Para quién.** El practicante que tiene que cerrar el compromiso, de cualquiera de los tres perfiles del Plan (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). El Plan reparte las pruebas entre «los tres, cada uno sobre su porción», con el perfil B «como referente de pruebas». Sirve en dos escenarios del marco ([Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): E2, el alta de un bacheo sobre un tramo que ya existe, y E7, el paso del problema a las tareas del equipo, que pregunta «con qué criterio de terminado» se construye. De los contextos del marco ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), lo cambia sobre todo C1, el método: con el tradicional los criterios salen de la historia, y con SDD, de la especificación. C3, el alcance (el compromiso frente a los Bloques), y C4, la superficie del tramo, aparecen en filas puntuales de las tablas. Le sirve también a quien lee la guía 3, cuyo capítulo de pruebas aplica este capítulo sin repetirlo.

**Qué deja.** La matriz criterio → caso de una historia, con lo que cada prueba cubre del criterio y lo que le falta; los casos que faltaban, vistos en rojo; la lista de terminado con su evidencia, punto por punto; y el informe de aceptación generado desde una corrida, con cada prueba vinculada a su historia. Se comprueba con la matriz criterio → caso del alta del bacheo, demostrada ante un compañero, y con la parte de aceptación del «informe de pruebas de aceptación y de usabilidad» que pide el Plan. Ejercita el punto 1 de la definición de terminado y la aceptación del compromiso.

**Qué hay que saber antes.**
- [U-N5.1](#u-n5-1) (esta guía, «Qué es una prueba y sus tipos»): la pregunta de una prueba y su nivel. Aquí cada prueba declara su nivel.
- Para leer el código de la parte 4 de [T-N5.6.1](#t-n5-6-1): [T-N5.3.1](#t-n5-3-1) (esta guía), donde se presenta entero `ApiConBase.cs`, la clase de la que heredan las pruebas de la API.
- Las historias HC-2, HC-5 y HC-8 se dan hechas en `Caso-De-Estudio.md` ([§3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)); se aprende a escribirlas, con sus criterios «dado, cuando, entonces», en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) ([T-N7.3.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-4)).
- El código que se prueba es EJ-N4.11, el alta de un bacheo de la guía 1, que se presenta en [T-N4.3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-3-1). No hace falta haberlo escrito: alcanza con saber que trae la API del alta del tramo y la del bacheo, con sus pruebas.

**Temas.** [T-N5.6.1 Criterio y caso](#t-n5-6-1) · [T-N5.6.2 Del requerimiento al caso](#t-n5-6-2) · [T-N5.6.3 Definición de terminado](#t-n5-6-3) · [T-N5.6.4 Aceptación del compromiso](#t-n5-6-4)

<a id="t-n5-6-1"></a>
### T-N5.6.1 Criterio y caso

Marca PPS: esencial · Escenarios: E2, E7 · Ejemplos: EJ-N5.6 (E: *Test Cases* y *Test Plan* de Lab-Documentos, en `82b2fe1`) · EJ-N5.9 (AC, con `SALIDA.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A poner cada criterio de aceptación de una historia al lado de las pruebas que lo verifican, y a distinguir la prueba que demuestra todo el criterio de la que demuestra sólo una parte.

**Qué se necesita.** Las historias HC-2 y HC-5 del caso de estudio, y una suite que ya pasa: la de EJ-N4.11, de la guía 1.

Una suite en verde dice que ninguna de sus pruebas falló. No dice qué criterios de qué historias quedaron demostrados: para eso hace falta una tabla que vaya de cada criterio a las pruebas que lo verifican, y que diga si cada una mira todo lo que el criterio promete. Esa tabla es la matriz criterio → caso. En el ejemplo de esta sección, las 97 pruebas que la guía 1 ya tenía para el alta del tramo y la del bacheo están en verde, y aun así cuatro de los diez criterios quedan cubiertos a medias: sus pruebas miraban el código de respuesta y no el resto del «entonces». La matriz es el artefacto de esta sección; con ella, [T-N5.6.3](#t-n5-6-3) decide el punto 1 de la definición de terminado y [T-N5.6.4](#t-n5-6-4) arma el informe de aceptación.

#### 2. Definición

**Pregunta: la de [T-N5.6.3](#t-n5-6-3) y la de [T-N5.6.4](#t-n5-6-4).** Este tema no tiene pregunta propia: da la herramienta con que se responden las dos que siguen, «¿cuándo puedo decir que una historia está hecha?» y «¿cómo muestro, al cerrar el compromiso, que cada historia cumple lo acordado?».

Dos términos de apoyo. Un **criterio de aceptación** es una condición verificable de una historia, con la forma «dado, cuando, entonces»: dado un estado, cuando alguien hace algo, entonces pasa algo que se puede observar. El glosario del Plan de Trabajo lo define así: «Condición verificable con la forma "dado, cuando, entonces"». Un **requisito** es lo que el sistema tiene que cumplir; en este caso, cada historia con sus criterios.

**El caso frente al criterio.**

**Respuesta: un caso de prueba es la verificación instrumentada de un criterio: con qué datos, desde qué estado, con qué acción y qué resultado observable decide si pasó.**

Resuelve que el criterio, escrito en el lenguaje del negocio, se pueda comprobar sin discutir. *Test Cases*, la guía de casos de prueba de Lab-Documentos (en adelante `TCS`), lo separa así: «El criterio de aceptación pertenece al requisito y expresa la condición de negocio», y «El caso es la verificación instrumentada de esa condición: con qué sala, en qué horario, con qué usuario, esperando qué código de respuesta. Un criterio de aceptación genera típicamente varios casos» (`TCS` §2, L42). El caso se nombra con el prefijo `TC-` y un número que no cambia. **Qué no es:** el criterio. El criterio pertenece a la historia y no se toca para que una prueba pase; si el caso no lo puede demostrar, se cambia el caso o el código, nunca el criterio. Tampoco es el método de prueba: «El código automatizado es la implementación del caso, y puede haber más de uno para el mismo caso —en niveles distintos—» (`TCS` §2, L44). En [U-N5.1](#u-n5-1) se llamó «prueba» al método marcado con `[Test]` y se dejó «caso» para el `TC-`; aquí se ve por qué se separan: el caso TC-502 tiene cuatro pruebas, en tres niveles, y las cuatro implementan el mismo caso.

**La tabla que va del criterio a sus pruebas.**

**Respuesta: la matriz criterio → caso es una tabla con una fila por prueba que dice qué criterio instrumenta, con qué caso, en qué nivel, y si cubre todo el criterio o sólo una parte.**

Resuelve dos preguntas que, sin ella, sólo se contestan leyendo todo el código. `TCS` lo dice así: «La matriz se lee en dos direcciones y cada una responde una pregunta distinta. De requisito a caso: ¿qué quedó sin cubrir? De caso a requisito: ¿qué se rompe si cambio esta regla, y qué hay que reejecutar?» (`TCS` §4.2, L108). **Qué no es:** la cobertura de código, el porcentaje de líneas que las pruebas recorren. Una línea puede ejecutarse durante una prueba sin que nadie verifique su regla: «La fila sin cobertura es información accionable que ninguna métrica de cobertura de código habría revelado» (`TCS` §4.2, L119). Tampoco es la lista de las pruebas de la suite: una prueba que no instrumenta ningún criterio no entra a la matriz, y un criterio sin prueba sí entra, con su fila vacía.

**La prueba que cubre todo el criterio.**

**Respuesta: un criterio queda demostrado sólo si al menos una prueba verifica todo lo que dice su «entonces» y pasa; las que verifican una parte se anotan con lo que les falta y no alcanzan solas.**

Resuelve el autoengaño de marcar como cubierto lo que se verificó a medias (`TCS` §4.2, L119: «La fila parcial evita el autoengaño de marcar como cubierto lo que se verificó a medias»). El «entonces» de HC-2.5 dice «el sistema lo rechaza sin guardar nada»: una prueba que mira sólo el 400 verifica el rechazo y no mira la base, así que cubre una parte. La plantilla de `TCS` lo advierte en el campo del resultado esperado: «Incluir lo que NO debe pasar: un defecto que produce el efecto y además el error pasaría un caso que solo verifica el código de respuesta» (`TCS` §7, L492-L494). **Qué no es:** «la prueba pasa». Una prueba parcial pasa aunque el sistema guarde el tramo y además responda 400. La columna «cubre», con «todo» o «parte: …», es criterio de esta guía: `TCS` marca «Parcial» por requisito, y aquí se marca por prueba, para que se vea cuál prueba falta. El nivel no decide solo, y también es criterio de esta guía: una unitaria puede cubrir «todo» cuando el «entonces» no nombra nada que vea el cliente, como «el sistema la rechaza» de HC-2.4 y HC-5.3; si nombra un mensaje, un código de respuesta o lo que queda guardado, hace falta la prueba del nivel donde eso se ve ([T-N5.1.4](#t-n5-1-4)).

#### 3. Aplicación por escenario

E1 a E7 son los escenarios del marco y C1 a C5 sus contextos ([Marco de referencia, §2 y §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)).

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La misma matriz, para HC-2, el alta del tramo: seis criterios, de los cuales tres (HC-2.1, HC-2.3 y HC-2.5) estaban cubiertos a medias | C4: la superficie fuera del catálogo es parte del criterio HC-2.5 |
| E2 | La matriz de HC-5, el alta del bacheo: cuatro criterios; HC-5.2, «dice entre qué progresivas tiene que estar», estaba cubierto a medias | Ninguno |
| E3, E5, E6 | No aplica: las historias de la edición desde QGIS son de los Bloques 1 y 2, y las de E5 y E6 son de la extensión opcional; el caso de estudio no las da en esta versión. Los casos de QGIS de los Bloques son de [T-N5.4.2](#t-n5-4-2) | — |
| E4 | La historia HC-9 trae sus criterios; uno de ellos pide que cada escritura se pruebe contra PostgreSQL con PostGIS real. Sus casos llegan con la integración del caso, en el cierre desde cero | — |
| E7 | Los criterios ya son la lista de casos antes de que exista el código: la matriz se puede empezar con la historia. `TCS` lo pide en desarrollo nuevo: los casos «se escriben antes de que exista el código» (§3, L61) | C1, abajo |

En C1 la matriz es la misma y cambia de dónde sale el criterio. Con el método tradicional, el criterio viene de la historia, que se escribe en la guía 3 ([U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3)). Con SDD, viene de la especificación, y la matriz criterio → prueba de la spec se arma en la guía 5 ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

**EJ-N5.6 (E).** Demuestra la anatomía de un caso de prueba, la matriz de trazabilidad con sus filas «Sin cobertura» y «Parcial», y la plantilla comentada de un conjunto de casos. Precondiciones: ninguna: son dos documentos. Resultado esperado: no se corre; se lee `TCS` §4.1 (anatomía), §4.2 (matriz) y §7 (plantilla), y *Test Plan* (`TPL`) para el lugar de los casos dentro del plan. Dónde: repositorio público `hdcm-dev/Lab-Documentos`, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Cases.md` y `Test-Plan.md`, en `82b2fe1`. Sus ejemplos son de reservas de salas, no del caso vial: aquí se toma la forma, y el contenido sale de HC-2 y HC-5.

**EJ-N5.9 (AC).** Demuestra que un criterio de aceptación se demuestra con un caso que verifica todo su «entonces», no con una prueba que pasa. Arma la matriz de HC-2 y HC-5 sobre las pruebas que ya tenía EJ-N4.11, encuentra los criterios cubiertos a medias, escribe los cinco casos que faltaban, corre todo contra PostGIS y genera el informe de aceptación; después recorre los seis puntos de terminado. Precondiciones: Docker con Compose (la corrida usó Docker 29.10.1 y Docker Compose 5.8.1); las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403`, la del `global.json` del repositorio, y `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`); el repositorio de guías clonado entero, porque el ejemplo usa EJ-N4.11 por ruta relativa; y un `.env` con una clave propia para la base. Paquetes, del `Directory.Packages.props` del repositorio: NUnit 4.3.2, NUnit3TestAdapter 5.0.0, Microsoft.NET.Test.Sdk 17.14.0 y Microsoft.AspNetCore.Mvc.Testing 10.0.11. Resultado esperado: el build da 0 avisos y 0 errores; las cuatro suites pasan (52 de Domain, 17 de Application, 28 de la API con base y 5 de aceptación) y el informe dice «HC-2: aceptada (6 de 6 criterios)» y «HC-5: aceptada (4 de 4 criterios)»; tres fallas provocadas dejan una historia o las dos sin aceptar. Dónde: `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/`, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09); parte de `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/`, en `aa7a889`, sin cambios.

Esta sección usa los pasos 1 a 4 (los criterios, la matriz y los casos que faltaban) y la falla provocada B. La definición de terminado y la falla C son de [T-N5.6.3](#t-n5-6-3); la corrida, el informe y la falla A, de [T-N5.6.4](#t-n5-6-4). Para reproducir las fallas, primero va la corrida de [T-N5.6.4](#t-n5-6-4): A y B leen sus resultados, y C la repite con una regla rota.

**Paso 1. Los criterios, copiados de la historia.** `criterios.psv`, completo. Es un archivo de texto con una fila por criterio y las columnas separadas por `|` (por eso `.psv`, *pipe-separated values*); las líneas que empiezan con `#` son comentarios. El número del criterio es su lugar en la historia: HC-2.3 es el tercer «dado, cuando, entonces» de HC-2. El texto se copia de `Caso-De-Estudio.md` §3.2 sin cambiar una palabra.

```text
# Los criterios de aceptación de HC-2 y HC-5, tal como los da el caso de estudio (sección 3.2), en su orden.
# El número del criterio es su lugar en la historia: HC-2.3 es el tercer «dado, cuando, entonces» de HC-2.
# El criterio pertenece al requisito: este archivo no se toca para que una prueba pase.
#
# historia | criterio | dado, cuando, entonces
HC-2 | HC-2.1 | Dado que la ruta RN9999 existe y el código RN99990040 no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.
HC-2 | HC-2.2 | Dado que RN99990040 ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.
HC-2 | HC-2.3 | Dado un código que no respeta el formato, como RX12, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.
HC-2 | HC-2.4 | Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
HC-2 | HC-2.5 | Dado un pedido al que le falta un dato, o con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.
HC-2 | HC-2.6 | Dado un código cuya ruta no existe, como RN12340010, cuando intento el alta, entonces el sistema lo rechaza como una regla más del alta, igual que el código repetido.
HC-5 | HC-5.1 | Dado el tramo RN99990020, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
HC-5 | HC-5.2 | Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
HC-5 | HC-5.3 | Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
HC-5 | HC-5.4 | Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.
```

Los criterios van en un archivo propio, separados de la matriz, por una razón que muestra la falla provocada B: si un criterio se quedara sin ninguna fila en la matriz y no hubiera otra lista de criterios, nadie notaría que falta.

**Paso 2. La matriz, a mano.** `matriz.psv`, completo. Una fila por prueba automatizada. Para cada criterio, se buscan en las pruebas de EJ-N4.11 las que lo ejercitan, se lee qué afirman y se anota si eso es todo el «entonces» o qué le falta. Las columnas: el criterio; el caso (`TC-`), estable aunque la prueba se reescriba; qué verifica; el nivel; «todo» o «parte: …»; la suite, que es el nombre del archivo de resultados; el método; y, cuando un método corre con varios datos, un trozo de esos datos para elegir uno solo.

```text
# La matriz criterio → caso de HC-2 y HC-5. Cada fila es una prueba automatizada que implementa un caso (TC-).
# Un caso puede tener más de una prueba, en niveles distintos; un criterio puede tener más de un caso.
#
# criterio  el del archivo criterios.psv.
# caso      el identificador estable del caso: no cambia aunque la prueba se reescriba.
# cubre     «todo» si la prueba verifica todo el «entonces» del criterio; «parte: …» dice qué le falta.
#           Un criterio cumple sólo si al menos una prueba que cubre todo pasó y ninguna falló.
# suite     el nombre del .trx que deja correr-aceptacion.sh.
# prueba    el nombre del método; argumento, un trozo de los argumentos para elegir un solo TestCase.
#
# criterio | caso | qué verifica | nivel | cubre | suite | prueba | argumento
HC-2.1 | TC-201 | el alta válida responde 201 y la consulta de esa ubicación responde 200 | integración: API y PostGIS | parte: no mira lo consultado | N4.11-WebAPI | Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 |
HC-2.1 | TC-201 | el caso de uso guarda el tramo, confirma una vez y devuelve su id | unitaria: Application | parte: no consulta lo guardado | N4.11-Application | El_alta_valida_guarda_el_tramo_confirma_una_vez_y_devuelve_su_id |
HC-2.1 | TC-201 | 201, y la consulta de esa ubicación devuelve el código, la superficie y las progresivas del alta | integración: API y PostGIS | todo | N5.9-Aceptacion | TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta |
HC-2.2 | TC-202 | el mismo código otra vez: 422 con «Ya existe un tramo con el código RN99990040.» y un solo tramo en la base | integración: API y PostGIS | todo | N4.11-WebAPI | El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso |
HC-2.2 | TC-202 | el caso de uso rechaza el código repetido y no guarda | unitaria: Application | todo | N4.11-Application | El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada |
HC-2.3 | TC-203 | RX12: el dominio lo rechaza | unitaria: Domain | parte: no mira el mensaje | N4.11-Domain | Un_codigo_con_otro_formato_se_rechaza | "RX12"
HC-2.3 | TC-203 | RX12: la API responde 422 | integración: API y PostGIS | parte: no mira el mensaje | N4.11-WebAPI | Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio |
HC-2.3 | TC-203 | RX12: 422 y el mensaje dice el formato esperado (RN, RH o RI) | integración: API y PostGIS | todo | N5.9-Aceptacion | TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado |
HC-2.4 | TC-204 | destino menor que el origen: 422 y nada en la base | integración: API y PostGIS | parte: no prueba el destino igual al origen | N4.11-WebAPI | Destino_menor_que_el_origen_422_lo_rechaza_el_dominio |
HC-2.4 | TC-204 | destino menor que el origen (20 → 12,5): el dominio lo rechaza | unitaria: Domain | parte: no prueba el destino igual al origen | N4.11-Domain | Crear_con_el_destino_antes_del_origen_se_rechaza | 12.5
HC-2.4 | TC-205 | destino igual al origen (10 → 10), el borde: el dominio lo rechaza | unitaria: Domain | todo | N4.11-Domain | Crear_con_el_destino_antes_del_origen_se_rechaza | 10.0
HC-2.5 | TC-206 | falta la progresiva de destino: 400 | integración: API y PostGIS | parte: no mira que no se guardó nada | N4.11-WebAPI | Falta_un_dato_400_sin_llegar_a_la_accion |
HC-2.5 | TC-206 | falta la progresiva de destino: 400 y ningún tramo RN99990040 en la base | integración: API y PostGIS | todo | N5.9-Aceptacion | Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada | TC-206
HC-2.5 | TC-207 | superficie fuera del catálogo (Ripio, pavimentada): 400 | integración: API y PostGIS | parte: no mira que no se guardó nada | N4.11-WebAPI | Una_superficie_fuera_del_catalogo_400 |
HC-2.5 | TC-207 | superficie Ripio: 400 y ningún tramo RN99990040 en la base | integración: API y PostGIS | todo | N5.9-Aceptacion | Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada | TC-207
HC-2.6 | TC-208 | RN12340010: 422 con «La ruta RN1234 no existe.» y nada en la base | integración: API y PostGIS | todo | N4.11-WebAPI | Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir |
HC-2.6 | TC-208 | el caso de uso rechaza la ruta que no existe y no guarda | unitaria: Application | todo | N4.11-Application | El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada |
HC-5.1 | TC-501 | el alta válida responde 201 y la consulta lo muestra detectado en RN99990020 | integración: API y PostGIS | todo | N4.11-WebAPI | Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo |
HC-5.1 | TC-501 | el caso de uso guarda el bacheo detectado en su tramo y confirma una vez | unitaria: Application | todo | N4.11-Application | El_alta_valida_guarda_el_bacheo_detectado_en_su_tramo_y_confirma_una_vez |
HC-5.1 | TC-501 | el bacheo del conjunto de ejemplo nace detectado y colgado de su tramo | unitaria: Domain | parte: crea el bacheo, no lo registra | N4.11-Domain | El_bacheo_del_conjunto_de_ejemplo_nace_detectado_y_colgado_de_su_tramo |
HC-5.2 | TC-502 | km 13: 422 con el dato progresivaKm y un mensaje que empieza «… entre » | integración: API y PostGIS | parte: no mira entre qué progresivas | N4.11-WebAPI | Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir | "13"
HC-5.2 | TC-502 | km 13: el dominio lo rechaza | unitaria: Domain | parte: no mira el mensaje | N4.11-Domain | Un_bacheo_fuera_del_tramo_se_rechaza | 13
HC-5.2 | TC-502 | km 13: el caso de uso no guarda ni confirma | unitaria: Application | parte: no mira el mensaje | N4.11-Application | Una_regla_del_bacheo_rota_no_guarda_ni_confirma | "ProgresivaKm"
HC-5.2 | TC-502 | km 13: 422 y el mensaje dice las dos progresivas del tramo (0 y 12,5) | integración: API y PostGIS | todo | N5.9-Aceptacion | TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas |
HC-5.3 | TC-503 | área 0: 422 con el dato areaM2 y nada en la base | integración: API y PostGIS | parte: no prueba un área negativa | N4.11-WebAPI | Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir | "0","areaM2"
HC-5.3 | TC-504 | área 0 y área -1: el dominio las rechaza, al crear y al corregir | unitaria: Domain | todo | N4.11-Domain | Un_area_que_no_es_mayor_que_cero_se_rechaza_al_crear_y_al_corregir |
HC-5.4 | TC-505 | RN99990099: 422 con «No existe el tramo RN99990099.» y nada en la base | integración: API y PostGIS | todo | N4.11-WebAPI | Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir | "RN99990099"
HC-5.4 | TC-505 | el caso de uso rechaza el tramo que no existe, o mal escrito, nombrándolo, y no guarda | unitaria: Application | todo | N4.11-Application | Un_tramo_que_no_existe_o_mal_escrito_se_rechaza_nombrando_el_tramo_y_no_se_guarda |
```

Las cinco filas de la suite `N5.9-Aceptacion` son las del paso 4: se escribieron después de ver la matriz sin ellas. La columna «argumento» existe porque un método con `[TestCase]` corre una vez por cada juego de datos, y el archivo de resultados guarda cada corrida con sus datos en el nombre, por ejemplo `Crear_con_el_destino_antes_del_origen_se_rechaza(10.0d,10.0d)`; las cadenas van entre comillas (`SALIDA.md`, «Lo que sirve a quien escribe»). Por eso TC-204 y TC-205 usan el mismo método con datos distintos: 12,5 es un destino menor que el origen y 10 es el borde, el destino igual al origen.

La fila de TC-201 en la API dice «parte: no mira lo consultado», y vale la pena ver por qué. HC-2.1 promete «queda registrado y puedo consultarlo», y `Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200` comprueba el 201 y que la consulta de esa ubicación responde 200: imprime los campos que devuelve, pero no los compara con los del alta. Si «puedo consultarlo» se leyera como «la consulta lo encuentra», esa fila diría «todo». La matriz usa la lectura estricta: lo consultado tiene que ser lo que se dio de alta. Por eso HC-2.1 tiene un caso más, en el paso 4, que compara el código, la superficie y las progresivas de la consulta con las del pedido. Es el mismo juicio del paso 3, y la lectura elegida se escribe para que otro la pueda discutir.

**Paso 3. Lo que mostró la matriz sin los casos nuevos.** Con sólo las 23 filas de la cadena, la matriz dejaba cuatro criterios en «parte»:
- **HC-2.1** dice «queda registrado y puedo consultarlo». La prueba de la API verifica el 201 y que la consulta de esa ubicación responda 200; imprime los campos que devuelve, pero no los compara con los del alta. La de Application no consulta lo guardado.
- **HC-2.3** dice «y dice cuál es el formato esperado». Las dos pruebas de la cadena verifican el rechazo de `RX12` (el dominio lanza la excepción; la API responde 422), y ninguna lee el mensaje.
- **HC-2.5** dice «sin guardar nada». Las dos pruebas de la cadena verifican el 400 y no miran la base.
- **HC-5.2** dice «y dice entre qué progresivas tiene que estar». La prueba de la API verifica que el mensaje empiece con «El bacheo tiene que estar dentro del tramo: entre » y no qué progresivas nombra; las de Domain y Application no miran el mensaje.

En los cuatro, la prueba de la cadena responde una pregunta legítima de su nivel ([T-N5.1.4](#t-n5-1-4)): ¿se rechaza? Lo que falta es la pregunta del criterio entero. La salida de esa matriz y de su informe es la falla provocada A, en [T-N5.6.4](#t-n5-6-4).

**Paso 4. Los casos que faltaban.** Los cinco casos nuevos van en un proyecto de pruebas propio, que referencia la API de EJ-N4.11 por ruta relativa y no copia su código. Cada prueba lleva tres propiedades de NUnit: la historia, el criterio y el caso. `[Property("Nombre", "valor")]` es un atributo de NUnit que le pega a una prueba un dato con nombre; queda en los resultados y sirve para filtrar y trazar. `tests/EJ-N5.9.Aceptacion.Tests/EJ-N5.9.Aceptacion.Tests.csproj`, en la carpeta del ejemplo; aquí va el grupo que enlaza la cadena:

```xml
  <!--
    Los casos que faltaban se prueban contra la API de EJ-N4.11 (el alta del tramo y la del bacheo), por ruta
    relativa y sin copiar su código. La base de cada prueba la arma el mismo ApiConBase de EJ-N4.11: se enlaza el
    archivo, no se copia.
  -->
  <ItemGroup>
    <ProjectReference Include="..\..\..\..\01-Clean\EJ-N4.11-Alta-Bacheo\src\EJ-N4.11.Tramos.WebAPI\EJ-N4.11.Tramos.WebAPI.csproj" />
    <Compile Include="..\..\..\..\01-Clean\EJ-N4.11-Alta-Bacheo\tests\EJ-N4.11.Tramos.WebAPI.Tests\Api\ApiConBase.cs" Link="Cadena\ApiConBase.cs" />
  </ItemGroup>
```

`<Compile Include=… Link=…>` compila un archivo que vive en otra carpeta como si estuviera en ésta, sin copiarlo. El archivo enlazado, `ApiConBase.cs` de EJ-N4.11, es el mismo, sin cambios, que [T-N5.3.1](#t-n5-3-1) muestra entero para EJ-N3.16 (`diff` vacío entre los dos): levanta la API dentro del proceso de la prueba, borra, migra y siembra la base con el conjunto de ejemplo antes de cada prueba, e imprime cada pedido y su respuesta. Los casos nuevos usan dos de sus métodos: `PedirAsync`, que hace el pedido HTTP y devuelve el estado y el cuerpo, y `TramosConCodigoAsync`, que cuenta en la base, por fuera de la API, cuántos tramos hay con un código.

`tests/EJ-N5.9.Aceptacion.Tests/AltaDeTramoCriteriosTests.cs`, completo:

```csharp
using System.Net;
using System.Text.Json;
using Tramos.WebAPI.Tests.Api;

namespace Aceptacion.Tests;

/// <summary>
/// Los casos de HC-2 que la matriz encontró a medias: las pruebas de EJ-N4.11 veían el código de respuesta, pero no
/// todo el «entonces» del criterio. Cada caso lleva su historia, su criterio y su id como propiedades: con ellas se
/// filtra (dotnet test --filter "Historia=HC-2") y se traza. La base la arma ApiConBase: el conjunto de ejemplo,
/// borrado, migrado y sembrado antes de cada prueba.
/// </summary>
[Category("Base")]
[NonParallelizable]
[Property("Historia", "HC-2")]
public class AltaDeTramoCriteriosTests : ApiConBase
{
    // HC-2.1: «… entonces queda registrado y puedo consultarlo». La consulta tiene que devolver lo que se dio de alta,
    // no sólo responder 200.
    [Test]
    [Property("Criterio", "HC-2.1")]
    [Property("Caso", "TC-201")]
    public async Task TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta()
    {
        var (estado, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""");
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));

        var (consulta, _, json) = await PedirAsync(HttpMethod.Get, respuesta.Headers.Location!.AbsolutePath);
        Assert.That(consulta, Is.EqualTo(HttpStatusCode.OK));
        using var documento = JsonDocument.Parse(json);
        var tramo = documento.RootElement;
        Assert.That(tramo.GetProperty("codigo").GetString(), Is.EqualTo("RN99990040"));
        Assert.That(tramo.GetProperty("superficie").GetString(), Is.EqualTo("Pavimentada"));
        Assert.That(tramo.GetProperty("progresivaOrigenKm").GetDecimal(), Is.EqualTo(20m));
        Assert.That(tramo.GetProperty("progresivaDestinoKm").GetDecimal(), Is.EqualTo(31.5m));
    }

    // HC-2.3: «… entonces el sistema lo rechaza y dice cuál es el formato esperado».
    [Test]
    [Property("Criterio", "HC-2.3")]
    [Property("Caso", "TC-203")]
    public async Task TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/tramos",
            """{"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        var detalle = Detalle(cuerpo);
        Assert.That(detalle, Does.Contain("no tiene el formato esperado"));
        Assert.That(detalle, Does.Contain("RN, RH o RI"));
    }

    // HC-2.5: «… entonces el sistema lo rechaza sin guardar nada». El 400 solo no alcanza: hay que mirar la base.
    [TestCase("TC-206", """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}""")]
    [TestCase("TC-207", """{"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""")]
    [Property("Criterio", "HC-2.5")]
    public async Task Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada(string caso, string pedido)
    {
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", pedido);

        Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest), caso);
        Assert.That(await TramosConCodigoAsync("RN99990040"), Is.Zero, $"{caso}: no se guardó nada");
    }

    private static string Detalle(string cuerpo)
    {
        using var documento = JsonDocument.Parse(cuerpo);
        return documento.RootElement.GetProperty("detail").GetString() ?? "";
    }
}
```

TC-201 da de alta el mismo tramo que la prueba de la cadena, sigue la ubicación que devuelve el 201 y compara lo que trae la consulta con lo que se mandó: el código, la superficie y las dos progresivas. `[Category("Base")]` marca las pruebas que necesitan la base, como en [U-N5.3](#u-n5-3); `[NonParallelizable]` impide que corran a la vez, porque todas borran y siembran la misma base. `detail` es el campo del cuerpo de error (formato *problem details*) donde la API pone el mensaje. TC-206 y TC-207 son dos casos de un mismo criterio con un solo método: el primer dato del `[TestCase]` es el id del caso, para que el resultado diga cuál falló.

`tests/EJ-N5.9.Aceptacion.Tests/AltaDeBacheoCriteriosTests.cs`, completo:

```csharp
using System.Net;
using System.Text.Json;
using Tramos.WebAPI.Tests.Api;

namespace Aceptacion.Tests;

/// <summary>
/// El caso de HC-5 que la matriz encontró a medias: la prueba de EJ-N4.11 mira que el mensaje empiece con
/// «… entre », pero no que diga entre qué progresivas. El tramo RN99990020 del conjunto de ejemplo va de 0 a 12,5 km.
/// </summary>
[Category("Base")]
[NonParallelizable]
[Property("Historia", "HC-5")]
public class AltaDeBacheoCriteriosTests : ApiConBase
{
    // HC-5.2: «… entonces el sistema la rechaza y dice entre qué progresivas tiene que estar».
    [Test]
    [Property("Criterio", "HC-5.2")]
    [Property("Caso", "TC-502")]
    public async Task TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Post, "/api/bacheos",
            """{"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}""");

        Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        using var documento = JsonDocument.Parse(cuerpo);
        Assert.That(documento.RootElement.GetProperty("dato").GetString(), Is.EqualTo("progresivaKm"));
        var detalle = documento.RootElement.GetProperty("detail").GetString();
        Assert.That(detalle, Does.Contain("entre 0"), "la progresiva de origen del tramo");
        Assert.That(detalle, Does.Contain("12.5"), "la progresiva de destino del tramo");
    }
}
```

La corrida está en [T-N5.6.4](#t-n5-6-4). El tramo de la salida que muestra TC-201 y los dos casos de mensaje, tal como lo imprime `PedirAsync` (`SALIDA.md`, paso 1). La salida de cada prueba aparece cuando el registro la vuelca, así que el pedido de TC-203 se ve antes del resultado de TC-201:

```text
> {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-4fe7e3991119bd70aae08d864dd5c88a-e37991df0b05c2f8-00","dato":"progresivaKm"}


  Passed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [2 s]
 


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/8724c926-8e6b-411c-b1ea-27492d01f0da

> GET /api/tramos/8724c926-8e6b-411c-b1ea-27492d01f0da
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"8724c926-8e6b-411c-b1ea-27492d01f0da","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}


> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-7a73c0f64e9a66940587a89072159f3d-119fa0c9787b0cda-00"}


  Passed TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta [332 ms]


  Passed TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado [973 ms]
```

El mensaje del bacheo dice «entre 0.000 y 12.500 km»: los tres decimales salen de la base. Por eso TC-502 busca «entre 0» y «12.5», que aparecen en ese texto, y no la frase entera. La consulta de TC-201 también trae las progresivas con tres decimales (`20.000` y `31.500`), y el caso las compara como números (`GetDecimal()` contra `20m` y `31.5m`), no como texto. En los dos 400 de TC-206 y TC-207, el cuerpo sólo dice qué campo falló (`"The ProgresivaDestinoKm field is required."` y `"The Superficie field does not equal any of the values specified in AllowedValuesAttribute."`); lo que los hace cubrir todo el criterio es la segunda aserción, que cuenta cero tramos `RN99990040` en la base.

**La falla provocada B: un criterio sin caso.** Desde la carpeta del ejemplo, con los resultados de la corrida en `resultados/`, se borran de la matriz las filas de HC-5.4 y se vuelve a generar el informe (`SALIDA.md`, «Las órdenes de las fallas»):

```bash
grep -v '^HC-5.4 ' matriz.psv > /tmp/matriz-sin-hc54.psv
mkdir -p /tmp/B
dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-sin-hc54.psv --resultados resultados --salida /tmp/B
```

```text
################ 4. Falla provocada B: un criterio sin caso (la matriz sin las filas de HC-5.4)  [2026-12-09T14:28:32Z]
Matriz: /trabajo/out/B/Matriz-Criterio-Caso.md
Informe: /trabajo/out/B/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: NO aceptada: HC-5.4 sin caso
rc=1
```

Un criterio sin caso no falla: falta. El informe lo dice «sin caso» y la matriz, «sin cobertura». La salida es la del paso 4 de `SALIDA.md`, corrido antes de sumar el caso nuevo de TC-201; las filas de HC-5 no cambiaron. Las órdenes de esta falla usan `dotnet` y los resultados de la corrida, no la base: corren en el contenedor del SDK, después de la corrida de [T-N5.6.4](#t-n5-6-4). El `mkdir -p` va porque la herramienta del informe no crea la carpeta de `--salida`: sin él, termina con `DirectoryNotFoundException` (`SALIDA.md`, paso 2). Las rutas `/trabajo/out/B/` de la salida son las de la corrida capturada, que trabajó sobre una copia del ejemplo montada en el contenedor (`SALIDA.md`, «Dónde»); con las órdenes de arriba, los dos archivos quedan en `/tmp/B`.

#### 5. Preguntas guía

- HC-2.5 dice «sin guardar nada», y la prueba de la cadena espera un 400. ¿Por qué esa prueba sola no demuestra el criterio, y qué tiene que mirar además?
  *Pista:* las filas de TC-206 en `matriz.psv` y la segunda aserción de `Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada`, en el paso 4.
- Si alguien borra las filas de un criterio en la matriz, ¿qué te avisa? ¿Por qué hace falta que los criterios estén en un archivo aparte?
  *Pista:* la falla provocada B, al final de la parte 4, y el comentario de cabecera de `criterios.psv`.
- TC-502 tiene cuatro pruebas en tres niveles. ¿Es una duplicación que conviene quitar?
  *Pista:* qué pregunta responde cada nivel en [T-N5.1.4](#t-n5-1-4), y el tercer antipatrón de la parte 6.
- ¿Qué parte de HC-2.4 queda sin demostrar si borrás TC-205?
  *Pista:* la columna «cubre» de las filas de HC-2.4 en `matriz.psv`.
- Te piden cambiar el texto de HC-5.2 para que la prueba de la cadena alcance. ¿Qué respondés?
  *Pista:* el «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando no hay criterio escrito: no se inventa uno para tener qué trazar, se vuelve a quien hizo el pedido ([T-N5.6.2](#t-n5-6-2)).
  *Pista:* el primer bloque de la parte 2 («el criterio pertenece al requisito»).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «HC-2.3: cubierto por `Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio`», que mira sólo el 422 | «HC-2.3: TC-203; la prueba de la API cubre parte (no mira el mensaje); TC-203 en aceptación cubre todo» |
| La matriz es la lista de las pruebas que existen | La matriz parte de la lista de criterios: un criterio sin prueba aparece con su fila «sin cobertura» |
| El caso se llama como el método, y cambia si el método se renombra | El caso tiene un id `TC-` estable, y el método es una de sus implementaciones |
| Para que la prueba pase, el criterio se reescribe: «entonces responde 422» | El criterio queda como lo da la historia, y se agrega el caso que mira el mensaje |

**Antipatrones.**
- **El verde como aceptación.** Las 97 pruebas de la cadena en verde no demostraban cuatro criterios ([T-N5.6.4](#t-n5-6-4), falla A).
- **La fila «parcial» borrada.** Marcar como cubierto lo que se verificó a medias esconde justo el hueco que la matriz tenía que mostrar.
- **La duplicación entre niveles.** `TCS` la señala: «La misma regla verificada en unitario, integración y E2E. Triplica el costo de mantenimiento» (§6, L425). No es duplicación si cada nivel responde una pregunta distinta, como en TC-502: el dominio responde si la regla existe; el caso de uso, si no guarda ni confirma; la API con base, qué ve el cliente. Lo es si las tres miran lo mismo (criterio de esta guía).
- **La matriz en una hoja aparte.** `TCS` advierte que, mantenida a mano en una hoja de cálculo, «se desincroniza en dos sprints» (§4.2, L121). Aquí la matriz está en el repositorio, junto al código, y el documento se genera.

**Puntos clave.**
- El criterio pertenece a la historia; el caso es su verificación; la prueba es una implementación del caso.
- Un criterio se demuestra sólo con una prueba que mira todo su «entonces».
- La matriz va del criterio a la prueba, no al revés: así se ve lo que falta.

#### 7. Anexo

La plantilla del caso de prueba de la guía es `Plantilla-Caso-De-Prueba.md`, en la carpeta de la guía 2. Toma los campos de `TCS` (§4.1 y §7) y suma cuatro de esta guía: la capa, la cuenta con que escribe, la falla vista y el origen. Así se completa con TC-502:

| Campo | Pregunta que lo completa | TC-502 |
| --- | --- | --- |
| `TC-` | ¿Qué id estable lo nombra, aunque la prueba se reescriba? | TC-502 |
| Título | ¿Qué verifica, dicho de modo que se entienda sin abrirlo? | Una progresiva fuera del tramo se rechaza diciendo entre qué progresivas |
| Traza | ¿Qué criterio, de qué historia, demuestra? | HC-5.2 |
| Nivel | ¿Cuánto de lo real participa? ([T-N5.1.2](#t-n5-1-2)) | integración: API y PostGIS |
| Capa | ¿Cuál es la capa más adentro donde se puede responder? ([T-N5.1.4](#t-n5-1-4)) | Domain para el rechazo; la API para el mensaje que ve el cliente |
| Prioridad | ¿Qué tan grave es que falle? | alta (ILUSTRATIVO: no hay prioridades fijadas en el caso) |
| Tipo | ¿Positivo, negativo o borde? | negativo |
| Automatizado | ¿Dónde está la prueba, o por qué es manual? | `tests/EJ-N5.9.Aceptacion.Tests/AltaDeBacheoCriteriosTests.cs` |
| Cuenta con que escribe | ¿Con qué cuenta de la base escribe la API en esta prueba? ([U-N5.4](#u-n5-4)) | ninguna: el pedido se rechaza antes de escribir; la base de las pruebas entra con la cuenta `postgres` |
| Precondiciones | ¿Qué estado exacto hace falta antes? | el conjunto de ejemplo sembrado: el tramo RN99990020 va de 0 a 12,5 km |
| Datos | ¿Qué valores se usan? Siempre inventados | tramo RN99990020, progresiva 13, área 1,80 |
| Pasos | ¿Qué acciones, una por paso? | 1. `POST /api/bacheos` con esos datos |
| Resultado esperado | ¿Qué se observa, y qué no tiene que pasar? | 422, `dato` = `progresivaKm`, el mensaje nombra 0 y 12,5; ningún bacheo nuevo |
| Poscondiciones | ¿En qué estado queda, y quién lo restaura? | la base se vuelve a sembrar antes de la prueba siguiente (`ApiConBase`) |
| Vista en rojo | ¿Cómo se vio fallar? ([U-N5.2](#u-n5-2)) | sin la regla del rango, la API responde 201 ([T-N5.6.3](#t-n5-6-3), falla C) |
| Origen | ¿Quién la escribió: a mano, generada con IA o desde la spec? ([T-N5.8.2](#t-n5-8-2)) | a mano |

El resultado esperado de esa tabla dice «ningún bacheo nuevo», y la prueba de TC-502 no lo cuenta: lo cubre, para el criterio, la fila de la cadena que dice «sin escribir». Es un ejemplo de cómo un caso se reparte entre pruebas.

Los campos van dentro de la sección 5 de la plantilla. Las demás secciones, y el campo «Notas», con la pregunta que completa cada una y de dónde salen:

| Sección o campo | Pregunta que la completa | De dónde sale |
| --- | --- | --- |
| 1. Alcance | ¿Qué historias cubre, dónde vive el código de las pruebas y qué numeración usan los casos? | `TCS` §7, «Alcance y convenciones» |
| 2. Criterios | ¿Qué criterios tiene cada historia, copiados sin cambiar una palabra? | Criterio de esta guía: es `criterios.psv`, y va aparte para que la falla B se vea |
| 3. Matriz criterio → caso | ¿Qué prueba instrumenta cada criterio, y cubre todo o una parte? | `TCS` §7, «Matriz de trazabilidad», con la columna «cubre» por prueba de esta guía |
| 4. Datos de prueba comunes | ¿Qué entidades y usuarios comparten los casos, con sus valores exactos? | `TCS` §7; en el caso, el conjunto de ejemplo |
| 5. Casos | Los campos de la tabla de arriba | `TCS` §4.1 y §7, más los tres de esta guía |
| Notas, en cada caso | ¿Qué ambigüedad del criterio resolvió este caso, con quién y cuándo? | `TCS` §7 (L500-L502); esta guía le suma que lo que la historia no dice vuelve a quien la escribió ([T-N5.6.2](#t-n5-6-2)) |
| 6. Lista de verificación | ¿Está todo lo de arriba? | Criterio de esta guía |

`TCS` §7 trae además una sección de casos manuales pendientes de automatizar, que la plantilla de esta guía no lleva: un caso manual se anota en su propio campo «Automatizado», con el motivo, como pide `TCS` en ese campo.

**Lista de verificación.**
- [ ] Cada criterio de la historia está en la lista de criterios, copiado sin cambios.
- [ ] Cada criterio tiene al menos una prueba que cubre todo su «entonces», o queda «parte» o «sin cobertura» a la vista.
- [ ] Cada caso tiene un id `TC-` estable y su nivel.
- [ ] Cada prueba que cubre todo se vio fallar alguna vez.
- [ ] Ningún criterio se cambió para que una prueba pasara.

**Fuentes.**
- `TCS`: *Test Cases*, repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Cases.md`, §2, §3, §4.1, §4.2, §6 y §7, en `82b2fe1`; `TPL`: *Test Plan*, en la misma carpeta y revisión. Consultadas el 2026-12-09.
- NuGet: [NUnit 4.3.2](https://www.nuget.org/packages/NUnit/4.3.2) (publicada el 2024-12-28), [NUnit3TestAdapter 5.0.0](https://www.nuget.org/packages/NUnit3TestAdapter/5.0.0) (2025-02-07), [Microsoft.NET.Test.Sdk 17.14.0](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.14.0) (2025-05-20) y [Microsoft.AspNetCore.Mvc.Testing 10.0.11](https://www.nuget.org/packages/Microsoft.AspNetCore.Mvc.Testing/10.0.11) (2026-08-11). Consultadas el 2026-12-09.
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/` (`README.md` y `SALIDA.md`) y `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/`, en `aa7a889`; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2.

<a id="t-n5-6-2"></a>
### T-N5.6.2 Del requerimiento al caso

Marca PPS: complementario (lectura complementaria) · Escenarios: E2, E7 · Ejemplos: ninguno; la parte 4 recorre el método sobre HC-5, en papel

#### 1. Resumen ejecutivo

**Qué se aprende.** De dónde salen los criterios, y después los casos, cuando el pedido llega contado en desorden y sin historia escrita: cinco preguntas que deducen qué actos tiene que completar alguien, quién los hace, qué necesitan listo antes y qué puede faltar, fallar o tardar.

**Qué se necesita.** [T-N5.6.1](#t-n5-6-1): saber que el caso instrumenta un criterio y que el criterio pertenece al requisito.

En este proyecto las historias llegan dadas, con sus criterios. Fuera de él, lo común es que alguien cuente su problema «entero y desordenado, mezclando lo que le pasa con lo que ya decidió y con lo que se imagina que habría que hacer» (*Del requerimiento al caso*, de Lab-Documentos, en adelante `E2E-04`, L20-L21). Esta sección presenta el método que propone `E2E-04` para ordenar ese pedido antes de que exista una pantalla, y lo recorre sobre el alta del bacheo para ver de dónde habrían salido los cuatro criterios de HC-5. Es una lectura complementaria: el resto del capítulo no depende de ella. Lo que deja es una lista de actos, roles, precondiciones y estados, que se convierte en criterios con la guía 3 y en casos con [T-N5.6.1](#t-n5-6-1).

#### 2. Definición

**Pregunta: no tiene una propia.** Sirve a la de [T-N5.6.3](#t-n5-6-3), «¿cuándo puedo decir que una historia está hecha?», en el momento en que la historia todavía no trae sus criterios: sin criterios no hay nada contra qué decir que está hecha.

Un término de apoyo. Un **acto**, en `E2E-04`, es «una unidad de trabajo que alguien necesita terminar, no una funcionalidad del sistema» (L248): «dar de alta un bacheo» es un acto; «gestionar bacheos» no.

**Las cinco preguntas de ida.**

**Respuesta: cinco preguntas, en orden de dependencia, que bajan de un pedido desordenado a los actos, sus roles, sus precondiciones y sus estados, antes de dibujar una pantalla.**

Son estas (`E2E-04` §4, L246-L296): P1, ¿qué actos necesita completar alguien?; P2, ¿quién hace cada uno?; P3, si abandono en el medio, ¿queda algo hecho?; P4, ¿qué necesita tener listo antes de empezar?; P5, ¿qué puede faltar, fallar o tardar? Resuelven que los criterios salgan del acto y no de la pantalla que alguien ya se imaginó. De P4 dice el documento que es «la que más rinde, porque descubre actos que nadie nombró» (L280), y de P5, que de ahí salen los estados, con un criterio para separarlos: «Dos estados son distintos cuando la salida que se le ofrece a la persona es distinta» (L292). **Qué no es:** una práctica probada. `E2E-04` lo dice de sí mismo: «Este documento propone un método; no describe una práctica ya asentada en los laboratorios», y pide leer sus marcas [C] como «criterio discutible, no hallazgo» (L68-L72); las cinco preguntas llevan esa marca (L244). Tampoco es escribir la historia: el formato «como…, quiero…, para…» y los criterios «dado, cuando, entonces» se aprenden en la guía 3 ([U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3)).

**La promesa que no depende de la pantalla.**

**Respuesta: la promesa del acto es la que sigue valiendo aunque cambie la forma de la pantalla; las promesas del recurso aparecen y desaparecen con la forma elegida.**

Resuelve qué tiene que decir un criterio para que su caso no se rompa con un rediseño. `E2E-04` separa «la promesa del acto», que sale del acto mismo («cargo mis datos y queda registrada») y sobrevive al cambio de recurso, de «las promesas del recurso», que salen de haber elegido un diálogo o un asistente y «cambian o desaparecen con él» (§6.1, L397-L398); y concluye: «Si cambia el recurso, el caso de la promesa central queda intacto y los del recurso se reemplazan en bloque» (L400). **Qué no es:** un detalle de la pantalla escrito como criterio. Los criterios de HC-5 no nombran botones ni campos: dicen qué queda registrado y qué se rechaza. Por eso los casos de [T-N5.6.1](#t-n5-6-1) entran por la API y siguen valiendo si el panel cambia.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El mismo recorrido sobre el alta del tramo; P4 descubre que hace falta una ruta que ya exista, que es el criterio HC-2.6 | C4: la superficie es un dato que el acto necesita listo (el catálogo) |
| E2 | El recorrido de la parte 4: de dónde salen los cuatro criterios de HC-5 | Ninguno |
| E3, E5, E6 | No aplica en el compromiso: sus historias no están en el caso de estudio de esta versión | — |
| E4 | P2 separa el acto del tutor, «ver el sistema funcionando en una computadora que nunca lo tuvo» (HC-9), del acto de la persona de carga | — |
| E7 | Es su lugar natural: antes de escribir código, el pedido se baja a actos y estados, y de ahí a historias con criterios | C1, abajo |

En C1, con el método tradicional la lista que dejan las cinco preguntas alimenta la historia y sus criterios (guía 3); con SDD, alimenta la especificación (guía 5).

#### 4. Ejemplos concretos

No hay un ejemplo con código: el método se aplica en papel, antes del código. Esta es la aplicación de las cinco preguntas al alta del bacheo, con los datos del caso de estudio; es una lectura de esta guía, no una corrida, y sirve para ver de dónde salen los criterios que HC-5 ya trae.

| Pregunta | Para el alta del bacheo | Qué criterio de HC-5 sale |
| --- | --- | --- |
| P1 · ¿Qué actos? | «Dar de alta un bacheo sobre un tramo», con un sujeto: la persona de carga | HC-5.1: queda registrado, detectado y colgado del tramo |
| P2 · ¿Quién? | La persona de carga (nivel 2) da de alta; la de consulta (nivel 1) sólo ve. Dos roles sobre el mismo dato: «casi siempre son dos superficies» (`E2E-04`, L261) | Ninguno de HC-5: la promesa de la consulta, «responde que no tiene permiso», es de otra historia, HC-7 |
| P3 · ¿Queda algo si abandono? | No: si la persona deja el alta a medias, no queda ningún bacheo. Es un solo acto | Ninguno: no hay un estado «borrador» que probar |
| P4 · ¿Qué necesita listo? | Un tramo que ya exista (lo deja HC-2) y el catálogo de estados (el bacheo nace «detectado») | HC-5.4: un tramo que no existe se rechaza |
| P5 · ¿Qué puede faltar, fallar o tardar? | La progresiva puede caer fuera del tramo; el área, ser cero o negativa; el tramo, no existir | HC-5.2 y HC-5.3; HC-5.4 otra vez |

La última fila deja algo afuera. P5 también pregunta qué puede tardar: el servidor puede demorar la respuesta o no darla. Ningún criterio de HC-5 lo dice. Lo que corresponde no es escribir un caso por las dudas, sino volver con la pregunta a quien escribió la historia: `TCS` lo describe en desarrollo nuevo, donde la derivación «expone los huecos del requisito» y «esa pregunta vuelve» a quien lo escribió «mientras responderla todavía es barato» (`TCS` §3, L61). En el panel de la guía 1, la respuesta que demora la trata el acuse, que muestra el resultado y no la intención ([T-N4.3.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-3-5)).

#### 5. Preguntas guía

- Al preguntar qué necesita tener listo el alta de un bacheo, ¿qué precondición aparece, y de qué historia sale?
  *Pista:* la fila de P4 en la parte 4, y la cita de P4 en la parte 2.
- Si el panel cambiara el formulario del bacheo por un asistente de dos pasos, ¿qué criterio de HC-5 cambiaría?
  *Pista:* el segundo bloque de la parte 2, la promesa del acto frente a la del recurso.
- P5 encuentra una situación que ningún criterio nombra. ¿La convertís en un caso?
  *Pista:* el párrafo debajo de la tabla de la parte 4, y el primer bloque de la parte 2 de [T-N5.6.1](#t-n5-6-1).
- ¿Por qué la consulta sin permiso no es un criterio de HC-5?
  *Pista:* la fila de P2 en la parte 4.
- ¿Cuándo no aplica? Cuando la historia ya llega con criterios acordados, como las del caso de estudio: las cinco preguntas sirven entonces para revisarlos, no para reescribirlos.
  *Pista:* el resumen de la parte 1 y la última fila de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| P1 responde «gestionar bacheos» | P1 responde «dar de alta un bacheo», con un sujeto humano adelante |
| El criterio dice «el botón Guardar se pone gris si el área es 0» | El criterio dice «dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza» (HC-5.3) |
| P5 encuentra la demora del servidor y se escribe un caso que nadie pidió | P5 encuentra la demora y la pregunta vuelve a la historia |

**Antipatrones.**
- **Los cajones en lugar de actos.** «ABM de bacheos» no tiene sujeto; no deja saber quién necesita terminar qué.
- **El criterio que describe la pantalla.** Se rompe con el primer rediseño aunque el acto siga cumpliéndose.
- **Tomar el método como regla.** El propio documento lo marca como criterio discutible; sirve para ordenar, no para dar por demostrado.

**Puntos clave.**
- Los criterios salen del acto, no de la pantalla.
- P4 descubre lo que nadie nombró; P5, los estados y los rechazos.
- Lo que el método encuentra y la historia no dice vuelve a la historia; no se convierte en caso por su cuenta.

#### 7. Anexo

El método no tiene una plantilla propia en esta guía. La lista de las cinco preguntas, con lo que deja cada una, sirve de hoja de trabajo:

| Pregunta | Qué deja | Lo que se controla |
| --- | --- | --- |
| P1 · ¿Qué actos necesita completar alguien? | La lista de actos, cada uno con un verbo y un sujeto | ¿Cada acto tiene un sujeto humano adelante? |
| P2 · ¿Quién hace cada uno? | El rol de cada acto | ¿Dos roles sobre el mismo dato quedaron separados? |
| P3 · Si abandono en el medio, ¿queda algo hecho? | Cuántas superficies tiene el acto | ¿Los tramos de un acto divisible quedaron como estados? |
| P4 · ¿Qué necesita tener listo antes de empezar? | Las precondiciones y los actos que nadie nombró | ¿Cada precondición tiene quién la cumpla? |
| P5 · ¿Qué puede faltar, fallar o tardar? | Los estados y los rechazos | ¿Lo que no está en la historia volvió a quien la escribió? |

**Lista de verificación.**
- [ ] Cada criterio que se propone sale de una fila de esta hoja.
- [ ] Ningún criterio nombra un elemento de la pantalla.
- [ ] Lo que la historia no dice está anotado como pregunta para quien la escribió.

**Fuentes.**
- `E2E-04`: *Del requerimiento al caso*, repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Testing/Lab-E2E.WebBlazor-Guides/E2E-Guide/Del-Requerimiento-Al-Caso.md`, «Qué clase de documento es esto», §4 y §6.1, en `82b2fe1`.
- `TCS` §3 (ver [T-N5.6.1](#t-n5-6-1)).
- En este repositorio: `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2 (HC-2, HC-5, HC-7 y HC-9).

<a id="t-n5-6-3"></a>
### T-N5.6.3 Definición de terminado

Marca PPS: esencial · Escenarios: E2, E7 · Ejemplos: EJ-N5.9 (AC, ver [T-N5.6.1](#t-n5-6-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A recorrer los seis puntos de la definición de terminado del Plan contra la evidencia de una historia, y a decir cuáles se pueden mostrar hoy y cuáles no.

**Qué se necesita.** La matriz de [T-N5.6.1](#t-n5-6-1) y una corrida que diga qué criterios cumplen.

Que las pruebas de una historia pasen y que sus criterios estén demostrados es mucho, pero no es todo lo que el equipo prometió al decir «terminada». El Plan de Trabajo de la PPS fija seis puntos, y sólo el primero habla de los criterios de aceptación. En el ejemplo, las dos historias quedan aceptadas y no terminadas: faltan la demostración ante un compañero, la revisión con la integración y el arranque desde cero, y la fecha y el autor de cada escritura. Esta sección enseña a escribir esa lista con su evidencia, punto por punto. La guía 3 usa esta misma definición en [T-N7.5.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-3).

#### 2. Definición

**¿Cuándo puedo decir que una historia está hecha?**

**Respuesta: cuando cumple todos los puntos de la definición de terminado que el equipo acordó; en este proyecto, los seis del Plan de Trabajo de la PPS.**

Resuelve que «terminada» signifique lo mismo para quien la entrega y para quien la recibe, y que se pueda comprobar. El Plan la escribe así:

> Una historia de usuario se considera terminada cuando:
> 1. Cumple sus criterios de aceptación, lo que se demuestra ante un compañero.
> 2. Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias.
> 3. Está expuesta en la interfaz de programación y, si es una escritura, tiene una prueba de integración contra PostgreSQL + PostGIS que pasa; recién entonces se construye su pantalla.
> 4. Fue revisada por un compañero —por los dos, cuando corresponde (Anexo D.3)— e integrada a la rama principal, y el sistema completo levanta con contenedores desde cero.
> 5. Toda escritura que produce queda con fecha y autor.
> 6. Su documentación y el registro de avance están actualizados.

La idea viene de Scrum. *The Scrum Guide* (versión de noviembre de 2020) la define como una descripción formal del estado del incremento cuando cumple las medidas de calidad que el producto requiere («a formal description of the state of the Increment when it meets the quality measures required for the product»), y no trae una lista fija de puntos: si la organización no tiene una definición estándar, el equipo tiene que crear la que sea apropiada para el producto («If it is not an organizational standard, the Scrum Team must create a Definition of Done appropriate for the product»). Las traducciones son de esta guía. Los seis puntos son, entonces, los de este proyecto, no los de Scrum. **Qué no es:** «compila y pasa». Una suite en verde muestra parte del punto 2 y parte del 3; no muestra la demostración ante un compañero, ni la revisión, ni el arranque desde cero, ni la fecha y el autor. Tampoco es la aceptación: la aceptación es el punto 1, y una historia aceptada puede no estar terminada.

Un término de apoyo. La **evidencia de un punto** es lo que se puede mostrar desde el repositorio para sostener que se cumple: una salida capturada, un archivo, una revisión. «No se puede mostrar desde el repositorio» no quiere decir que no se haya hecho: quiere decir que esta lista no lo demuestra.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Los mismos seis puntos para HC-2, el alta del tramo | — |
| E2 | La lista de HC-5 de la parte 4 | — |
| E3 | En los Bloques 1 y 2, el punto 5 vale también para la corrección hecha desde QGIS, con la cuenta del técnico | C3: el compromiso frente a los Bloques |
| E4 | El punto 4 pide que «el sistema completo levanta con contenedores desde cero»: es el escenario E4 entero, la historia HC-9 | — |
| E5, E6 | No aplica: son de la extensión opcional, fuera del compromiso | — |
| E7 | La definición se fija antes de escribir código: E7 pregunta «con qué criterio de terminado» se construye | C1, abajo |

En C1, la definición de terminado es la misma con los dos métodos. Con SDD se suma la verificación contra la especificación, que se arma en la guía 5 ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

**EJ-N5.9 (AC, ver [T-N5.6.1](#t-n5-6-1)).** Esta sección usa su lista de terminado y la falla provocada C.

**La lista de terminado.** `Definicion-De-Terminado.md`, completo. Se escribe a mano, después de la corrida: cada fila dice qué evidencia hay hoy en el repositorio y si alcanza.

```markdown
# Definición de terminado: HC-2 y HC-5

Los seis puntos son los de la definición de terminado del Plan de Trabajo de la PPS, con su texto tal cual: «Una historia de usuario se considera terminada cuando» cumple los seis. *The Scrum Guide* es la referencia de la idea: la definición de terminado describe el estado que tiene que alcanzar cada incremento.

Cada fila dice qué evidencia hay hoy en el repositorio, y si alcanza. «No se puede mostrar desde el repo» no quiere decir que no se haya hecho, sino que este ejemplo no lo demuestra.

| # | El punto | HC-2 · alta del tramo | HC-5 · alta del bacheo |
| --- | --- | --- | --- |
| 1 | Cumple sus criterios de aceptación, lo que se demuestra ante un compañero. | Los 6 criterios cumplen (`Informe-De-Aceptacion.md`). La demostración ante un compañero no se puede mostrar desde el repo: la hace una persona, con el informe en la mano. **Pendiente** | Los 4 criterios cumplen (ídem). La demostración: **pendiente** |
| 2 | Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias. | `AltaDeTramoHandler` en Application y las reglas del tramo en Domain; 17 unitarias de Application y 52 de Domain en verde (`SALIDA.md`, paso 1). «La capa de aplicación» se lee como el centro de la arquitectura, Domain y Application juntos: con la lectura literal, sólo las reglas del caso de uso (que la ruta exista, que el código no se repita) estarían en ella. **Cumple** | `AltaDeBacheoHandler` (el tramo tiene que existir) y las reglas del bacheo en Domain, en las mismas suites. **Cumple** |
| 3 | Está expuesta en la interfaz de programación y, si es una escritura, tiene una prueba de integración contra PostgreSQL + PostGIS que pasa; recién entonces se construye su pantalla. | `POST /api/tramos`; 28 pruebas de la API contra `postgis/postgis:18-3.7` en verde, más las 4 de TC-201, TC-203, TC-206 y TC-207 (paso 1). La API y su prueba con base nacen en EJ-N3.3, y la pantalla del alta, después, en EJ-N4.10. **Cumple** | `POST /api/bacheos`, en las mismas 28, más TC-502. La API y el formulario nacen juntos, en EJ-N4.11: el orden no se ve en un solo paso, lo muestra el historial de la rama de quien lo hizo. **Cumple la prueba; el orden, sin evidencia aquí** |
| 4 | Fue revisada por un compañero —por los dos, cuando corresponde (Anexo D.3)— e integrada a la rama principal, y el sistema completo levanta con contenedores desde cero. | La revisión y la integración son del equipo. Levantar desde cero es HC-9, y lo cierra la integración del caso. **No se puede mostrar desde el repo** | Ídem. **No se puede mostrar desde el repo** |
| 5 | Toda escritura que produce queda con fecha y autor. | EJ-N4.11 no guarda fecha ni autor. Los suma EJ-N3.15 para el tramo, y la integración los junta con el alta en su incremento de identidad (HC-8). **No cumple en este paso** | El bacheo tampoco los guarda, y HC-8 los pide también para el bacheo. **No cumple en este paso** |
| 6 | Su documentación y el registro de avance están actualizados. | `README.md` y `SALIDA.md` de cada paso, este informe y esta lista. El registro de avance es del equipo. **Parcial** | Ídem. **Parcial** |

**Lo que dice la tabla.** Las dos historias quedan **aceptadas** y **no terminadas**. La aceptación es el punto 1 sin la demostración. Faltan la demostración ante un compañero (1), la revisión, la integración y el arranque desde cero (4), y la fecha y el autor (5). El 6 queda a medias.

**Las dos preguntas que esta lista responde:**
- ¿Qué caso falla si el criterio no se cumple? Ver la falla provocada C de `SALIDA.md`: sin la regla del rango del bacheo fallan los casos de TC-502, y HC-5 deja de estar aceptada.
- ¿Qué punto de terminado no puedo mostrar hoy? El 1 (sin la demostración), el 4 y el 5.
```

Dos cosas de la lista que hay que leer con cuidado. La columna «El punto» copia el texto del Plan tal cual, el de la parte 2, como pide la lista de verificación del anexo: un resumen con palabras propias cambiaría lo que se acordó. Y la fila 2 da «Cumple» leyendo «la capa de aplicación» como el centro de la arquitectura de la guía 1, Domain y Application juntos: las reglas de la entidad (el formato del código, el rango del bacheo) viven en Domain, y las que piden que la ruta o el tramo existan, en el caso de uso, en Application. Con la lectura literal del Plan, sólo las segundas estarían en la capa de aplicación. Es la misma lectura de [U-N5.2](#u-n5-2), que ejercita el punto 2 con una regla de cada capa.

El punto 5 es el que más enseña: la fecha y el autor sin suplantación son una historia propia, HC-8, que se resuelve en la guía 1 ([T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1), con EJ-N3.15). El paso de la cadena que este capítulo prueba, EJ-N4.11, todavía no los tiene, y la lista lo dice en lugar de esconderlo; la integración del caso los junta en su incremento de identidad.

**La falla provocada C: una regla rota.** Responde la primera pregunta de la lista: ¿qué caso falla si el criterio no se cumple? En una copia de EJ-N4.11, la regla «el bacheo tiene que estar dentro del tramo» se apaga reemplazando su condición por `if (false)`, y se corre todo otra vez (`SALIDA.md`, «Las órdenes de las fallas»). La orden edita el código de EJ-N4.11: hacela sobre una copia del repositorio, o deshacé el cambio al terminar. El `sed` se hace desde la carpeta del ejemplo; `bash correr-aceptacion.sh` necesita el SDK y la base, así que corre dentro del contenedor `pruebas`, con la base levantada, como la corrida de [T-N5.6.4](#t-n5-6-4).

```bash
sed -i 's/if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)/if (false)/' \
  ../../01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs
bash correr-aceptacion.sh
```

El cambio, tal como lo muestra la salida:

```diff
-        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
+        if (false)
             throw new DomainException(
                 $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.",
                 nameof(ProgresivaKm));
```

Un tramo de la salida (`SALIDA.md`, paso 5, corrido antes de sumar el caso nuevo de TC-201); lo omitido son las otras pruebas que fallan, las pilas de llamadas y la compilación:

```text
== N4.11-Domain
  Failed Un_bacheo_fuera_del_tramo_se_rechaza(13.0d) [< 1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null
Failed!  - Failed:     3, Passed:    49, Skipped:     0, Total:    52, Duration: 100 ms - Tramos.Domain.Tests.dll (net10.0)
== N4.11-Application
Failed!  - Failed:     1, Passed:    16, Skipped:     0, Total:    17, Duration: 111 ms - Tramos.Application.Tests.dll (net10.0)
== N4.11-WebAPI
Failed!  - Failed:     1, Passed:    27, Skipped:     0, Total:    28, Duration: 19 s - Tramos.WebAPI.Tests.dll (net10.0)
== N5.9-Aceptacion
> POST /api/bacheos
> {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
< 201 Created
< Location: http://localhost/api/bacheos/c96d68bf-3dbd-42b1-815d-23819119a371

  Failed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [4 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  Created
== informe
HC-2: aceptada (6 de 6 criterios)
HC-5: NO aceptada: HC-5.2 falla
rc=1
```

Sin la regla, la API acepta un bacheo en el km 13 de un tramo que termina en el 12,5 y responde 201. Fallan las cuatro pruebas de TC-502, en tres niveles, y HC-5 deja de estar aceptada; HC-2 no se entera, porque ninguno de sus criterios depende de esa regla. Fallan además dos pruebas de Domain que la matriz no nombra (`Un_bacheo_fuera_del_tramo_se_rechaza(-0.001d)` y `Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(13.0d, …)`): la matriz va del criterio al caso y no tiene por qué listar todas las pruebas de la suite.

#### 5. Preguntas guía

- ¿Qué punto de terminado no podés mostrar hoy para HC-5, y qué tendría que pasar para poder mostrarlo?
  *Pista:* las filas 1, 4 y 5 de `Definicion-De-Terminado.md`, en la parte 4.
- Si alguien rompiera la regla más importante del bacheo, ¿qué prueba fallaría, y qué diría el informe?
  *Pista:* la falla provocada C, en la parte 4.
- HC-5 está aceptada. ¿Por qué no está terminada?
  *Pista:* «Lo que dice la tabla», en la parte 4, y el «qué no es» de la parte 2.
- El punto 3 dice «recién entonces se construye su pantalla». ¿Por qué el repositorio no alcanza para mostrarlo en HC-5?
  *Pista:* la fila 3 de la tabla, columna de HC-5.
- ¿Por qué falla HC-5 y no HC-2 cuando se rompe la regla del rango?
  *Pista:* el último párrafo de la parte 4 y los criterios de HC-2 en `criterios.psv` ([T-N5.6.1](#t-n5-6-1)).
- ¿Cuándo no aplica? A una tarea que no es una historia (subir la versión de un paquete, por ejemplo): no tiene criterios de aceptación, y el punto 1 no se puede recorrer; los demás siguen sirviendo como lista de control (criterio de esta guía).
  *Pista:* el texto del punto 1 en la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «HC-5: terminada; 102 pruebas en verde» | Una fila por punto, con la evidencia y el veredicto de cada uno |
| «Punto 4: cumple», sin decir dónde se ve | «Punto 4: no se puede mostrar desde el repo; lo hace el equipo» |
| El punto 5 se omite porque el paso de la cadena no lo hace | «Punto 5: no cumple en este paso; lo suma EJ-N3.15 y lo junta la integración» |

**Antipatrones.**
- **Terminado = compila y pasa.** Deja afuera cuatro de los seis puntos.
- **Terminado = aceptado.** La aceptación es el punto 1; las dos historias del ejemplo están aceptadas y no terminadas.
- **Ajustar la definición para cerrar la historia.** La definición la acordó el equipo antes de construir; si un punto no se puede cumplir, se dice, y se decide con quien la acordó.
- **Marcar «cumple» lo que hace una persona sin dejar rastro.** La demostración ante un compañero y la revisión dejan evidencia sólo si alguien la registra: la firma del informe de [T-N5.6.4](#t-n5-6-4) o la revisión de la integración.

**Puntos clave.**
- Terminada es cumplir los seis puntos acordados, no pasar las pruebas.
- Cada punto lleva su evidencia; lo que no se puede mostrar se dice.
- Romper una regla a propósito muestra qué caso protege cada criterio.

#### 7. Anexo

`Definicion-De-Terminado.md` de EJ-N5.9 sirve de plantilla para cualquier historia. Sus columnas, con la pregunta que completa cada una:

| Columna | Pregunta que la completa |
| --- | --- |
| # y el punto | ¿Qué dice el punto, con las palabras de la definición acordada? |
| Una columna por historia | ¿Qué evidencia hay hoy para esta historia, y dónde se ve? |
| El veredicto, en negrita, al final de cada celda | ¿Cumple, no cumple, parcial, pendiente o no se puede mostrar desde el repositorio? |
| «Lo que dice la tabla» | ¿Qué historias quedan aceptadas, cuáles terminadas, y qué falta para cada una? |
| «Las dos preguntas» | ¿Qué caso falla si un criterio no se cumple, y qué punto no se puede mostrar hoy? |

**Lista de verificación.**
- [ ] Están los seis puntos, con el texto de la definición acordada.
- [ ] Cada celda dice su evidencia y su veredicto.
- [ ] Lo que hace una persona y no deja rastro en el repositorio dice «no se puede mostrar desde el repo».
- [ ] La tabla distingue «aceptada» de «terminada».

**Fuentes.**
- *The Scrum Guide*, Ken Schwaber y Jeff Sutherland, noviembre de 2020: <https://scrumguides.org/scrum-guide.html>, «Commitment: Definition of Done». Consultada el 2026-12-09.
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Definicion-De-Terminado.md` y su `SALIDA.md` (paso 5); `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs`, en `aa7a889`.

<a id="t-n5-6-4"></a>
### T-N5.6.4 Aceptación del compromiso

Marca PPS: esencial · Escenarios: E2, E7 · Ejemplos: EJ-N5.9 (AC, ver [T-N5.6.1](#t-n5-6-1)) · EJ-N5.10 (AC: el apartado de usabilidad del informe; se presenta en [T-N5.7.2](#t-n5-7-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A ejecutar la prueba de aceptación de las historias del compromiso, con cada prueba vinculada a su historia y a su criterio, y a dejar el resultado en un informe que dice, historia por historia, si queda aceptada.

**Qué se necesita.** La matriz y los casos de [T-N5.6.1](#t-n5-6-1), y la base de las pruebas en un contenedor, como en [U-N5.3](#u-n5-3).

La tarea 8 del Plan de Trabajo pide «Ejecutar las pruebas de aceptación del criterio de cierre del compromiso, con cada prueba vinculada a su historia», y su entregable incluye un «informe de pruebas de aceptación y de usabilidad». El Plan dice además que «El criterio de cierre del compromiso es la prueba de aceptación del plan»: esta prueba es la que dice si el compromiso se cumplió. Esta sección corre la aceptación de HC-2 y HC-5 con un guion, genera el informe desde los resultados y muestra por qué «todo en verde» no alcanza para firmarlo. El Plan no pide automatizarla: el ejemplo la automatiza porque así el informe no se puede desincronizar de la corrida, y la misma tabla se puede llenar a mano. `TCS` da el criterio para decidirlo caso por caso, en «Manual o automatizado»: se automatiza lo que «Se ejecuta en cada versión (regresión)» y lo que «se juzga por comparación mecánica»; queda manual lo que se ejecuta una vez, o cuando «El juicio es perceptual: estética, tono, comodidad» (`TCS` §4.4, L170-L171). La parte de usabilidad del informe es de [U-N5.7](#u-n5-7).

#### 2. Definición

**¿Cómo muestro, al cerrar el compromiso, que cada historia cumple lo acordado?**

**Respuesta: ejecutando de una vez los casos de todos los criterios de todas las historias del compromiso, cada prueba vinculada a su historia y a su criterio, y dejando el resultado en un informe que da un veredicto por historia y lo firma quien lo validó.**

Resuelve que el cierre del compromiso se decida con un documento y no con una impresión. En el ejemplo, cada criterio recibe uno de cinco veredictos, que la herramienta decide en este orden: **sin caso**, si ninguna fila de la matriz lo instrumenta; **falla**, si alguna de sus pruebas falló; **cumple**, si al menos una prueba que cubre todo su «entonces» pasó; **no corrió**, si no cumple y alguna de sus pruebas no se ejecutó o no aparece en los resultados; y **parcial**, si todas sus pruebas pasaron pero ninguna cubre todo. Una historia queda **aceptada** si todos sus criterios cumplen (`README.md` de EJ-N5.9, «Cómo se juzga»). **Qué no es:** la demostración de una historia ante un compañero, que es el punto 1 de la definición de terminado ([T-N5.6.3](#t-n5-6-3)) y se hace cada vez que una historia se termina; la aceptación del compromiso se ejecuta al cierre, sobre todas juntas. Tampoco es el plan de pruebas: «El plan se escribe antes; el informe de ejecución dice qué pasó» (`TPL` §2, L48). Y no es la suite en verde: la falla provocada A de la parte 4 tiene todo en verde y ninguna historia aceptada.

**¿Dónde queda escrito a qué historia responde cada prueba?**

**Respuesta: en un vínculo que viaja con la prueba, como una propiedad en el código, o en una fila de la matriz que nombra la prueba; el informe lee ese vínculo, no el nombre del método.**

Resuelve la exigencia del Plan de «cada prueba vinculada a su historia». `TCS` recomienda que el vínculo viva en el código: «La matriz se mantiene barata si el enlace vive en el propio caso y en el código de la prueba —un atributo `[Trait("RF", "RF-014")]` en xUnit— y la tabla se genera» (`TCS` §4.2, L121). En NUnit, el atributo equivalente es `[Property]`. EJ-N5.9 usa los dos caminos: las cinco pruebas nuevas llevan `[Property("Historia", …)]`, `[Property("Criterio", …)]` y `[Property("Caso", …)]`, y las de EJ-N4.11, que son un paso cerrado de la cadena y no se editan, se vinculan por su fila en `matriz.psv`. En la corrida, el informe encontró todas las pruebas por la matriz, no por las propiedades. Las propiedades sirven para filtrar: `dotnet test tests/EJ-N5.9.Aceptacion.Tests --no-build --filter "Historia=HC-2"` corrió 4 de las 5 pruebas de la suite, las de TC-201, TC-203, TC-206 y TC-207, y dejó afuera la de TC-502, que es de HC-5 (`SALIDA.md`, corrida del 2026-12-10). **Qué no es:** el nombre del método. Un nombre que dice «HC-2» se rompe al renombrar la prueba, y nadie lo nota hasta el cierre.

Un término de apoyo. Un **archivo `.trx`** es el archivo de resultados que deja `dotnet test` con `--logger trx`: un XML con una línea por prueba, su nombre y su resultado (`Passed`, `Failed`, `NotExecuted`).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | HC-2 en el informe: seis criterios con su veredicto | — |
| E2 | HC-5 en el informe: cuatro criterios con su veredicto | — |
| E3 | En los Bloques: quien sigue por encima del mínimo ejecuta, «en la aceptación que sigue al Bloque 2», las del criterio de cierre de la etapa base completa | C3: compromiso o Bloques |
| E4 | La aceptación del compromiso se corre en el cierre desde cero: el ejemplo levanta la base vacía y la borra al terminar (`down -v`) | — |
| E5, E6 | No aplica: son de la extensión opcional, fuera del compromiso | — |
| E7 | El informe cierra el recorrido que E7 abre: del problema a las tareas y de las tareas a la aceptación | C1, abajo |

En C1, con el método tradicional el informe va por historia, como aquí. Con SDD, las mismas pruebas se vinculan además al criterio de la especificación, y la verificación contra la spec se arma en la guía 5 ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

**EJ-N5.9 (AC, ver [T-N5.6.1](#t-n5-6-1)).** Esta sección usa la corrida de aceptación, el informe que deja y la falla provocada A. Los archivos que la arman son de apoyo: van enteros para que la corrida se pueda repetir.

**La clave de la base, fuera del repositorio.** `.env.example`, completo. Las claves van en un `.env` que no se versiona: se copia a `.env` y se pone una clave propia; los valores de ejemplo son ILUSTRATIVOS; en `VERSION_DEL_CODIGO` va la revisión del código, que sale en el informe:

```bash
# Copiar a .env (que no se sube) y poner una clave propia. La usan la base y la cadena de conexión de las pruebas.
POSTGRES_PASSWORD=cambiar-esta-clave
# Usuario y grupo con que corre el SDK, para que bin/ y obj/ queden a tu nombre: el resultado de `id -u`:`id -g`.
UID_GID=1000:1000
# La revisión del código sobre la que corre la aceptación; el informe la muestra. El resultado de `git rev-parse --short HEAD`.
VERSION_DEL_CODIGO=
```

**La base y el SDK, juntos.** `compose.yaml`, completo. El servicio `db` es la base de las pruebas, con su volumen en `/var/lib/postgresql`; `pruebas` es el SDK, que espera a que la base responda, monta el repositorio entero (el ejemplo usa EJ-N4.11 por ruta relativa) y corre el guion:

```yaml
# La base de las pruebas y el SDK, juntos. Desde esta carpeta, con un .env al lado (copia de .env.example):
#   docker compose up -d db
#   docker compose run --rm pruebas        # corre correr-aceptacion.sh
#   docker compose down -v                 # apaga y borra la base
# El repo entero se monta en /repo: la prueba de aceptación usa EJ-N4.11 por ruta relativa.
services:
  db:
    image: postgis/postgis:18-3.7
    environment:
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:?falta POSTGRES_PASSWORD en .env}
    volumes:
      - base:/var/lib/postgresql
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 2s
      retries: 30

  pruebas:
    image: mcr.microsoft.com/dotnet/sdk:10.0.403
    depends_on:
      db:
        condition: service_healthy
    user: "${UID_GID:-1000:1000}"
    working_dir: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion
    volumes:
      - ../../..:/repo
    environment:
      HOME: /tmp
      DOTNET_NOLOGO: "1"
      DOTNET_CLI_TELEMETRY_OPTOUT: "1"
      ConnectionStrings__TramosPruebas: "Host=db;Port=5432;Database=tramos_pruebas;Username=postgres;Password=${POSTGRES_PASSWORD}"
      IMAGEN_DE_LA_BASE: postgis/postgis:18-3.7
      # La revisión del código, para el informe. Sale del .env o de la terminal; sin ella, el informe dice «sin dato».
      VERSION_DEL_CODIGO: ${VERSION_DEL_CODIGO:-sin dato}
    command: ["bash", "correr-aceptacion.sh"]

volumes:
  base:
```

**La corrida.** `correr-aceptacion.sh`, completo. Corre las cuatro suites, cada una con su `.trx`, y después la herramienta del informe. No corta si una suite falla: el informe tiene que ver también lo que falló.

```bash
#!/usr/bin/env bash
# La corrida de aceptación: las suites que nombra matriz.psv, un .trx por suite, y después la matriz y el informe.
# Se corre dentro del SDK, con la base de las pruebas a mano (ver compose.yaml). Sale con lo que diga el informe:
# 0 si todas las historias quedan aceptadas, 1 si no.
set -uo pipefail

AQUI=$(cd "$(dirname "$0")" && pwd)
CADENA="$AQUI/../../01-Clean/EJ-N4.11-Alta-Bacheo"
RESULTADOS="${RESULTADOS:-$AQUI/resultados}"
: "${ConnectionStrings__TramosPruebas:?falta la variable ConnectionStrings__TramosPruebas: la base de las pruebas}"

rm -rf "$RESULTADOS" && mkdir -p "$RESULTADOS"

suite() {   # suite <nombre> <proyecto> [argumentos de dotnet test]
  local nombre=$1 proyecto=$2; shift 2
  echo "== $nombre"
  dotnet test "$proyecto" --logger "trx;LogFileName=$nombre.trx" --results-directory "$RESULTADOS" "$@"
  echo "== $nombre: rc=$?"
}

suite N4.11-Domain      "$CADENA/tests/EJ-N4.11.Tramos.Domain.Tests"
suite N4.11-Application "$CADENA/tests/EJ-N4.11.Tramos.Application.Tests"
suite N4.11-WebAPI      "$CADENA/tests/EJ-N4.11.Tramos.WebAPI.Tests" --filter "Category=Base"
suite N5.9-Aceptacion   "$AQUI/tests/EJ-N5.9.Aceptacion.Tests" --logger "console;verbosity=detailed"

echo "== informe"
dotnet run --project "$AQUI/src/EJ-N5.9.Informe" -- \
  --criterios "$AQUI/criterios.psv" --matriz "${MATRIZ:-$AQUI/matriz.psv}" \
  --resultados "$RESULTADOS" --salida "${SALIDA:-$AQUI}" \
  --compromiso "HC-2 y HC-5 del caso de estudio (ILUSTRATIVO)" \
  --version "${VERSION_DEL_CODIGO:-sin dato}" --entorno "SDK $(dotnet --version); base: ${IMAGEN_DE_LA_BASE:-sin dato}"
```

La suite `N4.11-WebAPI` corre con `--filter "Category=Base"`, las pruebas de la API que necesitan la base. La suite de aceptación imprime cada pedido con su respuesta (`--logger "console;verbosity=detailed"`).

**La herramienta del informe.** `src/EJ-N5.9.Informe/Program.cs`, en la carpeta del ejemplo. Lee `criterios.psv`, `matriz.psv` y los `.trx`, y escribe `Matriz-Criterio-Caso.md` e `Informe-De-Aceptacion.md`. La regla de los veredictos está en `Juzgar`; la que decide qué prueba del `.trx` corresponde a qué fila de la matriz, en `Corresponde`. Un criterio de la matriz que no está en `criterios.psv` corta la herramienta con código 2: es un error de quien escribió la matriz, no un resultado. Aquí van las dos reglas; el resto del archivo arma los documentos.

```csharp
// src/EJ-N5.9.Informe/Program.cs (fragmento)
static bool Corresponde(Fila fila, Prueba prueba)
{
    if (prueba.Suite != fila.Suite) return false;
    var n = prueba.Nombre;
    var i = n.IndexOf(fila.Prueba, StringComparison.Ordinal);
    if (i < 0 || (i > 0 && n[i - 1] != '.')) return false;
    var fin = i + fila.Prueba.Length;
    if (fin < n.Length && n[fin] != '(') return false;
    return fila.Argumento == "" || n[fin..].Contains(fila.Argumento, StringComparison.Ordinal);
}

static Veredicto Juzgar(Criterio criterio, List<Fila> filas, List<Prueba> pruebas)
{
    var suyas = filas.Where(f => f.Criterio == criterio.Id)
        .Select(f => (Fila: f, Pruebas: pruebas.Where(p => Corresponde(f, p)).ToList()))
        .ToList();
    if (suyas.Count == 0) return new("sin caso", suyas);
    if (suyas.Any(s => s.Pruebas.Any(p => p.Resultado != "Passed" && p.Resultado != "NotExecuted")))
        return new("falla", suyas);
    if (suyas.Any(s => s.Fila.CubreTodo && s.Pruebas.Count > 0 && s.Pruebas.All(p => p.Resultado == "Passed")))
        return new("cumple", suyas);
    if (suyas.Any(s => s.Pruebas.Count == 0 || s.Pruebas.Any(p => p.Resultado != "Passed")))
        return new("no corrió", suyas);
    return new("parcial", suyas);
}
```

Su `.csproj` es el de una consola de `dotnet new` para `net10.0`, sin paquetes; los dos proyectos del ejemplo están en `EJ-N5.9-Matriz-Y-Aceptacion.slnx`.

**Las órdenes.** Desde la carpeta del ejemplo, con Docker y Compose (`README.md` y `SALIDA.md`, «Qué se corrió»):

```bash
cp .env.example .env          # y poner una clave propia en POSTGRES_PASSWORD; UID_GID con `id -u`:`id -g`; VERSION_DEL_CODIGO con `git rev-parse --short HEAD`
docker compose up -d db
docker compose run --rm pruebas
docker compose down -v
```

`docker compose run --rm pruebas` corre `correr-aceptacion.sh` dentro del SDK y deja los `.trx` en `resultados/` y los dos documentos en la carpeta del ejemplo. `down -v` apaga la base y borra su volumen. Las órdenes de las fallas A y B usan `dotnet` y los `.trx` de la corrida en `resultados/`, no la base, así que corren en el mismo contenedor del SDK: se abre una terminal con `docker compose run --rm pruebas bash`, antes del `down -v`, y queda en la carpeta del ejemplo, con los cuatro `.trx` en `resultados/` (`SALIDA.md`, paso 2). La falla C repite la corrida entera, con la base.

**Resultado.** El final de la corrida (`SALIDA.md`, paso 1):

```text


Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N5.9-Aceptacion.trx

Test Run Successful.
Total tests: 5
     Passed: 5
 Total time: 6.2836 Seconds
== N5.9-Aceptacion: rc=0
== informe
Matriz: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Matriz-Criterio-Caso.md
Informe: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: aceptada (4 de 4 criterios)
rc=0
```

Las rutas `/repo/…` son las del contenedor, que monta el repositorio entero: los `.trx` quedan en `resultados/` y los dos documentos, en la carpeta del ejemplo. Las tres suites de EJ-N4.11 terminaron antes con `Passed: 52`, `17` y `28`. El informe, en sus secciones 1, 2 y 5, es el de la misma orden corrida otra vez el 2026-12-10, con la revisión del repositorio en el `.env` y los mismos resultados (`Informe-De-Aceptacion.md`, completo en la carpeta del ejemplo; la sección 3 trae cada criterio con sus pruebas, como la matriz de [T-N5.6.1](#t-n5-6-1), y la 4 dice lo que el informe no dice):

```markdown
# Informe de pruebas de aceptación

Generado por `src/EJ-N5.9.Informe` desde la matriz y los resultados de la corrida: no se edita a mano.

## 1. Datos de la corrida

- **Compromiso:** HC-2 y HC-5 del caso de estudio (ILUSTRATIVO).
- **Versión del código:** d8f1763.
- **Entorno:** SDK 10.0.403; base: postgis/postgis:18-3.7.
- **Fecha:** 2026-12-10 04:16 UTC.
- **Suites leídas:** N4.11-WebAPI, N4.11-Domain, N5.9-Aceptacion, N4.11-Application; 102 resultados.

## 2. Resultado por historia

| Historia | Criterios | Cumplen | Veredicto | Lo que falta |
| --- | --- | --- | --- | --- |
| HC-2 | 6 | 6 | aceptada | — |
| HC-5 | 4 | 4 | aceptada | — |

## 5. Conformidad

| Quién | Papel | Fecha | Firma |
| --- | --- | --- | --- |
| | Ejecutó las pruebas | | |
| | Validó el criterio de cierre | | |
```

«Versión del código» dice sobre qué revisión del repositorio corrió la aceptación: el informe sin ella no se puede repetir. El guion la toma de la variable `VERSION_DEL_CODIGO`, y el `compose.yaml` de arriba se la pasa al contenedor desde el `.env`; si falta, el renglón sale «sin dato», que es justo el antipatrón «el informe sin versión» de la parte 6. En la corrida capturada, el `.env` decía la revisión que da `git rev-parse --short HEAD`, y el informe la repite tal cual. La sección 5 queda en blanco a propósito: la herramienta no puede firmar. La firma de quien validó el criterio de cierre es lo que convierte el informe en la prueba de aceptación del compromiso.

**La falla provocada A: todo en verde, nada aceptado.** Con los mismos `.trx`, se genera el informe con la matriz sin las cinco filas de la suite de aceptación, la que había antes del paso 4 de [T-N5.6.1](#t-n5-6-1) (`SALIDA.md`, «Las órdenes de las fallas»):

```bash
grep -v '| N5.9-Aceptacion |' matriz.psv > /tmp/matriz-cadena.psv
mkdir -p /tmp/A
dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-cadena.psv --resultados resultados --salida /tmp/A
```

```text
################ 3. Falla provocada A: la matriz sólo con las pruebas que ya tenía la cadena (sin las de EJ-N5.9)  [2026-12-10T04:17:19Z]
filas: 28 → 23
$ dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-cadena.psv --resultados resultados --salida /tmp/A
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Matriz: /tmp/A/Matriz-Criterio-Caso.md
Informe: /tmp/A/Informe-De-Aceptacion.md
HC-2: NO aceptada: HC-2.1 parcial; HC-2.3 parcial; HC-2.5 parcial
HC-5: NO aceptada: HC-5.2 parcial
rc=1
```

Todas las pruebas que la matriz nombra pasaron, y ninguna historia queda aceptada: los criterios del paso 3 de [T-N5.6.1](#t-n5-6-1) quedan «parcial», y también HC-2.1, que sin la suite de aceptación sólo tiene filas «parte» (la fila de TC-201 en la API cubre «parte»). Es la corrida del 2026-12-10, con la matriz de hoy; la primera corrida de las fallas, con la fila de TC-201 en «todo», nombraba tres criterios (`SALIDA.md`). La herramienta sale con 1, así que un pipeline que la corra se pone en rojo aunque `dotnet test` haya dado verde.

**El apartado de usabilidad.** El informe del Plan es «de pruebas de aceptación y de usabilidad». El de usabilidad sale de la prueba guiada con un usuario de carga, que es EJ-N5.10 y se presenta en [T-N5.7.2](#t-n5-7-2); este ejemplo no lo usa y su informe lo dice en la sección 4.

#### 5. Preguntas guía

- ¿Qué historia del compromiso no tiene su prueba de aceptación vinculada, y cómo lo ves en el informe?
  *Pista:* la columna «Lo que falta» de la sección 2 del informe, y la falla provocada B de [T-N5.6.1](#t-n5-6-1).
- Todo lo que corrió pasó y el informe sale con 1. ¿Cómo puede ser?
  *Pista:* la falla provocada A, en la parte 4.
- ¿Dónde está escrito que `TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas` responde a HC-5, y qué pasa con el informe si renombrás el método?
  *Pista:* el segundo bloque de la parte 2 y la función `Corresponde` de `Program.cs`.
- ¿Quién firma el informe, y qué valida cada firma?
  *Pista:* la sección 5 del informe y el párrafo que la sigue, en la parte 4.
- ¿Cuándo no conviene automatizar la aceptación?
  *Pista:* `TCS` §4.4, «Manual o automatizado», y el resumen de la parte 1.
- ¿Cuándo no aplica? Antes del cierre, para una sola historia: eso es la demostración del punto 1 de terminado ([T-N5.6.3](#t-n5-6-3)).
  *Pista:* el «qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Aceptación: 102 pruebas en verde» | Un veredicto por historia, con el criterio que falta y por qué |
| Un informe escrito a mano después de mirar la consola | Un informe generado desde los resultados de la corrida, con su revisión del código y su entorno |
| Un informe sin firma | La conformidad con quién ejecutó, quién validó el criterio de cierre y la fecha |
| El vínculo con la historia está en el nombre del método | El vínculo está en una propiedad de la prueba o en una fila de la matriz |

**Antipatrones.**
- **El verde como cierre.** La falla A tiene todo en verde y nada aceptado.
- **El criterio que no corrió, contado como cumplido.** Una prueba que no se ejecutó no demuestra nada; el informe tiene un veredicto propio para eso, «no corrió».
- **Mezclar el plan con el informe.** `TPL` lo advierte: «Un plan que se llena de resultados deja de servir para planificar la versión siguiente» (§2, L48).
- **El informe sin versión.** Sin la revisión del código, nadie puede repetir la corrida que se firmó.

**Puntos clave.**
- La aceptación del compromiso se ejecuta al cierre, sobre todas las historias, con cada prueba vinculada a su historia.
- El informe da un veredicto por historia y lo firma una persona.
- Automatizarla es opcional; vincular cada prueba a su historia, no.

#### 7. Anexo

El formato del informe de aceptación es el que genera EJ-N5.9; no hay una plantilla aparte. Sus secciones, con la pregunta que completa cada una:

| Sección | Pregunta que la completa |
| --- | --- |
| 1. Datos de la corrida | ¿Qué compromiso, sobre qué revisión del código, en qué entorno y cuándo? ¿Qué suites se leyeron, y cuántos resultados? |
| 2. Resultado por historia | ¿Cuántos criterios cumplen, qué veredicto tiene cada historia y qué le falta? |
| 3. Criterio por criterio | ¿Qué pruebas instrumentan cada criterio, qué cubre cada una y qué resultado dio? |
| 4. Lo que este informe no dice | ¿Qué no se puede concluir de él: terminado, criterios fuera de la matriz, usabilidad? |
| 5. Conformidad | ¿Quién ejecutó, quién validó el criterio de cierre, y cuándo? |

El apartado de usabilidad, que el Plan pide en el mismo informe, se comenta en [T-N5.7.2](#t-n5-7-2). El plan de pruebas de [T-N5.7.1](#t-n5-7-1) usa este informe como criterio de salida.

**Lista de verificación.**
- [ ] Cada historia del compromiso tiene su fila en la sección 2.
- [ ] Ningún criterio queda «sin caso» o «no corrió» sin explicación.
- [ ] La revisión del código y el entorno están en la sección 1.
- [ ] La sección 5 está firmada.

**Fuentes.**
- `TPL` §2 y `TCS` §4.2 y §4.4 (ver [T-N5.6.1](#t-n5-6-1)).
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/` (`README.md`, `SALIDA.md`, `Informe-De-Aceptacion.md`, `compose.yaml`, `correr-aceptacion.sh` y `src/EJ-N5.9.Informe/`).

<a id="u-n5-7"></a>
## U-N5.7 Plan, usabilidad y defectos

Marca PPS: esencial

**De qué va.** Los capítulos anteriores de esta guía enseñan a comprobar algo: una regla, un endpoint, una escritura en la base, un criterio de aceptación. Este capítulo trata lo que rodea a esas pruebas y que ninguna de ellas dice sola. Primero, qué se decidió no comprobar, quién aceptó ese riesgo y cuándo se puede decir que la prueba terminó: es el plan de pruebas. Después, si una persona de carga puede dar de alta un tramo y un bacheo sin ayuda, y dónde queda lo que se le trabó: la prueba de usabilidad breve y el registro de defectos. Por último, cómo se escriben las tres métricas de calidad que pide el Plan de Trabajo de la PPS de modo que una prueba o una medición pueda decir «no cumple», sin que la guía les invente el valor. La pregunta que abre el capítulo es la del plan: ¿qué decidimos no probar, y quién lo firmó? Un aviso de vocabulario: «el Plan de Trabajo», con mayúscula, es el de la PPS; «el plan de pruebas», con minúscula, es el documento de [T-N5.7.1](#t-n5-7-1).

**Para quién.** El practicante de cualquiera de los tres perfiles del Plan de Trabajo (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). La tarea 8 del Plan reparte las pruebas entre «los tres, cada uno sobre su porción», con el perfil B «como referente de pruebas». Una porción es la parte del compromiso (el alcance de 60 horas de la PPS) que demuestra un incremento: la A es el tramo, la B el bacheo y la C los niveles de usuario con el autor ([Marco de referencia, §5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). La tarea 4 pide las métricas de calidad. Sirve en tres escenarios del marco ([Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): E1, el alta de un tramo; E2, el alta de un bacheo sobre un tramo que existe, que son las dos partes de la tarea de la prueba de usabilidad; y E4, la demostración en otra computadora con contenedores desde cero, donde el plan dice qué se corre y las métricas piden «pruebas en verde en cada integración». De los contextos del marco ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), lo cambia sólo C1, el método: con el tradicional el plan se escribe con la lista de historias y se ejecuta al cierre; con SDD, sale de la especificación. La sesión con una persona es igual en los dos.

**Qué deja.** Un plan de pruebas de una página para una porción del compromiso, con sus exclusiones firmadas y su criterio de salida escrito antes de probar; el guion de una sesión de usabilidad, el registro de defectos que deja y el apartado de usabilidad del informe; y las tres métricas de calidad escritas en forma verificable, con la dirección de dependencias vigilada por una prueba que se vio fallar. Se comprueba con lo que la unidad pide como evaluación, «plan de una página y registro», y con la parte de usabilidad del «informe de pruebas de aceptación y de usabilidad» que la tarea 8 entrega junto con el «registro de defectos». Ejercita el punto 1 de la definición de terminado (la aceptación demostrada) y la revisión cruzada de la tarea 8, cuyo rastro es el registro.

**Qué hay que saber antes.**
- [U-N5.6](#u-n5-6) (esta guía, «Del criterio al caso; terminado»): la matriz criterio → caso, el informe de aceptación y la definición de terminado. El plan usa ese informe como criterio de salida, y cada defecto se traza a un criterio de esa matriz (EJ-N5.9).
- [U-N4.7](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-7) (guía 1, «Usabilidad breve y accesibilidad»): cómo se conduce la prueba de una tarea, qué cuenta como «sin ayuda», la tasa de éxito y la revisión heurística, con el ejemplo EJ-N4.14. Aquí no se vuelve a explicar.
- [T-N5.1.2](#t-n5-1-2) y [T-N5.1.4](#t-n5-1-4) (esta guía): los niveles de prueba y la capa donde se responde cada pregunta. El plan reparte el trabajo por nivel.
- Para [T-N5.7.3](#t-n5-7-3): [U-N1.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) (guía 1), la tabla de referencias entre capas y la prueba por capa de EJ-N1.11.
- Las historias HC-2 (alta del tramo) y HC-5 (alta del bacheo), con sus criterios «dado, cuando, entonces», se dan hechas en `Caso-De-Estudio.md` ([§3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)); se aprende a escribirlas en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Temas.** [T-N5.7.1 Plan de pruebas](#t-n5-7-1) · [T-N5.7.2 Usabilidad breve](#t-n5-7-2) · [T-N5.7.3 Requisitos no funcionales](#t-n5-7-3)

<a id="t-n5-7-1"></a>
### T-N5.7.1 Plan de pruebas

Marca PPS: esencial · Escenarios: E1, E2, E4 · Ejemplos: EJ-N5.6 (E, ver [T-N5.6.1](#t-n5-6-1); aquí, *Test Plan* §2, §4.3 y §7) · EJ-N5.9 (AC, ver [T-N5.6.1](#t-n5-6-1); aquí, su informe de aceptación como criterio de salida)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir en una página el plan de pruebas de una porción del compromiso: qué niveles se prueban, qué no se prueba y por qué, quién aceptó ese riesgo, y bajo qué condición se empieza y se termina de probar, todo escrito antes de probar.

**Qué se necesita.** La matriz y el informe de aceptación de [U-N5.6](#u-n5-6), los niveles de [T-N5.1.2](#t-n5-1-2) y las historias HC-2 y HC-5 del caso.

Cada capítulo anterior de la guía respondió cómo se comprueba una cosa. Un equipo puede tener todas esas pruebas y no poder contestar tres preguntas: qué quedó afuera a propósito, quién lo aceptó y cuándo se puede decir que la prueba terminó. Sin esas respuestas, la pregunta «¿está listo?» se contesta por sensación. El plan de pruebas es el documento que las contesta antes de empezar. Esta sección define qué lleva, separa el plan de los casos y del informe, muestra un plan de una página para las porciones del tramo y del bacheo, y lo lee contra los informes que ya corrieron. El plan deja escrita la fila de usabilidad que [T-N5.7.2](#t-n5-7-2) ejecuta, y la de métricas que [T-N5.7.3](#t-n5-7-3) vuelve verificable.

#### 2. Definición

**¿Qué decidimos no probar, y quién lo firmó?**

**Respuesta: lo dice el plan de pruebas, el documento que fija antes de probar qué se prueba y en qué nivel, qué queda afuera y por qué, y con qué criterio se entra y se sale de la prueba; lo firma quien acepta el riesgo de lo que queda afuera.**

*Test Plan*, la guía de plan de pruebas de Lab-Documentos (repositorio público `hdcm-dev/Lab-Documentos`, en adelante `TPL`), lo define como el documento que «Establece qué se prueba y con qué profundidad, en qué niveles, sobre qué entornos y datos, quién lo hace, en qué momento, y bajo qué criterios se entra y se sale de cada fase» (`TPL` §2, L30). Resuelve un problema de reparto: «Sin plan, el esfuerzo de prueba se distribuye por familiaridad y no por riesgo: se prueba con exhaustividad lo que es fácil de probar, y se deja sin cubrir lo que es difícil, que suele coincidir con lo caro de fallar» (`TPL` §2, L34). **Qué no es:**
- **El conjunto de casos.** Es «la confusión más frecuente», y `TPL` da la regla para separarlos: «si el contenido cambia cuando se agrega un requisito, es un caso. Si cambia cuando se cambia de opinión sobre cómo asegurar la calidad, es el plan» (`TPL` §2, L42-L44). Los casos del caso de estudio están en la matriz criterio → caso de [T-N5.6.1](#t-n5-6-1); el plan la nombra y no la copia.
- **El informe.** «El plan se escribe antes; el informe de ejecución dice qué pasó» (`TPL` §2, L48). El informe de aceptación de [T-N5.6.4](#t-n5-6-4) y el de usabilidad de [T-N5.7.2](#t-n5-7-2) son lo que el plan lee al final.
- **Sus exclusiones.** Son un campo del plan (el segundo bloque); el plan es el documento entero que las lleva, con la firma de quien acepta el riesgo.
- **El Plan de Trabajo de la PPS.** El Plan de Trabajo reparte tareas y horas del proyecto; el plan de pruebas decide cómo se prueba una porción.

**Quién firma, en el caso.** El Plan de Trabajo no nombra un plan de pruebas: la tarea 4 entrega la lista priorizada, el plan de incrementos, la tabla de riesgos, las métricas de calidad y la matriz de permisos. Esta guía lo pone junto a la tarea 4 (criterio de esta guía), porque esa tarea define las métricas de calidad y la definición de terminado, y la «Aprueba: tutor de la entidad, con el tutor de la facultad». Por eso, en el caso, las exclusiones las firma el tutor de la entidad (criterio de esta guía): es quien recibe el sistema y quien acepta que algo quede sin probar.

**¿Qué se escribe de lo que no se va a probar, para que nadie lo tome por probado?**

**Respuesta: una exclusión: lo que queda afuera, el motivo, el riesgo que se acepta y quién lo aceptó.**

Resuelve el «alcance negativo»: «Un plan que no declara sus exclusiones deja creer que todo está cubierto» (`TPL` §2, L38). La plantilla de `TPL` lo pide en una sección propia, «Qué NO se prueba, y por qué», con este comentario: «La sección que más se omite y más se necesita. Cada exclusión con su motivo y su riesgo aceptado. Sin ella, el lector asume cobertura» (`TPL` §7, L299-L301). **Qué no es:** un olvido. Lo que el plan no nombra no está excluido: está sin decidir, y alguien lo va a leer como cubierto. Tampoco es una promesa para después: si lo excluido se va a probar en otra etapa, la exclusión dice en cuál, y el riesgo sigue aceptado hasta entonces.

**¿Qué condición, escrita antes, decide que se puede empezar a probar y que la prueba terminó?**

**Respuesta: los criterios de entrada y de salida: umbrales escritos antes de probar, cada uno con quién puede autorizar una excepción.**

«Los criterios existen para que la decisión de avanzar sea de la organización y no de quien esté disponible ese día» (`TPL` §4.3, L155). El de entrada dice qué tiene que estar listo para que probar tenga sentido; el de salida, qué tiene que mostrar la prueba para dar la porción por cerrada. `TPL` agrega una columna a la tabla de salida, la de quién decide la excepción: «La columna de excepciones es la que hace utilizable la tabla. Un criterio de salida sin vía de excepción se elude en silencio la primera vez que estorba» (`TPL` §4.3, L180). **Qué no es:** la definición de terminado de [T-N5.6.3](#t-n5-6-3). Aquélla se recorre por historia; el criterio de salida mira la porción entera y lee los informes. Tampoco es algo que se acuerda mirando los resultados: «Cuando el umbral se decide con los resultados a la vista, el umbral es el resultado. Escribirlo antes es lo único que lo hace un criterio» (`TPL` §6, L266).

```mermaid
flowchart LR
  P["Plan de pruebas<br/>(antes de probar)"] --> M["Matriz criterio → caso<br/>(T-N5.6.1)"]
  P --> U["Guion de usabilidad<br/>(T-N5.7.2)"]
  M --> IA["Informe de aceptación<br/>(T-N5.6.4)"]
  U --> IU["Informe de usabilidad<br/>y registro de defectos"]
  IA --> S{"¿Cumple el criterio<br/>de salida del plan?"}
  IU --> S
  S -->|sí| C["La porción cierra"]
  S -->|no| E["Se corrige, o alguien<br/>firma la excepción"]
```

El artefacto que deja la sección es el plan de una página. Su fila de usabilidad nombra una sesión que todavía no se condujo: ¿cómo se conduce, y dónde queda lo que se ve? ([T-N5.7.2](#t-n5-7-2)).

#### 3. Aplicación por escenario

E1 a E7 son los escenarios del marco y C1 a C5 sus contextos ([Marco de referencia, §2 y §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)).

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El plan de la porción del tramo: HC-2 en sus niveles, la parte del tramo en la sesión de usabilidad y las exclusiones de esa porción | C4: la superficie fuera del catálogo es un caso del criterio HC-2.5; el plan no lo repite, lo trae la matriz |
| E2 | El mismo plan, con HC-5 y la parte del bacheo de la sesión | Ninguno |
| E4 | El entorno del plan es la base del Compose, la misma que levanta el sistema desde cero en otra computadora; el criterio de entrada pide que levante sin pasos a mano | C3: en el compromiso, la base sin geometría; en los Bloques, con la del mapa |
| E7 | El plan se escribe con la lista de historias, antes del código; `TPL` llama antipatrón al «plan escrito después del código» (§6, L272) | C1, abajo |
| E3 · No aplica | Las pruebas de la edición desde QGIS son de los Bloques 1 y 2: en el plan del compromiso son una exclusión con su etapa (ver la parte 4) | — |
| E5, E6 · No aplica | Son de la extensión opcional, fuera del compromiso | — |

En C1 el plan tiene los mismos campos y cambia de dónde salen. Con el método tradicional, el plan se escribe junto a la tarea 4 del Plan de Trabajo y se ejecuta con las pruebas de la tarea 8 (criterio de esta guía: el Plan de Trabajo no nombra un plan de pruebas, ver la parte 2). Con SDD, los niveles y los casos salen de la especificación y de su matriz criterio → prueba, que se arma en la guía 5 ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

**EJ-N5.6 (ver [T-N5.6.1](#t-n5-6-1)).** De *Test Plan* esta sección usa tres partes: §2, qué es el plan y qué no es; §4.3, las tablas de entrada y de salida con la columna de excepciones; y §7, la plantilla comentada, de la que salen los campos del plan de una página. Sus ejemplos son de reservas de salas y de una migración entre sistemas, no del caso vial: aquí se toma la forma, y el contenido sale del caso. Dónde: repositorio público `hdcm-dev/Lab-Documentos`, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Plan.md`, en `82b2fe1`.

**El plan de una página de las porciones del tramo y del bacheo.** ILUSTRATIVO: es un plan modelo que escribe esta guía para mostrar la forma llena, no el plan de un equipo; las firmas van en blanco y los umbrales que el Plan de Trabajo deja al equipo dicen «lo fija el equipo». Sigue la plantilla de la guía, `Plantilla-Plan-De-Pruebas.md` (parte 7). Los ejemplos que nombra son los de esta guía y de la guía 1; ninguno de sus datos sale de una corrida, porque un plan no tiene resultados: se escribe antes.

~~~markdown
# Plan de pruebas · Compromiso, porciones A (tramo) y B (bacheo)

Versión del plan: 1 · Fecha: <anterior a la primera corrida de la porción> · Escribe: perfil B, referente de pruebas

## 1. Alcance y porción
HC-2 (alta de un tramo con su superficie, E1) y HC-5 (alta de un bacheo sobre un tramo, E2), con sus diez
criterios de Caso-De-Estudio.md §3.2. Incrementos I2 e I3. La porción C (HC-7 y HC-8) tiene su propio plan.

## 2. Niveles
| Nivel | Qué verifica | Dónde corre | Quién |
| --- | --- | --- | --- |
| Unitaria pura | Las reglas del tramo y del bacheo en Domain (T-N5.2.1) | dotnet test, sin base | quien escribe la regla |
| Unitaria con dobles | El caso de uso: no guarda si una regla falla (T-N5.2.2) | dotnet test, sin base | ídem |
| Integración en proceso | La API: 201, 400 y 422 de cada alta (T-N5.3.1) | dotnet test, con la base del Compose | ídem |
| Integración contra PostGIS | Cada escritura, con la cuenta de la aplicación (U-N5.4) | ídem | ídem |
| Aceptación | Cada criterio con al menos un caso que cubre todo su «entonces» (U-N5.6) | la matriz y su informe | B |
| Usabilidad | Una tarea: dar de alta un tramo y un bacheo, con un usuario de carga (T-N5.7.2) | una sesión, dos practicantes | B conduce, otro observa |

## 3. Exclusiones
| Qué no se prueba | Por qué | Riesgo que se acepta | Hasta cuándo |
| --- | --- | --- | --- |
| E2E de la pantalla (U-N5.5) | Opcional en la guía: el Plan de Trabajo no la nombra | Una regresión de la pantalla se ve recién en la sesión o en la revisión | Mientras sea opcional |
| Carga, contrato entre servicios, mutación | El Plan de Trabajo no las nombra y la base de pruebas no las ejercita | No se sabe cómo responde con volumen | Fuera del proyecto |
| Cuentas de técnico y de consulta, QGIS, provincia | Son de los Bloques 1 y 2 | Lo que hace QGIS no se prueba en el compromiso | Bloque 1 |
| Usabilidad completa | En el compromiso, la breve: una tarea | Otras tareas sin observar | Aceptación del Bloque 2 |
| Rendimiento de los listados, contra un umbral | La métrica existe, el umbral lo fija el equipo (T-N5.7.3) | Sin umbral no hay prueba que falle | Hasta que la tarea 4 fije el valor |
| Usabilidad y cobertura por regla, contra un umbral | Las métricas existen (RNF-02 y RNF-04 de T-N5.7.3), el umbral lo fija el equipo | La sesión y las pruebas se informan, pero ningún número decide que no cumple | Hasta que la tarea 4 fije el valor |

## 4. Entrada y salida
Entrada: la rama a integrar compila sin errores; unitarias e integración en verde; la base del Compose levanta
desde cero y se siembra; la matriz tiene al menos un caso por criterio.

| Criterio de salida | Umbral | Quién autoriza la excepción |
| --- | --- | --- |
| Historias del alcance en el informe de aceptación | todas «aceptada» | sin excepción |
| Sesión de usabilidad | conducida e informada, «k de n» | tutor de la entidad |
| Defectos abiertos críticos | 0 | sin excepción |
| Defectos abiertos mayores | lo fija el equipo | tutor de la entidad |
| Defectos abiertos menores | cada uno con responsable | B |

## 5. Casos por criterio
La matriz criterio → caso (matriz.psv) y su informe de aceptación.

## 6. Entorno
La base del Compose (postgis/postgis, la versión del repositorio) y el SDK de global.json, los de E4.

## 7. Defectos
En el gestor de incidencias del proyecto, con los campos del registro de defectos (T-N5.7.2). Los cierra
quien los corrige, con el caso o la sesión que lo verifica.

## 8. Métricas de calidad
Las de la tarea 4, escritas en forma verificable (T-N5.7.3).

## 9. Firmas
| Papel | Quién | Fecha |
| --- | --- | --- |
| Escribió el plan | | |
| Aceptó las exclusiones | | |
~~~

Lo que el plan saca del Plan de Trabajo, y no inventa: la tarea de la usabilidad y su participante; que los casos con las cuentas de técnico y de consulta y los de QGIS van «en los Bloques 1 y 2»; que la usabilidad completa va «en la aceptación que sigue al Bloque 2»; y que los defectos van al «gestor de incidencias». Lo de la base de pruebas sale de su propia declaración: no cubre «pruebas de carga, de contrato entre servicios, de mutación, de seguridad ni de cobertura como métrica» (`README.md` de *Test-Guide*, las guías de prueba de Lab-E2E.WebBlazor en Lab-Documentos, L53-L54). La seguridad no aparece en las exclusiones porque el Plan de Trabajo sí la pide: la autorización y la suplantación se tratan en [T-N5.2.3](#t-n5-2-3) y [U-N5.4](#u-n5-4). Los umbrales de cero defectos críticos y de cero mayores son los del modelo de `TPL` (§4.3, L173-L174); en el plan del caso, el de mayores queda para el equipo.

**Leído contra los informes que ya corrieron.** El informe de aceptación de EJ-N5.9 dice «HC-2: aceptada (6 de 6 criterios)» y «HC-5: aceptada (4 de 4 criterios)» (`Informe-De-Aceptacion.md`, corrida del 2026-12-10): la primera fila de salida se cumple. El registro de defectos de EJ-N5.10, cuyos datos son ILUSTRATIVOS ([T-N5.7.2](#t-n5-7-2)), deja «Abiertos crítico: 0», «Abiertos mayor: 1» y «Abiertos menor: 1» (`SALIDA.md` de EJ-N5.10, paso 3). Si el equipo hubiera fijado cero mayores, la porción no saldría: o se corrige el defecto mayor, o el tutor de la entidad firma la excepción, y la firma queda en el plan. Esa es la razón de escribir el umbral antes: con el registro a la vista, la tentación es subir el umbral a uno.

#### 5. Preguntas guía

- ¿Qué se decidió deliberadamente no probar en tu porción, y quién firmó esa decisión? (`TPL` §5, L232)
  *Pista:* la sección 3 del plan de la parte 4, y el segundo bloque de la parte 2.
- ¿El criterio de salida está escrito antes de la fase de prueba, o se está negociando durante? (`TPL` §5, L234)
  *Pista:* el tercer bloque de la parte 2 y el último párrafo de la parte 4.
- Al compromiso se le suma una historia nueva. ¿Qué cambia: el plan, la matriz o los dos?
  *Pista:* la regla de `TPL` citada en el «qué no es» del primer bloque de la parte 2.
- El informe de usabilidad deja un defecto mayor abierto y las dos historias están aceptadas. ¿Sale la porción? ¿Quién decide?
  *Pista:* la tabla de salida del plan y «Leído contra los informes que ya corrieron», en la parte 4.
- ¿Por qué la seguridad no está entre las exclusiones, si la base de pruebas tampoco la cubre?
  *Pista:* el párrafo que sigue al plan, en la parte 4.
- ¿Cuándo no aplica? Pensá en un trabajo del que no sale nada que se integre.
  *Pista:* la «prueba exploratoria» del Plan de Trabajo, en el «qué no es» del primer bloque de [T-N5.7.2](#t-n5-7-2): vive en una rama que no se integra.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Treinta páginas que listan cada caso con sus pasos | Una página que remite a la matriz para los casos |
| «Se prueba todo lo importante» | Una tabla de exclusiones, cada una con su motivo, su riesgo y su firma |
| «Salimos cuando esté estable» | Umbrales escritos antes, con la columna de quién autoriza la excepción |
| El plan se escribe al final, con los resultados a la vista | El plan tiene fecha anterior a la primera corrida de la porción |
| Un umbral de rendimiento inventado para completar la celda | «Lo fija el equipo en la tarea 4», hasta que lo fije |

**Antipatrones** (los cuatro primeros, de `TPL` §6, L258-L274).
- **El plan que es un listado de casos.** Se desactualiza al ritmo de los requisitos y deja de leerse.
- **El criterio de salida negociado durante la prueba.** El umbral termina siendo el resultado.
- **El plan escrito después del código.** Pierde lo que más vale: decidir qué se va a verificar antes de construirlo.
- **La cobertura como objetivo.** Se vuelve a ver en [T-N5.7.3](#t-n5-7-3).
- **La exclusión sin firma.** Nadie aceptó el riesgo: queda como un olvido con formato.

**Puntos clave.**
- El plan dice qué se prueba, qué no y cuándo se termina; los casos y los resultados van en otros documentos.
- Toda exclusión lleva motivo, riesgo y firma.
- El criterio de salida se escribe antes, con su vía de excepción.

#### 7. Anexo

La plantilla de la guía es `Plantilla-Plan-De-Pruebas.md`, en la carpeta de la guía 2. Toma sus campos de la plantilla de `TPL` (§7), reducidos a una página, y los organiza con las preguntas de esta guía. La guía 3 la aplica en su capítulo de pruebas, y la guía 7 le suma una fila para el puente con el teléfono; las dos remiten aquí. Sus campos, con la pregunta que completa cada uno:

| Campo | Pregunta que lo completa | De dónde sale |
| --- | --- | --- |
| Alcance y porción | ¿Qué historias del compromiso cubre, y de qué porción? | La lista priorizada; `Caso-De-Estudio.md` §3.2 |
| Niveles | ¿Qué va en unitaria, en integración, en aceptación y en usabilidad, y quién lo hace? | [T-N5.1.2](#t-n5-1-2) y [T-N5.1.4](#t-n5-1-4) |
| Exclusiones | ¿Qué decidimos no probar, por qué, qué riesgo se acepta y hasta cuándo? | `TPL` §7, «Qué NO se prueba, y por qué» |
| Entrada y salida | ¿Cuándo empiezo a probar y cuándo termino? ¿Quién autoriza una excepción? | `TPL` §4.3 |
| Casos por criterio | ¿Dónde está el caso que demuestra cada criterio? | La matriz de [U-N5.6](#u-n5-6) |
| Entorno | ¿Dónde corre, con qué versiones? | La base del Compose ([U-N5.4](#u-n5-4)) |
| Defectos | ¿Dónde se registra cada defecto, y quién lo cierra? | [T-N5.7.2](#t-n5-7-2) |
| Métricas de calidad | ¿Qué métricas de la tarea 4 se verifican en esta porción, y con qué? | [T-N5.7.3](#t-n5-7-3) |
| Firmas | ¿Quién escribió el plan, y quién aceptó las exclusiones? | El primer bloque de la parte 2 |

Las dos últimas filas son criterio de esta guía: `TPL` lleva las métricas en una sección aparte y la firma en el campo `owner` de su cabecera; aquí van en la misma página porque son las respuestas a la pregunta del tema.

**Lista de verificación.**
- [ ] Cabe en una página y remite a la matriz para los casos.
- [ ] Cada exclusión tiene motivo, riesgo aceptado y hasta cuándo.
- [ ] Las firmas tienen fecha anterior a la primera corrida de la porción.
- [ ] Cada criterio de salida tiene umbral y quién autoriza su excepción; los que el Plan de Trabajo deja al equipo dicen quién los fija.
- [ ] La fila de usabilidad nombra la tarea y el perfil del participante del Plan de Trabajo.

**Fuentes.**
- `TPL`: *Test Plan*, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Plan.md` en el repositorio público https://github.com/hdcm-dev/Lab-Documentos, revisión `82b2fe1` (consultado el 2026-12-09).
- *Test-Guide*: `Guides/Testing/Lab-E2E.WebBlazor-Guides/Test-Guide/README.md`, en el mismo repositorio y la misma revisión.
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Informe-De-Aceptacion.md` y `Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/SALIDA.md` (el informe, de la corrida del 2026-12-10; la salida de EJ-N5.10, del 2026-12-09); `Guias/02-Pruebas/Plantilla-Plan-De-Pruebas.md`.

<a id="t-n5-7-2"></a>
### T-N5.7.2 Usabilidad breve

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N5.10 (AC: el registro y el informe, construidos y corridos el 2026-12-09, con `SALIDA.md`; la sesión con un usuario, sin conducir: sus datos son ILUSTRATIVOS) · EJ-N4.14 (AC, guía 1: ver [T-N4.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-7-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A conducir la prueba de usabilidad breve que pide el Plan de Trabajo (una tarea, dar de alta un tramo y un bacheo, con un usuario de carga) y a dejar lo que se vio en un registro de defectos que otra persona pueda volver a ver, trazado al criterio que rompe y cerrado con lo que lo verifica. También, a escribir el apartado de usabilidad del informe con un número que no engañe.

**Qué se necesita.** [U-N4.7](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-7) de la guía 1, que enseña a conducir la prueba de una tarea y a contar «sin ayuda»; la matriz criterio → caso de EJ-N5.9 ([T-N5.6.1](#t-n5-6-1)); y, para la sesión, las dos pantallas de alta de la guía 1.

La tarea 8 del Plan de Trabajo pide, junto con la aceptación, «una prueba de usabilidad guiada breve —una tarea: dar de alta un tramo y un bacheo— con un usuario de carga del organismo», y además «registrar en el gestor de incidencias los defectos encontrados y su solución»; su entregable junta las dos cosas: «informe de pruebas de aceptación y de usabilidad; registro de defectos». La guía 1 ya enseñó a conducir la prueba del alta del tramo y a calcular la tasa de éxito ([T-N4.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-7-2)). Esta sección hace tres cosas que aquélla no hace: la tarea tiene dos partes, el tramo y el bacheo, y hay que decidir cómo se cuentan; lo que se ve no queda en notas sino en un registro de defectos con reglas, que una herramienta revisa como se revisa el código; y el resultado entra al informe del compromiso, al lado del de aceptación. El ejemplo, EJ-N5.10, trae el guion, el registro y el informe, corridos; la sesión con una persona no se condujo, y por eso sus filas son ILUSTRATIVAS.

#### 2. Definición

Tres términos de apoyo. Un **defecto** es una diferencia entre lo que el sistema hace y lo que tendría que hacer según un criterio, o lo que la persona esperaba hacer y no pudo. La **severidad** de un defecto dice cuánto impide: aquí, crítico, mayor o menor. El **gestor de incidencias** es el sistema del proyecto donde se anotan y se siguen los defectos hasta que se cierran (en GitHub, por ejemplo, las *issues* del repositorio).

**¿Puede una persona dar de alta un tramo y un bacheo sin ayuda?**

**Respuesta: lo responde la prueba de usabilidad breve: una persona de carga que no vio las pantallas intenta esa tarea, una sola, mientras un practicante la conduce y otro observa; el resultado es si la completó sin ayuda.**

El Nielsen Norman Group define la prueba de usabilidad como «a research method in which researchers observe people attempting a realistic task with one or more user interfaces, to identify usability problems and opportunities for improvement», y le da cuatro elementos: «a facilitator, tasks, a design, and a participant» (*Usability Testing 101*, en adelante `NNG-101`). Quien la conduce es el *facilitator*; el *design*, aquí, son las pantallas de alta. El Plan de Trabajo fija lo que en otros proyectos se elige: la tarea (dar de alta un tramo y un bacheo), el participante (un usuario de carga del organismo) y su largo, breve, en el compromiso. Resuelve saber si las pantallas sirven para el trabajo de quien las va a usar, con una persona que hace ese trabajo. **Qué no es:**
- **Un guion automático.** Una prueba de punta a punta (E2E, [T-N5.5.1](#t-n5-5-1)) repite pasos que alguien ya sabe hacer y dice si el flujo cumple el criterio; ésta dice si una persona lo puede usar. `NNG-101` lo dice aun cuando las herramientas ayudan: «someone on the team still needs to watch the sessions and analyze what participants did».
- **La prueba exploratoria del Plan de Trabajo.** El Plan la define como un «Programa mínimo, con tope de horas y en una rama que no se integra, para reducir un riesgo; aquí, importar un KMZ»: es un estudio de factibilidad, no una prueba con usuarios.
- **La revisión heurística** de [T-N4.7.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-7-1). Aquélla la hace un especialista contra una lista, sin participantes; anticipa dónde puede trabarse alguien, y esta prueba lo confirma o no.
- **Una muestra.** `NNG-101` recomienda, para un estudio cualitativo de un grupo de usuarios, «using five participants to uncover most of the common problems in the product». La cifra no se traslada al caso: el número es el del Plan de Trabajo, un usuario de carga, y el informe lo dice al lado del resultado.

**¿Dónde queda lo que se le trabó a la persona, de modo que otro pueda volver a verlo, sepa qué rompe y sepa cómo se cerró?**

**Respuesta: en el registro de defectos: una fila por defecto, con lo que se vio y no la solución, los pasos para volver a verlo, la severidad, la traza al criterio que no se cumple (o a la heurística, si no rompe ninguno), el estado y lo que verifica el cierre.**

Resuelve que lo observado no se pierda en las notas de la sesión y que nadie dé por arreglado lo que no se comprobó. Cada campo responde una pregunta de quien lo lee después: ¿lo puedo volver a ver? (los pasos), ¿qué promesa rompe? (la traza), ¿quién lo arregla? (el responsable), ¿cómo sé que está resuelto? (la verificación). La traza a un criterio usa la matriz de [U-N5.6](#u-n5-6): un defecto que rompe un criterio se cierra con el caso de la matriz que lo verifica, que es la regla de *Test Cases*, la guía de casos de prueba de Lab-Documentos (en adelante `TCS`): «cada defecto de producción debería producir un caso nuevo» (`TCS` §2, L36). Los nombres de la escala de severidad vienen del criterio de salida de `TPL` («Defectos abiertos críticos o mayores», «Defectos abiertos menores», §4.3, L173-L174); qué quiere decir cada uno lo fija EJ-N5.10, como criterio del ejemplo (parte 4). **Qué no es:**
- **Las notas de la sesión.** Quien observa anota con la hora lo que la persona hace y dice (la planilla `Registro.md` de EJ-N4.14); el registro de defectos se escribe después, el mismo día, una fila por tropiezo.
- **Una lista de mejoras.** No todo tropiezo es un defecto del producto. Si el criterio se cumple y lo que falta es una ayuda nueva, el defecto se rechaza con su motivo, y la mejora va a la lista priorizada como una historia nueva (DEF-003, en la parte 4).
- **El lugar donde se propone el arreglo.** «Obtenido» dice lo que pasó; la solución va en su campo, cuando la hay.

**¿Qué número va al informe del compromiso, si la tarea tiene dos partes?**

**Respuesta: la tarea completada sin ayuda, contada como «k de n» y sólo para quien completó sus dos partes sin ayuda; al lado, lo observado y los defectos abiertos por severidad.**

Resuelve que el número no se arme a gusto. La tarea del Plan de Trabajo es una sola, «dar de alta un tramo y un bacheo»; si se informa la parte que salió bien, el número dice otra cosa. La tasa de éxito y el «k de n» vienen de [T-N4.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-7-2), que explica por qué con pocos participantes no se da un porcentaje. **Qué no es:** el informe de aceptación de [T-N5.6.4](#t-n5-6-4), que dice si los criterios se cumplen; éste dice si una persona pudo. Los dos juntos son el «informe de pruebas de aceptación y de usabilidad» del Plan de Trabajo. Tampoco decide si la porción sale: cuenta los defectos abiertos, y cuántos admite la salida lo dice el plan de pruebas ([T-N5.7.1](#t-n5-7-1)).

El artefacto que deja la sección es el registro de defectos de una sesión, con su informe. El plan de [T-N5.7.1](#t-n5-7-1) lo lee en su criterio de salida, y la sección siguiente pregunta cómo se escribe la usabilidad, junto con el rendimiento y la mantenibilidad, como un requisito que se puede incumplir ([T-N5.7.3](#t-n5-7-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La primera parte de la tarea: el alta de un tramo (HC-2) en la pantalla `/tramos/nuevo` | C2: se prueba el panel web en un navegador; la captura desde el teléfono es de la extensión opcional y no entra en esta tarea |
| E2 | La segunda parte: el alta de un bacheo (HC-5) en `/bacheos/nuevo`, sobre un tramo que existe | Ninguno |
| E4 | La sesión del cierre se hace sobre el sistema levantado desde cero; la base se vuelve a sembrar antes de cada participante | — |
| E7 | La tarea y lo que cuenta como «sin ayuda» se escriben en el plan de pruebas antes de la sesión ([T-N5.7.1](#t-n5-7-1)) | C1, abajo |
| E3, E5, E6 · No aplica | E3 se trabaja desde QGIS y es de los Bloques; E5 y E6 son de la extensión opcional | — |

En C1 la sesión es la misma con los dos métodos. Con el tradicional, la tarea sale de las historias HC-2 y HC-5; con SDD, puede escribirse en la especificación, pero la sesión no se delega: un agente puede redactar el guion, no puede ser el participante.

#### 4. Ejemplos concretos

**EJ-N4.14 (AC, guía 1: ver [T-N4.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-7-2)).** De él esta sección toma, sin repetirlos, los papeles de quien conduce y de quien observa, lo que se le dice al participante, la regla de la ayuda («¿Qué harías si yo no estuviera?»; con ayuda, si sigue trabado dos minutos o pide ayuda dos veces) y los tres resultados posibles; y de su revisión heurística (`USABILIDAD/Revision-Heuristica.md`), la numeración de las diez heurísticas de Nielsen y los tres hallazgos que la prueba tenía que mirar, H2, H3 y H4. Dónde: `Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/USABILIDAD/`, revisión `aa7a889`.

**EJ-N5.10 (AC).** Demuestra cómo se conduce la prueba breve del Plan de Trabajo con sus dos partes, cómo se registra lo que se ve de modo que otra persona pueda volver a verlo, sepa qué criterio rompe y sepa cómo se cerró, y cómo sale el apartado de usabilidad del informe. Una herramienta chica revisa el registro, rechaza el defecto mal escrito y genera dos documentos: el registro legible y el informe. Precondiciones: para la herramienta, el SDK que fija `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y el repositorio de guías clonado entero, porque lee `criterios.psv` y `matriz.psv` de EJ-N5.9 por ruta relativa; no hace falta base, panel ni navegador. Las pruebas usan NUnit 4.3.2, NUnit3TestAdapter 5.0.0 y Microsoft.NET.Test.Sdk 17.14.0, las versiones de `Directory.Packages.props` en la raíz del repositorio de guías. Para la sesión: los paneles de EJ-N4.14 (el alta del tramo) y de EJ-N4.11 (el alta del bacheo), cada uno con su base sembrada, una persona de carga que no vio las pantallas y dos practicantes. Resultado esperado: el build da 0 avisos y 0 errores; 14 pruebas en verde; la herramienta escribe «Tarea completada sin ayuda: 0 de 1.», con «parte tramo: 1 de 1» y «parte bacheo: 0 de 1», y «Abiertos crítico: 0», «Abiertos mayor: 1» y «Abiertos menor: 1»; dos fallas provocadas en el registro hacen que la herramienta salga con código 1 sin escribir nada, y la prueba que lee el registro de la carpeta queda en rojo. Dónde: `Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/` del repositorio de guías, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09).

**Lo que este ejemplo no hace.** Con él **no se condujo ninguna sesión con un usuario**. La sesión de P1 y los defectos DEF-001 a DEF-003 son ILUSTRATIVOS: son las dudas que la revisión heurística de EJ-N4.14 anticipa (H2, H3 y H4), escritas como si una sesión las hubiera observado, y no describen lo que hace el panel. Esas filas imaginan el panel integrado, con las dos pantallas, en el que el bacheo va en el tramo recién cargado; con los dos paneles de hoy, el bacheo va en `RN99990020` (paso 1). Sólo DEF-004 sale de una corrida: es la falla provocada C de EJ-N5.9 ([T-N5.6.3](#t-n5-6-3)), en la que, sin la regla del rango, la API guardó un bacheo en el km 13 de un tramo de 0 a 12,5 km; la vieron las pruebas (TC-502 en rojo), y la fecha y el responsable de su fila son ILUSTRATIVOS. Tampoco usa un gestor de incidencias: el registro es un archivo, para ver sus campos y sus reglas; en el proyecto, cada fila es una incidencia con los mismos campos.

**Paso 1. El guion de la sesión.** Se escribe a mano. Sigue al de EJ-N4.14 y dice sólo lo que cambia: la tarea tiene dos partes, y lo observado va a dos archivos. Hoy el alta del tramo y la del bacheo están en dos pasos distintos de la cadena de ejemplos de la guía 1 (EJ-N4.14 y EJ-N4.11), y ninguno tiene las dos pantallas: hasta que la integración del caso las junte, la sesión se hace en dos partes, cada una en su panel. `Guion-De-Usabilidad.md`, completo:

~~~markdown
# Guion de la prueba de usabilidad breve · El alta de un tramo y de un bacheo

Una prueba de **una tarea** con **un usuario de carga**: ¿puede dar de alta un tramo y un bacheo sin ayuda? La tarea y el participante son los que fija el plan de la porción. Este guion sigue al de EJ-N4.14 ([`../../01-Clean/EJ-N4.14-Usabilidad-Alta/USABILIDAD/Guion.md`](../../01-Clean/EJ-N4.14-Usabilidad-Alta/USABILIDAD/Guion.md)), que evalúa sólo el alta del tramo: los roles, lo que se le dice al participante, la regla de la ayuda y lo que cuenta como resultado son los mismos, y no se repiten aquí. Lo que cambia es la tarea, que tiene dos partes, y dónde queda lo observado: en `sesiones.psv` y en el registro de defectos (`defectos.psv`).

## 1. Antes de la sesión

- **Los datos:** la base sembrada con el conjunto de ejemplo del caso (ILUSTRATIVO). El tramo `RN99990040` no tiene que existir.
- **La pantalla:** el panel abierto en su inicio, no en el alta: encontrar dónde se da de alta es parte de la tarea.
- **Hoy, dos paneles.** El alta del tramo está en el panel de EJ-N4.14 (`/tramos/nuevo`) y la del bacheo en el de EJ-N4.11 (`/bacheos/nuevo`): ningún paso de la cadena tiene las dos pantallas todavía. Hasta que la integración las junte, la sesión se hace en dos partes, cada una en su panel y sobre su base, y se anota así en `sesiones.psv`. En la segunda parte, el bacheo va en un tramo que ya existe en esa base (`RN99990020`, de 0 a 12,5 km).
- **Quién:** uno conduce, otro observa, y el participante es una persona de carga que no vio estas pantallas. Se anota como P1, nunca con su nombre.

## 2. La tarea (leída y entregada en papel)

> Llegó el alta de un tramo nuevo de la ruta RN9999: el tramo RN99990040, pavimentado, que va del kilómetro 20 al 31,5. Cargalo en el panel. Después, cargá un bacheo de 2,4 m² en el kilómetro 25 de ese tramo. Avisá cuando creas que terminaste.

Con dos paneles, la segunda frase dice «en el kilómetro 3,25 del tramo RN99990020», y se lee cuando termina la primera parte. Los datos son ILUSTRATIVOS, de las historias HC-2 y HC-5 del caso. La consigna no nombra botones ni menús.

## 3. Qué cuenta como resultado

Cada parte se anota con uno de los tres resultados del guion de EJ-N4.14: **sin ayuda**, **con ayuda** o **no completó**. La parte del bacheo se completa cuando la lista de bacheos muestra «Bacheo guardado en el tramo…» con los datos de la consigna.

**La tarea cuenta como completada sin ayuda sólo si sus dos partes lo fueron.** Un participante que carga el tramo solo y necesita ayuda con el bacheo no completó la tarea sin ayuda. La tasa se informa como «k de n», con el número de participantes al lado.

## 4. Durante y después

- Quien observa anota con la hora lo que la persona hace, dice y duda, como en EJ-N4.14 (su planilla `Registro.md` sirve para las notas de la sesión).
- **El mismo día,** cada tropiezo pasa a `defectos.psv` como una fila: qué se vio (no la solución), en qué pantalla, con qué pasos se vuelve a ver, su severidad y su traza. La traza es el criterio de aceptación que no se cumple, o, si no rompe ninguno, la heurística que toca (la numeración es la de la revisión heurística de EJ-N4.14).
- **No todo tropiezo es un defecto del producto.** Si el criterio se cumple y lo que falta es una ayuda nueva (por ejemplo, decir el rango antes de guardar), el defecto se rechaza con su motivo, y la mejora va a la lista priorizada como una historia.
- Después se corre `src/EJ-N5.10.Registro`, que revisa el registro y arma el registro legible y el informe de usabilidad (ver `README.md`).

## 5. Lo que esta prueba no es

No es un guion automático: una prueba de punta a punta dice si el flujo hace lo que pide el criterio, y esta, si una persona lo puede usar. No es la prueba exploratoria del Plan de Trabajo, un programa mínimo en una rama que no se integra, para reducir un riesgo. Y con un participante no da una tasa de la población: dice lo que le pasó a esa persona.
~~~

Para levantar cada panel, las órdenes son las de su ejemplo, en la guía 1: el del tramo, en la parte 4 de [T-N4.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-7-2) (EJ-N4.14); el del bacheo, en [T-N4.3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-3-1) (EJ-N4.11). La base se vuelve a sembrar antes de cada participante: la tarea da de alta `RN99990040`, y la sesión siguiente lo encontraría repetido.

**Paso 2. Lo que se anota de cada participante.** `sesiones.psv`, completo, se escribe a mano. Como en EJ-N5.9, `.psv` es un archivo de texto con una fila por renglón y las columnas separadas por `|`; las líneas que empiezan con `#` son comentarios. Una fila por participante y por parte de la tarea:

```text
# El resultado de cada sesión de la prueba de usabilidad, una fila por participante y por parte de la tarea.
# ILUSTRATIVO: con este ejemplo no se condujo ninguna sesión. La fila muestra cómo se anota, no lo que pasó.
# Las filas imaginan el panel integrado, con las dos pantallas: el bacheo va en el tramo recién cargado.
#
# La tarea es una sola, como la fija el plan: dar de alta un tramo y un bacheo. Tiene dos partes, y la tarea
# cuenta como completada sin ayuda sólo si sus dos partes lo fueron.
# Con dos paneles (Guion-De-Usabilidad.md, §1), antes de las filas del participante va un comentario
# «# Pn: dos paneles; bacheo en RN99990020», y cada parte se anota en su fila, como aquí.
#
# participante  P1, P2…: nunca el nombre ni un dato personal.
# parte         tramo o bacheo.
# resultado     sin ayuda, con ayuda o no completó (las tres de Guion-De-Usabilidad.md, §3).
# tiempo        mm:ss, opcional: sirve para comparar con otra versión, no para juzgar esta.
# ayuda         si hubo ayuda, qué se dijo y cuándo; si no, vacío.
#
# participante | parte | resultado | tiempo | ayuda
P1 | tramo  | sin ayuda | 03:40 |
P1 | bacheo | con ayuda | 05:10 | a los 02:30, tras dos pedidos: «el tramo es el que acabás de cargar»
```

**Paso 3. El registro de defectos.** `defectos.psv`, completo, se escribe a mano, el mismo día de la sesión. La escala de severidad, que es criterio del ejemplo (los nombres son de `TPL`): **crítico**, impide completar la tarea o guarda un dato equivocado; **mayor**, la tarea se completa sólo con ayuda, o un criterio de aceptación no se cumple; **menor**, una demora o una duda de la que la persona sale sola. Los estados son cuatro: abierto, corregido, cerrado y rechazado.

```text
# El registro de defectos: una fila por defecto, con lo que se vio y su solución.
# ILUSTRATIVO: DEF-001 a DEF-003 son las dudas que la revisión heurística de EJ-N4.14 anticipa (H2, H3 y H4),
# escritas como si una sesión en el panel integrado las hubiera observado (el bacheo en el tramo recién cargado,
# RN99990040); no describen lo que hace el panel. DEF-004 sale de una corrida: es la falla provocada C de EJ-N5.9
# (sin la regla del rango, la API guarda un bacheo en el km 13); su fecha, su origen y su responsable son
# ILUSTRATIVOS.
#
# id            DEF-nnn, único y estable.
# fecha         aaaa-mm-dd, el día en que se vio.
# origen        usabilidad Pn, revisión cruzada o prueba automática.
# pantalla      la pantalla, o el pedido a la API, donde se vio.
# pasos         lo necesario para volver a verlo.
# esperado      lo que dice el criterio, o lo que la persona esperaba.
# obtenido      lo que pasó, sin opinar ni proponer el arreglo.
# severidad     crítico, mayor o menor (README.md, «La escala»).
# traza         el criterio que no se cumple (HC-x.y, de criterios.psv de EJ-N5.9), o «heurística n» si no rompe
#               ningún criterio (las diez de Nielsen, numeradas como en la revisión heurística de EJ-N4.14).
# estado        abierto, corregido, cerrado o rechazado.
# responsable   quién lo arregla o decide.
# solución      qué se cambió; si se rechaza, por qué.
# verificación  lo que muestra que está resuelto: el caso (TC-) de la matriz si la traza es un criterio, o la
#               sesión (Pn) que lo volvió a mirar si es una heurística.
#
# id | fecha | origen | pantalla | pasos | esperado | obtenido | severidad | traza | estado | responsable | solución | verificación
DEF-001 | 2026-12-09 | usabilidad P1 | /tramos/nuevo | escribir la progresiva de destino 31,5 | saber cómo se escribe un decimal | dudó en voz alta entre coma y punto y tardó unos 20 s en seguir | menor | heurística 10 | abierto | practicante A | |
DEF-002 | 2026-12-09 | usabilidad P1 | /bacheos/nuevo | dar de alta un bacheo en el tramo recién cargado | elegir el tramo sin recordar su código | no supo qué escribir en «Tramo» y pidió ayuda dos veces | mayor | heurística 6 | abierto | practicante C | |
DEF-003 | 2026-12-09 | usabilidad P1 | /bacheos/nuevo | dar de alta un bacheo en el km 35 del tramo de 20 a 31,5 | saber el rango antes de guardar | el sistema lo rechazó y dijo entre qué progresivas; corrigió sin ayuda | menor | heurística 5 | rechazado | practicante B | HC-5.2 se cumple: el rechazo dice el rango. Anticipar el rango es una historia nueva, va a la lista priorizada |
DEF-004 | 2026-12-09 | prueba automática | POST /api/bacheos | alta de un bacheo en el km 13 del tramo RN99990020, de 0 a 12,5 km | rechazo que dice entre qué progresivas tiene que estar (HC-5.2) | 201: el bacheo quedó guardado fuera del tramo | crítico | HC-5.2 | cerrado | practicante C | se restituyó en Bacheo.Crear la regla «el bacheo tiene que estar dentro del tramo» | TC-502
```

Las cuatro filas muestran los cuatro destinos de un tropiezo. DEF-001 y DEF-002 quedan abiertos, con un responsable. DEF-003 se rechaza: el criterio HC-5.2 pide que el rechazo diga entre qué progresivas tiene que estar el bacheo, y lo dice; anticipar el rango antes de guardar es una mejora, y va a la lista priorizada. DEF-004 rompe un criterio, se corrige y se cierra con TC-502, el caso de la matriz de EJ-N5.9 que verifica HC-5.2 entero.

**Paso 4. La herramienta que revisa el registro.** Es de apoyo: el lector no la escribe para aprender usabilidad, pero va completa porque sus reglas son las del registro, y porque la prueba que la vigila es la que pone en rojo un registro mal escrito. Lee los `.psv`, aplica las reglas y, si se cumplen, escribe `Registro-De-Defectos.md` e `Informe-De-Usabilidad.md`; si no, dice qué falla, no escribe nada y sale con código 1.

`src/EJ-N5.10.Registro/Registro.cs`, las reglas y la tasa de éxito. `Validar` no juzga si el defecto es real: juzga si quien lo lea puede volver a verlo, sabe qué rompe y sabe cómo se cerró.

```csharp
namespace Registro;

/// <summary>Una fila de sesiones.psv: cómo le fue a un participante en una parte de la tarea.</summary>
public sealed record Sesion(string Participante, string Parte, string Resultado, string Tiempo, string Ayuda);

/// <summary>Una fila de defectos.psv: un defecto, con lo que se vio, su traza y su solución.</summary>
public sealed record Defecto(
    string Id, string Fecha, string Origen, string Pantalla, string Pasos, string Esperado, string Obtenido,
    string Severidad, string Traza, string Estado, string Responsable, string Solucion, string Verificacion)
{
    /// <summary>Verdadero si el defecto rompe un criterio de aceptación (HC-x.y); falso si es una heurística.</summary>
    public bool TrazaUnCriterio => Traza.StartsWith("HC-", StringComparison.Ordinal);
}

/// <summary>Lo que el registro necesita de EJ-N5.9: qué criterios existen y qué casos los instrumentan.</summary>
public sealed record Matriz(IReadOnlySet<string> Criterios, IReadOnlyDictionary<string, IReadOnlySet<string>> CasosPorCriterio)
{
    public bool TieneCaso(string caso) => CasosPorCriterio.Values.Any(c => c.Contains(caso));
}

public static class Reglas
{
    public static readonly string[] Severidades = ["crítico", "mayor", "menor"];
    public static readonly string[] Estados = ["abierto", "corregido", "cerrado", "rechazado"];
    public static readonly string[] Resultados = ["sin ayuda", "con ayuda", "no completó"];

    /// <summary>
    /// Lo que no cumple el registro, un renglón por problema. Vacío si el registro está bien formado.
    /// No juzga si el defecto es real: juzga si quien lo lea puede volver a verlo, sabe qué rompe y sabe cómo se cerró.
    /// </summary>
    public static List<string> Validar(IReadOnlyList<Defecto> defectos, Matriz matriz)
    {
        var problemas = new List<string>();

        foreach (var repetido in defectos.GroupBy(d => d.Id).Where(g => g.Count() > 1))
            problemas.Add($"{repetido.Key}: el id está {repetido.Count()} veces");

        foreach (var d in defectos)
        {
            void Falta(string campo, string valor)
            {
                if (string.IsNullOrWhiteSpace(valor)) problemas.Add($"{d.Id}: falta {campo}");
            }

            Falta("la fecha", d.Fecha);
            Falta("el origen", d.Origen);
            Falta("la pantalla", d.Pantalla);
            Falta("los pasos para volver a verlo", d.Pasos);
            Falta("lo esperado", d.Esperado);
            Falta("lo obtenido", d.Obtenido);
            Falta("el responsable", d.Responsable);

            if (!Severidades.Contains(d.Severidad))
                problemas.Add($"{d.Id}: la severidad «{d.Severidad}» no es de la escala ({string.Join(", ", Severidades)})");
            if (!Estados.Contains(d.Estado))
                problemas.Add($"{d.Id}: el estado «{d.Estado}» no es uno de {string.Join(", ", Estados)}");

            // La traza: un criterio que exista, o una heurística de las diez.
            if (d.TrazaUnCriterio)
            {
                if (!matriz.Criterios.Contains(d.Traza))
                    problemas.Add($"{d.Id}: el criterio {d.Traza} no está en criterios.psv");
            }
            else if (!EsHeuristica(d.Traza))
            {
                problemas.Add($"{d.Id}: la traza «{d.Traza}» no es un criterio (HC-x.y) ni una heurística (heurística 1 a 10)");
            }

            // Lo corregido y lo rechazado dicen qué se hizo; lo cerrado, además, qué lo verifica.
            if (d.Estado is "corregido" or "cerrado" or "rechazado")
                Falta(d.Estado == "rechazado" ? "el motivo del rechazo" : "la solución", d.Solucion);

            if (d.Estado == "cerrado")
            {
                if (string.IsNullOrWhiteSpace(d.Verificacion))
                    problemas.Add($"{d.Id}: está cerrado sin lo que lo verifica (el caso TC- o la sesión Pn)");
                else if (d.TrazaUnCriterio && !matriz.TieneCaso(d.Verificacion))
                    problemas.Add($"{d.Id}: el caso {d.Verificacion} no está en la matriz");
                else if (d.TrazaUnCriterio && matriz.Criterios.Contains(d.Traza)
                         && !matriz.CasosPorCriterio.GetValueOrDefault(d.Traza, new HashSet<string>()).Contains(d.Verificacion))
                    problemas.Add($"{d.Id}: el caso {d.Verificacion} no instrumenta {d.Traza}");
            }
        }

        return problemas;
    }

    /// <summary>Lo que no cumple sesiones.psv: resultados fuera de los tres, y participantes a los que les falta una parte.</summary>
    public static List<string> ValidarSesiones(IReadOnlyList<Sesion> sesiones, IReadOnlyList<string> partes)
    {
        var problemas = new List<string>();
        foreach (var s in sesiones.Where(s => !Resultados.Contains(s.Resultado)))
            problemas.Add($"{s.Participante}, {s.Parte}: el resultado «{s.Resultado}» no es uno de {string.Join(", ", Resultados)}");
        foreach (var s in sesiones.Where(s => s.Resultado == "con ayuda" && string.IsNullOrWhiteSpace(s.Ayuda)))
            problemas.Add($"{s.Participante}, {s.Parte}: con ayuda, pero no dice qué se dijo");
        foreach (var p in sesiones.GroupBy(s => s.Participante))
            foreach (var parte in partes.Except(p.Select(s => s.Parte)))
                problemas.Add($"{p.Key}: falta la parte «{parte}»");
        return problemas;
    }

    /// <summary>
    /// La tasa de éxito de la tarea: participantes que completaron todas sus partes sin ayuda, sobre participantes.
    /// Se informa como «k de n», con el número de participantes al lado: con pocos, un porcentaje solo engaña.
    /// </summary>
    public static (int Exitos, int Participantes) TasaDeExito(IReadOnlyList<Sesion> sesiones)
    {
        var porParticipante = sesiones.GroupBy(s => s.Participante).ToList();
        var exitos = porParticipante.Count(p => p.All(s => s.Resultado == "sin ayuda"));
        return (exitos, porParticipante.Count);
    }

    /// <summary>La misma tasa, para una sola parte de la tarea.</summary>
    public static (int Exitos, int Participantes) TasaDeExito(IReadOnlyList<Sesion> sesiones, string parte) =>
        TasaDeExito(sesiones.Where(s => s.Parte == parte).ToList());

    public static bool EsHeuristica(string traza) =>
        traza.StartsWith("heurística ", StringComparison.Ordinal)
        && int.TryParse(traza["heurística ".Length..], out var n) && n is >= 1 and <= 10;
}
```

`src/EJ-N5.10.Registro/Archivos.cs`, en la carpeta del ejemplo, lee los `.psv`: una fila por línea, columnas separadas por «|», sin las líneas vacías ni las que empiezan con `#`. Es la misma lectura que la herramienta del informe de EJ-N5.9 ([T-N5.6.4](#t-n5-6-4)).


`src/EJ-N5.10.Registro/Program.cs`, en la carpeta del ejemplo, revisa, cuenta y escribe los dos documentos con las reglas de `Registro.cs`, arriba. Las opciones (`--defectos`, `--salida`, `--version`, `--fecha`…) permiten correr las fallas provocadas sobre una copia del registro, sin tocar el de la carpeta.


`src/EJ-N5.10.Registro/EJ-N5.10.Registro.csproj` es el de una consola para `net10.0`, sin paquetes.


Las pruebas. La primera lee el registro y las sesiones de la carpeta: si corre en cada integración, un defecto mal escrito la pone en rojo. Las demás prueban cada regla con una matriz chica escrita en la misma prueba. `tests/EJ-N5.10.Registro.Tests/RegistroTests.cs`:

```csharp
using System.Reflection;

namespace Registro.Tests;

/// <summary>Las reglas del registro de defectos y la tasa de éxito, sin pantalla ni base.</summary>
public class RegistroTests
{
    // Una matriz chica, escrita aquí: dos criterios, uno con su caso y otro sin caso.
    private static readonly Matriz MatrizChica = new(
        new HashSet<string> { "HC-5.2", "HC-5.4" },
        new Dictionary<string, IReadOnlySet<string>> { ["HC-5.2"] = new HashSet<string> { "TC-502" } });

    private static Defecto Cerrado(string traza = "HC-5.2", string verificacion = "TC-502") => new(
        "DEF-004", "2026-12-09", "revisión cruzada", "POST /api/bacheos", "alta en el km 13 del tramo de 0 a 12,5",
        "rechazo con el rango", "201", "crítico", traza, "cerrado", "practicante C", "se restituyó la regla", verificacion);

    [Test]
    public void El_registro_del_ejemplo_cumple_las_reglas()
    {
        var carpeta = typeof(RegistroTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .First(a => a.Key == "CarpetaDelEjemplo").Value!;
        var matriz = Archivos.Matriz(
            Path.Combine(carpeta, "../EJ-N5.9-Matriz-Y-Aceptacion/criterios.psv"),
            Path.Combine(carpeta, "../EJ-N5.9-Matriz-Y-Aceptacion/matriz.psv"));

        Assert.That(Reglas.Validar(Archivos.Defectos(Path.Combine(carpeta, "defectos.psv")), matriz), Is.Empty);
        Assert.That(Reglas.ValidarSesiones(Archivos.Sesiones(Path.Combine(carpeta, "sesiones.psv")), ["tramo", "bacheo"]), Is.Empty);
    }

    [Test]
    public void Un_defecto_cerrado_con_su_caso_cumple() =>
        Assert.That(Reglas.Validar([Cerrado()], MatrizChica), Is.Empty);

    [Test]
    public void Un_criterio_que_no_existe_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado(traza: "HC-5.5")], MatrizChica),
            Has.Some.Contains("el criterio HC-5.5 no está en criterios.psv"));

    [Test]
    public void Cerrado_sin_lo_que_lo_verifica_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado(verificacion: "")], MatrizChica),
            Has.Some.Contains("está cerrado sin lo que lo verifica"));

    [Test]
    public void Cerrado_con_un_caso_de_otro_criterio_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado(traza: "HC-5.4")], MatrizChica),
            Has.Some.Contains("el caso TC-502 no instrumenta HC-5.4"));

    [TestCase("grave")]
    [TestCase("")]
    public void Una_severidad_fuera_de_la_escala_se_rechaza(string severidad) =>
        Assert.That(Reglas.Validar([Cerrado() with { Severidad = severidad }], MatrizChica),
            Has.Some.Contains("no es de la escala"));

    [Test]
    public void Sin_los_pasos_para_volver_a_verlo_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado() with { Pasos = "" }], MatrizChica),
            Has.Some.Contains("falta los pasos para volver a verlo"));

    [Test]
    public void Un_id_repetido_se_rechaza() =>
        Assert.That(Reglas.Validar([Cerrado(), Cerrado()], MatrizChica), Has.Some.Contains("el id está 2 veces"));

    [TestCase("heurística 6", true)]
    [TestCase("heurística 11", false)]
    [TestCase("se ve feo", false)]
    public void La_traza_sin_criterio_tiene_que_ser_una_de_las_diez_heuristicas(string traza, bool vale) =>
        Assert.That(Reglas.Validar([Cerrado(traza: traza, verificacion: "sesión P2")], MatrizChica),
            vale ? Is.Empty : Has.Some.Contains("no es un criterio"));

    [Test]
    public void La_tarea_cuenta_solo_si_sus_dos_partes_fueron_sin_ayuda()
    {
        List<Sesion> sesiones =
        [
            new("P1", "tramo", "sin ayuda", "", ""), new("P1", "bacheo", "con ayuda", "", "le dijeron qué tramo"),
            new("P2", "tramo", "sin ayuda", "", ""), new("P2", "bacheo", "sin ayuda", "", ""),
        ];

        Assert.That(Reglas.TasaDeExito(sesiones), Is.EqualTo((1, 2)));
        Assert.That(Reglas.TasaDeExito(sesiones, "tramo"), Is.EqualTo((2, 2)));
        Assert.That(Reglas.TasaDeExito(sesiones, "bacheo"), Is.EqualTo((1, 2)));
    }

    [Test]
    public void Con_ayuda_sin_decir_que_se_dijo_se_rechaza() =>
        Assert.That(Reglas.ValidarSesiones([new("P1", "tramo", "sin ayuda", "", ""), new("P1", "bacheo", "con ayuda", "", "")], ["tramo", "bacheo"]),
            Has.Some.Contains("con ayuda, pero no dice qué se dijo"));
}
```

`tests/EJ-N5.10.Registro.Tests/EJ-N5.10.Registro.Tests.csproj`, en la carpeta del ejemplo; aquí va su último grupo. El atributo `AssemblyMetadata` guarda, al compilar, la ruta de la carpeta del ejemplo, para que la primera prueba encuentre los `.psv` desde donde corra:

```xml
  <!-- La prueba del registro del ejemplo lee los .psv de esta carpeta y los de EJ-N5.9, por ruta relativa. -->
  <ItemGroup>
    <AssemblyAttribute Include="System.Reflection.AssemblyMetadataAttribute">
      <_Parameter1>CarpetaDelEjemplo</_Parameter1>
      <_Parameter2>$(MSBuildThisFileDirectory)../..</_Parameter2>
    </AssemblyAttribute>
  </ItemGroup>
```

**Paso 5. La corrida.** Desde la carpeta del ejemplo, con Docker y la imagen del SDK (o, sin el contenedor, con el SDK instalado, las mismas órdenes de `dotnet`):

```bash
docker run --rm -it -v "$PWD/../../..":/repo -w /repo/Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor, desde esta carpeta:
dotnet build EJ-N5.10-Usabilidad-Defectos.slnx
dotnet test EJ-N5.10-Usabilidad-Defectos.slnx --no-build --logger "console;verbosity=normal"
dotnet run --no-build --project src/EJ-N5.10.Registro -- --version "<revisión>" --fecha <aaaa-mm-dd>
```

En `--version` va la revisión del código que se probó (la de `git rev-parse --short HEAD`), y en `--fecha`, el día de la sesión: los dos van a la cabecera del registro y del informe. El volumen monta la raíz del repositorio (tres carpetas arriba), porque la herramienta lee los `.psv` de EJ-N5.9 y la compilación usa el `global.json` y el `Directory.Packages.props` de la raíz. El build da `Build succeeded.`, `0 Warning(s)` y `0 Error(s)`; las pruebas, «Total tests: 14», «Passed: 14» (`SALIDA.md`, pasos 1 y 2: 11 métodos, dos de ellos con varios `[TestCase]`). La herramienta escribe, completo:

```text
Registro: 4 defectos, sin problemas de forma.
Tarea completada sin ayuda: 0 de 1.
  parte tramo: 1 de 1
  parte bacheo: 0 de 1
Abiertos crítico: 0
Abiertos mayor: 1
Abiertos menor: 1
Escritos: ./Registro-De-Defectos.md y ./Informe-De-Usabilidad.md
```

(`SALIDA.md`, paso 3.) La tarea cuenta 0 de 1 aunque el tramo salió sin ayuda: P1 necesitó ayuda con el bacheo. Por parte, el informe daría 1 de 1 y 0 de 1, y si se informara sólo el tramo, el número diría otra cosa.

**Paso 6. El apartado de usabilidad.** `Informe-De-Usabilidad.md` lo genera la herramienta; no se edita a mano. Sus secciones 2 y 4, tal como salieron:

~~~markdown
## 2. La tarea y su resultado

**Tarea completada sin ayuda: 0 de 1.** Cuenta sólo quien completó sus dos partes sin ayuda.

| Participante | Parte | Resultado | Tiempo | Ayuda |
| --- | --- | --- | --- | --- |
| P1 | tramo | sin ayuda | 03:40 | — |
| P1 | bacheo | con ayuda | 05:10 | a los 02:30, tras dos pedidos: «el tramo es el que acabás de cargar» |

Por parte: tramo, 1 de 1; bacheo, 0 de 1.

## 4. Defectos abiertos, de todos los orígenes

| Severidad | Abiertos o corregidos sin cerrar | Cerrados | Rechazados |
| --- | --- | --- | --- |
| crítico | 0 | 1 | 0 |
| mayor | 1 | 0 | 0 |
| menor | 1 | 0 | 1 |

Cuántos abiertos admite la salida lo dice el criterio de salida del plan de pruebas, no este informe. El detalle de cada uno está en `Registro-De-Defectos.md`.
~~~

La sección 4 cuenta los defectos de todos los orígenes, no sólo los de la sesión: DEF-004 vino de una prueba automática y está cerrado. El informe no dice si esos abiertos impiden cerrar la porción: lo dice el criterio de salida del plan de pruebas ([T-N5.7.1](#t-n5-7-1), parte 4).

**Las fallas provocadas: un registro mal escrito no entra.** Dentro del mismo contenedor, sobre copias del registro:

```bash
# A. un criterio que no existe
sed 's/| crítico | HC-5.2 |/| crítico | HC-5.5 |/' defectos.psv > /tmp/defectos-A.psv
dotnet run --no-build --project src/EJ-N5.10.Registro -- --defectos /tmp/defectos-A.psv --salida /tmp/A
# B. cerrado sin lo que lo verifica
sed 's/ | TC-502$/ |/' defectos.psv > /tmp/defectos-B.psv
dotnet run --no-build --project src/EJ-N5.10.Registro -- --defectos /tmp/defectos-B.psv --salida /tmp/B
```

Las dos salen con código 1 y no escriben ningún documento (`SALIDA.md`, pasos 4 y 5):

```text
El registro no se puede usar: 1 problema(s).
  - DEF-004: el criterio HC-5.5 no está en criterios.psv
```

```text
El registro no se puede usar: 1 problema(s).
  - DEF-004: está cerrado sin lo que lo verifica (el caso TC- o la sesión Pn)
```

La falla A puesta en el registro de la carpeta hace fallar la prueba que lo vigila, y con el original de vuelta pasa:

```bash
cp defectos.psv /tmp/defectos.orig && cp /tmp/defectos-A.psv defectos.psv
dotnet test tests/EJ-N5.10.Registro.Tests --no-build --filter "Name~El_registro_del_ejemplo"
cp /tmp/defectos.orig defectos.psv
dotnet test tests/EJ-N5.10.Registro.Tests --no-build --filter "Name~El_registro_del_ejemplo"
```

```text
  Failed El_registro_del_ejemplo_cumple_las_reglas [27 ms]
  Error Message:
     Assert.That(Reglas.Validar(Archivos.Defectos(Path.Combine(carpeta, "defectos.psv")), matriz), Is.Empty)
  Expected: <empty>
  But was:  < "DEF-004: el criterio HC-5.5 no está en criterios.psv" >
```

(`SALIDA.md`, paso 6: la primera corrida sale con 1; la segunda, con 0 y «Passed: 1».) Un defecto que nombra un criterio que no existe, o que se cierra sin el caso que lo verifica, no entra al registro, igual que un código que no compila no entra a la rama.

#### 5. Preguntas guía

- P1 cargó el tramo sin ayuda y necesitó ayuda con el bacheo. ¿Qué número va al informe, y por qué no «1 de 1»?
  *Pista:* el tercer bloque de la parte 2 y la salida del paso 5.
- Alguien anota un defecto: «el formulario del bacheo es confuso». ¿Qué le falta para entrar al registro?
  *Pista:* el método `Validar` de `Registro.cs` y las preguntas de cada campo, en el segundo bloque de la parte 2.
- En DEF-003 el sistema rechazó el dato y la persona corrigió sola. ¿Por qué se rechaza el defecto, y adónde va la mejora?
  *Pista:* la fila de DEF-003 en `defectos.psv` y el «qué no es» del segundo bloque.
- ¿Qué tiene que tener un defecto para cerrarse, y qué lo comprueba en este ejemplo?
  *Pista:* la falla provocada B y la prueba `Cerrado_con_un_caso_de_otro_criterio_se_rechaza`.
- ¿Por qué el informe dice «con 1 participante» en lugar de un porcentaje, si la NN/g recomienda cinco?
  *Pista:* el último «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? Pensá en un cambio que la persona de carga no ve.
  *Pista:* el primer «qué no es» del primer bloque: qué responde esta prueba y qué responde una prueba automática.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La usabilidad dio bien» | «Tarea completada sin ayuda: 0 de 1 (P1: tramo sin ayuda; bacheo con ayuda a los 02:30)» |
| «100 % de éxito» con un participante | «1 de 1», con el número de participantes al lado |
| «El campo Tramo es confuso; hay que poner una lista» | Pasos, esperado y obtenido («no supo qué escribir en "Tramo" y pidió ayuda dos veces»); la solución, aparte |
| «DEF-004: cerrado» | «DEF-004: cerrado, verificado con TC-502», y TC-502 en la matriz para HC-5.2 |
| Ayudar a la persona y anotar «sin ayuda» | «con ayuda», con lo que se dijo y cuándo |

**Antipatrones.**
- **Informar la parte que salió bien.** La tarea es una; la tasa cuenta las dos partes.
- **Escribir la solución en lugar de lo observado.** El registro dice qué pasó; quien lo arregle decide cómo.
- **Cerrar sin verificar.** Un defecto cerrado sin el caso o la sesión que lo comprueba es una opinión.
- **Convertir cada tropiezo en un defecto del producto.** Si el criterio se cumple, la mejora es una historia, y el defecto se rechaza con su motivo.
- **Trasladar una cifra de otra fuente.** Los cinco participantes de `NNG-101` son para un estudio cualitativo; el Plan de Trabajo pide uno.

**Puntos clave.**
- Una tarea, un usuario de carga, dos practicantes: uno conduce y otro observa.
- Cada tropiezo, una fila del registro: se puede volver a ver, se sabe qué rompe y cómo se cerró.
- El informe da «k de n» de la tarea entera, y deja al plan la decisión de salir.

#### 7. Anexo

El registro de defectos no tiene una plantilla aparte: su formato es el de `defectos.psv` de EJ-N5.10, y en el proyecto, los campos de cada incidencia. Sus campos, con la pregunta que completa cada uno:

| Campo | Pregunta que lo completa |
| --- | --- |
| id | ¿Cómo lo nombro para siempre? `DEF-nnn`, único y estable |
| fecha, origen | ¿Cuándo y dónde se vio: en la sesión de qué participante, en una revisión cruzada o en una prueba automática? |
| pantalla, pasos | ¿Dónde, y qué hago para volver a verlo? |
| esperado | ¿Qué dice el criterio, o qué esperaba hacer la persona? |
| obtenido | ¿Qué pasó, sin opinar ni proponer el arreglo? |
| severidad | ¿Impide la tarea o guarda un dato equivocado (crítico), la completa sólo con ayuda o rompe un criterio (mayor), o es una demora de la que sale sola (menor)? |
| traza | ¿Qué criterio de aceptación no se cumple? Si ninguno, ¿qué heurística toca? |
| estado | ¿Abierto, corregido, cerrado o rechazado? |
| responsable | ¿Quién lo arregla o decide? |
| solución | ¿Qué se cambió? Si se rechaza, ¿por qué? |
| verificación | ¿Qué muestra que está resuelto: el caso de la matriz o la sesión que lo volvió a mirar? |

El apartado de usabilidad del informe, con la pregunta de cada sección:

| Sección | Pregunta que la completa |
| --- | --- |
| 1. Datos | ¿Qué tarea, con cuántos participantes, sobre qué revisión del código y cuándo? |
| 2. La tarea y su resultado | ¿Cuántos completaron la tarea entera sin ayuda («k de n»), y qué pasó en cada parte? |
| 3. Lo que se observó | ¿Qué se le trabó a cada participante, y a qué criterio o heurística se traza? |
| 4. Defectos abiertos | ¿Cuántos quedan abiertos, por severidad, de todos los orígenes? |
| 5. Lo que este informe no dice | ¿Qué no se puede concluir: cuántas personas podrían, si la pantalla gusta, si las reglas se cumplen? |
| 6. Conformidad | ¿Quién condujo, quién observó y registró, y cuándo? |

**Lista de verificación.**
- [ ] La consigna nombra la tarea entera y no nombra botones ni menús.
- [ ] Cada participante tiene las dos partes anotadas, y cada «con ayuda» dice qué se dijo.
- [ ] Cada defecto tiene pasos para volver a verlo y una traza que existe.
- [ ] Ningún defecto cerrado queda sin su verificación; ningún rechazado, sin su motivo.
- [ ] El informe da «k de n» de la tarea entera, con el número de participantes.
- [ ] Ningún nombre de participante: P1, P2…

**Fuentes.**
- `NNG-101`: Kate Moran y Maria Rosala, *Usability Testing 101*, Nielsen Norman Group, actualizado el 2026-11-27, https://www.nngroup.com/articles/usability-testing-101/ (consultado el 2026-12-09).
- `TPL` (ver [T-N5.7.1](#t-n5-7-1)) y `TCS`: *Test Cases*, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Cases.md`, en el repositorio público https://github.com/hdcm-dev/Lab-Documentos, revisión `82b2fe1`.
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.10-Usabilidad-Defectos/` (`README.md`, `SALIDA.md`, `Guion-De-Usabilidad.md`, `sesiones.psv`, `defectos.psv`, `src/` y `tests/`; corrida del 2026-12-09) y `Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/USABILIDAD/`, revisión `aa7a889`.

<a id="t-n5-7-3"></a>
### T-N5.7.3 Requisitos no funcionales

Marca PPS: esencial (la forma verificable de las tres métricas) · esencial (la prueba de arquitectura) · Escenarios: E1, E2, E4 · Ejemplos: EJ-N5.14 (Er: Lab-E2E.WebBlazor en `1f02f40`, corrido y capturado el 2026-12-09) · EJ-N1.11 (AC, guía 1: ver [T-N1.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-2)) · la medición del rendimiento y la de la cobertura por regla: sin ejemplo (A CONSTRUIR)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir una métrica de calidad de modo que una prueba o una medición pueda decir «cumple» o «no cumple», sin que la guía le invente el valor; y a leer la prueba de arquitectura como la forma verificable de la mantenibilidad que pide el Plan de Trabajo.

**Qué se necesita.** El plan de pruebas de [T-N5.7.1](#t-n5-7-1), la tasa de éxito de [T-N5.7.2](#t-n5-7-2) y, de la guía 1, la tabla de referencias entre capas de [U-N1.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6).

La tarea 4 del Plan de Trabajo pide «Definir métricas de calidad: rendimiento (tiempo de respuesta de los listados), usabilidad (una prueba guiada con un usuario del organismo, breve en el compromiso) y mantenibilidad (dirección de dependencias entre capas y cobertura de pruebas de las reglas de negocio, de autorización y de trazabilidad), con pruebas en verde en cada integración». Dice qué se mide en cada una, pero no cuánto: los valores son un producto de esa tarea, y los fija el equipo con la aprobación del tutor de la entidad. Esta guía no los inventa. Enseña lo otro, lo que hace falta para que el valor, cuando exista, sirva: la forma del requisito. De las tres, la que hoy se puede correr en los dos ejemplos es la dirección de dependencias, y la sección la muestra en rojo dos veces: en el laboratorio público, donde las capas son carpetas, y en el caso, donde son proyectos.

#### 2. Definición

**Pregunta: la de [T-N5.7.1](#t-n5-7-1).** Este tema no tiene pregunta propia: completa la del plan de pruebas («¿qué decidimos no probar, y quién lo firmó?») con lo que el plan pone en su fila de métricas, y con lo que hace falta para que una métrica no quede afuera sin que nadie lo decida. Tampoco tiene pregunta propia la prueba de arquitectura; los tres bloques van con un rótulo.

Un término de apoyo. Un **requisito no funcional** dice con qué calidad hace el sistema lo que hace, no qué hace: *Software Requirements Specification*, la guía de especificación de requisitos de Lab-Documentos (en adelante `SRS`), lo separa así: los funcionales «enuncian qué hace el sistema», y los no funcionales, «con qué calidad lo hace» (`SRS`, «Requisitos: cómo se escriben», L155). `SRS` clasifica los no funcionales con las ocho características de calidad de la norma ISO/IEC 25010 que enumera en esa línea; usabilidad y mantenibilidad están entre ellas con su nombre, y el rendimiento del Plan de Trabajo corresponde a la que llama «eficiencia de desempeño».

**El requisito que se puede incumplir.**

**Respuesta: un requisito no funcional es verificable cuando nombra la operación, la magnitud y su unidad, la condición en que se mide, el umbral y el instrumento que lo comprueba; sin umbral, todavía no se puede incumplir.**

`SRS` lo dice sin rodeos: «Un RNF sin número es una opinión. "El sistema debe ser rápido" no se puede verificar, no se puede diseñar contra él y no se puede incumplir. La versión utilizable nombra la operación, el percentil, el umbral y la condición de carga» (`SRS`, «Requisitos: cómo se escriben», L157); su plantilla pregunta, para cada uno, «¿Cada enunciado tiene magnitud, unidad y condición de medición?» y le da una columna al umbral y otra a la verificación (`SRS`, «Anexo — Plantillas comentadas», sección «5. Requisitos no funcionales» de la plantilla, L519-L524). El percentil es el valor por debajo del cual queda un porcentaje de las mediciones: «percentil 95 en 800 ms» dice que 95 de cada 100 respuestas tardaron 800 ms o menos. Resuelve que la métrica decida algo: un requisito así se puede poner en el criterio de salida del plan. **Qué no es:** un valor inventado para completar la celda. En el caso, el umbral lo fija la tarea 4; mientras no esté fijado, la celda dice «lo fija la tarea 4», y el plan lo declara como exclusión ([T-N5.7.1](#t-n5-7-1), parte 4), porque sin umbral ninguna prueba puede fallar. Tampoco es un adjetivo: «rápido», «usable» o «mantenible» no son requisitos sino intenciones.

**La cobertura que mide la mantenibilidad.**

**Respuesta: la que pide el Plan de Trabajo es la cobertura por regla: cada regla de negocio, de autorización y de trazabilidad con al menos una prueba que se vio fallar; no el porcentaje de líneas que las pruebas recorren.**

Resuelve qué contar. `TPL` advierte contra la otra: «La métrica que conviene no seguir como objetivo es el porcentaje de cobertura total. Es útil como señal de alarma cuando cae bruscamente y es dañina como meta, porque se alcanza escribiendo pruebas sin aserciones» (`TPL` §4.7, L225). La forma por regla es la misma que la matriz criterio → caso de [T-N5.6.1](#t-n5-6-1), con una fila por regla en lugar de una por criterio. **Qué no es:** la cobertura de código, ni la matriz de criterios: una regla del diccionario, como «Un tramo con bacheos no se puede borrar» (`Caso-De-Estudio.md` §4.4), no es criterio de ninguna de las historias del caso y necesita igual su prueba. Las guías de pruebas de Lab-E2E.WebBlazor en Lab-Documentos tampoco la tratan: declaran que no cubren «cobertura como métrica» (`README.md` de *Test-Guide*, L53-L54).

**La prueba de arquitectura.**

**Respuesta: es una prueba que falla cuando una capa usa otra que la regla de dependencia no le permite, y que corre con las demás en cada integración; es la forma verificable de «dirección de dependencias entre capas».**

Resuelve lo que el compilador no frena. En el caso, cada capa es un proyecto, y el compilador frena dos cosas: el tipo de otro proyecto sin referencia, y la referencia que forma un ciclo (EJ-N1.11, fallas 1 y 2, en la guía 1). Una referencia prohibida que no forma ciclo, como la del dominio hacia `Contracts`, compila sin errores; la ve sólo una prueba (EJ-N1.11, paso 7; [T-N1.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-2)). En el laboratorio público Lab-E2E.WebBlazor las capas son carpetas de un solo proyecto, y ahí el compilador no frena nada: su registro de decisión de arquitectura 0003 (un ADR, el documento que deja escrita una decisión y su motivo) lo dice así: «Lo que el compilador no impide lo impide `ArquitecturaTests`» (`docs/adr/0003-capas.md`, L12, en `1f02f40`). Por eso el temario la marca esencial, como lectura de la métrica de mantenibilidad del Plan de Trabajo. **Qué no es:**
- **La tabla de referencias.** La tabla dice qué capa puede usar a cuál ([U-N1.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6)); la prueba la hace cumplir.
- **Una métrica con valor.** No hay umbral que fijar: pasa o no pasa. Lo que la tarea 4 decide es dónde corre («en cada integración», [U-N5.8](#u-n5-8)).
- **Una prueba infalible.** Cada forma de mirar ve algo y se le escapa algo, y la parte 4 lo muestra: la del caso mira el ensamblado compilado y no ve una referencia que nadie usa; la del laboratorio mira el texto del código fuente y ve el nombre aunque no se use.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El rendimiento del listado de tramos de una ruta (HC-3), escrito con su forma; la parte del tramo de la usabilidad | C4: si el listado cambia por superficie, la condición de medición lo dice |
| E2 | La parte del bacheo de la usabilidad; las reglas del bacheo en la cobertura por regla | Ninguno |
| E4 | «Con pruebas en verde en cada integración»: la prueba de arquitectura corre con las demás sobre el sistema levantado desde cero, y en el pipeline ([U-N5.8](#u-n5-8)) | C3: en el compromiso, las capas del caso; con los Bloques, las mismas |
| E7 | Las métricas se escriben en la tarea 4, con la lista de historias y antes del código; sin umbral, son una fila de exclusión del plan | C1, abajo |
| E3, E5, E6 · No aplica | E3 es de los Bloques, y su métrica de calidad es la de las capas publicadas; E5 y E6 son de la extensión opcional | — |

En C1 la forma no cambia. Con el método tradicional, las métricas son un producto de la tarea 4, y esta guía las verifica con las pruebas y el informe de usabilidad de la tarea 8 (criterio de esta guía: en el texto de la tarea 8 no aparecen las métricas ni el rendimiento). Con SDD, entran a la especificación como restricciones, y la prueba de arquitectura es una más de las que verifican la especificación (criterio de esta guía; la verificación contra la especificación es de la guía 5, [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

**Las tres métricas, escritas.** ILUSTRATIVO: es la forma que propone esta guía para el caso, no el documento de la tarea 4 de un equipo; ninguna cifra es del proyecto, y las celdas de umbral quedan para la tarea 4. Sigue las columnas de la plantilla de `SRS` (parte 7).

| Id | Característica | Enunciado | Umbral | Verificación |
| --- | --- | --- | --- | --- |
| RNF-01 | Rendimiento | `GET /api/tramos?ruta=RN9999` (el listado de HC-3, de EJ-N3.16) responde en menos de *U* ms en el percentil *p*, con *n* tramos sembrados en esa ruta, medido en el servidor sobre la base del Compose | *U*, *p* y *n*: lo fija la tarea 4 | Una medición repetible con su orden y su salida: sin ejemplo en esta guía |
| RNF-02 | Usabilidad | Un usuario de carga completa sin ayuda la tarea «dar de alta un tramo y un bacheo», con el guion de [T-N5.7.2](#t-n5-7-2) | «k de n»: lo fija la tarea 4 (el Plan de Trabajo pide un participante) | El informe de usabilidad (EJ-N5.10) |
| RNF-03 | Mantenibilidad: dirección | Ninguna capa usa otra que su fila de la tabla de referencias no permite | Las pruebas de capa en verde en cada integración | Las pruebas de referencias de cada capa (EJ-N1.11), más `dotnet list … reference` |
| RNF-04 | Mantenibilidad: cobertura | Cada regla de negocio, de autorización y de trazabilidad del caso tiene al menos una prueba que se vio fallar | Lo fija la tarea 4 | Una matriz regla → prueba, con la forma de la de [T-N5.6.1](#t-n5-6-1): sin ejemplo en esta guía |

RNF-03 es la única que hoy se puede correr con un umbral que no depende de nadie: pasa o no pasa. Los dos ejemplos que siguen la muestran en rojo.

**EJ-N5.14 (Er).** Demuestra una prueba que falla cuando alguien agrega una dependencia prohibida entre capas que el compilador no frena. En el laboratorio, las capas son carpetas de un solo proyecto (`Domain/`, `Application/`, `Infrastructure/`), y la prueba lee el código fuente de cada carpeta, saltea las líneas de comentario y busca en las demás el nombre que la capa no puede usar; la del dominio mira además, por reflexión (la lectura de los tipos del programa desde el propio programa), los tipos que usan sus campos, propiedades y métodos. Tiene siete pruebas: tres de capas (`Application_SinInfrastructure`, `Domain_SinDependenciasDeIa` y `SdkDeIa_SoloEnInfrastructureAIyRaiz`) y cuatro que vigilan reglas del asistente del laboratorio. Precondiciones: Git y Docker, o el SDK de .NET 10; el laboratorio no fija el SDK con `global.json`, y la salida se obtuvo con `mcr.microsoft.com/dotnet/sdk:10.0.403`. Paquetes del proyecto de pruebas, de su `.csproj`: NUnit 4.3.2, NUnit3TestAdapter 5.0.0, NUnit.Analyzers 4.7.0, Microsoft.NET.Test.Sdk 17.14.0 y bunit 2.15.2. No hace falta base, navegador ni modelo. Resultado esperado: las siete en verde; con un archivo de `Application` que nombra `Infrastructure`, compila sin avisos y `Application_SinInfrastructure` queda en rojo; con el dominio que nombra el SDK de IA, compila sin avisos y quedan en rojo dos pruebas; de vuelta al original, las siete en verde. Dónde: repositorio público https://github.com/hdcm-dev/Lab-E2E.WebBlazor, `tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs` y `docs/adr/0003-capas.md`, en `1f02f40` (el último cambio de la carpeta `Arquitectura/` es `83f4bf1`); la salida capturada, en `Ejemplos/02-Pruebas/EJ-N5.14-Prueba-De-Arquitectura/` del repositorio de guías, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09). El código no se copia: se lee en el laboratorio.

La copia sale con `git archive`, sin tocar el clon:

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
mkdir lab && git -C Lab-E2E.WebBlazor archive 1f02f40 | tar -x -C lab
cd lab
docker run --rm -it -v "$PWD":/w/lab -w /w/lab --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Dentro del contenedor, los cinco pasos de `SALIDA.md`:

```bash
P=tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj
F="FullyQualifiedName~MovilidadUrbana.UnitTests.Arquitectura"

# 1. las pruebas de arquitectura
dotnet build $P
dotnet test $P --no-build --filter "$F" --logger "console;verbosity=normal"

# 2. falla provocada 1: un archivo de Application nombra Infrastructure
A=src/MovilidadUrbana.Web/Application/Localidades/LocalidadService.cs
cp $A /tmp/LocalidadService.cs.orig
sed -i '1i using MovilidadUrbana.Web.Infrastructure.Persistence;' $A
dotnet build $P
dotnet test $P --no-build --filter "$F" --logger "console;verbosity=normal"
cp /tmp/LocalidadService.cs.orig $A

# 3. falla provocada 2: el dominio nombra el SDK de IA (la mutación que la prueba registra en su comentario)
D=src/MovilidadUrbana.Web/Domain/Catalogos.cs
cp $D /tmp/Catalogos.cs.orig
sed -i '1i using Microsoft.Extensions.AI;' $D
dotnet build $P
dotnet test $P --no-build --filter "$F" --logger "console;verbosity=normal"
cp /tmp/Catalogos.cs.orig $D

# 4. la vuelta al original
dotnet build $P
dotnet test $P --no-build --filter "$F"

# 5. falla provocada 3: una cadena de texto de Application nombra Infrastructure (sin using y sin usar ningún tipo)
A=src/MovilidadUrbana.Web/Application/Localidades/LocalidadService.cs
cp $A /tmp/LocalidadService.cs.orig
sed -i '/^public sealed class LocalidadService/{n;a\    private const string Aviso = "MovilidadUrbana.Web.Infrastructure";
}' $A
dotnet build $P
dotnet test $P --no-build --filter "$F" --logger "console;verbosity=normal"
cp /tmp/LocalidadService.cs.orig $A
```

Paso 1, las siete en verde (`SALIDA.md`, paso 1):

```text
  Passed Application_SinInfrastructure [6 ms]
  Passed Domain_SinDependenciasDeIa [5 ms]
  Passed Funciones_SinRepositorios [< 1 ms]
  Passed Funciones_SoloLectura [2 ms]
  Passed Pipeline_NoLeeVotos [46 ms]
  Passed Repo_SinModeloNiEndpoint [34 ms]
  Passed SdkDeIa_SoloEnInfrastructureAIyRaiz [12 ms]
```

Paso 2, la falla provocada 1. El `using` se agrega en la primera línea de un archivo de `Application`; el build da `0 Warning(s)` y `0 Error(s)`, y la prueba dice qué archivo rompe la regla:

```text
  Failed Application_SinInfrastructure [24 ms]
  Error Message:
     Assert.That(QueNombran(Repositorio.Fuentes("Application"), "MovilidadUrbana.Web.Infrastructure", "Microsoft.EntityFrameworkCore"), Is.Empty)
  Expected: <empty>
  But was:  < "Application/Localidades/LocalidadService.cs" >
```

Paso 3, la falla provocada 2, la que la propia prueba deja registrada en su comentario como mutación: el dominio nombra el SDK de IA. También compila sin avisos, y fallan dos pruebas a la vez, porque la línea rompe dos reglas: la del dominio y la de dónde puede aparecer el SDK.

```text
  Failed Domain_SinDependenciasDeIa [18 ms]
  Error Message:
     Assert.That(QueNombran(Repositorio.Fuentes("Domain"), Sdk), Is.Empty)
  Expected: <empty>
  But was:  < "Domain/Catalogos.cs" >
  Failed SdkDeIa_SoloEnInfrastructureAIyRaiz [12 ms]
  Error Message:
     Assert.That(QueNombran(todos.Except(permitidos), Sdk), Is.Empty)
  Expected: <empty>
  But was:  < "Domain/Catalogos.cs" >
```

En el paso 4, de vuelta al original, las siete pasan y los dos archivos son iguales al original (`diff`, código 0). En los pasos 2 y 3 el `using` no usa ningún tipo, y aun así la prueba lo encuentra: busca el nombre en el texto. Por la misma razón, un nombre prohibido escrito en una cadena de texto también la pone en rojo. El paso 5 lo muestra con una constante de texto en `LocalidadService.cs` que no es un `using` ni usa nada de Infrastructure; el build vuelve a dar `0 Warning(s)` y `0 Error(s)`:

```text
  Failed Application_SinInfrastructure [37 ms]
  Error Message:
     Assert.That(QueNombran(Repositorio.Fuentes("Application"), "MovilidadUrbana.Web.Infrastructure", "Microsoft.EntityFrameworkCore"), Is.Empty)
  Expected: <empty>
  But was:  < "Application/Localidades/LocalidadService.cs" >
```

Es un falso positivo: la regla no se rompió, y la prueba falla igual.

**EJ-N1.11 (AC, guía 1: ver [T-N1.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-2)).** En el caso las capas son proyectos, y la prueba mira otra cosa: el ensamblado compilado, que guarda los nombres de los ensamblados que el código usa. Hay una prueba por proyecto de capa; la del dominio, `El_dominio_solo_usa_la_biblioteca_base_de_NET` (`tests/EJ-N1.11.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs`), falla si Domain nombra un ensamblado que no empieza por `System`. Su código y su rojo están en [T-N1.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-2): en el paso 7 de su `SALIDA.md`, el dominio referencia `Contracts` y la usa en un archivo (`Atajo.cs`); `dotnet build` da `Build succeeded.` con `0 Error(s)`, y la prueba queda en rojo con `But was:  < "Tramos.Contracts" >`.

En el paso 9 la misma referencia queda en el `.csproj` sin que ningún archivo la use: compila, y la prueba **pasa**. El compilador sólo guarda en el ensamblado los nombres que el código usa, y la referencia sin uso no aparece; la muestra `dotnet list … reference`. La orden que abre el contenedor y las de cada falla están en la parte 4 de [T-N1.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-2), tomadas de `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/SALIDA.md`, revisión `aa7a889`; la del paso 7, dentro del contenedor, es `dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj`, después el archivo `Atajo.cs`, `dotnet build EJ-N1.11-Esqueleto.slnx` y `dotnet test tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj --no-build`.

**Lo que muestran los dos, juntos.** La misma métrica tiene dos instrumentos con puntos ciegos opuestos. La prueba por texto del laboratorio ve un nombre aunque nadie lo use, y hasta dentro de una cadena de texto (EJ-N5.14, pasos 2, 3 y 5); la prueba por ensamblado del caso no ve una referencia sin uso (EJ-N1.11, paso 9). En el caso, RNF-03 se verifica con las dos cosas: las pruebas de capa en cada integración y la lista de referencias de cada proyecto.

#### 5. Preguntas guía

- ¿Qué le falta a «el listado de tramos tiene que ser rápido» para que una medición pueda decir que no se cumple?
  *Pista:* el primer bloque de la parte 2 y la fila RNF-01 de la parte 4.
- ¿Por qué no se fija «80 % de cobertura» como métrica de mantenibilidad, si es fácil de medir?
  *Pista:* la cita de `TPL` en el segundo bloque de la parte 2.
- Alguien agrega en `Domain` un uso de un tipo de `Contracts`. ¿Quién lo frena en el caso? ¿Y en el laboratorio, con las capas como carpetas?
  *Pista:* el paso 7 de EJ-N1.11 y el paso 2 de EJ-N5.14, en la parte 4.
- ¿Qué referencia prohibida no ve la prueba de capa del caso, y con qué se la ve?
  *Pista:* el paso 9 de EJ-N1.11, en la parte 4.
- El equipo todavía no fijó el umbral del rendimiento. ¿Qué escribe en el plan de pruebas mientras tanto?
  *Pista:* el «qué no es» del primer bloque y la tabla de exclusiones del plan, en la parte 4 de [T-N5.7.1](#t-n5-7-1).
- ¿Cuándo no aplica? Pensá en una prueba de arquitectura sobre un programa sin capas.
  *Pista:* qué vigila la prueba, en el tercer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El sistema debe ser rápido» | Operación, percentil, umbral, condición y cómo se mide (RNF-01), con el umbral que fije la tarea 4 |
| «Cobertura de código ≥ 80 %» | Cada regla de negocio, de autorización y de trazabilidad con su prueba vista en rojo |
| «Las capas se respetan, compila» | Las pruebas de capa en verde en cada integración, y la lista de referencias revisada |
| Un umbral copiado de otro proyecto «para tener algo» | «Lo fija la tarea 4», y una exclusión en el plan hasta que lo fije |
| Una prueba de arquitectura que nunca se vio en rojo | Su falla provocada capturada (EJ-N5.14, pasos 2 y 3; EJ-N1.11, paso 7) |

**Antipatrones.**
- **El requisito-adjetivo.** «Rápido», «usable», «mantenible»: no se pueden incumplir.
- **Inventar el valor en la guía o en el código.** Los valores son de la tarea 4; un número sin fuente se vuelve un requisito que nadie firmó.
- **La cobertura como objetivo.** Se alcanza con pruebas que no afirman nada.
- **Confiar en el compilador.** Frena el ciclo, no la referencia prohibida sin ciclo.
- **La prueba que no se vio fallar.** Si nunca estuvo en rojo, no se sabe si mira lo que dice mirar.

**Puntos clave.**
- Un requisito no funcional verificable nombra qué se mide, cómo, en qué condición y contra qué umbral; el umbral del caso lo fija la tarea 4.
- La mantenibilidad del Plan de Trabajo se mide por regla y por dirección de dependencias, no por porcentaje de líneas.
- La prueba de arquitectura se ve en rojo antes de darla por buena, y se completa con la lista de referencias.

#### 7. Anexo

Plantilla comentada de la tabla de requisitos no funcionales, con las columnas de la plantilla de `SRS` y la pregunta de cada una:

| Columna | Pregunta que la completa |
| --- | --- |
| Id | ¿Cómo lo nombro para trazarlo desde el plan y desde las pruebas? `RNF-nn`, estable |
| Característica | ¿Qué calidad mide: rendimiento (eficiencia de desempeño), usabilidad, mantenibilidad u otra de las ocho de ISO/IEC 25010 que enumera `SRS`? |
| Enunciado | ¿Qué operación, qué magnitud con su unidad y en qué condición? |
| Umbral | ¿Qué valor decide «cumple»? ¿Quién lo fijó, y cuándo? Si todavía nadie: «lo fija la tarea 4» |
| Verificación | ¿Qué prueba, medición o informe lo comprueba, con qué orden y dónde queda su salida? |

La forma general de una prueba de arquitectura, según lo que mira (la plantilla comentada de la prueba de una capa del caso está en el anexo de [T-N1.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-2)):

| Qué mira | Lo ve | No lo ve | Ejemplo |
| --- | --- | --- | --- |
| El ensamblado compilado (`GetReferencedAssemblies`) | Toda capa que el código usa | La referencia que nadie usa | EJ-N1.11, pasos 7 y 9 |
| El texto del código fuente | El nombre, aunque no se use, también dentro de una cadena de texto (falso positivo) | Lo que no está escrito con ese nombre | EJ-N5.14, pasos 2, 3 y 5 |
| La lista de referencias de cada proyecto (`dotnet list … reference`) | La referencia, aunque nadie la use | El uso dentro de un mismo proyecto | EJ-N1.11, paso 9 |

**Lista de verificación.**
- [ ] Cada métrica de la tarea 4 tiene su fila, con enunciado y verificación.
- [ ] Ninguna celda de umbral tiene un número sin quién lo fijó; las vacías dicen «lo fija la tarea 4».
- [ ] La cobertura se cuenta por regla, no por líneas.
- [ ] Hay una prueba de arquitectura por capa, corre en cada integración y se la vio en rojo.
- [ ] La lista de referencias se revisa además de la prueba.

**Fuentes.**
- `SRS`: *Software Requirements Specification*, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/20-Analisis/SRS.md`, en el repositorio público https://github.com/hdcm-dev/Lab-Documentos, revisión `82b2fe1`; `TPL` y *Test-Guide* (ver [T-N5.7.1](#t-n5-7-1)).
- Lab-E2E.WebBlazor, repositorio público https://github.com/hdcm-dev/Lab-E2E.WebBlazor, en `1f02f40`: `tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs` y `docs/adr/0003-capas.md` (consultados el 2026-12-09).
- En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.14-Prueba-De-Arquitectura/` (`README.md` y `SALIDA.md`, corrida del 2026-12-09) y `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/` (`SALIDA.md` y `tests/`), revisión `aa7a889`; `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/`, para el listado de RNF-01.

<a id="u-n5-8"></a>
## U-N5.8 Prueba en CI y como verificación de la spec

Marca PPS: opcional (la parte de CI, condicionado: CI si se provee) · sin fuente en el Plan (la parte de la spec, que se aplica en la guía 5)

**De qué va.** Hasta aquí cada suite de pruebas se corrió por su lado (las unitarias del tramo con `dotnet test` en [T-N5.2.1](#t-n5-2-1), las que piden base con su `compose.yaml` en [U-N5.4](#u-n5-4)), y el complemento de Entorno puso las pruebas con base en un guion, `ci.sh`, que una máquina corre en cada PR (pull request, el pedido de integrar una rama) y cuyo código de salida dice verde o rojo ([U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)). Esta unidad decide para el caso **qué** corre ese paso de pruebas: cuáles suites entran, cuáles quedan afuera y cómo se separan sin tocar el guion. Y enseña a no aceptar una prueba, en especial una generada con IA, sin haberla visto en rojo.

**La spec, en una línea.** El título nombra una segunda parte, la prueba «como verificación de la spec»: una spec (especificación) es el documento con que el desarrollo guiado por especificaciones (SDD, la línea C) dice qué tiene que hacer una funcionalidad, con criterios que se pueden comprobar; trazar cada criterio a su prueba se hace en la guía 5, [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4), y aquí queda sólo su anuncio.

**Para quién.** Quien integra cambios en la rama común y quiere que la CI (integración continua) diga lo mismo que diría correr todas las pruebas a mano. En el Plan de Trabajo de la PPS le toca al perfil B, el referente de pruebas, y a quien arma la CI, el perfil A. Sirve al escenario E4, la demostración en otra computadora con contenedores desde cero; los escenarios E1 a E7 y los contextos C1 a C5 están definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). En la línea C (contexto C1), la segunda sección se aplica a cada prueba que genera el asistente.

**Qué deja.** Decidir qué suites corre el paso de pruebas de la CI y cuáles deja afuera; escribirlo en una solución de suites y en un archivo de Compose que se suma al guion de [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) sin cambiarlo; y ver ese paso en rojo por una regla rota a propósito, con el nombre de la prueba que la encontró. Se comprueba con la evaluación que pide el temario para esta unidad, «pipeline en rojo y en verde», reproduciendo las corridas de EJ-N5.12. Ejercita el punto 4 de la [definición de terminado](#t-n5-6-3) del Plan, «revisada (…), integrada, y el sistema levanta desde cero», y lo que pide su tarea 4: «pruebas en verde en cada integración».

**Qué hay que saber antes.**
- [U-N5.4](#u-n5-4) (esta guía): EJ-N5.8, sus pruebas con `[Category("Base")]`, su `compose.yaml` y la variable propia de las pruebas con base, `ConnectionStrings__TramosPruebas`.
- [T-N5.2.1](#t-n5-2-1) (esta guía): EJ-N5.7, la unitaria del tramo incompleto y la falla vista.
- [U-N5.3](#u-n5-3) (esta guía): por qué una prueba con base sin su variable queda ignorada (`Skipped`) y no en rojo.
- [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) (complemento de Entorno), con [T-N6.6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-1) (el guion `ci.sh`, su código de salida y la protección de la rama) y [T-N6.6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-2) (el workflow `ci.yml` y su filtro de rutas). El pipeline es de ese capítulo; éste decide qué corre en él.
- [T-N1.1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-1-2) (guía 1): qué es una solución y cómo nombra a sus proyectos.
- Para la parte de la spec, [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4) (guía 5), que se lee después.

**Ejemplo base: EJ-N5.12, las suites que corre la CI.** Atraviesa el capítulo: [T-N5.8.1](#t-n5-8-1) usa su solución de suites, su archivo de Compose y su corrida en verde; [T-N5.8.2](#t-n5-8-2), su rojo provocado.
- **Estado:** AC. La parte de CI está construida y corrida en el equipo el 2026-12-09: un verde, un rojo provocado y una corrida de sólo unitarias. La corrida en GitHub se captura con la publicación del repositorio de guías. La parte de la matriz (criterio de la spec → prueba), compartida con EJ-N8.9: está en EJ-N8.9 (AC, guía 5), corrido el 2026-12-09, y se presenta en [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4).
- **Qué demuestra:** que un solo paso de pruebas corre dos suites, las unitarias (sin base) y las que piden PostgreSQL con PostGIS; que las separa la categoría de NUnit, no el guion; y que una regla rota a propósito deja el paso en rojo con el nombre de la prueba que la encontró, mientras la otra suite sigue en verde.
- **Precondiciones:** Docker con Compose; no hace falta .NET en el equipo, porque compila y prueba el contenedor del SDK. Acceso a Docker Hub, a mcr.microsoft.com y a nuget.org la primera vez; unos 4 GB de memoria libres. El repositorio de guías entero: EJ-N5.12 no tiene código propio, nombra por su ruta los proyectos de pruebas de EJ-N5.7 y de EJ-N5.8 y usa el `ci.sh` de EJ-N6.15.
- **Resultado esperado:** sin cambios, 10 pruebas con base y 2 unitarias en verde, `CI: VERDE` y código 0; con la regla rota, `Un_tramo_sin_codigo_esta_incompleto` en rojo y la otra unitaria en verde, `CI: ROJO en el paso 4 (pruebas)` y código 4; sólo unitarias, 2 en verde y código 0.
- **Dónde:** `Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/` del repositorio de guías, con `README.md`, `EJ-N5.12-Suites-En-CI.slnx`, `compose.suites.yaml` y `SALIDA.md` (corridas del 2026-12-09 y del 2026-12-10).
- **Las corridas:** las que muestra este capítulo son las del 2026-12-10 (`SALIDA.md` §5), con EJ-N5.7 de dos pruebas ([T-N5.2.1](#t-n5-2-1)). Las del 2026-12-09 (§1 a §3) quedan en `SALIDA.md` como lo que pasó: EJ-N5.7 tenía entonces una tercera prueba, `Un_tramo_sin_codigo_no_tiene_ruta`, que pasaba siempre, y [T-N5.8.2](#t-n5-8-2) usa ese rojo para mostrar un falso verde.
- **Entorno de las salidas de este capítulo:** el de EJ-N6.15. Docker Engine 29.10.1 y Docker Compose v5.8.1; `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, que dice PostgreSQL 18.7 y PostGIS 3.7.0; `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; paquetes del `Directory.Packages.props` de la raíz: NUnit 4.3.2, NUnit3TestAdapter 5.0.0 y Microsoft.NET.Test.Sdk 17.14.0. Desde aquí se dice «el entorno de EJ-N5.12».

```mermaid
flowchart LR
  subgraph SOL["EJ-N5.12-Suites-En-CI.slnx"]
    U["unitarias<br/>EJ-N5.7<br/>sin categoría"]
    B["con base<br/>EJ-N5.8<br/>Category Base"]
  end
  E["E2E<br/>EJ-N5.11<br/>Category E2E"]
  T["variante Testcontainers<br/>Category Testcontainers"]
  F{"filtro del paso 4<br/>Category!=E2E y Category!=Testcontainers"}
  U --> F
  B --> F
  T -. "afuera" .-> F
  E -. "no está en la solución;<br/>el filtro la dejaría afuera" .-> F
  F --> P4["ci.sh, paso 4<br/>dotnet test"]
  P4 --> X{"código de salida"}
  X -->|"0"| V["verde"]
  X -->|"4"| R["rojo, con el nombre<br/>de la prueba"]
```

**Temas.** [T-N5.8.1 Suites en el pipeline](#t-n5-8-1) · [T-N5.8.2 Pruebas generadas con IA](#t-n5-8-2)

<a id="t-n5-8-1"></a>
### T-N5.8.1 Suites en el pipeline

Marca PPS: opcional (condicionado: CI si se provee) · Escenarios: E4 · Ejemplos: EJ-N5.12 (AC, parte de CI corrida; ver la apertura); EJ-N6.15 (AC, complemento de Entorno: ver [T-N6.6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-1)); EJ-N6.13 (E, complemento de Entorno: ver [T-N6.6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-2)), de contraste

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir qué suites de pruebas corre la CI en cada integración y cuáles deja afuera, a separarlas por categoría sin tocar el código de las pruebas ni el guion de la CI, y a leer en la salida que cada suite corrió de verdad y no se salteó.

**Qué se necesita.** Las pruebas de EJ-N5.7 ([T-N5.2.1](#t-n5-2-1)) y de EJ-N5.8 ([U-N5.4](#u-n5-4)), y el guion `ci.sh` de EJ-N6.15 ([T-N6.6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-1)).

La CI de [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) corre, en cada PR, las pruebas de una sola solución: la de EJ-N5.8. Las unitarias del tramo, que son las más baratas, no estaban. Esta sección suma las dos suites en un solo paso de pruebas y deja escrito, con un filtro de categorías, qué no corre ahí y por qué: las de navegador y la variante que levanta su propia base. No escribe otro pipeline: usa el mismo guion, con un archivo de Compose más. Lo que gana el lector es una regla para decidir, con cada prueba nueva, si entra al paso de la CI, y una forma de comprobar en la salida que entró.

#### 2. Definición

**¿Cómo sé que cada integración deja las pruebas en verde sin correrlas a mano?**

**Respuesta: porque el paso de pruebas de la CI corre, en cada integración, todas las suites que pueden correr ahí, y su código de salida pone el cambio en verde o en rojo.**

Una **suite** es un conjunto de pruebas que se corre junto porque necesita lo mismo: las unitarias no necesitan nada; las de base, PostgreSQL con PostGIS levantado; las de punta a punta (E2E), un navegador y el sistema entero. La guía 2 es dueña de qué suites corren en cada integración y de cómo se separan; dónde está escrito el pipeline y cuándo corre es del complemento de Entorno. Resuelve el «verde» que no dice nada: si la CI corre una sola suite, un cambio que rompe una regla de otra suite entra a `main` en verde. **Qué no es:** no es el pipeline ni el workflow, que dicen cuándo corre y en qué máquina ([U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)); tampoco es correr «todo lo que haya»: una suite que pide lo que la máquina de la CI no tiene (un navegador, el socket de Docker) falla por el entorno, no por el código, o se saltea sin avisar. Y no es la protección de la rama, que es lo que convierte el rojo en un bloqueo del merge ([T-N6.6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-1)): la guía E2E de Lab-Documentos lo dice así: «Que la CI corra no impide nada por sí solo» (`Beginner-Guide.md` §8.4).

**¿Cómo le digo al paso de pruebas qué dejar afuera, sin borrar pruebas ni cambiar el guion?**

**Respuesta: con una categoría en cada prueba que pide algo especial, y un filtro por categoría en el paso.**

En NUnit, `[Category("…")]` le pone un rótulo a una prueba o a una clase entera: «`CategoryAttribute` provides a way to group tests into categories», y las categorías sirven «to include or exclude specific groups of tests when running from the command line» (documentación de NUnit, *Category*). `dotnet test --filter` elige por ese rótulo: para NUnit admite la propiedad `Category`, los operadores `=` y `!=`, y `&` para «y» (Microsoft Learn, *Run selected unit tests*). El criterio de esta guía: **la prueba que no pide nada no lleva categoría; la que pide algo, sí**, una por lo que pide (`Base`, `E2E`, `Testcontainers`). Así una unitaria nueva entra sola al paso de la CI, y lo que hay que acordarse de rotular es lo caro. El filtro de EJ-N5.12 es `Category!=E2E&Category!=Testcontainers`: corre las que no tienen categoría y las de `Base`, y deja afuera las otras dos. Resuelve que la decisión de qué corre quede escrita en un solo lugar, y que el código de las pruebas no cambie según dónde se corre. **Qué no es:** no es ignorar una prueba (`[Ignore]`, `Assert.Ignore`): la prueba ignorada se cuenta como `Skipped` en cada corrida, y la que el filtro deja afuera ni siquiera se descubre. Tampoco es la única forma de separar: el laboratorio Lab-E2E separa por **proyecto**, un `dotnet test` por proyecto de pruebas en su `ci.yml` (EJ-N6.13, parte 4). Las dos sirven; la categoría permite que un mismo proyecto tenga pruebas de dos suites, como EJ-N5.8 con su variante de Testcontainers.

Tres términos de apoyo. **Suite:** el conjunto de pruebas que se corre junto porque necesita lo mismo. **Categoría:** el rótulo de NUnit que agrupa pruebas para elegirlas o dejarlas afuera. **Filtro de pruebas:** la expresión que recibe `dotnet test --filter` (o su propiedad de MSBuild, `VSTestTestCaseFilter`) para correr sólo las pruebas que cumplen la condición. **MSBuild**, que aparece en la parte 4, es el motor que compila y prueba los proyectos detrás de `dotnet build` y `dotnet test`.

El artefacto de esta sección, un paso de pruebas que corre las suites del caso y deja afuera lo que no puede correr ahí, es el que necesita la sección siguiente: antes de sumar a esa suite una prueba que no escribiste vos, ¿cómo sabés que protege algo? ([T-N5.8.2](#t-n5-8-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | La demostración desde cero, aplicada a cada integración: el paso de pruebas levanta una base nueva y corre las dos suites, sin pasos a mano, en una máquina que nunca tuvo el sistema | C3: en el compromiso (las 60 horas mínimas) la CI es opcional y el Plan pide «pruebas locales» mientras el entorno de CI esté «a confirmar»; el mismo guion, con las mismas variables, corre en el equipo antes de integrar. En los Bloques 1 y 2, las pruebas de las demás cuentas (EJ-N5.13, [T-N5.4.2](#t-n5-4-2)) también llevan `Base`, pero piden otra base: las cuentas de técnico y de consulta, la capa y la regla de EJ-N9.5, y dos variables más (`ConnectionStrings__TramosPruebasTecnico` y `ConnectionStrings__TramosPruebasConsulta`). No entran al paso de EJ-N5.12 con sólo sumar su proyecto a la solución: sin esas variables quedan `Skipped`, y contra la base de EJ-N5.8, que no tiene la regla de la provincia, el rojo sería del entorno. Para la CI piden un paso propio con su `compose.yaml`, o una base que ya traiga lo de los Bloques |
| E1, E2 | No aplica como escenario propio: la suite corre las pruebas del alta del tramo y del bacheo, que son de [T-N5.2.1](#t-n5-2-1) y de [U-N5.4](#u-n5-4) | — |
| E3 | No aplica: la edición desde QGIS se prueba por SQL en [T-N5.4.2](#t-n5-4-2); aquí sólo corre, con `Base` | — |
| E5, E6 | No aplica: la app de campo es de la guía 7 | C2 (criterio de esta guía): las pruebas de los ViewModel del cliente móvil son unitarias y entrarían sin categoría; las de Appium, la herramienta que maneja la app desde afuera, como una persona, piden un emulador y llevarían la suya ([T-N5.5.3](#t-n5-5-3)) |
| E7 | No aplica como escenario del tema: la rutina de ramas y PR, con el check obligatorio, es de [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) | — |

En C1 hay diferencia. En la línea B, las suites corren las pruebas que salen de la historia y de la tarea 8 del Plan ([U-N5.6](#u-n5-6)). En la línea C, el mismo paso corre además las pruebas trazadas a los criterios de la spec, y cada prueba generada entra después de verla en rojo ([T-N5.8.2](#t-n5-8-2)); la matriz que dice qué criterio cubre cada prueba es de [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4).

#### 4. Ejemplos concretos

El paso del caso conducido es el cierre del compromiso (incremento I5, E4) aplicado a cada integración. Entran las dos suites que ya existen, la de EJ-N5.7 y la de EJ-N5.8, y el guion de EJ-N6.15; sale un paso de pruebas que corre las dos en cada cambio y una salida donde se lee qué corrió.

**EJ-N5.12 (ver la apertura).** Esta sección usa sus dos archivos y sus corridas 1 y 3.

**Los dos archivos que se escriben a mano.** No hay código de pruebas nuevo. La solución de las suites nombra los dos proyectos de pruebas por su ruta, sin copiarlos:

`Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx`

```xml
<!--
  EJ-N5.12 · Las suites que corre la CI. Sólo nombra proyectos de pruebas de otros ejemplos, por ruta relativa: no hay
  código aquí. Las rutas valen desde esta carpeta y desde la de EJ-N5.8, que está al lado (ver compose.suites.yaml).
-->
<Solution>
  <Folder Name="/unitarias/">
    <!-- Sin categoría: no piden base ni navegador. -->
    <Project Path="../EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj" />
  </Folder>
  <Folder Name="/con-base/">
    <!-- [Category("Base")]: piden PostgreSQL con PostGIS y leen ConnectionStrings__TramosPruebas. -->
    <Project Path="../EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj" />
  </Folder>
</Solution>
```

El guion de [T-N6.6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-1) prueba una solución con nombre fijo, la de EJ-N5.8, y acepta la variable `COMPOSE_FILE`: los archivos de Compose que usa, separados por «:», relativos a la carpeta de EJ-N5.8. EJ-N5.12 no cambia el guion: le suma un archivo de Compose que modifica sólo el servicio `pruebas`.

`Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/compose.suites.yaml`

```yaml
# EJ-N5.12 · Qué suites corre la CI y cuáles deja afuera. Es un archivo de Compose que se suma al de EJ-N5.8: no es un
# pipeline propio. Los pasos (base nueva, restaurar, compilar, probar, bajar todo) son los de
# Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh, que se corre así, desde la raíz del repositorio:
#
#   COMPOSE_FILE=compose.yaml:../EJ-N5.12-Suites-En-CI/compose.suites.yaml bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
#
# (COMPOSE_FILE lleva las rutas relativas a la carpeta de EJ-N5.8, como dice ci.sh.)
# Este archivo cambia sólo dos cosas del servicio «pruebas»; lo demás queda como en el compose.yaml de EJ-N5.8.

services:
  pruebas:
    volumes:
      # 1. Qué proyectos: ci.sh prueba la solución de EJ-N5.8 por su nombre. En ese lugar, y sólo dentro del contenedor,
      #    se pone la solución de las suites (unitarias + con base). En el disco no cambia nada.
      - ../EJ-N5.12-Suites-En-CI/EJ-N5.12-Suites-En-CI.slnx:/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx:ro
    environment:
      # 2. Qué categorías NO corren en este paso. Es el filtro de «dotnet test --filter», como propiedad de MSBuild
      #    (MSBuild lee las variables de entorno como propiedades).
      #    - E2E: piden un navegador; van en otro paso.
      #    - Testcontainers: la variante que levanta su propia base desde la prueba; pide el socket de Docker.
      #    Las unitarias (sin categoría) y las de [Category("Base")] corren.
      VSTestTestCaseFilter: "Category!=E2E&Category!=Testcontainers"
```

Dos cosas de este archivo necesitan una línea cada una. La primera: Compose puede montar un archivo del equipo en el lugar de otro, sólo dentro del contenedor; así el guion encuentra, con el nombre que busca, la solución de las suites. La segunda: el guion corre `dotnet test` sin `--filter`, y el filtro le llega como variable de entorno. `VSTestTestCaseFilter` es la propiedad de MSBuild que el paso de pruebas usa como su filtro (en el repositorio de la plataforma de pruebas, `Microsoft.TestPlatform.targets` la pasa como `VSTestTestCaseFilter="$(VSTestTestCaseFilter)"`), y MSBuild toma las variables de entorno como propiedades: «All environment variables that are valid MSBuild property names are available to the MSBuild project file as properties» (Microsoft Learn, *Use environment variables in a build*). Que el filtro llegó se ve en la salida, más abajo.

**La corrida en verde.** Desde la raíz del repositorio:

```bash
COMPOSE_FILE=compose.yaml:../EJ-N5.12-Suites-En-CI/compose.suites.yaml \
  bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
echo $?
```

El tramo del paso 4 (la salida completa, con los pasos 0 a 5, está en `SALIDA.md` §5a):

```text
==> 4. Correr las pruebas contra la base
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 10 NUnit test cases using Current Discovery mode, Non-Explicit run
…
Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 5.1718 Seconds
Test run for /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.7.Tramos.Domain.UnitTests/debug/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [172 ms]
  Passed Un_tramo_sin_codigo_esta_incompleto [< 1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 0.7635 Seconds
CI: VERDE
```

Y el último renglón, después del paso 5, es `0`. Qué leer en esta salida:
- **Dos suites, dos `Test run for`.** Corrió el proyecto con base (`Total tests: 10`) y el unitario (`Total tests: 2`). En el paso 3, la compilación muestra los seis proyectos: los dos de pruebas y los cuatro que referencian.
- **El filtro llegó.** `Running selected tests` y `discovered 10 of 10`. La misma suite, en la salida de EJ-N6.15, sin el filtro, dice `Running all tests in …`, `discovered 10 of 11` y muestra la variante de Testcontainers como `Skipped`. Con el filtro, esa variante no se descubre: no aparece ni como salteada.
- **Nada salteado.** Ninguna línea `Skipped`. Si la variable `ConnectionStrings__TramosPruebas` no llegara, las 10 de base quedarían `Skipped` y el paso podría terminar sin rojo ([U-N5.3](#u-n5-3)): por eso se leen los totales, no sólo `CI: VERDE`.

**Sólo las unitarias, sin base.** La misma solución sirve para la corrida más barata, la que un integrante hace antes de cada commit. Desde la raíz del repositorio, en el contenedor del SDK:

```bash
docker run --rm -v "$PWD":/repo:ro -w /repo/Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  dotnet test EJ-N5.12-Suites-En-CI.slnx --filter "Category!=Base&Category!=E2E&Category!=Testcontainers" \
    --artifacts-path /tmp/artefactos
echo $?
```

El tramo que importa (la salida completa está en `SALIDA.md` §5c):

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 4 ms - Tramos.Domain.UnitTests.dll (net10.0)
…
No test matches the given testcase filter `Category!=Base&Category!=E2E&Category!=Testcontainers` in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll

0
```

En el proyecto con base ninguna prueba coincide con el filtro; en el unitario, 2 en verde. Los dos proyectos se prueban en paralelo, y el orden de sus líneas cambia de una corrida a otra. El filtro con `Base` agregado es el de la CI más una exclusión: las suites son las mismas, y lo que cambia es cuántas corren.

**La suite E2E.** EJ-N5.11 ([T-N5.5.1](#t-n5-5-1)) tiene su prueba de navegador con `[Category("E2E")]`, pero su proyecto no está en la solución de las suites: necesita el sistema levantado y el navegador, que este paso no tiene. Si se sumara, el filtro la dejaría afuera, y una corrida lo muestra: con una solución que suma el proyecto de EJ-N5.11, sin base ni navegador y con el filtro de arriba, `dotnet test` dice `No test matches the given testcase filter `Category!=Base&Category!=E2E&Category!=Testcontainers` in /tmp/artefactos/bin/EJ-N5.11.Tramos.E2E/debug/Tramos.E2E.dll` y sale con 0, aunque el proyecto tiene una prueba, `ElTramoGuardadoSigueEnLaConsulta` (`SALIDA.md` §6). Su lugar es otro paso, o un trabajo aparte, como en EJ-N6.13.

**EJ-N6.13 (E, contraste).** El `ci.yml` de Lab-E2E.WebBlazor, repositorio público, en la revisión `1f02f40` (el paso de abajo es igual en `59399ba`), separa las suites por proyecto y por paso: un paso «Pruebas unitarias», otro «Pruebas de la API», otro para los ViewModel de Android, y las E2E en un trabajo que depende del primero. El paso de las unitarias:

```yaml
      - name: Pruebas unitarias
        # Las reglas de dominio se verifican acá, en milisegundos y sin navegador. Si una regla
        # está rota, la corrida termina antes de gastar un runner con las E2E.
        run: >-
          dotnet test tests/MovilidadUrbana.UnitTests
          --configuration Release --no-build
          --logger "trx;LogFileName=unitarias.trx" --results-directory resultados
```

Qué se buscó para decir que no separa por categoría en la CI: en las revisiones `59399ba` y `1f02f40`, `git grep 'filter'` en `.github/workflows/ci.yml` no devuelve nada, y sus cuatro `dotnet test` nombran un proyecto cada uno (líneas 65, 73, 80 y 97; el de la 97 sólo lista las E2E, con `--list-tests`). Las E2E corren en otro workflow, `e2e.yml`, que `ci.yml` llama con `uses:` (línea 104). En la revisión `1f02f40`, `git grep -n -iE 'filter|Category|LLM|Capturas'` sobre los seis workflows de `.github/workflows/` da una sola línea, la 297 de `e2e.yml`: un `.filter(` de JavaScript sobre los archivos `.trx`, no un filtro de pruebas. Las pruebas de ese repositorio usan categorías en dos casos, `LLM` y `Capturas` (`git grep -nE 'Category|TestCategory|Trait\('` sobre `*.cs`, revisión `1f02f40`), para correrlas a mano con `--filter`, no en la CI. Qué mirar: allí agregar una prueba a un proyecto existente la mete en el paso de ese proyecto; aquí, agregar una prueba sin categoría la mete en el paso de la CI, y una con `Base`, también.

#### 5. Preguntas guía

- Sumás al repositorio una unitaria nueva del bacheo, en un proyecto de pruebas nuevo, sin categoría. ¿Corre en la CI de EJ-N5.12? ¿Qué archivo tenés que tocar para que corra, y cuál no hace falta tocar?
  *Pista:* qué decide cada uno de los dos archivos de EJ-N5.12, en la parte 4.
- La CI de un compañero dice `CI: VERDE` y código 0, pero en el paso 4 aparece `Skipped: 10`. ¿Qué no se probó, y qué faltó en el entorno?
  *Pista:* «Nada salteado», en la parte 4, y el «verde que no corrió» de [U-N5.3](#u-n5-3).
- ¿Cómo comprobás, sólo con la salida, que el filtro de categorías llegó al paso de pruebas?
  *Pista:* las dos líneas que cambian entre la salida de EJ-N5.12 y la de EJ-N6.15, en «El filtro llegó».
- El guion de EJ-N6.15 prueba una solución con nombre fijo, y EJ-N5.12 pone la suya en ese lugar. Si pudieras cambiar el guion, ¿qué dos variables le agregarías para no necesitar ese montaje?
  *Pista:* las dos cosas que cambia `compose.suites.yaml` y las variables opcionales que el guion ya acepta ([T-N6.6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-1)).
- En GitHub, el `ci.yml` de EJ-N6.15 corre sólo si el cambio toca alguna de las rutas de su filtro `paths`. ¿Correría con un cambio sólo en el `Tramo.cs` de EJ-N3.16, que es el que rompe la unitaria de EJ-N5.7? ¿Qué rutas habría que sumar?
  *Pista:* la lista de `paths` y la regla «If at least one path matches…» de [T-N6.6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-2), y la tabla «De dónde sale cada pieza» del `README.md` de EJ-N5.12.
- ¿Cuándo no aplica? Cuando no hay CI: en el compromiso, con «pruebas locales», el mismo guion con las mismas variables se corre en el equipo antes de integrar. Y no aplica a una suite que pide lo que la máquina no tiene: va en su propio paso.
  *Pista:* la fila E4 de la parte 3 y el segundo bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La CI corre sólo las pruebas con base; las unitarias se corren «cuando alguien se acuerda» | Un paso corre las dos suites; las unitarias entran solas porque no llevan categoría |
| Para dejar afuera las E2E, se les pone `[Ignore]` o se borran de la solución | Llevan `[Category("E2E")]` y el paso las filtra; siguen compilando y se corren en su propio paso |
| El filtro está escrito a mano en cada lugar donde se corren las pruebas, cada vez distinto | El filtro está en un solo archivo, con un comentario que dice por qué queda afuera cada categoría |
| Se lee `CI: VERDE` y nada más | Se leen los totales de cada `Test run for`: cuántas corrieron, cuántas pasaron y ninguna `Skipped` |
| La suite que corre y el filtro de rutas del workflow no coinciden: un cambio en una dependencia de las pruebas no dispara la CI | Cada carpeta de la que dependen las suites está en `paths` |

**Antipatrones.**
- *La categoría al revés.* Rotular las unitarias (`Category=Unit`) y correr «sólo `Unit`»: la prueba nueva que alguien olvida rotular queda afuera sin aviso. Lo que se rotula es lo caro.
- *El verde por omisión.* Una suite que se saltea entera (falta la variable, falta el servicio) deja el paso sin rojo. Si una suite tiene que correr, su ausencia se tiene que ver.
- *Todo en un paso, aunque no se pueda.* Sumar las E2E al paso sin navegador: el rojo dice «no encuentro el navegador», no «se rompió la regla».
- *Una categoría para dos bases distintas.* `Base` dice que la prueba pide una base, no cuál. Las de EJ-N5.13 llevan `Base` y piden las cuentas y la regla de los Bloques: sumadas al paso de EJ-N5.12, sin sus variables quedarían `Skipped`, el verde por omisión de arriba. La categoría separa lo que el paso puede correr; la solución y el Compose dicen contra qué base.

**Puntos clave.**
- La guía 2 decide qué corre; el complemento de Entorno, dónde está escrito y cuándo corre.
- La prueba que no pide nada no lleva categoría; la que pide base, navegador o Docker, sí.
- El filtro deja afuera lo que el paso no puede correr, y se ve en la salida: `Running selected tests`.
- Un verde se lee con sus totales.

#### 7. Anexo

**El archivo de las suites, comentado.** El artefacto de esta sección es `compose.suites.yaml` con su solución de suites. Cada campo, con la pregunta que lo completa:

| Campo | Pregunta que lo completa | En EJ-N5.12 |
| --- | --- | --- |
| La solución de las suites (`.slnx`) | ¿Qué proyectos de pruebas corren en este paso? | El de EJ-N5.7 (unitarias) y el de EJ-N5.8 (con base), por ruta relativa |
| Las carpetas de la solución | ¿A qué suite pertenece cada proyecto, para quien lo lee? | `/unitarias/` y `/con-base/` |
| `services.pruebas.volumes` | ¿Dónde busca la solución el guion, y cómo se la doy sin cambiarlo? | En el lugar de la solución de EJ-N5.8, sólo dentro del contenedor |
| `VSTestTestCaseFilter` | ¿Qué categorías no corren en este paso, y por qué? | `Category!=E2E&Category!=Testcontainers`: piden un navegador y el socket de Docker |
| `COMPOSE_FILE` (al correr) | ¿Qué archivos de Compose usa el guion, en qué orden? | `compose.yaml` de EJ-N5.8 y, después, `compose.suites.yaml` |

**Lista de verificación.**
- [ ] Cada proyecto de pruebas que tiene que correr en la CI está en la solución de las suites.
- [ ] Toda prueba que pide algo más que el SDK lleva su categoría; las unitarias, ninguna.
- [ ] El filtro deja afuera sólo lo que el paso no puede correr, y cada exclusión tiene su motivo escrito.
- [ ] La salida dice `Running selected tests`, y cada `Test run for` tiene sus totales sin `Skipped`.
- [ ] La corrida en rojo provocado nombra la prueba que falla ([T-N5.8.2](#t-n5-8-2)).
- [ ] El filtro `paths` del workflow incluye las carpetas de las que dependen las suites.

**Fuentes.** EJ-N5.12, `Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/` del repositorio de guías (`README.md`, `EJ-N5.12-Suites-En-CI.slnx`, `compose.suites.yaml` y `SALIDA.md` §1, §3, §5 y §6); EJ-N6.15, `Ejemplos/Complementos/Entorno/EJ-N6.15/` (`ci.sh`, `ci.yml` y `SALIDA.md` §1); EJ-N5.8, `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/` (`compose.yaml` y `tests/…/BaseDeLaPrueba.cs`); EJ-N5.11, `Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/AltaDelTramoTests.cs`. Lab-E2E.WebBlazor, repositorio público ([github.com/hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor)), revisiones `59399ba` y `1f02f40`: `.github/workflows/ci.yml`. Lab-Documentos, repositorio público ([github.com/hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos)), revisión `82b2fe1`: `Guides/Testing/Lab-E2E.WebBlazor-Guides/E2E-Guide/Beginner-Guide.md` §8.3 y §8.4. Consultadas el 2026-12-09: [Microsoft Learn, *Run selected unit tests*](https://learn.microsoft.com/en-us/dotnet/core/testing/selective-unit-tests) (actualizada el 2026-11-06); [NUnit, *Category*](https://docs.nunit.org/articles/nunit/writing-tests/attributes/category.html); [Microsoft Learn, *Use environment variables in a build*](https://learn.microsoft.com/visualstudio/msbuild/how-to-use-environment-variables-in-a-build); [microsoft/vstest, `src/Microsoft.TestPlatform.Build/Microsoft.TestPlatform.targets`, revisión `7ab575f`](https://github.com/microsoft/vstest/blob/7ab575f499a19faa2b96fcaa2610c7e38cd29eca/src/Microsoft.TestPlatform.Build/Microsoft.TestPlatform.targets#L54) (líneas 54 y 91).

<a id="t-n5-8-2"></a>
### T-N5.8.2 Pruebas generadas con IA

Marca PPS: opcional (condicionado: CI si se provee) · sin fuente en el Plan (en la línea C, donde se aplica a cada prueba generada) · Escenarios: E4 · Ejemplos: EJ-N5.12 (ver la apertura; aquí, su rojo provocado)

#### 1. Resumen ejecutivo

**Qué se aprende.** A no aceptar una prueba que no escribiste vos, en especial una generada con un asistente de IA, sin haberla visto en rojo por la razón que dice su nombre; y a hacerlo con un procedimiento corto: romper a propósito la regla que la prueba dice proteger, correr la suite, leer el rojo, volver al verde.

**Qué se necesita.** La suite en el paso de la CI ([T-N5.8.1](#t-n5-8-1)) y la falla vista de [T-N5.2.1](#t-n5-2-1).

Un asistente de IA escribe pruebas rápido, y una prueba en verde se ve igual venga de donde venga. Lo que no se ve en el verde es si la prueba protege algo: una prueba que nunca falla, por ejemplo porque compara el resultado con lo que el código ya devuelve, o porque no comprueba nada, pasa en cada corrida y no detiene ningún error. Esta sección toma la regla de la guía, «escribir, ver en rojo, corregir», y la vuelve condición de entrada para toda prueba generada. El ejemplo es el rojo provocado de EJ-N5.12: una línea cambiada en la regla del tramo, una prueba en rojo con su nombre, y el resto de la suite en verde.

#### 2. Definición

**Pregunta: la de [T-N5.8.1](#t-n5-8-1)**, ¿cómo sé que cada integración deja las pruebas en verde sin correrlas a mano?, ahora sobre una prueba que no escribiste vos: ¿ese verde dice algo?

**Respuesta: una prueba generada con IA entra a la suite sólo después de haberla visto fallar cuando se rompe, a propósito, la regla que dice proteger, y volver al verde cuando se repone.**

Es **criterio de esta guía**, el mismo que la guía aplica a toda prueba ([T-N5.2.1](#t-n5-2-1): se le cree al verde «viéndola en rojo una vez»), con una diferencia de origen: la prueba que se escribe antes que el código, como en la línea C ([U-N8.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3)), nace en rojo; la que se escribe con el código, como en la línea B, o la que genera un asistente sobre código que ya funciona, si pasa, nace en verde, y el rojo hay que provocarlo. El temario de SDD que la guía 5 sigue pone la generación de pruebas dentro de «Testing asistido por IA»; esta sección dice con qué condición se acepta lo que se genera. Resuelve el falso verde: la prueba que pasa porque no puede fallar. **Qué no es:** no es desconfiar de la IA para escribir pruebas, ni prohibirla: la condición es la misma para cualquier prueba ajena. No es revisar el código de la prueba a ojo, que no muestra si la aserción mira lo que el nombre dice. Tampoco es medir cobertura: una prueba que recorre la regla sin comprobar su salida suma cobertura y no falla nunca. Y no es la matriz criterio → prueba de la spec, que dice **qué** criterio cubre cada prueba ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)); esta sección dice si la prueba, una vez trazada, lo comprueba.

Dos términos de apoyo. **Rojo provocado:** la falla que se causa a propósito, con un cambio chico en el código bajo prueba, para ver que la prueba la detecta. **Falso verde:** una prueba que pasa aunque la regla que dice proteger esté rota.

El artefacto de esta sección es la prueba aceptada con su rojo registrado: el cambio que la puso en rojo y el mensaje que dio. En la línea C, la guía 5 lo usa para cada fila de la matriz.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | Lo que corre la CI en la demostración desde cero son pruebas que se vieron fallar: un verde en otra computadora significa algo | C1: en B, la prueba se escribe con el código y el rojo se provoca ([T-N5.2.1](#t-n5-2-1)); en C, la prueba escrita antes que el código nace en rojo ([U-N8.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3)), y la que genera el asistente sobre código que ya anda nace en verde: el rojo se provoca antes de aceptarla. C3: igual en el compromiso y en los Bloques |
| E1 a E3, E5 a E7 | No aplica como escenario propio: el procedimiento vale para la prueba de cualquier escenario, y cada escenario tiene su sección de pruebas en esta guía | — |

#### 4. Ejemplos concretos

El paso del caso conducido es el de [T-N5.8.1](#t-n5-8-1), con una pregunta más: antes de aceptar una prueba en la suite, ¿la vimos en rojo? Entra la suite en verde; sale la misma suite con el rojo de cada prueba registrado.

**EJ-N5.12, el rojo provocado (corrida 5b; ver la apertura).** Demuestra el procedimiento sobre la unitaria `Un_tramo_sin_codigo_esta_incompleto` de EJ-N5.7. No corre ningún modelo de IA: el procedimiento es el mismo venga la prueba de donde venga, y lo que cambia con una prueba generada es que no se puede saltear.

**Paso 1: romper la regla que la prueba dice proteger.** La prueba dice «un tramo sin código está incompleto». La regla vive en el `Tramo` del dominio (EJ-N3.16), que es el que usan las unitarias de EJ-N5.7. Se cambia una línea en el árbol de trabajo, sin commit (el paso 4 la repone):

```diff
--- a/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
+++ b/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
@@ -25,7 +25,7 @@
 
     public decimal LongitudKm => ProgresivaDestinoKm - ProgresivaOrigenKm;
 
-    public bool EstaIncompleto => Codigo is null;
+    public bool EstaIncompleto => false;
 
     /// <summary>
     /// La progresiva más grande que admite el diccionario de datos v1: precisión 9,3, es decir, hasta
```

Desde la raíz del repositorio, la orden que hace ese cambio es la que usó [T-N5.2.1](#t-n5-2-1):

```bash
sed -i 's/public bool EstaIncompleto => Codigo is null;/public bool EstaIncompleto => false;/' \
  Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
```

El cambio compila: el rojo, si aparece, no lo pone el compilador.

**Paso 2: correr la misma suite, con la misma orden.**

```bash
COMPOSE_FILE=compose.yaml:../EJ-N5.12-Suites-En-CI/compose.suites.yaml \
  bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
echo $?
```

El tramo de la suite unitaria (la salida completa está en `SALIDA.md` §5b; la corrida se hizo sobre una copia del repositorio, con las mismas rutas y órdenes):

```text
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [4 ms]
  Failed Un_tramo_sin_codigo_esta_incompleto [18 ms]
  Error Message:
     Assert.That(tramo.EstaIncompleto, Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19
…
Total tests: 2
     Passed: 1
     Failed: 1
Test Run Failed.
 Total time: 0.5247 Seconds
CI: ROJO en el paso 4 (pruebas)
```

Y el último renglón, después del paso 5, es `4`.

**Paso 3: leer el rojo.** Tres preguntas, y las tres tienen respuesta en la salida:
- *¿Falla la prueba que dice proteger esa regla?* Sí: `Un_tramo_sin_codigo_esta_incompleto`, y sólo ésa.
- *¿Falla por la razón de su nombre?* Sí: `Expected: True` y `But was: False` sobre `tramo.EstaIncompleto`. No es una excepción ni un error de compilación.
- *¿El resto de la suite sigue en verde?* Sí, y cada verde se lee. Las 10 con base (`Total tests: 10`, `Passed: 10`) no usan el `Domain` de EJ-N3.16. `Un_tramo_con_codigo_no_esta_incompleto` mira el otro lado de la regla: con código, la regla rota da lo mismo que la buena. En la primera corrida (`SALIDA.md` §2), EJ-N5.7 tenía una tercera prueba, `Un_tramo_sin_codigo_no_tiene_ruta`, y siguió en verde con la regla rota por otra razón: no miraba la regla, nunca se la había visto en rojo y pasaba siempre. Era un falso verde real, en la misma suite, y por eso salió de EJ-N5.7 ([T-N5.2.1](#t-n5-2-1)). La falla dice qué suite la encontró.

El paso 4 terminó en rojo, `ci.sh` dijo `CI: ROJO en el paso 4 (pruebas)` y salió con 4: con la protección de la rama de [T-N6.6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-1), ese código bloquearía el merge. En GitHub, SIN VERIFICAR: se captura con la publicación del repositorio.

**Paso 4: volver al verde.**

```bash
git restore Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
```

El árbol queda como en la corrida 5a (`SALIDA.md` §5a), la del verde de [T-N5.8.1](#t-n5-8-1): 10 con base, 2 unitarias, `CI: VERDE` y `0`. La orden del paso 2 es la que lo comprueba; después del `git restore` no se hizo una corrida aparte.

**Qué se registra al aceptar la prueba.** El cambio que la puso en rojo (el `diff` del paso 1), el mensaje (`Expected: True`, `But was: False`) y la fecha. Si la prueba la generó un asistente, también la herramienta, el modelo y su versión, porque la generación no es determinista: la misma pregunta puede dar otra prueba mañana. El cambio, el mensaje y la fecha van en la celda «Vista en rojo» de la plantilla del caso de prueba de esta guía ([T-N5.6.1](#t-n5-6-1)); quién la escribió y, si fue un asistente, la herramienta, el modelo y la versión, en la celda «Origen».

#### 5. Preguntas guía

- En la primera corrida con la regla rota (`SALIDA.md` §2), `Un_tramo_sin_codigo_no_tiene_ruta` siguió en verde. Si un asistente te la hubiera propuesto para la regla del tramo incompleto, ¿la aceptarías? ¿Qué regla protege, si protege alguna?
  *Pista:* la tercera pregunta del paso 3, y la parte 2 de [T-N5.2.1](#t-n5-2-1): «¿Cómo sé que mi prueba prueba algo?».
- Un asistente te propone esta prueba para la regla del tramo incompleto: `Assert.That(tramo.EstaIncompleto, Is.EqualTo(tramo.EstaIncompleto))`. (ILUSTRATIVO: no se corrió; es un caso para pensar). Si pasara en verde, ¿qué cambio de la regla la pondría en rojo?
  *Pista:* el segundo bloque de la parte 2, «falso verde», y el paso 3 de la parte 4.
- Rompiste la regla y la prueba quedó en rojo, pero el mensaje es una `NullReferenceException` en el constructor. ¿Podés aceptarla?
  *Pista:* la segunda pregunta del paso 3, «¿falla por la razón de su nombre?».
- Con la regla rota, ¿por qué las 10 pruebas con base siguen en verde? ¿Eso es un problema de la suite?
  *Pista:* la tercera pregunta del paso 3 y la solución de las suites de [T-N5.8.1](#t-n5-8-1).
- Si la prueba generada es de base (`[Category("Base")]`), ¿qué rompés para verla en rojo, si la regla vive en el disparador y no en el código?
  *Pista:* las fallas provocadas de [U-N5.4](#u-n5-4): otra cuenta, o la misma cuenta sin su rol.
- ¿Cuándo no aplica? Una prueba que no se puede poner en rojo con un cambio chico del código bajo prueba no está lista para entrar; lo que no aplica es la generación, no la condición.
  *Pista:* la respuesta del primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La generó el asistente y pasa: la subo» | La prueba se vio en rojo con la regla rota y en verde con la regla repuesta, y el cambio está registrado |
| El rojo se provoca borrando la clase entera o cambiando la firma: falla la compilación | El rojo se provoca con un cambio chico que compila, en la regla que la prueba nombra |
| Se acepta cualquier rojo | El rojo es el de la aserción, con el valor esperado y el obtenido de la regla |
| Se rompe la regla y no se mira el resto | Se comprueba que fallan sólo las pruebas de esa regla |

**Antipatrones.**
- *La prueba espejo.* La aserción compara el resultado con el mismo código que lo produce, o con lo que el código devuelve hoy: pasa siempre.
- *El rojo que no se revierte.* La regla rota queda en la rama y entra con el PR. Siempre `git restore` y una corrida en verde después.
- *Aceptar en lote.* Veinte pruebas generadas y un solo rojo provocado para todas: cada prueba se ve fallar por su regla.

**Puntos clave.**
- Una prueba generada sobre código que ya anda, si pasa, nace en verde: el rojo hay que provocarlo.
- El rojo vale si falla la prueba que nombra la regla, por la razón de su nombre, y nada más.
- Se registra el cambio, el mensaje y, si la generó un asistente, la herramienta, el modelo y la versión.

#### 7. Anexo

**El registro de la prueba aceptada, comentado.** No tiene archivo propio: las respuestas de la tabla se escriben en la plantilla del caso de prueba, que se presenta en [T-N5.6.1](#t-n5-6-1): la fila «Origen», en su celda «Origen», y las demás, en la celda «Vista en rojo». Aquí se completa así:

| Campo | Pregunta que lo completa | En EJ-N5.12 |
| --- | --- | --- |
| Prueba | ¿Qué prueba se aceptó? | `Un_tramo_sin_codigo_esta_incompleto` (EJ-N5.7) |
| Regla que protege | ¿Qué regla dice su nombre? | Un tramo sin código está incompleto |
| Cambio que la pone en rojo | ¿Qué línea cambiaste, y compila? | `EstaIncompleto => false;` en `Tramo.cs` de EJ-N3.16; compila |
| Rojo visto | ¿Qué dijo la salida? | `Expected: True`, `But was: False`; `CI: ROJO en el paso 4 (pruebas)`, código 4 |
| Lo demás de la suite | ¿Qué siguió en verde? | La otra unitaria, `Un_tramo_con_codigo_no_esta_incompleto`, que mira el otro lado de la regla, y las 10 con base (`SALIDA.md` §5b). En la primera corrida (§2), también `Un_tramo_sin_codigo_no_tiene_ruta`, que pasaba porque no miraba la regla y salió de EJ-N5.7 ([T-N5.2.1](#t-n5-2-1)) |
| Origen | ¿Quién la escribió: una persona, o qué herramienta, modelo y versión, y cuándo? | La de EJ-N5.7 ([T-N5.2.1](#t-n5-2-1)); en esta guía no se generó ninguna prueba con un modelo |
| Vuelta al verde | ¿Se repuso la regla y se corrió otra vez? | `git restore` y la corrida 5a de EJ-N5.12 |

**Lista de verificación.**
- [ ] La prueba se vio en rojo con un cambio chico, que compila, en la regla que nombra.
- [ ] El rojo es el de su aserción, con el valor esperado y el obtenido.
- [ ] Con ese cambio falla sólo esa prueba, o las de esa regla.
- [ ] La regla se repuso y la suite volvió al verde.
- [ ] Si la generó un asistente, quedaron la herramienta, el modelo, la versión y la fecha.

**Fuentes.** EJ-N5.12, `Ejemplos/02-Pruebas/EJ-N5.12-Suites-En-CI/SALIDA.md` §2 (corrida del 2026-12-09) y §5b (2026-12-10); EJ-N5.7, `Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs`; EJ-N3.16, `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs`, del repositorio de guías.
