# Historia → clase → capa → pregunta: el alta de un tramo en los dos esquemas (EJ-N1.18)

Este documento **resume y remite**. El comparativo entre el esquema clásico (pantalla, servicio y acceso a datos) y Clean lo enseña la guía 1, en el capítulo de U-N1.9: la apertura (T-N1.9.1 y T-N1.9.2) y el cierre (T-N1.9.3, las preguntas que ubican cada pieza, y T-N1.9.4, del backlog a las clases). Aquí quedan sólo las dos tablas, para tenerlas a mano al escribir una historia nueva.

Los nombres de las clases y los datos son ILUSTRATIVOS: son los de los ejemplos de este repositorio.

## Índice

1. [La historia](#1-la-historia)
2. [Las preguntas que ubican cada pieza](#2-las-preguntas-que-ubican-cada-pieza)
3. [Historia → clase → capa → pregunta](#3-historia--clase--capa--pregunta)
4. [La traducción de nombres: de EJ-N1.17 a EJ-N1.11, 1.12 y 1.13](#4-la-traducción-de-nombres-de-ej-n117-a-ej-n111-112-y-113)
5. [Cómo se usa con una historia nueva](#5-cómo-se-usa-con-una-historia-nueva)

## 1. La historia

**HC-2 · Dar de alta un tramo con su superficie** (caso de estudio, historias del caso): «Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.» Sus criterios piden que el alta se rechace si el código ya existe, si el código no tiene el formato, si la progresiva de destino no es mayor que la de origen, si falta un dato o la superficie no está en el catálogo, y si la ruta del código no existe.

## 2. Las preguntas que ubican cada pieza

Cada clase responde una pregunta y cambia por un motivo. Si dos clases cambiarían siempre juntas y por el mismo motivo, sobra una.

| Pregunta | Pieza | Capa |
| --- | --- | --- |
| ¿Qué quiere hacer el usuario? | Caso de uso: command y handler | Application |
| ¿Qué regla vale siempre, se guarde como se guarde? | Entidad y su regla | Domain |
| ¿Con qué se guarda o se consulta? | Implementación del puerto (repositorio) | Infrastructure |
| ¿Qué se le promete al consumidor de la API? | Request y response | WebAPI y Contracts |
| ¿Qué necesita mostrar o editar esta pantalla? | ViewModel o form model | Cliente (panel) |
| ¿Qué forma tiene la tabla? | Configuración de EF Core con la Fluent API | Infrastructure |

**Los puertos** no necesitan una séptima pregunta. La interfaz vive con quien pregunta: en Domain si la necesita el dominio, como `ITramoRepository`, o en Application si la necesita sólo el caso de uso, como `IConsultaDeRutas` e `IUnidadDeTrabajo`. Se ubica con la pregunta de quien la usa, y su implementación responde «¿Con qué se guarda o se consulta?».

## 3. Historia → clase → capa → pregunta

Cada fila es una parte de HC-2. La última columna dice en qué ejemplo está la clase: los de la cadena que crece de la guía 1 (`Ejemplos/01-Clean/`).

| Lo que pide HC-2 | Clase | Capa | Pregunta que la ubicó | Dónde está |
| --- | --- | --- | --- | --- |
| «quiero registrar un tramo» (la intención) | `AltaDeTramoCommand` y `AltaDeTramoHandler` | Application | ¿Qué quiere hacer el usuario? | EJ-N1.13, `Application/AltaDeTramo/` |
| progresiva de destino mayor que la de origen; progresivas del diccionario (rango y tres decimales) | `Tramo.Crear` | Domain | ¿Qué regla vale siempre, se guarde como se guarde? | EJ-N1.12, `Domain/Tramo.cs` |
| el formato del código | `CodigoDeTramo.Crear` | Domain | ¿Qué regla vale siempre? | EJ-N1.12, `Domain/CodigoDeTramo.cs` |
| la superficie del catálogo | `Superficie` | Domain | ¿Qué regla vale siempre? | EJ-N1.12, `Domain/Superficie.cs` |
| el código obligatorio en el alta; no repetido; la ruta existe | `AltaDeTramoHandler.Handle` | Application | ¿Qué quiere hacer el usuario? Son reglas del alta, no del tramo: un tramo sin código puede llegar desde QGIS | EJ-N1.13 |
| buscar si el código ya existe; guardar el tramo | `ITramoRepository` (el puerto) | Domain | ¿Qué quiere hacer el usuario? (la regla es del alta). Puerto de quien pregunta: el repositorio de la entidad, en Domain | EJ-N1.12, `Domain/ITramoRepository.cs` |
| saber si la ruta existe | `IConsultaDeRutas` (el puerto) | Application | ¿Qué quiere hacer el usuario? Puerto de quien pregunta: sólo el alta | EJ-N1.13 |
| confirmar el alta una sola vez | `IUnidadDeTrabajo` (el puerto) | Application | ¿Qué quiere hacer el usuario? Confirmar una vez, al final del alta. Puerto de quien pregunta: el caso de uso, en Application | EJ-N1.13 |
| guardar y consultar en PostgreSQL | `TramoRepository`, `ConsultaDeRutas`, `UnidadDeTrabajo` | Infrastructure | ¿Con qué se guarda o se consulta? | EJ-N2.7, `Infrastructure/Persistence/` |
| la forma de la tabla | `TramosDbContext` y `TramoConfiguration` | Infrastructure | ¿Qué forma tiene la tabla? | EJ-N2.7, `Infrastructure/Persistence/` |
| el pedido del alta por la API | `AltaDeTramoRequest` | Contracts | ¿Qué se le promete al consumidor de la API? | EJ-N3.3, `Contracts/` |
| la respuesta al consultar el tramo | `TramoResponse` | Contracts | ¿Qué se le promete al consumidor? | EJ-N3.16, `Contracts/` |
| el endpoint del alta | `TramosController.Alta` | WebAPI | ¿Qué se le promete al consumidor? | EJ-N3.3, `WebAPI/Controllers/` |
| la pantalla del alta | A CONSTRUIR en la guía 1 (N4): el panel crece desde EJ-N3.16 | Cliente (panel) | ¿Qué necesita mostrar o editar esta pantalla? | — |

## 4. La traducción de nombres: de EJ-N1.17 a EJ-N1.11, 1.12 y 1.13

EJ-N1.17 es el mismo alta en el esquema clásico, en un solo proyecto. Cada fila dice adónde va su clase (o su línea) y con qué pregunta.

| En EJ-N1.17 (clásico) | Pasa a | Capa | Pregunta | Ejemplo |
| --- | --- | --- | --- | --- |
| `Services/TramoService.Guardar` (la intención) | `AltaDeTramoHandler.Handle`, con `AltaDeTramoCommand` | Application | ¿Qué quiere hacer el usuario? | EJ-N1.13 |
| la línea de `Guardar` que compara las progresivas | `Tramo.Crear` | Domain | ¿Qué regla vale siempre? | EJ-N1.12 |
| los atributos `[Required]` y `[StringLength]` del código en `Models/Tramo.cs` | `CodigoDeTramo.Crear` (formato) y el handler (obligatorio en el alta) | Domain y Application | ¿Qué regla vale siempre? ¿Qué quiere hacer el usuario? | EJ-N1.12 y EJ-N1.13 |
| el atributo `[Range]` de las progresivas en `Models/Tramo.cs` (y los decimales, que nadie revisaba) | `Tramo.Crear` (rango y tres decimales) | Domain | ¿Qué regla vale siempre? | EJ-N1.12 |
| el `string Superficie` y la lista del `<select>` de la página | el enum `Superficie` | Domain | ¿Qué regla vale siempre? | EJ-N1.12 |
| `Models/Tramo.cs` (la clase de la tabla) | la entidad `Tramo`, porque tiene reglas | Domain | ¿Qué regla vale siempre? | EJ-N1.12 |
| `db.Tramos.AnyAsync(...)` en `Guardar` | `ITramoRepository.ExistsByCodigoAsync` (el puerto) | Domain | ¿Qué quiere hacer el usuario? (la regla es del alta). Puerto de quien pregunta: el repositorio de la entidad, en Domain | EJ-N1.12 |
| `db.Rutas.AnyAsync(...)` en `Guardar` | `IConsultaDeRutas.ExisteAsync` (el puerto) | Application | ¿Qué quiere hacer el usuario? Puerto de quien pregunta: sólo el alta | EJ-N1.13 |
| `db.Tramos.Add` y `db.SaveChangesAsync()` en `Guardar` | `ITramoRepository.AddAsync` y `IUnidadDeTrabajo.ConfirmarAsync` | Domain y Application | ¿Qué quiere hacer el usuario? Confirmar una vez, al final del alta. Puertos de quien pregunta: el repositorio en Domain, la unidad de trabajo en Application | EJ-N1.12 y EJ-N1.13 |
| `Data/TramosContext.cs` (inyectado en el servicio) | `TramosDbContext`, detrás de los puertos | Infrastructure | ¿Con qué se guarda o se consulta? | EJ-N2.7 |
| `[Precision(9, 3)]` en `Models/Tramo.cs` y el índice único en `TramosContext` | `TramoConfiguration` (Fluent API) | Infrastructure | ¿Qué forma tiene la tabla? | EJ-N2.7 |
| `Pages/Tramos/Alta.cshtml.cs`, con `Models.Tramo` como formulario | el request del alta y, en la pantalla, su form model | Contracts y cliente | ¿Qué se le promete al consumidor? ¿Qué necesita editar esta pantalla? | EJ-N3.3 (request); el panel, A CONSTRUIR (N4) |
| `Pages/Tramos/Index.cshtml.cs`, que devuelve `Models.Tramo` en JSON | una respuesta con las columnas que se decidió mostrar | Contracts | ¿Qué se le promete al consumidor? | EJ-N3.16 |
| `FechaDeCarga` y `CargadoPor` en `Models/Tramo.cs` | los datos de auditoría (el diccionario v1 todavía no los fija) | — | — | A CONSTRUIR en la guía 1 (U-N2.5) |
| `ReglasDelAltaConBaseTests`: las siete reglas del alta, que piden PostgreSQL | `AltaDeTramoHandlerTests`: las mismas siete, con dobles en memoria, sin base | Application (pruebas) | La de las piezas que prueban: ¿Qué regla vale siempre? y ¿Qué quiere hacer el usuario? | EJ-N1.13 |

**No hay una clase por capa y por concepto siempre.** EJ-N1.13 no tiene un repositorio de rutas: para saber si una ruta existe le alcanza un puerto de consulta. Un `DbContext` pasa a repositorio sólo si hace falta una interfaz propia.

## 5. Cómo se usa con una historia nueva

1. Se parte la historia en lo que pide: la intención, las reglas de sus criterios y lo que el usuario ve.
2. A cada parte se le hace la pregunta de la tabla de la sección 2. La pregunta da la pieza y la capa.
3. Si una clase del esquema clásico hace varias cosas (como `TramoService.Guardar`), se parte por pregunta: cada parte va a la pieza que la responde.
4. Se comprueba con la prueba: la regla del negocio se prueba sin base.

El recorrido de la historia a la tarea técnica es de la guía 3 (U-N7.4). Con la guía 5, la tabla de la sección 2 entra como restricción de la constitución y del plan.
