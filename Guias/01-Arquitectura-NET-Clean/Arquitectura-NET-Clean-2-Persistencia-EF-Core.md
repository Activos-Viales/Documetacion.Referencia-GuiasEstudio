---
doc_id: guia-01-arquitectura-net-clean-parte-2
doc_type: study-guide
title: "Guía 1 · Arquitectura .NET Clean · Parte 2 · Persistencia con EF Core"
version: 0.6.0
status: borrador
origin: ai-assisted
confidence: alta en lo capturado; media en lo rotulado como criterio de esta guía
owner: "<responsable del repo de guías>"
last_review: 2026-12-21
audience: [desarrollador que recién empieza, practicante de la Tecnicatura en Programación]
prerequisites: ["Git y la base en contenedor (complemento de Entorno, U-N6.1 a U-N6.3)", "los datos del caso (01-Marco-De-Referencia/Caso-De-Estudio.md)"]
sdk_validado: "SDK 10.0.403, 10.0.400; Node.js 22.23.5, 24.18.1; PostgreSQL 18.7, 17.6; PostGIS 3.7.0; Playwright 1.62.1; Android 13; WebView 94, 83, 155"
traces: [U-N2.1, U-N2.7, U-N2.2, U-N2.3, U-N2.8, U-N2.4, U-N2.5, U-N2.6, U-N2.9, T-N2.1.4, T-N2.1.1, T-N2.1.2, T-N2.7.1, T-N2.7.2, T-N2.1.3, T-N2.1.5, T-N2.2.1, T-N2.2.2, T-N2.2.3, T-N2.7.3, T-N2.7.4, T-N2.7.5, T-N2.7.6, T-N2.3.1, T-N2.3.2, T-N2.3.3, T-N2.3.4, T-N2.8.1, T-N2.8.2, T-N2.8.3, T-N2.8.4, T-N2.8.5, T-N2.4.1, T-N2.4.2, T-N2.4.3, T-N2.5.1, T-N2.5.2, T-N2.6.1, T-N2.6.2, T-N2.9.1, T-N2.9.2, T-N2.9.3, T-N2.9.4, EJ-N2.7, EJ-N2.1, EJ-N2.14, EJ-N1.3, EJ-N2.2, EJ-N2.3, EJ-N2.6, EJ-N2.10, EJ-N2.15, EJ-N2.17, EJ-N2.19, EJ-N2.8, EJ-N2.5, EJ-N2.13, EJ-N2.4, EJ-N2.16, EJ-N2.9, EJ-N2.11, EJ-N3.15, EJ-N2.12, EJ-N2.I, EJ-N2.18]
related: [Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md, Ejemplos/01-Clean/]
guia: 1
nucleos: [N2]
escenarios: [E1, E2, E3, E4, E5, E6, E7]
---

# Guía 1 · Arquitectura .NET Clean · Parte 2 · Persistencia con EF Core

<a id="indice"></a>
## Índice

- [U-N2.1 Modelo relacional, mapeo, confirmación, repositorio y consulta](#u-n2-1)
  - [T-N2.1.4 Del diccionario al esquema](#t-n2-1-4)
  - [T-N2.1.1 Mapeo desde afuera](#t-n2-1-1)
  - [T-N2.1.2 Repositorio como adaptador](#t-n2-1-2)
- [U-N2.7 EF Core: el `DbContext`, el seguimiento, las relaciones, la herencia y la consulta](#u-n2-7)
  - [T-N2.7.1 El `DbContext` y su vida](#t-n2-7-1)
  - [T-N2.7.2 Seguimiento de cambios](#t-n2-7-2)
- [U-N2.1 (continuación) Modelo relacional, mapeo, confirmación, repositorio y consulta](#u-n2-1-continuacion)
  - [T-N2.1.3 Confirmación y unidad de trabajo](#t-n2-1-3)
  - [T-N2.1.5 Consulta de sólo lectura](#t-n2-1-5)
- [U-N2.2 PostgreSQL con PostGIS desde .NET](#u-n2-2)
  - [T-N2.2.1 Proveedor de PostgreSQL](#t-n2-2-1)
  - [T-N2.2.2 Cuentas de base por vía](#t-n2-2-2)
  - [T-N2.2.3 Geometría persistida](#t-n2-2-3)
- [U-N2.7 (cierre) EF Core: el `DbContext`, el seguimiento, las relaciones, la herencia y la consulta](#u-n2-7-cierre)
  - [T-N2.7.3 Relaciones](#t-n2-7-3)
  - [T-N2.7.4 Herencia: TPH, TPT y TPC](#t-n2-7-4)
  - [T-N2.7.5 Consulta con relaciones y proyección](#t-n2-7-5)
  - [T-N2.7.6 SQL propio desde EF Core: consultas, funciones y procedimientos](#t-n2-7-6)
- [U-N2.3 Evolución versionada del esquema](#u-n2-3)
  - [T-N2.3.1 Migración, instantánea, actualización local](#t-n2-3-1)
  - [T-N2.3.2 Historial, script idempotente y *bundle*](#t-n2-3-2)
  - [T-N2.3.3 Lo que no se hace](#t-n2-3-3)
  - [T-N2.3.4 La base que dice su versión](#t-n2-3-4)
- [U-N2.8 Herramientas de EF Core: la CLI `dotnet ef`, el *scaffold* y el registro del SQL](#u-n2-8)
  - [T-N2.8.1 La CLI `dotnet ef`](#t-n2-8-1)
  - [T-N2.8.2 El *scaffold*](#t-n2-8-2)
  - [T-N2.8.3 El registro del SQL](#t-n2-8-3)
  - [T-N2.8.4 Tres estrategias para el esquema](#t-n2-8-4)
  - [T-N2.8.5 De una base existente a migraciones: la línea base](#t-n2-8-5)
- [U-N2.4 Catálogo y semilla repetible](#u-n2-4)
  - [T-N2.4.1 Semilla dentro de la migración](#t-n2-4-1)
  - [T-N2.4.2 Catálogo cerrado con código estable](#t-n2-4-2)
  - [T-N2.4.3 Datos iniciales de la red](#t-n2-4-3)
- [U-N2.5 Trazabilidad y baja lógica](#u-n2-5)
  - [T-N2.5.1 Fecha y autor](#t-n2-5-1)
  - [T-N2.5.2 Baja lógica](#t-n2-5-2)
- [U-N2.6 Respaldo y restauración](#u-n2-6)
  - [T-N2.6.1 Volcado lógico](#t-n2-6-1)
  - [T-N2.6.2 Restauración](#t-n2-6-2)
- [U-N2.9 Contraste: un DAO tradicional que propaga la transacción, frente a la unidad de trabajo de EF Core](#u-n2-9)
  - [T-N2.9.1 El DAO tradicional](#t-n2-9-1)
  - [T-N2.9.2 La transacción propagada](#t-n2-9-2)
  - [T-N2.9.3 Tres lugares para la atomicidad](#t-n2-9-3)
  - [T-N2.9.4 Niveles de aislamiento](#t-n2-9-4)

<a id="u-n2-1"></a>
## U-N2.1 Modelo relacional, mapeo, confirmación, repositorio y consulta

Marca PPS: esencial

**Qué es.** Hasta acá el tramo vive en memoria: `Tramo.Crear` hace cumplir sus reglas, pero cuando el programa termina, el tramo desaparece. Esta unidad lleva el diccionario de datos del caso a tablas de una base, guarda el tramo como una fila sin que la clase `Tramo` se entere, y separa tres trabajos que se suelen mezclar: preparar una escritura, confirmarla y leer sin preparar nada. Qué es el contexto de EF Core y cómo sigue los cambios se enseña en la apertura de [U-N2.7](#u-n2-7), que se lee entre las dos partes de este capítulo.

**Para quién.** El practicante que construye la porción del tramo (E1) y después la del bacheo (E2), con el método tradicional o con SDD (C1), y que tiene que respetar la superficie del catálogo (C4). Es el perfil A del Plan de Trabajo (red, mapa y respaldo), pero lo necesitan los tres: el bacheo cuelga de la fila del tramo. Los ids de escenario (E1 a E7) y de contexto (C1 a C5) son los del marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Traducir el diccionario v1 a tablas, claves, relaciones y restricciones; escribir el repositorio del tramo y la consulta de sólo lectura de las rutas de una zona; y demostrar, con la huella del ensamblado, que Domain no se recompila al sumar EF Core. Se comprueba con el punto 3 de la definición de terminado del Plan de Trabajo de la PPS, «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla», en la parte que toca a la base, con el «rechazo de datos inválidos según el diccionario», y con dos preguntas de identificación: repositorio frente a unidad de trabajo, y consulta sin seguimiento frente a consulta con seguimiento (el [temario de las guías](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-fuentes)).

**Qué hay que saber antes.**
- [U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3) (guía 1, el contenedor de dependencias y `Program.cs`): quién arma los objetos.
- [U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) (guía 1, el dominio): `Tramo`, `CodigoDeTramo`, `Superficie` y el puerto `ITramoRepository`; en especial [T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3), qué regla vive en la base.
- [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (guía 1, el caso de uso del alta, `AltaDeTramoHandler`).
- El diccionario de datos v1 y el conjunto de datos de ejemplo: se dan hechos en `Caso-De-Estudio.md` (§4 y §3.1). Esta unidad enseña a leer el diccionario y a traducirlo a esquema; escribir uno desde cero no lo enseña ningún tema (`Caso-De-Estudio.md` §7).
- Qué es una tabla, una fila y una columna de una base relacional: se da por sabido; ninguna unidad del temario lo enseña (deuda anotada para el temario).

**Ejemplo base: EJ-N2.7, zona, ruta y tramo desde el diccionario.** Atraviesa las cinco secciones; cada una lo nombra por id y usa una parte.
- **Estado:** AC, construido y con salida capturada en las dos partes.
- **Qué demuestra:** las tres entidades del diccionario modeladas en Domain y configuradas con EF Core en Infrastructure sin que Domain se entere; el repositorio que prepara, la unidad de trabajo que confirma y la consulta de sólo lectura; y, en la segunda parte, el esquema que resulta en PostgreSQL y lo que la base rechaza sola.
- **Precondiciones:** el SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; los paquetes de `Directory.Packages.props` de la raíz del repo (EF Core 10.0.12). Para la segunda parte, una base `postgis/postgis:18-3.7` y la herramienta `dotnet-ef` 10.0.12; cómo se instala el proveedor es de [T-N2.2.1](#t-n2-2-1) y cómo se genera y aplica la migración, de [T-N2.3.1](#t-n2-3-1).
- **Resultado esperado:** primera parte, sin base, 54 pruebas en verde (33 en Domain, 8 en Application, 11 en Infrastructure y 2 en WebAPI) y una falla provocada que no compila; segunda parte, con la base levantada, 67 en verde (36, 8, 21 y 2), de las cuales 7 van contra PostgreSQL.
- **Es una copia que crece:** la carpeta es la de EJ-N1.13 (el alta del tramo, [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5)) más el modelo y los adaptadores; la siguen EJ-N2.14 ([U-N2.7](#u-n2-7)) y EJ-N3.3 (guía 1, N3).
- **Dónde:** `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/` del repo de guías; salida en su `SALIDA.md`, primera parte (pasos 1 a 7, sin base) segunda parte (pasos 8 a 19, con PostgreSQL) y tercera parte (pasos 20 a 22, las sondas), revisión `aa7a889`, capturada el 2026-12-09 con el SDK 10.0.403.

```mermaid
flowchart LR
  D[Domain<br/>Zona, Ruta, Tramo<br/>ITramoRepository]
  A[Application<br/>AltaDeTramoHandler<br/>IConsultaDeRutas, IUnidadDeTrabajo] --> D
  I[Infrastructure<br/>TramosDbContext y configuraciones<br/>TramoRepository, ConsultaDeRutas, UnidadDeTrabajo] --> A
  I -.->|EF Core 10.0.12| B[(base)]
```

Las flechas son referencias de proyecto ([T-N1.1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-1-2)): Infrastructure conoce a Application y a Domain; ninguno de los dos conoce a EF Core.

**Temas.** Primera parte: [T-N2.1.4 Del diccionario al esquema](#t-n2-1-4) · [T-N2.1.1 Mapeo desde afuera](#t-n2-1-1) · [T-N2.1.2 Repositorio como adaptador](#t-n2-1-2). Se lee la apertura de [U-N2.7](#u-n2-7) ([T-N2.7.1](#t-n2-7-1) y [T-N2.7.2](#t-n2-7-2)). Continuación: [T-N2.1.3 Confirmación y unidad de trabajo](#t-n2-1-3) · [T-N2.1.5 Consulta de sólo lectura](#t-n2-1-5).

<a id="t-n2-1-4"></a>
### T-N2.1.4 Del diccionario al esquema

Marca PPS: esencial (código único y tramo incompleto, complementarios) · Escenarios: E1, E2 · Ejemplos: EJ-N2.7 (AC, ejemplo base: el modelo, primera parte; el esquema en PostgreSQL, segunda parte, paso 12)

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer una fila del diccionario de datos y decidir qué tabla, qué clave, qué relación y qué restricción sale de ella, y a distinguir lo que la base rechaza sola de lo que rechaza el código.

**Qué se necesita.** El diccionario v1 (`Caso-De-Estudio.md` §4), las entidades de [U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) y la idea de tabla y fila.

El diccionario dice, para cada dato, su tipo, su largo, si es obligatorio y su regla. La base no lee ese documento: lee un esquema, un conjunto de tablas con columnas, claves y restricciones. Esta sección hace la traducción para zona, ruta y tramo, y muestra dónde queda cada regla. La traducción se escribe en C#, con la configuración de EF Core, y la base la recibe como SQL. Lo que la base comprueba sola es importante porque hay una vía que no pasa por la aplicación: QGIS escribe directo en la base (E3).

#### 2. Definición

Un ORM (*object-relational mapper*) es la biblioteca que traduce entre objetos de C# y filas de una base relacional; EF Core es el ORM de .NET que usan los ejemplos de esta guía, en la versión 10.0.12 (`Directory.Packages.props` de la raíz del repo de guías). SQL es el lenguaje con que se le habla a la base.

**¿Qué hay que decirle a la base para que guarde zonas, rutas y tramos y sepa cuál pertenece a cuál?**

**Respuesta: un esquema relacional: una tabla por entidad del diccionario, con su clave primaria, sus claves foráneas hacia la tabla de la que cuelga y las columnas con su tipo y su largo.**

Resuelve que cada fila se pueda identificar y que no quede una ruta sin zona. La **clave primaria** es la columna que identifica una fila: no se repite y no falta. La **clave foránea** es una columna que guarda la clave primaria de otra tabla; la base no acepta un valor que no exista allí. El Plan de Trabajo de la PPS pide un modelo con «Tramo al centro (ruta → zona; elementos cuelgan del tramo)» y «relaciones declaradas». **Qué no es:** escribir el diccionario. El diccionario está dado y es el dato de entrada; el esquema es su traducción (`Caso-De-Estudio.md` §7). Tampoco es la entidad de Domain: `Tramo` dice qué es verdad de un tramo; el esquema, cómo se guarda (el temario de las guías).

**¿Qué valor inválido rechaza la base aunque nadie pase por la aplicación?**

**Respuesta: el que viola lo que la tabla declara: una clave repetida, una foránea que no existe, un `NOT NULL` vacío, un índice único, una restricción `CHECK`, o el tipo y el largo de la columna (`character varying(10)`, `integer`).**

Resuelve el «rechazo de datos inválidos según el diccionario» que pide el Plan de Trabajo de la PPS para la vía que no pasa por `Tramo.Crear`. Un **índice único** impide dos filas con el mismo valor en una columna: «Attempting to insert more than one entity with the same values for the index's column set will cause an exception to be thrown» ([Microsoft Learn, *Indexes*](https://learn.microsoft.com/en-us/ef/core/modeling/indexes)). Una **restricción `CHECK`** es una condición que toda fila tiene que cumplir: «any attempt to insert or modify data that violates the constraint will fail» (la misma página). **Qué no es:** la regla del dominio. En la v1 la base no comprueba el formato del código del tramo, que la ruta del tramo sean los seis primeros caracteres de su código ni las progresivas: esas viven sólo en el código (`Caso-De-Estudio.md` §8). Cuál regla va a la base, y por qué el código no es un invariante del tramo, se decide en [T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3).

**Del diccionario a la tabla.** Cada fila del diccionario da una columna; cada «Regla» y cada «Dónde se valida» dicen si la base tiene algo que hacer. La última columna copia, del diccionario, dónde más se valida cada dato:

| Diccionario (`Caso-De-Estudio.md` §4) | En el esquema | Cómo se declara en EF Core | Dónde más se valida (§4) |
| --- | --- | --- | --- |
| Zona · Número: entero, lo da el organismo | Clave primaria `Id` (`integer`), sin valor generado | `HasKey(z => z.Id)`; `ValueGeneratedNever()` | Dominio (mayor que cero) |
| Zona · Nombre: hasta 60, único | `character varying(60) NOT NULL`, índice único | `HasMaxLength(60)`; `HasIndex(z => z.Nombre).IsUnique()` | Dominio (obligatorio y largo) |
| Ruta · Código: exactamente 6, identifica | Clave primaria `Codigo`, `character varying(6)` | `HasKey(r => r.Codigo)`; `HasMaxLength(6)` | Dominio (formato) |
| Ruta · Zona: debe existir; una zona con rutas no se borra | Clave foránea `ZonaId` (`integer`) con `ON DELETE RESTRICT` | `HasOne<Zona>().WithMany().HasForeignKey(r => r.ZonaId)…OnDelete(DeleteBehavior.Restrict)` | Dominio (mayor que cero) |
| Tramo · Identificador: GUID que asigna el sistema | Clave primaria `Id` de tipo `uuid` | `HasKey(t => t.Id)`; `ValueGeneratedNever()` | Dominio (lo genera `Tramo.Crear`) |
| Tramo · Código: 10, no se repite, puede faltar | `character varying(10)`, admite nulo, índice único | `HasMaxLength(10)`, `IsRequired(false)`; `HasIndex(t => t.Codigo).IsUnique()` | Dominio (formato); caso de uso (obligatorio en el alta y no repetido) |
| Tramo · Ruta del tramo: sale del código, debe existir | Clave foránea `RutaCodigo` (`character varying(6)`), que la clase no tiene | Propiedad en la sombra (abajo) | Caso de uso (la ruta existe, HC-2) |
| Tramo · Superficie: valor del catálogo | `integer NOT NULL` con `CHECK` de los códigos 1 y 2 | `IsRequired()`; `HasCheckConstraint("CK_Tramos_Superficie", …)` | Contrato de la API; dominio |
| Tramo · Progresivas: decimal 9,3 | `numeric(9,3) NOT NULL` | `HasPrecision(9, 3)` | Contrato (obligatorias); dominio (no negativa, destino mayor que origen, rango y tres decimales). Qué hace la base con cuatro decimales o siete cifras enteras: SIN VERIFICAR (§8) |
| Tramo · Longitud: se calcula | Ninguna columna | No se configura: `LongitudKm` es una propiedad calculada de la clase | Dominio |

Una **propiedad en la sombra** (*shadow property*) existe en el modelo de EF Core y en la tabla, pero no en la clase: `Tramo` no tiene una propiedad `RutaCodigo`, y la columna la llena el repositorio desde el código del tramo ([T-N2.1.2](#t-n2-1-2)). Así la entidad no carga un dato que ya está dentro de su código.

```mermaid
erDiagram
  Zonas ||--o{ Rutas : "ZonaId (RESTRICT)"
  Rutas |o--o{ Tramos : "RutaCodigo, puede faltar (RESTRICT)"
  Zonas {
    integer Id PK
    varchar60 Nombre "único"
  }
  Rutas {
    varchar6 Codigo PK
    varchar100 Nombre
    integer ZonaId FK
  }
  Tramos {
    uuid Id PK
    varchar10 Codigo "único, puede faltar"
    integer Superficie "CHECK 1 o 2"
    numeric93 ProgresivaOrigenKm
    numeric93 ProgresivaDestinoKm
    varchar6 RutaCodigo FK
  }
```

El artefacto que deja esta sección es el esquema que muestra el diagrama. La pregunta siguiente es quién lo escribe y dónde, si la clase `Tramo` no puede saber nada de tablas ([T-N2.1.1](#t-n2-1-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La tabla `Tramos` con su clave, su foránea a la ruta y la restricción de la superficie: la fila que deja el alta | C4: la superficie es la única columna con restricción de catálogo; C3: en I0 el esquema se dibuja sin código, en I2 se construye ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E2 | El bacheo cuelga de la fila del tramo con una foránea más (EJ-N2.14, [U-N2.7](#u-n2-7)) | El catálogo del estado del bacheo no tiene restricción en la base en la v1 (`Caso-De-Estudio.md` §4.4) |
| E3 | Lo que llega desde QGIS sólo pasa por lo que la tabla declara: foráneas, índice único, `CHECK` | C5: un tramo sin código (incompleto) entra, porque la columna admite nulo y la foránea es optativa |
| E4 | El esquema viaja como migración, no a mano: se genera desde esta configuración ([T-N2.3.1](#t-n2-3-1)) | — |
| E7 | El diagrama de entidades sale del diccionario antes de escribir código (criterio de esta guía) | C1: con B y con C, el mismo diccionario y el mismo esquema |
| E5, E6 · No aplica | E5 guarda en el teléfono, en otra base ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)); E6 es de la extensión `X` y no agrega tablas a la v1 | — |

En C1, con B, cada tabla y cada restricción se justifican con su fila del diccionario; con C, la tarea pide el esquema como evidencia, y el practicante lo lee antes de aprobarlo (el temario de las guías).

#### 4. Ejemplos concretos

**EJ-N2.7 (ejemplo base).** Esta sección usa el modelo de la primera parte y el SQL que la segunda parte genera desde él. Las zonas, rutas y tramos son los del conjunto de ejemplo del caso, ILUSTRATIVOS.

Lo nuevo en Domain son la zona y la ruta, con sus reglas en `Crear`, en el mismo proyecto que el tramo:

```csharp
// src/EJ-N2.7.Tramos.Domain/Zona.cs
namespace Tramos.Domain;

/// <summary>
/// Una zona de la provincia, que agrupa rutas. Del diccionario de datos v1 del caso de estudio:
/// el número lo da el organismo (mayor que cero) y el nombre es obligatorio, de hasta 60 caracteres.
/// </summary>
public class Zona
{
    public const int LargoMaximoDelNombre = 60;

    public int Id { get; private set; }

    public string Nombre { get; private set; } = "";

    // Constructor privado: una zona se crea con Crear, que comprueba el nombre.
    private Zona() { }

    public static Zona Crear(int id, string? nombre)
    {
        if (id <= 0)
            throw new DomainException("El número de zona tiene que ser positivo.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre de la zona es obligatorio.");
        if (nombre.Trim().Length > LargoMaximoDelNombre)
            throw new DomainException($"El nombre de la zona no puede pasar de {LargoMaximoDelNombre} caracteres.");

        return new Zona { Id = id, Nombre = nombre.Trim() };
    }
}
```

```csharp
// src/EJ-N2.7.Tramos.Domain/Ruta.cs
namespace Tramos.Domain;

/// <summary>
/// Una ruta de la red: la identifica su código, el mismo que forma los seis primeros caracteres
/// del código de cada uno de sus tramos (RN9999 en RN99990020; ver CodigoDeTramo).
/// Pertenece a una zona. Del diccionario de datos v1 del caso de estudio.
/// </summary>
public class Ruta
{
    public const int LargoDelCodigo = 6;
    public const int LargoMaximoDelNombre = 100;
    private static readonly string[] Prefijos = ["RN", "RH", "RI"];

    public string Codigo { get; private set; } = "";

    public string Nombre { get; private set; } = "";

    /// <summary>La zona a la que pertenece. Es el dato del diccionario «ruta → zona».</summary>
    public int ZonaId { get; private set; }

    private Ruta() { }

    public static Ruta Crear(string? codigo, string? nombre, int zonaId)
    {
        var limpio = codigo?.Trim().ToUpperInvariant() ?? "";
        var formatoValido = limpio.Length == LargoDelCodigo
            && Prefijos.Contains(limpio[..2])
            && limpio[2..].All(char.IsAsciiDigit);
        if (!formatoValido)
            throw new DomainException(
                $"El código de ruta «{codigo}» no tiene el formato esperado: RN, RH o RI y cuatro dígitos (por ejemplo, RN9999).");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre de la ruta es obligatorio.");
        if (nombre.Trim().Length > LargoMaximoDelNombre)
            throw new DomainException($"El nombre de la ruta no puede pasar de {LargoMaximoDelNombre} caracteres.");
        if (zonaId <= 0)
            throw new DomainException("La ruta tiene que pertenecer a una zona.");

        return new Ruta { Codigo = limpio, Nombre = nombre.Trim(), ZonaId = zonaId };
    }

    /// <summary>
    /// Corrige el nombre, con la misma regla del alta. El código no cambia: identifica la ruta.
    /// </summary>
    public void CambiarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre de la ruta es obligatorio.");
        if (nombre.Trim().Length > LargoMaximoDelNombre)
            throw new DomainException($"El nombre de la ruta no puede pasar de {LargoMaximoDelNombre} caracteres.");

        Nombre = nombre.Trim();
    }
}
```

`CambiarNombre` lo usa la falla provocada de [T-N2.1.5](#t-n2-1-5). `Tramo`, `CodigoDeTramo` y `Superficie` no cambian: son los de [U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4). La configuración de cada entidad, que es la traducción de esta sección, se muestra completa en [T-N2.1.1](#t-n2-1-1), donde se explica por qué vive en Infrastructure.

**Cómo queda el modelo sin base** (primera parte, paso 5). Una prueba aplica las tres configuraciones a un modelo vacío y lo imprime como lo describe EF Core. Sin proveedor de base no hay nombres de tabla ni tipos de columna, pero sí claves, foráneas e índices:

```text
  EntityType: Tramo
    Properties: 
      Id (no field, Guid) Required PK AfterSave:Throw
      Codigo (no field, CodigoDeTramo) Index MaxLength(10)
      ProgresivaDestinoKm (no field, decimal) Required
      ProgresivaOrigenKm (no field, decimal) Required
      RutaCodigo (no field, string) Shadow FK MaxLength(6)
      Superficie (no field, Superficie) Required
    Keys: 
      Id PK
    Foreign keys: 
      Tramo {'RutaCodigo'} -> Ruta {'Codigo'} Restrict
    Indexes: 
      Codigo Unique
```

`Shadow FK` es la propiedad en la sombra; `Codigo` no dice `Required`, porque puede faltar. La precisión 9,3 está configurada, pero esta impresión no la muestra (`SALIDA.md`, «Lo que sirve a quien escribe»).

**El esquema en PostgreSQL** (segunda parte, paso 12). Con el proveedor de PostgreSQL ([T-N2.2.1](#t-n2-2-1)), la misma configuración se vuelve SQL. Así lo imprime `dotnet ef migrations script`, la orden que lee la migración antes de aplicarla ([T-N2.3.1](#t-n2-3-1)):

```sql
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

CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
```

Las tablas `Zonas` y `Rutas` y los otros dos índices, `IX_Rutas_ZonaId` y el único `IX_Zonas_Nombre`, salen igual (mismo paso): cuatro índices en total. Dos no los pidió la configuración: `IX_Tramos_RutaCodigo` e `IX_Rutas_ZonaId` son los que EF Core crea sobre cada clave foránea, «By convention, an index is created in each property (or set of properties) that are used as a foreign key» ([*Indexes*](https://learn.microsoft.com/en-us/ef/core/modeling/indexes)); no son únicos. La base rechaza sola, en el paso 17: una fila escrita por SQL, sin pasar por `Tramo.Crear` (como desde QGIS), con superficie 9 da `SqlState 23514`, restricción `CK_Tramos_Superficie`; la misma fila con superficie 2 entra. `23514` es el código de PostgreSQL para una restricción `CHECK` violada.

**Lo que la base no rechaza.** Ninguna corrida de EJ-N2.7 escribió por SQL un código mal formado ni una ruta que no coincide con el código. Según el diccionario, la base no los comprueba: una fila con código `RN99990050` y ruta `RH0001` entra (`Caso-De-Estudio.md` §8, deducido de leer el esquema; no hay corrida que lo muestre).

Dónde: `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/`, `SALIDA.md`, pasos 5, 12 y 17, revisión `aa7a889`.

#### 5. Preguntas guía

- ¿De qué tabla cuelga el tramo y de cuál la ruta, y qué impide borrar una zona que tiene rutas?
  - *Pista:* la clave foránea, en [T-N2.1.4, parte 2](#t-n2-1-4) («Del diccionario a la tabla»), y el SQL del paso 12, en la parte 4.
- ¿Qué restricción impide una superficie fuera del catálogo, y qué vía la necesita si la aplicación ya la valida?
  - *Pista:* el segundo concepto de [T-N2.1.4, parte 2](#t-n2-1-4) («¿Qué valor inválido rechaza la base…?») y la fila E3 de la parte 3.
- Te dan una fila nueva del diccionario, «Fecha de alta» del tramo (`Caso-De-Estudio.md` §4.5): ¿qué columna, qué tipo y qué restricción pedís, y quién la llena?
  - *Pista:* la plantilla de la traducción, en [T-N2.1.4, parte 7](#t-n2-1-4), campo por campo; quién llena una columna que la clase no tiene, en la propiedad en la sombra de la parte 2.
- ¿Por qué `RutaCodigo` no es una propiedad de `Tramo`, y qué pieza tiene que llenarla?
  - *Pista:* la propiedad en la sombra, en [T-N2.1.4, parte 2](#t-n2-1-4), y el adaptador escrito a mano de [T-N2.1.2, parte 4](#t-n2-1-2).
- ¿Cuándo no aplica? Cuando el dato no se guarda en una base relacional, o cuando la tabla es de otro sistema y no la decide este proyecto: entonces el diccionario se compara con el esquema existente en lugar de generarlo (el modelo de persistencia aparte de [T-N2.1.1](#t-n2-1-1)).
  - *Pista:* la pregunta «¿Cuándo no aplica?» de [T-N2.1.1, parte 5](#t-n2-1-1), con el modelo de persistencia aparte.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La base valida todo»: no se sabe qué regla queda sólo en el código | Una tabla que dice, regla por regla, si la comprueba el dominio, el caso de uso o la base (`Caso-De-Estudio.md` §4, columna «Dónde se valida») |
| La ruta del tramo como propiedad de `Tramo`, copiada del código | Una foránea en la sombra que llena el adaptador: un solo dato, en un solo lugar |
| Una columna `Longitud` que alguien tiene que mantener | La longitud calculada en la clase, sin columna |
| El código del tramo `NOT NULL` «porque el alta lo exige» | Admite nulo, porque un tramo incompleto llega desde QGIS ([I7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)); el alta lo exige en el caso de uso |

**Antipatrones.** Confiar en la base para lo que no declara; declarar en la base lo que el diccionario no dice; generar una clave para un dato que el organismo ya numera (el número de zona); usar el borrado en cascada donde el diccionario dice «no se puede borrar».

**Puntos clave.**
- Cada entidad del diccionario es una tabla; cada «pertenece a» es una clave foránea.
- La base es la segunda defensa: rechaza sólo lo que su esquema declara.
- Lo que el esquema no declara, por la vía de QGIS entra igual.
- La ruta del tramo es una propiedad en la sombra: está en la tabla, no en la clase.

#### 7. Anexo

Plantilla comentada de la traducción, una fila por dato del diccionario:

| Campo | Pregunta que lo completa |
| --- | --- |
| Tabla | ¿Qué entidad del diccionario es? |
| Columna y tipo | ¿Qué tipo y qué largo o precisión dice el diccionario? |
| Clave | ¿Este dato identifica la fila? ¿Lo genera el sistema o lo da el organismo? |
| Foránea | ¿De qué tabla cuelga? ¿Qué pasa si se borra la fila de la que cuelga? |
| Nulo | ¿Puede faltar en alguna vía (QGIS, tramo incompleto)? |
| Restricción | ¿La base tiene que rechazarlo aunque nadie pase por la aplicación? |
| Dónde más se valida | ¿Dominio, caso de uso o contrato? |

**Lista de verificación.**
- [ ] Cada entidad del diccionario tiene su tabla y su clave primaria.
- [ ] Cada «pertenece a» tiene su foránea y su comportamiento al borrar.
- [ ] Cada catálogo que la base debe proteger tiene su `CHECK`, con los códigos del catálogo.
- [ ] Lo que puede faltar en alguna vía admite nulo.
- [ ] El SQL generado se leyó antes de aplicarlo.

**Fuentes.** `Caso-De-Estudio.md` §3.1, §4, §7 y §8 (repo de guías, `01-Marco-De-Referencia/`); `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md`, pasos 5, 12 y 17, revisión `aa7a889`; [Microsoft Learn, *Indexes*](https://learn.microsoft.com/en-us/ef/core/modeling/indexes), consultado el 2026-12-09; `Directory.Packages.props` de la raíz del repo de guías (EF Core 10.0.12, nuget.org, 2026-12-08).

<a id="t-n2-1-1"></a>
### T-N2.1.1 Mapeo desde afuera

Marca PPS: esencial (Data Annotations, opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N2.7 (AC, ejemplo base: primera parte, pasos 5 y 6)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir la configuración de EF Core de una entidad en Infrastructure, de modo que la clase del dominio no cambie, y a reconocer el error que aparece cuando el mapeo se escribe dentro de la clase.

**Qué se necesita.** El esquema de [T-N2.1.4](#t-n2-1-4) y la regla de dependencia de [T-N1.2.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1): Domain no referencia a nadie.

`Tramo` no tiene atributos de base, no hereda de nada de EF Core y su proyecto no tiene paquetes. Sin embargo, EF Core lo guarda. Lo que lo permite es una clase aparte, en Infrastructure, que le describe a EF Core cómo es la tabla de `Tramo`. Esta sección muestra esa clase para las tres entidades, la clase que las reúne (el contexto) y la falla que aparece si se intenta escribir el mapeo en la entidad.

#### 2. Definición

**¿Cómo llega a ser una fila un objeto cuya clase no sabe nada de tablas?**

**Respuesta: con un mapeo declarado afuera: una configuración de EF Core, en Infrastructure, que dice qué tabla, qué columnas, qué clave y qué restricciones corresponden a la clase.**

Resuelve que Domain siga sin depender de la base: «EF Core guarda la Entity; pero el mapeo se declara afuera, y la Entity no se entera» (`ARQ`). `ARQ` es la guía de arquitectura .NET del repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md` (versión 2.5.0, revisión `19fa5b9`), y `LAB/` es la carpeta de su laboratorio, `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/`. En EF Core se escribe con la API fluida (*Fluent API*), una cadena de llamadas como `builder.Property(t => t.Codigo).HasMaxLength(10)`, dentro de una clase que implementa `IEntityTypeConfiguration<T>`. **Qué no es:** un modelo de persistencia aparte, una segunda clase `TramoFila` con una propiedad por columna que se copia de y hacia `Tramo`. Ese modelo «casi nunca hace falta» y se justifica cuando una base heredada tiene nombres o estructuras que no conviene arrastrar al dominio (`ARQ`). Tampoco es el repositorio, que usa el mapeo pero no lo declara ([T-N2.1.2](#t-n2-1-2)).

**¿Qué objeto reúne las configuraciones y sabe qué entidades guarda?**

**Respuesta: el contexto, una clase que hereda de `DbContext` y expone un `DbSet<T>` por entidad.**

Resuelve dónde se juntan las piezas: `TramosDbContext` lista `Zonas`, `Rutas` y `Tramos`, y en `OnModelCreating` aplica las configuraciones de su proyecto. **Qué no es:** la conexión a la base. El contexto no dice con qué base trabaja: lo decide quien lo registra, con las opciones que recibe; sin ellas no arma su modelo (paso 5, abajo). Qué es el contexto, cuánto vive y cómo sigue los cambios es de [T-N2.7.1](#t-n2-7-1) y [T-N2.7.2](#t-n2-7-2).

**¿Cómo se guarda un objeto de valor que en la base es una sola columna de texto?**

**Respuesta: con un conversor de valor, dos funciones que convierten al escribir y al leer.**

`CodigoDeTramo` es un objeto de valor ([U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4)); la columna es un texto de 10. «Value converters allow property values to be converted when reading from or writing to the database» ([Microsoft Learn, *Value Conversions*](https://learn.microsoft.com/en-us/ef/core/modeling/value-conversions)). Un nulo no pasa por el conversor: «A `null` value will never be passed to a value converter» (la misma página); por eso un tramo incompleto queda con la columna vacía. **Qué no es:** una validación de entrada. El conversor de este ejemplo llama a `CodigoDeTramo.Crear` al leer, y eso tiene un límite (parte 4).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | `TramoConfiguration` guarda el tramo sin tocar `Tramo` | C4: la superficie se guarda como su código del catálogo (1 o 2) |
| E2 | El bacheo suma su propia configuración en el mismo contexto (EJ-N2.14, [U-N2.7](#u-n2-7)) | — |
| E3 | Las filas que escribe QGIS se leen con el mismo mapeo: el conversor del código las reconstruye | C5: una fila con un código mal formado hace fallar toda lectura que traiga su código (límite de la parte 4, medido en EJ-N2.7, `SALIDA.md`, paso 22) |
| E4 | La migración se calcula desde estas configuraciones ([T-N2.3.1](#t-n2-3-1)) | — |
| E7 | No hay mapeo sin código; en I0 alcanza con el esquema de [T-N2.1.4](#t-n2-1-4) | C3: en I0 sólo el esquema dibujado; la configuración se escribe desde I2 ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E5, E6 · No aplica | E5 usa otra base local con su propio mapeo ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)); E6 es de la extensión `X` | — |

En C1 no hay diferencia de contenido: con B o con C, el mapeo va en Infrastructure. Con C, la tarea trae como verificación que la huella de Domain no cambie (criterio de esta guía), la que en el laboratorio de origen dice «`Domain.dll` es el mismo archivo, byte por byte, antes y después de cambiar la base de datos» (`ARQ`); se mide en [T-N2.1.2](#t-n2-1-2).

#### 4. Ejemplos concretos

**EJ-N2.7 (ejemplo base), primera parte.** Infrastructure suma el paquete `Microsoft.EntityFrameworkCore` (10.0.12, sin proveedor) y estos cuatro archivos, que se escriben a mano:

```csharp
// src/EJ-N2.7.Tramos.Infrastructure/Persistence/TramosDbContext.cs
using Microsoft.EntityFrameworkCore;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence;

/// <summary>
/// El contexto de EF Core: las tres entidades del diccionario y dónde se lee su configuración.
/// No dice con qué base trabaja: eso lo decide quien lo registra (las opciones que recibe).
/// </summary>
public class TramosDbContext : DbContext
{
    public TramosDbContext(DbContextOptions<TramosDbContext> options) : base(options) { }

    public DbSet<Zona> Zonas => Set<Zona>();

    public DbSet<Ruta> Rutas => Set<Ruta>();

    public DbSet<Tramo> Tramos => Set<Tramo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Lee todas las clases IEntityTypeConfiguration<T> de este proyecto (carpeta Configurations).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TramosDbContext).Assembly);
    }
}
```

```csharp
// src/EJ-N2.7.Tramos.Infrastructure/Persistence/Configurations/ZonaConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>Diccionario, fila «Zona»: clave Id; Nombre obligatorio, hasta 60 caracteres y único.</summary>
public class ZonaConfiguration : IEntityTypeConfiguration<Zona>
{
    public void Configure(EntityTypeBuilder<Zona> builder)
    {
        builder.HasKey(z => z.Id);

        // El número de zona lo da el organismo: la base no lo genera.
        builder.Property(z => z.Id).ValueGeneratedNever();

        builder.Property(z => z.Nombre)
            .IsRequired()
            .HasMaxLength(Zona.LargoMaximoDelNombre);

        builder.HasIndex(z => z.Nombre).IsUnique();
    }
}
```

```csharp
// src/EJ-N2.7.Tramos.Infrastructure/Persistence/Configurations/RutaConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Ruta»: clave Codigo (6 caracteres); Nombre obligatorio, hasta 100;
/// pertenece a una zona (ruta → zona), y una zona con rutas no se borra.
/// </summary>
public class RutaConfiguration : IEntityTypeConfiguration<Ruta>
{
    public void Configure(EntityTypeBuilder<Ruta> builder)
    {
        builder.HasKey(r => r.Codigo);

        builder.Property(r => r.Codigo)
            .HasMaxLength(Ruta.LargoDelCodigo)
            .ValueGeneratedNever();

        builder.Property(r => r.Nombre)
            .IsRequired()
            .HasMaxLength(Ruta.LargoMaximoDelNombre);

        builder.Property(r => r.ZonaId).IsRequired();

        // Uno a muchos sin navegaciones: la ruta guarda el número de su zona.
        builder.HasOne<Zona>()
            .WithMany()
            .HasForeignKey(r => r.ZonaId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

```csharp
// src/EJ-N2.7.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Tramo»: clave Id; Codigo de 10 caracteres, único y que puede faltar (tramo
/// incompleto); Superficie obligatoria; progresivas en km con tres decimales; pertenece a una ruta
/// (tramo → ruta). La clase Tramo no cambia por nada de esto: el mapeo vive aquí, en Infrastructure.
/// </summary>
public class TramoConfiguration : IEntityTypeConfiguration<Tramo>
{
    /// <summary>
    /// La clave foránea hacia la ruta. Tramo no tiene esa propiedad: es una propiedad «en la
    /// sombra» (shadow), que existe en el modelo y no en la clase. Su valor sale del código.
    /// </summary>
    public const string RutaCodigo = "RutaCodigo";

    public void Configure(EntityTypeBuilder<Tramo> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever(); // lo genera Tramo.Crear

        // CodigoDeTramo es un objeto de valor: se guarda su texto y se reconstruye con Crear,
        // que vuelve a comprobar el formato. Si el valor es nulo (tramo incompleto), queda nulo.
        builder.Property(t => t.Codigo)
            .HasConversion(
                codigo => codigo!.Valor,
                valor => CodigoDeTramo.Crear(valor))
            .HasMaxLength(10)
            .IsRequired(false);

        // Dos tramos no comparten código. El caso de uso ya lo controla (el alta); el índice
        // único es la segunda defensa, la que vale también para lo que llega desde QGIS.
        builder.HasIndex(t => t.Codigo).IsUnique();

        // Obligatoria, y sólo con los valores del catálogo. La restricción vive en la tabla: también la
        // cumple una fila que llega por fuera de la aplicación (QGIS). El texto entre comillas es el
        // nombre de la columna en PostgreSQL.
        builder.Property(t => t.Superficie).IsRequired();
        var superficies = string.Join(", ", Enum.GetValues<Superficie>().Select(s => (int)s));
        builder.ToTable(tabla => tabla.HasCheckConstraint(
            "CK_Tramos_Superficie", $"\"Superficie\" IN ({superficies})"));

        builder.Property(t => t.ProgresivaOrigenKm).HasPrecision(9, 3);
        builder.Property(t => t.ProgresivaDestinoKm).HasPrecision(9, 3);

        // tramo → ruta. Puede faltar mientras el tramo esté incompleto.
        builder.Property<string?>(RutaCodigo).HasMaxLength(Ruta.LargoDelCodigo);
        builder.HasOne<Ruta>()
            .WithMany()
            .HasForeignKey(RutaCodigo)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

⚠ `builder.ToTable(…HasCheckConstraint…)` pide el paquete relacional, que llega con el proveedor de PostgreSQL ([T-N2.2.1](#t-n2-2-1)); `var superficies = …` es C# con LINQ y compila sin él, pero sin la segunda instrucción sobra. La primera parte del ejemplo se corrió sin ellas (`SALIDA.md`, «Qué se corrió»); si escribís el archivo antes de sumar el proveedor, dejá afuera las dos y conservá `IsRequired()`.

Resultado esperado (paso 5): las 11 pruebas de Infrastructure en verde. El modelo impreso tiene las tres entidades con sus claves, la foránea en la sombra y los dos índices únicos ([T-N2.1.4](#t-n2-1-4)), y el contexto real, sin proveedor, responde «No database provider has been configured for this DbContext». La prueba `Zona_ruta_y_tramo_estan_en_Domain_y_Domain_no_referencia_EF_Core` imprime lo único que referencia Domain: `System.Runtime, System.Memory, System.Linq, System.Collections`.

**La falla provocada: el mapeo dentro de la entidad** (paso 6). Se agrega a `Tramo` el atributo de EF Core que declara el índice único (es la forma con *Data Annotations*, atributos sobre la clase, que la documentación muestra junto a la fluida: `[Index(nameof(Url), IsUnique = true)]`, [*Indexes*](https://learn.microsoft.com/en-us/ef/core/modeling/indexes)):

```csharp
[Microsoft.EntityFrameworkCore.Index(nameof(Codigo), IsUnique = true)]
public class Tramo
```

El build de Domain sale con código 1:

```text
Tramo.cs(7,12): error CS0234: The type or namespace name 'EntityFrameworkCore' does not exist in the namespace 'Microsoft' (are you missing an assembly reference?)
```

Domain no tiene el paquete, y esa es la protección: para que el atributo compile habría que sumarle EF Core a Domain, y la regla de dependencia lo prohíbe. Las *Data Annotations* son opcionales para la PPS y en esta guía no se usan en Domain.

**Un límite del conversor.** El conversor de `Codigo` llama a `CodigoDeTramo.Crear` cada vez que lee una fila. Si alguien escribe por SQL, o desde QGIS, un código que no respeta el formato, esa fila entra (la base no comprueba el formato, [T-N2.1.4](#t-n2-1-4)), y la consulta que la lea falla por la `DomainException` de `Crear`. Se midió con una sonda que escribe por SQL un tramo con el código `RX12` (EJ-N2.7, `SALIDA.md`, paso 22). La base aceptó la fila. Contar los tramos y buscar otro tramo por su código anduvieron. Leer todos los tramos, con seguimiento o sin él, y proyectar sólo el código fallaron. El llamador ve la excepción del dominio tal cual, sin otra de EF Core que la envuelva:

```text
Leer todos los tramos, sin seguimiento: FALLA
  Tramos.Domain.DomainException: El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
```

Una sola fila mal cargada basta para que falle la consulta entera, no sólo ese tramo. Llevar la regla del formato a la base lo decide el capítulo que integra QGIS (`Caso-De-Estudio.md` §8).

Dónde: `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/`, `SALIDA.md`, pasos 5 y 6, revisión `aa7a889`.

#### 5. Preguntas guía

- ¿Dónde se escribe el mapeo del tramo, y qué clase lo lee para armar el modelo?
  - *Pista:* los dos primeros conceptos de [T-N2.1.1, parte 2](#t-n2-1-1) y los cuatro archivos de EJ-N2.7 en la parte 4.
- Si mañana la columna `Codigo` se llama `cod_tramo`, ¿qué archivo cambia y cuál no?
  - *Pista:* el primer concepto de [T-N2.1.1, parte 2](#t-n2-1-1) y la configuración del tramo en la parte 4.
- ¿Qué pasaría con la regla de dependencia si `Tramo` llevara un atributo de EF Core, y cómo lo ves en la salida?
  - *Pista:* [T-N2.1.1, parte 4](#t-n2-1-1), «La falla provocada: el mapeo dentro de la entidad» (paso 6).
- Una consulta de tramos falla por el formato del código (el límite de la parte 4): ¿por dónde pudo entrar esa fila, y por qué la base la aceptó?
  - *Pista:* [T-N2.1.1, parte 4](#t-n2-1-1), «Un límite del conversor», y «Lo que la base no rechaza», al final de [T-N2.1.4, parte 4](#t-n2-1-4).
- ¿Cuándo no aplica? Cuando la base es de otro sistema, con nombres y estructuras que no conviene llevar al dominio: ahí un modelo de persistencia aparte se justifica (`ARQ`).
  - *Pista:* las «Fuentes» de [T-N2.1.1, parte 7](#t-n2-1-1), donde está `ARQ`.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `[Key]`, `[MaxLength]` o `[Index]` en las clases de Domain | Una `IEntityTypeConfiguration<T>` por entidad, en Infrastructure |
| Una clase `TramoFila` copiada a mano de `Tramo`, sin una base heredada que la pida | La entidad mapeada directo desde afuera |
| El contexto con la cadena de conexión escrita adentro | El contexto recibe sus opciones; quien lo registra elige la base |
| Los largos escritos dos veces, un número en el dominio y otro en la configuración, sin relación | La configuración usa las constantes del dominio (`Zona.LargoMaximoDelNombre`, `Ruta.LargoDelCodigo`) |

El ejemplo base cumple esta fila a medias, y conviene verlo. `ZonaConfiguration` y `RutaConfiguration` usan las constantes; `TramoConfiguration` escribe `HasMaxLength(10)` porque `CodigoDeTramo` no expone su largo (lo compara con `10` adentro de `Crear`), y escribe `HasPrecision(9, 3)` aunque `Tramo` ya tiene `DecimalesDeLaProgresiva`. Es la mejora pendiente del ejemplo: una constante pública en `CodigoDeTramo` y la precisión tomada de `Tramo`. El código de la guía no se cambia aquí, porque lo siguen los ejemplos que crecen sobre él.

**Antipatrones.** Sumarle EF Core a Domain «para poder poner un atributo»; poner reglas de negocio en un conversor; dar por hecho que lo que el conversor reconstruye ya pasó por la aplicación.

**Puntos clave.**
- El mapeo vive en Infrastructure; la entidad no se entera.
- El contexto junta las configuraciones; no es la conexión.
- Un objeto de valor de una sola columna se guarda con un conversor.
- Un conversor que valida al leer convierte una fila mal cargada en una consulta que falla: la excepción del dominio llega al llamador tal cual (medido en EJ-N2.7, paso 22).

#### 7. Anexo

Plantilla comentada de una configuración:

```csharp
public class <Entidad>Configuration : IEntityTypeConfiguration<<Entidad>>
{
    public void Configure(EntityTypeBuilder<<Entidad>> builder)
    {
        // ¿Qué la identifica? ¿Lo genera el sistema, el dominio o el organismo?
        builder.HasKey(e => e.<Clave>);
        // ¿Qué largo, precisión y obligatoriedad dice el diccionario?
        builder.Property(e => e.<Dato>).HasMaxLength(<n>).IsRequired();
        // ¿Hay un objeto de valor? ¿Cómo se escribe y cómo se reconstruye?
        // ¿De qué cuelga? ¿Qué pasa al borrar lo de arriba?
        builder.HasOne<<Padre>>().WithMany().HasForeignKey(<fk>).OnDelete(DeleteBehavior.Restrict);
        // ¿Qué no se puede repetir?
        builder.HasIndex(e => e.<Dato>).IsUnique();
    }
}
```

**Lista de verificación.**
- [ ] Domain sigue sin paquetes (`dotnet list … package`).
- [ ] Cada entidad tiene su configuración y el contexto las aplica todas.
- [ ] Las constantes de largo salen del dominio.
- [ ] El build de Domain con un atributo de EF Core falla con `CS0234`.

**Fuentes.** `ARQ`, en [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md` (versión 2.5.0, revisión `19fa5b9`, consultado el 2026-12-09); `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md`, pasos 5 y 6, revisión `aa7a889`; [Microsoft Learn, *Value Conversions*](https://learn.microsoft.com/en-us/ef/core/modeling/value-conversions), consultado el 2026-12-09; [*Indexes*](https://learn.microsoft.com/en-us/ef/core/modeling/indexes); `Caso-De-Estudio.md` §8.

<a id="t-n2-1-2"></a>
### T-N2.1.2 Repositorio como adaptador

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N2.1 (E) · EJ-N2.7 (AC, ejemplo base: primera parte, pasos 1 a 3)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir el adaptador del puerto `ITramoRepository` sobre EF Core y a demostrar, con la huella del ensamblado, que Domain no se volvió a compilar.

**Qué se necesita.** El puerto `ITramoRepository` ([T-N1.5.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2)), el repositorio falso de las pruebas del alta ([T-N1.5.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3)) y el contexto de [T-N2.1.1](#t-n2-1-1).

El alta del tramo ya funcionaba con un repositorio falso, que guardaba en una lista. Ahora hay que guardar en una base, y la pregunta es qué se toca. La respuesta de la arquitectura es: una clase nueva en Infrastructure y su registro; ni el dominio ni el caso de uso. Esta sección escribe esa clase y lo comprueba con un número que cambia si un archivo cambia en un solo byte.

#### 2. Definición

**¿Qué pieza cambio si el tramo pasa a guardarse en otro lado, y cuál no toco?**

**Respuesta: cambia el adaptador del repositorio, una clase de Infrastructure que implementa el puerto del dominio; Domain y Application no se tocan.**

Resuelve cambiar el almacenamiento «sin tocar Domain»: «Se reemplaza la implementación del Repository en Infrastructure y el registro en `Program.cs`; Domain no se recompila» (`ARQ`). Un **adaptador** es la clase que cumple el contrato de un puerto con una tecnología concreta: `TramoRepository` cumple `ITramoRepository` con EF Core. **Qué no es:** quien decide reglas. El repositorio «habla de objetos del negocio como si estuvieran en una colección en memoria —se le agregan y se le piden Entities— y no decide ninguna regla» (`ARQ`). Que el código no se repita es una regla del alta: el repositorio sólo contesta si existe. Tampoco es la entidad, que no cambia.

**¿Cómo sé, sin leer el código, que un proyecto no se volvió a compilar?**

**Respuesta: comparando la huella SHA-256 de su ensamblado antes y después, y buscando `Skipping target "CoreCompile"` en el build detallado.**

La huella SHA-256 es un número calculado a partir del contenido de un archivo: si coincide, el archivo es el mismo byte por byte (`ARQ` §5.3). `CoreCompile` es el paso de MSBuild que compila; «Skipping» dice que no hizo falta. **Qué no es:** una prueba que valga entre computadoras o entre versiones. La huella «depende del directorio de compilación y del parche exacto del compilador» (`ARQ` §5.3): sirve para comparar dentro de una misma copia del repo, con el mismo commit, no para comparar con la de esta guía.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo pasa del repositorio falso al de EF Core sin cambiar el caso de uso | — |
| E2 | El bacheo suma su repositorio con la misma forma | — |
| E3 | No aplica al repositorio: QGIS no pasa por la aplicación, escribe en la base | — |
| E4 | El mismo repositorio contra la base del contenedor; sólo cambia la configuración | — |
| E7 | La decisión de tener repositorio (o no) se registra como ADR ([U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)) | — |
| E5, E6 · No aplica | E5 guarda en el teléfono con su propio acceso a datos ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)); E6 es de la extensión `X` | — |

En C1, con B, el repositorio sale del diccionario y del puerto; con C, la tarea trae como verificación que la huella de Domain no cambie (criterio de esta guía; en el laboratorio, «`Domain.dll` es el mismo archivo, byte por byte, antes y después de cambiar la base de datos», `ARQ`). **Equivalencia con Spring.** Quien viene de Spring Data JPA (4.2.0) reconoce el puerto: allí «The central interface in the Spring Data repository abstraction is `Repository`. It takes the domain class to manage as well as the identifier type of the domain class as type arguments» ([Spring Data JPA, *Core concepts*](https://docs.spring.io/spring-data/jpa/reference/repositories/core-concepts.html)). Aquí el puerto lo escribe el dominio, sin heredar de una interfaz de la biblioteca, y el adaptador se escribe a mano en Infrastructure.

#### 4. Ejemplos concretos

**EJ-N2.1 (E).** Demuestra que cambiar el almacenamiento de memoria a SQLite no recompila Domain. Precondiciones: el laboratorio de la guía de arquitectura .NET de Lab-Documentos (público), con su repositorio en memoria. Resultado registrado: `Skipping target "CoreCompile"` para `MyProject.Domain` y dos huellas iguales, `7ce966b2…150987a` antes y después de sumar EF Core con SQLite (`LAB/capturas/L16-compilar-con-efcore.txt`); el mismo `POST` y `GET` responden `201` y `200` con el mismo contrato (`L17-mismo-contrato.txt`). Dónde: `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/` de Lab-Documentos, revisión `203ebd7`, SDK 10.0.400 (imagen `mcr.microsoft.com/dotnet/sdk:10.0`), 2026-09-18; el texto, en `ARQ` §5.3. No se vuelve a correr.

**EJ-N2.7 (ejemplo base).** El mismo experimento sobre el tramo, con EF Core sin proveedor. El adaptador, escrito a mano:

```csharp
// src/EJ-N2.7.Tramos.Infrastructure/Persistence/Repositories/TramoRepository.cs
using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Configurations;

namespace Tramos.Infrastructure.Persistence.Repositories;

/// <summary>
/// El adaptador del puerto ITramoRepository (Domain) sobre EF Core. Reemplaza al repositorio
/// falso de las pruebas del alta sin que Domain ni Application cambien. No decide reglas:
/// sólo traduce entre el tramo y lo que se guarda.
/// </summary>
public class TramoRepository : ITramoRepository
{
    private readonly TramosDbContext _context;

    public TramoRepository(TramosDbContext context) => _context = context;

    public Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Tramos.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        _context.Tramos.AnyAsync(t => t.Codigo == codigo, ct);

    public async Task AddAsync(Tramo tramo, CancellationToken ct = default)
    {
        await _context.Tramos.AddAsync(tramo, ct);

        // La ruta del tramo sale de su código (RN99990020 → RN9999). La entidad no conoce la
        // columna de la clave foránea: la completa el adaptador.
        _context.Entry(tramo).Property(TramoConfiguration.RutaCodigo).CurrentValue = tramo.Codigo?.Ruta;

        // El repositorio prepara y no confirma: confirma el caso de uso, con IUnidadDeTrabajo.
    }
}
```

`AddAsync` no escribe en la base: deja el tramo preparado en el contexto. Quién confirma es la pregunta de [T-N2.1.3](#t-n2-1-3). El puerto `ITramoRepository` y el caso de uso no cambian: son los de [U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) y [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5).

Resultado (pasos 1 a 3): el build de Domain solo da la huella `8350c99d…b0649e6`; el build de la solución entera, con EF Core en Infrastructure, imprime para Domain `Skipping target "CoreCompile" because all output files are up-to-date with respect to the input files.` y `sha256sum -c` responde `OK`. `dotnet list … package` dice de Domain «No packages were found for this framework», e Infrastructure referencia sólo Application y tiene un único paquete directo, `Microsoft.EntityFrameworkCore` 10.0.12. Las órdenes:

```bash
dotnet build src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj
sha256sum src/EJ-N2.7.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll > /tmp/huella-antes
dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -m:1 -v n > /tmp/build.log
grep -n 'CoreCompile:\|Skipping target "CoreCompile"\|Done Building Project.*(default targets)' /tmp/build.log
sha256sum -c /tmp/huella-antes
```

El `grep` busca tres cosas, porque «Skipping» solo no dice qué proyecto se saltó: cada `CoreCompile:` abre el paso de compilar de un proyecto, y la línea `Done Building Project` que sigue lo nombra. En la salida, el único `Skipping` está entre el primer `CoreCompile:` y el `Done Building Project` de `EJ-N2.7.Tramos.Domain.csproj`; los otros nueve proyectos sí compilan. `SALIDA.md` imprime la huella del paso 1; guardarla en un archivo es lo que permite el `sha256sum -c` del paso 2. La huella de tu corrida va a ser otra; lo que tiene que pasar es que las dos de tu copia coincidan.

Dónde: `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/`, `SALIDA.md`, pasos 1 a 3, revisión `aa7a889`.

#### 5. Preguntas guía

- ¿Qué regla no puede vivir en el repositorio del tramo, y dónde vive?
  - *Pista:* el «Qué no es» del primer concepto de [T-N2.1.2, parte 2](#t-n2-1-2) y el comentario del adaptador en la parte 4; las reglas del tramo, en [U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) y [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5).
- Te piden guardar los tramos en otro motor: ¿qué archivos tocás, qué archivos no, y cómo lo demostrás?
  - *Pista:* los dos conceptos de [T-N2.1.2, parte 2](#t-n2-1-2) y, en la parte 4, EJ-N2.1 y las órdenes de la huella de EJ-N2.7.
- ¿Por qué la huella de tu corrida no coincide con la de esta guía, y por qué eso no prueba nada?
  - *Pista:* el «Qué no es» del segundo concepto de [T-N2.1.2, parte 2](#t-n2-1-2) y el párrafo que sigue a las órdenes de la parte 4.
- ¿Quién llena `RutaCodigo`, y qué pasaría si nadie lo hiciera?
  - *Pista:* el adaptador de [T-N2.1.2, parte 4](#t-n2-1-2); qué pasa si falta, en la clave foránea de [T-N2.1.4, parte 2](#t-n2-1-4).
- ¿Cuándo no aplica? Cuando no hay reglas que proteger ni pruebas sin base que escribir: el repositorio «es opcional y se justifica por las pruebas y por aislar el dominio» (`ARQ`); una consulta de sólo lectura puede ir directo al contexto ([T-N2.1.5](#t-n2-1-5)).
  - *Pista:* la consulta que va directo al contexto, en [T-N2.1.5, parte 4](#t-n2-1-5).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El repositorio lanza «Ya existe un tramo con ese código» | El repositorio contesta `ExistsByCodigoAsync`; el caso de uso decide |
| «Cambié la base y Domain no cambió: lo miré en el editor» | Dos huellas iguales y `Skipping target "CoreCompile"` en la salida |
| El repositorio devuelve `IQueryable<Tramo>` y cada llamador arma su consulta | Métodos con nombre del negocio (`ExistsByCodigoAsync`) |
| El repositorio llama a `SaveChangesAsync` en cada `AddAsync` cuando el alta escribe varias cosas | Prepara; confirma el caso de uso ([T-N2.1.3](#t-n2-1-3)) |

**Antipatrones.** Un repositorio genérico que expone el contexto entero; reglas del dominio dentro del adaptador; comparar huellas entre computadoras.

**Puntos clave.**
- El puerto lo dicta el dominio; el adaptador lo cumple con EF Core.
- Cambiar el almacenamiento toca Infrastructure y el registro, nada más.
- La huella igual y `Skipping target "CoreCompile"` lo demuestran, dentro de la misma copia y el mismo commit.
- El repositorio prepara; no decide ni confirma.

#### 7. Anexo

Plantilla comentada de un adaptador de repositorio:

| Campo | Pregunta que lo completa |
| --- | --- |
| Interfaz que implementa | ¿Qué puerto del dominio cumple? |
| Dependencia | ¿Recibe el contexto por constructor, o lo crea él? (Lo recibe.) |
| Cada método | ¿Lo pide el puerto? ¿Lee, o prepara una escritura? |
| Datos en la sombra | ¿Hay columnas que la entidad no tiene y que el adaptador tiene que llenar? |
| Confirmación | ¿Confirma? Si el caso de uso puede escribir más de una cosa, no |

**Lista de verificación.**
- [ ] El adaptador está en Infrastructure e implementa el puerto del dominio.
- [ ] Ningún método decide una regla.
- [ ] La huella de Domain es la misma antes y después de sumar el adaptador.
- [ ] Las pruebas del alta siguen en verde con el repositorio falso.

**Fuentes.** `ARQ`, `L1715`, `L1717`, `L1727`, `L1799` y §5.3, en [`ARQ`](https://github.com/hdcm-dev/Lab-Documentos) (revisión `19fa5b9`), con las capturas `L16-compilar-con-efcore.txt` y `L17-mismo-contrato.txt` de `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/capturas/` (revisión `203ebd7`); `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md`, pasos 1 a 3, revisión `aa7a889`; [Spring Data JPA, *Core concepts*](https://docs.spring.io/spring-data/jpa/reference/repositories/core-concepts.html), consultado el 2026-12-09.

<a id="u-n2-7"></a>
## U-N2.7 EF Core: el `DbContext`, el seguimiento, las relaciones, la herencia y la consulta

Marca PPS: esencial (realiza [U-N2.1](#u-n2-1) y el patrón común de los elementos; T-N2.7.6: quien viene de procedimientos almacenados los sigue llamando, ahora desde el contexto) · opcional (TPT y TPC en detalle)

**Qué es.** En [U-N2.1](#u-n2-1) el tramo quedó mapeado a una tabla, pero todavía no se dijo quién recuerda lo que cambiaste ni cómo decide qué `INSERT`, `UPDATE` o `DELETE` mandar. Esta unidad abre ese mecanismo de EF Core: el objeto que lleva la cuenta, cuánto vive y cómo sigue cada cambio; después, cómo un bacheo sabe de qué tramo es, cómo se guardan varios tipos de elemento que comparten un patrón común y cómo se trae un tramo con sus bacheos; al final, el SQL que no escribe EF Core: consultas escritas a mano, funciones y procedimientos de la base, llamados desde el mismo contexto. Se lee partida: la apertura (dos temas) va dentro de U-N2.1, después de [T-N2.1.2](#t-n2-1-2) y antes de [T-N2.1.3](#t-n2-1-3), para que el contexto y el seguimiento estén definidos antes de confirmar y de leer sin seguimiento; el cierre (cuatro temas), después de [U-N2.2](#u-n2-2), cuando ya hay una base PostgreSQL.

**Para quién.** El practicante que da de alta y edita un bacheo sobre el tramo que dejó E1 (escenario E2), y el que tiene que decidir cómo se guardan los seis tipos de elemento del caso antes de escribirlos. Sirve igual con el desarrollo tradicional o con SDD (contexto C1): cambia cómo se pide la evidencia, no el código. Los ids de escenario (E1 a E7) y de contexto (C1 a C5) son los del marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Anotar, para el alta, la edición y la baja de un bacheo, el estado de cada entidad antes y después de cada `SaveChangesAsync` y el SQL que sale; mapear la relación tramo–bacheos con su regla de borrado; argumentar si el patrón común se guarda como jerarquía y con qué estrategia, y traer un tramo con sus bacheos sin pasar la entidad a la pantalla; mandar SQL propio sin que un dato de afuera entre como texto, llamar a un procedimiento dentro de la transacción del contexto y leer una función de la base. Se comprueba reproduciendo los pasos 3 y 4 de EJ-N2.14 y las variantes de T-N2.7.6 de EJ-N2.17 contra su `SALIDA.md`, con la pregunta de identificación de la unidad («dado un estado, decir qué SQL sale») y con el punto 3 de la definición de terminado del Plan de Trabajo de la PPS: «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla».

**Qué hay que saber antes.**
- Apertura: [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (guía 1, núcleo de «El arranque de una aplicación .NET»): registrar un servicio en el contenedor; [T-N1.3.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3) (guía 1, «Ciclos de vida»): Scoped y Singleton; [T-N2.1.1](#t-n2-1-1) (esta guía, «Mapeo desde afuera»): el contexto `TramosDbContext` y la configuración del tramo.
- Cierre: [U-N2.1](#u-n2-1) entera (con [T-N2.1.3](#t-n2-1-3) y [T-N2.1.5](#t-n2-1-5)) y [U-N2.2](#u-n2-2) (el proveedor de PostgreSQL).
- Para [T-N2.7.6](#t-n2-7-6): SQL de PostgreSQL al nivel de un `SELECT`, una función y un `CALL`, que se da por sabido. El procedimiento del ejemplo se recibe hecho: cómo se escribe está en [T-N2.9.3](#t-n2-9-3), opcional, que no hace falta leer antes.
- La herencia de clases de C#, que usa [T-N2.7.4](#t-n2-7-4): la enseña [T-N1.0.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-0-2) (`DomainException : Exception`), y [T-N2.1.1](#t-n2-1-1) la usa al heredar de `DbContext`. La clase abstracta (`abstract`), base de la jerarquía de T-N2.7.4, no la enseña ninguna sección anterior: se da por sabida.
- Los datos del caso (el tramo `RN99990020`, el bacheo del km 3,25, el catálogo de estado y los seis tipos de elemento) se dan hechos en `Caso-De-Estudio.md`.

**Temas.** Apertura: [T-N2.7.1 El `DbContext` y su vida](#t-n2-7-1) · [T-N2.7.2 Seguimiento de cambios](#t-n2-7-2). Cierre: [T-N2.7.3 Relaciones](#t-n2-7-3) · [T-N2.7.4 Herencia: TPH, TPT y TPC](#t-n2-7-4) · [T-N2.7.5 Consulta con relaciones y proyección](#t-n2-7-5) · [T-N2.7.6 SQL propio desde EF Core: consultas, funciones y procedimientos](#t-n2-7-6)

<a id="t-n2-7-1"></a>
### T-N2.7.1 El `DbContext` y su vida

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N2.14 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`); EJ-N1.3 (E, guía 1: ver [T-N1.10.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-3)) · Se reproduce después de [T-N2.2.1](#t-n2-2-1), que pone la base PostgreSQL

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir cuánto vive el objeto de EF Core que recuerda lo que cambiaste, quién lo crea y quién lo descarta, y por qué no hay uno solo para toda la aplicación.

**Qué se necesita.** El `TramosDbContext` de [T-N2.1.1](#t-n2-1-1); registrar un servicio ([U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10)) y distinguir Scoped de Singleton ([T-N1.3.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3)).

En [T-N2.1.1](#t-n2-1-1) escribiste una clase que hereda de `DbContext` y dice cómo se guardan la zona, la ruta y el tramo. Esa clase no es sólo configuración: cada instancia lleva la cuenta de lo que leyó y de lo que le pediste guardar. Por eso importa cuánto vive. Si vive poco (un pedido), lo que recuerda es lo de ese pedido; si vive para siempre, mezcla lo de todos. Esta sección define el contexto, muestra la línea que lo registra en el laboratorio y la falla que aparece cuando un servicio que vive para siempre lo pide. El contexto que sale de aquí es el que sigue los cambios en [T-N2.7.2](#t-n2-7-2).

#### 2. Definición

**¿Qué objeto de EF Core entrega las entidades que lee de la base, recuerda qué les pasó y, cuando se lo pedís, manda los cambios?**

**Respuesta: el contexto, una instancia de una clase que hereda de `DbContext` (en el caso, `TramosDbContext`).**

Resuelve tener un solo lugar que sepa qué hay que escribir: «Each DbContext instance tracks changes made to entities. These tracked entities in turn drive the changes to the database when SaveChanges is called» ([Microsoft Learn, *Change Tracking*](https://learn.microsoft.com/en-us/ef/core/change-tracking/)). **Qué no es:** una conexión abierta. En EJ-N2.14, dos pruebas arman el contexto con `UseNpgsql()` sin cadena de conexión, así que no hay adónde conectarse, y pasan en el paso 3 (`SALIDA.md`, paso 3: 14 en verde en Infrastructure). Tampoco es el repositorio: el repositorio ([T-N2.1.2](#t-n2-1-2)) es el adaptador que el dominio conoce; el contexto es lo que el adaptador usa por dentro, y el dominio no lo ve.

**¿Cuánto tiene que vivir ese objeto, y quién decide cuándo nace y cuándo se descarta?**

**Respuesta: lo que dura una unidad de trabajo corta; en una API, un pedido, y lo decide el contenedor de servicios, que lo registra Scoped con `AddDbContext`.**

Microsoft lo dice así: «DbContext is designed to represent a short-lived unit-of-work», y la vida que propone es: crear el contexto, seguir algunas entidades, cambiarlas, llamar a `SaveChanges` y descartarlo (*dispose*, liberar el objeto y lo que tiene tomado); «disposing the DbContext is *the normal way* to stop tracking entities» (*Change Tracking*). Scoped quiere decir una instancia por ámbito, y en ASP.NET Core cada pedido HTTP es un ámbito ([T-N1.3.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3)). **Qué no es:** un objeto para toda la aplicación. Un servicio Singleton que recibe el contexto en su constructor lo retendría para siempre: es la dependencia cautiva de [T-N1.3.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3). Con la validación del contenedor encendida, armarlo falla: en EJ-N2.14 la prueba comprueba que el mensaje dice `Cannot consume scoped service 'Tramos.Infrastructure.Persistence.TramosDbContext'`, y pasa. Que `AddDbContext` registra el contexto como Scoped sale de esa misma prueba: si lo registrara Singleton, no habría nada que rechazar.

```mermaid
flowchart LR
  P1["Pedido 1"] --> A1["Ámbito 1"] --> C1["TramosDbContext (a)"]
  P2["Pedido 2"] --> A2["Ámbito 2"] --> C2["TramosDbContext (b)"]
  S["Servicio Singleton"] -. "no lo puede recibir" .-> C1
```

Cada pedido tiene su contexto, y los dos no comparten lo que recuerdan. El artefacto que deja esta sección, un contexto por pedido, es el que la pregunta siguiente pone a trabajar: ¿cómo sabe ese contexto qué `UPDATE` escribir si sólo cambiaste una propiedad? ([T-N2.7.2](#t-n2-7-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo usa el contexto del pedido: el repositorio agrega el tramo y la unidad de trabajo lo confirma con el mismo contexto ([T-N2.1.3](#t-n2-1-3)) | C4: no cambia; la superficie es una propiedad más |
| E2 | El alta del bacheo lee el tramo y agrega el bacheo en el mismo contexto: si fueran dos contextos, el segundo no sabría nada del primero | C1: ver el párrafo de abajo |
| E3 | No aplica: QGIS escribe directo en la base ([T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)), sin ningún contexto de EF Core | — |
| E4, E6, E7 | No aplica: levantar el sistema en otra computadora, revisar en oficina o descender del problema a las tareas no deciden cuánto vive el contexto | — |
| E5 | No aplica: fuera del compromiso; el cliente sin conexión no usa el contexto del servidor | C2: cliente MAUI |

En C1, con el desarrollo tradicional (B) el practicante escribe el registro y lo prueba como en EJ-N2.14; con SDD (C), «un contexto por pedido, nunca dentro de un Singleton» entra en la especificación como restricción y la tarea pide la prueba de validación como evidencia (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.14 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`).** Lo usan también [T-N2.7.2](#t-n2-7-2), [T-N2.7.3](#t-n2-7-3) y [T-N2.7.5](#t-n2-7-5).
- **Demuestra** el alta, la edición y la baja de un bacheo sobre un tramo contra PostgreSQL, con el estado de cada entidad antes y después de cada `SaveChangesAsync` y el SQL que EF Core manda; la relación tramo–bacheos; una consulta con `Include` y otra proyectada, y cuatro fallas provocadas. Aquí se usan las dos pruebas de la vida del contexto.
- **Precondiciones.** El SDK de `global.json` (10.0.403), o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; los paquetes de `Directory.Packages.props` de la raíz del repositorio (EF Core 10.0.12; en las pruebas de Infrastructure, además, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3). Para las pruebas con base, un PostgreSQL (la corrida usó `postgis/postgis:18-3.7`) y su conexión en la variable `ConnectionStrings__TramosPruebas`, que es sólo de las pruebas. **Esas pruebas borran y vuelven a crear la base que nombra la variable.** Sin la variable, quedan ignoradas.
- **De dónde viene.** Es la cadena de código del tramo en este paso: una copia de la primera parte de EJ-N2.7 (zona, ruta y tramo modelados y configurados desde el diccionario, sin proveedor), a la que se suman el bacheo, su configuración y las pruebas. No trae la segunda parte de EJ-N2.7 ([U-N2.3](#u-n2-3)): Infrastructure sigue sin proveedor, no hay migración y cada prueba crea la base con `EnsureCreated`. El paso siguiente de la cadena, EJ-N3.3, une esta carpeta con la segunda parte de EJ-N2.7 y suma la migración de los bacheos.
- **Resultado esperado.** Sin base, 66 pruebas en verde (42 en Domain, 8 en Application, 14 en Infrastructure y 2 en WebAPI); con base, 74. Sin la variable, las 8 con base quedan `Skipped`, no fallan.
- **Dónde.** `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/` del repositorio de guías (`README.md` y `SALIDA.md`), revisión `883da15`; corrida del 2026-12-09 con el SDK 10.0.403 y `postgis/postgis:18-3.7`, digest `sha256:d15ce495…3f21269`.

Cómo se corre, desde la carpeta del ejemplo (cómo levantar la base y el SDK en contenedores está en su `SALIDA.md`):

```bash
dotnet test EJ-N2.14-Seguimiento-Y-Relaciones.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test tests/EJ-N2.14.Tramos.Infrastructure.Tests/EJ-N2.14.Tramos.Infrastructure.Tests.csproj \
  --filter "Category=Base" --logger "console;verbosity=detailed"            # con base, con la salida de cada prueba
```

La clave `guias` es la de la base de prueba del ejemplo, sin datos reales; una clave de verdad no se escribe en una orden ([T-N6.1.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-3)).

Las dos pruebas de la vida del contexto, completas (`tests/EJ-N2.14.Tramos.Infrastructure.Tests/Seguimiento/VidaDelContextoTests.cs`):

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.Seguimiento;

/// <summary>
/// Cuánto vive el contexto: uno por ámbito (un pedido, en la WebAPI), y nunca dentro de un Singleton.
/// No piden base: el contenedor de servicios valida los tiempos de vida al armarse, sin abrir ninguna conexión.
/// </summary>
public class VidaDelContextoTests
{
    private static readonly ServiceProviderOptions ConValidacion = new() { ValidateScopes = true, ValidateOnBuild = true };

    [Test]
    public void Falla_el_contexto_dentro_de_un_Singleton_no_pasa_la_validacion()
    {
        var servicios = new ServiceCollection();
        servicios.AddDbContext<TramosDbContext>(o => o.UseNpgsql());
        servicios.AddSingleton<RegistroDeBacheos>();

        var ex = Assert.Throws<AggregateException>(() => servicios.BuildServiceProvider(ConValidacion));
        TestContext.Out.WriteLine($"{ex!.GetType().Name}: {ex.Message}");

        Assert.That(ex.Message, Does.Contain("Cannot consume scoped service 'Tramos.Infrastructure.Persistence.TramosDbContext'"));
    }

    [Test]
    public void Con_AddScoped_cada_ambito_tiene_su_propio_contexto()
    {
        var servicios = new ServiceCollection();
        servicios.AddDbContext<TramosDbContext>(o => o.UseNpgsql());
        servicios.AddScoped<RegistroDeBacheos>();
        using var proveedor = servicios.BuildServiceProvider(ConValidacion);

        using var pedido1 = proveedor.CreateScope();
        using var pedido2 = proveedor.CreateScope();
        var a = pedido1.ServiceProvider.GetRequiredService<RegistroDeBacheos>().Contexto;
        var a2 = pedido1.ServiceProvider.GetRequiredService<TramosDbContext>();
        var b = pedido2.ServiceProvider.GetRequiredService<RegistroDeBacheos>().Contexto;
        TestContext.Out.WriteLine($"mismo ámbito, el mismo contexto: {ReferenceEquals(a, a2)}; otro ámbito, otro contexto: {!ReferenceEquals(a, b)}");

        Assert.That(a, Is.SameAs(a2));
        Assert.That(a, Is.Not.SameAs(b));
    }

    /// <summary>Un servicio que guarda el contexto que recibe.</summary>
    public class RegistroDeBacheos(TramosDbContext contexto)
    {
        public TramosDbContext Contexto => contexto;
    }
}
```

`ConValidacion` enciende las dos validaciones de tiempos de vida del contenedor, `ValidateScopes` y `ValidateOnBuild`; según el comentario de la prueba, el contenedor revisa así los registros al armarse, sin abrir ninguna conexión. Resultado registrado: el paso 3 de `SALIDA.md` termina con `Passed!  - Failed:     0, Passed:    14, Skipped:     0, Total:    14` en Infrastructure, y estas dos están entre las 14. El paso 3 corre sin salida detallada: el mensaje completo de la excepción no está capturado, y lo único comprobado es que contiene el texto de la aserción.

En las pruebas con base, cada paso usa un contexto nuevo, y el proveedor se elige al armar las opciones, no en el contexto:

```csharp
private TramosDbContext Nuevo() =>
    new(new DbContextOptionsBuilder<TramosDbContext>()
        .UseNpgsql(_conexion)
        .LogTo(_sql.Filtro, _sql.Registrar)
        .Options);
```

Y cada prueba lo descarta al terminar con `await using var db = Nuevo();`: ésa es la vida de cinco pasos que propone Microsoft, escrita a mano porque en una prueba no hay contenedor ni pedido.

**EJ-N1.3 (E).** En el laboratorio de la guía de arquitectura, el contexto se registra en una línea: `services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));` (`MyProject/src/Backend/MyProject.Infrastructure/DependencyInjection.cs:L13`, en Lab-Documentos, repositorio público, revisión `19fa5b9`; el archivo cambió por última vez en el commit `203ebd7`). Usa SQLite; el caso usa PostgreSQL, y en él la misma línea pasa a `UseNpgsql` con la segunda parte de EJ-N2.7 (`src/EJ-N2.7.Tramos.Infrastructure/DependencyInjection.cs:L22`, [U-N2.3](#u-n2-3)). La línea de registro y su lugar en `Program.cs` se enseñan en [T-N1.10.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-3); aquí sólo importa qué registra: un contexto por ámbito.

#### 5. Preguntas guía

- En tu alta de bacheo, ¿en qué línea nace el contexto y en cuál se descarta? Si la respuesta es «nunca», ¿quién lo descarta por vos?
  - *Pista:* el segundo concepto de [T-N2.7.1, parte 2](#t-n2-7-1) y, en la parte 4, el `await using var db = Nuevo();` de las pruebas con base.
- Te pasan un servicio registrado con `AddSingleton` que recibe `TramosDbContext` en su constructor: ¿qué pasa al armar el contenedor con validación, y qué cambiás: el servicio o el contexto?
  - *Pista:* las dos pruebas de la vida del contexto (`ConValidacion`), en [T-N2.7.1, parte 4](#t-n2-7-1), con las órdenes para correrlas.
- Un repositorio crea su propio contexto con `new` en cada método. ¿Qué pasa cuando el caso de uso llama a la unidad de trabajo para confirmar, si la unidad de trabajo tiene otro contexto?
  - *Pista:* la cita del primer concepto de [T-N2.7.1, parte 2](#t-n2-7-1) y el párrafo que sigue a `UnidadDeTrabajo`, en [T-N2.1.3, parte 4](#t-n2-1-3).
- ¿Cuándo no aplica? Cuando la escritura no pasa por EF Core: QGIS contra la base, o el DAO de [U-N2.9](#u-n2-9), que maneja su propia conexión. Y, fuera de una API, en una consola o en una prueba no hay pedido: la vida del contexto la marca tu propio `using`.
  - *Pista:* el `await using` de las pruebas con base, en [T-N2.7.1, parte 4](#t-n2-7-1), y el DAO de [U-N2.9](#u-n2-9).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un contexto en un campo `static` «para no crearlo cada vez» | Un contexto por pedido, que recibe quien lo necesita por constructor |
| Un servicio Singleton que recibe el contexto, y el contenedor sin validación | El servicio que usa el contexto, registrado Scoped; `ValidateOnBuild` encendido en desarrollo |
| «El contexto es la conexión: la cierro al terminar» | «El contexto lleva la cuenta de los cambios; al descartarlo, deja de seguir entidades» |

**Antipatrones.** Compartir un contexto entre pedidos (mezcla lo que cada uno cambió); crear un contexto por método del repositorio (la confirmación de [T-N2.1.3](#t-n2-1-3) no ve lo que preparó otro contexto); apagar la validación del contenedor para que la falla «desaparezca».

**Puntos clave.**
- El contexto es una unidad de trabajo corta: nace, sigue, guarda y se descarta.
- En una API, un contexto por pedido: `AddDbContext` lo registra Scoped.
- Dentro de un Singleton es una dependencia cautiva, y la validación del contenedor lo rechaza.
- El proveedor (SQLite, PostgreSQL) se elige al armar las opciones, no en la clase del contexto.

#### 7. Anexo

Plantilla comentada del registro, en Infrastructure:

```csharp
// ¿Qué contexto se registra? El de esta capa, que conoce la configuración de las entidades.
// ¿Con qué proveedor y qué conexión? Los elige quien arranca la aplicación, no el contexto.
// ¿Cuánto vive? Scoped, uno por pedido: lo pone AddDbContext; no se cambia a Singleton.
services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(cadenaDeConexion));

// ¿Quién lo usa? Sólo servicios Scoped (o Transient) de esta capa: repositorios y unidad de trabajo.
services.AddScoped<ITramoRepository, TramoRepository>();
services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
```

| Campo | Pregunta que lo completa |
| --- | --- |
| El tipo del contexto | ¿Qué clase hereda de `DbContext` y aplica la configuración de esta capa? |
| El proveedor | ¿Contra qué motor corre, y dónde se elige? |
| La cadena de conexión | ¿De dónde sale (configuración o variable de entorno), y qué pasa si falta? |
| Quién lo recibe | ¿Cada servicio que lo pide vive igual o menos que él? |

**Lista de verificación.**
- [ ] El contexto se registra una sola vez, con `AddDbContext`.
- [ ] Ningún servicio Singleton lo recibe por constructor.
- [ ] El contenedor se arma con `ValidateOnBuild` en desarrollo, o una prueba como la de EJ-N2.14 lo comprueba.
- [ ] Fuera del contenedor (pruebas, consola), cada `new` del contexto tiene su `using`.

**Fuentes.**
- Microsoft Learn, [*Change Tracking - EF Core*](https://learn.microsoft.com/en-us/ef/core/change-tracking/), consultada el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/MyProject/src/Backend/MyProject.Infrastructure/DependencyInjection.cs`.
- Repositorio de guías, revisión `883da15`: `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/` (`SALIDA.md`, 2026-12-09); revisión `aa7a889`: `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/`.

<a id="t-n2-7-2"></a>
### T-N2.7.2 Seguimiento de cambios

Marca PPS: esencial · Escenarios: E2, E1 · Ejemplos: EJ-N2.14 (AC, con `SALIDA.md`; ver [T-N2.7.1](#t-n2-7-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A anotar el estado de cada entidad antes y después de guardar, y a decir, con ese estado, qué SQL va a salir.

**Qué se necesita.** El contexto de [T-N2.7.1](#t-n2-7-1) y la clase `Bacheo`, que se escribe aquí.

Seguir (en inglés, *tracking*) es que el contexto registre qué entidades le entregó la base o le diste vos, y qué les pasó desde entonces. Con eso, al guardar, el contexto sabe a cuáles insertar, a cuáles actualizar y a cuáles borrar, y de cada una qué columnas tocar. Esta sección define el seguimiento y los cinco estados de una entidad, y los muestra en el alta, la edición y la baja de un bacheo, medidos contra PostgreSQL. La tabla de estados que sale de aquí es la evidencia que pide la metodología de la unidad, y la que usan la confirmación ([T-N2.1.3](#t-n2-1-3)) y la lectura sin seguimiento ([T-N2.1.5](#t-n2-1-5)), que vienen después.

#### 2. Definición

**¿Cómo sabe EF qué `UPDATE` escribir si sólo cambié una propiedad del tramo?**

**Respuesta: por el seguimiento de cambios: el contexto guarda el valor original de cada propiedad de lo que sigue y, al guardar, manda sólo lo que cambió.**

«EF Core tracks changes at the property level. For example, if only a single property value is modified, then a database update will change only that value» (*Change Tracking*). En EJ-N2.14 el área de un bacheo se cambió dos veces antes de guardar, y salió un solo `UPDATE "Bacheos" SET "AreaM2" = @p0`, con el último valor. **Qué no es:** la confirmación. Seguir es llevar la cuenta; confirmar es mandarla a la base con `SaveChangesAsync`, y eso, junto con la unidad de trabajo, es de [T-N2.1.3](#t-n2-1-3). Tampoco es la consulta sin seguimiento ([T-N2.1.5](#t-n2-1-5)): ésa lee sin llevar la cuenta, a propósito.

**¿Qué marca lleva cada objeto para que, al guardar, el contexto sepa si insertarlo, actualizarlo, borrarlo o dejarlo como está?**

**Respuesta: su estado de entidad (`EntityState`), uno de cinco: Detached, Added, Unchanged, Modified o Deleted.**

| Estado | Qué dice Microsoft (*Change Tracking*) | Al guardar |
| --- | --- | --- |
| `Detached` | «not being tracked by the DbContext» | nada |
| `Added` | «new and have not yet been inserted into the database» | `INSERT` |
| `Unchanged` | «have *not* been changed since they were queried from the database. All entities returned from queries are initially in this state» | nada |
| `Modified` | «have been changed since they were queried from the database» | `UPDATE` |
| `Deleted` | «exist in the database, but are marked to be deleted when SaveChanges is called» | `DELETE` |

Una entidad entra al seguimiento cuando la devuelve una consulta, cuando se la entregás al contexto con `Add`, `Attach` o `Update`, o cuando el contexto la «detecta» nueva y conectada a una entidad que ya sigue (*Change Tracking*, «How to track entities»). **Qué no es:** un dato de la entidad ni de la base. El estado vive en el contexto, y otro contexto puede tener la misma fila en otro estado. Y no hay que confundirlo con el `Estado` del bacheo (`Detectado`, `Reparado`), que es un dato del negocio que sale del catálogo del caso: marcar un bacheo reparado cambia su `Estado` y deja la entidad en `Modified`.

```mermaid
stateDiagram-v2
  [*] --> Detached: Bacheo.Crear
  Detached --> Added: Add
  Added --> Unchanged: SaveChangesAsync, INSERT
  Unchanged --> Modified: CorregirArea o MarcarReparado
  Modified --> Unchanged: SaveChangesAsync, UPDATE (no impreso)
  Unchanged --> Deleted: Remove
  Deleted --> Detached: SaveChangesAsync, DELETE
```

Es el recorrido medido en EJ-N2.14, salvo la vuelta de `Modified` a `Unchanged`: esa flecha es la regla de Microsoft para `Modified` y su `UPDATE`, y el estado posterior no se imprimió (SIN VERIFICAR, ver la tabla de la parte 4). El artefacto que deja esta sección es la tabla de estados del bacheo; la pregunta siguiente ya no es qué le pasó al bacheo sino cómo sabe de qué tramo es ([T-N2.7.3](#t-n2-7-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Corregir un tramo leído es cambiar propiedades de una entidad seguida: sale un `UPDATE` sólo de lo que cambió (regla de Microsoft; en el caso se midió con el bacheo, no con el tramo) | C4: cambiar la superficie es cambiar una propiedad; que salga un `UPDATE` sólo de `"Superficie"`: SIN VERIFICAR, no se corrió |
| E2 | El alta, la edición y la baja de un bacheo, con el estado de cada entidad y su SQL, medidos | C1: ver el párrafo de abajo |
| E3 | No aplica: lo que QGIS escribe no pasa por ningún contexto, y ningún estado lo registra | — |
| E4, E6, E7 | No aplica: no hay entidades en juego | — |
| E5 | No aplica: fuera del compromiso; el cliente sin conexión guarda en el teléfono, en otra base ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)), y no pasa por el contexto del servidor | — |

En C1, con B el practicante anota el estado de cada entidad antes de cada `SaveChangesAsync` y lo compara con el SQL de EJ-N2.14; con C, la tarea pide esa tabla como evidencia (la metodología de esta unidad). La plantilla de la tabla está en la parte 7.

#### 4. Ejemplos concretos

**EJ-N2.14 (ver [T-N2.7.1](#t-n2-7-1)).** Aquí se usan las pruebas de alta, edición y baja y la falla del `Add` olvidado.

La clase que el practicante escribe a mano, en Domain (`src/EJ-N2.14.Tramos.Domain/Bacheo.cs`):

```csharp
namespace Tramos.Domain;

/// <summary>
/// Un bacheo (un daño del pavimento registrado en el inventario) en un punto de un tramo.
/// Es el primero de los elementos que «cuelgan del tramo». Diccionario de datos v1 del caso, fila «Bacheo»:
/// progresiva dentro del tramo, área mayor que cero, y nace detectado.
/// </summary>
public class Bacheo
{
    public Guid Id { get; private set; }

    /// <summary>El tramo al que pertenece: el dato que guarda la base (clave foránea).</summary>
    public Guid TramoId { get; private set; }

    /// <summary>
    /// El mismo tramo, como objeto (navegación). Puede estar en null aunque TramoId tenga valor:
    /// EF Core no lo trae si la consulta no lo pide.
    /// </summary>
    public Tramo? Tramo { get; private set; }

    /// <summary>Dónde está, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaKm { get; private set; }

    /// <summary>Superficie del daño, en metros cuadrados.</summary>
    public decimal AreaM2 { get; private set; }

    public EstadoDeBacheo Estado { get; private set; }

    // Constructor privado: un bacheo se crea con Crear, que hace cumplir las reglas.
    private Bacheo() { }

    public static Bacheo Crear(Tramo tramo, decimal progresivaKm, decimal areaM2)
    {
        ArgumentNullException.ThrowIfNull(tramo);
        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
            throw new DomainException(
                $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.");
        ValidarArea(areaM2);

        return new Bacheo
        {
            Id = Guid.NewGuid(),
            TramoId = tramo.Id,
            Tramo = tramo,
            ProgresivaKm = progresivaKm,
            AreaM2 = areaM2,
            Estado = EstadoDeBacheo.Detectado,
        };
    }

    public void CorregirArea(decimal areaM2)
    {
        ValidarArea(areaM2);
        AreaM2 = areaM2;
    }

    public void MarcarReparado()
    {
        if (Estado == EstadoDeBacheo.Reparado)
            throw new DomainException("El bacheo ya está reparado.");
        Estado = EstadoDeBacheo.Reparado;
    }

    private static void ValidarArea(decimal areaM2)
    {
        if (areaM2 <= 0)
            throw new DomainException("El área del bacheo tiene que ser mayor que cero.");
    }
}
```

Y su catálogo de estado (`src/EJ-N2.14.Tramos.Domain/EstadoDeBacheo.cs`), con los valores ILUSTRATIVOS del catálogo del caso:

```csharp
namespace Tramos.Domain;

/// <summary>
/// El estado de un bacheo: el catálogo de estado del caso de estudio. Valores ILUSTRATIVOS: el organismo
/// todavía no dio los suyos.
/// </summary>
public enum EstadoDeBacheo
{
    // Empieza en 1, como Superficie: el 0 quiere decir «nadie lo eligió».
    Detectado = 1,
    Reparado = 2,
}
```

Las reglas de `Crear`, `CorregirArea` y `MarcarReparado` son del dominio ([T-N1.4.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-1)) y no saben nada de EF Core: el seguimiento las observa desde afuera.

**El alta.** Extracto de `tests/EJ-N2.14.Tramos.Infrastructure.Tests/Seguimiento/SeguimientoConBaseTests.cs` (el archivo completo, con la preparación de la base y la impresión de los estados, está en la carpeta del ejemplo):

```csharp
await using var db = Nuevo();
var tramo = await db.Tramos.SingleAsync(t => t.Id == _tramoId);
Estados(db, "después de leer el tramo");

var bacheo = Bacheo.Crear(tramo, 3.25m, 1.80m);
Linea($"El bacheo recién creado, antes de Add: {db.Entry(bacheo).State}");

db.Bacheos.Add(bacheo);
Estados(db, "después de Add y antes de SaveChangesAsync");

var filas = await db.SaveChangesAsync();
Linea($"SaveChangesAsync devolvió {filas}");
Estados(db, "después de SaveChangesAsync");
```

`db.Entry(bacheo).State` pregunta el estado de una entidad; `Estados(…)` recorre `db.ChangeTracker.Entries()`, lo que el contexto sigue. Salida registrada (paso 4 de `SALIDA.md`):

```text
SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @_tramoId
     LIMIT 2
     @_tramoId = 93470201-052b-4cd6-be82-539c897a8585
-- Estados después de leer el tramo:
   tramo RN99990020       Unchanged
   El bacheo recién creado, antes de Add: Detached
-- Estados después de Add y antes de SaveChangesAsync:
   bacheo en km 3.25      Added
   tramo RN99990020       Unchanged
SQL> INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")
     VALUES (@p0, @p1, @p2, @p3, @p4);
     @p0 = 4939aa0c-dd46-47dc-a673-076a06260385
     @p1 = 1.80
     @p2 = 1
     @p3 = 3.25
     @p4 = 93470201-052b-4cd6-be82-539c897a8585
   SaveChangesAsync devolvió 1
-- Estados después de SaveChangesAsync:
   tramo RN99990020       Unchanged
   bacheo en km 3.25      Unchanged
```

El estado `Detectado` viaja como `@p2 = 1`, su código del catálogo. Los identificadores cambian en cada corrida.

**La edición: dos cambios de la misma propiedad.** La prueba lee el bacheo con su tramo, corrige el área a 2,10 y después a 2,40, imprime `ChangeTracker.DebugView.LongView` (la vista del contexto que muestra, por entidad, el valor original y el actual de cada propiedad) y guarda:

```text
-- Estados después de cambiar el área dos veces:
   bacheo en km 3.250     Modified  (propiedades modificadas: AreaM2)
   tramo RN99990020       Unchanged
   ChangeTracker.DebugView.LongView (valor original y actual de cada propiedad):
   Bacheo {Id: 686be314-b203-4a7d-92f4-bc4df60bf21c} Modified
    Id: '686be314-b203-4a7d-92f4-bc4df60bf21c' PK
    AreaM2: 2.40 Modified Originally 1.80
    Estado: 'Detectado'
    ProgresivaKm: 3.250
    TramoId: '0fd81824-720b-4eda-9d13-5801138e4ded' FK
  Tramo: {Id: 0fd81824-720b-4eda-9d13-5801138e4ded}
Tramo {Id: 0fd81824-720b-4eda-9d13-5801138e4ded} Unchanged
    Id: '0fd81824-720b-4eda-9d13-5801138e4ded' PK
    Codigo: 'RN99990020'
    ProgresivaDestinoKm: 12.500
    ProgresivaOrigenKm: 0.000
    RutaCodigo: 'RN9999' FK
    Superficie: 'Pavimentada'

SQL> UPDATE "Bacheos" SET "AreaM2" = @p0
     WHERE "Id" = @p1;
     @p1 = 686be314-b203-4a7d-92f4-bc4df60bf21c
     @p0 = 2.40
   SaveChangesAsync devolvió 1
   El mismo bacheo pasa a reparado (mismo contexto):
-- Estados después de MarcarReparado:
   bacheo en km 3.250     Modified  (propiedades modificadas: Estado)
   tramo RN99990020       Unchanged
SQL> UPDATE "Bacheos" SET "Estado" = @p0
     WHERE "Id" = @p1;
     @p1 = 686be314-b203-4a7d-92f4-bc4df60bf21c
     @p0 = 2
   SaveChangesAsync devolvió 1
   Leído con un contexto nuevo: área 2.40 m², Reparado
```

Responde las dos preguntas guía de la unidad: si cambiás dos veces la misma propiedad, sale un solo `UPDATE` con el último valor (`AreaM2: 2.40 Modified Originally 1.80`: el 2,10 intermedio no quedó en ningún lado); y si sólo cambió el bacheo, el tramo sigue `Unchanged` y no sale SQL para él. Un detalle que se ve: el bacheo recién creado dice «km 3.25», y el leído de la base, «km 3.250», porque la columna tiene precisión 9,3 y el valor vuelve con tres decimales.

**La baja:**

```text
-- Estados después de Remove:
   bacheo en km 3.250     Deleted
SQL> DELETE FROM "Bacheos"
     WHERE "Id" = @p0;
     @p0 = 032bcdd7-aa64-42b4-b8d0-4bee35145fb7
   SaveChangesAsync devolvió 1
-- Estados después de SaveChangesAsync:
   (el contexto no sigue ninguna entidad)
   El bacheo borrado, ahora: Detached
```

**La falla provocada: el `Add` olvidado.** La prueba crea el bacheo con `Bacheo.Crear(tramo, 7.00m, 0.50m)` sobre un tramo que el contexto sigue, no llama a `Add` y guarda:

```text
   SaveChangesAsync devolvió 0; el bacheo nuevo está Detached
SQL> SELECT count(*)::int
     FROM "Bacheos" AS b
     WHERE b."TramoId" = @_tramoId
     @_tramoId = c38c1c9b-ecc2-4133-ab40-1f1b394869a5
   Bacheos del tramo en la base: 0
```

Sin error y sin ningún comando: `SaveChangesAsync` devolvió 0. Que el bacheo apunte a un tramo seguido no alcanza, porque el tramo no tiene una lista de bacheos por la que el contexto pueda «detectarlo» (la relación, en [T-N2.7.3](#t-n2-7-3)). La pista es el 0.

**Resumen medido, la tabla de la metodología:**

| Paso | Entidad | Antes de `SaveChangesAsync` | SQL registrado | Después |
| --- | --- | --- | --- | --- |
| Alta | bacheo | `Added` | `INSERT INTO "Bacheos"` (devolvió 1) | `Unchanged` |
| Alta | tramo | `Unchanged` | ninguno | `Unchanged` |
| Edición (área dos veces) | bacheo | `Modified` (`AreaM2`) | un `UPDATE` de `"AreaM2"`, con 2.40 | `Unchanged` (no se imprimió: SIN VERIFICAR) |
| Reparado | bacheo | `Modified` (`Estado`) | un `UPDATE` de `"Estado"`, con 2 | — |
| Baja | bacheo | `Deleted` | `DELETE FROM "Bacheos"` (devolvió 1) | `Detached` |
| `Add` olvidado | bacheo | `Detached` | ninguno (devolvió 0) | `Detached` |

Dónde: `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/SALIDA.md`, paso 4, revisión `883da15`. El SQL lo anota un registrador de la prueba enganchado con `LogTo` al armar las opciones (`Seguimiento/RegistroDeSql.cs`); cómo se registra el SQL en una aplicación es de [T-N2.8.3](#t-n2-8-3).

#### 5. Preguntas guía

- Para tu alta de bacheo, ¿qué estado tiene cada entidad antes de `SaveChangesAsync`, y qué comando esperás por cada una? Escribilo antes de correr y comparalo con el registro.
  - *Pista:* la tabla de estados de [T-N2.7.2, parte 2](#t-n2-7-2), «El alta» en la parte 4 y la plantilla de la parte 7; las órdenes, en [T-N2.7.1, parte 4](#t-n2-7-1).
- ¿Qué estado tiene el tramo si sólo cambié uno de sus bacheos? ¿Y qué SQL sale para él?
  - *Pista:* la salida de «La edición: dos cambios de la misma propiedad», en [T-N2.7.2, parte 4](#t-n2-7-2): mirá la línea del tramo.
- ¿Qué SQL sale si cambio dos veces la misma propiedad antes de guardar?
  - *Pista:* el primer concepto de [T-N2.7.2, parte 2](#t-n2-7-2) y «La edición: dos cambios de la misma propiedad», en la parte 4.
- `SaveChangesAsync` devolvió 0 y no hubo error: ¿qué tres cosas revisás?
  - *Pista:* la tabla de estados de [T-N2.7.2, parte 2](#t-n2-7-2) y «La falla provocada: el `Add` olvidado», en la parte 4; otras dos causas, en la falla provocada de [T-N2.1.5, parte 4](#t-n2-1-5) y en la cita del primer concepto de [T-N2.7.1, parte 2](#t-n2-7-1).
- ¿Cuándo no aplica? Cuando sólo se lee para mostrar: el seguimiento es trabajo de más, y la lectura va sin seguimiento ([T-N2.1.5](#t-n2-1-5)) o proyectada ([T-N2.7.5](#t-n2-7-5)). Y cuando escribe otro, como QGIS, que no pasa por el contexto.
  - *Pista:* [T-N2.1.5, parte 2](#t-n2-1-5) y el segundo concepto de [T-N2.7.5, parte 2](#t-n2-7-5).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Guardé y no pasó nada: EF anda mal» | «`SaveChangesAsync` devolvió 0 y el bacheo está `Detached`: faltó el `Add`» |
| «Cambié el área; EF actualiza el bacheo entero» | «El bacheo está `Modified` sólo en `AreaM2`: el `UPDATE` toca esa columna» |
| La tabla de estados escrita después de correr, copiando el registro | La tabla escrita antes, como predicción, y comparada con el SQL registrado |

**Antipatrones.** Confundir el estado de EF (`Modified`) con el estado del negocio (`Reparado`); leer sin seguimiento, cambiar la entidad y esperar un `UPDATE` (lo que el contexto no sigue está `Detached`, y al guardar no tiene acción); confiar en que `SaveChangesAsync` termine sin excepción, sin mirar cuántas filas devolvió.

**Puntos clave.**
- Seguir es llevar la cuenta, por entidad y por propiedad; guardar es mandarla.
- Cinco estados: `Added` da `INSERT`, `Modified` da `UPDATE`, `Deleted` da `DELETE`; `Unchanged` y `Detached`, nada.
- Lo que no se entregó al contexto, ni se leyó con él, no se guarda.
- El número que devuelve `SaveChangesAsync` es evidencia: 0 es una pista, no un éxito.

#### 7. Anexo

Plantilla comentada de la tabla de estados, la evidencia que pide la metodología (con B, para comparar; con C, para adjuntar a la tarea). No tiene archivo propio en la guía: se completa aquí.

| Paso | Entidad | Estado antes de guardar | Propiedades modificadas | SQL esperado | SQL registrado | Filas que devolvió | Estado después |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ¿Qué operación de la historia (HC-5, HC-6)? | ¿Qué objeto? | ¿Qué dice `db.Entry(x).State`? | ¿Cuáles marcó el contexto? | ¿Qué comando predigo, antes de correr? | ¿Qué anotó el registro? | ¿Qué devolvió `SaveChangesAsync`? | ¿Qué dice después? |

**Lista de verificación.**
- [ ] Cada fila tiene el estado antes y después, leído del contexto, no supuesto.
- [ ] La columna «SQL esperado» se llenó antes de correr.
- [ ] Toda diferencia entre esperado y registrado tiene una explicación.
- [ ] Hay al menos una fila con una entidad que no cambió y no produjo SQL.
- [ ] Si `SaveChangesAsync` devolvió 0, la tabla dice por qué.

**Fuentes.**
- Microsoft Learn, [*Change Tracking - EF Core*](https://learn.microsoft.com/en-us/ef/core/change-tracking/).
- Repositorio de guías, revisión `883da15`: `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/` (`src/EJ-N2.14.Tramos.Domain/Bacheo.cs`, `tests/…/Seguimiento/SeguimientoConBaseTests.cs` y `SALIDA.md`, 2026-12-09).
- `Caso-De-Estudio.md`, diccionario v1 (bacheo) y catálogo de estado.

<a id="u-n2-1-continuacion"></a>
## U-N2.1 (continuación) Modelo relacional, mapeo, confirmación, repositorio y consulta

Viene de [U-N2.1](#u-n2-1); se lee después de la apertura de [U-N2.7](#u-n2-7) ([T-N2.7.1](#t-n2-7-1), el contexto y su vida, y [T-N2.7.2](#t-n2-7-2), el seguimiento de cambios). Las dos secciones que siguen usan lo que esa apertura enseña: que el contexto anota cada entidad que entrega y su estado (`Added`, `Unchanged`, `Modified`, `Deleted` o `Detached`), y que ese registro decide qué SQL sale.

<a id="t-n2-1-3"></a>
### T-N2.1.3 Confirmación y unidad de trabajo

Marca PPS: esencial (transacciones explícitas, opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N2.2 (E) · EJ-N2.3 (E) · EJ-N2.7 (AC, ejemplo base: el código, primera parte; el SQL del alta, segunda parte, paso 17)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir en qué momento lo preparado en memoria pasa a la base, quién lo decide, y a reconocer el síntoma de no confirmar.

**Qué se necesita.** El repositorio de [T-N2.1.2](#t-n2-1-2), que prepara sin confirmar, y los estados de [T-N2.7.2](#t-n2-7-2). La salida con PostgreSQL se lee aquí y se reproduce después de [T-N2.2.1](#t-n2-2-1) y [T-N2.3.1](#t-n2-3-1), que instalan el proveedor y crean la base.

Que el repositorio haya «agregado» el tramo no quiere decir que el tramo esté en la base. Hasta que alguien confirma, lo único que existe es una anotación en el contexto. Esta sección muestra qué pasa cuando nadie confirma (la API dice que creó, y la lista sigue vacía), quién tiene que confirmar en el alta del tramo, y por qué una sola confirmación al final protege a las demás escrituras.

#### 2. Definición

**¿En qué momento lo que cambié en memoria pasa a la base?**

**Respuesta: cuando alguien llama a `SaveChangesAsync`: el contexto traduce a SQL todo lo que tiene anotado y lo manda junto.**

Resuelve el error de creer que `Add` guarda: «`Add` solo marca la Entity para insertar, y nada confirmó el cambio» (`ARQ` §5.5); «la escritura se confirma con `SaveChangesAsync`» (`ARQ`). Por omisión, todo lo de una llamada va en una transacción: «all changes in a single call to `SaveChanges` are applied in a transaction. If any of the changes fail, then the transaction is rolled back and none of the changes are applied to the database» ([Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions)). Una **transacción** es un grupo de operaciones que la base aplica entero o no aplica. **Qué no es:** el repositorio, que prepara pero no confirma; ni el seguimiento de cambios, que anota pero no escribe ([T-N2.7.2](#t-n2-7-2)).

**¿Quién decide confirmar, si un alta puede escribir más de una cosa?**

**Respuesta: el caso de uso, a través de una unidad de trabajo: un puerto que confirma de una vez lo que los repositorios prepararon, cuando todas las reglas pasaron.**

Esta pregunta ya la respondió [T-N1.5.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2), con una unidad de trabajo falsa: aquí se repasa en una línea y se agrega lo nuevo, el adaptador sobre `SaveChangesAsync` y la transacción. La confirmación sube al caso de uso «cuando un Use Case modifica más de un Aggregate, o más de una instancia, que deben quedar guardados juntos; con una sola escritura, el Repository puede confirmar» (`ARQ`); en el caso de estudio, el alta del tramo confirma en el caso de uso, con `IUnidadDeTrabajo`, y no el controlador de la API, desde EJ-N1.13. **Qué no es:** una transacción explícita. La unidad de trabajo junta los cambios y confirma una vez; la transacción explícita, `BeginTransactionAsync`, sirve para que varias confirmaciones, o una confirmación y una consulta, vayan juntas, y es opcional para la PPS. El contraste con un acceso a datos tradicional que le pasa la transacción a cada método es de [U-N2.9](#u-n2-9).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo confirma una vez, después de preguntar por la ruta y por el código | — |
| E2 | El alta del bacheo y el cambio de estado de su tramo se confirman juntos o no se confirman ([T-N1.5.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-4), [U-N2.9](#u-n2-9)) | — |
| E3 | No aplica a la aplicación: QGIS confirma con su propia conexión | — |
| E4 | Sin cambios: la confirmación es la misma con cualquier base | — |
| E7 | Qué escrituras van juntas se decide en la historia, antes del código | C1 |
| E5, E6 · No aplica | E5 guarda localmente y envía después, con su propia transacción local ([T-N13.6.2](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-2)); E6 es de la extensión `X` | — |

En C1 no hay diferencia de contenido. Con B, el practicante anota quién confirma en cada caso de uso; con C, la especificación lo fija como restricción («el caso de uso confirma una vez»).

#### 4. Ejemplos concretos

**EJ-N2.2 (E).** Demuestra el síntoma de no confirmar. Precondiciones: el laboratorio de EJ-N2.1, con el repositorio que confirma en cada `AddAsync`. Se reemplaza `SaveChangesAsync` por `await Task.CompletedTask`. Resultado registrado: el `POST` responde `HTTP/1.1 201 Created` y el `GET` siguiente, `200 OK` con `[]`; con la línea restituida, el producto aparece (`LAB/capturas/L18-sin-savechanges.txt` y `L18-corregido-con-savechanges.txt`). La API dice que creó porque el caso de uso terminó sin errores; la base no se enteró. Dónde: Lab-Documentos, `…/Dot-NET-Arquitectura-Lab/capturas/`, revisión `203ebd7`, SDK 10.0.400, 2026-09-18; el texto, en `ARQ` §5.5.

**EJ-N2.3 (E).** Demuestra la confirmación en el caso de uso cuando el alta escribe varias cosas. Precondiciones: la variante `Pedidos` del laboratorio, con `Application/Common/IUnitOfWork.cs`. Resultado registrado: en cada rechazo (`DomainException`), los contadores no se mueven, «pedidos guardados: 1, confirmaciones: 1»; el escenario válido confirma una sola vez (`Variantes/capturas/V02-registrar-pedido.txt`). Dónde: Lab-Documentos, `…/Dot-NET-Arquitectura-Lab/Variantes/Pedidos/`, revisión `203ebd7`, SDK 10.0.400, 2026-09-19; el texto, en `ARQ` §4.10 y §4.11.

**EJ-N2.7 (ejemplo base).** El puerto, en Application, es el de EJ-N1.13, sin cambios ([T-N1.5.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2)); se repite para leerlo al lado de su adaptador. Lo que se escribe a mano en esta sección es el adaptador, en Infrastructure:

```csharp
// src/EJ-N2.7.Tramos.Application/IUnidadDeTrabajo.cs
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

```csharp
// src/EJ-N2.7.Tramos.Infrastructure/Persistence/UnidadDeTrabajo.cs
using Tramos.Application;

namespace Tramos.Infrastructure.Persistence;

/// <summary>
/// El adaptador del puerto IUnidadDeTrabajo: confirma, en una sola llamada a SaveChangesAsync, todo lo que
/// los repositorios dejaron preparado en el mismo contexto. Quién lo llama, y cuándo, lo decide el caso de uso.
/// </summary>
public class UnidadDeTrabajo : IUnidadDeTrabajo
{
    private readonly TramosDbContext _context;

    public UnidadDeTrabajo(TramosDbContext context) => _context = context;

    public Task<int> ConfirmarAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
```

El caso de uso es el de EJ-N1.13 ([U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5)), sin cambios; la confirmación es su última línea:

```csharp
// src/EJ-N2.7.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs (fragmento)
if (!await _rutas.ExisteAsync(codigo.Ruta, ct))
    throw new DomainException($"La ruta {codigo.Ruta} no existe.");

if (await _repository.ExistsByCodigoAsync(codigo, ct))
    throw new DomainException($"Ya existe un tramo con el código {codigo}.");

var tramo = Tramo.Crear(codigo, command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
await _repository.AddAsync(tramo, ct);

// Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
await _unidadDeTrabajo.ConfirmarAsync(ct);
return tramo.Id;
```

Para que el repositorio y la unidad de trabajo compartan lo preparado, los dos reciben el mismo contexto: se registran con el mismo ciclo de vida, uno por pedido ([T-N2.7.1](#t-n2-7-1); el registro, `AddInfrastructure`, es de [T-N2.2.1](#t-n2-2-1)).

Resultado sin base (primera parte, paso 4): las 8 pruebas de Application en verde, con una unidad de trabajo falsa que cuenta confirmaciones; entre ellas, `El_alta_valida_guarda_el_tramo_confirma_una_vez_y_devuelve_su_id` y una por cada rechazo, que termina en «no guarda nada».

Resultado con PostgreSQL (segunda parte, paso 17, prueba `El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT`): el caso de uso manda dos consultas y, al confirmar, un solo `INSERT`:

```text
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN9999'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99990030'
SQL> INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
     …
     @p4 = 'RN9999'
     @p5 = 2
Tramo RN99990030, estado después del alta: Unchanged; RutaCodigo = RN9999
```

`RutaCodigo` lo completó el adaptador; después de confirmar, el tramo queda `Unchanged`, porque la base ya tiene lo mismo que la memoria. Con la ruta `RN1234`, que no existe, sale sólo la primera consulta y `DomainException: La ruta RN1234 no existe.`, sin `INSERT` (mismo paso). Cómo responde la API a esa excepción (422) es de la guía 1, N3 (`Caso-De-Estudio.md`, HC-2).

**Transacción explícita (opcional).** Cuando dos confirmaciones tienen que quedar juntas, la documentación oficial muestra `await using var transaction = await context.Database.BeginTransactionAsync();` con `await transaction.CommitAsync();` al final, y advierte: «For most applications, this default behavior is sufficient. You should only manually control transactions if your application requirements deem it necessary» ([*Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions)). Ningún ejemplo de esta guía la corre: el alta del tramo confirma una vez y no la necesita.

Cómo se reproduce el paso 17, cuando ya están el proveedor ([T-N2.2.1](#t-n2-2-1)) y la migración ([T-N2.3.1](#t-n2-3-1)): desde la carpeta del ejemplo, adentro del contenedor del SDK (cómo se abren la base y el SDK está en `SALIDA.md`, «Segunda parte · Qué se corrió»):

```bash
dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx
dotnet test tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj --no-build --filter "Category=Base" --logger "console;verbosity=detailed"
```

Dónde: EJ-N2.7, `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/`, `SALIDA.md`, pasos 4 y 17, revisión `aa7a889`.

#### 5. Preguntas guía

- ¿Qué pasa si nadie confirma, y por qué la API igual responde `201`?
  - *Pista:* EJ-N2.2, en [T-N2.1.3, parte 4](#t-n2-1-3), y el primer concepto de la parte 2.
- ¿Cuándo la confirmación sube del repositorio al caso de uso, y cómo lo sabés mirando la historia?
  - *Pista:* el segundo concepto de [T-N2.1.3, parte 2](#t-n2-1-3) y EJ-N2.3 en la parte 4.
- El alta del bacheo guarda el bacheo y cambia el estado del tramo, y la segunda escritura falla: ¿qué queda en la base si se confirmó una vez al final, y qué si se confirmó en cada repositorio?
  - *Pista:* el segundo concepto de [T-N2.1.3, parte 2](#t-n2-1-3); en la parte 4, EJ-N2.3 y «Transacción explícita (opcional)».
- ¿Por qué el repositorio y la unidad de trabajo tienen que recibir el mismo contexto?
  - *Pista:* el párrafo que sigue a `UnidadDeTrabajo`, en [T-N2.1.3, parte 4](#t-n2-1-3), y el primer concepto de [T-N2.7.1, parte 2](#t-n2-7-1).
- ¿Cuándo no aplica? Cuando el caso de uso hace una sola escritura y nadie más la compone: el repositorio puede confirmar, como en el laboratorio (`ARQ`). Y una lectura no confirma nada ([T-N2.1.5](#t-n2-1-5)).
  - *Pista:* EJ-N2.2, en [T-N2.1.3, parte 4](#t-n2-1-3): el repositorio que confirma en cada `AddAsync`.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El `POST` dio 201, se guardó» | «Dio 201 y el `GET` devolvió `[]`: nadie confirmó» |
| El controlador llama a `SaveChangesAsync` después del caso de uso | El caso de uso confirma con `IUnidadDeTrabajo`, una vez, al final |
| Cada repositorio confirma su parte de un alta de dos escrituras | Los repositorios preparan; una sola confirmación |
| `BeginTransactionAsync` en cada alta «por las dudas» | La transacción por omisión de `SaveChangesAsync`; la explícita, sólo si se necesita |

**Antipatrones.** Confirmar antes de que pasen todas las reglas; confirmar en un lugar que no conoce la regla (el controlador, el repositorio); creer que el estado `Added` es un dato guardado.

**Puntos clave.**
- `Add` marca; `SaveChangesAsync` escribe.
- Una llamada a `SaveChangesAsync` va entera o no va.
- En el caso de estudio confirma el caso de uso, con `IUnidadDeTrabajo`.
- La transacción explícita es opcional; el contraste con el DAO es de [U-N2.9](#u-n2-9).

#### 7. Anexo

Plantilla comentada de la decisión de confirmación, una fila por caso de uso:

| Campo | Pregunta que lo completa |
| --- | --- |
| Caso de uso | ¿Qué quiere hacer el usuario? |
| Escrituras | ¿Qué entidades agrega, cambia o borra? |
| ¿Van juntas? | ¿Qué queda mal en la base si una entra y la otra no? |
| Quién confirma | ¿El caso de uso (varias escrituras) o el repositorio (una sola)? |
| Transacción explícita | ¿Hay más de una confirmación, o una consulta que tenga que ver lo mismo? Si no, no |

**Lista de verificación.**
- [ ] Ningún repositorio que participe de un alta de varias escrituras llama a `SaveChangesAsync`.
- [ ] El caso de uso confirma una sola vez, después de todas sus reglas.
- [ ] Cada rechazo de las pruebas termina sin confirmar.
- [ ] El repositorio y la unidad de trabajo comparten el contexto.

**Fuentes.** `ARQ`, `L1799`, §4.10, §4.11 y §5.5, en [`ARQ`](https://github.com/hdcm-dev/Lab-Documentos) (revisión `19fa5b9`), con las capturas `capturas/L18-sin-savechanges.txt`, `capturas/L18-corregido-con-savechanges.txt` y `Variantes/capturas/V02-registrar-pedido.txt` de `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/` (revisión `203ebd7`); `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md`, pasos 4 y 17, revisión `aa7a889`; [Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions), consultado el 2026-12-09; `Caso-De-Estudio.md`, HC-2.

<a id="t-n2-1-5"></a>
### T-N2.1.5 Consulta de sólo lectura

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N2.7 (AC, ejemplo base: el código, primera parte; la salida, segunda parte, paso 17)

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer datos para mostrarlos sin que el contexto los anote para una escritura, y a reconocer qué pasa si alguien cambia lo que se leyó así.

**Qué se necesita.** El seguimiento de cambios de [T-N2.7.2](#t-n2-7-2) y la confirmación de [T-N2.1.3](#t-n2-1-3). La salida con PostgreSQL se lee aquí y se reproduce después de [T-N2.2.1](#t-n2-2-1) y [T-N2.3.1](#t-n2-3-1), que instalan el proveedor y crean la base.

La primera historia del caso es de consulta: «cuando pido las rutas de la zona 1, entonces veo `RN9999` y `RN9998`, y no veo `RH0001`» (`Caso-De-Estudio.md`, HC-1). Quien consulta no va a cambiar nada, y el Plan de Trabajo de la PPS incluye en el compromiso la «consulta de zonas y rutas iniciales». Leer con seguimiento haría que el contexto guarde una copia de cada ruta para comparar después. Esta sección escribe la lectura sin seguimiento, la pone al lado de la lectura con seguimiento y muestra la falla: un cambio sobre lo leído así no se guarda, y nadie avisa.

#### 2. Definición

**¿Cómo leo las rutas de una zona sin que nada quede preparado para escribirse?**

**Respuesta: con una consulta sin seguimiento, `AsNoTracking()`: el contexto entrega las entidades y no las anota.**

Resuelve la lectura para mostrar: «No-tracking queries are useful when the results are used in a read-only scenario. They're generally quicker to execute because there's no need to set up the change tracking information» ([Microsoft Learn, *Tracking vs. No-Tracking Queries*](https://learn.microsoft.com/en-us/ef/core/querying/tracking)). **Qué no es:** la consulta con seguimiento, que es la que EF Core hace por omisión: «A tracking query means any changes to entity instances are persisted by `SaveChanges`» (la misma página). Tampoco es el endpoint que publica la consulta, que es de la guía 1, N3.

**¿Qué ve una lectura sin seguimiento de lo que agregué en memoria y todavía no confirmé?**

**Respuesta: nada: lee lo que está en la base.**

La documentación lo dice para los dos tipos de consulta: la sin seguimiento da «results based on what's in the database disregarding any local changes or added entities», y en la con seguimiento «Query results don't contain any entity which is added to the context but not yet saved to the database» (la misma página). **Qué no es:** una caché de lo que el usuario está cargando. EJ-N2.7 no corrió este caso: la cita es de la documentación.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La consulta de rutas de una zona y la de tramos, para quien sólo consulta (nivel 1, definido en [T-N2.2.2](#t-n2-2-2)) | — |
| E2 | Antes de cargar el bacheo, el usuario elige el tramo de una lista leída sin seguimiento | — |
| E3 | Lo que QGIS escribió aparece en la próxima lectura, porque se lee de la base | C5: un tramo incompleto aparece sin código |
| E4 | Sin cambios | — |
| E7 | La historia de consulta (HC-1) se separa de las de alta desde el principio | C1 |
| E5, E6 · No aplica | E5 lee de la base local del teléfono ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)); E6 es de la extensión `X` | — |

En C1 no hay diferencia de contenido: con B o con C, la consulta es de sólo lectura. Con C, el criterio de HC-1 se vuelve una prueba con los datos del conjunto de ejemplo.

#### 4. Ejemplos concretos

**EJ-N2.7 (ejemplo base).** La consulta, escrita a mano en Infrastructure:

```csharp
// src/EJ-N2.7.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeRutas.cs
using Microsoft.EntityFrameworkCore;
using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Consultas;

/// <summary>
/// Consultas de sólo lectura sobre las rutas. Implementa el puerto IConsultaDeRutas que pide el alta
/// (¿existe la ruta?) y da las rutas de una zona. Lo que devuelve es para mostrar, no para cambiar:
/// por eso se lee sin seguimiento.
/// </summary>
public class ConsultaDeRutas : IConsultaDeRutas
{
    private readonly TramosDbContext _context;

    public ConsultaDeRutas(TramosDbContext context) => _context = context;

    /// <summary>¿Existe la ruta con este código? Lo pregunta el alta antes de crear el tramo.</summary>
    public Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default) =>
        _context.Rutas.AnyAsync(r => r.Codigo == codigoDeRuta, ct);

    /// <summary>Las rutas de una zona, ordenadas por código.</summary>
    public async Task<IReadOnlyList<Ruta>> DeLaZonaAsync(int zonaId, CancellationToken ct = default) =>
        await _context.Rutas
            // AsNoTracking: el contexto entrega las rutas y no se las anota. No guarda una copia de los
            // valores originales ni las deja preparadas para un UPDATE: si después alguien cambia una de
            // estas rutas y llama a SaveChangesAsync, no se escribe nada.
            .AsNoTracking()
            .Where(r => r.ZonaId == zonaId)
            .OrderBy(r => r.Codigo)
            .ToListAsync(ct);
}
```

El puerto `IConsultaDeRutas` de Application declara sólo `ExisteAsync`, que es lo que el alta necesita; `DeLaZonaAsync` es de la clase y la usa, en este paso, sólo la prueba. `AnyAsync` no devuelve entidades, así que no hay nada que seguir.

Resultado (segunda parte, paso 17), con el conjunto de ejemplo sembrado en la base de pruebas:

```text
SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
Rutas de la zona 1: RN9998 «Ruta del puerto», RN9999 «Ruta de ejemplo»
Estado de cada ruta: Detached, Detached
Entidades que sigue el contexto: 0
¿La misma ruta, leída dos veces, es el mismo objeto? False
Cambié el nombre de RN9998 y SaveChangesAsync devolvió 0, con 0 comandos SQL
En la base, RN9998 sigue «Ruta del puerto»
```

(extracto de la salida de la prueba; la consulta completa termina en `WHERE r."ZonaId" = @zonaId ORDER BY r."Codigo"`). Cumple el criterio de HC-1: aparecen `RN9998` y `RN9999`, y no `RH0001`, que es de la zona 2.

**La falla provocada.** Las tres últimas líneas son la falla: se llamó a `CambiarNombre` sobre una ruta leída sin seguimiento y se confirmó. `SaveChangesAsync` devolvió 0, sin SQL y sin error. Nada avisa: el cambio se pierde en silencio.

**El contraste, en el mismo paso** (prueba `Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE`), la misma lectura sin `AsNoTracking`:

| | Sin seguimiento (`AsNoTracking`) | Con seguimiento |
| --- | --- | --- |
| Estado de cada ruta | `Detached` | `Unchanged` |
| Entidades que sigue el contexto | 0 | 2 |
| Cambiar el nombre y confirmar | `SaveChangesAsync` devuelve 0, sin SQL | `Modified`; `UPDATE "Rutas" SET "Nombre" = @p0 WHERE "Codigo" = @p1`; devuelve 1 |

(`SALIDA.md`, «Segunda parte · Lo que sirve a quien escribe»). Por eso la regla de esta guía: lo que se lee para mostrar, sin seguimiento; lo que se lee para cambiar, con seguimiento, desde el repositorio (`TramoRepository.GetByIdAsync` no usa `AsNoTracking`, [T-N2.1.2](#t-n2-1-2)). El laboratorio hace lo mismo: `AsNoTracking()` «sirve a una Query, no a un Command que la modifica» (`ARQ` §5.5), y su captura V02 muestra «filas afectadas: 0» al cambiar un precio leído sin seguimiento (`Variantes/capturas/V02-registrar-pedido.txt`, revisión `203ebd7`).

Las pruebas con base corren contra PostgreSQL, con el proveedor de [T-N2.2.1](#t-n2-2-1) y la migración de [T-N2.3.1](#t-n2-3-1); cómo se levanta la base está en `SALIDA.md`, «Segunda parte · Qué se corrió».

La orden del paso 17, la misma de [T-N2.1.3](#t-n2-1-3), desde la carpeta del ejemplo:

```bash
dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx
dotnet test tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj --no-build --filter "Category=Base" --logger "console;verbosity=detailed"
```

Dónde: `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/`, `SALIDA.md`, paso 17, revisión `aa7a889`. El filtro de los tramos dados de baja se apoya en esta consulta y se enseña en [T-N2.5.2](#t-n2-5-2).

#### 5. Preguntas guía

- ¿Qué método del repositorio sólo lee, y cuál lee para cambiar? ¿Cuál lleva `AsNoTracking`?
  - *Pista:* la regla de esta guía, al final de [T-N2.1.5, parte 4](#t-n2-1-5), y `TramoRepository` en [T-N2.1.2, parte 4](#t-n2-1-2).
- ¿Qué devuelve la lectura si en la misma unidad agregué un tramo sin confirmar?
  - *Pista:* el segundo concepto de [T-N2.1.5, parte 2](#t-n2-1-5).
- Un usuario dice que corrigió el nombre de una ruta y «no se guardó, y no dio error»: ¿qué buscás primero en el código?
  - *Pista:* [T-N2.1.5, parte 4](#t-n2-1-5), «La falla provocada» y «El contraste».
- ¿Por qué dos lecturas sin seguimiento de la misma ruta dan dos objetos distintos, y cuándo te importa?
  - *Pista:* la línea «¿La misma ruta, leída dos veces, es el mismo objeto?» de la salida de [T-N2.1.5, parte 4](#t-n2-1-5) y la respuesta del primer concepto de la parte 2; cuándo importa, pensalo con la falla provocada de la parte 4.
- ¿Cuándo no aplica? Cuando lo leído se va a cambiar y confirmar en el mismo caso de uso: ahí se lee con seguimiento. Y cuando la consulta no devuelve entidades (un `AnyAsync`, una proyección a un DTO, [T-N2.7.5](#t-n2-7-5)): no hay nada que seguir.
  - *Pista:* la regla de esta guía, al final de [T-N2.1.5, parte 4](#t-n2-1-5), y la proyección de [T-N2.7.5, parte 2](#t-n2-7-5).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La pantalla de consulta lee con seguimiento «porque así anda» | La consulta de sólo lectura lleva `AsNoTracking()` |
| Se cambia una ruta leída sin seguimiento y se confía en `SaveChangesAsync` | Para cambiar, se lee con seguimiento desde el repositorio |
| «Se guardó: no dio error» | «`SaveChangesAsync` devolvió 1; con 0, no se escribió nada» |

**Antipatrones.** Mezclar en un mismo método la lectura para mostrar y la lectura para cambiar; ignorar el número que devuelve `SaveChangesAsync`; desactivar el seguimiento para todo el contexto sin saber qué casos de uso cambian datos.

**Puntos clave.**
- Por omisión, EF Core sigue lo que lee.
- `AsNoTracking()` es para mostrar: entrega `Detached` y no prepara escrituras.
- Un cambio sobre lo leído sin seguimiento se pierde sin error: `SaveChangesAsync` devuelve 0.
- La lectura sin seguimiento ve la base, no lo que hay en memoria sin confirmar.

#### 7. Anexo

Plantilla comentada de una consulta de sólo lectura:

```csharp
public async Task<IReadOnlyList<<Entidad>>> <Nombre>Async(<filtro>, CancellationToken ct = default) =>
    await _context.<Conjunto>
        .AsNoTracking()               // ¿Alguien va a cambiar lo que devuelvo? Si no, sin seguimiento.
        .Where(e => <condición>)      // ¿Qué pide la historia (HC-…)?
        .OrderBy(e => <orden>)        // ¿En qué orden lo espera quien consulta?
        .ToListAsync(ct);             // ¿Devuelvo entidades o un DTO (T-N2.7.5)?
```

**Lista de verificación.**
- [ ] Cada consulta para mostrar lleva `AsNoTracking()`.
- [ ] Ninguna lectura para cambiar lleva `AsNoTracking()`.
- [ ] La prueba de la consulta usa el conjunto de ejemplo y comprueba lo que no tiene que aparecer.
- [ ] Una prueba muestra que un cambio sobre lo leído sin seguimiento no se escribe.

**Fuentes.** [Microsoft Learn, *Tracking vs. No-Tracking Queries*](https://learn.microsoft.com/en-us/ef/core/querying/tracking), consultado el 2026-12-09; [`ARQ`](https://github.com/hdcm-dev/Lab-Documentos) §5.5 (revisión `19fa5b9`), con la captura `Variantes/capturas/V02-registrar-pedido.txt` de `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/` (revisión `203ebd7`); `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md`, paso 17 y «Segunda parte · Lo que sirve a quien escribe», revisión `aa7a889`; `Caso-De-Estudio.md`, HC-1 y §3.1.

<a id="u-n2-2"></a>
## U-N2.2 PostgreSQL con PostGIS desde .NET

Marca PPS: esencial (el proveedor y la cuenta de la aplicación) · complementario (las cuentas de técnico y de consulta; la geometría)

**Qué es.** En [U-N2.1](#u-n2-1) el tramo quedó mapeado a tablas, y la segunda parte de su ejemplo ya corre contra PostgreSQL. Este capítulo explica qué hubo que cambiar para eso y qué falta para el motor del organismo: PostgreSQL con PostGIS, la extensión que le agrega a PostgreSQL columnas y funciones geográficas. Son tres preguntas. Qué paquete y qué línea eligen el motor sin que Domain ni Application se enteren. Con qué cuenta de la base escribe cada vía (la aplicación, QGIS y quien sólo consulta), y qué no le dejás hacer a cada una. Y qué hace falta para que la base guarde la línea del tramo y la mida. Qué sistema de referencia de coordenadas (SRC) usa el proyecto, y por qué, no se decide aquí: se trata en [T-N9.2.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-3), del complemento de Mapas.

**Para quién.** El practicante que lleva el alta del tramo (E1) a la base real del proyecto, y el que tiene que demostrar que el sistema levanta desde cero en otra computadora (E4), porque ahí la base ya no es la de su máquina. Las cuentas por vía son del perfil C del Plan de Trabajo (acceso y trazabilidad); la geometría, del perfil A (red, mapa y respaldo), y la usa el técnico que corrige la línea desde QGIS (E3). Cubre el alcance del compromiso y prepara el Bloque 1 (contexto C3; [incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). Los ids de escenario (E1 a E7) y de contexto (C1 a C5) son los del marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Conectar la aplicación a PostgreSQL cambiando un paquete y una línea de Infrastructure; escribir la tabla vía × permiso de las tres cuentas de la base, con la cuenta de la aplicación probada contra la base; y declarar la columna de la línea del tramo con su tipo y su sistema de referencia, y medir su largo en metros. Se comprueba reproduciendo los pasos 3, 4, 6 y 9 de EJ-N2.10 contra su `SALIDA.md`, con la tabla vía × permiso como evidencia (el [temario de las guías](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-fuentes)) y con el punto 3 de la definición de terminado del Plan de Trabajo de la PPS: «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla».

**Qué hay que saber antes.**
- [U-N2.1](#u-n2-1) (esta guía): el modelo, el contexto `TramosDbContext`, las configuraciones y los adaptadores del tramo, y la apertura de [U-N2.7](#u-n2-7) que se lee dentro de ella.
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno, «Contenedores, imágenes, volúmenes»), en especial [T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2), la imagen de PostGIS: cómo se levanta la base en un contenedor. Este capítulo la usa y no lo vuelve a explicar.
- Qué es un usuario de una base de datos y qué es un permiso sobre una tabla: se da por sabido; ninguna unidad del temario lo enseña (deuda anotada para el temario). Lo mínimo se define en [T-N2.2.2](#t-n2-2-2).
- Los datos del caso (zona 1, ruta `RN9999`, tramo `RN99990020`) y la matriz nivel × operación se dan hechos en `Caso-De-Estudio.md` (§3.1 y §6).

**Ejemplo base: EJ-N2.10, la línea del tramo en PostgreSQL con PostGIS.** Atraviesa el capítulo: [T-N2.2.1](#t-n2-2-1) usa lo que hereda de EJ-N2.7, [T-N2.2.2](#t-n2-2-2) su sonda de permisos y [T-N2.2.3](#t-n2-2-3) la geometría.
- **Estado:** AC, construido y corrido el 2026-12-09, con `SALIDA.md`.
- **Qué demuestra:** el paquete y la llamada que suman la geometría al proveedor de PostgreSQL; la migración que pide la extensión PostGIS y agrega la columna; la línea que carga QGIS y la aplicación lee; el largo en grados y en metros; lo que la columna rechaza; y qué puede hacer con la línea una cuenta de la aplicación con permisos por columna.
- **Precondiciones:** la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403` (el SDK de `global.json`) y una base `postgis/postgis:18-3.7` en un contenedor; los paquetes de `Directory.Packages.props` de la raíz del repo; la herramienta local `dotnet-ef` 10.0.12.
- **Resultado esperado:** 62 pruebas en verde sin base (36 en Domain, 8 en Application, 16 en Infrastructure y 2 en WebAPI) y 75 con la base levantada (36, 8, 29 y 2); dos fallas provocadas sin base (el proveedor sin la llamada de la geometría y la prueba de referencias del Domain sin su excepción) y tres contra la base (un punto, una línea de otro sistema y la cuenta de la aplicación sin permiso).
- **Es una copia que crece:** la carpeta es la de EJ-N2.7 completo, el ejemplo base de [U-N2.1](#u-n2-1) (modelo, proveedor y migración `Inicial`), más la geometría. Las pruebas de EJ-N2.7 que contaban una migración ahora cuentan dos.
- **Dónde:** `Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/` del repositorio de guías, con `README.md` y `SALIDA.md` (pasos 1 a 10), corrida del 2026-12-09 con el SDK 10.0.403 (digest `sha256:212fe4cb…e61e`) y `postgis/postgis:18-3.7` (digest `sha256:d15ce495…3f21269`: PostgreSQL 18.7, PostGIS 3.7.0, PROJ 9.9.0); revisión `aa7a889`.

```mermaid
flowchart LR
  D[Domain<br/>Tramo.Geometria: LineString?] -->|paquete| NTS[NetTopologySuite 2.6.0]
  I[Infrastructure<br/>UseNpgsql + UseNetTopologySuite<br/>HasColumnType] --> A[Application] --> D
  I -->|Npgsql 10.0.3 y su complemento NTS| B[(PostgreSQL 18 con PostGIS 3.7<br/>Tramos.Geometria geometry LineString, 4326)]
  Q[QGIS, cuenta de técnico] -.->|escribe la línea| B
  C[Consulta] -.->|lee| B
```

Las flechas llenas son referencias de proyecto o de paquete: Infrastructure llega a Domain a través de Application; las punteadas, otras vías que llegan a la misma base sin pasar por el código.

Cómo se reproducen los pasos 3, 4, 6 y 9, desde la carpeta del ejemplo, adentro del contenedor del SDK (cómo se abren la base y el SDK está en `SALIDA.md`, «Qué se corrió»; allí las órdenes salen sin las comillas con que se escriben):

```bash
dotnet build EJ-N2.10-Geometria-Tramo.slnx                                   # paso 1
dotnet tool restore                                                         # paso 3
cat src/EJ-N2.10.Tramos.Infrastructure/Persistence/Migrations/*_Geometria.cs
dotnet ef migrations script Inicial Geometria --project src/EJ-N2.10.Tramos.Infrastructure --startup-project src/EJ-N2.10.Tramos.WebAPI --no-build   # paso 4
dotnet test tests/EJ-N2.10.Tramos.Infrastructure.Tests --no-build --filter "FullyQualifiedName~GeometriaSinBaseTests" --logger "console;verbosity=detailed"   # paso 6
dotnet ef database update --project src/EJ-N2.10.Tramos.Infrastructure --startup-project src/EJ-N2.10.Tramos.WebAPI --no-build   # paso 8: la base, con Inicial y Geometria
dotnet test tests/EJ-N2.10.Tramos.Infrastructure.Tests --no-build --filter "Category=Base&FullyQualifiedName~GeometriaTests" --logger "console;verbosity=detailed"   # paso 9, con la sonda
```

**Temas.** [T-N2.2.1 Proveedor de PostgreSQL](#t-n2-2-1) · [T-N2.2.2 Cuentas de base por vía](#t-n2-2-2) · [T-N2.2.3 Geometría persistida](#t-n2-2-3)

<a id="t-n2-2-1"></a>
### T-N2.2.1 Proveedor de PostgreSQL

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N2.7 (AC, segunda parte, con `SALIDA.md`; ver [U-N2.1](#u-n2-1)); EJ-N2.6 (E, fragmento de lectura de una guía pública, no ejecutable; sin salida); EJ-N2.10 (AC, con `SALIDA.md`; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué paquete y qué línea eligen el motor de la base, en qué proyecto van, y qué capas no se enteran del cambio.

**Qué se necesita.** El contexto y las configuraciones de [T-N2.1.1](#t-n2-1-1), el método `AddInfrastructure` y el `Program.cs` de [U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3).

EF Core ([U-N2.1](#u-n2-1)) no sabe hablar con ningún motor por sí sola: el motor lo pone un paquete aparte. El laboratorio de la guía de arquitectura usa SQLite, un motor en un archivo (`options.UseSqlite(connectionString)`: EJ-N1.3, en [T-N1.10.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-3)); el organismo usa PostgreSQL. Pasar de uno a otro es cambiar un paquete en Infrastructure y la línea que registra el contexto. Domain y Application no se tocan, y el caso de uso del alta corre igual contra PostgreSQL. Esta sección muestra ese cambio y la versión que se fija, que tiene una excepción declarada.

#### 2. Definición

**¿Qué paquete cambio para que el mismo modelo se guarde en el motor del organismo?**

**Respuesta: el proveedor de base de datos; para PostgreSQL, el paquete `Npgsql.EntityFrameworkCore.PostgreSQL` y su llamada `UseNpgsql`.**

Resuelve que el mismo modelo se guarde en otro motor sin cambiar las entidades: el proveedor traduce el modelo a tablas y columnas de PostgreSQL (`uuid`, `numeric(9,3)`, `character varying`) y escribe el SQL con su sintaxis. Se elige al armar las opciones del contexto, en una sola línea de Infrastructure. Debajo usa el controlador ADO.NET `Npgsql` (ADO.NET es la forma básica de .NET de abrir una conexión, mandar SQL y leer filas; un controlador la implementa para un motor), que llega solo, como dependencia (EJ-N2.7, `SALIDA.md`, paso 9). **Qué no es:** no es PostGIS. PostGIS es una extensión que vive en la base y le suma tipos y funciones geográficas; el proveedor la usa si se le agrega su complemento de geometría, que es de [T-N2.2.3](#t-n2-2-3). Tampoco es el controlador `Npgsql` solo: con él se escribe SQL a mano, como el DAO de [U-N2.9](#u-n2-9). Ancla: EJ-N2.7, `SALIDA.md`, «Segunda parte · Lo que sirve a quien escribe».

**¿Dónde le digo al programa a qué servidor, a qué base y con qué usuario conectarse, sin escribirlo en el código?**

**Respuesta: en la cadena de conexión, que se lee de la configuración, por nombre (`ConnectionStrings:Tramos`), y en desarrollo llega por la variable de entorno `ConnectionStrings__Tramos`.**

Resuelve que la misma aplicación corra contra la base de tu máquina, la de una prueba o la de otra computadora (E4) sin recompilar, y que la clave no quede en el repositorio. **Qué no es:** no es el proveedor. El proveedor dice con qué motor se habla; la cadena, con qué servidor, qué base y qué cuenta. Cambiar la cadena no cambia el motor, y la cuenta que va adentro es la pregunta de [T-N2.2.2](#t-n2-2-2). Ancla: `src/EJ-N2.10.Tramos.WebAPI/Program.cs` y `DependencyInjection.cs` de EJ-N2.10.

Términos de apoyo: **proveedor de base de datos** (el paquete que conecta EF Core con un motor) **cadena de conexión** (el texto con servidor, puerto, base, usuario y clave), **ADO.NET** (definido aquí) y **LINQ** ([U-N1.0](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta y la consulta del tramo se guardan en PostgreSQL, el motor del organismo, con el mismo caso de uso | C3: el compromiso pide «pruebas contra base real» (Plan de Trabajo de la PPS): una base en memoria no las cumple |
| E2 | El bacheo se guarda con el mismo proveedor, sin otra línea | No cambia: un solo proveedor para todo el modelo |
| E3 | QGIS no usa el proveedor: habla con PostgreSQL directo. El proveedor es sólo de la aplicación | El esquema que deja la migración es el mismo que QGIS ve |
| E4 | En otra computadora, la cadena llega por variable de entorno y el proveedor ya está en el código: no hay paso a mano | C3: la base va en un contenedor ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2)) |
| E5 a E7 · No aplica | E5 y E6 son extensiones sin base propia en la guía 1; E7 es anterior al código | — |

En C1 no hay diferencia de código entre el desarrollo tradicional (B) y SDD (C) ([líneas](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)). Con B, la elección del motor sale del ADR que pide el Plan de Trabajo y de su tarea que pide «pruebas contra base real»; con C, la especificación nombra el motor y la tarea verifica que el proveedor sea el único lugar que lo nombra.

#### 4. Ejemplos concretos

**EJ-N2.7, segunda parte (AC, con `SALIDA.md`; ver [U-N2.1](#u-n2-1)).** Es el ejemplo base de U-N2.1; aquí se usa el paso 9, que muestra qué cambió con el proveedor. Dónde: `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md`, pasos 8 a 19, revisión `aa7a889`, capturado el 2026-12-09 con el SDK 10.0.403.

Cambia un paquete, en un solo proyecto. Así lo muestra `dotnet list … package` (paso 9):

```text
Project 'EJ-N2.7.Tramos.Domain' has the following package references
   [net10.0]: No packages were found for this framework.

Project 'EJ-N2.7.Tramos.Application' has the following package references
   [net10.0]: No packages were found for this framework.

Project 'EJ-N2.7.Tramos.Infrastructure' has the following package references
   [net10.0]:
   Top-level Package                               Requested   Resolved
   > Microsoft.EntityFrameworkCore                 10.0.12     10.0.12
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3
```

Y cambia una línea. `grep -rn UseNpgsql src` la encuentra en un solo archivo, `DependencyInjection.cs:22`. `Program.cs` no nombra el motor: llama a `AddInfrastructure` con la cadena `Tramos`. El archivo completo, tal como queda en EJ-N2.10, que le suma la geometría en la misma línea ([T-N2.2.3](#t-n2-2-3)), es `src/EJ-N2.10.Tramos.Infrastructure/DependencyInjection.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;

namespace Tramos.Infrastructure;

/// <summary>
/// Lo que Infrastructure le aporta al contenedor de dependencias: el contexto, con su base, y los adaptadores
/// de los puertos. Quien arranca la aplicación (Program.cs) llama a AddInfrastructure y no sabe nada más.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? cadenaDeConexion)
    {
        // El proveedor. Es la única línea que nombra el motor: el laboratorio decía UseSqlite; el motor del
        // organismo es PostgreSQL, y la línea pasa a ser UseNpgsql. Domain y Application no cambian.
        // Las opciones se arman la primera vez que alguien pide el contexto: sin cadena, el error sale ahí.
        // La geometría (EJ-N2.10): UseNetTopologySuite le suma al proveedor los tipos de NetTopologySuite,
        // como la LineString del tramo, y su traducción a las columnas y funciones de PostGIS.
        services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(
            cadenaDeConexion ?? throw new InvalidOperationException(
                "Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos)."),
            npgsql => npgsql.UseNetTopologySuite()));

        // Un contexto por ámbito (por pedido), y los adaptadores con el mismo ciclo de vida.
        services.AddScoped<ITramoRepository, TramoRepository>();
        services.AddScoped<IConsultaDeRutas, ConsultaDeRutas>();
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();

        return services;
    }
}
```

Y el `Program.cs` de la WebAPI, completo hasta `Build`:

```csharp
using Tramos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// La base: la cadena de conexión «Tramos» sale de la configuración (en desarrollo, de la variable de entorno
// ConnectionStrings__Tramos; nunca del repositorio). Program.cs no nombra el motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

var app = builder.Build();
```

Que el proveedor es el que dice ser lo confirma `dotnet ef dbcontext info`, que arranca la WebAPI y le pide el contexto: `Provider name: Npgsql.EntityFrameworkCore.PostgreSQL` y `Database name: tramos` (EJ-N2.7, paso 11). Y que el caso de uso no cambió lo muestra el alta: con los adaptadores reales, la aplicación pregunta si la ruta existe, si el código ya está, y manda un `INSERT` (paso 17). Si falta la variable, `AddInfrastructure` lanza la excepción del código de arriba al pedir el contexto; esa corrida no se capturó: SIN VERIFICAR.

**La versión que se fija, con su excepción.** Las versiones están en `Directory.Packages.props`, en la raíz del repositorio de guías: EF Core 10.0.12 con `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3. El archivo lo explica así: «Npgsql 10.0.3 es la excepción declarada de §3.1 (la 10.0.4 pide EF Core 10.0.15 o más)». La regla del temario fija la versión de referencia, la que usan los laboratorios, y deja entrar la vigente sólo con una corrida que la pruebe. EF Core tiene referencia, 10.0.12; el proveedor no la tiene, y sin referencia se fijaría su vigente, 10.0.4. Aquí se fija la anterior porque la vigente pide EF Core 10.0.15 o más, y la referencia de EF Core no sube sin una corrida (el temario de las guías). EJ-N2.15 corre el anexo de mapeos con las dos combinaciones (su `SALIDA.md`, pasos 7 y 8; el ejemplo es de [T-N2.7.3](#t-n2-7-3)).

**Una trampa de versiones que se ve en el paso 9.** El proveedor pide `Microsoft.EntityFrameworkCore.Relational` «10.0.4 o más» (comentario de `Directory.Packages.props`, con la fuente en nuget.org), y NuGet, el gestor de paquetes de .NET, toma la mínima que cumple: «The lowest applicable version rule restores the lowest possible version of a package as defined by its dependencies» (Microsoft Learn, *NuGet Package Dependency Resolution*). La sonda lo confirma: sin la referencia directa, `Relational` queda en 10.0.4 en Infrastructure y en sus pruebas, con EF Core en 10.0.12, y en la WebAPI queda en 10.0.12, porque ahí lo trae `Microsoft.EntityFrameworkCore.Design`. La trampa es que no avisa: la solución compila con 0 avisos y las 67 pruebas pasan, con dos versiones de `Relational` en la misma solución (EJ-N2.7, `SALIDA.md`, paso 21). Por eso Infrastructure lo referencia directo, y el paso 9 lo muestra en 10.0.12, igual que EF Core.

**EJ-N2.6 (E, fragmento de lectura, no ejecutable; sin salida).** En la guía de API REST de Lab-Documentos, una prueba de integración levanta la aplicación entera y le cambia la base por una de prueba, también PostgreSQL, en una sola línea: `servicios.AddDbContext<ContextoDeSalas>(o => o.UseNpgsql(CadenaDeConexionDePrueba));` (`Guides/Arquitectura/Organizacion-Estilo-Rest-API/80-Implementacion-en-NET/Pruebas-de-API.md:L263`, repositorio público, revisión `19fa5b9`; el archivo cambió por última vez en `82b2fe1`). Es un fragmento de una fábrica de pruebas sintética, sobre reservas de salas, que no compila sola: no se corre y no tiene salida. Muestra lo mismo desde otro lado: el proveedor y la cadena se eligen donde se arman los servicios, y el modelo no cambia. Cómo se escribe esa prueba es de [U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4), en la guía 2.

#### 5. Preguntas guía

- ¿Qué pieza le enseña a EF Core a hablar con un motor concreto, a traducir sus tipos y a escribir su SQL? ¿Y qué pieza, debajo de ella, abre la conexión y manda ese SQL?
  - *Pista:* el primer concepto de [T-N2.2.1, parte 2](#t-n2-2-1); qué hay debajo del proveedor, en la salida del paso 9, en la parte 4.
- Te piden pasar EJ-N2.7 de PostgreSQL a otro motor. ¿Qué archivos abrís y cuáles no? Comprobalo con `dotnet list … package` en cada proyecto y `grep -rn UseNpgsql src`.
  - *Pista:* la salida del paso 9 de EJ-N2.7, en [T-N2.2.1, parte 4](#t-n2-2-1): paquetes por proyecto y la única línea que nombra el motor.
- ¿Qué capa no se entera del cambio de motor, y cómo lo comprobás sin leer el código? (La salida del paso 9 tiene la respuesta.)
  - *Pista:* la salida del paso 9, proyecto por proyecto, en [T-N2.2.1, parte 4](#t-n2-2-1).
- En una revisión, alguien sube `Npgsql.EntityFrameworkCore.PostgreSQL` a 10.0.4 y deja EF Core en 10.0.12. ¿Qué te dice `Directory.Packages.props` que va a pasar, y qué corrida pedís antes de aceptarlo?
  - *Pista:* «La versión que se fija, con su excepción» y «Una trampa de versiones que se ve en el paso 9», en [T-N2.2.1, parte 4](#t-n2-2-1).
- La cadena de conexión de un compañero tiene la clave escrita en `appsettings.json`, dentro del repositorio. ¿Dónde la mueve y cómo la lee el programa?
  - *Pista:* el segundo concepto de [T-N2.2.1, parte 2](#t-n2-2-1).
- ¿Cuándo no aplica? Cuando quien escribe no es EF Core: QGIS habla con PostgreSQL directo, y el DAO de [U-N2.9](#u-n2-9) usa el controlador `Npgsql` sin proveedor. Tampoco cuando la prueba no necesita base: las de Domain y Application corren sin proveedor.
  - *Pista:* las pruebas que no piden base, paso 10 de EJ-N2.7 (`SALIDA.md`), y el DAO de [U-N2.9](#u-n2-9).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `UseNpgsql` en `Program.cs`, y `Program.cs` referencia el paquete de Npgsql | `UseNpgsql` dentro de `AddInfrastructure`; `Program.cs` sólo pasa la cadena |
| El paquete del proveedor en Domain «para que la entidad sepa guardar» | Domain y Application sin paquetes; el proveedor sólo en Infrastructure (paso 9) |
| La cadena con la clave en un archivo del repositorio | La cadena por variable de entorno; en el repositorio, sólo su nombre |
| Versiones distintas de EF Core y `Relational` en la misma solución | `Relational` referenciado directo, en la misma versión que EF Core |

**Antipatrones.** Llamar a `UseNpgsql` en dos lugares (el de la aplicación y uno «de prueba» en el código de producción); subir el proveedor sin subir EF Core, o al revés, sin una corrida; usar el proveedor en memoria como si fuera la base real, cuando el compromiso pide pruebas contra base real.

**Puntos clave.**
- El motor se elige con un paquete y una línea, los dos en Infrastructure.
- Domain y Application no cambian: el caso de uso del alta corre igual contra PostgreSQL.
- La cadena de conexión viene de la configuración y no vive en el repositorio.
- La versión del proveedor se fija con su excepción declarada: 10.0.3 con EF Core 10.0.12.

#### 7. Anexo

Plantilla comentada del cambio de motor, en el `.csproj` de Infrastructure y en `AddInfrastructure`:

```xml
<!-- ¿Qué motor? El proveedor de ese motor, sin versión: la fija Directory.Packages.props. -->
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" />
<!-- ¿El proveedor arrastra una versión vieja de Relational? Referenciarlo directo. -->
<PackageReference Include="Microsoft.EntityFrameworkCore.Relational" />
```

```csharp
// ¿Dónde se elige el motor? Aquí, y en ningún otro lugar.
// ¿De dónde sale la cadena? Del parámetro, que Program.cs lee de la configuración.
services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(cadenaDeConexion));
```

| Campo | Pregunta que lo completa |
| --- | --- |
| El paquete del proveedor | ¿Qué motor usa el organismo, y qué paquete lo conecta con EF Core? |
| La versión | ¿Qué versión de EF Core pide el proveedor, y coincide con la que fija el repositorio? |
| La línea `Use…` | ¿En qué proyecto está, y es la única? |
| La cadena de conexión | ¿Cómo se llama, de dónde llega y qué cuenta lleva adentro ([T-N2.2.2](#t-n2-2-2))? |

**Lista de verificación.**
- [ ] `dotnet list … package` muestra el proveedor sólo en Infrastructure.
- [ ] `grep -rn UseNpgsql src` da una sola línea.
- [ ] `Program.cs` no nombra el motor.
- [ ] `dotnet ef dbcontext info` nombra el proveedor y la base esperados.
- [ ] La cadena no está en ningún archivo del repositorio.

**Fuentes.**
- Repositorio de guías, revisión `aa7a889`: `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md` (segunda parte, 2026-12-09); revisión `73a6603`: `Directory.Packages.props`.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/` (`DependencyInjection.cs`, `Program.cs`), revisión `aa7a889`.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Arquitectura/Organizacion-Estilo-Rest-API/80-Implementacion-en-NET/Pruebas-de-API.md` y, del laboratorio de la guía de arquitectura, `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/MyProject/src/Backend/MyProject.Infrastructure/DependencyInjection.cs`.
- Microsoft Learn, [*NuGet Package Dependency Resolution*](https://learn.microsoft.com/en-us/nuget/concepts/dependency-resolution), «Lowest applicable version», consultada el 2026-12-09.

<a id="t-n2-2-2"></a>
### T-N2.2.2 Cuentas de base por vía

Marca PPS: esencial (la cuenta de la aplicación) · complementario (las cuentas de técnico y de consulta) · Escenarios: E1, E3, E4 · Ejemplos: EJ-N2.10 (AC, con `SALIDA.md`, sonda de permisos del paso 9; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir, para cada vía que llega a la base, con qué cuenta entra y qué no le dejás hacer, y a comprobarlo contra la base con una cuenta de prueba.

**Qué se necesita.** El proveedor y la cadena de conexión de [T-N2.2.1](#t-n2-2-1); saber que QGIS escribe directo en la base ([T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)).

A la base del proyecto llegan tres vías: la aplicación (la API y el panel), el técnico desde QGIS y quien sólo consulta. Si las tres entran con el mismo usuario, cualquier error de una puede romper lo de las otras, y la base no puede decir quién hizo qué. El Plan de Trabajo de la PPS lo fija en una tabla de cuentas, y esta sección la convierte en permisos de PostgreSQL. La pregunta es dueña: [T-N3.6.2](Arquitectura-NET-Clean-3-API.md#t-n3-6-2) la aplica a la identidad de la aplicación y [T-N9.3.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-2) a QGIS, y las dos la citan.

#### 2. Definición

**¿Con qué identidad escribe cada vía y qué no le dejo hacer?**

**Respuesta: una cuenta de la base por vía (aplicación, técnico, consulta), cada una con sólo los permisos que su vía necesita.**

Resuelve dos cosas. Que un error o un abuso de una vía no alcance lo que no le toca: el Plan dice que la cuenta de la aplicación «no toca geometría, no borra físicamente, no cambia estructura». Y que la base sepa qué vía hizo cada cambio, que es la base del autor de [U-N2.5](#u-n2-5). Una **cuenta de la base** (en PostgreSQL, un rol con permiso de ingreso) es el usuario con que un programa se conecta, el que va en la cadena de conexión; un **permiso** es lo que ese usuario puede hacer sobre una tabla: leer, insertar, cambiar o borrar. **Qué no es:** no es la autorización de la aplicación. Los niveles 1 y 2 (consulta y carga) son de las personas que usan el panel y la API, se comprueban en el servidor ([U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4)) y no llegan a la base: todas las personas que usan la aplicación escriben con la misma cuenta, la de la aplicación. Tampoco es la cuenta del motor que crea las tablas: en esta guía, la migración la aplica otra cuenta, dueña del esquema (criterio de esta guía, que sale de «no cambia estructura»; el Plan no nombra esa cuenta). Ancla: tabla de cuentas del Plan de Trabajo de la PPS.

La tabla de cuentas del Plan, textual: «App (servicio): lee y escribe según nivel; no toca geometría, no borra físicamente, no cambia estructura. Técnico: alta de tramos, geometría, ruta y código; nada más. Consulta: lee todo; no modifica ni lee cuentas de la app. Contraseñas fuera del repo; matriz detallada en la tarea 4».

**¿Cómo le niego a una vía una sola columna de una tabla en la que sí puede escribir?**

**Respuesta: con un permiso por columna: `GRANT INSERT (…)` o `GRANT UPDATE (…)` con la lista de columnas permitidas, sin la que se quiere proteger.**

Resuelve el «no toca geometría» sin partir la tabla del tramo: la aplicación escribe el código, la superficie y las progresivas, y la línea queda para QGIS. La documentación de PostgreSQL da la forma por columna, `GRANT { { SELECT | INSERT | UPDATE | REFERENCES } ( column_name [, ...] ) …} ON [ TABLE ] table_name …`, y avisa: «Granting the privilege at the table level and then revoking it for one column will not do what one might wish: the table-level grant is unaffected by a column-level operation» (documentación de PostgreSQL 18, *GRANT*; el ejemplo corre PostgreSQL 18.7). Es decir, se da la lista de columnas, no la tabla entera menos una. **Qué no es:** no es una restricción de la tabla (`CHECK`), que rechaza un valor para todas las vías, como la superficie de [T-N2.1.4](#t-n2-1-4); el permiso rechaza a una vía y deja pasar a otra.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo entra con la cuenta de la aplicación, que tiene que poder insertar la fila aunque no toque la línea | C3: en el compromiso, sólo la cuenta de la aplicación es esencial; su matriz de permisos es un entregable |
| E2 | El bacheo entra con la misma cuenta; su tabla lleva sus propios permisos | No cambia: una cuenta para toda la aplicación |
| E3 | El técnico entra desde QGIS con su cuenta y corrige la línea, la ruta y el código; la aplicación no puede pisarle la línea | C3: las cuentas de técnico y de consulta son de los Bloques; se conectan en [U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3) |
| E4 | En otra computadora, las cuentas se crean con un script versionado, y sus claves llegan fuera del repositorio | Las cuentas tienen que existir antes de restaurar un volcado: sin ellas, la restauración termina bien y deja la base sin permisos (medido en EJ-N2.12, [T-N2.6.2](#t-n2-6-2)) |
| E5 a E7 · No aplica | E5 y E6 no tienen base propia en la guía 1; E7 es anterior al código | — |

En C1: con el desarrollo tradicional (B), la tabla vía × permiso sale de la matriz de permisos de la tarea 4 del Plan («Lista priorizada, plan con orden de integración, riesgos, métricas, matriz de permisos»); con SDD (C), la tabla es parte de la especificación ([U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2), guía 5) y la tarea verifica cada celda con una prueba contra la base.

#### 4. Ejemplos concretos

**EJ-N2.10, la sonda de permisos (AC, con `SALIDA.md`; ver la apertura).** Precondiciones: la base migrada (`Inicial` y `Geometria`) y una cuenta de prueba, `app_tramos`, con usuario y clave ILUSTRATIVOS. Resultado esperado: la prueba `Sonda_de_permisos_la_cuenta_de_la_aplicacion_sin_permiso_sobre_la_linea`, en verde, con dos intentos. Dónde: `tests/EJ-N2.10.Tramos.Infrastructure.Tests/ConBase/GeometriaTests.cs` y `SALIDA.md`, paso 9.

El primer intento da a la cuenta de la aplicación lectura de todas las tablas, y alta y cambio sólo sobre las columnas sin la línea. Es el SQL que corre la prueba:

```sql
CREATE ROLE app_tramos LOGIN PASSWORD 'app_tramos_prueba';
GRANT SELECT ON ALL TABLES IN SCHEMA public TO app_tramos;
GRANT INSERT ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo"),
      UPDATE ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
  ON "Tramos" TO app_tramos;
```

Y el alta del tramo, con el caso de uso de siempre, falla (`SALIDA.md`, paso 9):

```text
SQL (falló)> INSERT INTO "Tramos" ("Id", "Codigo", "Geometria", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);
     ...
     @p2 = NULL
     ...
   DbUpdateException; la base respondió SqlState 42501: permission denied for table Tramos
```

**Por qué falla, aunque la línea va vacía.** El `INSERT` que arma EF Core nombra **todas** las columnas mapeadas, también `Geometria`, con `NULL`. La documentación de PostgreSQL lo dice así: «If a column list is specified, you only need `INSERT` privilege on the listed columns» (*INSERT*, versión 19); la lista que manda EF Core incluye `Geometria`, y la sonda muestra que el valor nulo no cambia nada. 42501 es `insufficient_privilege`, permiso insuficiente (PostgreSQL, apéndice A, *PostgreSQL Error Codes*); en Npgsql, la constante `PostgresErrorCodes.InsufficientPrivilege`, con la que la prueba lo comprueba.

El segundo intento le da el alta sobre todas las columnas y deja el cambio sin la línea (`GRANT INSERT ON "Tramos" TO app_tramos;`). Ahora el alta entra, con la línea en `NULL`, y la misma cuenta, cuando intenta cargar la línea con un `UPDATE`, recibe el mismo rechazo:

```text
   el alta entró, con la línea en NULL
   La misma cuenta intenta cargar la línea, con SQL:
   SqlState 42501: permission denied for table Tramos
```

**La prueba, para escribirla.** Va en la clase `GeometriaTests` de `tests/EJ-N2.10.Tramos.Infrastructure.Tests/ConBase/`, marcada `[Category("Base")]` y `[NonParallelizable]`, que lee la cadena de la variable `ConnectionStrings__TramosPruebas` y arma cada contexto con `Nuevo(conexion)`, el mismo `UseNpgsql` con `UseNetTopologySuite` de [T-N2.2.1](#t-n2-2-1); `BaseMigradaAsync` borra la base, la migra y siembra la zona 1 y la ruta `RN9999`, y `Linea` escribe en la salida de la prueba. Las constantes y los dos ayudantes que usa la sonda, tal como están en el archivo:

```csharp
private const string Codigo = "RN99990020";
private const string LineaWkt = "LINESTRING(-58.4 -34.6, -58.35 -34.62)";

// La cuenta de la aplicación de la sonda de permisos. Usuario y clave ILUSTRATIVOS, de la base de prueba.
private const string CuentaApp = "app_tramos";
private const string ClaveApp = "app_tramos_prueba";

/// <summary>El alta desde la aplicación, con el caso de uso: el tramo queda sin línea.</summary>
private async Task<Guid> AltaDesdeLaAplicacionAsync(string? conexion = null)
{
    await using var db = Nuevo(conexion);
    var handler = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
    return await handler.Handle(new AltaDeTramoCommand(Codigo, Superficie.Pavimentada, 0m, 12.5m));
}

/// <summary>Lo que hace QGIS: escribe la línea directo en la tabla, con SQL, sin pasar por la aplicación.</summary>
private async Task<int> QgisCargaLaLineaAsync(string geometriaSql, string? conexion = null)
{
    // El texto se arma antes: los valores son constantes de la prueba, no datos de un usuario.
    var sql = $"UPDATE \"Tramos\" SET \"Geometria\" = {geometriaSql} WHERE \"Codigo\" = '{Codigo}'";
    await using var db = Nuevo(conexion);
    return await db.Database.ExecuteSqlRawAsync(sql);
}
```

El texto armado con `ExecuteSqlRawAsync` se tolera acá porque no entra nada de afuera: la geometría y el código son constantes de la prueba. Con un dato que llega de un usuario, el mismo armado abre la puerta a la inyección de SQL; las formas con parámetros (`ExecuteSql` con `{…}`) y cuándo hace falta la variante `…Raw` están en [T-N2.7.6](#t-n2-7-6).

Y la sonda completa (`GeometriaTests.cs:L245-L292`):

```csharp
[Test]
public async Task Sonda_de_permisos_la_cuenta_de_la_aplicacion_sin_permiso_sobre_la_linea()
{
    // La cuenta App «no toca geometría». Dos maneras de dárselo con permisos por columna, y qué hace EF Core.
    await BaseMigradaAsync();
    _sql.Mostrar = false;
    var deLaApp = new NpgsqlConnectionStringBuilder(_conexion) { Username = CuentaApp, Password = ClaveApp }.ConnectionString;
    var sinLinea = "\"Id\", \"Codigo\", \"Superficie\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\"";

    await using (var db = Nuevo())
    {
        var crearCuenta = $"""
            DROP ROLE IF EXISTS {CuentaApp};
            CREATE ROLE {CuentaApp} LOGIN PASSWORD '{ClaveApp}';
            GRANT SELECT ON ALL TABLES IN SCHEMA public TO {CuentaApp};
            GRANT INSERT ({sinLinea}), UPDATE ({sinLinea}) ON "Tramos" TO {CuentaApp};
            """;
        await db.Database.ExecuteSqlRawAsync(crearCuenta);
    }
    Linea($"1. {CuentaApp}: INSERT y UPDATE en Tramos sólo sobre las columnas sin la línea. Alta con EF Core:");
    _sql.Mostrar = true;
    var sinInsert = Assert.ThrowsAsync<DbUpdateException>(() => AltaDesdeLaAplicacionAsync(deLaApp));
    var causa = sinInsert!.InnerException as PostgresException;
    Linea($"   {sinInsert.GetType().Name}; la base respondió SqlState {causa?.SqlState}: {causa?.MessageText}");

    _sql.Mostrar = false;
    await using (var db = Nuevo())
    {
        var insertarTodo = $"GRANT INSERT ON \"Tramos\" TO {CuentaApp};";
        await db.Database.ExecuteSqlRawAsync(insertarTodo);
    }
    Linea("");
    Linea($"2. {CuentaApp}: INSERT en todas las columnas; UPDATE, sin la línea. Alta con EF Core:");
    _sql.Mostrar = true;
    await AltaDesdeLaAplicacionAsync(deLaApp);
    _sql.Mostrar = false;
    Linea("   el alta entró, con la línea en NULL");
    Linea($"   La misma cuenta intenta cargar la línea, con SQL:");
    var sinUpdate = Assert.ThrowsAsync<PostgresException>(() =>
        QgisCargaLaLineaAsync($"ST_GeomFromText('{LineaWkt}', 4326)", deLaApp));
    Linea($"   SqlState {sinUpdate!.SqlState}: {sinUpdate.MessageText}");

    // Las conexiones de la cuenta quedan abiertas en el pool: se cierran para que otra prueba pueda borrar la base.
    NpgsqlConnection.ClearAllPools();

    Assert.That(causa?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
    Assert.That(sinUpdate.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege)); // 42501
}
```

`_sql` es el registro de SQL del ejemplo (`ConBase/RegistroDeSql.cs`, conectado en `Nuevo` con `LogTo`), que decide qué órdenes salen en la captura; no cambia lo que la prueba comprueba. Las órdenes de SQL de la sonda se arman con texto interpolado: el analizador de EF Core avisa (EF1002), y el archivo lo apaga con `#pragma warning disable EF1002` porque los valores son constantes de la prueba, nunca datos que llegan de afuera.

**Lo que la sonda deja abierto.** Con el segundo intento, la aplicación no puede cambiar la línea, pero sí podría escribirla al dar de alta, porque tiene el `INSERT` completo. El código de la aplicación no lo hace (`Tramo` no tiene ningún método que cambie la línea, [T-N2.2.3](#t-n2-2-3)), pero la base no lo impide. Cerrarlo del todo pide que EF Core no nombre la columna en el `INSERT`, o una regla en la base; ninguna de las dos se corrió: SIN VERIFICAR, y la decisión va al ADR de persistencia ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)). Tampoco se probaron el borrado físico ni el cambio de estructura de la cuenta de la aplicación, ni las cuentas de técnico y de consulta: SIN VERIFICAR.

**Una advertencia sobre los ejemplos.** En EJ-N2.7 y EJ-N2.10, la aplicación, `dotnet ef` y las pruebas se conectan con el usuario `postgres` de la imagen, que es el administrador de la base. Sirve para una base de prueba que se borra al terminar; no sirve para el proyecto. La separación de cuentas sólo la muestra la sonda.

**La tabla vía × permiso del caso**, el artefacto de esta sección, armada con la tabla de cuentas del Plan. Las celdas marcadas «medido» salieron de la sonda de EJ-N2.10; las demás son ILUSTRATIVAS: traducen el Plan y no se corrieron.

| Vía (cuenta) | Leer tramos | Alta de tramo | Cambiar código, superficie, progresivas | Cambiar la línea | Borrar filas | Cambiar la estructura |
| --- | --- | --- | --- | --- | --- | --- |
| Aplicación (`app`) | Sí | Sí, con todas las columnas (medido) | Sí (sin medir) | No: 42501 (medido) | No (SIN VERIFICAR) | No (SIN VERIFICAR) |
| Técnico (QGIS) | Sí | Sí | Código y ruta, sí; superficie y progresivas, no | Sí | No | No |
| Consulta | Sí, salvo las cuentas de la aplicación | No | No | No | No | No |
| Migración (dueña del esquema) | — | — | — | — | — | Sí: la usa `dotnet ef` y no la aplicación |

La fila de la migración no está en el Plan: es un criterio de esta guía, que sale de «no cambia estructura», y lo mismo valen las menciones a la dueña del esquema en las partes 5 y 6. Y la fila del técnico dice «superficie y progresivas, no» porque el Plan le da «alta de tramos, geometría, ruta y código; nada más».

#### 5. Preguntas guía

- ¿Qué no puede la cuenta de la aplicación, y por qué? Respondé con la tabla del Plan y con la salida de la sonda.
  - *Pista:* la tabla de cuentas del Plan, en [T-N2.2.2, parte 2](#t-n2-2-2), y la fila «Aplicación» de la tabla vía × permiso, en la parte 4.
- ¿Qué tabla ve QGIS, y con qué cuenta? ¿Qué pasa si el técnico entra con la cuenta de la aplicación?
  - *Pista:* la fila «Técnico (QGIS)» de la tabla vía × permiso, en [T-N2.2.2, parte 4](#t-n2-2-2), y el primer concepto de la parte 2.
- Le das a la cuenta de la aplicación `GRANT UPDATE ON "Tramos"` y después `REVOKE UPDATE ("Geometria")`. ¿Queda sin poder cambiar la línea? (La documentación de *GRANT* responde; probalo con la sonda.)
  - *Pista:* la cita de *GRANT* del segundo concepto de [T-N2.2.2, parte 2](#t-n2-2-2) y el primer intento de la sonda, en la parte 4; la orden de la sonda (paso 9), en la apertura de [U-N2.2](#u-n2-2).
- Una persona de nivel 1 (consulta) usa el panel. ¿Con qué cuenta de la base llega su pedido, y quién le impide dar de alta un tramo?
  - *Pista:* la tabla de cuentas del Plan, en [T-N2.2.2, parte 2](#t-n2-2-2) (la fila «App»); quién es la persona lo enseña [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3).
- ¿Cuándo no aplica? Cuando hay una sola vía: una base que sólo usa la aplicación no necesita tres cuentas, aunque, con el criterio de esta guía, sigue necesitando una distinta de la dueña del esquema. Y no responde quién es la persona: eso es de la identidad ([U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3)) y del autor ([U-N2.5](#u-n2-5)).
  - *Pista:* «Una advertencia sobre los ejemplos» y la fila de la migración de la tabla vía × permiso, en [T-N2.2.2, parte 4](#t-n2-2-2); la identidad, en [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Las tres vías con el usuario administrador | Una cuenta por vía, y otra, dueña del esquema, sólo para migrar (esta última, criterio de esta guía) |
| `GRANT ALL ON "Tramos"` y después `REVOKE` de una columna | `GRANT` con la lista de columnas permitidas |
| «La aplicación no toca la línea porque el código no tiene el método» | La base lo rechaza (42501), y una prueba con la cuenta de la aplicación lo muestra |
| Las claves de las cuentas en el script del repositorio | El script crea las cuentas; las claves llegan aparte (el Plan: «Contraseñas fuera del repo») |

**Antipatrones.** Confundir la cuenta de la base con el nivel del usuario y crear una cuenta de base por persona del panel; dar permisos por tabla y quitar por columna; probar los permisos sólo con el administrador, que los saltea todos; y, con el criterio de esta guía, dejar que la aplicación aplique sus propias migraciones al arrancar, con permiso de cambiar la estructura, que el Plan le niega («no cambia estructura»).

**Puntos clave.**
- Cada vía entra con su cuenta, y cada cuenta tiene sólo lo que su vía necesita.
- La cuenta de la base no es el nivel del usuario: todas las personas del panel escriben con la cuenta de la aplicación.
- EF Core nombra todas las columnas en el `INSERT`: el permiso por columna del alta tiene que incluirlas.
- Lo que la tabla vía × permiso dice se prueba contra la base, con la cuenta de cada vía. El Plan lo pide así: «integración contra PostgreSQL con PostGIS real, con la cuenta de cada vía, porque parte de las reglas viven en la base».

#### 7. Anexo

Plantilla comentada de la tabla vía × permiso; se completa una fila por vía y una columna por operación que importe al caso.

| Campo | Pregunta que lo completa |
| --- | --- |
| Vía | ¿Quién llega a la base: la aplicación, una herramienta (QGIS), una persona que consulta, la migración? |
| Cuenta | ¿Con qué usuario de la base entra, y dónde está su clave (nunca en el repositorio)? |
| Tablas que lee | ¿Hay alguna tabla que esta vía no deba ver, como las cuentas de la aplicación? |
| Columnas que inserta | ¿El programa de esta vía nombra todas las columnas en el alta, como EF Core? |
| Columnas que cambia | ¿Qué columna le pertenece a otra vía (la línea, al técnico)? |
| Borrar y cambiar estructura | ¿Quién borra físicamente, si alguien lo hace, y quién aplica las migraciones? |
| Prueba | ¿Qué prueba, con esta cuenta, muestra el rechazo de cada «No»? |

Plantilla ILUSTRATIVA del script de cuentas, sin claves. De la cuenta de la aplicación, la sonda otorgó la lectura, el alta con todas las columnas y el cambio sin la línea (con una cuenta de otro nombre, con clave, y con `"Id"` también en la lista del cambio), y midió el alta y el rechazo del cambio de la línea; un cambio permitido no se corrió. El resto traduce la tabla de arriba y está SIN VERIFICAR:

```sql
-- ¿Qué vía? La aplicación. ¿Qué no toca? La línea, el borrado físico y la estructura.
CREATE ROLE app LOGIN;                                      -- la clave, aparte
GRANT SELECT ON ALL TABLES IN SCHEMA public TO app;
GRANT INSERT ON "Tramos" TO app;                            -- todas las columnas: EF Core las nombra
GRANT UPDATE ("Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
  ON "Tramos" TO app;                                       -- sin "Geometria"

-- ¿Qué vía? El técnico, desde QGIS. ¿Qué toca? Alta, línea, ruta y código.
CREATE ROLE tecnico LOGIN;
GRANT SELECT ON ALL TABLES IN SCHEMA public TO tecnico;
GRANT INSERT ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "Geometria"),
      UPDATE ("Codigo", "RutaCodigo", "Geometria")
  ON "Tramos" TO tecnico;

-- ¿Qué vía? Consulta. ¿Qué toca? Nada: sólo lee.
CREATE ROLE consulta LOGIN;
GRANT SELECT ON "Zonas", "Rutas", "Tramos" TO consulta;
```

**Lista de verificación.**
- [ ] Cada vía tiene su cuenta, y ninguna es la dueña del esquema.
- [ ] Cada «No» de la tabla tiene una prueba con la cuenta de esa vía, como la sonda de EJ-N2.10 (el Plan: «con la cuenta de cada vía»).
- [ ] Los permisos por columna dan la lista de columnas, no la tabla menos una.
- [ ] El alta de la aplicación funciona con su cuenta (EF Core nombra todas las columnas).
- [ ] Ninguna clave está en el repositorio.

**Fuentes.**
- PostgreSQL, [*GRANT*](https://www.postgresql.org/docs/18/sql-grant.html), [*INSERT*](https://www.postgresql.org/docs/18/sql-insert.html) y [apéndice A, *PostgreSQL Error Codes*](https://www.postgresql.org/docs/18/errcodes-appendix.html), documentación de la versión 19, consultadas el 2026-12-09.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/` (`SALIDA.md`, paso 9; `tests/…Infrastructure.Tests/ConBase/GeometriaTests.cs`), revisión `aa7a889`.
- `Caso-De-Estudio.md`, §6, la matriz nivel × operación.

<a id="t-n2-2-3"></a>
### T-N2.2.3 Geometría persistida

Marca PPS: complementario · Escenarios: E3, E1, E4 · Ejemplos: EJ-N2.10 (AC, con `SALIDA.md`, pasos 1 a 10; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A sumar la línea del tramo al modelo: el paquete, la llamada, la propiedad y la columna con tipo y sistema de referencia; a leer la migración que sale; y a medir el largo en metros, sabiendo qué unidad devuelve cada forma de medir.

**Qué se necesita.** El proveedor de [T-N2.2.1](#t-n2-2-1), las cuentas de [T-N2.2.2](#t-n2-2-2) y cómo se genera una migración ([T-N2.3.1](#t-n2-3-1)), que aquí se usa sin explicarla.

El compromiso del Plan es «sin geometría» y la geometría del tramo es de los Bloques; por eso esta sección es complementaria. Pero la tabla del tramo es la misma, y el modelo del Plan pide un «largo calculado de la geometría» y un «SRC único "(dato a completar)"». Aquí la línea entra al modelo como un dato que la aplicación lee y no escribe: la dibuja el técnico en QGIS. El resultado más útil es una cifra: medida en el sistema en que se guarda, la línea mide 0,05, y no son kilómetros.

#### 2. Definición

**¿Qué hace falta para que la base guarde y mida la línea del tramo?**

**Respuesta: una columna de PostGIS con su tipo y su sistema de referencia declarados (`geometry(LineString, 4326)`), una propiedad `LineString` en la entidad, y el complemento de NetTopologySuite del proveedor, que traduce esa propiedad a la columna y a las funciones de PostGIS.**

Resuelve que QGIS abra la tabla del tramo como una capa y que la base calcule el largo. NetTopologySuite es la biblioteca de geometría de .NET: da los tipos (`Point`, `LineString`, `Polygon`) y sus operaciones. Npgsql lo dice así: «PostgreSQL supports spatial data and operations via the PostGIS extension»; se suma el paquete `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` y la llamada `o => o.UseNetTopologySuite()` (*Spatial Mapping with NetTopologySuite*). Sin tipo declarado, la columna es `geometry` a secas, y la misma página recomienda: «It's good practice to constrain the column to the exact type of data you will be storing», con `HasColumnType()` en la configuración. **Qué no es:** no es el sistema de referencia. Declarar 4326 dice en qué sistema están los números de esta columna; qué sistema usa el proyecto, y por qué, es de [T-N9.2.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-3). Tampoco es la progresiva: la progresiva ubica el tramo sobre la ruta, en kilómetros desde su inicio; la línea es su dibujo en el mapa, y ninguna reemplaza a la otra (glosario del marco, «Geometría frente a progresiva»; se enseña en [T-N9.2.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-2)).

**¿En qué unidad devuelve la base el largo de una línea guardada en longitud y latitud?**

**Respuesta: en la unidad del sistema en que está guardada, que para EPSG:4326 son grados; para tener metros, se transforma a un sistema proyectado (en el ejemplo, EPSG:5348) o se mide como `geography`, sobre el elipsoide.**

Resuelve el «largo calculado» del Plan sin un número engañoso. La documentación de PostGIS lo dice para cada caso: para `geometry`, «The units of length is determined by the spatial reference system of the geometry»; para `geography`, «Units of length are in meters» (*ST_Length*). Un **sistema de referencia de coordenadas** (SRC) es lo que da sentido a los números de una geometría: EPSG:4326 (WGS 84) son longitud y latitud en grados; EPSG:5348 (POSGAR 2007 / Argentina faja 6) son metros sobre un plano. El código EPSG es el número con que se registra cada sistema. Un **sistema proyectado** pasa la superficie curva de la Tierra a un plano, donde las distancias salen en metros; como el plano deforma más cuanto más se aleja de su centro, Argentina se parte en **fajas**, franjas de longitud, cada una con su propio plano y su meridiano central (la faja 6 abarca 3°, de 58°30' a 55°30' oeste; ver el paso 6). El **elipsoide** es la figura matemática, una esfera achatada en los polos, con que se aproxima la forma de la Tierra: medir sobre él es medir sobre la superficie curva, sin pasar a un plano. **Qué no es:** no es el largo por progresivas (`LongitudKm` del tramo), que es destino menos origen y no sale del dibujo.

Términos de apoyo: **PostGIS**, **NetTopologySuite**, **SRID** (el número del sistema de referencia guardado con cada geometría) **`geography`** (el tipo de PostGIS que mide sobre el elipsoide), **sistema proyectado**, **faja** y **elipsoide** (definidos arriba). SRC está en el glosario del marco.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta desde la aplicación deja la línea en `NULL`; la consulta la trae como `LineString` | C3: en el compromiso, la línea no se carga; la columna queda lista para el Bloque 1 |
| E2 | No aplica a esta versión: el bacheo se ubica por progresiva, sin línea | — |
| E3 | El técnico dibuja o corrige la línea desde QGIS; la columna rechaza un punto y una línea de otro sistema | C3: Bloques 1 y 2 ([I6](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)); la cuenta del técnico, [T-N2.2.2](#t-n2-2-2) |
| E4 | En una base nueva, la migración pide la extensión PostGIS y crea la columna: no hay paso a mano | La imagen `postgis/postgis:18-3.7` trae la extensión ([T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2)) |
| E5 a E7 · No aplica | E5 y E6 son extensiones con su propia ubicación; E7 es anterior al código | — |

En C1 no hay diferencia de código. Con B, la geometría entra cuando la tarea del Bloque 1 la pide, con el SRC que fije el organismo; con C, la especificación nombra el tipo de geometría y el SRC de la columna, y la tarea verifica la migración antes de aprobarla.

#### 4. Ejemplos concretos

**EJ-N2.10 (AC, con `SALIDA.md`; ver la apertura).** Los sistemas de referencia son ILUSTRATIVOS hasta que el organismo complete el dato: la línea se guarda en EPSG:4326 y se mide en metros en EPSG:5348. La línea, `LINESTRING(-58.4 -34.6, -58.35 -34.62)`, es la del tramo sintético del complemento de Entorno (EJ-N6.6, [T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2)), no la de una ruta real. El nombre `Geometria` también es ILUSTRATIVO: el diccionario de datos v1 no trae la geometría.

**Punto 1: un paquete y una llamada en Infrastructure.** En `src/EJ-N2.10.Tramos.Infrastructure/EJ-N2.10.Tramos.Infrastructure.csproj` se suma el complemento:

```xml
<ItemGroup>
  <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" />
</ItemGroup>
```

Y en `AddInfrastructure` la llamada va dentro de `UseNpgsql`: `npgsql => npgsql.UseNetTopologySuite()` (el archivo completo, en [T-N2.2.1](#t-n2-2-1)). Versiones: el complemento 10.0.3, como el proveedor; trae `NetTopologySuite.IO.PostGis` 2.1.0 (`SALIDA.md`, paso 2).

**Punto 2: la propiedad en la entidad.** En `src/EJ-N2.10.Tramos.Domain/Tramo.cs:36`, con su comentario:

```csharp
using NetTopologySuite.Geometries;

// …dentro de la clase Tramo:

/// <summary>
/// La línea del tramo en el mapa. La dibuja el técnico desde QGIS, que escribe directo en la base: la
/// aplicación la lee y no la escribe, por eso no hay ningún método que la cambie. Puede faltar: un tramo
/// dado de alta desde la aplicación todavía no tiene línea. El diccionario de datos v1 no trae esta columna
/// (la geometría entra con el Bloque 1): el nombre es ILUSTRATIVO.
/// </summary>
public LineString? Geometria { get; private set; }
```

**El Domain ahora tiene un paquete.** `LineString` es de NetTopologySuite, y Domain pasa a referenciar `NetTopologySuite` 2.6.0, la estable vigente en nuget.org, publicada el 2025-03-12 (comentario de `Directory.Packages.props`). El `.csproj` de Domain, completo:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Domain</RootNamespace>
    <AssemblyName>Tramos.Domain</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <!--
    La línea del tramo es un tipo de NetTopologySuite (LineString). Es una biblioteca de geometría, no de
    persistencia: no sabe de bases ni de EF Core. Es el único paquete del Domain, y la prueba de referencias
    del Domain lo nombra como excepción. La versión sale del Directory.Packages.props de la raíz del repo.
  -->
  <ItemGroup>
    <PackageReference Include="NetTopologySuite" />
  </ItemGroup>

</Project>
```

La prueba de referencias del Domain ([T-N1.6.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-1)) se pone en rojo apenas Domain usa el paquete. Falla provocada, con la lista de excepciones vacía (`SALIDA.md`, paso 7):

```text
  Failed El_dominio_solo_usa_la_biblioteca_base_de_NET [14 ms]
  Error Message:
     Assert.That(referencias.Where(nombre => !nombre.StartsWith("System") && !permitidas.Contains(nombre)), Is.Empty)
  Expected: <empty>
  But was:  < "NetTopologySuite" >
```

El ejemplo la resuelve con una excepción declarada en la prueba, `var permitidas = new[] { "NetTopologySuite" };` (`tests/EJ-N2.10.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs:L18`). Es una decisión de diseño, no una regla: NetTopologySuite es una biblioteca de geometría que no sabe de bases, y el tramo tiene una línea. La alternativa es dejar la línea fuera de Domain, como una propiedad que sólo conoce Infrastructure; no se construyó: SIN VERIFICAR. Cuál elegir es un ADR ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), y evaluar el paquete es de [T-N1.7.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-3).

**Punto 3: la columna con tipo y sistema de referencia.** En `src/EJ-N2.10.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs`, la constante y las líneas que se suman al `Configure` de [T-N2.1.1](#t-n2-1-1):

```csharp
/// <summary>
/// El sistema de referencia en el que se guarda la línea: EPSG:4326, longitud y latitud en grados, el que
/// usan QGIS y los mapas web. ILUSTRATIVO: el sistema de referencia del organismo es un dato a completar.
/// </summary>
public const int SridDeGuardado = 4326;

// …dentro de Configure:

// La línea del tramo, en una columna de PostGIS con el tipo y el sistema de referencia declarados:
// la base rechaza un punto o una línea de otro sistema. Sin HasColumnType, la columna sería
// «geometry» a secas, que acepta cualquier tipo de geometría.
builder.Property(t => t.Geometria)
    .HasColumnType($"geometry(LineString, {SridDeGuardado})")
    .IsRequired(false);
```

**Falla provocada: sin `UseNetTopologySuite`.** El modelo no se arma, y la excepción sale antes de tocar la base, al pedir el modelo (`SALIDA.md`, paso 6):

```text
InvalidOperationException: The 'LineString' property 'Tramo.Geometria' could not be mapped to the database type 'geometry(LineString, 4326)' because the database provider does not support mapping 'LineString' properties to 'geometry(LineString, 4326)' columns. ...
```

**Punto 4: la migración, para leer antes de aplicar.** `dotnet ef migrations add Geometria` genera la migración (no se copia: la genera la herramienta), y `dotnet ef migrations script Inicial Geometria` muestra su SQL (`SALIDA.md`, paso 4):

```sql
START TRANSACTION;
CREATE EXTENSION IF NOT EXISTS postgis;

ALTER TABLE "Tramos" ADD "Geometria" geometry(LineString, 4326);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209091324_Geometria', '10.0.12');

COMMIT;
```

La primera orden la pide el modelo: la llamada `UseNetTopologySuite` hace que la migración pida la extensión. Npgsql lo dice para EF 6.0, «you also need to make sure that the PostGIS extension is installed in your database», y que las versiones posteriores «do this automatically»; aquí se ve. `dotnet ef database update` aplicó `Inicial` y `Geometria` en una base nueva (paso 8), y la columna quedó «tipo LINESTRING · SRID 4326», con la extensión `postgis` 3.7.0 (paso 9).

**Punto 5: la línea que carga QGIS, leída por la aplicación.** El alta con el caso de uso deja la línea en `NULL`: el `INSERT` la nombra con `@p2 = NULL`. Después, la prueba imita a QGIS con SQL, porque QGIS no corre en el ejemplo:

```text
QGIS carga la línea, con SQL:
SQL> UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326) WHERE "Codigo" = 'RN99990020'
Filas cambiadas: 1

La aplicación lee el tramo:
...
Geometria: NetTopologySuite.Geometries.LineString, SRID 4326, 2 puntos: LINESTRING (-58.4 -34.6, -58.35 -34.62)
```

**Punto 6: el largo, medido de tres maneras** (`SALIDA.md`, paso 9). En la aplicación, `Geometria.Length` de NetTopologySuite; en la base, una consulta LINQ ([U-N1.0](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0)) con `t.Geometria.Length`, que EF Core traduce a `SELECT ST_Length(t."Geometria")`; y en la base, con SQL, en grados, transformada a EPSG:5348 y como `geography`. Son las tres funciones que llama la prueba `El_largo_de_la_linea_en_grados_y_en_metros` (`GeometriaTests.cs:L166`; la consulta, en L190, las une en un solo texto para leerlas desde C#). Para escribirla a mano en `psql`, con el id del tramo (esta forma, con alias, no se corrió: SIN VERIFICAR; lo corrido es la salida de abajo):

```sql
SELECT ST_Length("Geometria")                    AS grados,
       ST_Length(ST_Transform("Geometria", 5348)) AS metros_en_la_faja,
       ST_Length("Geometria"::geography)          AS metros_sobre_el_elipsoide
FROM "Tramos" WHERE "Id" = '<id del tramo>';
```

La salida de la prueba:

```text
   ST_Length(Geometria)                      = 0.05385164807134093   (grados)
   ST_Length(ST_Transform(Geometria, 5348))  = 5095.457234365804   (metros, en el plano de la faja)
   ST_Length(Geometria::geography)           = 5094.458996192575   (metros, sobre el elipsoide)
   Diferencia 5348 - geography: 0.998 m (0.0196 %)
   Largo por progresivas (LongitudKm): 12.500 km
```

La aplicación y la consulta LINQ dan lo mismo, 0,05385164807134093: grados, porque la línea está en 4326. En metros, la base da 5.095,457 m en el plano de la faja y 5.094,459 m sobre el elipsoide; la diferencia es de un metro, el 0,02 %. Los 5.094 m de `geography` coinciden con los que mostró EJ-N6.6 con la misma línea. EPSG:5348 está en la tabla de sistemas de la imagen, `spatial_ref_sys`, con su meridiano central en -57° (`+lon_0=-57`). Su área de uso es «Argentina - between 58°30'W and 55°30'W, onshore» (registro EPSG, en epsg.io y en spatialreference.org): la línea, entre -58,4° y -58,35°, cae dentro de la faja, cerca de su borde oeste. **Quién calcula el largo en metros: la base.** NetTopologySuite, en la aplicación, sólo da la cuenta en la unidad de la línea.

El largo por progresivas, 12,500 km, es otro dato: el ejemplo da de alta `RN99990020` entre los km 0 y 12,5, como el conjunto de datos del caso (`Caso-De-Estudio.md` §3.1), y la línea dibujada mide 5.095 m. Los dos datos no coinciden porque la línea es la del tramo sintético del complemento de Entorno, no la del tramo del caso. Qué hacer cuando el dibujo y la progresiva difieren es una regla del diccionario que se enseña en [T-N9.2.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-2).


**Punto 7: lo que la columna rechaza** (fallas provocadas, como las escribiría QGIS; `SALIDA.md`, paso 9):

```text
Un punto, en 4326:
   SqlState 22023: Geometry type (Point) does not match column type (LineString)
La misma línea, en 5348:
   SqlState 22023: Geometry SRID (5348) does not match column SRID (4326)
La misma línea, sin SRC (SRID 0):
   entró (1 fila); ST_SRID de lo guardado: 4326
```

El tercer caso es el que hay que mirar: una línea sin sistema de referencia **entra** y queda guardada como si estuviera en 4326. Si una herramienta manda coordenadas de otro sistema sin decir cuál, la base las toma como grados sin avisar.

**Lo que esta corrida no muestra:** el índice espacial, la consulta por cercanía o por cruce, QGIS de verdad (aquí se imita con SQL) y el autor de la línea, que es de [U-N2.5](#u-n2-5).

#### 5. Preguntas guía

- ¿Qué paquete y qué llamada suman la geometría al proveedor, y en qué proyecto van? ¿Qué pasa si falta la llamada?
  - *Pista:* «Paso 1» y «Falla provocada: sin `UseNetTopologySuite`», en [T-N2.2.3, parte 4](#t-n2-2-3).
- ¿Quién calcula el largo en metros, la aplicación o la base? ¿Con qué orden?
  - *Pista:* «Punto 6: el largo, medido de tres maneras», en [T-N2.2.3, parte 4](#t-n2-2-3).
- **¿Por qué el largo de mi tramo dio 0,05?** Con la salida del paso 9: ¿en qué unidad está ese número, y qué orden da los metros? Por qué el proyecto usa un solo sistema de referencia, y cuál, lo responde [T-N9.2.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-3).
  - *Pista:* el segundo concepto de [T-N2.2.3, parte 2](#t-n2-2-3) y el «Paso 6» de la parte 4.
- Revisás una migración que agrega `geometry` sin tipo ni SRID. ¿Qué va a aceptar esa columna que la de EJ-N2.10 rechaza?
  - *Pista:* «Punto 3: la columna con tipo y sistema de referencia» y «Punto 7: lo que la columna rechaza», en [T-N2.2.3, parte 4](#t-n2-2-3).
- QGIS manda una línea sin SRID. ¿Qué queda guardado, y cómo lo detectás?
  - *Pista:* «Punto 7: lo que la columna rechaza», en [T-N2.2.3, parte 4](#t-n2-2-3).
- ¿Cuándo no aplica? En el compromiso, que es «sin geometría»: la columna puede esperar al Bloque 1. Y cuando la ubicación por progresiva alcanza, como la del bacheo en esta versión.
  - *Pista:* el compromiso «sin geometría», en [T-N2.2.3, parte 1](#t-n2-2-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Columna `geometry` a secas | `geometry(LineString, 4326)`: tipo y SRID declarados, y la base rechaza lo demás (22023) |
| «El tramo mide 0,05» | «El tramo mide 0,05 grados; en metros, 5.095 m en EPSG:5348 y 5.094 m como `geography`» |
| `Geometria.Length` en la aplicación para mostrar kilómetros | `ST_Length` con `ST_Transform` o `geography`, en la base |
| Un método `CambiarGeometria` en `Tramo` «por si acaso» | La aplicación lee la línea y no la escribe; el técnico la carga desde QGIS |
| Paquete en Domain sin decirlo | Excepción declarada en la prueba de referencias, con su motivo, y un ADR |

**Antipatrones.** Presentar un largo sin unidad; confiar en que QGIS siempre manda el SRID; mezclar sistemas de referencia en una misma columna; leer la diferencia entre la línea y la progresiva como un error del código.

**Puntos clave.**
- Hacen falta un paquete, una llamada, una propiedad y una columna con tipo y SRID.
- La migración pide la extensión PostGIS sola (`CREATE EXTENSION IF NOT EXISTS postgis`).
- En 4326 el largo está en grados: 0,05 para una línea de unos 5 km.
- Los metros los da la base, transformando a un sistema proyectado o con `geography`.
- Una línea sin SRID entra y queda como 4326: la base no lo avisa.

#### 7. Anexo

Plantilla comentada de la columna de geometría, en la configuración de la entidad:

```csharp
// ¿Qué forma tiene el dato? Una línea, un punto o un polígono: el tipo de la columna.
// ¿En qué sistema se guardan sus números? El SRID, uno solo por proyecto (T-N9.2.3).
// ¿Puede faltar? En el tramo sí: el alta desde la aplicación no trae línea.
builder.Property(t => t.Geometria)
    .HasColumnType("geometry(LineString, 4326)")
    .IsRequired(false);
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Tipo de geometría | ¿Qué dibuja QGIS para este elemento: una línea, un punto, un polígono? Una capa por tipo, con un solo tipo de geometría |
| SRID de guardado | ¿Qué sistema fijó el proyecto? Mientras sea «dato a completar», ILUSTRATIVO |
| SRID para medir | ¿En qué sistema proyectado se miden los metros, o se mide como `geography`? |
| Quién escribe | ¿Qué vía carga la línea y cuál sólo la lee ([T-N2.2.2](#t-n2-2-2))? |
| Nulo | ¿Puede existir el elemento sin línea? |

Esta columna es la fila «Geometría» de [`Anexo-Mapeos-EF-Core.md`](Anexo-Mapeos-EF-Core.md#anexo-mapeos), que remite aquí.

**Lista de verificación.**
- [ ] El paquete de NetTopologySuite del proveedor está en Infrastructure, y `UseNetTopologySuite` dentro de `UseNpgsql`.
- [ ] La columna declara tipo y SRID; la migración lo muestra.
- [ ] La migración pide la extensión PostGIS.
- [ ] Hay una prueba que muestra el rechazo de otro tipo y de otro SRID.
- [ ] Todo largo que se muestra dice su unidad.
- [ ] Si Domain usa NetTopologySuite, la prueba de referencias lo declara y un ADR lo justifica.

**Fuentes.**
- Npgsql, [*Spatial Mapping with NetTopologySuite*](https://www.npgsql.org/efcore/mapping/nts.html), consultada el 2026-12-09.
- PostGIS, [*ST_Length*](https://postgis.net/docs/ST_Length.html), consultada el 2026-12-09.
- EPSG:5348, área de uso: [epsg.io](https://epsg.io/5348) y [spatialreference.org](https://spatialreference.org/ref/epsg/5348/), consultados el 2026-12-09.
- NuGet, [`NetTopologySuite` 2.6.0](https://www.nuget.org/packages/NetTopologySuite/2.6.0), consultada el 2026-12-09 (según `Directory.Packages.props`).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/` (`README.md`, `SALIDA.md`, pasos 1 a 10, 2026-12-09) y `Directory.Packages.props`; revisiones `aa7a889` y `73a6603`.

<a id="u-n2-7-cierre"></a>
## U-N2.7 (cierre) EF Core: el `DbContext`, el seguimiento, las relaciones, la herencia y la consulta

Viene de [U-N2.7](#u-n2-7); se lee después de [U-N2.2](#u-n2-2).

<a id="t-n2-7-3"></a>
### T-N2.7.3 Relaciones

Marca PPS: esencial · Escenarios: E2, E1, E3 · Ejemplos: EJ-N2.14 (AC, con `SALIDA.md`; ver [T-N2.7.1](#t-n2-7-1)); EJ-N2.15 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`), filas 1 a 3

#### 1. Resumen ejecutivo

**Qué se aprende.** A mapear la relación tramo–bacheos: dónde queda la clave en la base, qué navegación tiene cada objeto y qué pasa cuando se borra un tramo con bacheos.

**Qué se necesita.** La configuración desde afuera de [T-N2.1.1](#t-n2-1-1), el seguimiento de [T-N2.7.2](#t-n2-7-2) y la base PostgreSQL de [U-N2.2](#u-n2-2).

En el caso, los elementos «cuelgan del tramo» (Plan de Trabajo de la PPS): un bacheo no existe sin el tramo en el que está. En la base, eso es una columna del bacheo que apunta a la clave del tramo; en el código, una propiedad del bacheo que es el tramo. Esta sección une las dos vistas, decide qué pasa al borrar y muestra la relación medida en EJ-N2.14, con la forma alternativa de la fila 1 de EJ-N2.15. La relación que sale de aquí es la que la herencia ([T-N2.7.4](#t-n2-7-4)) repite para todos los tipos de elemento y la que la consulta ([T-N2.7.5](#t-n2-7-5)) recorre.

#### 2. Definición

**¿Cómo sabe un bacheo de qué tramo es, en la base y en el objeto?**

**Respuesta: por una relación: en la base, una clave foránea en la fila del bacheo que apunta a la clave del tramo; en el objeto, una navegación del bacheo a su tramo.**

«EF Core relationship mapping is all about mapping the primary key/foreign key representation used in a relational database to the references between objects used in an object model» ([Microsoft Learn, *Introduction to relationships*](https://learn.microsoft.com/en-us/ef/core/modeling/relationships)). La clave primaria y la clave foránea (FK) se definieron en [U-N2.1](#u-n2-1). Una navegación es la propiedad del objeto que lleva al otro extremo: «In EF Core, the `Blog.Posts` and `Post.Blog` properties are called "navigations"» (misma página). Las dos direcciones son una sola relación: «This is **one** relationship, not two». **Qué no es:** una regla del dominio ([T-N1.4.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-1)). Que el bacheo esté entre las progresivas del tramo lo valida `Bacheo.Crear`; que el tramo exista lo garantiza la clave foránea, en la base, y el diccionario del caso lo pone ahí: «La base (clave foránea)» (`Caso-De-Estudio.md`, §4.4).

**¿Qué les pasa a los bacheos cuando se borra el tramo del que cuelgan?**

**Respuesta: lo decide el comportamiento al borrar de la relación (`OnDelete`): con `Restrict`, la base rechaza el borrado; con `Cascade`, borra también los bacheos.**

Lo de `Cascade` es la regla de Microsoft, no una medida del caso: el borrado en cascada es «how related entities can be automatically deleted when SaveChanges or SaveChangesAsync is called» (*Introduction to relationships*, «Find out more»). La fila 1 de EJ-N2.15 no lo prueba (SIN VERIFICAR en el caso).

Resuelve una regla del diccionario: «Un tramo con bacheos no se puede borrar» (`Caso-De-Estudio.md`, §4.4). En EJ-N2.14 la relación es `Restrict`, y borrar un tramo con bacheos lo rechaza la base con el código 23001 (medido, en la parte 4). En la fila 1 de EJ-N2.15, sin decir nada, la relación obligatoria quedó `ON DELETE CASCADE`: la convención no es la regla del caso, y hay que escribirla. **Qué no es:** la baja lógica ([T-N2.5.2](#t-n2-5-2)), que marca un tramo como dado de baja sin borrar ninguna fila.

Hay tres formas de relación (*Introduction to relationships*, «Find out more»): uno a muchos, «in which a single entity is associated with any number of other entities» (un tramo y sus bacheos); uno a uno, «with another single entity» (un tramo y su ficha de superficie); y muchos a muchos, «any number of entities are associated with any number of other entities» (tramos y campañas). Las tres están compiladas en EJ-N2.15, filas 1 a 3, y resumidas en el anexo de mapeos ([`Anexo-Mapeos-EF-Core.md`](Anexo-Mapeos-EF-Core.md#anexo-mapeos)).

```mermaid
erDiagram
  RUTAS ||--o{ TRAMOS : "RutaCodigo (FK)"
  TRAMOS ||--o{ BACHEOS : "TramoId (FK, Restrict)"
```

Una ruta tiene muchos tramos y un tramo, muchos bacheos; cada flecha es una clave foránea en el lado «muchos». El artefacto que deja esta sección es esa configuración; la pregunta siguiente es qué pasa cuando lo que cuelga del tramo no es un solo tipo sino seis ([T-N2.7.4](#t-n2-7-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El tramo cuelga de su ruta por una clave foránea (`RutaCodigo`, medida en EJ-N2.14) | C4: no cambia |
| E2 | El bacheo cuelga del tramo: `TramoId` en la base y `Tramo` en el objeto; un tramo con bacheos no se borra | C1: ver el párrafo de abajo |
| E3 | QGIS escribe directo en la base ([T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)): la clave foránea es lo único que le impide cargar un bacheo de un tramo que no existe o borrar un tramo con bacheos, porque no pasa por el dominio | C3: Bloques 1 y 2 ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E4, E6 | No aplica: no deciden relaciones | — |
| E5 | No aplica: fuera del compromiso; el cliente sin conexión guarda en otra base, con su propio mapeo ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)) | — |
| E7 | «Relaciones declaradas» es parte del modelo que pide el Plan: se decide en el diseño, antes del código | — |

En C1, con B el practicante escribe la configuración y provoca el borrado rechazado; con C, la especificación lista las relaciones y su regla de borrado como restricciones, y la tarea pide la captura del rechazo (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.14 (ver [T-N2.7.1](#t-n2-7-1)).** El bacheo guarda `TramoId` y navega a su `Tramo` (la clase está en [T-N2.7.2](#t-n2-7-2)). El tramo no tiene lista de bacheos: la relación se mapea desde el bacheo. La configuración, que el practicante escribe a mano en Infrastructure (`src/EJ-N2.14.Tramos.Infrastructure/Persistence/Configurations/BacheoConfiguration.cs`):

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Bacheo»: clave Id; pertenece a un tramo (obligatorio, y un tramo con bacheos no se
/// borra); progresiva en km con tres decimales; área en m² con dos; estado obligatorio.
/// </summary>
public class BacheoConfiguration : IEntityTypeConfiguration<Bacheo>
{
    public void Configure(EntityTypeBuilder<Bacheo> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever(); // lo genera Bacheo.Crear

        builder.Property(b => b.ProgresivaKm).HasPrecision(9, 3);
        builder.Property(b => b.AreaM2).HasPrecision(7, 2);
        builder.Property(b => b.Estado).IsRequired();

        // Uno a muchos: un tramo tiene muchos bacheos; el bacheo guarda TramoId y navega a su Tramo.
        // WithMany() va vacío porque Tramo no tiene una lista de bacheos, y este paso no se la agrega.
        // Restrict: un tramo con bacheos no se borra (lo rechaza la base).
        builder.HasOne(b => b.Tramo)
            .WithMany()
            .HasForeignKey(b => b.TramoId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

Y en el contexto, una línea más: `public DbSet<Bacheo> Bacheos => Set<Bacheo>();` en `TramosDbContext`. La configuración la lee `ApplyConfigurationsFromAssembly`, como la del tramo ([T-N2.1.1](#t-n2-1-1)).

**La falla provocada: borrar un tramo con bacheos.** La prueba siembra un bacheo, borra su tramo y guarda. Salida registrada (`SALIDA.md`, paso 4):

```text
-- Estados después de Remove del tramo:
   tramo RN99990020       Deleted
SQL (falló)> DELETE FROM "Tramos"
     WHERE "Id" = @p0;
     @p0 = 8968a192-de08-415a-b295-56da3365376b
   DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
   adentro, PostgresException: SqlState 23001, restricción FK_Bacheos_Tramos_TramoId
   update or delete on table "Tramos" violates RESTRICT setting of foreign key constraint "FK_Bacheos_Tramos_TramoId" on table "Bacheos"
```

Lo rechaza la base, no EF Core: el `DELETE` salió, y PostgreSQL devolvió el error que EF envuelve en `DbUpdateException`. El código que hay que leer está adentro, en la excepción interna: 23001, *restrict violation*. La clave foránea de la ruta también se ve, en la vista del contexto de [T-N2.7.2](#t-n2-7-2): `RutaCodigo: 'RN9999' FK`.

**EJ-N2.15 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`).** Lo usa también [T-N2.7.4](#t-n2-7-4).
- **Demuestra** las 13 filas del anexo de mapeos, cada una un contexto de EF Core con su migración: el script, lo que queda en PostgreSQL (leído del catálogo de la base) y una comprobación (datos, el SQL de una consulta o un rechazo de la base). Más la falla provocada de [T-N2.7.4](#t-n2-7-4). No es parte de la cadena del tramo: las clases son mínimas, con propiedades públicas, y los nombres son ILUSTRATIVOS.
- **Precondiciones.** El SDK 10.0.403; `dotnet-ef` 10.0.12, del manifiesto de la raíz del repositorio (`dotnet tool restore`); un PostgreSQL con PostGIS en `localhost:5432` o la conexión en `ANEXO_PG`. **El programa borra y vuelve a crear las bases `anexo_filaNN`.** Las pruebas no piden base.
- **Resultado esperado.** 13 pruebas en verde (cada fila tiene su migración, y su modelo no cambió desde que se generó); las 13 filas migran y corren contra la base; con EF Core 10.0.12 y Npgsql 10.0.3, y también con 10.0.16 y 10.0.4, con el mismo resultado salvo la versión que queda en el historial de migraciones.
- **Dónde.** `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/` del repositorio de guías (`README.md` y `SALIDA.md`), revisión `af1043c`; corrida del 2026-12-09 con el SDK 10.0.403 y `postgis/postgis:18-3.7`, el mismo digest que EJ-N2.14.

```bash
dotnet tool restore                                          # dotnet-ef 10.0.12, del manifiesto de la raíz
dotnet test EJ-N2.15-Anexo-Mapeos.slnx                       # sin base: cada fila con su migración
dotnet run --project src/EJ-N2.15.Anexo.Mapeos -- filas 1 2 3
```

**Fila 1, uno a muchos con la lista en los dos lados.** Es la otra forma de la misma relación: el tramo tiene `List<Bacheo> Bacheos` y la configuración va desde el tramo (`src/EJ-N2.15.Anexo.Mapeos/Filas/Fila01UnoAMuchos.cs`):

```csharp
modelBuilder.Entity<Tramo>()
    .HasMany(t => t.Bacheos)
    .WithOne(b => b.Tramo)
    .HasForeignKey(b => b.TramoId);
```

Lo que dejó la migración (`SALIDA.md`, fila 1):

```text
   CREATE TABLE "Bacheos" (
       "Id" uuid NOT NULL,
       "AreaM2" numeric(7,2) NOT NULL,
       "TramoId" uuid NOT NULL,
       CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE CASCADE
   );
   
   CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
```

La clave foránea queda en el bacheo en las dos formas, y EF crea un índice sobre ella. La diferencia está en el borrado (`CASCADE` por convención, frente al `Restrict` escrito de EJ-N2.14) y en la lista: con ella, los bacheos entran por la navegación (`tramo.Bacheos.Add(…)` antes de `db.Tramos.Add(tramo)`, y se guardaron los dos). Que con la lista se evite el `Add` olvidado de [T-N2.7.2](#t-n2-7-2) en un tramo ya seguido es lo que dice Microsoft («Detected as new entities connected to existing tracked entities», *Change Tracking*); en el caso no se corrió: SIN VERIFICAR. EJ-N2.14 no agrega la lista a propósito: el tramo es el centro del dominio, y sumarle una colección por cada tipo de elemento lo haría crecer con cada uno (criterio de esta guía).

**Filas 2 y 3, en una línea cada una** (`SALIDA.md`, «Lo que sirve a quien escribe»): uno a uno, la ficha del tramo con índice único `IX_Fichas_TramoId`, y la segunda ficha del mismo tramo la rechaza la base con 23505; muchos a muchos, la tabla de unión `CampaniaTramo` (`CampaniasId`, `TramosId`), que EF crea sin que haya una clase para ella.

#### 5. Preguntas guía

- En una relación uno a muchos, ¿en qué tabla está la clave foránea, y por qué no puede estar en la otra?
  - *Pista:* el primer concepto de [T-N2.7.3, parte 2](#t-n2-7-3) y la configuración del bacheo de EJ-N2.14, en la parte 4.
- ¿Qué pasa si borrás un tramo con bacheos? ¿Quién lo rechaza, con qué código, y dónde lo leés en la excepción?
  - *Pista:* el segundo concepto de [T-N2.7.3, parte 2](#t-n2-7-3) y la salida registrada de «La falla provocada: borrar un tramo con bacheos», en la parte 4.
- ¿Le agregás al tramo una lista de bacheos? ¿Qué ganás al dar de alta y qué le cuesta al dominio?
  - *Pista:* «Fila 1, uno a muchos con la lista en los dos lados», de EJ-N2.15, en [T-N2.7.3, parte 4](#t-n2-7-3).
- QGIS borra un tramo con bacheos desde su tabla de atributos: ¿qué lo frena?
  - *Pista:* el segundo concepto de [T-N2.7.3, parte 2](#t-n2-7-3) y la fila E3 de la parte 3.
- ¿Cuándo no aplica? Cuando el dato no es otra entidad sino un valor: el estado del bacheo es un código del catálogo guardado en una columna, no una relación (su conversión, en [T-N2.4.2](#t-n2-4-2)); y cuando varios tipos comparten datos pero ninguno cuelga del otro: eso es herencia ([T-N2.7.4](#t-n2-7-4)).
  - *Pista:* la conversión del estado, en [T-N2.4.2](#t-n2-4-2), y el primer concepto de [T-N2.7.4, parte 2](#t-n2-7-4).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La relación sin `OnDelete`, «que EF decida» | `OnDelete(DeleteBehavior.Restrict)`, porque el diccionario dice que un tramo con bacheos no se borra |
| «El bacheo valida que su tramo exista» (en el dominio) | La clave foránea lo garantiza en la base, también para QGIS |
| «La navegación está en null: la relación está mal» | «Está en null porque la consulta no la pidió; `TramoId` tiene valor» ([T-N2.7.5](#t-n2-7-5)) |

**Antipatrones.** Guardar el tramo como texto en el bacheo, sin clave foránea; dejar la cascada de la convención en una relación que el diccionario protege; poner listas en los dos lados de todas las relaciones «por las dudas»; leer sólo el mensaje de `DbUpdateException` y no el código de la excepción interna.

**Puntos clave.**
- Una relación es una clave foránea en la base y una navegación en el objeto: una sola relación, vista de dos lados.
- En uno a muchos, la clave foránea vive del lado «muchos».
- El comportamiento al borrar se escribe; la convención para una relación obligatoria es la cascada.
- La clave foránea protege también lo que no pasa por la aplicación.

#### 7. Anexo

Plantilla comentada de una relación uno a muchos, desde el lado «muchos»:

```csharp
builder.HasOne(b => b.Tramo)          // ¿A qué entidad apunta, y por qué propiedad navega?
    .WithMany()                       // ¿El otro lado tiene una lista? Si la tiene, va aquí: WithMany(t => t.Bacheos)
    .HasForeignKey(b => b.TramoId)    // ¿Qué propiedad guarda la clave del otro?
    .IsRequired()                     // ¿Puede existir sin el otro? El diccionario lo dice
    .OnDelete(DeleteBehavior.Restrict); // ¿Qué pasa al borrar el otro? Restrict, Cascade o SetNull
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `HasOne` / `HasMany` | ¿Desde qué lado se configura, y cuál es la navegación de ese lado? |
| `WithMany` / `WithOne` | ¿El otro lado navega de vuelta? |
| `HasForeignKey` | ¿Qué columna queda en la tabla del lado «muchos»? |
| `IsRequired` | ¿El diccionario la marca obligatoria? |
| `OnDelete` | ¿Qué dice el diccionario sobre borrar el lado «uno»? |

Las filas 1 a 3 del anexo de mapeos ([`Anexo-Mapeos-EF-Core.md`](Anexo-Mapeos-EF-Core.md#anexo-mapeos)) resumen las tres formas y remiten aquí.

**Lista de verificación.**
- [ ] La clave foránea está en la tabla correcta y tiene índice.
- [ ] `OnDelete` está escrito y coincide con el diccionario.
- [ ] Hay una prueba que provoca el borrado prohibido y lee el código de la base.
- [ ] La navegación sin `Include` no se usa como si siempre estuviera cargada.

**Fuentes.**
- Microsoft Learn, [*Introduction to relationships*](https://learn.microsoft.com/en-us/ef/core/modeling/relationships), consultada el 2026-12-09, y [*Change Tracking - EF Core*](https://learn.microsoft.com/en-us/ef/core/change-tracking/).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/` (revisión `883da15`) y `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/` (revisión `8c59f17`), con sus `SALIDA.md` del 2026-12-09.
- `Caso-De-Estudio.md`, diccionario v1, §4.4 (bacheo).

<a id="t-n2-7-4"></a>
### T-N2.7.4 Herencia: TPH, TPT y TPC

Marca PPS: esencial (la decisión de cómo se guarda el patrón común, que fija el ADR de persistencia, [U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)) · opcional (TPT y TPC en detalle) · Escenarios: E2, E3, E7 · Ejemplos: EJ-N2.15 (AC, con `SALIDA.md`; ver [T-N2.7.3](#t-n2-7-3)), filas 5 a 7 y la falla provocada

#### 1. Resumen ejecutivo

**Qué se aprende.** A comparar las tres maneras en que EF Core guarda una jerarquía de clases, con lo que deja cada una en la base, y a decidir con preguntas cuál conviene, o si conviene una jerarquía.

**Qué se necesita.** La relación de [T-N2.7.3](#t-n2-7-3), una clase abstracta de C# con sus derivadas (se da por sabida: ver la apertura) y la base de [U-N2.2](#u-n2-2).

El Plan pide «Seis tipos de elemento sobre un patrón común» (Plan de Trabajo de la PPS), y lista ese patrón: «tramo, progresiva, lado, condición, observaciones, activo, geometría, trazabilidad». En código, lo natural es una clase base `Elemento` y una derivada por tipo. Pero una base de datos no tiene herencia: EF Core tiene que decidir en qué tablas quedan las filas. Hay tres estrategias, y cada una deja otra cosa en la base. El Plan no dice que el patrón común sea herencia: si se guarda como jerarquía, y con cuál, es una decisión del equipo, que esta sección prepara y que fija el ADR ([U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)).

#### 2. Definición

**¿Cómo guardo seis tipos de elemento que comparten un patrón común?**

**Respuesta: como una jerarquía mapeada con una de las tres estrategias de herencia de EF Core (TPH, TPT o TPC), o sin jerarquía, con una entidad por tipo; la elección es una decisión de diseño.**

Una estrategia de herencia es la regla con que EF reparte una jerarquía de clases en tablas. **Qué no es:** el patrón común. El patrón es la lista de datos que el Plan pide a todo elemento; guardarlo como herencia es una de las maneras de cumplirlo, no la única, y no se da por hecha. En los ejemplos, `Elemento` tiene `Id`, `TramoId` y la progresiva, y tres de los seis tipos (bacheo, señal vertical y alcantarilla), con nombres ILUSTRATIVOS. También es ILUSTRATIVA del anexo la progresiva con inicio y fin: en el caso, el bacheo es puntual y tiene una sola progresiva (`Caso-De-Estudio.md`, §4.4 y §5.1), la de [T-N2.7.2](#t-n2-7-2); el tramo tiene origen y destino (§4.3).

```mermaid
classDiagram
  class Elemento {
    <<abstract>>
    Id
    TramoId
    Progresiva
  }
  Elemento <|-- Bacheo
  Elemento <|-- SenalVertical
  Elemento <|-- Alcantarilla
  Bacheo : AreaM2
  SenalVertical : Leyenda
  Alcantarilla : DiametroM
```

**¿Cómo guardo todos los tipos en una sola tabla y sé de qué tipo es cada fila?**

**Respuesta: con TPH (tabla por jerarquía), la estrategia por omisión, con una columna discriminadora.**

«By default, EF maps the inheritance using the *table-per-hierarchy* (TPH) pattern. TPH uses a single table to store the data for all types in the hierarchy, and a discriminator column is used to identify which type each row represents» ([Microsoft Learn, *Inheritance*](https://learn.microsoft.com/en-us/ef/core/modeling/inheritance)). El discriminador es la columna cuyo valor dice el tipo (en la fila 5, `Tipo`, con `bacheo`, `senal_vertical` o `alcantarilla`); se configura con `HasDiscriminator`. **Qué no es:** una tabla por tipo. Las columnas propias de cada tipo quedan en la misma tabla y admiten null: en la fila 5, el catálogo de la base marca `AreaM2`, `Leyenda` y `DiametroM` como `null`, porque cada fila usa sólo las de su tipo.

**¿Cómo guardo los tipos sin columnas que queden vacías y con una sola tabla de lo común, a la que otras tablas puedan apuntar con su clave foránea?**

**Respuesta: con TPT (tabla por tipo), `UseTptMappingStrategy()`.**

«Tables that map to derived types also store a foreign key that joins the derived table with the base table» (*Inheritance*). **Qué no es:** TPC. En TPT existe la tabla de la base, y leer un elemento junta tablas: en la fila 6 la consulta de todos los tipos salió con tres `LEFT JOIN`. Microsoft advierte: «In many cases, TPT shows inferior performance when compared to TPH» (misma página); en el caso no se midió el rendimiento.

**¿Cómo guardo cada clase que se puede instanciar, con todos sus datos, en su propia tabla y sin tabla común?**

**Respuesta: con TPC (tabla por tipo concreto), `UseTpcMappingStrategy()`.**

«Each table contains columns for all properties on the corresponding entity type» (*Inheritance*). La clase abstracta no tiene tabla. **Qué no es:** TPT: no hay tabla común, y por eso una clave foránea hacia la jerarquía no se puede crear; Microsoft dice que eso «is not a problem as long as the application does not attempt to insert invalid data. For example, if all the data is inserted by EF Core and uses navigations to relate entities» (misma página).

**Lo medido en las tres** (EJ-N2.15, filas 5 a 7, con la misma jerarquía y una tabla `Inspecciones` que apunta al elemento):

| | TPH (fila 5) | TPT (fila 6) | TPC (fila 7) |
| --- | --- | --- | --- |
| Tablas | `Elementos`, con `Tipo` `character varying(20)` | `Elementos` y una por tipo (`Bacheo`, `SenalVertical`, `Alcantarilla`), cada una con FK de `Id` a `Elementos` | una por tipo, cada una con todas sus columnas; sin `Elementos` |
| Consulta de todos los tipos | una tabla, sin `JOIN` | tres `LEFT JOIN` y un `CASE` que arma el discriminador | `UNION ALL` de las tres tablas |
| `OfType<Bacheo>()` | `WHERE e."Tipo" = 'bacheo'` | `LEFT JOIN "Bacheo"` y `WHERE b."Id" IS NOT NULL` | sólo la tabla `Bacheo` |
| Inspección de un elemento que no existe | la base la rechaza, 23503 | la base la rechaza, 23503 | **se guarda** |
| Progresiva como objeto de valor | sí (`Progresiva_InicioKm`, `Progresiva_FinKm`) | en EF Core 10, no: columnas propias | en EF Core 10, no: columnas propias |

**La guía de Microsoft, tal cual** (*Inheritance*, «Summary and guidance»): «TPH is usually fine for most applications, and is a good default for a wide range of scenarios, so don't add the complexity of TPC if you don't need it»; «TPC is also a good mapping strategy to use when your code will mostly query for entities of a single leaf type and your benchmarks show an improvement compared with TPH»; «Use TPT only if constrained to do so by external factors».

**El límite de la versión, medido.** Un objeto de valor ([T-N1.4.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-1)) puede estar hecho de varios valores, como la progresiva de inicio y fin vista como un solo tipo. EF Core lo guarda como *tipo complejo*, que se declara con `ComplexProperty` en la configuración: «A *complex type* groups several properties into a single .NET type that is contained within an entity type; it doesn't have an identity of its own and cannot be tracked or queried independently», y en una base relacional no tiene tabla propia: sus propiedades van como columnas de la tabla de la entidad que lo contiene ([Microsoft Learn, *Complex Types*](https://learn.microsoft.com/en-us/ef/core/modeling/complex-types)). En EF Core 10 un tipo complejo no se puede usar con TPT ni con TPC. La página de novedades de EF Core 11, una versión que Microsoft presenta como «currently in development», lo dice así: «EF Core has supported complex types and JSON columns for several versions […]. However, until now these features could not be used on entities with TPT (table-per-type) or TPC (table-per-concrete-type) inheritance» ([*What's New in EF Core 11*](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/whatsnew)). Lo que importa es **cómo** falla, y se midió: con EF Core 10.0.12, la jerarquía con TPT o TPC y la progresiva como objeto de valor no se rechaza al configurarla. En los dos casos el modelo se arma y el esquema se crea sin ninguna excepción. `dotnet ef migrations add` responde `Done.` con las dos, y la migración de TPC tampoco trae las columnas de la progresiva. EF Core no deja ninguna advertencia: con el registro encendido con `LogTo`, en el nivel `Warning` no sale nada, y en `Debug` sólo el inicio y el cierre del contexto (`SALIDA.md`, pasos 10 a 12). La falla llega después:
- **TPT:** las columnas `Progresiva_*` quedan en `Elementos` y el alta guarda las 6 filas, pero la consulta falla con `InvalidOperationException: Sequence contains more than one element`.
- **TPC:** el esquema no tiene las columnas de la progresiva en ninguna tabla; el alta guarda 3 filas **y pierde la progresiva sin avisar**, y la consulta falla con `NullReferenceException`.

Con 10.0.16 y Npgsql 10.0.4 la falla es la misma (`SALIDA.md`, paso 7). Por eso, en la versión fijada: con TPT o TPC, la progresiva va en columnas propias (filas 6 y 7), o se elige TPH.

**La pregunta del caso.** QGIS escribe directo en la base ([T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)) y abre las tablas como capas (Plan). La condición con que Microsoft acepta TPC, que todo lo inserte EF Core, no se cumple, y la fila 7 muestra lo que eso permite: una fila que apunta a un elemento que no existe. El Plan pide también «una capa por tipo con un solo tipo de geometría»: con TPH todos los tipos comparten tabla, y una capa por tipo pediría filtrar por el discriminador o una vista por tipo (SIN VERIFICAR: no se probó en QGIS); con TPT, cada tabla de tipo no tiene lo común; con TPC, cada tabla es completa. Que esto descarte TPC, o que una capa por tipo pida otra cosa, no lo decide una fuente: es criterio, y lo decide el ADR de persistencia ([U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7), [T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), donde queda abierta también la pregunta del autor de lo que se carga desde QGIS. El artefacto que deja esta sección es la comparación medida y las preguntas del ADR; la pregunta siguiente es cómo se lee un tramo con lo que cuelga de él ([T-N2.7.5](#t-n2-7-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | No aplica: el tramo no es parte de la jerarquía; los elementos cuelgan de él | — |
| E2 | El bacheo es el primer tipo; cómo se guarda decide su tabla y su consulta | C3: en el compromiso hay un solo tipo (el bacheo); la jerarquía aparece recién con el segundo, la señal horizontal, en el Bloque 1 ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos); `Caso-De-Estudio.md`, §5.1) |
| E3 | Quien edita desde QGIS ve tablas, no clases: la estrategia decide qué capas hay y qué protege la base | C3: Bloques 1 y 2 ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E4, E6 | No aplica: no deciden el esquema | — |
| E5 | No aplica: fuera del compromiso; el cliente sin conexión guarda en otra base, con su propio mapeo ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)) | — |
| E7 | La decisión va en el ADR antes del código, con las preguntas de la parte 5 | C1: ver el párrafo de abajo |

En C1, con B el practicante corre las filas 5 a 7 de EJ-N2.15, compara lo que queda en la base y escribe el ADR; con C, la estrategia elegida entra en la constitución como restricción, y la tarea pide la comparación como evidencia (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.15 (ver [T-N2.7.3](#t-n2-7-3)), filas 5 a 7 y la falla.** Corrida: `dotnet run --project src/EJ-N2.15.Anexo.Mapeos -- filas 5 6 7` y `dotnet run --project src/EJ-N2.15.Anexo.Mapeos -- falla-tpt`. Dónde: `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/SALIDA.md`, pasos 4 a 7, revisión `af1043c`.

**Fila 5, TPH** (`src/EJ-N2.15.Anexo.Mapeos/Filas/Fila05HerenciaTph.cs`). La jerarquía:

```csharp
public record Progresiva
{
    public decimal InicioKm { get; init; }
    public decimal FinKm { get; init; }
}

public abstract class Elemento
{
    public Guid Id { get; set; }
    public Guid TramoId { get; set; } // en el caso real, clave foránea al tramo (fila 1)
    public Progresiva Progresiva { get; set; } = new();
    public List<Inspeccion> Inspecciones { get; } = [];
}

public class Bacheo : Elemento { public decimal AreaM2 { get; set; } }

public class SenalVertical : Elemento { public string Leyenda { get; set; } = ""; }

public class Alcantarilla : Elemento { public decimal DiametroM { get; set; } }
```

Y su configuración:

```csharp
// TPH es la estrategia por omisión: no hace falta pedirla. HasDiscriminator elige la columna y sus valores.
modelBuilder.Entity<Elemento>()
    .HasDiscriminator<string>("Tipo")
    .HasValue<Bacheo>("bacheo")
    .HasValue<SenalVertical>("senal_vertical")
    .HasValue<Alcantarilla>("alcantarilla");
modelBuilder.Entity<Elemento>().Property<string>("Tipo").HasMaxLength(20);

// En TPH el objeto de valor se puede usar (en la 10 no se puede con TPT ni TPC: ver Fallas/).
modelBuilder.Entity<Elemento>().ComplexProperty(e => e.Progresiva, p =>
{
    p.Property(x => x.InicioKm).HasPrecision(9, 3);
    p.Property(x => x.FinKm).HasPrecision(9, 3);
});
```

Lo que dejó la migración (`SALIDA.md`, fila 5):

```text
   CREATE TABLE "Elementos" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "Tipo" character varying(20) NOT NULL,
       "Progresiva_FinKm" numeric(9,3) NOT NULL,
       "Progresiva_InicioKm" numeric(9,3) NOT NULL,
       "DiametroM" numeric(4,2),
       "AreaM2" numeric(7,2),
       "Leyenda" character varying(60),
       CONSTRAINT "PK_Elementos" PRIMARY KEY ("Id")
   );
```

**Filas 6 y 7, TPT y TPC.** La misma jerarquía, con la progresiva en dos columnas propias (`ProgresivaInicioKm`, `ProgresivaFinKm`), y una línea distinta: `modelBuilder.Entity<Elemento>().UseTptMappingStrategy();` en la 6 y `UseTpcMappingStrategy()` en la 7. Las consultas registradas:

TPT, fila 6, la consulta de todos los tipos:

```text
   SQL de Elementos (todos los tipos):
     SELECT e."Id", e."ProgresivaFinKm", e."ProgresivaInicioKm", e."TramoId", a."DiametroM", b."AreaM2", s."Leyenda", CASE
         WHEN s."Id" IS NOT NULL THEN 'SenalVertical'
         WHEN b."Id" IS NOT NULL THEN 'Bacheo'
         WHEN a."Id" IS NOT NULL THEN 'Alcantarilla'
     END AS "Discriminator"
     FROM "Elementos" AS e
     LEFT JOIN "Alcantarilla" AS a ON e."Id" = a."Id"
     LEFT JOIN "Bacheo" AS b ON e."Id" = b."Id"
     LEFT JOIN "SenalVertical" AS s ON e."Id" = s."Id"
```

TPC, fila 7, la consulta de un solo tipo y la inspección de un elemento que no existe:

```text
   SQL de Elementos.OfType<Bacheo>():
     SELECT b."Id", b."ProgresivaFinKm", b."ProgresivaInicioKm", b."TramoId", b."AreaM2", 'Bacheo' AS "Discriminator"
     FROM "Bacheo" AS b
   leídos: Bacheo, SenalVertical, Alcantarilla
   ¿La base acepta una inspección de un elemento que no existe?
   guardado: 1 filas
```

En TPT y en TPH, la misma inspección la rechazó la base: `PostgresException 23503, restricción FK_Inspecciones_Elementos_ElementoId`. Las tablas por tipo de TPT y TPC quedaron con el nombre de la clase, en singular (`Bacheo`), porque no tienen un `DbSet` propio.

**La falla provocada: TPT y TPC con un objeto de valor** (`src/EJ-N2.15.Anexo.Mapeos/Fallas/FallaTptConObjetoDeValor.cs`). La jerarquía de la fila 5, con `ComplexProperty(e => e.Progresiva)`, pedida en TPT o en TPC:

```text
### Falla: TPT con un objeto de valor (ComplexProperty) · base anexo_fallatptconobjetodevalor
-- a. armar el modelo
   5 entidades
…
-- d. guardar un elemento de cada tipo
   guardado: 6 filas
-- e. leerlos (contexto nuevo)
   SQL de Elementos:
   FALLA: InvalidOperationException: Sequence contains more than one element

### Falla: TPC con un objeto de valor (ComplexProperty) · base anexo_fallatpcconobjetodevalor
…
-- d. guardar un elemento de cada tipo
   guardado: 3 filas
-- e. leerlos (contexto nuevo)
   SQL de Elementos:
   FALLA: NullReferenceException: Object reference not set to an instance of an object.
```

(Los «…» son líneas omitidas aquí: el script y el catálogo de cada base están enteros en `SALIDA.md`.) En TPC, el catálogo de la base muestra las tablas `Bacheo`, `SenalVertical` y `Alcantarilla` sin ninguna columna de progresiva. Y la herramienta tampoco avisa: `dotnet ef migrations add Falla --context FallaTptConObjetoDeValorContext …` respondió `Done.` con código 0 (`SALIDA.md`, paso 6), y lo mismo con el contexto TPC, cuya migración no tiene ninguna línea con `Progresiva` (paso 10). Con el registro de EF Core encendido, ninguna de las dos deja una advertencia (pasos 11 y 12).

#### 5. Preguntas guía

- ¿Quién más escribe en esas tablas, además de la aplicación? Si es QGIS, ¿qué estrategia deja a la base proteger lo que apunta a un elemento?
  - *Pista:* los conceptos de TPH, TPT y TPC en [T-N2.7.4, parte 2](#t-n2-7-4): mirá cuál deja una tabla común a la que apuntar con una clave foránea; y la fila E3 de la parte 3.
- ¿Qué consulta es la más frecuente: «todos los elementos de un tramo» o «los bacheos de un tramo»? ¿Qué SQL arma cada estrategia para esa consulta?
  - *Pista:* el SQL de las filas 5 a 7 de EJ-N2.15, en [T-N2.7.4, parte 4](#t-n2-7-4).
- ¿Cuántas columnas quedan en null en TPH con seis tipos, y molesta eso a quien abre la tabla en QGIS?
  - *Pista:* «Fila 5, TPH», en [T-N2.7.4, parte 4](#t-n2-7-4), y lo que el Plan pide para las capas de QGIS, al final de la parte 2.
- Con EF Core 10, ¿cómo comprobás que una configuración que migró sin errores también guarda y consulta lo que esperás?
  - *Pista:* «El límite de la versión, medido», en [T-N2.7.4, parte 2](#t-n2-7-4), y «La falla provocada: TPT y TPC con un objeto de valor», en la parte 4.
- ¿Cuándo no conviene la herencia? Cuando los tipos comparten pocos datos y casi no se consultan juntos: seis entidades independientes, cada una con su relación al tramo, son más simples. Y en el compromiso, con un solo tipo, no hay jerarquía que mapear.
  - *Pista:* el primer concepto de [T-N2.7.4, parte 2](#t-n2-7-4) y la fila E2 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Usamos TPC porque es el más rápido» | «TPH, por omisión; TPC sólo si la consulta frecuente es de un solo tipo y una medición lo muestra; y aquí QGIS escribe en la base» |
| «La migración se generó sin errores: la configuración anda» | «Migró, guardó y consultó, y comparé lo leído con lo guardado» |
| La herencia elegida en el código, sin registro | La estrategia, sus alternativas y la pregunta de QGIS, en el ADR |

**Antipatrones.** Elegir una estrategia sin preguntar quién más escribe en la base; usar TPT o TPC con un objeto de valor en EF Core 10 y confiar en que no hubo errores al migrar; tomar la jerarquía como una obligación del Plan («el Plan pide herencia»: no lo dice); afirmar una ventaja de rendimiento sin medirla.

**Puntos clave.**
- Tres estrategias: TPH (una tabla y un discriminador, por omisión), TPT (base más una tabla por tipo, con FK) y TPC (una tabla completa por tipo concreto, sin FK hacia la jerarquía).
- Microsoft: TPH sirve casi siempre; TPC, con una medición que lo justifique; TPT, sólo si algo externo lo obliga.
- En EF Core 10, TPT y TPC con un objeto de valor se configuran, crean el esquema y generan la migración sin excepción ni advertencia, pero la consulta falla, y TPC pierde la progresiva.
- Si QGIS escribe en las tablas, la condición de TPC no se cumple: la decisión va al ADR.

#### 7. Anexo

La decisión se registra en un ADR, con la plantilla de la guía (`Plantilla-ADR.md`, que completa [T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)). Aquí se comentan los campos que esta decisión llena:

| Campo del ADR | Pregunta que lo completa en esta decisión |
| --- | --- |
| Decisión | ¿El patrón común se guarda como jerarquía? Si sí, ¿con TPH, TPT o TPC? |
| Contexto | ¿Quién escribe en esas tablas además de la aplicación (QGIS)? ¿Qué consulta es la más frecuente? ¿Cuántos tipos hay en el alcance (C3)? ¿Qué versión de EF Core está fijada? |
| Alternativas | ¿Qué deja cada estrategia en la base (filas 5 a 7 de EJ-N2.15)? ¿Y seis entidades sin jerarquía? |
| Consecuencias | ¿Qué protege la base y qué no? ¿El objeto de valor de la progresiva se puede usar? ¿Qué capas ve QGIS? |

**Lista de verificación.**
- [ ] La decisión nombra quién más escribe en las tablas.
- [ ] La comparación usa lo que quedó en la base, no lo que se supone.
- [ ] Si la estrategia es TPT o TPC, la progresiva no es un objeto de valor (EF Core 10).
- [ ] Hay una prueba que guarda y consulta cada tipo, no sólo una migración.

Las filas 5 a 7 del anexo de mapeos ([`Anexo-Mapeos-EF-Core.md`](Anexo-Mapeos-EF-Core.md#anexo-mapeos)) resumen las tres estrategias y remiten aquí.

**Fuentes.**
- Microsoft Learn, [*Inheritance - EF Core*](https://learn.microsoft.com/en-us/ef/core/modeling/inheritance), consultada el 2026-12-09.
- Microsoft Learn, [*What's New in EF Core 11*](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/whatsnew), consultada el 2026-12-09 (la cita está también en `EJ-N2.15-Anexo-Mapeos/SALIDA.md`).
- Microsoft Learn, [*Complex Types - EF Core*](https://learn.microsoft.com/en-us/ef/core/modeling/complex-types), consultada el 2026-12-09.
- Repositorio de guías, revisión `af1043c`: `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/` (filas 5 a 7, `Fallas/` y `SALIDA.md`, 2026-12-09).
- `Caso-De-Estudio.md`, catálogo v1, §5.1 (tipos de activo).

<a id="t-n2-7-5"></a>
### T-N2.7.5 Consulta con relaciones y proyección

Marca PPS: esencial (consulta de zonas y rutas del compromiso) · Escenarios: E1, E2 · Ejemplos: EJ-N2.14 (AC, con `SALIDA.md`; ver [T-N2.7.1](#t-n2-7-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A traer un tramo con sus bacheos de dos maneras, cargando las entidades relacionadas o armando sólo el resumen que se va a mostrar, y a leer el SQL y el seguimiento que deja cada una.

**Qué se necesita.** La relación de [T-N2.7.3](#t-n2-7-3), el seguimiento de [T-N2.7.2](#t-n2-7-2) y la lectura sin seguimiento de [T-N2.1.5](#t-n2-1-5).

El compromiso pide la «consulta de zonas y rutas iniciales y tramo con superficie» (Plan de Trabajo de la PPS), y una pantalla que muestre un tramo con sus bacheos necesita las dos cosas juntas. Leer el bacheo solo deja su navegación vacía; leer todo con sus entidades trae columnas que la pantalla no usa y deja al contexto siguiendo objetos que nadie va a cambiar. Esta sección define las dos formas de leer lo relacionado y las compara, medidas. La consulta proyectada que sale de aquí es la forma que toma la respuesta de la API en [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5).

#### 2. Definición

**¿Cómo traigo cada bacheo con su tramo ya puesto en la navegación, en una sola consulta?**

**Respuesta: con carga anticipada (*eager loading*): `Include`, que agrega el `JOIN` y completa la navegación.**

Microsoft la nombra entre las tres maneras de traer datos relacionados: «Eagerly as part of a LINQ query, using `Include`» (*Introduction to relationships*, «Using relationships»); su ejemplo es `context.Blogs.Include(e => e.Posts)` (*Change Tracking*). En EJ-N2.14, `Include(b => b.Tramo)` armó un `INNER JOIN "Tramos"` y el contexto quedó siguiendo los bacheos y su tramo, `Unchanged`. **Qué no es:** la navegación que se completa sola. Sin `Include`, la navegación del bacheo quedó en null aunque `TramoId` tenía valor; y cuando el mismo contexto leyó después el tramo, la navegación apareció, porque el contexto une lo que ya sigue. Eso depende de qué se leyó antes, y no reemplaza pedirla. La carga perezosa y la explícita, las otras dos maneras de esa página, no se usan en la guía.

**¿Cómo traigo un tramo con sus bacheos sin traer la base entera ni pasar la entidad a la pantalla?**

**Respuesta: con una proyección: un `Select` que arma, dentro de la consulta, sólo el resumen que se va a mostrar.**

La guía de serialización de Lab-Documentos lo dice así: un `Select` que construye el DTO directamente desde la consulta «evita materializar la entidad», y «**imposibilita el error de devolver la entidad**: nunca existió una instancia de la entidad» (`Serializacion-y-Modelos.md:L200`, repositorio público, revisión `19fa5b9`). Un DTO (*data transfer object*) es el objeto que lleva los datos hacia afuera, sin reglas. En EJ-N2.14 la proyección pidió sólo las columnas del resumen y el contexto no quedó siguiendo ninguna entidad. **Qué no es:** la consulta sin seguimiento ([T-N2.1.5](#t-n2-1-5), dueña de `AsNoTracking`): ésa devuelve entidades, sólo que no las sigue; la proyección no devuelve entidades. Tampoco es el contrato de la API: qué campos publica la API y quién decide cada uno es de [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5); aquí el resumen es un `record` de la prueba.

```mermaid
flowchart LR
  Q["Consulta del tramo"] --> I["Include: entidades + JOIN"] --> S["el contexto las sigue (Unchanged)"]
  Q --> P["Select: resumen"] --> N["el contexto no sigue nada"]
```

El artefacto que deja esta sección es la consulta proyectada del tramo con sus bacheos; la pregunta siguiente, ya en la API, es qué campos publica y quién decidió cada uno ([T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La consulta de sólo lectura del tramo (quien sólo consulta) se arma proyectada: nada queda preparado para escribirse | C4: la superficie es una columna más del resumen |
| E2 | Mostrar los bacheos de un tramo, proyectados; para editarlos, leerlos con seguimiento ([T-N2.7.2](#t-n2-7-2)) | C1: ver el párrafo de abajo |
| E3 | No aplica: QGIS lee las tablas directo, sin EF Core | — |
| E4, E6, E7 | No aplica: no consultan datos del caso | — |
| E5 | No aplica: fuera del compromiso; el cliente sin conexión consulta su propia base ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)), no la del servidor | — |

En C1, con B el practicante escribe las dos consultas y compara el SQL registrado; con C, la tarea pide que la consulta de la pantalla sea proyectada y adjunta el SQL como evidencia (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.14 (ver [T-N2.7.1](#t-n2-7-1)).** Tres pruebas con base de `Seguimiento/SeguimientoConBaseTests.cs`. Dónde: `SALIDA.md`, paso 4, revisión `883da15`.

**`Include`.** Extracto:

```csharp
var bacheos = await db.Bacheos
    .Include(b => b.Tramo)
    .Where(b => b.TramoId == _tramoId)
    .OrderBy(b => b.ProgresivaKm)
    .ToListAsync();
```

Salida registrada:

```text
SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId", t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Bacheos" AS b
     INNER JOIN "Tramos" AS t ON b."TramoId" = t."Id"
     WHERE b."TramoId" = @_tramoId
     ORDER BY b."ProgresivaKm"
     @_tramoId = 09cb3a25-72b1-4459-ac45-66aad93c3a22
   bacheo en km 1.100, área 0.75 m², tramo RN99990020
   bacheo en km 3.250, área 1.80 m², tramo RN99990020
-- Estados después de la consulta con Include:
   bacheo en km 1.100     Unchanged
   tramo RN99990020       Unchanged
   bacheo en km 3.250     Unchanged
```

Un solo comando, con todas las columnas de las dos tablas, y tres entidades seguidas.

**La proyección.** Como el tramo no tiene lista de bacheos ([T-N2.7.3](#t-n2-7-3)), la proyección los pide con una subconsulta sobre `db.Bacheos`. Extracto, con los dos `record` del resumen:

```csharp
var resumen = await db.Tramos
    .Where(t => t.Id == _tramoId)
    .Select(t => new TramoConBacheos(
        t.Codigo,
        t.ProgresivaOrigenKm,
        t.ProgresivaDestinoKm,
        db.Bacheos
            .Where(b => b.TramoId == t.Id)
            .OrderBy(b => b.ProgresivaKm)
            .Select(b => new BacheoResumen(b.ProgresivaKm, b.AreaM2, b.Estado))
            .ToList()))
    .SingleAsync();

public record TramoConBacheos(CodigoDeTramo? Codigo, decimal OrigenKm, decimal DestinoKm, List<BacheoResumen> Bacheos);

public record BacheoResumen(decimal ProgresivaKm, decimal AreaM2, EstadoDeBacheo Estado);
```

Salida registrada:

```text
SQL> SELECT t0."Codigo", t0."ProgresivaOrigenKm", t0."ProgresivaDestinoKm", t0."Id", b."ProgresivaKm", b."AreaM2", b."Estado", b."Id"
     FROM (
         SELECT t."Codigo", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm", t."Id"
         FROM "Tramos" AS t
         WHERE t."Id" = @_tramoId
         LIMIT 2
     ) AS t0
     LEFT JOIN "Bacheos" AS b ON t0."Id" = b."TramoId"
     ORDER BY t0."Id", b."ProgresivaKm"
     @_tramoId = cd18c065-2dab-4323-8f87-5ce451a0f16b
   RN99990020 (km 0.000 a 12.500): 2 bacheos
     km 3.250, área 1.80 m², Detectado
     km 9.400, área 3.20 m², Detectado
-- Estados después de la proyección:
   (el contexto no sigue ninguna entidad)
```

Comparado con `Include`: no trae `"RutaCodigo"` ni `"Superficie"`, porque el resumen no los pide; el `LEFT JOIN` conserva el tramo aunque no tenga bacheos (que dé 0 bacheos no se corrió: SIN VERIFICAR); y el contexto no sigue nada.

**La falla provocada: la navegación sin `Include`.**

```text
SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId"
     FROM "Bacheos" AS b
     WHERE b."TramoId" = @_tramoId
     LIMIT 2
     @_tramoId = 9a903c1b-9ccf-4d94-9872-41eaf271c396
   Sin Include: TramoId es el del tramo; Tramo = null
SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @_tramoId
     LIMIT 2
     @_tramoId = 9a903c1b-9ccf-4d94-9872-41eaf271c396
   Después de leer el tramo con el mismo contexto: Tramo = RN99990020
```

Usar `bacheo.Tramo.Codigo` en el primer momento daría un `NullReferenceException` (deducido de que `Tramo` es `null`; no se corrió: SIN VERIFICAR). El segundo momento muestra por qué a veces «anda»: el mismo contexto ya había leído el tramo.

**Un límite al leer.** Un código mal formado, escrito por SQL como lo haría QGIS, hace fallar toda consulta que lea esa columna: se midió en [U-N2.1](#u-n2-1) (EJ-N2.7, `SALIDA.md`, paso 22, con el código `RX12`).

#### 5. Preguntas guía

- La pantalla muestra el código del tramo y la progresiva y el área de cada bacheo: ¿qué columnas tiene que pedir la consulta, y cuáles sobran si usás `Include`?
  - *Pista:* el SQL de «`Include`» y el de «La proyección», en [T-N2.7.5, parte 4](#t-n2-7-5), y la comparación que sigue a la proyección.
- Después de tu consulta, ¿qué sigue el contexto? ¿Lo vas a modificar? Si no, ¿por qué seguirlo?
  - *Pista:* los «Estados después…» de cada salida de [T-N2.7.5, parte 4](#t-n2-7-5); por qué no seguir lo que no se cambia, en [T-N2.1.5, parte 2](#t-n2-1-5).
- Una navegación funciona en una prueba y está en null en otra: ¿qué leyó antes el contexto en cada caso?
  - *Pista:* «La falla provocada: la navegación sin `Include`», en [T-N2.7.5, parte 4](#t-n2-7-5).
- ¿Qué devuelve tu proyección para un tramo sin bacheos? Escribilo y corrélo.
  - *Pista:* la guía no lo corrió (SIN VERIFICAR, en la parte 4): el `LEFT JOIN` de «La proyección», en [T-N2.7.5, parte 4](#t-n2-7-5), dice qué esperar; se responde con tu corrida de EJ-N2.14, con las órdenes de [T-N2.7.1, parte 4](#t-n2-7-1).
- ¿Cuándo no aplica? Cuando vas a modificar lo que leés: ahí necesitás las entidades seguidas ([T-N2.7.2](#t-n2-7-2)), con `Include` si la regla mira la relación. Y la consulta plana de zonas y rutas, sin relación que recorrer, es de [T-N2.1.5](#t-n2-1-5).
  - *Pista:* los conceptos de [T-N2.7.2, parte 2](#t-n2-7-2) y la consulta de rutas de [T-N2.1.5, parte 4](#t-n2-1-5).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La API devuelve la entidad `Tramo` leída con `Include` | Una proyección a un resumen: sólo lo que la pantalla muestra, y la entidad nunca existe |
| `bacheo.Tramo.Codigo` sin haber pedido el tramo | `Include(b => b.Tramo)` si se va a usar la navegación, o el código en la proyección |
| «Para leer, `Include` de todo, por las dudas» | Cada consulta pide sus columnas, y el SQL registrado lo muestra |

**Antipatrones.** Confiar en que el contexto «ya tiene» la entidad relacionada; leer con seguimiento lo que sólo se muestra; encadenar varios `Include` para una pantalla que usa tres columnas; devolver la entidad para «ahorrar» el DTO (el costo es publicar lo que la entidad tenga: [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)).

**Puntos clave.**
- `Include` trae las entidades relacionadas con un `JOIN` y el contexto las sigue.
- Una proyección trae sólo el resumen; no hay entidades y nada queda seguido.
- Sin `Include`, la navegación puede estar en null aunque la clave tenga valor.
- Para mostrar, proyectar; para modificar, entidades seguidas.

#### 7. Anexo

Plantilla comentada de una consulta proyectada:

```csharp
var resumen = await db.Tramos                                // ¿De qué entidad parte la pantalla?
    .Where(t => t.Id == id)                                  // ¿Qué filtro identifica lo pedido?
    .Select(t => new TramoConBacheos(                        // ¿Qué tipo de resumen, sin reglas ni entidades?
        t.Codigo, t.ProgresivaOrigenKm, t.ProgresivaDestinoKm, // ¿Qué columnas muestra la pantalla, y sólo ésas?
        db.Bacheos.Where(b => b.TramoId == t.Id)             // ¿Cómo llega a lo relacionado: navegación o clave?
            .OrderBy(b => b.ProgresivaKm)                    // ¿En qué orden lo muestra?
            .Select(b => new BacheoResumen(b.ProgresivaKm, b.AreaM2, b.Estado))
            .ToList()))
    .SingleAsync();                                          // ¿Uno, o una lista? ¿Qué pasa si no hay ninguno?
```

| Campo | Pregunta que lo completa |
| --- | --- |
| La entidad de partida | ¿Qué fila pide el usuario? |
| El resumen | ¿Qué ve la pantalla, y nada más? |
| Lo relacionado | ¿Por navegación (si existe) o por la clave foránea? |
| El final | ¿`SingleAsync`, `FirstOrDefaultAsync` o `ToListAsync`, y qué responde si no hay nada? |

**Lista de verificación.**
- [ ] El SQL registrado pide sólo las columnas del resumen.
- [ ] Después de la consulta, el contexto no sigue ninguna entidad.
- [ ] Ninguna navegación se usa sin `Include` o sin estar en la proyección.
- [ ] El caso «sin bacheos» está probado.

**Fuentes.**
- Microsoft Learn, [*Introduction to relationships*](https://learn.microsoft.com/en-us/ef/core/modeling/relationships) y [*Change Tracking - EF Core*](https://learn.microsoft.com/en-us/ef/core/change-tracking/).
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Arquitectura/Organizacion-Estilo-Rest-API/80-Implementacion-en-NET/Serializacion-y-Modelos.md`, L200.
- Repositorio de guías, revisión `883da15`: `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/` (`SALIDA.md`, 2026-12-09).
- `Caso-De-Estudio.md`, §8 (las reglas que no viven en la base).

<a id="t-n2-7-6"></a>
### T-N2.7.6 SQL propio desde EF Core: consultas, funciones y procedimientos

Marca PPS: esencial (quien viene de procedimientos almacenados los sigue llamando, ahora desde el contexto) · Escenarios: E2, E3, E4, E7 · Ejemplos: EJ-N2.17 (AC, con `SALIDA.md`; ver [T-N2.9.1](#t-n2-9-1)): las variantes D-EF, D-EF-1, INY, Q, F-1, F-2 y P-OUT; EJ-N2.15 (AC, con `SALIDA.md`; ver [T-N2.7.3](#t-n2-7-3)), filas 14 y 15; EJ-N2.19 (AC, con `SALIDA.md`; ver [T-N2.8.5](#t-n2-8-5)), paso 8

#### 1. Resumen ejecutivo

**Qué se aprende.** A mandar SQL escrito a mano por el contexto de EF Core sin que un dato de afuera se vuelva parte del SQL, a llamar a un procedimiento de PostgreSQL dentro de la transacción del contexto y a leer una función de la base, con una entidad sin clave o mapeada para LINQ.

**Qué se necesita.** [T-N2.1.3](#t-n2-1-3) (la unidad de trabajo y `SaveChangesAsync`) y [T-N2.7.2](#t-n2-7-2) (qué sigue el contexto). La transacción explícita aparece en [T-N2.1.3](#t-n2-1-3) como un párrafo opcional; aquí se muestra entera, sin darla por sabida. El procedimiento del ejemplo, `registrar_bacheo_y_completar_tramo`, se recibe hecho: cómo se lee y por qué es atómico está en [T-N2.9.3](#t-n2-9-3), que no hace falta leer antes.

Quien viene de procedimientos almacenados no deja de tenerlos el día que adopta EF Core: la base heredada los trae. EF Core no obliga a elegir entre LINQ y SQL: «Entity Framework Core allows you to drop down to SQL queries when working with a relational database» ([Microsoft Learn, *SQL Queries*](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries), actualizada el 2026-11-04, consultada el 2026-12-16). Lo que hay que cuidar son dos cosas: que el texto del SQL no se arme con un dato de afuera, y que el procedimiento quede en la misma transacción que lo que guarda el contexto. **No es el camino por omisión:** la regla del dominio vive en el código ([T-N1.4.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-1)); puesta en un procedimiento, queda escondida en la base. Tampoco es el DAO de [U-N2.9](#u-n2-9): aquí la conexión y la transacción son las del contexto.

#### 2. Definición

Dos términos de apoyo. Una **función** de la base devuelve un valor o un conjunto de filas y se usa dentro de una consulta; un **procedimiento** se llama solo, con `CALL`: «While a function is called as part of a query or DML command, a procedure is called in isolation using the CALL command» ([PostgreSQL 18, *User-Defined Procedures*](https://www.postgresql.org/docs/18/xproc.html), consultada el 2026-12-16). Y una **entidad sin clave** es una clase del modelo que EF lee y no guarda nunca: «never inserted, updated or deleted on the database» ([Microsoft Learn, *Keyless Entity Types*](https://learn.microsoft.com/en-us/ef/core/modeling/keyless-entity-types), consultada el 2026-12-16).

**¿Qué método uso para mandar mi propio SQL, según lo que devuelve?**

**Respuesta: `FromSql` si devuelve filas de una entidad del modelo, `SqlQuery<T>` si devuelve un valor o un tipo que no está en el modelo, y `ExecuteSql` si no devuelve filas.**

Las tres, en [*SQL Queries*](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries):
- `FromSql` empieza una consulta LINQ desde un `DbSet`: «FromSql can only be used directly on a `DbSet`. It cannot be composed over an arbitrary LINQ query». Sobre lo que devuelve se puede seguir escribiendo LINQ: «EF Core will treat your SQL as a subquery and compose over it in the database». Con una condición: «The SQL query must return data for all properties of the entity type».
- `SqlQuery<T>` está en `context.Database`: «allows you to easily query for scalar, non-entity types». Para componer encima de un valor, la columna se llama `Value`: «you must name the output column `Value`». Con un tipo propio, «introduced in EF Core 8.0»; ese tipo no entra al modelo, y por eso los tipos así «don't have keys defined and cannot have relationships to other types».
- `ExecuteSql` manda una orden que no devuelve filas, «typically for modifying data in the database or calling a stored procedure which doesn't return any result sets», y devuelve la cantidad de filas modificadas.

**Qué no es:** un reemplazo de LINQ: es para cuando «the query you want can't be expressed using LINQ, or if a LINQ query causes EF to generate inefficient SQL» (misma página).

**¿Por qué `$"… {codigo}"` es seguro y `"…" + codigo` no, si los dos se ven iguales?**

**Respuesta: porque el texto interpolado que recibe `FromSql`, `SqlQuery` o `ExecuteSql` no se arma como texto: cada `{…}` viaja como un parámetro de la base. El texto armado con `+` llega a la base con el valor adentro, y el valor puede cambiar la consulta.**

Microsoft: «While this syntax may look like regular C# string interpolation, the supplied value is wrapped in a `DbParameter`… This makes FromSql safe from SQL injection attacks»; en cambio, «the FromSqlRaw method can be vulnerable to SQL injection attacks, if improperly used»; y `ExecuteSql` «protects against SQL injection by using safe parameterization, just like FromSql» ([*SQL Queries*](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)). Las variantes `…Raw` (`FromSqlRaw`, `SqlQueryRaw`, `ExecuteSqlRaw`) reciben un texto ya armado, para cuando una parte no puede ser parámetro, como el nombre de una columna; la responsabilidad pasa a quien escribe: «always make sure values are either from a safe origin, or are properly sanitized» (misma página). Las dos que la guía ya usó están bien, porque no entra nada de afuera: la prueba de QGIS de [T-N2.2.2](#t-n2-2-2) («los valores son constantes de la prueba») y el texto fijo de [T-N2.9.4](#t-n2-9-4).

**Qué no es:** una protección del compilador con la que se pueda contar. El analizador de EF Core avisa (EF1002) cuando el texto de `ExecuteSqlRawAsync` se arma interpolado, como ya mostró [T-N2.2.2](#t-n2-2-2): su prueba lo apaga con `#pragma warning disable EF1002` (`EJ-N2.10/…/ConBase/GeometriaTests.cs` L13-L15). Con `+` no avisa: en la corrida de EJ-N2.17, el `FromSqlRaw` armado con `+` compiló con 0 avisos (`EJ-N2.17/SALIDA.md` L246). Si avisa ante un `FromSqlRaw` con texto interpolado queda SIN VERIFICAR: no se corrió.

**Si guardo con `SaveChangesAsync` y después llamo a un procedimiento, ¿quedan los dos en la misma transacción?**

**Respuesta: sólo si abrís la transacción antes, con `BeginTransactionAsync`, y la confirmás después de las dos. `ExecuteSql` no abre ninguna, y `SaveChangesAsync` abre y confirma la suya.**

La página de la API lo dice para `ExecuteSql`: «Note that this method does not start a transaction. To use this method with a transaction, first call BeginTransaction… or UseTransaction» ([Microsoft Learn, *RelationalDatabaseFacadeExtensions.ExecuteSql*](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationaldatabasefacadeextensions.executesql), consultada el 2026-12-16). Y la de transacciones muestra el patrón con «two `SaveChanges` operations and a LINQ query being executed in a single transaction» ([*Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions), consultada el 2026-12-16). La forma, entera:

```csharp
// src/EJ-N2.17.Contraste/Application/SqlPropioConEf.cs (adaptado de D-EF, L46-L69)
await using var contexto = new ContrasteDbContext(cadena);
var transaccion = await contexto.Database.BeginTransactionAsync();   // antes de todo
var tramo = await contexto.Tramos.FindAsync(tramoId) ?? throw new DomainException("El tramo no existe.");
contexto.Bacheos.Add(Bacheo.Crear(tramo, 13.0m, 0.90m));
await contexto.SaveChangesAsync();                                    // escribe, no confirma
await contexto.Database.ExecuteSqlAsync(                              // cada {…} es un parámetro
    $"CALL registrar_bacheo_y_completar_tramo({Guid.NewGuid()}, {tramoId}, {progresivaKm}, {areaM2}, {codigo})");
await transaccion.CommitAsync();                                      // confirma las dos cosas
```

(Resumen del método: en el archivo la transacción es opcional, para correr también el control D-EF-1.)

Una condición del lado de PostgreSQL: el procedimiento no puede confirmar por dentro. «If CALL is executed in a transaction block, then the called procedure cannot execute transaction control statements» ([PostgreSQL 18, *CALL*](https://www.postgresql.org/docs/18/sql-call.html), consultada el 2026-12-16). El de la variante D no lo hace ([T-N2.9.3](#t-n2-9-3)). El texto del error si lo hiciera queda SIN VERIFICAR: no se corrió.

**Qué no es:** un aviso al contexto. El `CALL` no pasa por el seguimiento: lo que el contexto tiene en memoria no cambia hasta `ReloadAsync`; y si la transacción falla, el contexto sigue creyendo guardado lo que guardó `SaveChangesAsync` (parte 4). Criterio de esta guía: después de un fallo, ese contexto se descarta.

**¿Cómo leo una función de la base, y con qué tipo de C# recibo sus filas?**

**Respuesta: en PostgreSQL, lo que devuelve filas es una función, y se lee con `FromSql` sobre una entidad sin clave o con `SqlQuery<T>`; una función escalar se mapea con `HasDbFunction` para usarla dentro de LINQ.**

En PostgreSQL un procedimiento no devuelve un valor: «Procedures do not return a function value… can instead return data to their callers via output parameters» ([PostgreSQL 18, *User-Defined Procedures*](https://www.postgresql.org/docs/18/xproc.html)); lo que devuelve filas es una función, y Npgsql lo dice así: «PostgreSQL functions… always return a single table - they can all be considered TVFs» ([Npgsql, *Basic usage*](https://www.npgsql.org/doc/basic-usage.html), consultada el 2026-12-16).

- **La entidad sin clave** está en el modelo: lleva configuración, se compone con LINQ y no se sigue. Se declara «with a `[Keyless]` data annotation or a `.HasNoKey()` method call», y uno de sus usos es «Serving as the return type for SQL queries» ([*Keyless Entity Types*](https://learn.microsoft.com/en-us/ef/core/modeling/keyless-entity-types)). A cambio, hay que cuidar la migración: EF «can create tables for your entities via migrations», y la salida que la deja fuera es `ToTable(…, t => t.ExcludeFromMigrations())`, con la que «migrations will not create» esa tabla ([Microsoft Learn, *Entity Types*](https://learn.microsoft.com/en-us/ef/core/modeling/entity-types), consultada el 2026-12-16). `ToFunction` no sirve para una función con argumentos: «the function must be parameterless» (misma página). Qué genera la migración con sólo `HasNoKey()` no lo dice ninguna página: lo mide la fila 14 de EJ-N2.15 (parte 4).
- **`SqlQuery<T>` con un tipo sin mapear** no toca el modelo ni la migración: para una lectura suelta.
- **`HasDbFunction`** mapea una función escalar a un método de C#: «the functions need to be mapped to a CLR method during model configuration» ([Microsoft Learn, *User-defined function mapping*](https://learn.microsoft.com/en-us/ef/core/querying/user-defined-function-mapping), consultada el 2026-12-16). Los ejemplos de esa página son de SQL Server; con Npgsql lo mide el ejemplo. La función tabular con parámetros mapeada así («a user-defined CLR method returning an `IQueryable` of entity types», misma página) sólo se nombra: no se corrió.

Un procedimiento con parámetros de salida devuelve una fila: «If the procedure has any output parameters, then a result row will be returned», y en su lugar «it's customary to just write NULL» ([*CALL*](https://www.postgresql.org/docs/18/sql-call.html)); Npgsql desaconseja los parámetros de salida de ADO.NET («is discouraged», [*Basic usage*](https://www.npgsql.org/doc/basic-usage.html)).

**Qué no es:** el mapeo de `SaveChanges` a procedimientos, de EF 7, que «does not imply that stored procedures are recommended» ([*What's New in EF Core 7.0*](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-7.0/whatsnew), consultada el 2026-12-16); sólo se nombra (parte 7).

El artefacto del tema, la tabla «objeto de la base», está en la parte 7.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 · No aplica | El compromiso se consulta con LINQ ([T-N2.7.5](#t-n2-7-5)) | — |
| E2 | Un alta que guarda con el contexto y termina con un procedimiento: la transacción del contexto tiene que alcanzar al `CALL` (variante D-EF) | Sin cambio por contexto |
| E3 | QGIS escribe directo en las tablas y no pasa por el `CALL`: lo que valida el procedimiento no lo alcanza ([T-N2.9.3](#t-n2-9-3)); sí lo alcanzan las restricciones de la tabla | C3: la regla que tiene que valer también para QGIS no va en un procedimiento |
| E4 | En otra computadora, la base nace de las migraciones: si la aplicación llama a una función o a un procedimiento, lo crea una migración con `migrationBuilder.Sql` ([T-N2.3.1](#t-n2-3-1); filas 14 y 15 de EJ-N2.15) | C3: cierre del compromiso |
| E5, E6 · No aplica | Son de las extensiones opcionales | — |
| E7 | La base que entrega el organismo trae funciones y procedimientos; el *scaffold* no los lee y la línea base tiene que reponerlos (EJ-N2.19, paso 8; [T-N2.8.5](#t-n2-8-5)) | C5: con datos parciales, las funciones se leen igual |

En EJ-N2.17 la función y el procedimiento van en `Base/esquema.sql`, porque ese ejemplo no tiene migraciones; en el proyecto del caso irían en una migración.

#### 4. Ejemplos concretos

**EJ-N2.17 (ver [T-N2.9.1](#t-n2-9-1)), sección «SQL propio desde EF».** Siete variantes del mismo programa, sin `tests/`: cada una termina en una o más líneas «Comprobación: bien» o «EN ROJO», y con un rojo el programa sale con 1. Dónde: `Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/` (en adelante `EJ-N2.17/`), código en `src/EJ-N2.17.Contraste/Application/SqlPropioConEf.cs` e `Infrastructure/Ef/BacheoDeTramo.cs`, salida en `EJ-N2.17/SALIDA.md` L230-L365 (2026-12-16, EF Core 10.0.12, Npgsql 10.0.3, PostgreSQL 18.7; revisión `c8a6e00`). Los contenedores se abren como en `EJ-N2.17/SALIDA.md` L12-L26; adentro del SDK:

```bash
dotnet build EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo.slnx
dotnet run --no-build --project src/EJ-N2.17.Contraste -- D-EF D-EF-1 INY Q F-1 F-2 P-OUT
```

Tres objetos nuevos, chicos e ILUSTRATIVOS (`Base/esquema.sql` L69-L93): la función tabular `bacheos_de_tramo(uuid)`, la escalar `area_bacheada_m2(uuid)` (el área bacheada del tramo) y el procedimiento `contar_bacheos_de_tramo(p_tramo uuid, INOUT cantidad integer)`.

**D-EF y su control D-EF-1: el `CALL` en la transacción del contexto.** El alta guarda con EF un bacheo en el km 13 y llama al procedimiento de D, que guarda otro en el km 15 y completa el tramo. Con el código libre quedan las tres escrituras (`EJ-N2.17/SALIDA.md` L53). Con el código repetido, el `CALL` falla con 23505 y la base no guarda nada, ni siquiera el bacheo que `SaveChangesAsync` ya había escrito (L53, L296-L301):

```text
    [EF Core]  Failed executing DbCommand (2ms) […]CALL registrar_bacheo_y_completar_tramo(@p0, @p1, @p2, @p3, @p4)
    [servicio] El bacheo del km 13.0, para el contexto: Unchanged
    [servicio] Después de ChangeTracker.Clear: Detached
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
```

El `CALL` llegó con sus cinco valores como `@p0` … `@p4` y entró en la transacción abierta antes (L251). El contexto da por guardado (`Unchanged`) un bacheo que la base deshizo, hasta `ChangeTracker.Clear`. Con el código libre, el tramo seguido queda con `Codigo=NULL` después del `CALL` hasta `ReloadAsync` (L251).

D-EF-1 es lo mismo sin la transacción común, y es el control: sin él la prueba no distingue, porque el `CALL` solo ya es atómico (L252). Con el código repetido queda el bacheo del km 13, a medias (L54; L314-L320: «Bacheos: ProgresivaKm=13.000 AreaM2=0.90 Estado=1»).

**INY, la falla provocada: un valor de afuera.** El código `x' OR '1'='1`, por los dos caminos (L322-L331). Interpolado en `FromSql`, llega como `SELECT * FROM "Tramos" WHERE "Codigo" = @p0` y da 0 filas. Armado con `+` en `FromSqlRaw`, llega como `SELECT * FROM "Tramos" WHERE "Codigo" = 'x' OR '1'='1'` y da «Filas: 2 de 2: el valor entró al SQL como condición».

**Q, F-1 y F-2: las dos funciones.**
- **Q** (L333-L339): `SqlQuery<decimal>($"""SELECT area_bacheada_m2({tramoId}) AS "Value" """).SingleAsync()`; EF compone encima (`SELECT s."Value" FROM (…) AS s LIMIT 2`) y da 2.70 m², lo mismo que la suma con LINQ.
- **F-1** (L341-L348): `FromSql($"SELECT * FROM bacheos_de_tramo({tramoId})")` sobre la entidad sin clave `BacheoDeTramo`, con un `Where` encima. El SQL enviado: `SELECT c."AreaM2", c."Estado", c."ProgresivaKm" FROM (SELECT * FROM bacheos_de_tramo(@p0)) AS c WHERE c."AreaM2" > 1.0 ORDER BY c."ProgresivaKm"`; «Entradas que sigue el contexto: 0».
- **F-2** (L350-L356): con `HasDbFunction`, el `Select` llega como `SELECT t."ProgresivaOrigenKm", area_bacheada_m2(t."Id") AS "Area" FROM "Tramos" AS t …`. La configuración, en `ContrasteDbContext.cs` L56-L62:

```csharp
modelo.Entity<BacheoDeTramo>(e =>
{
    e.HasNoKey();
    e.ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations());   // medido en la fila 14 de EJ-N2.15
});
modelo.HasDbFunction(typeof(ContrasteDbContext).GetMethod(nameof(AreaBacheadaM2), [typeof(Guid)])!)
    .HasName("area_bacheada_m2");
```

El método `AreaBacheadaM2` lanza `NotSupportedException` si se llama fuera de una consulta (`ContrasteDbContext.cs` L20-L22): sólo existe para que EF lo traduzca.

**P-OUT: el parámetro `INOUT`.** El programa tiene dos formas, en orden fijo, y corrió la primera (`EJ-N2.17/SALIDA.md` L257, L358-L365): `SqlQuery<CantidadDeBacheos>($"CALL contar_bacheos_de_tramo({tramoId}, NULL)").ToListAsync()`, con `NULL` en el lugar del `INOUT`, devuelve una fila con la columna `cantidad` («cantidad=2»), que se lee con `[Column("cantidad")]` (`SqlPropioConEf.cs` L234-L238) y sin componer. La segunda forma, un `NpgsqlParameter` con `Direction = InputOutput` en `ExecuteSqlRaw`, no hizo falta: SIN VERIFICAR. Tampoco se corrió un `SqlQuery` compuesto sobre un `CALL` (`SALIDA.md` L259).

**Las comprobaciones fallan cuando deben.** En una copia, con D-EF sin transacción y D-EF-1 con ella, `FromSqlRaw` y `+` en INY y las tres funciones alteradas: «Comprobaciones en rojo: 8», código de salida 1 (`EJ-N2.17/SALIDA.md` L247). El programa emite nueve: la de D-EF con el código libre es de control, da bien con la transacción y sin ella, y no separa D-EF de D-EF-1; los separa el código repetido (misma línea). Lo de antes sigue andando: `-- A B C B-1 B-2 C-1 D` da la «Salida completa» publicada (L246).

**EJ-N2.15 (ver [T-N2.7.3](#t-n2-7-3)), filas 14 y 15, con su migración.** Dónde: `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/SALIDA.md`, «Cuarta corrida» (L1838-L2242; 2026-12-16; EF Core 10.0.12 con Npgsql 10.0.3, y 10.0.16 con 10.0.4). Cada fila tiene su contexto en `src/EJ-N2.15.Anexo.Mapeos/Filas/` y una migración `Inicial` a la que se agregó a mano el `migrationBuilder.Sql` que crea la función en `Up` y la borra en `Down` (`Migraciones/Fila14/20261216163400_Inicial.cs` L52 y L65; `Fila15/20261216163402_Inicial.cs` L51 y L64). La hoja compañera HC-01E muestra las filas 14 y 15 completas: para cada una, la configuración, lo que queda en la base, la consulta que la usa y el SQL que sale ([HC-01E-pantalla.png](HC-01E-pantalla.png), en el [anexo de mapeos](Anexo-Mapeos-EF-Core.md#anexo-mapeos)).

- **La falla provocada (paso 24, L2088-L2114):** con sólo `HasNoKey()`, `dotnet ef migrations add` genera `migrationBuilder.CreateTable(name: "BacheosDeTramo", …)` con sus tres columnas: la clase de lectura gana una tabla que nadie va a llenar. Con `.ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations())` la migración crea `Tramos`, `Bacheos` y la función, y en la base quedan «tablas "BacheosDeTramo" en la base: 0» (L2000).
- **La fila 15:** `HasDbFunction(…).HasName("area_bacheada_m2")` traduce el `Select` a `SELECT t."Codigo", area_bacheada_m2(t."Id") AS "AreaM2" FROM "Tramos" AS t`; un tramo sin bacheos da 0, por el `coalesce` de la función (L1870).
- **Las pruebas:** 17 de 17 (L1852), entre ellas `La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave`, que se pone en rojo si cambia el nombre de la función (L1858-L1859). La prueba de la migración y el modelo **no ve** que se quite `ExcludeFromMigrations` después de generar la migración: siguen 15 de 15 (paso 25, L1857), y el motivo no se midió. Lo ve la de la función, que mira también el modelo de diseño (`IDesignTimeModel`): quitarlo da 1 de 17 en rojo (paso 35, L2324-L2328).

**EJ-N2.19, paso 8** (`SALIDA.md`, pasos 8b a 8e): la función y el procedimiento de la base heredada, que el *scaffold* no lee, se reponen en la línea base con `migrationBuilder.Sql`. El detalle, en [T-N2.8.5](#t-n2-8-5).

#### 5. Preguntas guía

- Guardaste un bacheo con `SaveChangesAsync` y después el `CALL` falló: ¿qué quedó en la base si no abriste una transacción antes, y qué si la abriste?
  - *Pista:* el bloque «¿quedan los dos en la misma transacción?» de [T-N2.7.6, parte 2](#t-n2-7-6) y D-EF frente a D-EF-1 en la parte 4.
- La base deshizo todo, pero seguís usando el mismo contexto: ¿qué cree el contexto del bacheo que guardaste, y qué hacés con él?
  - *Pista:* las líneas `Unchanged` y `Detached` de D-EF en [T-N2.7.6, parte 4](#t-n2-7-6).
- El código de un tramo llega de un formulario: ¿cómo lo ponés en el SQL para que `x' OR '1'='1` no devuelva todas las filas, y por qué no alcanza con que compile sin avisos?
  - *Pista:* el bloque «¿Por qué `$"… {codigo}"` es seguro…?» de [T-N2.7.6, parte 2](#t-n2-7-6) y la variante INY.
- Tenés que leer las filas de una función de la base: ¿entidad sin clave o `SqlQuery<T>`? ¿Qué te pide la primera en la migración?
  - *Pista:* el bloque «¿Cómo leo una función de la base…?» de [T-N2.7.6, parte 2](#t-n2-7-6), F-1 y la fila 14 de EJ-N2.15.
- Pasaste una validación del alta a un procedimiento: ¿qué regla quedó escrita dos veces, y quién la saltea?
  - *Pista:* la fila E3 de [T-N2.7.6, parte 3](#t-n2-7-6) y la tabla de tres lugares de [T-N2.9.3](#t-n2-9-3).
- ¿Cuándo no aplica? Cuando LINQ alcanza: el SQL propio el compilador no lo revisa contra el modelo. Y cuando la regla es del dominio ([T-N1.4.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-1)).
  - *Pista:* el resumen de [T-N2.7.6, parte 1](#t-n2-7-6) y el bloque «¿Qué método uso…?» de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `FromSqlRaw("… WHERE \"Codigo\" = '" + codigo + "'")` con un código que llega de afuera | `FromSql($"… WHERE \"Codigo\" = {codigo}")`: el registro muestra `@p0` |
| `SaveChangesAsync` y después `ExecuteSqlAsync($"CALL …")`, sin transacción común | `BeginTransactionAsync` antes de los dos y `CommitAsync` después; captura de la base tras un fallo provocado |
| Después de un fallo, el mismo contexto sigue en uso | El contexto se descarta (o `ChangeTracker.Clear`) y se vuelve a leer |
| Una regla nueva del alta, en un procedimiento | La regla en el dominio ([T-N1.4.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-1)) |
| Una entidad sin clave con sólo `HasNoKey()` y la migración sin leer | `ToTable(…, t => t.ExcludeFromMigrations())` y la migración leída: ningún `CreateTable` para la clase de lectura |
| La función que usa la aplicación se crea a mano en la base | La crea una migración con `migrationBuilder.Sql`, con su `DROP` en `Down` |

**No es malo, y se dice:** un `ExecuteSqlRaw` con un texto armado sólo con constantes, como la prueba de QGIS de [T-N2.2.2](#t-n2-2-2): no recibe nada de afuera.

**Antipatrones.** Confiar en que el analizador avise ante SQL armado: con `+` no avisó (`EJ-N2.17/SALIDA.md` L246); un procedimiento que confirma por dentro llamado desde una transacción; esconder en la base una regla del dominio.

**Puntos clave.**
- `FromSql` para entidades, `SqlQuery<T>` para un valor o un tipo suelto, `ExecuteSql` para una orden sin filas.
- El texto interpolado viaja como parámetro; el armado a mano, no.
- `ExecuteSql` no abre transacción: para que el `CALL` y `SaveChangesAsync` vayan juntos, se abre antes.
- En PostgreSQL lo que devuelve filas es una función; un procedimiento devuelve, como mucho, la fila de sus parámetros de salida.
- La función y el procedimiento que usa la aplicación los crea una migración.

#### 7. Anexo

La tabla del tema, una fila por objeto de la base que usa la aplicación:

| Objeto de la base | Cómo se llama desde EF Core | Qué devuelve | Quién lo crea |
| --- | --- | --- | --- |
| Función que devuelve filas (`RETURNS TABLE`) | `FromSql` sobre una entidad sin clave (se compone), o `SqlQuery<T>` | Filas | Una migración con `migrationBuilder.Sql` |
| Función escalar | `SqlQuery<T>` con la columna `Value`, o `HasDbFunction` dentro de LINQ | Un valor | Una migración con `migrationBuilder.Sql` |
| Procedimiento sin parámetros de salida | `ExecuteSql($"CALL …")`, en la transacción del contexto si hace falta | Un entero, que el ejemplo no lee | Una migración con `migrationBuilder.Sql` |
| Procedimiento con `INOUT` u `OUT` | `SqlQuery<T>($"CALL …(…, NULL)")`, sin componer | Una fila con los parámetros de salida | Una migración con `migrationBuilder.Sql` |
| Lo que trae una base heredada | Lo mismo, según su tipo | — | El *scaffold* no lo lee: se repone en la línea base ([T-N2.8.5](#t-n2-8-5)) |

**Recuadro · SQL Server (de la fuente, no corrido).** La diferencia que más pesa para quien viene de ahí: en SQL Server un procedimiento devuelve filas, y se lee con `FromSql` y `EXECUTE`, sin componer encima: «SQL Server doesn't allow composing over stored procedure calls, so any attempt to apply additional query operators to such a call will result in invalid SQL. Use AsEnumerable or AsAsyncEnumerable right after FromSql» ([*SQL Queries*](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)). El ejemplo oficial: `FromSql($"EXECUTE dbo.GetMostPopularBlogsForUser @filterByUser={user}")` (misma página). En PostgreSQL, en cambio, lo que devuelve filas es una función, y sobre ella sí se compone (F-1). Los parámetros de salida de T-SQL llevan `OUTPUT` en la definición y en la llamada; de `OUTPUT`, la página dice: «Specifies that the module or command string returns a parameter. The matching parameter… must also have been created by using the keyword OUTPUT» ([Microsoft Learn, *EXECUTE (Transact-SQL)*](https://learn.microsoft.com/en-us/sql/t-sql/language-elements/execute-transact-sql), consultada el 2026-12-16). Cómo se lee ese parámetro con un `SqlParameter` y `Direction = Output` desde `ExecuteSql`: SIN VERIFICAR (la documentación oficial de EF Core no lo muestra, y no se corrió).

**Sólo se nombran:** `ToSqlQuery`, las vistas ([T-N2.8.5](#t-n2-8-5)) y el mapeo de `SaveChanges` a procedimientos (en Npgsql, PostgreSQL 14 o más «for output parameters», [notas de EF Core 7.0](https://www.npgsql.org/efcore/release-notes/7.0.html)).

**Lista de verificación.**
- [ ] Ningún texto SQL se arma con `+` o con interpolación propia a partir de un dato de afuera; cada `…Raw` tiene un comentario que dice de dónde vienen sus valores.
- [ ] Si un alta usa `SaveChangesAsync` y un `CALL`, los dos están dentro de un `BeginTransactionAsync` … `CommitAsync`, y hay una captura de la base tras un fallo provocado en el `CALL`.
- [ ] El procedimiento llamado dentro de esa transacción no tiene `COMMIT` ni `ROLLBACK`.
- [ ] Después de un fallo, el contexto no se reutiliza.
- [ ] Cada entidad sin clave tiene `ExcludeFromMigrations` (o equivalente) y la migración generada no le crea tabla.
- [ ] Cada función o procedimiento que usa la aplicación tiene su `migrationBuilder.Sql` en `Up` y su `DROP` en `Down`.

**Fuentes.** Todas consultadas el 2026-12-16.
- Microsoft Learn: [*SQL Queries*](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries) (actualizada el 2026-11-04); [*ExecuteSql*](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationaldatabasefacadeextensions.executesql); [*Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions); [*Keyless Entity Types*](https://learn.microsoft.com/en-us/ef/core/modeling/keyless-entity-types); [*Entity Types*](https://learn.microsoft.com/en-us/ef/core/modeling/entity-types); [*User-defined function mapping*](https://learn.microsoft.com/en-us/ef/core/querying/user-defined-function-mapping); [*What's New in EF Core 7.0*](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-7.0/whatsnew); [*EXECUTE (Transact-SQL)*](https://learn.microsoft.com/en-us/sql/t-sql/language-elements/execute-transact-sql).
- PostgreSQL 18: [*User-Defined Procedures*](https://www.postgresql.org/docs/18/xproc.html), [*CALL*](https://www.postgresql.org/docs/18/sql-call.html). Npgsql: [*Basic usage*](https://www.npgsql.org/doc/basic-usage.html), [*EF Core 7.0 release notes*](https://www.npgsql.org/efcore/release-notes/7.0.html).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/` (revisión `c8a6e00`; `SALIDA.md`, «SQL propio desde EF», L230-L365, 2026-12-16; `Base/esquema.sql` L69-L93; `Application/SqlPropioConEf.cs`; `Infrastructure/Ef/ContrasteDbContext.cs` L20-L22 y L56-L62); `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/` (revisión `af1043c`; `SALIDA.md`, «Cuarta corrida», L1838-L2242, 2026-12-16, y «Quinta corrida», L2244-L2361, 2026-12-17); `Ejemplos/01-Clean/EJ-N2.19-Base-Existente-Y-Linea-Base/` (revisión `c8a6e00`; `SALIDA.md`, pasos 8b a 8e).

<a id="u-n2-3"></a>
## U-N2.3 Evolución versionada del esquema

Marca PPS: esencial (tarea 7 del Plan de Trabajo de la PPS, «Estructura versionada según el diccionario») · complementario (T-N2.3.2) · opcional (T-N2.3.4)

**Qué es.** Hasta [U-N2.2](#u-n2-2) la base del caso nació una sola vez, vacía, con la primera migración; en un proyecto vivo el modelo sigue cambiando cuando la base ya tiene tramos cargados, y la base no se entera sola. Esta unidad enseña a llevar cada cambio del modelo a la base sin perder lo que ya está, a aplicarlo en otra computadora, y qué no se hace. Todo eso supone que manda la clase: el modelo es la fuente de verdad y la base lo sigue por migraciones. Es una de tres estrategias para el esquema, la de este proyecto; las otras dos están en [T-N2.8.4](#t-n2-8-4).

**Para quién.** El practicante que cambia el modelo del tramo cuando ya hay tramos en la base (escenario E1; la superficie es el contexto C4) y el que tiene que levantar el sistema en una computadora que nunca lo tuvo (E4). Sirve igual con el desarrollo tradicional o con SDD (contexto C1), y en el compromiso y en los Bloques (contexto C3): cambia quién aplica las migraciones y cómo se pide la evidencia, no la migración. Los ids de escenario (E1 a E7) y de contexto (C1 a C5) son los del marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Cambiar el modelo, generar la migración, leer su código y su SQL antes de aplicarla, corregirla cuando choca con los datos que ya están, aplicarla con la actualización local a una base vacía y a una que tiene la migración anterior, y explicar por qué el esquema no se crea desde el modelo; en complementario, producir el script idempotente y aplicarlo dos veces sin cambiar nada. Se comprueba reproduciendo los pasos 4 a 15 de EJ-N2.8 contra su `SALIDA.md`, desde el estado de partida que esa salida describe (la carpeta guarda el estado final: ver [T-N2.3.1](#t-n2-3-1)), distinguiendo la migración de la instantánea (la pregunta de identificación de la unidad) y con el punto 4 de la definición de terminado del Plan de Trabajo de la PPS: «revisada (por los dos cuando corresponde, D.3), integrada, y el sistema levanta desde cero».

**Qué hay que saber antes.**
- [U-N2.2](#u-n2-2) (esta guía, «PostgreSQL con PostGIS desde .NET»): el proveedor de PostgreSQL y la cadena de conexión que llega por una variable de entorno.
- [T-N2.1.4](#t-n2-1-4) (esta guía, «Del diccionario al esquema»): qué tablas, claves y restricciones salen del diccionario.
- [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) (complemento de Entorno, «Git y ramas cortas»): qué es un commit, porque la migración y la instantánea entran juntas en el mismo.
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno, «Contenedores, imágenes, volúmenes»): los ejemplos levantan la base y el SDK en contenedores.
- La herramienta `dotnet ef` se usa aquí antes de que la guía la explique: se da hecha en el manifiesto `.config/dotnet-tools.json` del repositorio de guías (`dotnet-ef` 10.0.12, que trae `dotnet tool restore`); se aprende en [T-N2.8.1](#t-n2-8-1), el capítulo siguiente.
- Los datos del caso (zonas, rutas, los tramos `RN99990020` y `RN99990030` y el catálogo de superficie) se dan hechos en `Caso-De-Estudio.md` (§3.1 y §5.2).

**Temas.** [T-N2.3.1 Migración, instantánea, actualización local](#t-n2-3-1) · [T-N2.3.2 Historial, script idempotente y *bundle*](#t-n2-3-2) · [T-N2.3.3 Lo que no se hace](#t-n2-3-3) · [T-N2.3.4 La base que dice su versión](#t-n2-3-4)

<a id="t-n2-3-1"></a>
### T-N2.3.1 Migración, instantánea, actualización local

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N2.8 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`); EJ-N2.7 (AC, segunda parte: corrida el 2026-12-09, con `SALIDA.md`); EJ-N2.5 (E, texto)

#### 1. Resumen ejecutivo

**Qué se aprende.** A llevar un cambio del modelo a una base que ya tiene datos: generar la migración, leerla antes de aplicarla, corregirla si choca con lo que hay, y aplicarla en tu computadora.

**Qué se necesita.** El modelo del tramo de [U-N2.1](#u-n2-1) con el proveedor de [U-N2.2](#u-n2-2); una base PostgreSQL en un contenedor; `dotnet ef` restaurado desde el manifiesto del repositorio.

Agregaste la superficie a la clase `Tramo` y a su configuración. El código compila, pero la tabla `Tramos` de la base no tiene esa columna: nadie se la agregó. La migración es el archivo que describe ese paso, del esquema de ayer al de hoy; la herramienta la genera comparando tu modelo con una foto del modelo anterior, la instantánea, y la base la recibe cuando la aplicás. Esta sección hace el recorrido completo con la superficie, sobre una base con dos tramos cargados, y muestra que la migración tal como sale de la herramienta la base la rechaza: por eso se lee antes de aplicarla. La migración aplicada deja una fila en el historial, que usa [T-N2.3.2](#t-n2-3-2).

#### 2. Definición

**¿Cómo se entera la base de que agregué la superficie al tramo?**

**Respuesta: no se entera sola; se entera por una migración, un archivo de código que describe el paso del esquema anterior al nuevo y que vos aplicás.**

Resuelve cambiar el esquema sin tirar la base: «The migrations feature in EF Core provides a way to incrementally update the database schema to keep it in sync with the application's data model while preserving existing data in the database» ([Microsoft Learn, *Migrations Overview*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)). Cada migración tiene dos métodos: `Up`, que hace el paso, y `Down`, que lo deshace. En EJ-N2.8, cambiar el modelo no toca la base (paso 3); la herramienta avisa que falta una migración (paso 4) y `dotnet ef migrations add SuperficieDelTramo` la escribe (paso 5). **Qué no es:** crear el esquema desde el modelo. Eso arma las tablas de hoy, de una vez, sin anotar ningún paso, y deja una base que ya no se puede migrar ([T-N2.3.3](#t-n2-3-3)). Tampoco es un `ALTER TABLE` escrito a mano en tu base: cambia esa base y ninguna otra, no queda en el historial, y la próxima migración que genere la herramienta no lo sabe. Ni es la instantánea, que se define abajo.

**¿Contra qué compara la herramienta mi modelo para saber qué cambió desde la última migración?**

**Respuesta: contra la instantánea del modelo, un archivo de código (`TramosDbContextModelSnapshot.cs`) que la herramienta reescribe cada vez que agrega una migración.**

Resuelve calcular la diferencia sin mirar la base: «EF Core compares the current model against a snapshot of the old model to determine the differences, and generates migration source files»; «the model snapshot is one of the files generated by EF Core when you add a migration, and is checked into source control» (*Migrations Overview*, la misma página). **Qué no es:** la migración. La instantánea no se aplica a la base ni tiene `Up` ni `Down`; describe el modelo entero, no un paso. Criterio de esta guía: la instantánea entra en el mismo commit que su migración y no se edita a mano. En EJ-N2.8 se editó la migración y no la instantánea, y la herramienta siguió diciendo que no había cambios sin migrar (paso 15).

**¿Cómo veo, sin tocar la base, el SQL que va a mandar el cambio?**

**Respuesta: con `dotnet ef migrations script <desde> <hasta>`, que imprime el SQL de esas migraciones sin aplicarlo.**

Resuelve leer antes de aplicar: «always inspect the generated migrations and test them before applying to a production database. A migration may drop a column when the intent was to rename it, or may fail for various reasons when applied to a database» ([Microsoft Learn, *Applying Migrations*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)). En EJ-N2.8 el SQL mostró la columna obligatoria con `DEFAULT 0` antes de una restricción que sólo admite 1 y 2 (paso 7); aplicada sobre dos tramos, falló (paso 11). **Qué no es:** el script idempotente de [T-N2.3.2](#t-n2-3-2), que se arma para aplicar en otra base; este es para leer.

**¿Con qué orden llevo la base de mi computadora hasta la última migración mientras desarrollo?**

**Respuesta: con la actualización local, `dotnet ef database update`.**

Resuelve el día a día: «For local development, `dotnet ef database update` or `Update-Database` is usually the simplest option» (*Applying Migrations*). Si la base no existe, la crea; después aplica las migraciones que no figuran en el historial (EJ-N2.7, paso 14), y la segunda vez no aplica nada (paso 15). Con un nombre, `dotnet ef database update Inicial`, lleva la base hasta esa migración (EJ-N2.8, paso 8). **Qué no es:** el camino a producción. La misma página advierte: «The SQL commands are applied directly by the tool, without giving the developer a chance to inspect or modify them», y la herramienta necesita el SDK y el código fuente en la máquina donde corre; para otra base están el script y el *bundle* ([T-N2.3.2](#t-n2-3-2)).

En el diagrama y en las salidas, «rc» es el código de salida de la orden, el número que devuelve al terminar (en `SALIDA.md`, `[rc=1]`): 0 cuando terminó bien; en la compuerta, 1 quiere decir «falta una migración».

```mermaid
flowchart LR
  M[Cambio del modelo] --> C{has-pending-model-changes}
  C -- rc 1 --> A[migrations add]
  A --> I[Migración + instantánea]
  I --> L[migrations script: leer el SQL]
  L --> D{¿choca con los datos?}
  D -- sí --> E[Editar la migración]
  E --> L
  D -- no --> U[database update]
  U --> H[Fila en __EFMigrationsHistory]
  C -- rc 0 --> N[Nada que migrar]
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La superficie llega al tramo como una segunda migración sobre una base que ya tiene tramos (EJ-N2.8) | C4: la superficie es el dato del contexto C4; la migración tiene que darle un valor del catálogo a cada tramo que ya estaba. C1: ver el párrafo de abajo |
| E2 | El bacheo llega a la base de la misma forma, como otra migración de la cadena (en EJ-N3.3, la migración de los bacheos) | — |
| E3 | La migración deja la restricción de catálogo en la tabla, y la cumple también una fila que llega desde QGIS. La migración no se escribe desde QGIS: QGIS escribe en las tablas que ella dejó ([T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)) | C3: QGIS entra con los Bloques 1 y 2 |
| E4 | En otra computadora, la base nace vacía y recibe todas las migraciones en orden (EJ-N2.7, paso 14) | C3: en el compromiso, la base de la demostración |
| E5, E6, E7 | No aplica: la captura sin conexión, la revisión en oficina y el paso del problema a las tareas no cambian el esquema | — |

En C1, con el desarrollo tradicional (B), cada migración cita en su nombre o en su comentario la fila del diccionario que la pide; con SDD (C), la tarea verifica «migraciones aplicadas sobre base vacía», y el agente que genera la migración no la aprueba: la lee el practicante antes de aceptarla (criterio de esta guía, tomado de la metodología del temario para esta unidad).

#### 4. Ejemplos concretos

**EJ-N2.8 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`).** Lo usan también [T-N2.3.2](#t-n2-3-2) y [T-N2.3.3](#t-n2-3-3).
- **Demuestra** un cambio del modelo que llega a una base con datos: la superficie se suma al tramo con una segunda migración, `SuperficieDelTramo`, sobre una base que tiene la primera, `Inicial`, y dos tramos. La herramienta avisa que el modelo cambió sin migración; la migración se lee; tal como sale, la base la rechaza (**23514**), y se corrige editándola. Después, el script idempotente y el *bundle* ([T-N2.3.2](#t-n2-3-2)).
- **Precondiciones.** El SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; los paquetes de `Directory.Packages.props` de la raíz (EF Core y `Relational` 10.0.12, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; `Microsoft.EntityFrameworkCore.Design` 10.0.12 en la WebAPI); `dotnet-ef` 10.0.12 del manifiesto; una base `postgis/postgis:18-3.7` y su `psql`. Dos variables, nunca en el repositorio: `ConnectionStrings__Tramos` (la aplicación y `dotnet ef`) y `ConnectionStrings__TramosPruebas` (las pruebas de la categoría `Base`, que **borran y vuelven a crear** la base que nombra).
- **De dónde viene.** Es una copia de EJ-N2.7 completo que vuelve un paso atrás: su `Inicial` se generó sin la superficie, para que la superficie llegue como segunda migración. El modelo final y la instantánea son los de EJ-N2.7 (la instantánea es idéntica, comparada en la misma copia del repositorio); la tabla no del todo: aquí `Superficie` queda última y con `Default 0`.
- **Resultado esperado.** La compuerta en rojo (rc 1) y después en verde; la migración generada falla con 23514 y la base queda como estaba; corregida, los dos tramos quedan con superficie 1 y 2 y el historial con dos filas. Con base, 68 pruebas en verde (36 en Domain, 8 en Application, 22 en Infrastructure y 2 en WebAPI).
- **Dónde.** `Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/` del repositorio de guías (`README.md` y `SALIDA.md`); revisión `264647b`. Corrida del 2026-12-09 con el SDK 10.0.403 y `postgis/postgis:18-3.7`, digest `sha256:d15ce495…3f21269` (PostgreSQL 18.7 con PostGIS 3.7).

El cambio del modelo, escrito a mano. El catálogo, en Domain (`src/EJ-N2.8.Tramos.Domain/Superficie.cs`):

```csharp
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

En `Tramo.cs`, la propiedad y el método `Crear` con el parámetro y la regla nuevos (las líneas con `superficie` son las que suma el `diff` del paso 3; `RevisarPrecision` y el resto de la clase no cambian):

```csharp
    public Superficie Superficie { get; private set; }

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
```

El comando suma `Superficie Superficie` entre `Codigo` y las progresivas, y el caso de uso la pasa a `Tramo.Crear`. En `TramoConfiguration.cs`, en Infrastructure, la columna obligatoria y la restricción de catálogo:

```csharp
        // Obligatoria, y sólo con los valores del catálogo. La restricción vive en la tabla: también la
        // cumple una fila que llega por fuera de la aplicación (QGIS). El texto entre comillas es el
        // nombre de la columna en PostgreSQL.
        builder.Property(t => t.Superficie).IsRequired();
        var superficies = string.Join(", ", Enum.GetValues<Superficie>().Select(s => (int)s));
        builder.ToTable(tabla => tabla.HasCheckConstraint(
            "CK_Tramos_Superficie", $"\"Superficie\" IN ({superficies})"));
```

**De dónde se parte.** La carpeta guarda el estado final: las dos migraciones, con `SuperficieDelTramo` ya corregida. Sobre ella, la compuerta ya da 0 (paso 15) y la base no muestra el 23514. Para hacer el recorrido se parte del estado de partida que da `SALIDA.md` («Qué se corrió»): la carpeta sin lo que muestra el `diff` del paso 3 (sin `Superficie.cs` ni las líneas de la superficie) y sin `Persistence/Migrations/`. Desde ahí se genera `Inicial` (paso 2), se escribe el cambio del modelo de arriba (paso 3) y se siguen las órdenes de abajo; la `SuperficieDelTramo` que genere la herramienta es la que todavía no tiene la corrección.

Las órdenes, desde la carpeta del ejemplo, adentro del contenedor del SDK (cómo se abren la base y el SDK está en `SALIDA.md`, «Qué se corrió»):

```bash
dotnet tool restore
P="--project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI"
dotnet ef migrations has-pending-model-changes $P            # ¿cambió el modelo sin migración?
dotnet ef migrations add SuperficieDelTramo $P --output-dir Persistence/Migrations
dotnet ef migrations script Inicial SuperficieDelTramo $P    # leer antes de aplicar
dotnet ef database update Inicial $P                         # la base con la primera
# cargar zonas, rutas y los dos tramos con psql (SALIDA.md, paso 9)
dotnet ef migrations list $P                                 # SuperficieDelTramo (Pending)
dotnet ef database update $P                                 # la segunda, sobre los datos
```

Las órdenes de `psql` de los pasos 9, 12 y 14 corren en otra terminal, en el host, desde la raíz del repositorio; después de corregir la migración (paso 13), los pasos 14 y 15 vuelven al contenedor del SDK (las órdenes, de `SALIDA.md`):

```bash
# en el host: paso 9, los datos que ya estaban
docker exec -i tramos-pg psql -U postgres -d tramos -c "INSERT INTO \"Zonas\" VALUES (1, 'Zona Norte'), (2, 'Zona Sur'); INSERT INTO \"Rutas\" (\"Codigo\", \"Nombre\", \"ZonaId\") VALUES ('RN9999', 'Ruta de ejemplo', 1), ('RN9998', 'Ruta del puerto', 1), ('RH0001', 'Ruta del sur', 2); INSERT INTO \"Tramos\" (\"Id\", \"Codigo\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\") VALUES (gen_random_uuid(), 'RN99990020', 0, 12.5, 'RN9999'), (gen_random_uuid(), 'RN99990030', 12.5, 20, 'RN9999');"
# en el host: pasos 12 y 14, el historial y los tramos
docker exec -i tramos-pg psql -U postgres -d tramos -c 'SELECT "MigrationId", "ProductVersion" FROM "__EFMigrationsHistory"'
docker exec -i tramos-pg psql -U postgres -d tramos -c 'SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm" FROM "Tramos" ORDER BY 1'
# en el contenedor del SDK: paso 14, la migración corregida; paso 15, otra vez y la compuerta
dotnet ef database update $P
dotnet ef database update $P
dotnet ef migrations has-pending-model-changes $P
```

Lo que salió (`SALIDA.md`, pasos 4, 7, 11 y 12):

```text
Changes have been made to the model since the last migration. Add a new migration.
[rc=1]

ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;
ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));

23514: check constraint "CK_Tramos_Superficie" of relation "Tramos" is violated by some row
[rc=1]

      MigrationId       | ProductVersion
------------------------+----------------
 20261209095231_Inicial | 10.0.12
(1 row)
```

La herramienta le dio a la columna nueva, obligatoria, el valor por omisión 0, y la restricción rechazó el 0 de los dos tramos. La migración corre dentro de una transacción: la base quedó sin la columna y con una sola fila en el historial (paso 12). La corrección se escribe a mano en la migración (no en la instantánea): dos `UPDATE` entre la columna y la restricción, con la superficie que da el dueño del dato, aquí el conjunto de ejemplo del caso (ILUSTRATIVO). El `Up` corregido (paso 13):

```csharp
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Superficie",
                table: "Tramos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Editado a mano, después de generarla. La columna nueva es obligatoria y la tabla ya tiene tramos:
            // la herramienta les pone 0 (defaultValue), y la restricción de catálogo, que sólo admite 1 y 2,
            // rechaza la migración entera. La superficie de cada tramo que ya estaba la da el dueño del dato;
            // aquí, el conjunto de ejemplo del caso de estudio (ILUSTRATIVO). Un tramo que no esté en la lista
            // sigue en 0, y la migración falla: la base no acepta un tramo sin superficie.
            migrationBuilder.Sql("""
                UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
                UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Tramos_Superficie",
                table: "Tramos",
                sql: "\"Superficie\" IN (1, 2)");
        }
```

Aplicada otra vez (paso 14), los dos tramos siguen con sus progresivas y tienen superficie (`RN99990020` con 1 y `RN99990030` con 2), y el historial tiene dos filas, `20261209095231_Inicial` y `20261209095239_SuperficieDelTramo`, las dos con `10.0.12`. Una tercera actualización da `No migrations were applied. The database is already up to date.` (paso 15). La prueba `Sobre_la_base_con_Inicial_y_dos_tramos_SuperficieDelTramo_suma_la_columna_sin_perder_filas` repite el recorrido contra la base de pruebas (paso 20).

**EJ-N2.7, segunda parte (AC: corrida el 2026-12-09, con `SALIDA.md`).** Es el paso de la cadena de código que deja la primera migración; la primera parte se ve en [U-N2.1](#u-n2-1).
- **Demuestra** la primera migración, `Inicial`, sobre una base que no existe: el SQL leído antes (paso 12: el historial, las tres tablas, la restricción de catálogo y los cuatro índices, dentro de `START TRANSACTION; … COMMIT;`), la migración pendiente (paso 13), `dotnet ef database update` que crea la base y la aplica (paso 14) y una segunda actualización que no aplica nada (paso 15). Sin migrar, el primer `INSERT` falla y la base responde **42P01**, `relation "Zonas" does not exist` (paso 17, falla provocada).
- **Precondiciones.** Las de EJ-N2.8, con la carpeta de EJ-N2.7.
- **Resultado esperado.** Con base, 67 pruebas en verde (36, 8, 21 y 2).
- **Dónde.** `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/` del repositorio de guías (`SALIDA.md`, «Segunda parte», pasos 8 a 19), revisión `aa7a889`; corrida del 2026-12-09 con el SDK 10.0.403 y `postgis/postgis:18-3.7`, el mismo digest.

**EJ-N2.5 (E, texto).** La guía de patrones de código de Lab-Documentos (repositorio público) dice lo mismo que EJ-N2.8 muestra: «Que la herramienta las genere no significa que no haya que leerlas: una migración puede proponer eliminar y recrear una columna donde bastaba renombrarla, con pérdida de datos que solo se ve leyendo el archivo. Las migraciones se revisan en el *pull request* como cualquier otro código.» Dónde: `Guides/Arquitectura/Organizacion-Estilo-Patrones-Codigo/60-Patrones-de-Codigo/Patrones-de-Acceso-a-Datos.md:L162`, revisión `19fa5b9`. Sus párrafos sobre cuándo se aplican (L164 y L166) los usan [T-N2.3.2](#t-n2-3-2) y [T-N2.3.3](#t-n2-3-3).

#### 5. Preguntas guía

- ¿Qué busco en la migración antes de aceptarla?
  - *Pista:* la falla del paso 11 y su corrección, en [T-N2.3.1, parte 4](#t-n2-3-1), y la lista de verificación de la parte 7.
- Agregás al tramo una columna obligatoria `FechaDeRelevamiento`. ¿Qué valor les va a poner la herramienta a los tramos que ya están, y quién decide el valor correcto?
  - *Pista:* lo que la herramienta le puso a la superficie en EJ-N2.8 (pasos 7 y 11) y quién da el valor en la corrección, en [T-N2.3.1, parte 4](#t-n2-3-1).
- En un pedido de revisión viene una migración nueva y la instantánea no cambió. ¿Qué va a pasar con la próxima migración que genere otra persona?
  - *Pista:* el segundo concepto de [T-N2.3.1, parte 2](#t-n2-3-1).
- Te piden «arreglar la migración que falló en la base de un compañero» y ya está aplicada en la tuya. ¿Editás esa migración o escribís otra?
  - *Pista:* el párrafo de la corrección (paso 13), en [T-N2.3.1, parte 4](#t-n2-3-1): mirá dónde estaba aplicada la migración cuando se editó; y el primer concepto de [T-N2.3.2, parte 2](#t-n2-3-2).
- ¿Cuándo no hacen falta migraciones? Cuando la base se tira y se vuelve a crear cada vez, como un laboratorio que no versiona el esquema (EJ-N2.4, en [T-N2.3.3](#t-n2-3-3)). En el caso no se cumple: la base guarda lo relevado.
  - *Pista:* EJ-N2.4, en [T-N2.3.3, parte 4](#t-n2-3-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `migrations add` y `database update` seguidos, sin mirar el SQL | `migrations script` antes de aplicar, y la migración probada sobre una base con datos como la real |
| Una columna obligatoria nueva con el 0 que puso la herramienta, y un catálogo que no admite el 0 | El valor de cada fila que ya estaba, dado por el dueño del dato y escrito en la migración, con un comentario que lo dice |
| La corrección hecha con un `UPDATE` a mano en la base de uno | La corrección dentro de la migración: viaja a toda base que la reciba (también en el script de [T-N2.3.2](#t-n2-3-2)) |
| La migración en un commit y la instantánea en otro | Las dos en el mismo commit |
| Una migración llamada `Cambios2` | `SuperficieDelTramo`: el nombre dice el paso |

**Antipatrones.** Editar la instantánea para «arreglar» una diferencia; borrar las migraciones y generar una sola nueva cuando la base de alguien ya tiene las viejas; confiar en que «compila» quiere decir que la base acepta el cambio.

**Lo que esta sección no detecta.** La restricción de catálogo vale también para lo que escribe QGIS, pero el formato del código del tramo no está en la base: el caso lo declara como un límite de la v1 (`Caso-De-Estudio.md` §8, «Las reglas que no viven en la base»). Una fila con un código mal formado que entre por QGIS hace fallar toda lectura que traiga el código de esa fila, no sólo la de ese tramo, porque la configuración vuelve a validar el código al leerlo. Se midió escribiendo la fila con SQL (EJ-N2.7, `SALIDA.md`, paso 22).

**Puntos clave.**
- La base no se entera sola de un cambio del modelo: se lo dice una migración, que vos aplicás.
- La migración es el paso; la instantánea es el modelo entero contra el que se calcula el paso siguiente.
- Una migración se lee antes de aplicarla: la que genera la herramienta puede chocar con los datos (23514 en EJ-N2.8).
- La migración se corrige; la instantánea no se toca.
- `dotnet ef database update` es para tu computadora; para otra base, [T-N2.3.2](#t-n2-3-2).

#### 7. Anexo

La migración no tiene plantilla propia en la guía: la genera la herramienta. Lo que se comenta es la revisión antes de aceptarla, campo por campo:

| Qué se revisa | Pregunta que lo completa |
| --- | --- |
| El nombre | ¿Dice el paso (qué entra o qué cambia), y cita la fila del diccionario que lo pide? |
| `Up`: columnas nuevas | ¿Es obligatoria? ¿La tabla ya tiene filas? ¿Qué valor les queda, y está en el catálogo? |
| `Up`: lo que se borra | ¿Hay un `DropColumn` o un `DropTable`? ¿Era eso, o era renombrar? Si es un borrado, ¿va en su propia migración y en una entrega posterior a la que dejó de usar la columna ([T-N2.3.3](#t-n2-3-3))? |
| `Up`: restricciones e índices | ¿Lo que ya está en la tabla las cumple? |
| SQL a mano (`migrationBuilder.Sql`) | ¿Por qué hace falta, quién dio los valores y qué pasa con una fila que no está en la lista? |
| `Down` | ¿Qué deshace, y qué no recupera (los datos)? Ver [T-N2.3.4](#t-n2-3-4) |
| La instantánea | ¿Cambió en el mismo commit, y nadie la editó a mano? |
| La prueba | ¿Se aplicó sobre una base vacía y sobre una con la migración anterior y datos? |

**Lista de verificación.**
- [ ] `dotnet ef migrations has-pending-model-changes` da 1 antes de generar y 0 después.
- [ ] Leí el SQL con `dotnet ef migrations script <anterior> <nueva>`.
- [ ] La apliqué sobre una base con la migración anterior y datos, y no perdí filas.
- [ ] La migración y la instantánea están en el mismo commit.
- [ ] Toda edición a mano tiene un comentario que dice por qué y de dónde salen los valores.

**Fuentes.**
- Microsoft Learn, [*Migrations Overview - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/) y [*Applying Migrations - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying) (las dos con `updated_at` 2026-08-11), consultadas el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Arquitectura/Organizacion-Estilo-Patrones-Codigo/60-Patrones-de-Codigo/Patrones-de-Acceso-a-Datos.md`.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/` (`SALIDA.md`, 2026-12-09; revisión `264647b`) y `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/` (`SALIDA.md`, segunda parte; revisión `aa7a889`).

<a id="t-n2-3-2"></a>
### T-N2.3.2 Historial, script idempotente y *bundle*

Marca PPS: complementario (la etapa del producto en que se vuelve obligatorio: SIN VERIFICAR) · Escenarios: E4 · Ejemplos: EJ-N2.8 (ver [T-N2.3.1](#t-n2-3-1)); EJ-N2.5 (ver [T-N2.3.1](#t-n2-3-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A saber qué migraciones tiene una base, y a llevarle las que le faltan sin la herramienta de desarrollo: con un script SQL que se puede leer y aplicar dos veces sin daño, o con un ejecutable que las aplica solo.

**Qué se necesita.** [T-N2.3.1](#t-n2-3-1): las dos migraciones de EJ-N2.8 aplicadas en tu base.

En tu computadora, `dotnet ef database update` sabe qué aplicar porque mira el historial de la base. En la computadora de la demostración, o en la del organismo, no vas a tener el SDK ni el código, y quizá no sepas en qué migración quedó la base. Esta sección muestra el historial, el script idempotente que lo consulta antes de cada paso, y el *bundle*, y dice qué deja cada vía: el script se lee y se archiva; el *bundle* no se lee. Cuál se usa en cada ambiente es una decisión que se escribe en la plantilla del anexo.

#### 2. Definición

**¿Dónde anota la base qué cambios de esquema ya recibió?**

**Respuesta: en el historial de migraciones, la tabla `__EFMigrationsHistory`, con una fila por migración aplicada: su identificador y la versión de EF Core.**

Resuelve que la herramienta sepa qué falta: «EF Core records all applied migrations in a special history table, allowing it to know which migrations have been applied and which haven't» (*Migrations Overview*). En EJ-N2.8, después de la falla queda una fila (paso 12) y después de la corrección, dos (paso 14); `dotnet ef migrations list` marca `(Pending)` la que falta (paso 10). **Qué no es:** la versión de la base. Dice qué migraciones corrieron, con un identificador que empieza con la fecha y la hora en que se generó cada una (`20261209095239_SuperficieDelTramo`), no un número que un operador pueda leer y reportar; eso es [T-N2.3.4](#t-n2-3-4).

**¿Qué le falta a esta base, si no sé cuál fue su última migración?**

**Respuesta: lo decide el script idempotente: un script SQL con todas las migraciones, cada paso envuelto en una condición que consulta el historial, así que aplica sólo lo que falta.**

Resuelve aplicar sin saber el estado: los scripts idempotentes «internally check which migrations have already been applied (via the migrations history table), and only apply missing ones. This is useful if you don't exactly know what the last migration applied to the database was, or if you are deploying to multiple databases that may each be at a different migration» (*Applying Migrations*). Se genera con `dotnet ef migrations script --idempotent`. Sobre una base con sólo `Inicial`, aplicó lo de `SuperficieDelTramo`; una segunda vez no cambió nada (EJ-N2.8, pasos 17 y 18). **Qué no es:** `dotnet ef migrations list`, que dice qué le falta a la base (paso 10) y no lo aplica; el script lo aplica. Tampoco es la actualización directa, que aplica sin dejar nada para leer y pide el SDK y el código, ni el script común, que va de una migración a otra y sólo sirve «to databases in the correct migration state» (la misma página). Depende del motor: «SQLite doesn't currently support generating idempotent migration scripts» (la misma página); PostgreSQL sí.

**¿Qué le entrego a un despliegue automático para que aplique las migraciones sin el SDK ni el código fuente?**

**Respuesta: un *bundle* de migraciones, un ejecutable (`efbundle`) que aplica las que falten y recibe la cadena de conexión.**

Resuelve automatizar: «A bundle is a deployment artifact that can be generated in CI and executed later without the .NET SDK, the EF Core tools, or the application's source code» (*Applying Migrations*). Pide tres cosas más que la cadena. El runtime de .NET, salvo que se arme autocontenido (`--self-contained`): «Bundles can be executed without installing the .NET SDK or EF Tool (or even the .NET Runtime, when self-contained)». Un sistema operativo: «The output is an executable suitable for your target operating system». Y, si la configuración del contexto la lee, el `appsettings.json` al lado: «If context configuration reads `appsettings.json`, copy the required settings files alongside the bundle» (la misma página), lo mismo que avisó la herramienta al generarlo (paso 19). El de EJ-N2.8 se armó sin `--self-contained`, para el Linux del contenedor. En EJ-N2.8, la primera corrida creó la base y aplicó las dos migraciones, y la segunda dio `No migrations were applied` (paso 19). **Qué no es:** el script. «Unlike a SQL script, a bundle does not currently provide a way to inspect the SQL it will execute or list the migrations it contains» (la misma página); su `--help` lo confirma: recibe la migración destino y la cadena, y ninguna opción muestra el SQL (paso 19). Que corra sin el SDK no se probó: corrió dentro del contenedor del SDK (SIN VERIFICAR).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | La base de la otra computadora recibe todas las migraciones por una vía que no pide el código y, como pide el escenario, «sin pasos a mano» (marco de referencia, E4): un paso automático que aplica el *bundle* o el script ya leído. Microsoft da la forma para contenedores: «Generate the bundle during the build and run it as a one-shot deployment job after the database is healthy» (*Applying Migrations*, «Containers and deployment jobs») | C3: en el compromiso alcanza con una vía; con los Bloques, el respaldo de [U-N2.6](#u-n2-6) va antes de aplicar |
| E1, E2 | No aplica: en desarrollo alcanza con la actualización local de [T-N2.3.1](#t-n2-3-1); el historial sí se mira, con `migrations list` | — |
| E3 | No aplica: QGIS no aplica migraciones; escribe en las tablas | — |
| E5, E6, E7 | No aplica: no cambian ni despliegan el esquema | — |

En C1 no hay diferencia de vía: con B o con C se elige igual. Con C, la tarea de despliegue pide como evidencia el script archivado o el registro del *bundle* (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.8 (ver [T-N2.3.1](#t-n2-3-1)).** Aquí se usan los pasos 16 a 19. Precondición propia: una segunda base, `tramos_script`, con sólo `Inicial` y los mismos dos tramos (paso 17), y una tercera, `tramos_bundle`, que no existe.

Cómo se prepara `tramos_script` (paso 17), con `$P` como en [T-N2.3.1](#t-n2-3-1):

```bash
# en el contenedor del SDK: la base, sólo con Inicial
dotnet ef database update Inicial $P --connection "Host=localhost;Port=5432;Database=tramos_script;Username=postgres;Password=guias"
# en el host, desde la raíz del repositorio: los mismos dos tramos
docker exec -i tramos-pg psql -U postgres -d tramos_script -c "INSERT INTO \"Zonas\" VALUES (1, 'Zona Norte'); INSERT INTO \"Rutas\" (\"Codigo\", \"Nombre\", \"ZonaId\") VALUES ('RN9999', 'Ruta de ejemplo', 1); INSERT INTO \"Tramos\" (\"Id\", \"Codigo\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\") VALUES (gen_random_uuid(), 'RN99990020', 0, 12.5, 'RN9999'), (gen_random_uuid(), 'RN99990030', 12.5, 20, 'RN9999');"
```

```bash
# en el contenedor del SDK, desde la carpeta del ejemplo:
dotnet ef migrations script --idempotent $P -o idempotente.sql
# en otra terminal, en el host, desde la raíz del repositorio:
docker exec -i tramos-pg psql -U postgres -d tramos_script -v ON_ERROR_STOP=1 \
  < Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/idempotente.sql   # dos veces
# otra vez en el contenedor del SDK:
dotnet ef migrations bundle $P -o efbundle --force
./efbundle --connection "Host=localhost;Port=5432;Database=tramos_bundle;Username=postgres;Password=guias"   # dos veces
```

El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS; fuera de una prueba, la cadena sale de la configuración o de una variable, nunca del repositorio. Cada paso del script va dentro de su condición (paso 16; el de la corrección de [T-N2.3.1](#t-n2-3-1) viaja igual):

```sql
DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095239_SuperficieDelTramo') THEN
    UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
    UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
    END IF;
END $EF$;
```

El script empieza con `CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory"`, y cada migración va en su propia transacción. La segunda vez, `psql` respondió `NOTICE:  relation "__EFMigrationsHistory" already exists, skipping` y ejecutó los bloques sin cambiar nada: la base siguió con 2 migraciones y los tramos con superficie 1 y 2 (paso 18). El *bundle* avisó, al generarse, `Don't forget to copy appsettings.json alongside your bundle if you need it to apply migrations.` (paso 19). `idempotente.sql` y `efbundle` se borraron al terminar: no están en la carpeta.

**EJ-N2.5 (ver [T-N2.3.1](#t-n2-3-1)).** La misma guía de Lab-Documentos pone las dos vías frente a frente: aplicar «como paso separado del despliegue, con un script SQL idempotente generado por `dotnet ef migrations script`, es más trabajo y da control sobre el momento, sobre los permisos y sobre el orden respecto de la puesta en línea de las instancias nuevas» (`Patrones-de-Acceso-a-Datos.md:L164`, revisión `19fa5b9`). Su guía de despliegue recomienda la migración «como **paso explícito del pipeline**, antes de desplegar el código» (`Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/50-Operativa/Deployment-Guide.md:L198`, misma revisión).

#### 5. Preguntas guía

- ¿Qué dejo archivado para que otro aplique lo mismo?
  - *Pista:* el script idempotente de EJ-N2.8, pasos 16 a 18, en [T-N2.3.2, parte 4](#t-n2-3-2).
- ¿Qué pierdo si uso el *bundle* en vez del script?
  - *Pista:* el tercer concepto de [T-N2.3.2, parte 2](#t-n2-3-2) y EJ-N2.5, en la parte 4.
- Te dan una base y no sabés en qué migración quedó. ¿Qué orden te lo dice sin cambiarla, y qué script le aplicás?
  - *Pista:* los dos primeros conceptos de [T-N2.3.2, parte 2](#t-n2-3-2); la orden que lista las migraciones, en las órdenes de [T-N2.3.1, parte 4](#t-n2-3-1).
- ¿Qué cuenta de la base aplica el script, y es la misma con la que se conecta la aplicación?
  - *Pista:* la fila de la migración en la tabla vía × permiso de [T-N2.2.2, parte 4](#t-n2-2-2).
- ¿Cuándo no aplica? En tu computadora, mientras desarrollás: ahí basta `dotnet ef database update`. Y con SQLite no hay script idempotente.
  - *Pista:* la tabla de vías de [T-N2.3.2, parte 7](#t-n2-3-2), fila «Desarrollo».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «En el servidor corrí `dotnet ef database update` desde mi clon» | El script idempotente de la entrega, archivado, leído y aplicado por quien administra la base |
| Un script de `Inicial` a `SuperficieDelTramo` para una base de la que no se sabe el estado | El script `--idempotent`, que se puede aplicar a cualquier base de la cadena |
| El *bundle* en un pipeline que exige revisar el SQL | El script donde hay revisión; el *bundle* donde no la hay, y se declara |
| Leer la versión de la base en el último identificador del historial | El historial para saber qué corrió; la versión, en [T-N2.3.4](#t-n2-3-4) |

**Antipatrones.** Editar el script generado a mano en vez de la migración (la próxima generación lo pisa); aplicar el script sin `ON_ERROR_STOP` y no mirar si falló; archivar el *bundle* como si fuera documentación del cambio.

**Puntos clave.**
- El historial dice qué migraciones recibió la base, una fila por migración; no es su versión.
- El script idempotente aplica sólo lo que falta y se puede correr dos veces: es el artefacto que se lee y se archiva.
- El *bundle* aplica sin SDK ni código (y sin runtime sólo si es autocontenido), pero no deja ver el SQL antes.
- Lo que se corrige en la migración viaja en el script y en el *bundle*.

#### 7. Anexo

La vía de aplicación por ambiente no tiene archivo propio: es una tabla que va en el README del proyecto o en su ADR ([U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)). Plantilla comentada, con una fila de ejemplo ILUSTRATIVA:

| Ambiente | Vía | Quién la aplica | Qué se archiva | Cómo se revisa |
| --- | --- | --- | --- | --- |
| Desarrollo | `dotnet ef database update` | cada practicante | nada | `migrations script` antes de aplicar |
| Demostración (E4) | *a decidir: script o bundle, aplicado por un paso automático, sin pasos a mano* | *a decidir: el paso de despliegue, no una persona* | *el script o el registro del bundle* | *a decidir* |

| Columna | Pregunta que la completa |
| --- | --- |
| Ambiente | ¿Dónde vive esta base, y quién la puede romper? |
| Vía | ¿Hace falta leer el SQL antes (script) o lo aplica un paso automático (*bundle*)? |
| Quién la aplica | ¿Con qué cuenta de la base, y tiene permiso para cambiar el esquema? |
| Qué se archiva | ¿Qué queda para saber, dentro de un año, qué SQL corrió? |
| Cómo se revisa | ¿Quién lee el cambio antes, y dónde queda su aprobación? |

Qué vía corresponde a la PPS depende de la etapa del producto, que el temario deja abierta: SIN VERIFICAR.

**Lista de verificación.**
- [ ] El script se generó con `--idempotent` y se probó dos veces sobre la misma base.
- [ ] La cuenta que aplica no es la de la aplicación.
- [ ] El script o el registro del *bundle* quedó archivado con la entrega.
- [ ] Antes de aplicar en una base con datos, hay respaldo ([U-N2.6](#u-n2-6)).

**Fuentes.**
- Microsoft Learn, [*Applying Migrations - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying) y [*Migrations Overview - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/).
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `…/60-Patrones-de-Codigo/Patrones-de-Acceso-a-Datos.md` y `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/50-Operativa/Deployment-Guide.md`.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/SALIDA.md`, pasos 16 a 19 (2026-12-09; revisión `264647b`).

<a id="t-n2-3-3"></a>
### T-N2.3.3 Lo que no se hace

Marca PPS: esencial · complementario (la compuerta de cambios pendientes) · Escenarios: E1, E4 · Ejemplos: EJ-N2.13 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`); EJ-N2.4 (E, contraste); EJ-N2.8 (ver [T-N2.3.1](#t-n2-3-1)); EJ-N2.5 (ver [T-N2.3.1](#t-n2-3-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer tres errores con las migraciones: crear la base desde el modelo y después querer migrarla, dejar que la aplicación se migre sola al arrancar, y cambiar el modelo sin generar la migración; y la compuerta que avisa este último.

**Qué se necesita.** [T-N2.3.1](#t-n2-3-1) y [T-N2.3.2](#t-n2-3-2).

EF Core ofrece un atajo: `EnsureCreated` arma todas las tablas desde el modelo, de una vez. Muchos ejemplos lo usan, y está bien donde la base se tira y se vuelve a crear. En un proyecto que versiona el esquema es una trampa: la base queda sin historial y la primera migración choca con las tablas que ya están. Esta sección lo muestra con la falla capturada, dice por qué no se migra al arrancar la aplicación y muestra el comando que avisa, en rojo, que el modelo cambió sin migración.

#### 2. Definición

**¿Por qué una base creada desde el modelo ya no se puede migrar?**

**Respuesta: porque crear desde el modelo (`EnsureCreated`) arma las tablas sin el historial; para EF Core ninguna migración corrió, y la primera intenta crear lo que ya está.**

Lo advierte Microsoft: «Don't call `EnsureCreatedAsync()` before `MigrateAsync()`. `EnsureCreatedAsync()` bypasses Migrations to create the schema, which causes `MigrateAsync()` to fail» (*Applying Migrations*). En EJ-N2.13, `EnsureCreatedAsync` creó `Zonas`, `Rutas` y `Tramos` y ningún historial; EF Core vio `Inicial` pendiente, y `MigrateAsync` intentó `CREATE TABLE "Zonas"`: **42P07**, `relation "Zonas" already exists` (paso 2). Lo mismo con `dotnet ef database update` (paso 4). La migración no se anotó, así que cada intento falla igual. El mismo 42P07 aparece cuando las tablas las creó otra persona, antes de EF Core; cómo se pasa esa base a migraciones sin recrearla está en [T-N2.8.5](#t-n2-8-5). **Qué no es:** la migración inicial. `Inicial` crea las mismas tablas, pero anota su fila en el historial; desde ahí, la base se puede seguir migrando. Spring Boot da la misma recomendación para `spring.jpa.hibernate.ddl-auto` frente a Flyway o Liquibase: «It is recommended to use a single mechanism for schema generation» ([Spring Boot 4.2.0, *Database Initialization*](https://docs.spring.io/spring-boot/how-to/data-initialization.html)).

**¿Por qué no dejo que la aplicación se aplique sus migraciones cada vez que arranca?**

**Respuesta: porque así el cambio de esquema corre sin que nadie lea el SQL, con la cuenta de la aplicación y en el momento en que arranca cada instancia; en esta guía las migraciones se aplican como un paso aparte (criterio de esta guía).**

Microsoft lo admite con condiciones: es posible, y desde EF Core 9 un bloqueo protege la ejecución, pero «A separate migration deployment step is still preferred when review, least-privilege credentials, coordinated rollout, or high availability is important», y en ese camino «The SQL commands are applied directly by the program, without giving the developer a chance to inspect or modify them» (*Applying Migrations*, «Apply migrations at runtime»). La guía de Lab-Documentos (EJ-N2.5) lo matiza: la aplicación necesita permisos para modificar el esquema, y «Para un despliegue de instancia única es una elección correcta y esta guía no la desaconseja» (`Patrones-de-Acceso-a-Datos.md:L166`, revisión `19fa5b9`). Su otro aviso, que con más de una instancia «compiten por aplicar la misma migración» (la misma línea), Microsoft lo limita a las versiones viejas: «For versions of EF prior to 9, if multiple instances of your application are running, both applications could attempt to apply the migration concurrently and fail». Con EF Core 10 el bloqueo evita esa carrera (el *bundle* de EJ-N2.8 lo anunció: `Acquiring an exclusive lock for migration application.`, paso 19); quedan los permisos y la lectura del SQL. Para contenedores, la misma página es directa: «don't make every application replica run migrations from its entrypoint» («Containers and deployment jobs»). La guía elige el paso aparte porque la demostración pide leer lo que se aplica ([T-N2.3.2](#t-n2-3-2)). **Qué no es:** migrar en una prueba. Las pruebas con base de la cadena llaman a `MigrateAsync` sobre su propia base de pruebas, que borran al empezar; eso no es arrancar la aplicación.

**¿Qué me avisa que cambié el modelo y no generé la migración?**

**Respuesta: la compuerta de cambios pendientes, `dotnet ef migrations has-pending-model-changes`, que sale con 1 si el modelo difiere de la instantánea y con 0 si no.**

Resuelve el olvido que no se ve al compilar: en EJ-N2.8 salió con 1 y `Changes have been made to the model since the last migration. Add a new migration.` antes de generar la migración (paso 4), y con 0 y `No changes have been made to the model since the last migration.` después (pasos 6 y 15). La misma comprobación, como prueba, es `El_modelo_no_tiene_cambios_sin_migrar`, que llama a `HasPendingModelChanges()` (paso 20). Microsoft la pide antes de desplegar: desde EF Core 9, `Migrate()` lanza una excepción cuando el modelo tiene cambios sin migrar, y «To detect this condition before deployment, use the `dotnet ef migrations has-pending-model-changes` command in your CI/CD pipeline» (*Applying Migrations*). **Qué no es:** mirar la base. Compara el modelo con la instantánea, no con la base; qué le falta a la base lo dice `migrations list` ([T-N2.3.2](#t-n2-3-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La base del tramo nace por migraciones, nunca por `EnsureCreated`; la compuerta avisa si la superficie entró al modelo sin migración | C4: el cambio de EJ-N2.8 es el que la compuerta detecta |
| E4 | En la otra computadora, la base se crea migrando, por un paso aparte; nunca la crea la aplicación al arrancar | C3: igual en el compromiso y en los Bloques |
| E3 | No aplica directamente: QGIS no crea tablas; trabaja sobre las que dejaron las migraciones | — |
| E2, E5, E6, E7 | No aplica: no deciden cómo nace la base | — |

En C1, con B, la compuerta se corre a mano antes de cada pedido de revisión; con C, la tarea la pide «sin cambios pendientes» como verificación (criterio de esta guía, tomado de la metodología del temario).

#### 4. Ejemplos concretos

**EJ-N2.13 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`).**
- **Demuestra** el contraejemplo: una base creada desde el modelo con `EnsureCreatedAsync` tiene las tablas y no el historial; `MigrateAsync` y `dotnet ef database update` responden **42P07**. Al revés, con la base migrada, `EnsureCreatedAsync` devuelve `False` y no crea nada.
- **Precondiciones.** Las de EJ-N2.7, segunda parte ([T-N2.3.1](#t-n2-3-1)); la variable `ConnectionStrings__TramosPruebas`, porque las dos pruebas son de la categoría `Base` y **borran la base que nombra**.
- **De dónde viene.** Es una copia de EJ-N2.7 completo, con la misma migración `Inicial`, más una clase de pruebas: `tests/EJ-N2.13.Tramos.Infrastructure.Tests/ConBase/EnsureCreatedYMigrarTests.cs`.
- **Resultado esperado.** Las dos pruebas en verde (la falla es lo que comprueban); `dotnet ef database update` sobre la base que deja la primera sale con 1; con base, 69 pruebas en verde (36, 8, 23 y 2).
- **Dónde.** `Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/` del repositorio de guías (`README.md` y `SALIDA.md`); revisión `264647b`. Corrida del 2026-12-09 con el SDK 10.0.403 y `postgis/postgis:18-3.7`, el mismo digest.

El error, en las dos líneas que lo producen (de la prueba; cada `db` es un contexto nuevo):

```csharp
await db.Database.EnsureCreatedAsync();   // crea Zonas, Rutas y Tramos; ningún historial
await db.Database.MigrateAsync();         // ve Inicial pendiente e intenta crear Zonas otra vez
```

Lo que salió (paso 2):

```text
2. Lo que quedó en la base, y lo que EF Core cree que le falta:
Tablas: Rutas, Tramos, Zonas
Migraciones aplicadas: 0; pendientes: 20261209052518_Inicial

3. MigrateAsync sobre esa base:
…
Npgsql.PostgresException: 42P07: relation "Zonas" already exists
La base respondió SqlState 42P07: relation "Zonas" already exists

4. Después de la falla:
Tablas: Rutas, Tramos, Zonas, __EFMigrationsHistory
Migraciones aplicadas: 0
```

Donde va «…» se cortaron las líneas `SQL (falló)>` con lo que EF Core mandó: la lectura del historial y el `CREATE TABLE "Zonas"` que la base rechazó (están completas en `SALIDA.md`, paso 2). El intento dejó creada la tabla del historial, vacía. Sobre esa base, `dotnet ef migrations list` dice `20261209052518_Inicial (Pending)` y `dotnet ef database update` termina con `42P07: relation "Zonas" already exists` y rc 1 (pasos 3 y 4). Al revés, con la base migrada, `EnsureCreatedAsync` sólo pregunta si hay tablas y devuelve `False`, sin ningún `CREATE` (paso 2): no rompe nada, y tampoco avisa si el modelo cambió. Cómo se sale de una base así (borrarla y migrar, o anotar la migración a mano en el historial) no se corrió.

**EJ-N2.4 (E, contraste).** Cuándo vale no migrar. En el laboratorio público Lab-E2E.WebBlazor, el inicializador de la base dice: «Se usa `EnsureCreated` y no migraciones a propósito: el laboratorio no versiona el esquema, y así el binario publicado arranca en cualquier máquina sin pasos previos.» Dónde: `src/MovilidadUrbana.Web/Infrastructure/Persistence/DatabaseInitializer.cs:L10-L11`, revisión `59399ba` (el archivo cambió por última vez en el commit `946d023`). Usa SQLite, que se crea de nuevo en cada máquina; el caso guarda lo relevado en PostgreSQL y lo tiene que conservar, así que la razón del laboratorio no se cumple. El `Program.cs` del laboratorio de la guía de arquitectura que se leyó en [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (EJ-N1.3, `app.Services.EnsureDatabaseCreated();`) es este mismo caso, y ese laboratorio lo avisa en el código: «Crea la base si no existe. En un proyecto real se usan migraciones.» (Lab-Documentos, `…/MyProject.Infrastructure/DependencyInjection.cs:L18`, revisión `19fa5b9`).

**EJ-N2.8 (ver [T-N2.3.1](#t-n2-3-1)).** La compuerta en rojo y en verde, pasos 4, 6 y 15, con las salidas citadas arriba.

#### 5. Preguntas guía

- ¿Por qué el laboratorio usa `EnsureCreated` y el proyecto no?
  - *Pista:* EJ-N2.4, en [T-N2.3.3, parte 4](#t-n2-3-3), y el primer concepto de la parte 2.
- Encontrás `Database.EnsureCreated()` en el `Program.cs` de un proyecto que tiene carpeta `Migrations/`. ¿Qué le pasa a la próxima persona que corre `dotnet ef database update` sobre esa base?
  - *Pista:* el primer concepto de [T-N2.3.3, parte 2](#t-n2-3-3) y EJ-N2.13, en la parte 4.
- ¿Qué avisa que cambié el modelo y no generé la migración, antes de que lo descubra la primera consulta?
  - *Pista:* el tercer concepto de [T-N2.3.3, parte 2](#t-n2-3-3).
- El equipo despliega dos instancias de la API. ¿Qué cuenta de la base necesitaría cada una para migrarse al arrancar, y quién leyó ese SQL?
  - *Pista:* el segundo concepto de [T-N2.3.3, parte 2](#t-n2-3-3) y la fila de la migración en la tabla vía × permiso de [T-N2.2.2, parte 4](#t-n2-2-2).
- ¿Cuándo no aplica? Cuando la base se recrea siempre y no guarda nada que haya que conservar: un laboratorio, una prueba con su propia base desechable.
  - *Pista:* EJ-N2.4 y EJ-N2.13, en [T-N2.3.3, parte 4](#t-n2-3-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `EnsureCreated` en el arranque «para que levante en cualquier máquina» | La base nace con `database update`, el script o el *bundle* ([T-N2.3.2](#t-n2-3-2)) |
| `EnsureCreated` en desarrollo y migraciones en la demostración | Un solo mecanismo para el esquema en todos los ambientes |
| `MigrateAsync()` en `Program.cs`, con la cuenta de la aplicación | Un paso aparte, con la cuenta de despliegue, sobre el SQL leído |
| La compuerta sólo «cuando me acuerdo» | La compuerta antes de cada pedido de revisión, o la prueba `HasPendingModelChanges()` en la suite |

**Antipatrones.** Resolver el 42P07 borrando tablas en la base de otro; apagar el aviso de cambios pendientes para que `Migrate()` no falle; editar una migración que ya recibió alguna base (las bases que la aplicaron quedan distintas de las que la apliquen después: se corrige con otra migración); borrar una columna en la misma entrega que deja de usarla (criterio de esta guía: el paso que borra va en su propia migración y en una entrega posterior, porque mientras dura el despliegue, o si se vuelve a la versión anterior del código, sigue corriendo un programa que la lee y se encuentra sin ella; además, el borrado se lleva los datos y el `Down` no los devuelve, [T-N2.3.4](#t-n2-3-4)).

**Puntos clave.**
- Un solo mecanismo crea el esquema: las migraciones.
- `EnsureCreated` antes de migrar da 42P07 y deja una base sin historial.
- Las migraciones se aplican en un paso aparte, no al arrancar la aplicación (criterio de esta guía).
- `has-pending-model-changes` compara el modelo con la instantánea: 1 es «falta una migración».

#### 7. Anexo

Lo que no se hace no tiene plantilla; se comenta como la lista que se revisa en cada pedido de revisión que toca la persistencia:

| Qué se busca | Pregunta que lo encuentra | Si aparece |
| --- | --- | --- |
| `EnsureCreated` | ¿Alguna línea fuera de las pruebas crea el esquema desde el modelo? | Sale; la base nace migrando |
| `Migrate`/`MigrateAsync` en el arranque | ¿La aplicación cambia el esquema al arrancar? | Sale; el paso va aparte ([T-N2.3.2](#t-n2-3-2)) |
| Cambios del modelo sin migración | ¿`has-pending-model-changes` da 0? | Se genera la migración que falta |
| Una migración ya aplicada, editada | ¿El `diff` toca una migración que ya recibió alguna base? | Se revierte la edición y va una migración nueva |

**Lista de verificación.**
- [ ] Ninguna línea fuera de las pruebas llama a `EnsureCreated`.
- [ ] La aplicación no migra al arrancar.
- [ ] `dotnet ef migrations has-pending-model-changes` da 0 en el pedido de revisión.
- [ ] Ninguna migración ya aplicada cambió.

**Fuentes.**
- Microsoft Learn, [*Applying Migrations - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying).
- Spring Boot 4.2.0, [*Database Initialization*](https://docs.spring.io/spring-boot/how-to/data-initialization.html), consultada el 2026-12-09.
- Lab-E2E.WebBlazor (repositorio público), revisión `59399ba`: `src/MovilidadUrbana.Web/Infrastructure/Persistence/DatabaseInitializer.cs`.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `…/60-Patrones-de-Codigo/Patrones-de-Acceso-a-Datos.md` y `Guides/Dot-NET-Arquitectura-Guide/Examples/Dot-NET-Arquitectura-Lab/MyProject/src/Backend/MyProject.Infrastructure/DependencyInjection.cs`.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/` y `Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/` (`SALIDA.md`, 2026-12-09; revisión `264647b`).

<a id="t-n2-3-4"></a>
### T-N2.3.4 La base que dice su versión

Marca PPS: opcional · Escenarios: E4 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A darle a la base un número de versión que el programa compara al arrancar, y a marcar en cada migración si se puede volver atrás sin perder datos.

**Qué se necesita.** [T-N2.3.1](#t-n2-3-1) a [T-N2.3.3](#t-n2-3-3).

El historial de [T-N2.3.2](#t-n2-3-2) dice qué migraciones corrieron, pero nadie lo lee a ojo, y el programa, si no se migra al arrancar ([T-N2.3.3](#t-n2-3-3)), no comprueba nada: puede arrancar contra una base atrasada y fallar recién cuando la usa. El caso extremo está corrido: contra una base sin migrar, el primer `INSERT` de EJ-N2.7 respondió **42P01**, `relation "Zonas" does not exist` (paso 17). Esta sección, opcional, agrega dos piezas que las páginas de EF Core citadas en esta unidad no mencionan: un número de esquema que la base expone y el programa exige, y la clase de reversión de cada migración. No tiene ejemplo corrido: lo que muestra va ILUSTRATIVO.

#### 2. Definición

**¿Cómo sabe el programa, al arrancar, que la base está en la versión que espera?**

**Respuesta: porque la base expone un número de esquema, en una tabla de una sola fila que escribe la última migración de cada entrega, y el programa lo compara con una constante propia y no arranca si no coinciden (criterio de esta guía).**

Resuelve el síntoma tardío: con la base atrasada, el error aparece cuando el programa toca lo que falta, lejos de su causa (en EJ-N2.7, paso 17, la tabla entera: 42P01 al primer `INSERT`; con una columna que falta no se corrió); con la comprobación, aparece al arrancar y dice las dos versiones. **Qué no es:** el historial de migraciones, que guarda identificadores con fecha y hora y no un número que un operador pueda reportar ([T-N2.3.2](#t-n2-3-2)); tampoco migrar al arrancar, que no comprueba: cambia la base en silencio ([T-N2.3.3](#t-n2-3-3)). Que EF Core 10 no traiga esta pieza se apoya en lo que describen las páginas de Microsoft citadas en esta unidad, que no la mencionan; una búsqueda más amplia no se hizo: SIN VERIFICAR.

**¿Qué dice una migración que no se puede volver atrás sin perder datos?**

**Respuesta: lo dice su clase de reversión, declarada por quien la escribe en la cabecera: sin pérdida, con pérdida o irreversible (criterio de esta guía).**

Resuelve saber, antes de una vuelta atrás, qué se recupera. El `Down` que genera EF Core es código, y deshacer no devuelve los datos: «A rollback executes the `Down` operations of every migration newer than the target and may result in data loss» (*Applying Migrations*). El `Down` de `SuperficieDelTramo` borra la restricción y la columna (EJ-N2.8, paso 7): volver a `Inicial` perdería la superficie de cada tramo. Esa reversión no se corrió: SIN VERIFICAR. **Qué no es:** el método `Down`. `Down` dice cómo deshacer la estructura; la clase dice qué se pierde al hacerlo, algo que EF Core no expresa. En otros ecosistemas, donde las migraciones se escriben en SQL a mano, la clase se declara como un comentario de la cabecera (ver el anexo).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | En la otra computadora, el sistema se niega a arrancar si la base no recibió todas las migraciones de la entrega, y lo dice con las dos versiones | C3: en el compromiso es opcional; si la etapa del producto lo vuelve obligatorio no está decidido (SIN VERIFICAR) |
| E1, E2, E3 | No aplica: dar de alta un tramo o un bacheo, o editar en QGIS, no cambia la versión del esquema | — |
| E5, E6, E7 | No aplica | — |

En C1 no hay diferencia: con B o con C, el número lo escribe la última migración de la entrega y la tarea lo pide como evidencia.

#### 4. Ejemplos concretos

Ejemplos: ninguno. El temario no asigna ejemplo a este tema opcional, y ningún ejemplo de la cadena tiene número de esquema. El boceto que sigue es ILUSTRATIVO: no se compiló ni se corrió, y no hay salida que mostrar. Muestra las dos piezas en el caso:

```csharp
// En una migración nueva, VersionDeEsquema, la última de la entrega (ILUSTRATIVO, no corrido).
// "Migracion" guarda el identificador de esta misma migración, el que le dio la herramienta al
// generarla; el que va abajo es ILUSTRATIVO.
migrationBuilder.Sql("""
    CREATE TABLE IF NOT EXISTS "VersionDeEsquema" (
        "Id" integer PRIMARY KEY CHECK ("Id" = 1),   -- una sola fila, la garantiza la base
        "Version" integer NOT NULL,
        "Migracion" varchar(150) NOT NULL);
    INSERT INTO "VersionDeEsquema" VALUES (1, 2, '20261210090000_VersionDeEsquema')
    ON CONFLICT ("Id") DO UPDATE SET "Version" = EXCLUDED."Version", "Migracion" = EXCLUDED."Migracion";
    """);

// Al arrancar, antes de servir (ILUSTRATIVO, no corrido):
const int VersionRequerida = 2;
// leer "Version" de "VersionDeEsquema"; si no es VersionRequerida, terminar con un mensaje
// que diga las dos versiones y qué hay que aplicar.
```

#### 5. Preguntas guía

- ¿Qué dice una migración que no se puede volver? ¿Dónde lo escribís para que lo lea quien la aplica?
  - *Pista:* el segundo concepto de [T-N2.3.4, parte 2](#t-n2-3-4) y el boceto de la parte 4.
- ¿Qué recupera la reversión y qué no? Con `SuperficieDelTramo`, ¿qué tendrías que tener guardado antes de volver a `Inicial`?
  - *Pista:* la cita de *Applying Migrations* del segundo concepto de [T-N2.3.4, parte 2](#t-n2-3-4).
- ¿Quién escribe el número de esquema: la migración o la aplicación? ¿Qué pasa si una entrega trae dos migraciones?
  - *Pista:* el primer concepto de [T-N2.3.4, parte 2](#t-n2-3-4) y el boceto de la parte 4.
- ¿Cuándo no aplica? Mientras la base se recrea en cada prueba o demostración y no se aplica sobre una base vieja; y en el compromiso, donde el tema es opcional.
  - *Pista:* el boceto de [T-N2.3.4, parte 4](#t-n2-3-4) y la marca del tema, en su cabecera.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La versión de la base leída en el último identificador del historial | Un número entero en una tabla de una fila, que escribe la última migración |
| El programa arranca y falla en la primera consulta | El programa no arranca, y el mensaje dice la versión de la base, la que espera y qué aplicar |
| «Si sale mal, `database update Inicial`» | La clase de reversión en la cabecera, y el respaldo antes de una migración con pérdida |

**Antipatrones.** Escribir el número desde la aplicación en vez de desde la migración (quedan separados el cambio y su número); tratar el `Down` generado como red de seguridad para los datos.

**Puntos clave.**
- El historial dice qué corrió; el número de esquema dice en qué versión está la base, y lo puede reportar una persona.
- El programa compara ese número al arrancar y se niega a seguir si no coincide.
- La clase de reversión dice qué se pierde al volver; el `Down` no lo dice.
- Las dos piezas se agregan a mano (criterio de esta guía); que EF Core no traiga ninguna sale de las páginas de Microsoft citadas, que no las mencionan (SIN VERIFICAR, como en la definición).

#### 7. Anexo

La cabecera de una migración con su clase de reversión. Los campos son los mismos en las dos formas; cambia el comentario. En una migración escrita en SQL a mano, como las de otros ecosistemas, va con `--` (plantilla ILUSTRATIVA):

```sql
-- <Qué cambia> (<fila del diccionario o historia que lo pide>)
-- Por qué existe: <el motivo, en una frase>
-- Reversion: <sin-perdida | con-perdida | irreversible>
-- Respaldo previo: <sí, cuál | no hace falta>
```

En EF Core, la migración es una clase de C#, y la cabecera va con `//` arriba de `Up` (ILUSTRATIVA):

```csharp
        // <Qué cambia> (<fila del diccionario o historia que lo pide>)
        // Por qué existe: <el motivo, en una frase>
        // Reversion: <sin-perdida | con-perdida | irreversible>
        // Respaldo previo: <sí, cuál | no hace falta>
        protected override void Up(MigrationBuilder migrationBuilder)
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Qué cambia | ¿Qué tabla o columna entra, cambia o sale, y qué fila del diccionario lo pide? |
| Por qué existe | ¿Qué historia o qué regla deja de cumplirse sin este cambio? |
| Reversion | Si se vuelve atrás, ¿se pierde algún dato? ¿Se puede volver? |
| Respaldo previo | ¿Qué hay que guardar antes, si la clase no es «sin-perdida»? |

**Lista de verificación.**
- [ ] Toda migración de la entrega declara su clase de reversión.
- [ ] Las «con-perdida» e «irreversible» piden respaldo antes de aplicarse.
- [ ] La última migración de la entrega escribe el número de esquema.
- [ ] El programa compara el número al arrancar, y la constante cambió en el mismo commit.

**Fuentes.**
- Microsoft Learn, [*Applying Migrations - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/SALIDA.md`, paso 7 (2026-12-09; revisión `264647b`), y `Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/SALIDA.md`, paso 17 (revisión `aa7a889`).

<a id="u-n2-8"></a>
## U-N2.8 Herramientas de EF Core: la CLI `dotnet ef`, el *scaffold* y el registro del SQL

Marca PPS: esencial (T-N2.8.1: sin la herramienta no hay migración, y [U-N2.3](#u-n2-3) es esencial; T-N2.8.4: sin saber quién manda no se decide entre migrar y regenerar) · complementario (T-N2.8.5: el Plan no parte de una base existente) · opcional (T-N2.8.2 y T-N2.8.3)

**Qué es.** En [U-N2.3](#u-n2-3) corriste `dotnet ef migrations add` y `dotnet ef database update` casi como una receta. Esta unidad abre esa herramienta: qué programa es, de dónde sale su versión, por qué pide dos proyectos y qué hace cuando le das el equivocado. Después muestra dos usos que no generan esquema: leer una base que no creaste vos (el *scaffold*) y ver el SQL que EF Core manda cuando guardás. Las migraciones siguen siendo de [U-N2.3](#u-n2-3). Al final, la pregunta que las herramientas dejan abierta: ¿quién manda en el esquema, la clase o la base? Son tres estrategias (la clase primero, la de este proyecto; la base primero; y la base leída una vez, desde donde manda la clase), y la última pide una línea base para pasar una base existente a migraciones sin recrearla.

**Para quién.** El practicante que tiene que generar y aplicar la migración del tramo en su computadora y después en otra (escenarios E1 y E4), dentro del compromiso de la PPS (contexto C3). Con el desarrollo tradicional (B) o con SDD (C), contexto C1, el código es el mismo; cambia cómo se pide la evidencia (parte 3 de cada tema). Los escenarios (E1 a E7) y los contextos (C1 a C5) son los del marco de referencia: [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos).

**Qué deja.** Instalar `dotnet ef` desde el manifiesto del repositorio con la versión fija, generar una migración nombrando el proyecto que la guarda y el que arranca, leer una base existente con el *scaffold* y decir qué se pierde, y mostrar el SQL de un alta con y sin sus valores; decir quién manda en el esquema y seguir el otro lado cuando cambia, con una migración o con el *scaffold* regenerado; en complementario, llevar una base existente a migraciones con una línea base. Se comprueba reproduciendo los pasos 1, 3, 4, 6, 7, 8, 10 y 12 de EJ-N2.16 y los pasos 1 a 3 y 7 de EJ-N2.19 (en complementario, también los 4 a 8) contra su `SALIDA.md`, y con el punto 4 de la definición de terminado del Plan de Trabajo de la PPS: «revisada (por los dos cuando corresponde, D.3), integrada, y el sistema levanta desde cero». La parte que toca a esta unidad: la base se crea y se migra desde cero con una orden, sin pasos a mano.

**Qué hay que saber antes.**
- [U-N2.3](#u-n2-3) (esta guía, «Evolución versionada del esquema»): qué es una migración y su instantánea, y por qué el esquema no se crea desde el modelo.
- [U-N2.7](#u-n2-7) (esta guía): el `DbContext` registrado con `AddDbContext` ([T-N2.7.1](#t-n2-7-1)) y el seguimiento de cambios ([T-N2.7.2](#t-n2-7-2)), que decide qué SQL sale.
- [T-N2.2.1](#t-n2-2-1) (esta guía, «Proveedor de PostgreSQL»): `UseNpgsql` y la cadena de conexión `Tramos`.
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno, «Contenedores, imágenes, volúmenes»): levantar la base `postgis/postgis:18-3.7` en un contenedor.
- [T-N1.10.6](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-6) (guía 1, «Configuración y opciones»): una cadena de conexión que sale de una variable de entorno y no del repositorio.
- La clase parcial de C# (`partial`), que usa [T-N2.8.2](#t-n2-8-2): se da por sabida. Si no la conocés, allí se define en una frase.
- Los datos (zonas 1 y 2, rutas `RN9999`, `RN9998` y `RH0001`, el tramo `RN99990030`) se dan hechos en `Caso-De-Estudio.md`, §3.1. Son ILUSTRATIVOS.

**Temas.** [T-N2.8.1 La CLI `dotnet ef`](#t-n2-8-1) · [T-N2.8.2 El *scaffold*](#t-n2-8-2) · [T-N2.8.3 El registro del SQL](#t-n2-8-3) · [T-N2.8.4 Tres estrategias para el esquema](#t-n2-8-4) · [T-N2.8.5 De una base existente a migraciones: la línea base](#t-n2-8-5)

<a id="t-n2-8-1"></a>
### T-N2.8.1 La CLI `dotnet ef`

Marca PPS: esencial · Escenarios: E1, E4 · Ejemplos: EJ-N2.16 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A instalar la herramienta de EF Core con la versión que fija el repositorio, a decirle en qué proyecto están las migraciones y qué programa tiene que arrancar, y a leer sus errores cuando le das el proyecto equivocado.

**Qué se necesita.** La solución del paso de [U-N2.3](#u-n2-3) (la carpeta de EJ-N2.16 es una copia), el SDK de `global.json` (10.0.403) o su imagen, y una base PostgreSQL en un contenedor ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2)).

`dotnet ef` no es parte del SDK: es una herramienta aparte, con su propia versión, que se instala. Si cada uno la instala a mano, cada computadora genera migraciones con una versión distinta. Por eso aquí se instala **local**, desde un archivo del repositorio que fija la versión: el que clona el repositorio corre una orden y tiene la misma. La herramienta, además, no lee tu código: lo compila y lo arranca para preguntarle al contexto cómo es el modelo y con qué base habla. Por eso pide dos proyectos, y la mayoría de sus errores salen de nombrar mal uno de ellos.

#### 2. Definición

Un término de apoyo: **tiempo de diseño** es cuando trabajás sobre el código (generás una migración, leés una base), a diferencia del **tiempo de ejecución**, cuando la aplicación atiende pedidos.

**¿Qué programa genera la migración, y de dónde sale su versión?**

**Respuesta: `dotnet ef`, la herramienta de línea de órdenes de EF Core, instalada como herramienta local desde el manifiesto del repositorio.**

Resuelve las tareas de tiempo de diseño: las herramientas «perform design-time development tasks. For example, they create migrations, apply migrations, and generate code for a model based on an existing database» ([Microsoft Learn, *EF Core tools reference (.NET CLI)*](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)). Se puede instalar como herramienta global o local, y Microsoft dice que la mayoría elige la global: «Most developers prefer installing `dotnet ef` as a global tool» (misma página). La global queda en la computadora, con la versión que haya ese día. La local sale de un **manifiesto de herramientas**, el archivo `.config/dotnet-tools.json` del repositorio: para usarla, se restauran las dependencias de un proyecto que la declara «using a tool manifest file» (misma página). En EJ-N2.16, `dotnet tool restore` instaló la 10.0.12 del manifiesto aunque avisó que había una 11.0.1, y no la tomó (`SALIDA.md`, paso 1). Instalarla local, con la versión en el repositorio, es **criterio de esta guía**, no de Microsoft: así cada computadora genera las migraciones con la misma versión, y la que se clona en otra computadora (E4) tiene la misma que la tuya. **Qué no es:** lo que aplica las migraciones en producción. Para eso, Microsoft recomienda otra cosa: «For deployment automation, generate a migration bundle; use a reviewed SQL script when SQL approval or modification is required» ([*Migrations Overview*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)); es de [T-N2.3.2](#t-n2-3-2). Tampoco es el paquete `Microsoft.EntityFrameworkCore.Design`: el paquete va dentro de un proyecto; la herramienta es el programa que lo usa.

**¿Con qué proyecto arranca para leer el modelo, y en cuál escribe los archivos nuevos?**

**Respuesta: el proyecto de destino (`--project`), donde están el contexto y las migraciones, y el proyecto de inicio (`--startup-project`), el programa que arranca para leer el contexto configurado.**

Resuelve cómo se entera la herramienta de la cadena de conexión y del proveedor, que en Clean no están en el mismo proyecto que el contexto. Microsoft lo dice así: el proyecto de destino es «where the commands add or remove files»; el de inicio «is the one that the tools build and run. The tools have to execute application code at design time to get information about the project, such as the database connection string and the configuration of the model» ([*EF Core tools reference*](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)). En el caso, el destino es Infrastructure, que tiene `TramosDbContext` y la carpeta `Persistence/Migrations`; el de inicio es la WebAPI, cuyo `Program.cs` llama a `AddInfrastructure` con la cadena `Tramos`, y que lleva el paquete `Design`: «Before you can use the tools on a specific project, you'll need to add the `Microsoft.EntityFrameworkCore.Design` package to it» (misma página). **Qué no es:** la referencia de proyecto ([T-N1.1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-1-2)). La WebAPI referencia a Infrastructure para compilar; que sea el proyecto de inicio de la herramienta es otra cosa, y se dice en cada orden.

```mermaid
flowchart LR
  T["dotnet ef"] -->|"--startup-project: compila y arranca"| W["Tramos.WebAPI<br/>Program.cs + paquete Design"]
  W -->|"AddInfrastructure: contexto, proveedor y cadena"| I["Tramos.Infrastructure<br/>TramosDbContext"]
  T -->|"--project: escribe o borra"| M["Infrastructure/Persistence/Migrations"]
```

El artefacto que deja este tema, una migración generada desde el proyecto correcto, es el que usan los dos temas siguientes: ¿qué tiene la base después de aplicarla, leída desde afuera ([T-N2.8.2](#t-n2-8-2))?, y ¿qué SQL manda la aplicación sobre ese esquema ([T-N2.8.3](#t-n2-8-3))?

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Genera y aplica la migración del tramo en la computadora de quien desarrolla | C3: hace falta desde [I2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos), cuando el tramo llega a la base |
| E2 | La misma herramienta genera la migración del bacheo; no cambia nada de lo que aquí se aprende | — |
| E3 · No aplica | QGIS no genera migraciones: escribe en la base que ellas crearon | — |
| E4 | En otra computadora, `dotnet tool restore` instala la misma versión, y `dotnet ef database update` crea la base desde cero (paso 7: `CREATE DATABASE tramos;`) | C3: es el cierre del compromiso; en producción, el script revisado o el *bundle* ([T-N2.3.2](#t-n2-3-2)) |
| E5, E6 · No aplica | La captura sin conexión y la revisión en oficina no generan migraciones | — |
| E7 | Antes de escribir código: anotar en la tarea qué proyecto guarda las migraciones y cuál arranca | C1: ver el párrafo de abajo |

En C1 la herramienta es la misma con B o con C. Con B, el practicante instala la CLI desde el manifiesto y genera la migración. Con C, una tarea de la especificación verifica que la versión del manifiesto sea la de EF Core, con la salida de `dotnet ef --version` como evidencia.

#### 4. Ejemplos concretos

**EJ-N2.16 (AC).** Demuestra la herramienta local con su versión en el repositorio, dos fallas por nombrar mal el proyecto, una migración vacía generada y quitada, y la base creada con la CLI. Precondiciones: el SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; red para el primer restore; una base `postgis/postgis:18-3.7`; dos variables de entorno, nunca en el repositorio: `ConnectionStrings__Tramos` (la de la aplicación, de `dotnet ef` y del *scaffold*) y `ConnectionStrings__TramosPruebas` (la de las pruebas). Resultado esperado: `dotnet ef --version` da 10.0.12; sin base, 62 pruebas en verde (36 en Domain, 8 en Application, 16 en Infrastructure y 2 en WebAPI); con base, 72. **Es una copia que crece:** la carpeta es EJ-N2.7 en el paso de [U-N2.3](#u-n2-3) (zona, ruta y tramo, el proveedor de PostgreSQL y la migración `Inicial`) con el prefijo `EJ-N2.16.` en los proyectos; suma sólo las pruebas del registro de [T-N2.8.3](#t-n2-8-3). Dónde: `Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/` del repo de guías, revisión `aa7a889`; la corrida, en su `SALIDA.md`, pasos 1 a 14, capturada el 2026-12-09 con el SDK 10.0.403, EF Core 10.0.12, Npgsql 10.0.3 y PostgreSQL 18.7 de la imagen `postgis/postgis:18-3.7` (su digest, en `SALIDA.md`, «Qué se corrió»).

Los dos contenedores, desde la raíz del repo (la orden de la base deja los datos en memoria: se borran al pararla). El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-16-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-16-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-16-pg
```

**El manifiesto,** en la raíz del repositorio. Es el archivo que fija la versión; se escribe a mano o lo escribe `dotnet tool install` (abajo):

```json
{
  "version": 1,
  "isRoot": true,
  "tools": {
    "dotnet-ef": {
      "version": "10.0.12",
      "commands": [
        "dotnet-ef"
      ],
      "rollForward": false
    }
  }
}
```

En un repositorio que todavía no lo tiene, las órdenes habituales son `dotnet new tool-manifest` y `dotnet tool install dotnet-ef --version 10.0.12`; en EJ-N2.16 el manifiesto ya estaba, así que esas dos órdenes no se corrieron y su salida queda SIN VERIFICAR.

**Paso 1: la herramienta, desde el manifiesto** (salida tal cual, `SALIDA.md`):

```text
$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]

$ dotnet tool list --local
Package Id      Version      Commands       Manifest                       
---------------------------------------------------------------------------
dotnet-ef       10.0.12      dotnet-ef      /repo/.config/dotnet-tools.json

$ dotnet ef --version
Entity Framework Core .NET Command-line Tools
10.0.12
```

`[rc=…]` es el código de salida de cada orden (0: terminó bien). La primera línea, la de *workloads*, sale de la imagen del SDK y no cambia el resultado. El aviso de la 11.0.1 se lee y se deja: la versión del equipo la cambia un commit al manifiesto, no quien corre la orden. `dotnet tool list --local` dice de qué manifiesto salió.

**Pasos 3 y 4: dos fallas provocadas.** Sin decir el proyecto, desde la carpeta de la solución, que no tiene un `.csproj`:

```text
$ dotnet ef migrations list --no-build
No project was found. Change the current working directory or use the --project option.
[rc=1]
```

Con el proyecto de destino y sin el de inicio, la herramienta tomó como proyecto de inicio el mismo Infrastructure, que no tiene `Design`:

```text
$ dotnet ef migrations list --project src/EJ-N2.16.Tramos.Infrastructure --no-build
Your startup project 'Tramos.Infrastructure' doesn't reference Microsoft.EntityFrameworkCore.Design. This package is required for the Entity Framework Core Tools to work. Ensure your startup project is correct, install the package, and try again.
[rc=1]
```

El mensaje nombra `Tramos.Infrastructure`, el nombre del ensamblado (`AssemblyName` en el `.csproj`), no el de la carpeta. «Install the package» no es la salida: el paquete está bien donde está, en la WebAPI; lo que falta es decir cuál arranca. `--no-build` le dice a la herramienta que no compile, porque el paso 2 ya compiló.

**Paso 5: la orden correcta, con una trampa.** Con los dos proyectos, y con la base `tramos` todavía sin crear:

```text
$ dotnet ef migrations list --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
20261209052518_Inicial (Pending)
[rc=0]
```

⚠ **Trampa:** una línea `fail:` y código de salida 0. La herramienta no pudo conectarse a la base, y la lista sale igual, con `Inicial` marcada `(Pending)` (sin aplicar). Aquí es cierto porque la base `tramos` todavía no existe. Pero con la base inalcanzable la lista no prueba nada: la herramienta no pudo comprobar qué está aplicado. Leé el mensaje, no sólo el código.

**Paso 6: una migración sin cambios.** Con el modelo igual que la última migración, `has-pending-model-changes` dice «No changes have been made to the model since the last migration.» y `migrations add SinCambios` genera igual una migración, con `Up` y `Down` vacíos: la migración es la diferencia entre el modelo y la instantánea, y aquí no hay diferencia. `migrations remove` intentó preguntarle a la base si estaba aplicada, no pudo (vuelve la línea `fail:`) y la quitó igual. Aquí no había riesgo, porque la base no existía; pero con la base inalcanzable, `remove` no te protege de quitar una migración que ya está aplicada, y de otras bases, como la de un compañero, no sabe nada:

```text
$ dotnet ef migrations remove --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI
Build started...
Build succeeded.
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
Removing migration '20261209095727_SinCambios'.
Reverting the model snapshot.
Done.
```

El número de adelante es la fecha y hora en que se generó la migración; por eso `Inicial` y `SinCambios` se ordenan solas. Después de `remove`, la instantánea no quedó idéntica: tres líneas cambiaron de forma, equivalentes (`b.ToTable("Rutas", (string)null);` en lugar de `b.ToTable("Rutas");`, lo mismo con `Zonas`, y `b.ToTable("Tramos", null, t =>` en lugar de `b.ToTable("Tramos", t =>`), medido con `diff` después de la corrida (`SALIDA.md`, «Medido después de la corrida»). Por eso, después de un `remove`, se mira `git diff` de la instantánea antes de confirmar.

**Paso 7: la base, creada y migrada.** `dotnet ef database update` crea la base si no existe y aplica `Inicial`; como la WebAPI registra los mensajes de EF Core, la herramienta muestra cada orden que manda (extracto; la salida entera, con las tres tablas y sus índices, está en el paso 7). Antes del `CREATE DATABASE`, el paso 7 trae `Build started...` y, por tercera vez, la línea `fail:` 20004: la herramienta intentó conectarse a `tramos`, que todavía no existía, y después mandó el `CREATE DATABASE`. Lo que dice si salió bien no es esa línea sino el resto: el `Done.` del final y, después, la lista sin `(Pending)`:

```text
...
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (30ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
...
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209052518_Inicial'.
...
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209052518_Inicial', '10.0.12');
Done.
```

`__EFMigrationsHistory` es la tabla del historial ([T-N2.3.2](#t-n2-3-2)); `ProductVersion` guarda la versión de EF Core que aplicó la migración. Después, `migrations list` muestra `20261209052518_Inicial` sin `(Pending)`.

Las órdenes de los pasos 6 y 7, como las escribe el lector:

```bash
dotnet ef migrations add SinCambios --project src/EJ-N2.16.Tramos.Infrastructure \
  --startup-project src/EJ-N2.16.Tramos.WebAPI --output-dir Persistence/Migrations
dotnet ef migrations remove --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI
dotnet ef database update --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI
```

`--output-dir` es relativo al proyecto de destino; la referencia de Microsoft da `Migrations` como valor por omisión. Sin la opción no se corrió: dónde la habría puesto con esta instantánea queda SIN VERIFICAR, y por eso se escribe siempre.

#### 5. Preguntas guía

- ¿Qué pasa si corrés `dotnet ef` con otro proyecto de inicio, y cómo lo reconocés en el mensaje?
  - *Pista:* el segundo bloque de [T-N2.8.1, parte 2](#t-n2-8-1) y «Pasos 3 y 4: dos fallas provocadas» en la parte 4.
- Te pasan un repositorio en el que `dotnet ef --version` da 10.0.16 en una computadora y 10.0.12 en otra: ¿qué archivo mirás primero, y qué orden corrés?
  - *Pista:* el primer bloque de [T-N2.8.1, parte 2](#t-n2-8-1), «El manifiesto» y «Paso 1» en la parte 4.
- Una orden terminó con código 0 y una línea `fail:`: ¿qué hizo y qué no hizo?
  - *Pista:* «Paso 5: la orden correcta, con una trampa», en [T-N2.8.1, parte 4](#t-n2-8-1).
- ¿Por qué `migrations add` con el modelo sin cambios no da error, y qué te dice la migración vacía?
  - *Pista:* «Paso 6: una migración sin cambios», en [T-N2.8.1, parte 4](#t-n2-8-1).
- ¿Cuándo no aplica? Cuando el proyecto no usa migraciones: un prototipo con base en memoria, o un esquema que manda otro equipo y vos sólo leés ([T-N2.8.2](#t-n2-8-2)). En producción tampoco se corre `dotnet ef`: se aplica el script revisado o el *bundle* ([T-N2.3.2](#t-n2-3-2)).
  - *Pista:* la parte 3 de [T-N2.8.1](#t-n2-8-1) y [T-N2.3.2](#t-n2-3-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Instalá `dotnet-ef` global, la última» (Microsoft dice que es lo que prefiere la mayoría; aquí no alcanza) | «`dotnet tool restore`: la versión es la del manifiesto, 10.0.12» (criterio de esta guía: la misma versión en cada computadora, E4) |
| «Dice que instale `Design`: lo agrego a Infrastructure» | «Falta `--startup-project`: `Design` está en la WebAPI, que es la que arranca» |
| «`migrations list` dio 0, la base está al día» | «Dio 0 con `fail:` y `(Pending)`: la base no existe o no se alcanza» |
| El README dice «corré `dotnet ef migrations add`» sin proyectos | El README trae la orden completa, con `--project`, `--startup-project` y `--output-dir` |

**Antipatrones.** La herramienta global sin versión en un repositorio que comparten varias computadoras (criterio de esta guía); arreglar el error del paso 4 agregando `Design` al proyecto equivocado; confiar en el código de salida sin leer `fail:`; correr `migrations remove` con la base inalcanzable y dar por hecho que la migración no estaba aplicada (la quita igual, paso 6); confirmar la instantánea después de un `remove` sin mirar su `diff`; usar `database update` como forma de aplicar en producción.

**Puntos clave.**
- `dotnet ef` es una herramienta aparte del SDK; su versión vive en `.config/dotnet-tools.json` y se instala con `dotnet tool restore`.
- Pide dos proyectos: el de destino, donde escribe (Infrastructure), y el de inicio, que compila y arranca (la WebAPI, con `Design`).
- La migración es la diferencia contra la instantánea: sin cambios, sale vacía.
- `database update` crea la base desde cero en desarrollo; en producción manda [T-N2.3.2](#t-n2-3-2).

#### 7. Anexo

El manifiesto comentado (el JSON no admite comentarios: las preguntas van en la tabla):

| Campo | Pregunta que lo completa |
| --- | --- |
| Ubicación, `.config/dotnet-tools.json` en la raíz del repositorio | ¿Desde qué carpeta lo va a encontrar cualquier proyecto de la solución? |
| `tools."dotnet-ef".version` | ¿Qué versión de EF Core usa la solución (la de `Directory.Packages.props`), y la herramienta es la misma? |
| `commands` | ¿Con qué orden se llama? (`dotnet-ef`, que se usa como `dotnet ef`) |
| `isRoot`, `rollForward` | Se dejan como los escribe `dotnet tool install`. Qué cambia cada uno no se verificó en esta guía: SIN VERIFICAR |

La orden comentada, para el README de cada proyecto:

| Opción | Pregunta que la completa |
| --- | --- |
| `--project` | ¿Qué proyecto tiene el contexto y la carpeta de migraciones? |
| `--startup-project` | ¿Qué programa registra el contexto con su proveedor y su cadena, y tiene `Design`? |
| `--output-dir` (sólo `migrations add`) | ¿En qué carpeta del proyecto de destino está la instantánea? |
| La cadena de conexión | ¿De qué variable de entorno sale, para que nunca esté en el repositorio? |

**Lista de verificación.**
- [ ] El repositorio tiene `.config/dotnet-tools.json` con `dotnet-ef` en la misma versión que EF Core.
- [ ] `dotnet tool restore` y `dotnet ef --version` dan esa versión en una computadora recién clonada.
- [ ] Cada orden de `dotnet ef` del README lleva `--project` y `--startup-project`.
- [ ] El paquete `Design` está sólo en el proyecto de inicio, con `PrivateAssets="all"`: así el paquete queda en ese proyecto y no pasa a los proyectos que lo referencian (lo usa la herramienta, no la aplicación).
- [ ] Después de `migrations remove`, `git diff` de la instantánea está revisado.
- [ ] Se leyó cada línea `fail:`, aunque el código de salida sea 0.

**Fuentes.**
- Microsoft Learn, [*EF Core tools reference (.NET CLI)*](https://learn.microsoft.com/en-us/ef/core/cli/dotnet), consultada el 2026-12-09.
- Microsoft Learn, [*Migrations Overview*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/), consultada el 2026-12-09.
- Microsoft Learn, [*NuGet PackageReference in project files*](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files), «Controlling dependency assets» (`PrivateAssets`: «These assets will be consumed but won't flow to the parent project»), consultada el 2026-12-09.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/` (`SALIDA.md`, 2026-12-09; revisión `aa7a889`) y `.config/dotnet-tools.json` de la raíz.

<a id="t-n2-8-2"></a>
### T-N2.8.2 El *scaffold*

Marca PPS: opcional · Escenarios: E3, E4 · Ejemplos: EJ-N2.16 (AC, con `SALIDA.md`; ver [T-N2.8.1](#t-n2-8-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A generar, desde una base que ya existe, un contexto y una clase por tabla, a compararlos con el modelo del proyecto para ver qué tiene la base, y a decir qué no vuelve y qué se pierde si lo regenerás.

**Qué se necesita.** La herramienta de [T-N2.8.1](#t-n2-8-1) y la base `tramos` migrada en el paso 7 de EJ-N2.16.

En el caso, la base no la toca sólo la aplicación: QGIS escribe directo en ella (E3), y otra persona puede agregar una columna o una restricción sin pasar por tus migraciones. Para saber qué tiene, EF Core puede leer el esquema y escribir el código que lo representa. Ese código no reemplaza al tuyo: en este proyecto el esquema lo manda la migración ([U-N2.3](#u-n2-3)). Sirve para comparar, y la comparación enseña también lo que la base no sabe del modelo.

#### 2. Definición

Un término de apoyo: una **clase parcial** (`partial class`) es una clase de C# escrita en más de un archivo; el compilador junta las partes.

**¿Cómo sé qué tiene una base que no creé yo, sin abrir tabla por tabla?**

**Respuesta: con el *scaffold* (ingeniería inversa), `dotnet ef dbcontext scaffold`, que lee el esquema y escribe un contexto y una clase por tabla.**

Resuelve leer una base ajena en el mismo idioma que el modelo: «Reverse engineering is the process of scaffolding entity type classes and a DbContext class based on a database schema» ([Microsoft Learn, *Reverse Engineering*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/)). Según la misma página, lee «information about tables, columns, constraints, and indexes», arma un modelo y lo escribe como código. **Qué no es:** el camino de *este* proyecto. Aquí manda la clase: el esquema sale de la migración, y la clase `Tramo` de Domain no se genera desde la base; en este tema el *scaffold* se escribe fuera del proyecto y se descarta. En otro proyecto puede ser el camino, cuando manda la base o cuando la base se lee una vez para empezar: las tres estrategias están en [T-N2.8.4](#t-n2-8-4). Tampoco es una migración: no cambia la base, sólo la lee. Y no es una copia fiel del modelo: «Not everything about a model can be represented using a database schema» (misma página, «Limitations»).

**¿Qué pasa con lo que escribí a mano en una clase generada si la vuelvo a generar, y dónde va lo propio para que sobreviva?**

**Respuesta: la regeneración pisa lo generado; lo propio va en otra parte de la clase parcial, en un archivo que el *scaffold* no escribe.**

Resuelve mantener código propio junto al generado. Microsoft: regenerar «will *overwrite* any previously scaffolded code, meaning any changes made to entity types or EF configuration in that code will be lost»; por omisión, las órdenes no pisan archivos existentes, y `--force` las obliga; por eso conviene apoyarse en clases parciales: «Both the `DbContext` class and the entity classes are generated as partial. This allows introducing additional members and code in a separate file which will not be overridden when scaffolding is run» ([*Reverse Engineering*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/)). **Qué no es:** la instantánea de la migración ([T-N2.3.1](#t-n2-3-1)), que también es código generado, pero describe el modelo del proyecto, no la base.

El artefacto que deja este tema, la tabla «modelo frente a base», es el que usa [T-N2.8.3](#t-n2-8-3): con el esquema a la vista, ¿qué SQL manda la aplicación cuando da de alta un tramo?

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 · No aplica | El tramo y el bacheo nacen de migraciones propias: no hay base ajena que leer | — |
| E3 | Después de que un técnico trabajó en QGIS, el *scaffold* muestra si la base tiene algo que el modelo no (una columna, un índice) | C3: Bloques 1 y 2. Que el esquema compartido con QGIS sea «ajeno» es una pregunta abierta de esta guía |
| E4 | En otra computadora, comparar el *scaffold* de la base levantada desde cero con el modelo confirma que la migración dejó lo que dice | C3: cierre del compromiso |
| E5, E6 · No aplica | Son de las extensiones opcionales, sin esquema propio que leer | — |
| E7 | Antes de escribir código, si el organismo entrega una base existente, el *scaffold* es la primera lectura; si desde ahí va a mandar la clase, la línea base de [T-N2.8.5](#t-n2-8-5) | C5: con datos parciales, el esquema se lee igual; las filas no importan |

En C1, con B o con C, el *scaffold* es igual. Con C, si la especificación parte de una base existente, la tabla de comparación entra como evidencia de la tarea (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.16 (ver [T-N2.8.1](#t-n2-8-1)), pasos 8 a 10.** Lo que usa este tema: la base `tramos` del paso 7, leída con el *scaffold* en `/tmp/leida`, fuera del repositorio. Dónde: `Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/SALIDA.md`, pasos 8, 9 y 10 (2026-12-09, EF Core 10.0.12, Npgsql 10.0.3; revisión `aa7a889`).

La orden. La cadena no se escribe: `Name=ConnectionStrings:Tramos` le pide a la herramienta que la lea de la configuración del proyecto de inicio, que la toma de la variable `ConnectionStrings__Tramos`. Sin esa forma, el *scaffold* copia la cadena (con la clave) en el código generado, con un aviso (*Reverse Engineering*, «Connection strings in the scaffolded code»); `--no-onconfiguring` además evita generar el método que la contendría:

```bash
dotnet ef dbcontext scaffold "Name=ConnectionStrings:Tramos" Npgsql.EntityFrameworkCore.PostgreSQL \
  --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI \
  --output-dir /tmp/leida/Entidades --context-dir /tmp/leida --context TramosLeidoContext \
  --namespace Leida --context-namespace Leida --no-onconfiguring
```

El segundo argumento es el proveedor, por el nombre de su paquete. Con `--project` va Infrastructure, que no tiene el paquete `Design`, y la orden terminó con 0 (paso 8). La página *Reverse Engineering* pide instalar `Design` «in the project you are scaffolding to»; si la abrís, no te confundas: en esta corrida bastó con tenerlo en el proyecto de inicio, y lo medido manda sobre la lectura literal de la página. Salieron cuatro archivos: `TramosLeidoContext.cs` y `Entidades/Ruta.cs`, `Tramo.cs` y `Zona.cs`. La tabla `__EFMigrationsHistory` no salió como clase (medido; la causa, SIN VERIFICAR). La clase del tramo, tal como la escribió (sin los `using` ni `namespace Leida;`):

```csharp
public partial class Tramo
{
    public Guid Id { get; set; }

    public string? Codigo { get; set; }

    public int Superficie { get; set; }

    public decimal ProgresivaOrigenKm { get; set; }

    public decimal ProgresivaDestinoKm { get; set; }

    public string? RutaCodigo { get; set; }

    public virtual Ruta? RutaCodigoNavigation { get; set; }
}
```

Y su configuración en el contexto leído (extracto del paso 8):

```csharp
modelBuilder.Entity<Tramo>(entity =>
{
    entity.HasIndex(e => e.Codigo, "IX_Tramos_Codigo").IsUnique();

    entity.HasIndex(e => e.RutaCodigo, "IX_Tramos_RutaCodigo");

    entity.Property(e => e.Id).ValueGeneratedNever();
    entity.Property(e => e.Codigo).HasMaxLength(10);
    entity.Property(e => e.ProgresivaDestinoKm).HasPrecision(9, 3);
    entity.Property(e => e.ProgresivaOrigenKm).HasPrecision(9, 3);
    entity.Property(e => e.RutaCodigo).HasMaxLength(6);

    entity.HasOne(d => d.RutaCodigoNavigation).WithMany(p => p.Tramos)
        .HasForeignKey(d => d.RutaCodigo)
        .OnDelete(DeleteBehavior.Restrict);
});
```

**La comparación** con el modelo del proyecto (`TramoConfiguration.cs` y `Tramo.cs`, paso 9):

| En el modelo del proyecto | En el *scaffold* de la misma base |
| --- | --- |
| `Codigo` es `CodigoDeTramo?`, un objeto de valor con conversor que valida el formato | `string? Codigo`, con `HasMaxLength(10)`: sin conversor ni validación |
| `Superficie` es el enum `Superficie` | `int Superficie` |
| la restricción `CK_Tramos_Superficie`, que la base tiene (`CREATE TABLE "Tramos"` del paso 7) | no aparece en `TramosLeidoContext` |
| la ruta del tramo es una propiedad en la sombra, sin navegación | `string? RutaCodigo` y `Ruta? RutaCodigoNavigation`; en `Ruta`, `ICollection<Tramo> Tramos` |
| la zona sin navegación a sus rutas | en `Zona`, `ICollection<Ruta> Ruta`: el nombre en singular lo eligió el *scaffold* |
| propiedades con `private set` y `Crear` con las reglas | propiedades `get; set;` públicas; clases `partial` |
| índices por convención | índices con su nombre de la base (`IX_Tramos_Codigo`, …) |

Lo que la base no guarda (el objeto de valor, el enum, las reglas de `Tramo.Crear`) no vuelve: está en el código, no en el esquema. Que la restricción de la tabla no aparezca es lo medido con EF Core 10.0.12 y Npgsql 10.0.3, aunque la página de Microsoft dice que se leen las restricciones; la causa queda SIN VERIFICAR. Lo que sí se lee bien: claves, largos, precisión, índices únicos, claves foráneas y su regla de borrado.

**La falla provocada (paso 10): regenerar sobre lo editado.** Se agregó una línea a mano al final de `Tramo.cs` generado, y una parte propia de la clase en otro archivo, `Tramo.Propio.cs`, escrito a mano:

```csharp
namespace Leida;

// Lo propio va en otra parte de la clase parcial: el scaffold no la toca.
public partial class Tramo
{
    public decimal LargoKm => ProgresivaDestinoKm - ProgresivaOrigenKm;
}
```

Al repetir la misma orden, sin `--force`, la herramienta se niega y nombra los archivos:

```text
The following file(s) already exist in directory '/tmp/leida/Entidades': ../TramosLeidoContext.cs,Ruta.cs,Tramo.cs,Zona.cs. Use the Force flag to overwrite these files.
[rc=1]
```

Con `--force` termina con 0, y `grep -c 'nota a mano'` sobre `Tramo.cs` da 0: la línea a mano desapareció. `Tramo.Propio.cs` quedó igual. `Tramo.Propio.cs` no se compiló, porque el *scaffold* quedó fuera de todo proyecto: que las dos partes compilen juntas queda SIN VERIFICAR en este ejemplo. En EJ-N2.19, paso 3a, el *scaffold* sí va dentro del proyecto, y tras el `--force` `Tramo.Propio.cs` sigue y compila ([T-N2.8.4](#t-n2-8-4)).

#### 5. Preguntas guía

- ¿Qué perdés si editás una clase del *scaffold* y lo regenerás, y dónde tendría que haber ido ese cambio?
  - *Pista:* el segundo bloque de [T-N2.8.2, parte 2](#t-n2-8-2) y «La falla provocada (paso 10)» en la parte 4.
- Comparás el *scaffold* con tu modelo y en la base hay una columna que tu modelo no tiene: ¿quién la agregó, y qué hacés con tu migración siguiente?
  - *Pista:* el primer bloque de [T-N2.8.2, parte 2](#t-n2-8-2) y «La comparación» en la parte 4 (paso 9).
- ¿Qué tres cosas del modelo del tramo no podés recuperar leyendo la base, y por qué?
  - *Pista:* «La comparación» en [T-N2.8.2, parte 4](#t-n2-8-2) (paso 9) y el párrafo que la sigue.
- ¿Cómo escribís la orden para que la clave de la base no quede en el código generado?
  - *Pista:* la orden del *scaffold* en [T-N2.8.2, parte 4](#t-n2-8-2) (paso 8) y el párrafo que explica sus argumentos.
- ¿Cuándo no aplica? Cuando la base la crean sólo tus migraciones y nadie más escribe el esquema: la instantánea ya dice lo que hay. Tampoco sirve para «arreglar» el modelo: si adoptás el código generado como modelo, perdés el objeto de valor, el enum y las reglas.
  - *Pista:* la parte 3 de [T-N2.8.2](#t-n2-8-2) y el párrafo de lo que la base no guarda, en la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El *scaffold* se genera dentro de Infrastructure y reemplaza a `TramoConfiguration` | Se genera fuera del proyecto (`/tmp/leida`), se compara y se descarta |
| La cadena con la clave va escrita en la orden | `"Name=ConnectionStrings:Tramos"` y `--no-onconfiguring` |
| «La base no tiene la restricción de superficie: no aparece en el *scaffold*» | «No aparece en el *scaffold*; el `CREATE TABLE` del paso 7 muestra que la base la tiene» |
| Se edita `Tramo.cs` generado y se regenera con `--force` | Lo propio va en `Tramo.Propio.cs`, la otra parte de la clase |

**Antipatrones.** En este proyecto, donde manda la clase, tomar el *scaffold* como su modelo; concluir que algo falta en la base porque no aparece en el código generado; regenerar con `--force` sin mirar qué se pisa; dejar la cadena de conexión en el código generado.

**Puntos clave.**
- El *scaffold* lee el esquema y escribe un contexto y una clase por tabla; no cambia la base.
- Lo que vive sólo en el código (objeto de valor, enum, reglas) no vuelve; y en la corrida, tampoco volvió la restricción de la tabla.
- Regenerar pisa lo generado; lo propio va en otra parte de la clase parcial.
- En este proyecto el esquema lo manda la migración: el *scaffold* se usa para leer y comparar.

#### 7. Anexo

La comparación «modelo frente a base» es el artefacto del tema; se completa con esta tabla, una fila por propiedad o restricción:

| Columna | Pregunta que la completa |
| --- | --- |
| En el modelo del proyecto | ¿Qué tipo, regla o restricción declara la configuración (`…Configuration.cs`) o la entidad? |
| En el *scaffold* | ¿Qué escribió el *scaffold* para esa misma columna, índice o restricción? |
| ¿Está en la base? | ¿Lo confirma el SQL de la migración (`dotnet ef migrations script`, [T-N2.3.1](#t-n2-3-1)) o una consulta a la base? |
| Qué hago | ¿Es algo que la base no puede guardar (se deja), o algo que otro cambió en la base (va a una migración o a una pregunta al equipo)? |

**Lista de verificación.**
- [ ] La orden lee la cadena con `Name=` y lleva `--no-onconfiguring`.
- [ ] La salida va a una carpeta fuera de los proyectos de la solución.
- [ ] La tabla de comparación tiene una fila por columna de cada tabla, más las restricciones y los índices.
- [ ] Cada «no aparece» del *scaffold* está contrastado con el SQL de la migración o con la base.
- [ ] Si el código generado se conserva, lo propio está en otra parte de la clase parcial y la regeneración usa `--force` a sabiendas.

**Fuentes.**
- Microsoft Learn, [*Reverse Engineering - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/), consultada el 2026-12-09.
- Microsoft Learn, [*EF Core tools reference (.NET CLI)*](https://learn.microsoft.com/en-us/ef/core/cli/dotnet), sección `dotnet ef dbcontext scaffold`.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/` (`SALIDA.md`, pasos 8 a 10, 2026-12-09; revisión `aa7a889`).

<a id="t-n2-8-3"></a>
### T-N2.8.3 El registro del SQL

Marca PPS: opcional · Escenarios: E1, E2 · Ejemplos: EJ-N2.16 (AC, con `SALIDA.md`; ver [T-N2.8.1](#t-n2-8-1)); EJ-N2.14 (AC, con `SALIDA.md`; ver [T-N2.7.1](#t-n2-7-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A ver el SQL que EF Core manda a la base cuando la aplicación guarda o consulta: con `LogTo` al armar el contexto, o con el registro de la aplicación; y a decidir cuándo ese registro puede mostrar los valores.

**Qué se necesita.** El alta del tramo del caso de uso ([U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5)), el contexto registrado con `AddInfrastructure` ([T-N2.7.1](#t-n2-7-1)) y una base migrada ([T-N2.8.1](#t-n2-8-1)).

EF Core arma el SQL por vos: a partir de lo que siguió ([T-N2.7.2](#t-n2-7-2)), decide si manda un `INSERT`, un `UPDATE` o un `DELETE`, y con qué columnas. Para revisar una migración, para entender por qué una consulta tarda o para aprender qué hace el seguimiento, hay que ver ese SQL. EF Core lo publica como mensajes de **registro** (en inglés, *logging*): líneas con un nivel, una categoría y un texto, que alguien tiene que recibir. Por omisión, esos mensajes no traen los valores de los datos, y hay buenas razones para que así sea.

#### 2. Definición

Términos de apoyo: un **mensaje de registro** es una línea que la aplicación emite con un nivel (`Information`, `Warning`…), una **categoría** (un nombre jerárquico, como `Microsoft.EntityFrameworkCore.Database.Command`) y un evento con número.

**¿Qué SQL mandó EF cuando guardé el bacheo, y cómo lo veo sin cambiar el caso de uso?**

**Respuesta: registrando los mensajes de la categoría `Database.Command` de EF Core: con `LogTo` al configurar el contexto, o con el registro de la aplicación (`Microsoft.Extensions.Logging`), que el contexto toma del contenedor.**

Resuelve leer el SQL real, el que salió, no el que uno imagina. `LogTo` es el registro simple: «can be used to easily obtain logs while developing and debugging applications. This form of logging requires minimal configuration and no additional NuGet packages»; y EF Core «also integrates with Microsoft.Extensions.Logging, which requires more configuration, but is often more suitable for logging in production applications» ([Microsoft Learn, *Simple logging*](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/simple-logging)). La categoría `Microsoft.EntityFrameworkCore.Database.Command` reúne los «Uses of a database command» (misma página). En EJ-N2.16, el contexto registrado con `AddDbContext` dentro de `AddInfrastructure`, sin `LogTo`, recibió el registro del contenedor y emitió el mismo SQL, con la categoría y el evento 20101 (`SALIDA.md`, paso 12). **Qué no es:** la auditoría de fecha y autor ([U-N2.5](#u-n2-5)). El registro es para quien desarrolla: va adonde lo mande quien lo configura (la consola, un archivo; *Simple logging* tiene «Logging to a file»), no a la fila del caso; la auditoría es un dato del caso, en la fila. Tampoco es `dotnet ef migrations script` ([T-N2.3.1](#t-n2-3-1)), que muestra el SQL de una migración antes de aplicarla; el registro muestra lo que la aplicación ya mandó.

**¿Qué tengo que activar para ver los valores que viajaron, y por qué no están por omisión?**

**Respuesta: `EnableSensitiveDataLogging()`, que agrega los valores al registro y a los mensajes de error; sólo en desarrollo.**

Resuelve depurar con los datos a la vista: qué código chocó, qué valor tenía el parámetro. Microsoft: «By default, EF Core will not include the values of any data in exception messages. This is because such data may be confidential, and could be revealed in production use if an exception is not handled» ([*Simple logging*](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/simple-logging)). En la corrida, sin la opción los parámetros salen como `'?'`; con ella, con su valor. **Qué no es:** un nivel de detalle del registro. Bajar a `LogLevel.Debug` muestra más mensajes; que tampoco muestre los valores sin esta opción no se midió aquí: SIN VERIFICAR. Lo medido es con `Information`: los valores aparecen sólo con la opción.

El artefacto que deja este tema, el SQL del alta con sus parámetros, es el que se lee antes de aprobar una migración o un cambio del caso de uso: así trabaja esta guía con cada migración; en la unidad siguiente, [U-N2.4](#u-n2-4), sirve también para ver qué inserta la semilla.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo: dos `SELECT EXISTS` (la ruta existe, el código está libre) y un `INSERT INTO "Tramos"` | C4: la superficie viaja como número (`@p5='2'`), no como texto |
| E2 | El alta del bacheo: un `INSERT INTO "Bacheos"` con sus cinco columnas (EJ-N2.14) | — |
| E3 | No aplica: QGIS escribe sin pasar por EF Core, y su SQL no aparece en este registro | — |
| E4 | En otra computadora, `dotnet ef database update` muestra cada orden que aplica (paso 7 de EJ-N2.16) | La configuración del registro va en `appsettings.json`; los valores, nunca fuera de desarrollo |
| E5, E6 · No aplica | Son de las extensiones opcionales; no tienen escritura propia por EF Core en esta guía | — |
| E7 | No aplica: antes de escribir código no hay SQL que registrar | — |

En C1, con B, el practicante lee el SQL generado antes de aprobar la migración; con C, la tarea lo pide como evidencia antes de aprobar.

#### 4. Ejemplos concretos

**EJ-N2.16 (ver [T-N2.8.1](#t-n2-8-1)), paso 12.** Lo que usa este tema: la misma alta, `RN99990030`, no pavimentada, de 12,5 a 20 km sobre la ruta `RN9999` (ILUSTRATIVO, del conjunto de ejemplo del caso), registrada de tres maneras, y un error de EF Core sin y con datos sensibles. Precondiciones: las de [T-N2.8.1](#t-n2-8-1), con la variable `ConnectionStrings__TramosPruebas`; sin ella, las tres pruebas con base quedan ignoradas, no fallan. Dónde: `Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/SALIDA.md`, paso 12 (2026-12-09; revisión `aa7a889`); las pruebas, en `tests/EJ-N2.16.Tramos.Infrastructure.Tests/Registro/`.

La orden que muestra la salida de cada prueba (las cinco de `Registro/` aparecen al final):

```bash
dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests --logger "console;verbosity=detailed"
```

En la corrida, la orden llevó además `--filter "FullyQualifiedName~Registro"`, y el filtro no achicó la corrida: corrieron las 26 pruebas de Infrastructure, también con la ruta al `.csproj` (`SALIDA.md`, paso 14). Por eso aquí se da la orden sin filtro. Lo que sí deja sólo las cinco de `Registro/` es el filtro con el punto del espacio de nombres, `--filter "FullyQualifiedName~Tests.Registro."` (paso 14, medido sin base). Por qué la palabra suelta las elige a todas queda SIN VERIFICAR: la carpeta del ejemplo, que termina en `-Y-Registro`, está en la ruta del ensamblado, pero no se probó que sea la causa.

**1. `LogTo`, sin los valores.** Extracto de `RegistroDelAltaTests.cs`: las opciones del contexto, con el destino (una lista), la categoría y el nivel:

```csharp
var lineas = new List<string>();
var opciones = new DbContextOptionsBuilder<TramosDbContext>()
    .UseNpgsql(_conexion)
    .LogTo(lineas.Add, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)
    .Options;
```

`DbLoggerCategory.Database.Command.Name` es el nombre de la categoría sin escribirlo a mano. Los corchetes que lo rodean arman una lista de un solo elemento: es una *expresión de colección* de C#, que «contains a sequence of elements between `[` and `]` brackets» ([Microsoft Learn, *Collection expressions*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions)). En *Simple logging*, una lista así, con otra categoría, se escribe como arreglo: `new[] { DbLoggerCategory.Database.Name }`. La salida del `INSERT` (paso 12, prueba `LogTo_muestra_el_SQL_del_alta_sin_los_valores`):

```text
 info: 12/09/2026 09:57:58.262 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
       Executed DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
       INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
       VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
```

Antes del `INSERT` salieron las dos preguntas del caso de uso, cada una un `SELECT EXISTS` (`@codigoDeRuta='?'` sobre `"Rutas"`, `@codigo='?'` sobre `"Tramos"`). El SQL va con parámetros (`@p0`…): los valores viajan aparte, y el registro, por omisión, no los muestra.

**2. `LogTo` con `EnableSensitiveDataLogging`.** Las mismas opciones con una línea más:

```csharp
    .LogTo(lineas.Add, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)
    .EnableSensitiveDataLogging() // sólo en desarrollo: el registro pasa a tener los datos
```

El mismo `INSERT`, ahora con los valores (prueba `LogTo_con_EnableSensitiveDataLogging_muestra_tambien_los_valores`):

```text
       Executed DbCommand (1ms) [Parameters=[@p0='b7d45504-632a-488d-b1e6-e3d9a63ee377', @p1='RN99990030', @p2='20', @p3='12.5', @p4='RN9999', @p5='2'], CommandType='Text', CommandTimeout='30']
       INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
       VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
```

**3. El registro de la aplicación, sin `LogTo`.** Como en `Program.cs`: el contenedor de dependencias con el registro y `AddInfrastructure`. El contexto no lleva `LogTo`; toma el registro del contenedor (extracto; `RegistroEnLista` es un proveedor de registro mínimo de la prueba que anota nivel, categoría, evento y mensaje):

```csharp
var servicios = new ServiceCollection()
    .AddLogging(registro => registro
        .SetMinimumLevel(LogLevel.Information)
        .AddProvider(new RegistroEnLista(lineas)))
    .AddInfrastructure(_conexion)
    .BuildServiceProvider();
```

Salida (prueba `El_registro_de_la_aplicacion_recibe_el_mismo_SQL_sin_LogTo`, el `INSERT`):

```text
 Information: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
 INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
 VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
```

En la WebAPI del caso, `appsettings.json` deja el nivel `Default` en `Information`. Que al correr la API su consola muestre estas mismas líneas es lo esperable por este mecanismo, pero la API no se corrió en EJ-N2.16: SIN VERIFICAR. Lo que sí se vio es la herramienta del paso 7, que arranca la WebAPI y mostró cada orden con la categoría y el evento 20101.

**4. Los datos tampoco van en los errores (sin base).** Dos zonas con el número 1 en el mismo contexto: el choque se detecta al seguir la segunda, antes de hablar con la base. El archivo, completo (`tests/EJ-N2.16.Tramos.Infrastructure.Tests/Registro/MensajeDeErrorSinBaseTests.cs`):

```csharp
using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.Infrastructure.Tests.Registro;

/// <summary>
/// Los datos tampoco van en los mensajes de error: «By default, EF Core will not include the values of any data in
/// exception messages». Dos zonas con el mismo número en el mismo contexto: el error dice qué clave chocó, y el valor
/// sólo con EnableSensitiveDataLogging. No pide base: el choque se detecta al seguir la segunda zona, antes de
/// hablar con la base (la cadena apunta a una base que no existe y nunca se abre).
/// </summary>
public class MensajeDeErrorSinBaseTests
{
    private const string SinBase = "Host=localhost;Database=no_se_abre";

    [Test]
    public void Sin_datos_sensibles_el_error_nombra_la_clave_pero_no_su_valor()
    {
        using var db = new TramosDbContext(
            new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(SinBase).Options);

        var error = Choque(db);
        TestContext.Out.WriteLine($"{error.GetType().Name}: {error.Message}");

        Assert.That(error.Message, Does.Contain("EnableSensitiveDataLogging"));
        Assert.That(error.Message, Does.Not.Contain("Id: 1"));
    }

    [Test]
    public void Con_datos_sensibles_el_error_muestra_el_valor_que_choco()
    {
        using var db = new TramosDbContext(
            new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(SinBase).EnableSensitiveDataLogging().Options);

        var error = Choque(db);
        TestContext.Out.WriteLine($"{error.GetType().Name}: {error.Message}");

        Assert.That(error.Message, Does.Contain("Id: 1"));
    }

    private static InvalidOperationException Choque(TramosDbContext db)
    {
        db.Zonas.Add(Zona.Crear(1, "Zona Norte"));
        return Assert.Throws<InvalidOperationException>(() => db.Zonas.Add(Zona.Crear(1, "Zona Norte bis")))!;
    }
}
```

Los dos mensajes (paso 12):

```text
 InvalidOperationException: The instance of entity type 'Zona' cannot be tracked because another instance with the same key value for {'Id'} is already being tracked. When attaching existing entities, ensure that only one entity instance with a given key value is attached. Consider using 'DbContextOptionsBuilder.EnableSensitiveDataLogging' to see the conflicting key values.

 InvalidOperationException: The instance of entity type 'Zona' cannot be tracked because another instance with the key value '{Id: 1}' is already being tracked. When attaching existing entities, ensure that only one entity instance with a given key value is attached.
```

El primero nombra la clave (`{'Id'}`) y sugiere la opción; el segundo, con la opción, muestra el valor (`{Id: 1}`).

**El bacheo.** La pregunta del tema habla del bacheo; EJ-N2.16 es un paso de la solución que todavía no lo tiene, así que el registro se enseña con el alta del tramo. El SQL del alta del bacheo ya está capturado en EJ-N2.14 ([T-N2.7.2](#t-n2-7-2)): `INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")`, con `@p3 = 3.25` y el `TramoId` del tramo `RN99990020`. Allí el registrador de la prueba (`Seguimiento/RegistroDeSql.cs`) usa otra forma de `LogTo`: filtra por evento (`RelationalEventId.CommandExecuted`) y recibe el evento entero, con el comando, y lee los valores de sus parámetros. Por eso los muestra sin `EnableSensitiveDataLogging`: es código de prueba, con datos inventados, y no se copia a la aplicación. Dónde: `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/SALIDA.md`, paso 4, revisión `883da15`.

#### 5. Preguntas guía

- ¿Qué SQL mandó EF cuando guardé el bacheo, y cuántas órdenes fueron? Respondelo con la salida de EJ-N2.14, no de memoria.
  - *Pista:* «El bacheo», al final de [T-N2.8.3, parte 4](#t-n2-8-3), que lleva a la salida de EJ-N2.14 en [T-N2.7.2](#t-n2-7-2).
- Antes de aprobar una migración o un cambio del caso de uso, ¿qué buscás en el SQL registrado: qué tabla, qué columnas, cuántas idas a la base?
  - *Pista:* el primer bloque de [T-N2.8.3, parte 2](#t-n2-8-3) y «1. `LogTo`, sin los valores» en la parte 4 (paso 12).
- Un compañero sube `EnableSensitiveDataLogging()` sin condición en `AddInfrastructure`: ¿qué le pedís que cambie, y por qué?
  - *Pista:* el segundo bloque de [T-N2.8.3, parte 2](#t-n2-8-3) y el comentario del código de «2. `LogTo` con `EnableSensitiveDataLogging`», en la parte 4.
- ¿Por qué el mensaje del choque de zonas no trae el número, y qué tendrías que hacer para verlo en tu computadora?
  - *Pista:* «4. Los datos tampoco van en los errores (sin base)», en [T-N2.8.3, parte 4](#t-n2-8-3), y el segundo bloque de la parte 2.
- ¿Cuándo no aplica? Cuando lo que querés saber es quién cambió una fila y cuándo: eso es la auditoría de [U-N2.5](#u-n2-5), no el registro. Y cuando el que escribe es QGIS: su SQL no pasa por EF Core.
  - *Pista:* la parte 3 de [T-N2.8.3](#t-n2-8-3) y [T-N2.5.1](#t-n2-5-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `LogTo(Console.WriteLine)` sin filtro: «By default, EF Core simple logging includes every message at `Debug` level or above» (*Simple logging*) | `LogTo(…, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)`: sólo las órdenes |
| `EnableSensitiveDataLogging()` siempre encendido | Sólo en desarrollo, o en una prueba que lo necesita; nunca en producción |
| «El `INSERT` lleva el código del tramo pegado en el SQL» | «El SQL va con parámetros; el valor aparece sólo con datos sensibles activados» |
| `LogTo` en el contexto de producción para «ver qué pasa» | El registro de la aplicación, configurado por categoría en `appsettings.json` |

**Antipatrones.** Concatenar valores en el SQL para «verlos» en el registro; dejar los datos sensibles activados en un entorno compartido; usar el registro como auditoría; filtrar dentro de la función que recibe las líneas en lugar de pasar la categoría a `LogTo` (Microsoft explica que filtrar con las opciones de `LogTo` es más eficiente, *Simple logging*, «Custom filters»).

**Puntos clave.**
- El SQL de EF Core sale como mensajes de la categoría `Microsoft.EntityFrameworkCore.Database.Command`, evento 20101.
- `LogTo` sirve para desarrollar y depurar; en la aplicación, el registro de `Microsoft.Extensions.Logging` llega solo al contexto registrado con `AddDbContext`.
- Por omisión, ni el registro ni los errores muestran valores; `EnableSensitiveDataLogging()` los muestra, sólo en desarrollo.
- Leer el SQL es parte de aprobar una migración o un cambio del caso de uso.

#### 7. Anexo

La configuración del registro, comentada:

```csharp
var opciones = new DbContextOptionsBuilder<TramosDbContext>()
    .UseNpgsql(cadena)
    // ¿A dónde va cada línea? (una lista en una prueba, la consola mientras depurás)
    // ¿Qué categoría hace falta? Database.Command: sólo las órdenes que van a la base
    // ¿Desde qué nivel? Information: cada orden ejecutada
    .LogTo(lineas.Add, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)
    // ¿Estoy en desarrollo, con datos inventados? Sólo entonces, los valores
    .EnableSensitiveDataLogging()
    .Options;
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Destino | ¿Quién lee las líneas, y se pierden al terminar? |
| Categoría | ¿Necesito sólo el SQL (`Database.Command`) o también conexiones y transacciones (`Database`)? |
| Nivel | ¿Alcanza con `Information`, o necesito `Debug` para ver más mensajes? |
| Datos sensibles | ¿Hay datos de personas (el autor de [U-N2.5](#u-n2-5)) o de producción? Si los hay, no se activa |

**Lista de verificación.**
- [ ] El registro filtra por categoría y nivel en las opciones, no dentro de la función que recibe las líneas.
- [ ] `EnableSensitiveDataLogging()` aparece sólo en código de desarrollo o de prueba.
- [ ] El SQL de la migración o del cambio del caso de uso se leyó antes de aprobarlo.
- [ ] Los datos que se registran con valores son inventados.

**Fuentes.**
- Microsoft Learn, [*Simple logging - EF Core*](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/simple-logging), consultada el 2026-12-09.
- Microsoft Learn, [*Collection expressions*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions), consultada el 2026-12-09.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/` (`SALIDA.md`, paso 12, 2026-12-09; revisión `aa7a889`); `Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/SALIDA.md`, paso 4, revisión `883da15`.

<a id="t-n2-8-4"></a>
### T-N2.8.4 Tres estrategias para el esquema

Marca PPS: esencial (sin saber quién manda no se decide entre migrar y regenerar) · Escenarios: E1, E3, E4, E7 · Ejemplos: EJ-N2.19 (AC: construido y corrido el 2026-12-16, con `SALIDA.md`), pasos 1 a 3 y 7; EJ-N2.8 (ver [T-N2.3.1](#t-n2-3-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir quién manda en el esquema, la clase o la base, y a seguir el otro lado cuando cambia: con una migración si manda la clase, y con el *scaffold* regenerado o con la propiedad a mano si manda la base. Y a reconocer la tercera estrategia: la base se lee una vez y desde ahí manda la clase.

**Qué se necesita.** [T-N2.3.1](#t-n2-3-1) (la migración y su instantánea) y [T-N2.8.1](#t-n2-8-1) (la herramienta `dotnet ef`, con su versión fija). [T-N2.8.2](#t-n2-8-2) ayuda y no es requisito: allí está el detalle de qué pierde el *scaffold* al leer la base del caso; aquí la orden se enseña entera. Un término de apoyo, que también define [T-N2.8.2](#t-n2-8-2): una **clase parcial** (`partial class`) es una clase de C# escrita en más de un archivo; el compilador junta las partes.

En [U-N2.3](#u-n2-3) el esquema nació de la clase: cambiaste `Tramo`, generaste la migración y la aplicaste. No es la única manera de trabajar con una base. A veces la base es de otro (un organismo que la administra, un sistema anterior escrito con procedimientos almacenados) y la aplicación la sigue. Otras veces se hereda una base con datos y el equipo pasa a ser su dueño. EF Core tiene una herramienta para cada caso; lo que no tiene es una respuesta sola. Este tema pone las tres estrategias sobre la misma base, la de EJ-N2.19, y deja una tabla para decidir. En el caso de estudio la decisión ya está tomada: manda la clase.

#### 2. Definición

**¿Quién manda en el esquema, la clase o la base?**

**Respuesta: uno de los dos, y hay que decidirlo antes de escribir la primera línea: si manda la clase (el modelo de EF Core), el esquema lo cambian las migraciones; si manda la base, el código se escribe leyéndola con el *scaffold*.**

Resuelve elegir entre dos herramientas que parecen hacer lo mismo. Microsoft lo plantea así: «EF Core provides two primary ways of keeping your EF Core model and database schema in sync. To choose between the two, decide whether your EF Core model or the database schema is the source of truth» ([Microsoft Learn, *Managing Database Schemas*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/)). La **fuente de verdad** es el lado que no se corrige mirando al otro: «If you want your EF Core model to be the source of truth, use Migrations» y «Use Reverse Engineering if you want your database schema to be the source of truth» (misma página). En esta guía se llaman **la clase primero** y **la base primero**.

**Qué no es:** una tercera herramienta para crear tablas. La misma página aparta las de crear y borrar la base desde el modelo: «they are primarily for testing, prototyping, and other scenarios where dropping the database is acceptable». Es `EnsureCreated`, que en un proyecto que versiona el esquema no se usa ([T-N2.3.3](#t-n2-3-3)). Tampoco es una decisión por tabla: dos estrategias sobre las mismas tablas dejan dos fuentes de verdad, y cada lado pisa lo que el otro escribió (abajo, «¿Y si uso las dos?»).

| | La clase primero | La base primero | El camino mixto |
| --- | --- | --- | --- |
| Fuente de verdad | El modelo de EF Core | El esquema de la base | La base, hasta la línea base; después, el modelo |
| Orden | Clase → `migrations add` → leer → `database update` ([U-N2.3](#u-n2-3)) | Cambia la base → `dbcontext scaffold --force` y compilar, o la propiedad a mano | *Scaffold* una vez, dentro del proyecto → primera migración → anotada en la base existente → la clase primero ([T-N2.8.5](#t-n2-8-5)) |
| Qué se pierde | Nada del modelo; lo que EF Core no genera va a mano en la migración | Regenerando: lo que la base no guarda (el objeto de valor, el enum, las reglas: [T-N2.8.2](#t-n2-8-2)) y lo editado en lo generado. A mano: nada avisa del cambio | Lo que el *scaffold* no leyó: falta en la primera migración y una base nueva sale distinta (EJ-N2.19, paso 8) |
| Cuándo conviene | El equipo es dueño del esquema | El esquema es de otro y la aplicación lo sigue | Se hereda una base con datos y el equipo pasa a ser su dueño |
| En el caso | **Sí**: E1 y E4 | Para leer y comparar ([T-N2.8.2](#t-n2-8-2)) | E7, si el organismo entrega una base existente |

**¿Cómo se escribe la orden del *scaffold* para que lo generado se pueda volver a generar sin perder nada?**

**Respuesta: con cuatro piezas: la cadena de conexión fuera del código, `--no-onconfiguring`, `--force` cuando se regenera a sabiendas y lo propio en otra parte de la clase parcial.**

El *scaffold* (ingeniería inversa) «is the process of scaffolding entity type classes and a DbContext class based on a database schema» ([Microsoft Learn, *Reverse Engineering*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/)). En la base primero se escribe **dentro** del proyecto, porque ese código es el modelo; en [T-N2.8.2](#t-n2-8-2) se escribía fuera porque sólo se comparaba. La orden de EJ-N2.19 (paso 2, `SALIDA.md:L191`; las barras invertidas son de esta guía, para leerla):

```bash
dotnet ef dbcontext scaffold "$ConnectionStrings__Tramos" Npgsql.EntityFrameworkCore.PostgreSQL \
  --project src/EJ-N2.19.LineaBase --output-dir Datos/Entidades --context-dir Datos --context TramosContext \
  --namespace LineaBase.Datos --context-namespace LineaBase.Datos --no-onconfiguring
```

Los dos argumentos obligatorios son la cadena y el proveedor: «the connection string to the database, and the EF Core database provider to use» (*Reverse Engineering*). Las cuatro piezas:

1. **La cadena, fuera del código.** La expande el *shell* desde la variable de entorno `ConnectionStrings__Tramos`: la clave no queda escrita en la orden ni en el historial del repositorio. [T-N2.8.2](#t-n2-8-2) usa la forma `"Name=ConnectionStrings:Tramos"`, que lee la configuración de un proyecto con *host*; el proyecto de EJ-N2.19 es de consola, sin *host*, y esa forma no se probó allí: SIN VERIFICAR para consola (`SALIDA.md:L30`).
2. **`--no-onconfiguring`.** Por omisión, «the scaffolder will include the connection string in the scaffolded code, but with a warning», y la opción sirve «to suppress creation of the OnConfiguring method containing the connection string» (*Reverse Engineering*, «Connection strings in the scaffolded code»). Con ella, `grep -c "Password"` sobre `TramosContext.cs` da 0, y `grep -c "#warning"` también (`SALIDA.md:L203`-`L208`). La cadena la pone quien crea el contexto: el programa, y para `dotnet ef`, una fábrica de diseño (`FabricaDeDiseno.cs`, que la lee de la misma variable).
3. **`--force`.** Por omisión, la herramienta no pisa archivos: «The following file(s) already exist… Use the Force flag to overwrite these files», con código de salida 1 (`SALIDA.md:L394`-`L395`). Con `--force` los reescribe enteros.
4. **La clase parcial.** Lo propio va en otro archivo: «Both the DbContext class and the entity classes are generated as partial. This allows introducing additional members and code in a separate file which will not be overridden when scaffolding is run» (*Reverse Engineering*). Para la configuración, el contexto generado llama a `OnModelCreatingPartial(modelBuilder)` al final de `OnModelCreating` y declara ese método parcial (`SALIDA.md:L295`-`L298`): se implementa en otra parte del contexto.

**¿Qué hago cuando cambia la base, si manda la base?**

**Respuesta: una de dos maneras oficiales: regenerar con `--force` todo lo generado, o agregar a mano la propiedad que falta.**

Resuelve que el código siga a la base sin que nadie lo reescriba entero. **Regenerar:** «An alternate approach to scaffolding once is to re-scaffold every time the database changes. This will overwrite any previously scaffolded code, meaning any changes made to entity types or EF configuration in that code will be lost»; por eso, «it is best not to modify it directly, but instead rely on partial classes and methods» (*Reverse Engineering*, «Repeated scaffolding»). **A mano:** «Manually update the entity types and EF configuration when the database changes. For example, if a new column is added to a table, then add a property for the column to the mapped entity type»; su costo es necesitar «a process to make sure that database changes are recorded or detected in some way so that the developer(s) responsible for the code can react» (misma página, «Scaffold once only»). La página nombra además las plantillas T4 para cambiar lo que se genera; esta guía no las usa.

**Qué no es:** una migración. En la base primero nadie corre `migrations add`: la base ya cambió, y lo que se cambia es el código. Si después alguien generara una migración desde ese código, intentaría crear lo que ya existe (el 42P07 de [T-N2.8.5](#t-n2-8-5)).

**¿Y la tercera?**

**Respuesta: depende de a quién se le pregunte. En EF6 había otra, Model First, que EF Core no tiene; en EF Core, la que sirve es el camino mixto: leer la base una vez y pasar a migraciones.**

**Model First** es el antecedente. EF6 ofrecía un diseñador gráfico: «Use Model First to define your model using boxes and lines and then generate a database»; el modelo se guardaba «as XML in a file with the EDMX extension», y con Code First y Database First, para una base nueva o una existente, sumaba «4 different workflows» ([Microsoft Learn, *Creating a Model*](https://learn.microsoft.com/en-us/ef/ef6/modeling/)). EF Core no lo trae ni lo planea: en la tabla de la comparación, *Graphical model editor* y *Model format: EDMX (XML)* figuran con «Yes» para EF6 y «No support planned» para EF Core ([Microsoft Learn, *Compare EF Core & EF6*](https://learn.microsoft.com/en-us/ef/efcore-and-ef6/)). Si en un equipo alguien habla de «la tercera», conviene preguntar si se refiere a ésta.

**El camino mixto** es el que EF Core sí permite. El nombre es de esta guía: Microsoft no se lo pone. Es una de las dos salidas que la página del *scaffold* da después de leer la base una vez: «Switch to using EF Core database migrations, and use the entity types and EF model configuration as the source of truth, using migrations to drive the schema»; desde ahí, «the scaffolded code provides a starting point for code-based mapping going forward» (*Reverse Engineering*, «Scaffold once only»). Su antecedente con nombre es el Code First de EF6 sobre una base existente: «Use Code First to create a code based model that maps to an existing database» (*Creating a Model*). El paso que lo hace posible, la **línea base**, es de [T-N2.8.5](#t-n2-8-5).

**¿Y si uso las dos a la vez?**

**Respuesta: cada lado pisa al otro: regenerar pisa lo que la migración espera del modelo, y una migración pisa lo que la base cambió por su cuenta.**

No hay una cita que lo diga en una línea; se deduce de las dos de arriba. Regenerar con `--force` «will overwrite any previously scaffolded code», incluido lo que una migración había llevado al modelo; y las migraciones son «a way to incrementally update the database schema to keep it in sync with the application's data model» ([Microsoft Learn, *Migrations Overview*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)): parten del modelo, y no saben de la columna que otro agregó en la base. Cambiar de estrategia sí se puede, una vez y a sabiendas: es el camino mixto.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La clase primero: la superficie llega al tramo como una migración (EJ-N2.8, [T-N2.3.1](#t-n2-3-1)). Es la estrategia del caso | C4: la superficie es el dato del contexto C4 |
| E2 · No aplica | El alta del bacheo no cambia el esquema | — |
| E3 | QGIS también escribe en la base. Si un técnico agrega una columna desde ahí, la base cambió sin migración: el tema dice quién manda (la clase) y qué se hace (una migración propia, o una pregunta al equipo), y el *scaffold* sólo lee y compara ([T-N2.8.2](#t-n2-8-2)) | C3: Bloques 1 y 2 |
| E4 | En otra computadora la base se levanta desde cero con las migraciones: sólo es posible si manda la clase | C3: cierre del compromiso |
| E5, E6 · No aplica | Son de las extensiones opcionales, sin esquema propio que decidir | — |
| E7 | Si el organismo entrega una base existente, la primera decisión es quién manda: seguirla (la base primero) o adoptarla (el camino mixto, [T-N2.8.5](#t-n2-8-5)) | C5: con datos parciales la decisión es la misma; las filas no cambian la estrategia |

En C1, con el método tradicional (B) o con SDD (C), las estrategias son las mismas. Con C, la especificación nombra la fuente de verdad como restricción, y una tarea que cambie el esquema por el otro lado no se acepta (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.19, pasos 1 a 3 y 7.** Una base que se hereda, la de quien viene de procedimientos almacenados, pasa por las tres estrategias. Dónde: `Ejemplos/01-Clean/EJ-N2.19-Base-Existente-Y-Linea-Base/` del repositorio de guías (`README.md` y `SALIDA.md`; revisión `c8a6e00`). Corrida del 2026-12-16 con el SDK 10.0.403, EF Core 10.0.12, Npgsql 10.0.3, `dotnet-ef` 10.0.12 del manifiesto y `postgis/postgis:18-3.7`, que arrancó con PostgreSQL 18.7 (`SALIDA.md:L7`-`L9`). La base corre sin puertos publicados y con los datos en memoria, y el SDK en su red; las órdenes para abrir los dos contenedores están en `SALIDA.md:L12`-`L26`. Los datos (rutas `RN9999` y `RN9998`, tres tramos) son ILUSTRATIVOS.

**Paso 1: la base heredada.** `sql/base-existente.sql` crea `rutas` y `tramos` con nombres en minúsculas, la restricción `ck_tramos_superficie`, un índice único, la vista `tramos_por_ruta`, la función `km_de_ruta` y el procedimiento `registrar_tramo`, y carga los tres tramos con `CALL registrar_tramo(…)`. Con `psql`, `\df` muestra las dos rutinas (`SALIDA.md:L103`-`L108`; recortada: sin la columna `Type`, que dice `func` y `proc`, y con los argumentos cortados):

```text
 Schema |      Name       | Result data type |  Argument data types
--------+-----------------+------------------+-----------------------------------------------------------
 public | km_de_ruta      | numeric          | p_ruta character varying
 public | registrar_tramo |                  | IN p_codigo character varying, IN p_ruta character varying, …
```

(Columnas recortadas por esta guía.)

**Paso 2: la base primero.** Antes del *scaffold* va un `dotnet build`: el *scaffold* compila el proyecto, y en la primera corrida, sin restaurar, falló con `NETSDK1004` (`SALIDA.md:L33`). La orden de la parte 2 escribió cuatro archivos: `TramosContext.cs`, `Ruta.cs`, `Tramo.cs` y `TramosPorRutum.cs` (`SALIDA.md:L196`-`L200`). La clase del tramo, tal como la escribió (sin los `using`; `SALIDA.md:L321`-`L338`):

```csharp
namespace LineaBase.Datos;

public partial class Tramo
{
    public int Id { get; set; }

    public string Codigo { get; set; } = null!;

    public string RutaCodigo { get; set; } = null!;

    public decimal KmInicio { get; set; }

    public decimal KmFin { get; set; }

    public string Superficie { get; set; } = null!;

    public virtual Ruta RutaCodigoNavigation { get; set; } = null!;
}
```

Los nombres de la base quedan en la configuración: `ToTable("tramos")`, `HasColumnName("km_inicio")`, `HasName("tramos_pkey")`, los índices con su nombre (`ix_tramos_codigo`) y la clave foránea con `HasConstraintName("tramos_ruta_codigo_fkey")` (`SALIDA.md:L247`-`L277`). La vista salió como una entidad sin clave (`SALIDA.md:L280`-`L284`):

```csharp
modelBuilder.Entity<TramosPorRutum>(entity =>
{
    entity
        .HasNoKey()
        .ToView("tramos_por_ruta");
    // … sus tres columnas, con HasColumnName
});
```

El nombre `TramosPorRutum` lo eligió el *scaffold*, al pasar `tramos_por_ruta` a singular. Que lea vistas lo dice la página: «By default, all tables and views in the database schema are scaffolded into entity types» (*Reverse Engineering*); con Npgsql 10.0.3, medido. Lo que no escribió: `grep -rn "km_de_ruta\|registrar_tramo\|ck_tramos_superficie"` sobre `Datos/` termina con 1, sin una línea (`SALIDA.md:L355`-`L356`). La página dice que el *scaffold* «reads information about tables, columns, constraints, and indexes» y no nombra funciones ni procedimientos; que no lea la restricción `CHECK` es lo medido aquí y en EJ-N2.16 ([T-N2.8.2](#t-n2-8-2)), y la causa queda SIN VERIFICAR.

Lo propio, en `Tramo.Propio.cs`, escrito a mano (`SALIDA.md:L359`-`L365`):

```csharp
namespace LineaBase.Datos;

// La parte propia de la clase parcial: el scaffold escribe Tramo.cs y no toca este archivo.
public partial class Tramo
{
    public string Etiqueta => $"{Codigo}  {RutaCodigo}  km {KmInicio} a {KmFin}  {Superficie}";
}
```

Compila con 0 avisos y el programa lista los tres tramos con el contexto generado (`SALIDA.md:L368`-`L381`).

**Paso 3a: la base cambia, y se regenera.** Quien administra la base suma `ancho_m numeric(4,1)` (`sql/cambio-en-la-base-1.sql`). La misma orden, sin `--force`, se niega y nombra los cuatro archivos (rc 1, `SALIDA.md:L394`-`L395`). Con `--force` termina con 0, y el `diff` contra la copia de antes muestra lo que ganó cada archivo (`SALIDA.md:L409` y `L422`-`L424`):

```text
+    public decimal? AnchoM { get; set; }
…
+            entity.Property(e => e.AnchoM)
+                .HasPrecision(4, 1)
+                .HasColumnName("ancho_m");
```

`Tramo.Propio.cs` sigue en su lugar, el proyecto compila con 0 avisos y lista los tres tramos (`SALIDA.md:L430`-`L451`). Esto cierra lo que [T-N2.8.2](#t-n2-8-2) dejó SIN VERIFICAR en su paso 10: allí el *scaffold* estaba fuera de todo proyecto; aquí, dentro, las dos partes de la clase compilan juntas después de regenerar.

**Paso 3b: la base cambia otra vez, y la propiedad va a mano.** Se suma `observaciones varchar(200)` (`sql/cambio-en-la-base-2.sql`), y esta vez no se regenera: se escriben la propiedad y su columna en `Tramo.cs` (`SALIDA.md:L477`-`L479`):

```csharp
    [Column("observaciones")]
    [StringLength(200)]
    public string? Observaciones { get; set; }
```

Compila con 0 avisos y lista los tres tramos (`SALIDA.md:L485`-`L498`). Lo que el paso muestra por omisión: nada avisó que faltaba la propiedad. Si se olvida, el programa sigue andando y la columna no existe para él; el error se vería recién al leerla o escribirla (`SALIDA.md:L60`). Y la propiedad a mano quedó en un archivo que el *scaffold* reescribe: el próximo `--force` la borraría (deducción de la cita de «Repeated scaffolding»; el ejemplo no lo corrió). Las dos maneras no se mezclan sobre el mismo archivo.

**Paso 7: la clase primero, sobre la misma base.** Después de la línea base ([T-N2.8.5](#t-n2-8-5), pasos 4 a 6), manda la clase. Se agrega `FechaRelevamiento` a `Tramo` y la migración sale del modelo (`SALIDA.md:L748`-`L752`):

```csharp
migrationBuilder.AddColumn<DateOnly>(
    name: "fecha_relevamiento",
    table: "tramos",
    type: "date",
    nullable: true);
```

`database update` la aplica sobre la base heredada, `migrations list` muestra las dos migraciones y siguen los tres tramos (`SALIDA.md:L756`-`L773`). Es el mismo ciclo que EJ-N2.8 corre sobre la base del caso ([T-N2.3.1](#t-n2-3-1)).

**Lo que deja el ejemplo, por estrategia:**

| | Qué se cambió | Con qué orden | Qué lo comprueba |
| --- | --- | --- | --- |
| La base primero, regenerando (3a) | La base (`ancho_m`) | `dbcontext scaffold … --force` | El `diff` de lo generado; `Tramo.Propio.cs` compila |
| La base primero, a mano (3b) | La base (`observaciones`) | Ninguna: la propiedad en `Tramo.cs` | Compila y lista; nada avisa si falta |
| El camino mixto (4 a 6) | Nada: se anota la línea base | `migrations add`, `migrations script` | `migrations list` sin pendientes ([T-N2.8.5](#t-n2-8-5)) |
| La clase primero (7) | La clase (`FechaRelevamiento`) | `migrations add`, `database update` | La migración leída antes de aplicarla |

#### 5. Preguntas guía

- Te entregan una base que también escribe otro sistema, y te piden una aplicación que la lea. ¿Quién manda en el esquema, y qué orden corrés cuando el otro sistema agrega una columna?
  - *Pista:* el primer y el tercer bloque de [T-N2.8.4, parte 2](#t-n2-8-4), y los pasos 3a y 3b de la parte 4.
- Regenerás con `--force` y desaparece un método que habías agregado a `Tramo`. ¿Dónde tendría que haber estado, y qué hace el contexto generado para que la configuración propia también sobreviva?
  - *Pista:* la cuarta pieza de la orden, en el segundo bloque de [T-N2.8.4, parte 2](#t-n2-8-4), y `Tramo.Propio.cs` en el paso 2.
- Agregaste a mano la propiedad de una columna nueva. ¿Qué pasa con ella la próxima vez que alguien regenere, y qué te avisa si te olvidás de agregarla?
  - *Pista:* el paso 3b de [T-N2.8.4, parte 4](#t-n2-8-4) y la cita de «Scaffold once only».
- Alguien del equipo dice que EF Core tiene tres estrategias y que la tercera es dibujar el modelo. ¿Qué le contestás, y cuál es la tercera que sí podés usar?
  - *Pista:* el bloque «¿Y la tercera?» de [T-N2.8.4, parte 2](#t-n2-8-4).
- ¿Cuándo no aplica? En el caso de estudio no hay decisión que tomar: el esquema lo manda la migración ([T-N2.8.2](#t-n2-8-2), «Criterios de calidad»), y el *scaffold* sólo lee y compara. Tampoco aplica `EnsureCreated` como estrategia: es para pruebas y prototipos.
  - *Pista:* la fila «En el caso» de la tabla de [T-N2.8.4, parte 2](#t-n2-8-4) y [T-N2.3.3](#t-n2-3-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Uso las dos a la vez»: migraciones para las tablas nuevas y `scaffold --force` para las que cambia el otro sistema | Una fuente de verdad por base, escrita en el repositorio; si cambia, cambia una vez (el camino mixto) |
| La base primero, con la cadena y la clave escritas en la orden | La cadena desde la variable de entorno y `--no-onconfiguring` (0 `Password` en lo generado) |
| Se edita `Tramo.cs` generado y se regenera con `--force` | Lo propio en `Tramo.Propio.cs`, y la configuración propia en `OnModelCreatingPartial` |
| La propiedad a mano en el archivo generado, y después se regenera | O se regenera siempre, o se sigue a mano siempre, y está dicho cuál |
| «EF Core tiene tres estrategias: Code First, Database First y Model First» | Dos en EF Core (la clase primero y la base primero) más el camino mixto; Model First es de EF6 |

**Antipatrones.** Usar las dos estrategias sobre las mismas tablas; correr `migrations add` sobre un modelo que sigue a una base ajena; regenerar con `--force` sin mirar qué se pisa; tomar `EnsureCreated` por una estrategia; adoptar en el proyecto del caso el código del *scaffold* como modelo (el antipatrón de [T-N2.8.2](#t-n2-8-2) sigue en pie).

**Puntos clave.**
- Antes que la herramienta, se decide la fuente de verdad: la clase o la base.
- La clase primero cambia la base con migraciones; la base primero cambia el código, regenerando con `--force` o a mano.
- En la base primero, lo propio va en otra parte de la clase parcial; lo generado no se edita.
- La tercera que sirve en EF Core es el camino mixto: la base se lee una vez y desde ahí manda la clase ([T-N2.8.5](#t-n2-8-5)). Model First es de EF6.
- En el caso de estudio manda la clase.

#### 7. Anexo

La tabla de decisión es el artefacto del tema; se completa una vez por base, antes de escribir código:

| Campo | Pregunta que lo completa |
| --- | --- |
| Base | ¿Qué base es, quién la creó y quién más escribe en su esquema (otra aplicación, QGIS, un administrador)? |
| Fuente de verdad | ¿La clase o la base? ¿Quién lo decidió, y dónde quedó escrito? |
| Estrategia | ¿La clase primero, la base primero (regenerar o a mano) o el camino mixto? |
| Cuando cambia el otro lado | ¿Qué orden se corre, quién la corre y cómo se entera de que hubo un cambio? |
| Lo que se pierde | ¿Qué no viaja con esta estrategia (lo que la base no guarda, lo editado en lo generado, lo que el *scaffold* no lee)? |
| Comprobación | ¿Con qué se ve que el código y la base coinciden: `has-pending-model-changes`, una comparación del *scaffold*, el `diff` de dos esquemas? |

**Lista de verificación.**
- [ ] La fuente de verdad está escrita en el repositorio (el `README.md` o la especificación).
- [ ] Si manda la base: la orden del *scaffold* lleva la cadena desde el entorno y `--no-onconfiguring`, y lo propio está fuera de los archivos generados.
- [ ] Si manda la base y se sigue a mano: hay un aviso acordado de cada cambio en la base.
- [ ] Si manda la clase: ningún cambio del esquema se hace fuera de una migración.
- [ ] Si se pasó de una a otra: hay una línea base ([T-N2.8.5](#t-n2-8-5)), y desde ella no se vuelve a regenerar.

**Fuentes.**
- Microsoft Learn, [*Managing Database Schemas*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/), consultada el 2026-12-16.
- Microsoft Learn, [*Reverse Engineering - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/), secciones «Repeated scaffolding» y «Scaffold once only», consultada el 2026-12-16.
- Microsoft Learn, [*Migrations Overview*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/), consultada el 2026-12-16.
- Microsoft Learn, [*Creating a Model*](https://learn.microsoft.com/en-us/ef/ef6/modeling/) y [*Compare EF Core & EF6*](https://learn.microsoft.com/en-us/ef/efcore-and-ef6/), consultadas el 2026-12-16.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.19-Base-Existente-Y-Linea-Base/` (`README.md` y `SALIDA.md`, pasos 1 a 3 y 7, 2026-12-16; revisión `c8a6e00`); [T-N2.8.2](#t-n2-8-2), paso 10 y «Criterios de calidad».

<a id="t-n2-8-5"></a>
### T-N2.8.5 De una base existente a migraciones: la línea base

Marca PPS: complementario (el Plan no parte de una base existente) · Escenarios: E7, E4 · Ejemplos: EJ-N2.19 (AC, con `SALIDA.md`; ver [T-N2.8.4](#t-n2-8-4)), pasos 4 a 8

#### 1. Resumen ejecutivo

**Qué se aprende.** A pasar una base que ya existe, con datos, de la base primero a la clase primero sin recrearla: generar la primera migración desde el código del *scaffold*, anotarla en la base existente sin ejecutarla, comprobar que una base nueva sale igual y reponer en la migración lo que el *scaffold* no leyó.

**Qué se necesita.** [T-N2.8.4](#t-n2-8-4) (las tres estrategias y la orden del *scaffold*), [T-N2.3.1](#t-n2-3-1) (la migración y su instantánea) y [T-N2.3.2](#t-n2-3-2) (el historial y el script). [T-N2.8.2](#t-n2-8-2) ayuda y no es requisito. El choque de [T-N2.3.3](#t-n2-3-3), una base con tablas y sin historial, es el punto de partida.

El camino mixto de [T-N2.8.4](#t-n2-8-4) tiene un paso difícil: el primero. La base ya tiene las tablas, y la primera migración las quiere crear. Si la base no se puede tirar (tiene datos, la usan otros), hay que decirle a EF Core que esa migración ya está aplicada, sin correrla. Ese registro es la **línea base**: el punto desde el que manda la clase. El riesgo no está en anotarla, que es una fila; está en anotar una migración que no describe la base entera, porque una base nueva creada con ella saldría distinta y nada lo avisaría. EJ-N2.19 lo provoca y lo corrige.

#### 2. Definición

**¿Por qué falla `database update` sobre la base que ya existe?**

**Respuesta: porque la base tiene las tablas y no tiene el historial: para EF Core la primera migración está pendiente, y al aplicarla intenta crear lo que ya está.**

Es el mismo choque de [T-N2.3.3](#t-n2-3-3), con otra causa: allí las tablas las creó `EnsureCreated`; aquí, otra persona, antes de EF Core. EF Core sabe qué migraciones corrieron por una tabla: «EF Core records all applied migrations in a special history table» ([Microsoft Learn, *Migrations Overview*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)). En la base heredada esa tabla no existe, `migrations list` marca `LineaBase (Pending)` y `database update` termina en `42P07: relation "rutas" already exists`, en el primer `CREATE TABLE` (EJ-N2.19, paso 5, `SALIDA.md:L606` y `L654`). **Qué no es:** un error de la migración. Describe bien el modelo; lo que falta es decirle a la base que ya la tiene.

**¿Cómo se anota la primera migración sin ejecutarla?**

**Respuesta: con la línea base: se crea la tabla del historial y se inserta la fila de la primera migración, sin correr su esquema.**

Resuelve empezar a migrar sin recrear la base. Microsoft lo describe en «Resetting all migrations»: después de generar la migración nueva y su script, «Insert a single row into the migrations history, to record that the first migration has already been applied, since your tables are already there. The insert SQL is the last operation in the SQL script generated above» ([Microsoft Learn, *Managing Migrations*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)). La misma página fija la condición: «existing databases must have the replacement migration recorded without executing schema operations that have already been applied. Test both paths before deployment». La página habla de reiniciar las migraciones, no del *scaffold*; que sirve igual para una base heredada lo mide EJ-N2.19 (pasos 6 y 7).

Hay otra forma oficial, y esta guía no la enseña: vaciar la primera migración. En la página de portar de EF6: «You would then remove all code from the `Up` and `Down` methods of the scaffolded migration. Subsequent migrations will compare to the model when that initial migration was scaffolded» ([Microsoft Learn, *Porting from EF6 to EF Core - Porting a Code-Based Model*](https://learn.microsoft.com/en-us/ef/efcore-and-ef6/porting/port-code)). Con `Up` vacío, `database update` sobre la base existente no choca; pero una base nueva, la de E4, quedaría sin tablas (deducción: la migración vacía no crea nada; no se corrió). Por eso se anota la migración entera: **la línea base** de esta guía es la forma que deja `Up` completo y la anota.

**Qué no es:** `-IgnoreChanges`, la opción de EF6 para lo mismo; en la documentación de EF Core no aparece (búsqueda del 2026-12-16). Tampoco es volver al *scaffold*: desde la línea base el código ya no se regenera, porque manda la clase.

**¿Cómo sé que una base nueva sale igual que la heredada?**

**Respuesta: creando una base vacía con las migraciones y comparando el esquema de las dos, con `pg_dump -s` y `diff`. Es la compuerta del tema: todo lo demás sale en verde con una línea base incompleta.**

Es el «Test both paths before deployment» de la cita: la base existente, anotada, y la nueva, creada desde cero. `migrations list` sin pendientes y `has-pending-model-changes` sin cambios ([T-N2.3.3](#t-n2-3-3)) miran el modelo contra las migraciones, no contra la base: los dos dieron verde en EJ-N2.19 antes de la reposición (paso 6, `SALIDA.md:L710`-`L716`) y otra vez después (paso 8d, `L936`-`L942`). Lo que falta en la base nueva lo muestra sólo la comparación de los dos esquemas (paso 8b).

**¿Cómo vuelve lo que el *scaffold* no leyó?**

**Respuesta: escrito a mano en la primera migración, con `migrationBuilder.Sql`, y deshecho en su `Down`.**

La primera migración describe el modelo, y el modelo es lo que el *scaffold* leyó. Lo que no leyó (en EJ-N2.19, la función, el procedimiento y la restricción `CHECK`; [T-N2.8.4](#t-n2-8-4), paso 2) no está en ella. Y hay algo que sí leyó y tampoco entra: la vista, que el *scaffold* escribió como entidad sin clave con `ToView`. Lo dice la página de tipos de entidad, en «View mapping»: «EF will assume that the referenced view already exists in the database, it will not create it automatically in a migration», y «Mapping to a view will remove the default table mapping» ([Microsoft Learn, *Entity Types*](https://learn.microsoft.com/en-us/ef/core/modeling/entity-types)). Para todo eso, la migración acepta SQL propio: `migrationBuilder.Sql` «can be used to manage any aspect of your database, including: Stored procedures», «Functions», «Triggers» y «Views» (*Managing Migrations*, «Customize migration code»). La pieza que falta en cada base heredada se busca con la compuerta de arriba, no de memoria.

**Qué no es:** una regla para editar migraciones ya aplicadas. En EJ-N2.19 la reposición va en `LineaBase`, que ya está anotada en la base heredada; no la cambia, porque esa base ya tiene los cuatro objetos y la fila, y `migrations list` no se mueve (`SALIDA.md:L63`). Si otra base ya hubiera aplicado `LineaBase` sin la reposición, no la recibiría: en ese caso iría en una migración nueva (deducción; no se corrió).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 a E3 · No aplica | La base del caso nace de migraciones propias: no hay base heredada que anotar | — |
| E4 | La comprobación: con la línea base, otra computadora levanta la base desde cero con `database update`, y el `diff` de los esquemas dice si sale igual | C3: «el sistema levanta desde cero» |
| E5, E6 · No aplica | Son de las extensiones opcionales, sin esquema propio | — |
| E7 | Si el organismo entrega una base existente y el equipo pasa a ser su dueño, la línea base es el paso que permite seguir con migraciones sin recrearla | C5: con datos parciales, la línea base es la misma; los datos no viajan en la migración |

En C1, con B o con C, los pasos son los mismos. Con C, la tarea de la línea base no se da por terminada sin el `diff` vacío entre la base heredada y una nueva (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.19 (ver [T-N2.8.4](#t-n2-8-4)), pasos 4 a 8.** La base `tramos` llega al paso 4 con el código del *scaffold* dentro del proyecto y dos columnas que sumó la base (`ancho_m` y `observaciones`). Dónde: `Ejemplos/01-Clean/EJ-N2.19-Base-Existente-Y-Linea-Base/SALIDA.md`, pasos 4 a 8e (2026-12-16, EF Core 10.0.12, Npgsql 10.0.3, PostgreSQL 18.7; revisión `c8a6e00`). Las tres bases viven en el mismo contenedor: `tramos`, la heredada; `tramos_nueva`, creada desde cero sin la reposición, y `tramos_nueva_2`, con ella (`SALIDA.md:L29`).

**Paso 4: la primera migración.** `dotnet ef migrations add LineaBase --project src/EJ-N2.19.LineaBase --output-dir Migrations` termina con 0 (`SALIDA.md:L501`-`L505`). Su `Up` crea `rutas` y `tramos` con los nombres de la base (`rutas_pkey`, `tramos_ruta_codigo_fkey`, `ix_tramos_codigo`, `ix_tramos_ruta_codigo`) y las dos columnas nuevas (`SALIDA.md:L527`-`L572`). Lo que no tiene: `grep` de `km_de_ruta`, `registrar_tramo`, `tramos_por_ruta`, `ck_tramos_superficie` y `Sql(` termina con 1 (`SALIDA.md:L588`-`L589`). En la instantánea, la vista va con `ToView("tramos_por_ruta")` (`SALIDA.md:L595`).

**Paso 5: la falla provocada.** Contra la base existente (`SALIDA.md:L606`-`L622`, extracto):

```text
20261216164201_LineaBase (Pending)
…
Applying migration '20261216164201_LineaBase'.
Failed executing DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
CREATE TABLE rutas (
    codigo character varying(6) NOT NULL,
    nombre character varying(80) NOT NULL,
    CONSTRAINT rutas_pkey PRIMARY KEY (codigo)
);
Npgsql.PostgresException (0x80004005): 42P07: relation "rutas" already exists
```

El código de salida es 1 (`SALIDA.md:L655`). Antes, `Failed executing DbCommand … FROM "__EFMigrationsHistory"` es EF Core preguntando por la tabla del historial, que todavía no existe; la orden sigue (`SALIDA.md:L64`).

**Paso 6: la línea base.** `dotnet ef migrations script` escribe el SQL completo: primero la tabla del historial, después, en una transacción, el esquema y, al final, la fila (`SALIDA.md:L659`-`L692`). Como dice la página, el `INSERT` es la última orden. De ese script se dejan sólo la tabla del historial y el `INSERT` (`SALIDA.md:L697`-`L703`):

```sql
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261216164201_LineaBase', '10.0.12');
```

El recorte lo hizo un `awk` (la orden entera, en `SALIDA.md:L696`), y el archivo lo aplicó el programa del ejemplo con `dotnet run -- sql`, porque la imagen del SDK no trae `psql` (`SALIDA.md:L31`). Después, `migrations list` da `20261216164201_LineaBase` sin `(Pending)`, `has-pending-model-changes` responde `No changes have been made to the model since the last migration.` y el programa lista los tres tramos (`SALIDA.md:L710`-`L722`). Desde aquí manda la clase: el paso 7 agrega `FechaRelevamiento` con su migración y la aplica sobre la base heredada ([T-N2.8.4](#t-n2-8-4), parte 4).

**Paso 8a y 8b: la falla provocada 2, los dos caminos.** `database update` sobre una base vacía, `tramos_nueva`, aplica las dos migraciones (`SALIDA.md:L776`-`L783`). `pg_dump -s` de las dos bases da 170 líneas contra 132 (`SALIDA.md:L795`-`L796`), y el `diff` termina con 1. Lo que falta en la nueva, en el orden del `diff` (`SALIDA.md:L807`-`L858`, resumido por esta guía):

| Objeto de la base heredada | Por qué falta en la base nueva |
| --- | --- |
| La función `km_de_ruta` | El *scaffold* no la leyó (paso 2) |
| El procedimiento `registrar_tramo` | El *scaffold* no lo leyó (paso 2) |
| La restricción `ck_tramos_superficie` | El *scaffold* no la leyó (paso 2) |
| La vista `tramos_por_ruta` | El *scaffold* la leyó, pero una entidad con `ToView` no entra en la migración (paso 4) |

Nada más: columnas, tipos, índices, claves e historial coinciden (`SALIDA.md:L51`). `pg_dump` 18.7 escribe una línea `\restrict` y otra `\unrestrict` con una clave al azar distinta en cada volcado; el `grep -v` de la orden las saca para que el `diff` compare sólo el esquema (`SALIDA.md:L32`).

**Paso 8c: la reposición.** Al final del `Up` de `LineaBase`, a mano (`SALIDA.md:L876`-`L898`, extracto):

```csharp
// Lo que el scaffold no leyó (paso 8): sin esto, una base creada desde cero sale distinta de la heredada.
migrationBuilder.Sql("""
    ALTER TABLE tramos ADD CONSTRAINT ck_tramos_superficie CHECK (superficie IN ('asfalto', 'ripio', 'tierra'));
    """);

// … CREATE VIEW tramos_por_ruta AS …, igual que en la base heredada

migrationBuilder.Sql("""
    CREATE FUNCTION km_de_ruta(p_ruta varchar) RETURNS numeric
        LANGUAGE sql STABLE
        AS $$ SELECT coalesce(sum(km_fin - km_inicio), 0) FROM tramos WHERE ruta_codigo = p_ruta $$;
    """);

migrationBuilder.Sql("""
    CREATE PROCEDURE registrar_tramo(p_codigo varchar, p_ruta varchar, p_km_inicio numeric, p_km_fin numeric, p_superficie varchar)
        LANGUAGE sql
        AS $$ INSERT INTO tramos (codigo, ruta_codigo, km_inicio, km_fin, superficie) VALUES (p_codigo, p_ruta, p_km_inicio, p_km_fin, p_superficie) $$;
    """);
```

Y al principio del `Down`, en orden inverso, `DROP PROCEDURE`, `DROP FUNCTION` y `DROP VIEW`; la restricción cae con su tabla (`SALIDA.md:L904`-`L906`). El texto de cada objeto es el de `sql/base-existente.sql`. Compila con 0 avisos (`SALIDA.md:L913`-`L920`). Cómo se llaman desde EF Core la función y el procedimiento es de [T-N2.7.6](#t-n2-7-6).

**Paso 8d y 8e: la compuerta, en verde.** Sobre otra base vacía, `tramos_nueva_2`, `database update` aplica las dos migraciones; `has-pending-model-changes` sigue sin cambios y `migrations list` no cambió (`SALIDA.md:L936`-`L952`). El `diff` entre `tramos` y `tramos_nueva_2` queda vacío, con código 0 (`SALIDA.md:L966`-`L967`). Y la prueba de que el procedimiento y la restricción están, no sólo escritos (`SALIDA.md:L969`-`L972`):

```text
$ docker exec ej-n2-19-pg psql -U postgres -d tramos_nueva_2 -c "CALL registrar_tramo('RN99990010', 'RN9999', 10.000, 20.000, 'pavimento')"
ERROR:  new row for relation "tramos" violates check constraint "ck_tramos_superficie"
DETAIL:  Failing row contains (1, RN99990010, RN9999, 10.000, 20.000, pavimento, null, null, null).
CONTEXT:  SQL function "registrar_tramo" statement 1
```

Los avisos `An error occurred using the connection to database 'tramos_nueva'` de los pasos 8a y 8d son EF Core preguntando por una base que todavía no existe; la orden sigue (`SALIDA.md:L64`).

#### 5. Preguntas guía

- Corrés `database update` contra la base que te entregaron y responde 42P07. ¿Qué le falta a la base, y por qué no se arregla borrando la migración?
  - *Pista:* el primer bloque de [T-N2.8.5, parte 2](#t-n2-8-5) y el paso 5 de la parte 4; el mismo error, con otra causa, en [T-N2.3.3](#t-n2-3-3).
- ¿Qué dos órdenes del script de la primera migración se aplican a la base existente, y por qué no las demás?
  - *Pista:* el segundo bloque de [T-N2.8.5, parte 2](#t-n2-8-5) y el paso 6.
- `migrations list` ya no deja nada pendiente y `has-pending-model-changes` no ve cambios. ¿Alcanza para dar por terminada la línea base? ¿Qué podría faltar, y con qué lo ves?
  - *Pista:* el tercer bloque de [T-N2.8.5, parte 2](#t-n2-8-5) y los pasos 8a y 8b.
- El *scaffold* escribió una clase para la vista. ¿Por qué igual faltó en la base nueva, y dónde se repone?
  - *Pista:* el cuarto bloque de [T-N2.8.5, parte 2](#t-n2-8-5) y el paso 8c.
- ¿Cuándo no aplica? Cuando la base nace de tus migraciones, como en el caso de estudio; y cuando la base es de otro y la seguís sin ser su dueño: ahí manda la base ([T-N2.8.4](#t-n2-8-4)). Tampoco cuando la base se puede tirar: con una base vacía, la primera migración corre entera y no hay nada que anotar.
  - *Pista:* la tabla de [T-N2.8.4, parte 2](#t-n2-8-4) y la parte 3 de este tema.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Se anota la línea base y se da por terminada con `migrations list` sin pendientes | Se anota, se crea una base vacía con `database update` y el `diff` de los dos esquemas queda vacío |
| Se vacían `Up` y `Down` de la primera migración, y otra computadora levanta una base sin tablas (deducción de la parte 2; no se corrió) | `Up` entero, anotado en la base existente; una base nueva lo ejecuta todo |
| Se inserta la fila del historial a mano, con un `MigrationId` copiado de memoria | El `INSERT` sale del `migrations script`, con el nombre y la versión que escribió la herramienta |
| La función y el procedimiento de la base heredada se dan por migrados porque la base vieja los tiene | Repuestos en la primera migración con `migrationBuilder.Sql`, con su `DROP` en `Down`, y comprobados en la base nueva |
| Después de la línea base, un cambio de la base se trae con `scaffold --force` | Después de la línea base, todo cambio es una migración: manda la clase |

**Antipatrones.** Anotar la línea base sin comparar los dos esquemas; volver al *scaffold* después de la línea base; dar por migrado lo que sólo existe en la base vieja. En el proyecto del caso sigue en pie el antipatrón de [T-N2.8.2](#t-n2-8-2): aquí lo generado se adopta como modelo una vez, a sabiendas, porque el equipo pasa a ser dueño de la base.

**Puntos clave.**
- La base heredada tiene las tablas y no el historial: la primera migración choca (42P07).
- La línea base anota la primera migración sin ejecutarla: la tabla del historial y una fila, del script de la herramienta.
- La primera migración describe el modelo, no la base: lo que el *scaffold* no leyó, y la vista, faltan.
- La compuerta es el `diff` de los esquemas de la base heredada y de una nueva; lo demás sale en verde con una línea base incompleta.
- Lo que falta vuelve con `migrationBuilder.Sql` en la primera migración, y se deshace en su `Down`.

#### 7. Anexo

**Lista de verificación de la línea base**, en el orden en que se hace:

- [ ] La fuente de verdad pasó a ser la clase, y está escrito ([T-N2.8.4](#t-n2-8-4), parte 7).
- [ ] El *scaffold* está dentro del proyecto, con la cadena desde el entorno y `--no-onconfiguring`, y compila.
- [ ] La primera migración se generó y se leyó: qué tablas, columnas, claves e índices crea, y qué no tiene (funciones, procedimientos, restricciones `CHECK`, vistas, disparadores).
- [ ] Del `migrations script` se aplicaron a la base heredada sólo la tabla del historial y el `INSERT` de la primera migración.
- [ ] `migrations list` no deja nada pendiente y `has-pending-model-changes` no ve cambios.
- [ ] Una base vacía se creó con `database update`, y el `diff` de `pg_dump -s` contra la heredada (sin las líneas `\restrict` y `\unrestrict`) está leído.
- [ ] Lo que faltaba está repuesto en la primera migración con `migrationBuilder.Sql`, con su `DROP` en `Down`, y el `diff` contra otra base vacía da 0.
- [ ] Un caso que use lo repuesto corre en la base nueva (un `CALL`, una consulta a la vista o a la función).

**Fuentes.**
- Microsoft Learn, [*Managing Migrations*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing), secciones «Customize migration code» y «Resetting all migrations», consultada el 2026-12-16.
- Microsoft Learn, [*Migrations Overview*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/), consultada el 2026-12-16.
- Microsoft Learn, [*Porting from EF6 to EF Core - Porting a Code-Based Model*](https://learn.microsoft.com/en-us/ef/efcore-and-ef6/porting/port-code), consultada el 2026-12-16.
- Microsoft Learn, [*Entity Types*](https://learn.microsoft.com/en-us/ef/core/modeling/entity-types), consultada el 2026-12-16.
- Microsoft Learn, [*Reverse Engineering - EF Core*](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/), sección «Scaffold once only», consultada el 2026-12-16.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.19-Base-Existente-Y-Linea-Base/` (`README.md` y `SALIDA.md`, pasos 4 a 8e, 2026-12-16; revisión `c8a6e00`).

<a id="u-n2-4"></a>
## U-N2.4 Catálogo y semilla repetible

Marca PPS: esencial (el «catálogo v1» del compromiso y los «datos iniciales» de una de sus tareas, en el Plan de Trabajo de la PPS)

**Qué es.** Hasta [U-N2.3](#u-n2-3), una base nueva nacía con tablas vacías: para cargar un tramo había que cargar antes, a mano, la zona y la ruta, y nada impedía guardar un bacheo con un estado que el catálogo del caso no tiene. Esta unidad resuelve las dos cosas con la misma herramienta: los valores que toda base necesita desde el primer día (el catálogo v1 y una red mínima) viajan **dentro de una migración**, así que cualquier base que reciba las migraciones queda igual, y aplicarlas otra vez no duplica nada. La base, además, rechaza un valor fuera del catálogo aunque llegue por fuera de la aplicación.

**Para quién.** El practicante que construye la porción del bacheo con catálogo (escenario E2) y el que tiene que levantar el sistema desde cero en otra computadora (E4). El contexto que más pesa es C5, el estado de carga del dato: el catálogo del caso está incompleto a propósito (la naturaleza de dos tipos de activo no se conoce) y la red real todavía no llegó, y eso no tiene que frenar la función. Los escenarios (E1 a E7) y los contextos (C1 a C5) son los del marco de referencia: [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos).

**Qué deja.** Sembrar el catálogo v1 y la red mínima del caso dentro de una migración, leer el SQL que esa migración manda, aplicarla dos veces (con `dotnet ef`, con `MigrateAsync` desde código y con el script) sin que se duplique una fila, y mostrar que la base rechaza un estado del bacheo que no está en el catálogo. Se comprueba con la evaluación de la unidad en el temario, «aplicar dos veces no duplica», reproduciendo los pasos 6, 7, 9 y 13 de EJ-N2.9 contra su `SALIDA.md`, y con el criterio de la porción B del Plan de Trabajo de la PPS: «Bacheo con valores de catálogo, modificación; rechazo de datos inválidos según el diccionario».

**Qué hay que saber antes.**
- [U-N2.3](#u-n2-3) (esta guía, «Evolución versionada del esquema»): qué es una migración, la instantánea y el historial; el script idempotente de [T-N2.3.2](#t-n2-3-2).
- [T-N2.8.1](#t-n2-8-1) (esta guía, «La CLI `dotnet ef`»): `dotnet tool restore` y las órdenes `migrations add`, `migrations script` y `database update`.
- [T-N2.1.4](#t-n2-1-4) (esta guía, «Del diccionario al esquema»): la clave foránea y la restricción de valores (`CK_Tramos_Superficie`) que deja el diccionario.
- [T-N2.7.3](#t-n2-7-3) (esta guía, «Relaciones»): el bacheo y su tramo (EJ-N2.14).
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno, «Contenedores, imágenes, volúmenes»): el ejemplo levanta la base y el SDK en contenedores.
- El catálogo v1 y el conjunto de datos de ejemplo se dan hechos en `Caso-De-Estudio.md` (§5 y §3.1). Ninguna guía enseña a producir el catálogo: es un dato del organismo (`Caso-De-Estudio.md` §7).

**Ejemplo base: EJ-N2.9 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`).** Lo usan las tres secciones; cada una dice qué toma de él.
- **Demuestra** que una base nueva arranca siempre igual: el catálogo v1 (superficie, estado del bacheo y tipos de activo) y una red sintética (dos zonas, tres rutas y dos tramos) entran al modelo con `HasData`, y `dotnet ef` los escribe como `InsertData` dentro de la migración `CatalogoYSemilla`. Aplicar dos veces no duplica nada, por cualquiera de las tres vías. La base rechaza un estado fuera del catálogo con el error 23503 (un código SQLSTATE de PostgreSQL: los de la clase 23 son violaciones de una restricción) y frena el cambio del código de un valor en uso (23001).
- **De dónde viene.** No es un paso de la cadena de código de la guía: es una copia de EJ-N2.7 completo (las dos partes) a la que se suman el bacheo de EJ-N2.14 (`Bacheo`, `EstadoDeBacheo`, `BacheoConfiguration`), las tablas del catálogo, la red de ejemplo y dos migraciones generadas sin editar, `Bacheos` y `CatalogoYSemilla`. La migración `Inicial` es la de EJ-N2.7. Es una rama lateral: su migración `Bacheos` (`20261209095205_Bacheos`) se generó aparte, y no es la de la cadena (EJ-N3.3 trae `20261209054648_Bacheos`). Por eso el ejemplo usa una base propia: una base migrada aquí no sirve para el paso siguiente de la cadena, que sigue creciendo sin el catálogo. Los demás ejemplos de la guía no llevan el catálogo.
- **Precondiciones.** El SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; los paquetes de `Directory.Packages.props` de la raíz (`Microsoft.EntityFrameworkCore` y `Microsoft.EntityFrameworkCore.Relational` 10.0.12, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; `Microsoft.EntityFrameworkCore.Design` 10.0.12 en la WebAPI); `dotnet-ef` 10.0.12 del manifiesto `.config/dotnet-tools.json`; una base `postgis/postgis:18-3.7` y su `psql`. Dos variables de entorno, nunca en el repositorio: `ConnectionStrings__Tramos` (la aplicación y `dotnet ef`) y `ConnectionStrings__TramosPruebas` (las pruebas de la categoría `Base`, que **borran y vuelven a crear** la base que nombra).
- **Resultado esperado.** Sin base, 70 pruebas en verde (45 en Domain, 8 en Application, 15 en Infrastructure y 2 en WebAPI); con base, 81, porque se suman las 11 de la categoría `Base`. La segunda actualización responde «No migrations were applied. The database is already up to date.».
- **Dónde.** `Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/` del repositorio de guías (`README.md` y `SALIDA.md`, pasos 1 a 15); revisión `aa7a889`. Corrida del 2026-12-09 con el SDK 10.0.403 y `postgis/postgis:18-3.7` (PostgreSQL 18 con PostGIS 3.7), digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (`SALIDA.md`, «Qué se corrió»).
- **Cómo se abre.** Los contenedores de la base, del SDK y de `psql`, con sus órdenes completas, están al principio de `SALIDA.md` («Cómo se abren los contenedores»). La base corre sin puertos publicados y con los datos en memoria (`--tmpfs`): al pararla, se borra.

**Temas.** [T-N2.4.1 Semilla dentro de la migración](#t-n2-4-1) · [T-N2.4.2 Catálogo cerrado con código estable](#t-n2-4-2) · [T-N2.4.3 Datos iniciales de la red](#t-n2-4-3)

<a id="t-n2-4-1"></a>
### T-N2.4.1 Semilla dentro de la migración

Marca PPS: esencial · Escenarios: E2, E4 · Ejemplos: EJ-N2.9 (AC, ver el ejemplo base de [U-N2.4](#u-n2-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A poner en una migración los datos que toda base necesita para arrancar, y a comprobar que aplicarla dos veces no los duplica.

**Qué se necesita.** Las migraciones de [U-N2.3](#u-n2-3) y la CLI de [T-N2.8.1](#t-n2-8-1); una base PostgreSQL en un contenedor.

Una base recién migrada tiene las tablas, pero no las filas con las que el sistema trabaja desde el primer día: los valores del catálogo y la red mínima. Si cada uno las carga a mano, cada base queda distinta. La semilla es ese conjunto de filas iniciales, y esta sección la pone dentro de una migración: EF Core la escribe como operaciones de datos (`InsertData`) al generar la migración, y desde ahí viaja por cualquier vía que aplique migraciones. Este ejemplo mide tres: la actualización local, `MigrateAsync` desde código (aquí lo llama una prueba: [U-N2.3](#u-n2-3) saca la migración del arranque del programa, y `src/` no migra) y el script. El *bundle*, la otra vía de [T-N2.3.2](#t-n2-3-2), no se midió con la semilla. Que no se duplique no depende del SQL de los `INSERT`, sino del historial: la migración que ya se aplicó no se vuelve a aplicar.

#### 2. Definición

**¿Cómo arranco una base nueva con lo mínimo para trabajar, siempre igual?**

**Respuesta: con una semilla dentro de la migración: las filas iniciales se declaran en el modelo con `HasData`, la herramienta las escribe como `InsertData` en la migración y viajan con ella a toda base que la reciba.**

Resuelve que dos bases creadas con las mismas migraciones queden con las mismas filas, sin pasos a mano y aunque se aplique con un script en otra computadora. Microsoft lo dice así: «`HasData` changes are converted to `InsertData`, `UpdateData`, and `DeleteData` operations when a migration is scaffolded», y para quien aplica con script: «Use a SQL script when review or DBA execution is required and seed data is represented by migration operations instead» (*Data Seeding - EF Core*). La misma página llama a esta forma «model managed data», datos administrados por el modelo. **Qué no es:** la migración que sólo crea estructura (deja las tablas vacías); ni un script de `INSERT` que alguien corre a mano en su base (no queda en el historial y no llega a las otras bases); y tampoco `UseSeeding` y `UseAsyncSeeding`, el otro mecanismo de EF Core, que corre código al migrar pero que el script no ejecuta: en la tabla de Microsoft, la fila «SQL script executed by an external SQL tool» dice «None». Tampoco son datos de prueba (las pruebas cargan los suyos: [T-N2.4.3](#t-n2-4-3)) ni datos reales del organismo.

**¿Por qué la segunda aplicación no vuelve a insertar las filas, si los `INSERT` no preguntan si la fila existe?**

**Respuesta: porque quien decide qué se aplica es el historial de migraciones de la base: la migración que ya figura en `__EFMigrationsHistory` no se vuelve a correr, con sus `INSERT` adentro.**

Resuelve el «siempre igual» sin escribir SQL condicional. En EJ-N2.9, los `INSERT` de la semilla no llevan `ON CONFLICT` (`SALIDA.md`, «Lo que sirve a quien escribe»): la repetición la impide el historial, por las tres vías. **Qué no es:** un `INSERT` que se salta las filas repetidas; si alguien copia esos `INSERT` y los corre a mano dos veces, la clave primaria los rechaza (deducido de la clave; no se corrió: SIN VERIFICAR).

Un límite que Microsoft declara y que ordena el resto de la unidad: con datos administrados por el modelo, «The primary key value needs to be specified even if it's usually generated by the database», «Previously inserted data will be removed if the primary key is changed in any way», y por eso es «most useful for static data that's not expected to change outside of migrations» (*Data Seeding - EF Core*, «Limitations of model managed data»). El catálogo es justamente eso ([T-N2.4.2](#t-n2-4-2)).

**Criterio de esta guía, y una diferencia con Microsoft.** La misma página recomienda `UseSeeding` y `UseAsyncSeeding` como la forma general de sembrar («the recommended way of seeding the database with initial data when working with EF Core»). La guía usa los datos administrados por el modelo para el catálogo y la red mínima porque son datos fijos con clave conocida y porque el caso aplica migraciones también con script ([T-N2.3.2](#t-n2-3-2)), que no corre `UseSeeding`. Para datos que no cumplen el límite (grandes, que dependen de la base o con claves que genera la base), Microsoft recomienda `UseSeeding`; la guía no lo construye.

Términos de apoyo: **semilla**, el conjunto de filas con las que nace una base; **operación de datos**, la instrucción de una migración que inserta, cambia o borra filas (`InsertData`, `UpdateData`, `DeleteData`), a diferencia de las que cambian la estructura (`CreateTable`, `AddForeignKey`).

```mermaid
flowchart LR
  M["Modelo: HasData"] -->|dotnet ef migrations add| G["Migración CatalogoYSemilla<br/>CreateTable + InsertData"]
  G --> V1["dotnet ef database update"]
  G --> V2["MigrateAsync, desde código (una prueba)"]
  G --> V3["script idempotente con psql"]
  V1 --> H{"¿Está en el historial?"}
  V2 --> H
  V3 --> H
  H -->|no| A["Aplica: crea y siembra"]
  H -->|sí| N["No aplica nada"]
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta de un tramo encuentra la ruta ya cargada en una base nueva, sin pasos previos ([T-N2.4.3](#t-n2-4-3)) | C4: la superficie del tramo se elige entre las filas sembradas |
| E2 | El bacheo nace con un estado que ya está en la base, porque la migración sembró el catálogo ([T-N2.4.2](#t-n2-4-2)) | C5: el catálogo puede llegar incompleto (la naturaleza de dos tipos de activo no se conoce, SIN VERIFICAR en el caso, y se guarda nula) y la semilla igual sirve |
| E3 | QGIS escribe sobre tablas que ya tienen el catálogo: la base rechaza lo que no está ([T-N2.4.2](#t-n2-4-2)). QGIS no siembra | C3: QGIS entra con los Bloques 1 y 2 |
| E4 | En otra computadora, la base nace vacía y queda igual que la de desarrollo con sólo aplicar las migraciones, también con el script (`SALIDA.md`, paso 13) | C3: en el compromiso, la base de la demostración desde cero; la integración que lo muestra entera es EJ-N2.I ([T-N2.6.2](#t-n2-6-2), parte 4) |
| E5, E6, E7 | No aplica: la captura sin conexión, la revisión en oficina y el paso del problema a las tareas no crean bases | — |

En C1, con el desarrollo tradicional (B), el practicante transcribe el catálogo de la tarea 2 a `HasData` y lo verifica aplicando dos veces; con SDD (C), el catálogo está en la especificación y la tarea pide como evidencia la segunda aplicación sin cambios (metodología de la unidad en el temario).

#### 4. Ejemplos concretos

**EJ-N2.9 (AC; ver el ejemplo base de [U-N2.4](#u-n2-4)).** De él, esta sección usa el contexto, la migración generada y las tres vías de aplicación (pasos 3 a 9 y 13 de `SALIDA.md`).

El contexto, escrito a mano (`src/EJ-N2.9.Tramos.Infrastructure/Persistence/TramosDbContext.cs`). Suma a EJ-N2.7 el bacheo, las tres tablas del catálogo y la llamada a la red de ejemplo:

```csharp
using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Catalogos;
using Tramos.Infrastructure.Persistence.Semilla;

namespace Tramos.Infrastructure.Persistence;

/// <summary>
/// El contexto de EF Core: las entidades del diccionario (zona, ruta, tramo y bacheo), las tablas del catálogo v1
/// y dónde se lee su configuración.
/// No dice con qué base trabaja: eso lo decide quien lo registra (las opciones que recibe).
/// </summary>
public class TramosDbContext : DbContext
{
    public TramosDbContext(DbContextOptions<TramosDbContext> options) : base(options) { }

    public DbSet<Zona> Zonas => Set<Zona>();

    public DbSet<Ruta> Rutas => Set<Ruta>();

    public DbSet<Tramo> Tramos => Set<Tramo>();

    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    // El catálogo v1: tablas de sólo lectura para la aplicación. Sus filas las carga la migración.
    public DbSet<ValorDeSuperficie> Superficies => Set<ValorDeSuperficie>();

    public DbSet<ValorDeEstadoDeBacheo> EstadosDeBacheo => Set<ValorDeEstadoDeBacheo>();

    public DbSet<TipoDeActivo> TiposDeActivo => Set<TipoDeActivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Lee todas las clases IEntityTypeConfiguration<T> de este proyecto (carpeta Configurations).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TramosDbContext).Assembly);

        // Los datos iniciales de la red (zonas, rutas y tramos sintéticos). El catálogo se siembra en sus
        // propias configuraciones (carpeta Catalogos).
        RedDeEjemplo.Sembrar(modelBuilder);
    }
}
```

Las filas del catálogo y la red, con su `HasData`, están en [T-N2.4.2](#t-n2-4-2) y [T-N2.4.3](#t-n2-4-3). Con todo escrito, la migración se genera como cualquier otra ([T-N2.8.1](#t-n2-8-1)); `dotnet ef` necesita antes un `dotnet build`:

```bash
dotnet ef migrations add CatalogoYSemilla --project src/EJ-N2.9.Tramos.Infrastructure \
  --startup-project src/EJ-N2.9.Tramos.WebAPI --output-dir Persistence/Migrations
dotnet ef migrations has-pending-model-changes --project src/EJ-N2.9.Tramos.Infrastructure \
  --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
```

Que el modelo no quedó con cambios sin migrar lo comprueba la prueba `El_modelo_no_tiene_cambios_sin_migrar` (Passed, paso 3). La migración generada no se copia aquí: está en `src/EJ-N2.9.Tramos.Infrastructure/Persistence/Migrations/`, sin editar. Una prueba sin base lee sus operaciones (paso 3):

```text
 CreateTable  EstadosDeBacheo
 CreateTable  Superficies
 CreateTable  TiposDeActivo
 InsertData   EstadosDeBacheo: 2 filas
 InsertData   Superficies: 2 filas
 InsertData   TiposDeActivo: 6 filas
 InsertData   Zonas: 2 filas
 InsertData   Rutas: 3 filas
 InsertData   Tramos: 2 filas
 CreateIndexOperation
 CreateIndexOperation
 AddForeignKey FK_Bacheos_EstadosDeBacheo_Estado
 AddForeignKey FK_Tramos_Superficies_Superficie
```

**Leer antes de aplicar** ([T-N2.3.1](#t-n2-3-1)): `dotnet ef migrations script Bacheos CatalogoYSemilla …` muestra el SQL entre las dos migraciones (paso 5). Fragmento; completo en `SALIDA.md`:

```text
START TRANSACTION;
CREATE TABLE "EstadosDeBacheo" (
    "Codigo" integer NOT NULL,
    "Nombre" character varying(40) NOT NULL,
    "Descripcion" character varying(100) NOT NULL,
    CONSTRAINT "PK_EstadosDeBacheo" PRIMARY KEY ("Codigo")
);
…
INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
VALUES (1, 'Registrado, sin reparar', 'Detectado');
INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
VALUES (2, 'Registrado como reparado', 'Reparado');
…
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209095214_CatalogoYSemilla', '10.0.12');

COMMIT;
```

Las filas van con la clave escrita (`Codigo` 1 y 2) y todo dentro de una transacción, que termina anotando la migración en el historial.

**Aplicar dos veces, por las tres vías.**
- **Actualización local.** La primera `dotnet ef database update` crea la base `tramos` y aplica `Inicial`, `Bacheos` y `CatalogoYSemilla` (paso 6). La segunda lee el historial y responde «No migrations were applied. The database is already up to date.» (paso 7).
- **Desde código** (`MigrateAsync`; aquí lo llama una prueba, no el arranque de la aplicación). La prueba `Aplicar_dos_veces_no_duplica_el_catalogo_ni_la_red` migra una base vacía, cuenta las filas, migra otra vez y vuelve a contar (paso 9). Las dos veces: «Superficies 2, EstadosDeBacheo 2, TiposDeActivo 6, Zonas 2, Rutas 3, Tramos 2, Bacheos 0»; el registro del SQL de la segunda vez muestra sólo órdenes sobre el historial (`CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory"`, `LOCK TABLE …` y `SELECT "MigrationId" …`): ningún `INSERT` ni tabla del caso.
- **Script idempotente** ([T-N2.3.2](#t-n2-3-2)). `dotnet ef migrations script --idempotent --output idempotente.sql` produce 20 `INSERT INTO`: 17 son de la semilla, uno por fila, y 3 son del historial, uno por migración (paso 8). Cada bloque pregunta por su propia migración en el historial; los de la semilla, por `CatalogoYSemilla`: `IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095214_CatalogoYSemilla')`. Aplicado dos veces con `psql` sobre una base nueva, deja los mismos conteos (2, 2, 6, 2, 3, 2 y 3 migraciones); la segunda vez sólo responde `NOTICE:  relation "__EFMigrationsHistory" already exists, skipping` (paso 13).

**Cómo se corre** (los pasos 6, 7, 9 y 13 que pide «Qué deja», con las órdenes de `SALIDA.md`: «Qué se corrió» y la línea `$` de cada paso). Los tres contenedores, desde la raíz del repositorio de guías; la base deja los datos en memoria (se borran al pararla), y el usuario y la clave son ILUSTRATIVOS (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-9-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-9-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# psql, con la misma imagen de la base, en su red (paso 13)
docker run --rm -it --network container:ej-n2-9-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e PGPASSWORD=guias postgis/postgis:18-3.7 bash

# al terminar
docker stop ej-n2-9-pg
```

En el contenedor del SDK, en la carpeta del ejemplo:

```bash
dotnet tool restore
dotnet build EJ-N2.9-Catalogo-Y-Semilla.slnx
# pasos 6 y 7: la misma orden, dos veces
dotnet ef database update --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
dotnet ef database update --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
# paso 8: el script que aplica el paso 13
dotnet ef migrations script --idempotent --output idempotente.sql --project src/EJ-N2.9.Tramos.Infrastructure \
  --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
# paso 9: las pruebas con base, con su salida
dotnet test tests/EJ-N2.9.Tramos.Infrastructure.Tests/EJ-N2.9.Tramos.Infrastructure.Tests.csproj --no-build \
  --filter "Category=Base" --logger "console;verbosity=detailed"
```

En el contenedor de `psql` (paso 13): una base nueva, el script dos veces y el conteo después de cada una:

```bash
psql -h localhost -U postgres -c "CREATE DATABASE tramos_script"
psql -h localhost -U postgres -d tramos_script -v ON_ERROR_STOP=1 -q -f idempotente.sql
psql -h localhost -U postgres -d tramos_script -c 'SELECT (SELECT count(*) FROM "Superficies") AS superficies, (SELECT count(*) FROM "EstadosDeBacheo") AS estados, (SELECT count(*) FROM "TiposDeActivo") AS tipos, (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas, (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones'
psql -h localhost -U postgres -d tramos_script -v ON_ERROR_STOP=1 -q -f idempotente.sql
psql -h localhost -U postgres -d tramos_script -c 'SELECT (SELECT count(*) FROM "Superficies") AS superficies, (SELECT count(*) FROM "EstadosDeBacheo") AS estados, (SELECT count(*) FROM "TiposDeActivo") AS tipos, (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas, (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones'
```

El ejemplo no usa `UseSeeding` ni `UseAsyncSeeding`, y no midió qué hacen con el script: lo que se afirma de ellos sale de la documentación de Microsoft, no de una corrida.

#### 5. Preguntas guía

- ¿Qué pasa si aplico dos veces las migraciones con la semilla? ¿Y si alguien borra la fila de `CatalogoYSemilla` del historial y vuelve a aplicar? (No se corrió; razoná con el `CREATE TABLE` de la misma migración.)
  - *Pista:* «Aplicar dos veces, por las tres vías», en [T-N2.4.1, parte 4](#t-n2-4-1), y el segundo bloque de la parte 2 (quién decide qué se aplica). Lo de la fila borrada del historial no se corrió: se razona con el SQL de «Leer antes de aplicar».
- ¿Por qué la semilla no va en `UseSeeding` si aplico con script?
  - *Pista:* «Criterio de esta guía, y una diferencia con Microsoft», en [T-N2.4.1, parte 2](#t-n2-4-1), y el script idempotente de la parte 4.
- En una revisión llega una migración con un `InsertData` de 5.000 filas de tramos reales. ¿Qué límite de los datos administrados por el modelo pesa, y dónde quedan esas filas además de la migración?
  - *Pista:* el límite de Microsoft que cierra el segundo bloque de [T-N2.4.1, parte 2](#t-n2-4-1); qué guarda la instantánea, en [T-N2.3.1](#t-n2-3-1).
- Corregiste a mano, en la base, la descripción de un valor sembrado. ¿Qué hace la próxima migración con esa fila?
  - *Pista:* el mismo límite de [T-N2.4.1, parte 2](#t-n2-4-1), y «Contraste: cambiar la descripción» en [T-N2.4.2, parte 4](#t-n2-4-2) (paso 11).
- ¿Cuándo no aplica? Cuando los datos dependen de la base o los genera ella, cambian fuera de las migraciones o son de prueba. Tampoco para usuarios y roles: Microsoft pone «ASP.NET Core Identity roles and users creation» entre los casos de `UseSeeding`. Para salir de los límites de `HasData`, Microsoft da dos caminos: `UseSeeding`, o agregar a mano las operaciones de datos a la migración («Manual migration customization»), que son «appropriate when the values and keys are fixed when the migration is written». El sistema de identidad se trata en [T-N3.3.3](Arquitectura-NET-Clean-3-API.md#t-n3-3-3); cómo se crea el primer administrador no lo resuelve esta unidad.
  - *Pista:* «Criterio de esta guía, y una diferencia con Microsoft», en [T-N2.4.1, parte 2](#t-n2-4-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un `INSERT` a mano en la base de desarrollo, «porque faltaba el catálogo» | Las filas en `HasData`, una migración generada y leída, y la base nueva que queda igual a la de cualquier compañero |
| La semilla en código que corre al arrancar la aplicación (Microsoft: «The seeding code should not be part of the normal app execution») | La semilla en la migración: viaja también con el script, que revisa y aplica otra persona |
| «Es idempotente porque probé una vez» | Aplicada dos veces por cada vía que usa el proyecto, con los conteos antes y después (pasos 9 y 13) |
| Claves generadas al azar en cada compilación | La clave escrita a mano y estable ([T-N2.4.3](#t-n2-4-3), los `Guid` de los tramos) |
| Cambiar `HasData` y esperar que `MigrateAsync` lo note | Cambiar `HasData` y generar una migración nueva: «Calling `Migrate` doesn't independently inspect the current `HasData` configuration» (Microsoft) |

**Antipatrones.** Agregar a mano, en la migración generada, filas del catálogo o de la red que no están en `HasData`: es criterio de esta guía, porque esas filas tienen un lugar en el modelo y la próxima migración no las conoce. Microsoft sí lo admite como salida a los límites de `HasData` («One way of working around some of the limitations of `HasData` is to manually add these calls or custom operations to the migration instead»), con valores y claves fijos; la guía no lo usa. Sembrar datos de prueba en la migración; corregir los valores sembrados directamente en la base.

**Lo que esta sección no detecta.** Que los valores sembrados sean los correctos: eso lo decide el organismo, y los del caso son ILUSTRATIVOS (`Caso-De-Estudio.md` §5.2).

**Puntos clave.**
- La semilla es el conjunto de filas con las que nace toda base; va en la migración para viajar por cualquier vía que aplique migraciones, también el script.
- `HasData` en el modelo → `InsertData` en la migración generada.
- No se duplica por el historial, no por el SQL: los `INSERT` no llevan `ON CONFLICT`.
- Sirve para datos fijos con clave conocida; para lo demás, Microsoft recomienda `UseSeeding`, que el script no corre.

#### 7. Anexo

La semilla no tiene plantilla propia: es código del modelo. Lo que se comenta es la revisión de una migración con datos, campo por campo:

| Qué se revisa | Pregunta que lo completa |
| --- | --- |
| La tabla de cada `InsertData` | ¿Es un dato fijo que toda base necesita, o es un dato de prueba o del organismo que no debería viajar? |
| La clave de cada fila | ¿Está escrita a mano y es estable entre compilaciones? |
| El orden | ¿Se crean las tablas antes de sembrarlas, y las filas de las que dependen otras, antes? |
| El tamaño | ¿Cuántas filas son? ¿Entran en la migración y en la instantánea sin volverlas inmanejables? |
| La vía de aplicación | ¿Alguna base la recibe por script? Entonces nada de la semilla puede depender de código que corre al migrar |
| La prueba | ¿Se aplicó dos veces y los conteos no cambiaron? |

**Lista de verificación.**
- [ ] `dotnet ef migrations has-pending-model-changes` no encuentra cambios después de generar la migración.
- [ ] Leí el SQL de la migración con `dotnet ef migrations script <anterior> <nueva>`.
- [ ] Apliqué dos veces con cada vía del proyecto y los conteos no cambiaron.
- [ ] Ninguna fila sembrada tiene una clave que genere la base.

**Fuentes.**
- Microsoft Learn, [*Data Seeding - EF Core*](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding) (`updated_at` 2026-08-11), consultada el 2026-12-09.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/` (`SALIDA.md`, 2026-12-09; revisión `aa7a889`) y `01-Marco-De-Referencia/Caso-De-Estudio.md` (versión 0.2.0).

<a id="t-n2-4-2"></a>
### T-N2.4.2 Catálogo cerrado con código estable

Marca PPS: esencial · Escenarios: E2, E4 · Ejemplos: EJ-N2.9 (AC, ver el ejemplo base de [U-N2.4](#u-n2-4)); EJ-N2.15 (AC, fila 10 del anexo de mapeos, como contraste)

#### 1. Resumen ejecutivo

**Qué se aprende.** A guardar un valor de catálogo por su código, a dejar en la base la lista cerrada de valores con su nombre, y a hacer que la base rechace lo que no está en la lista, venga de donde venga.

**Qué se necesita.** La semilla de [T-N2.4.1](#t-n2-4-1); la clave foránea y la restricción de valores de [T-N2.1.4](#t-n2-1-4); el bacheo de [T-N2.7.3](#t-n2-7-3).

El bacheo del caso nace detectado y puede pasar a reparado; el diccionario no admite otro estado (`Caso-De-Estudio.md` §4.4). Hasta esta unidad, eso lo cuidaba sólo el dominio: un programa que escribe directo en la base, como QGIS, podía guardar un 9. Un catálogo es una lista cerrada de valores, cada uno con un código que no cambia aunque cambie su nombre (`Caso-De-Estudio.md` §5). Esta sección lo lleva a la base: una tabla por catálogo, sembrada con los valores del `enum` del dominio, y una clave foránea desde la columna que lo usa. Muestra también por qué el código es «estable»: cambiarlo no es renombrar el valor, y la base lo frena.

#### 2. Definición

**¿Qué valores puede tomar el estado de un bacheo, y quién impide los demás?**

**Respuesta: los de un catálogo cerrado (`Detectado` = 1 y `Reparado` = 2): una tabla de la base con un código estable por valor, a la que apunta una clave foránea, de modo que la base rechaza cualquier otro, también si llega por fuera de la aplicación.**

Resuelve que E2 tome valores válidos y la base rechace los demás, que es lo que pide la porción B del Plan de Trabajo de la PPS: «Bacheo con valores de catálogo, modificación; rechazo de datos inválidos según el diccionario». En EJ-N2.9, un estado 9 escrito por SQL, sin pasar por la aplicación, lo rechaza la base con **23503** (`FK_Bacheos_EstadosDeBacheo_Estado`), y el estado 1 entra (`SALIDA.md`, paso 9). 23503 es `foreign_key_violation` en la tabla de códigos de error de PostgreSQL 18. **Qué no es:** la validación de la pantalla o del dominio, que sólo cuida lo que pasa por la aplicación (el `Enum.IsDefined` de [U-N1.0](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0)); y tampoco el catálogo definitivo: los valores del caso son ILUSTRATIVOS hasta que el organismo dé los suyos (`Caso-De-Estudio.md` §5.2).

La clave foránea, en palabras de PostgreSQL: «A foreign key constraint specifies that the values in a column (or a group of columns) must match the values appearing in some row of another table» (*Constraints*, «Foreign Keys»). Aquí la otra tabla es el catálogo. En el código, el bacheo **no** navega hacia su fila de catálogo: `HasOne<ValorDeEstadoDeBacheo>().WithMany()` no tiene propiedad en ninguna de las dos clases. La columna sigue guardando un código; la clave foránea sólo le pone la condición. Por eso el estado sigue siendo un valor, no una relación entre entidades como la de [T-N2.7.3](#t-n2-7-3).

**Si el número que identifica un valor es la clave de su fila, ¿qué pasa al cambiarlo?**

**Respuesta: no se renombra: EF Core genera un `DeleteData` del código viejo y un `InsertData` del nuevo, sin tocar las filas que lo usan, y la clave foránea frena la migración si el valor está en uso.**

Resuelve por qué el código tiene que ser estable y el nombre puede cambiar. Medido en EJ-N2.9: cambiar `Detectado = 1` por `Detectado = 3` en el `enum` genera exactamente eso, y aplicada sobre una base con un bacheo en estado 1, la base la rechaza con **23001** («violates RESTRICT setting of foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado"») y la migración queda pendiente (paso 10). 23001 es `restrict_violation`, no 23503, porque la clave foránea se declaró con `ON DELETE RESTRICT`, que según PostgreSQL «prevents deletion of a referenced row». Cambiar sólo la descripción del valor 2 genera un único `UpdateData` (paso 11). Coincide con lo que Microsoft declara de los datos administrados por el modelo: «Previously inserted data will be removed if the primary key is changed in any way». **Qué no es:** un cambio de la descripción, que sí es un `UpdateData` (paso 11); ni un cambio que la herramienta prohíba: la genera sin error, y sólo avisa «An operation was scaffolded that may result in the loss of data» (el mismo aviso sale con la descripción, paso 11).

En este ejemplo, el nombre tampoco es libre: sale del `enum` (`Nombre = e.ToString()`). Renombrar «Reparado» es renombrar el miembro del `enum`, y eso cambia el dominio y la palabra de la API (`Caso-De-Estudio.md` §5.2, «Palabra en la API»), además de la fila. La migración que sale de renombrarlo (`Reparado` por `Bacheado`) es un solo `UpdateData` sobre la columna `Nombre` de la fila 2, con el mismo aviso «may result in the loss of data», y su `Down` vuelve a `Reparado` (paso 15).

Términos de apoyo: **catálogo cerrado**, lista de valores fuera de la cual el dato se rechaza; **código estable**, la clave del valor, que no cambia aunque cambie su nombre; **SQLSTATE**, el código con que PostgreSQL informa un error: la clase 23 es «Integrity Constraint Violation» (*PostgreSQL Error Codes*), y de ella son 23503, 23514 y 23001.

**Dos maneras de cerrar la lista en la base, y por qué el ejemplo tiene las dos en la superficie.** La superficie del tramo ya estaba cerrada desde [T-N2.1.4](#t-n2-1-4) con una restricción de valores, `CK_Tramos_Superficie: "Superficie" IN (1, 2)`. EJ-N2.9 le suma la clave foránea a la tabla `Superficies` y deja la restricción. Con una superficie 9 escrita por SQL, en esta corrida respondió la restricción, **23514** (`check_violation`), antes que la clave foránea (paso 9). La restricción cierra la lista; la tabla, además, guarda el nombre de cada valor, que puede leer quien mira la base desde afuera (QGIS o una consulta a mano). Dejar las dos es criterio de este ejemplo: la restricción venía de `Inicial` y quitarla habría sido otra migración.

**El contraste: guardar el texto en vez del código.** La fila 10 del [anexo de mapeos](Anexo-Mapeos-EF-Core.md#anexo-mapeos) ([`Anexo-Mapeos-EF-Core.md`](Anexo-Mapeos-EF-Core.md#anexo-mapeos)) guarda el estado del bacheo como texto, con `HasConversion<string>()`: la base tiene `Reparado` y no un número (EJ-N2.15). Se lee mejor desde afuera, pero el texto es el nombre: cambiarlo obliga a cambiar cada fila. El caso guarda el código del catálogo, como dice `Caso-De-Estudio.md` §5.2: «Sus códigos son los que guardan los ejemplos, y cambiarlos cambia la migración».

```mermaid
flowchart LR
  D["Dominio: enum EstadoDeBacheo<br/>Detectado = 1, Reparado = 2"] -->|HasData| T["Tabla EstadosDeBacheo<br/>Codigo · Nombre · Descripcion"]
  B["Tabla Bacheos<br/>columna Estado"] -->|FK, RESTRICT| T
  Q["SQL o QGIS: Estado = 9"] -.->|23503| B
  C["Cambiar el código 1 por 3"] -.->|DeleteData 1: 23001| T
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La superficie del tramo queda cerrada dos veces en la base: restricción (23514) y tabla con nombres | C4: la superficie es el dato del contexto C4 |
| E2 | El estado del bacheo sólo toma valores del catálogo, también por SQL (23503). Es el «rechazo de datos inválidos» de la porción B | C5: en el catálogo de tipos de activo, la naturaleza de dos tipos no se conoce (alcantarilla y defensa: SIN VERIFICAR en el caso), y la tabla la guarda nula (columna opcional) sin inventar un valor |
| E3 | Lo que escribe QGIS cumple el catálogo porque la regla vive en la tabla, no en la aplicación | C3: QGIS entra con los Bloques 1 y 2 |
| E4 | En otra computadora, el catálogo y su clave foránea llegan con las migraciones, sin pasos a mano | — |
| E5, E6, E7 | No aplica: la captura sin conexión, la revisión en oficina y el paso del problema a las tareas no cambian dónde vive el catálogo | — |

En C1 no hay diferencia de arquitectura entre B y C; con C, la especificación nombra el catálogo y la tarea pide como evidencia el rechazo del valor fuera de la lista (metodología de la unidad en el temario).

#### 4. Ejemplos concretos

**EJ-N2.9 (AC; ver el ejemplo base de [U-N2.4](#u-n2-4)).** De él, esta sección usa las tablas del catálogo, las dos claves foráneas y las fallas provocadas (pasos 9, 10, 11 y 14 de `SALIDA.md`).

El catálogo de estado, en Domain (`src/EJ-N2.9.Tramos.Domain/EstadoDeBacheo.cs`), igual al de EJ-N2.14:

```csharp
namespace Tramos.Domain;

/// <summary>
/// El estado de un bacheo: el catálogo de estado del caso de estudio. Valores ILUSTRATIVOS: el organismo
/// todavía no dio los suyos.
/// </summary>
public enum EstadoDeBacheo
{
    // Empieza en 1, como Superficie: el 0 quiere decir «nadie lo eligió».
    Detectado = 1,
    Reparado = 2,
}
```

Las filas del catálogo, en Infrastructure (`src/EJ-N2.9.Tramos.Infrastructure/Persistence/Catalogos/ValoresDeCatalogo.cs`). No son entidades del dominio: el dominio sigue usando sus `enum`.

```csharp
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Catalogos;

// Las filas de las tablas de catálogo. No son entidades del dominio: el dominio sigue usando sus enum
// (Superficie, EstadoDeBacheo). Estas clases existen para que la base tenga la lista cerrada de valores,
// con un nombre legible para quien la mire desde afuera (QGIS, una consulta a mano), y para que una clave
// foránea rechace lo que no está en la lista.
//
// El código es la clave y no cambia; el nombre y la descripción sí pueden cambiar.
// Valores del catálogo v1 del caso de estudio: ILUSTRATIVOS, el organismo todavía no dio los suyos.

/// <summary>Una fila del catálogo de superficie del tramo (tabla «Superficies»).</summary>
public class ValorDeSuperficie
{
    public Superficie Codigo { get; init; }

    public string Nombre { get; init; } = "";

    public string Descripcion { get; init; } = "";
}

/// <summary>Una fila del catálogo de estado del bacheo (tabla «EstadosDeBacheo»).</summary>
public class ValorDeEstadoDeBacheo
{
    public EstadoDeBacheo Codigo { get; init; }

    public string Nombre { get; init; } = "";

    public string Descripcion { get; init; } = "";
}

/// <summary>
/// Una fila del catálogo de tipos de activo (tabla «TiposDeActivo»). Ninguna tabla la referencia todavía:
/// el bacheo es el único tipo con tabla propia, y los demás llegan en etapas posteriores.
/// </summary>
public class TipoDeActivo
{
    public int Codigo { get; init; }

    public string Nombre { get; init; } = "";

    /// <summary>«Puntual» o «Lineal». Nulo si el catálogo todavía no la fija (alcantarilla y defensa).</summary>
    public string? Naturaleza { get; init; }
}
```

Las tres tablas y su semilla (`src/EJ-N2.9.Tramos.Infrastructure/Persistence/Catalogos/CatalogoConfiguration.cs`). Las filas de superficie y estado salen del `enum`; las de tipos de activo, de la tabla de `Caso-De-Estudio.md` §5.1:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Catalogos;

// Las tres tablas del catálogo v1 y sus filas. HasData pone las filas en el modelo: al generar la migración,
// EF Core las escribe como operaciones de datos (InsertData), y desde ahí viajan con la migración por
// cualquier vía (dotnet ef database update, MigrateAsync o el script SQL).
//
// La clave se fija a mano (ValueGeneratedNever): HasData la exige aunque la base pudiera generarla.

/// <summary>Catálogo de superficie: una fila por cada valor del enum Superficie del dominio.</summary>
public class ValorDeSuperficieConfiguration : IEntityTypeConfiguration<ValorDeSuperficie>
{
    public void Configure(EntityTypeBuilder<ValorDeSuperficie> builder)
    {
        builder.ToTable("Superficies");
        builder.HasKey(v => v.Codigo);
        builder.Property(v => v.Codigo).ValueGeneratedNever();
        builder.Property(v => v.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(v => v.Descripcion).IsRequired().HasMaxLength(100);

        // Las filas salen del enum: si el dominio suma un valor, la próxima migración suma su fila.
        builder.HasData(Enum.GetValues<Superficie>().Select(s => new ValorDeSuperficie
        {
            Codigo = s,
            Nombre = s.ToString(),
            Descripcion = s switch
            {
                Superficie.Pavimentada => "Tramo con calzada pavimentada",
                Superficie.NoPavimentada => "Tramo sin pavimentar",
                _ => throw new InvalidOperationException($"Falta la descripción de la superficie {s}."),
            },
        }));
    }
}

/// <summary>Catálogo de estado del bacheo: una fila por cada valor del enum EstadoDeBacheo del dominio.</summary>
public class ValorDeEstadoDeBacheoConfiguration : IEntityTypeConfiguration<ValorDeEstadoDeBacheo>
{
    public void Configure(EntityTypeBuilder<ValorDeEstadoDeBacheo> builder)
    {
        builder.ToTable("EstadosDeBacheo");
        builder.HasKey(v => v.Codigo);
        builder.Property(v => v.Codigo).ValueGeneratedNever();
        builder.Property(v => v.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(v => v.Descripcion).IsRequired().HasMaxLength(100);

        builder.HasData(Enum.GetValues<EstadoDeBacheo>().Select(e => new ValorDeEstadoDeBacheo
        {
            Codigo = e,
            Nombre = e.ToString(),
            Descripcion = e switch
            {
                EstadoDeBacheo.Detectado => "Registrado, sin reparar",
                EstadoDeBacheo.Reparado => "Registrado como reparado",
                _ => throw new InvalidOperationException($"Falta la descripción del estado {e}."),
            },
        }));
    }
}

/// <summary>Catálogo de tipos de activo: los seis del caso, en su orden. No tiene enum en el dominio.</summary>
public class TipoDeActivoConfiguration : IEntityTypeConfiguration<TipoDeActivo>
{
    public void Configure(EntityTypeBuilder<TipoDeActivo> builder)
    {
        builder.ToTable("TiposDeActivo");
        builder.HasKey(t => t.Codigo);
        builder.Property(t => t.Codigo).ValueGeneratedNever();
        builder.Property(t => t.Nombre).IsRequired().HasMaxLength(60);
        builder.Property(t => t.Naturaleza).HasMaxLength(10);

        builder.HasData(
            new TipoDeActivo { Codigo = 1, Nombre = "Bacheo o daño de pavimento", Naturaleza = "Puntual" },
            new TipoDeActivo { Codigo = 2, Nombre = "Señal horizontal", Naturaleza = "Lineal" },
            new TipoDeActivo { Codigo = 3, Nombre = "Señal vertical", Naturaleza = "Puntual" },
            new TipoDeActivo { Codigo = 4, Nombre = "Banquina", Naturaleza = "Lineal" },
            new TipoDeActivo { Codigo = 5, Nombre = "Alcantarilla", Naturaleza = null },
            new TipoDeActivo { Codigo = 6, Nombre = "Defensa", Naturaleza = null });
    }
}
```

El comentario «si el dominio suma un valor, la próxima migración suma su fila» se deduce del mecanismo y del paso 10 (donde el código 3 nuevo salió como `InsertData`); sumar un valor al `enum` no se corrió: SIN VERIFICAR.

La clave foránea del estado (`src/EJ-N2.9.Tramos.Infrastructure/Persistence/Configurations/BacheoConfiguration.cs`, completo; la de EJ-N2.14 más el bloque del catálogo):

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Catalogos;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Bacheo»: clave Id; pertenece a un tramo (obligatorio, y un tramo con bacheos no se
/// borra); progresiva en km con tres decimales; área en m² con dos; estado obligatorio.
/// </summary>
public class BacheoConfiguration : IEntityTypeConfiguration<Bacheo>
{
    public void Configure(EntityTypeBuilder<Bacheo> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever(); // lo genera Bacheo.Crear

        builder.Property(b => b.ProgresivaKm).HasPrecision(9, 3);
        builder.Property(b => b.AreaM2).HasPrecision(7, 2);
        builder.Property(b => b.Estado).IsRequired();

        // Catálogo cerrado: el estado es el código de una fila de EstadosDeBacheo. Un valor que no está en la
        // lista lo rechaza la base, también si llega por fuera de la aplicación. Restrict: un estado en uso no
        // se borra del catálogo.
        builder.HasOne<ValorDeEstadoDeBacheo>()
            .WithMany()
            .HasForeignKey(b => b.Estado)
            .OnDelete(DeleteBehavior.Restrict);

        // Uno a muchos: un tramo tiene muchos bacheos; el bacheo guarda TramoId y navega a su Tramo.
        // WithMany() va vacío porque Tramo no tiene una lista de bacheos, y este paso no se la agrega.
        // Restrict: un tramo con bacheos no se borra (lo rechaza la base).
        builder.HasOne(b => b.Tramo)
            .WithMany()
            .HasForeignKey(b => b.TramoId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

En `TramoConfiguration.cs`, lo único que cambia respecto de EJ-N2.7 es este bloque, debajo de la restricción `CK_Tramos_Superficie`, más el `using Tramos.Infrastructure.Persistence.Catalogos;`:

```csharp
        // La superficie, además, apunta a su fila del catálogo (tabla Superficies, EJ-N2.9): la base tiene la
        // lista con sus nombres. La restricción de arriba ya estaba desde Inicial y queda.
        builder.HasOne<ValorDeSuperficie>()
            .WithMany()
            .HasForeignKey(t => t.Superficie)
            .OnDelete(DeleteBehavior.Restrict);
```

**Lo que quedó en la base** (paso 9, prueba `El_catalogo_queda_en_la_base_con_su_codigo_y_su_nombre`):

```text
 Superficies:
   1 · Pavimentada · Tramo con calzada pavimentada
   2 · NoPavimentada · Tramo sin pavimentar
 EstadosDeBacheo:
   1 · Detectado · Registrado, sin reparar
   2 · Reparado · Registrado como reparado
 TiposDeActivo:
   1 · Bacheo o daño de pavimento · Puntual
   2 · Señal horizontal · Lineal
   3 · Señal vertical · Puntual
   4 · Banquina · Lineal
   5 · Alcantarilla · (sin naturaleza)
   6 · Defensa · (sin naturaleza)
```

**Falla provocada 1: un estado fuera del catálogo, escrito por SQL** (paso 9, `Falla_un_estado_fuera_del_catalogo_escrito_por_SQL_lo_rechaza_la_base_con_23503`). La prueba inserta un bacheo sobre el tramo sembrado `RN99990020` sin pasar por `Bacheo.Crear`, como lo haría otro programa:

```text
 Estado 9: SqlState 23503, restricción FK_Bacheos_EstadosDeBacheo_Estado: insert or update on table "Bacheos" violates foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado"
 Detalle: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
 Estado 1: entró (1 fila)
```

El detalle de la fila no aparece porque la cadena de conexión no lleva `Include Error Detail`: Npgsql lo oculta por omisión. La superficie 9, con la prueba hermana, da `Superficie 9: SqlState 23514, restricción CK_Tramos_Superficie` (paso 9).

**Falla provocada 2: cambiar el código de un valor en uso** (paso 10, en una copia de la carpeta, que después se borra). Con un bacheo en estado 1 en la base de pruebas:

```bash
sed -i "s/Detectado = 1,/Detectado = 3,/" src/EJ-N2.9.Tramos.Domain/EstadoDeBacheo.cs
dotnet build EJ-N2.9-Catalogo-Y-Semilla.slnx
dotnet ef migrations add CambioDeCodigo --project src/EJ-N2.9.Tramos.Infrastructure \
  --startup-project src/EJ-N2.9.Tramos.WebAPI --output-dir Persistence/Migrations
dotnet ef database update --project src/EJ-N2.9.Tramos.Infrastructure \
  --startup-project src/EJ-N2.9.Tramos.WebAPI --connection "$ConnectionStrings__TramosPruebas"
```

La migración generada (su `Up`, tal como salió):

```text
            migrationBuilder.DeleteData(
                table: "EstadosDeBacheo",
                keyColumn: "Codigo",
                keyValue: 1);

            migrationBuilder.InsertData(
                table: "EstadosDeBacheo",
                columns: new[] { "Codigo", "Descripcion", "Nombre" },
                values: new object[] { 3, "Registrado, sin reparar", "Detectado" });
```

Y la base:

```text
Npgsql.PostgresException (0x80004005): 23001: update or delete on table "EstadosDeBacheo" violates RESTRICT setting of foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado" on table "Bacheos"
```

`dotnet ef migrations list` deja `20261209100438_CambioDeCodigo (Pending)`, y el catálogo y el bacheo quedan como estaban: estado 1 con una fila, `EstadosDeBacheo` con 1 y 2, tres migraciones en el historial (paso 14).

**Contraste: cambiar la descripción** (paso 11). `"Registrado como reparado"` por `"Reparado en obra"` genera un solo `UpdateData` sobre la fila de código 2. Es la manera de cambiar el texto de un valor sin tocar los datos que lo usan; el nombre, en este ejemplo, sale del `enum` (parte 2).

**EJ-N2.15 (AC, contraste).** La fila 10 del [anexo de mapeos](Anexo-Mapeos-EF-Core.md#anexo-mapeos) ([`Anexo-Mapeos-EF-Core.md`](Anexo-Mapeos-EF-Core.md#anexo-mapeos)) guarda el estado como texto (`HasConversion<string>().HasMaxLength(20)`, columna `character varying(20)`); su salida está en `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/SALIDA.md`, revisión `af1043c`. Esta sección no la repite.

#### 5. Preguntas guía

- ¿Qué valor del bacheo rechaza la base, y dónde está escrito?
  - *Pista:* «Falla provocada 1», en [T-N2.4.2, parte 4](#t-n2-4-2) (paso 9), y el primer bloque de la parte 2.
- ¿Qué pasa con los datos si cambio el código de un valor? Si de verdad hay que cambiar un código, ¿qué tendría que hacer la migración antes del `DeleteData`, y quién da la correspondencia entre códigos?
  - *Pista:* el segundo bloque de [T-N2.4.2, parte 2](#t-n2-4-2) y «Falla provocada 2» en la parte 4 (paso 10). La migración que traduce códigos no está en la guía: se razona con esa falla.
- El organismo pide llamar «Bacheado» a «Reparado». ¿Qué archivo cambiás, qué operación sale en la migración y cuántas filas de `Bacheos` se tocan?
  - *Pista:* el párrafo del `enum` en [T-N2.4.2, parte 2](#t-n2-4-2) y los puntos clave de la parte 6 (pasos 11 y 15).
- Un compañero propone guardar el estado como texto para que QGIS lo muestre sin unir tablas. ¿Qué gana, qué pierde y qué fila del anexo lo muestra?
  - *Pista:* «El contraste: guardar el texto en vez del código», en [T-N2.4.2, parte 2](#t-n2-4-2), y EJ-N2.15 en la parte 4.
- ¿Cuándo no aplica? Cuando la lista no es cerrada (un dato libre, como las observaciones) o cuando cambia sin que cambie el programa: un catálogo que el organismo edita en caliente no es un dato fijo, y sembrarlo en la migración lo ataría a una versión del código.
  - *Pista:* el primer bloque de [T-N2.4.2, parte 2](#t-n2-4-2) y el límite de Microsoft en [T-N2.4.1, parte 2](#t-n2-4-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El estado se valida sólo en la pantalla o en el dominio | Además, la base lo cierra con una clave foránea a la tabla del catálogo: lo cumple también QGIS (23503 en el paso 9) |
| El número del estado «a mano» en la tabla del catálogo y otro en el `enum` | Las filas salen del `enum` (`Enum.GetValues<…>()`), con la clave fija |
| Renumerar los códigos «para que queden ordenados» | Los códigos no se tocan; la descripción se cambia con un `UpdateData` (paso 11), y el nombre, con el miembro del `enum` |
| `ON DELETE CASCADE` desde el catálogo | `RESTRICT`: un valor en uso no se borra (23001, paso 10) |
| Inventar la naturaleza que falta para completar la tabla | Columna opcional y nulo, con la marca de lo que el organismo todavía no decidió (C5) |

**Antipatrones.** Editar las filas del catálogo directamente en la base; borrar un valor «que nadie usa» sin mirar si alguna fila lo usa; usar el texto del nombre como clave.

**Lo que esta sección no detecta.** El orden en que la base comprueba una restricción de valores y una clave foránea sobre la misma columna: en esta corrida respondió primero la restricción, y eso no se generaliza. Tampoco cubre lo que `Caso-De-Estudio.md` §4.4 y §8 dicen todavía de la versión 1 («La base no restringe sus valores» para el estado): desde EJ-N2.9, en este ejemplo, sí los restringe; los demás ejemplos de la guía no llevan el catálogo.

**Puntos clave.**
- Un catálogo es una lista cerrada; cada valor tiene un código estable, y su nombre puede cambiar (aquí, renombrando el miembro del `enum`).
- En la base, una tabla por catálogo, sembrada en la migración, y una clave foránea desde la columna que lo usa: la cumple también QGIS.
- Cambiar el código no es renombrar: es `DeleteData` + `InsertData`, y `RESTRICT` lo frena con 23001.
- Cambiar la descripción es un `UpdateData` (paso 11). Cambiar el nombre, aquí, es renombrar el miembro del `enum`, y también sale un solo `UpdateData` (paso 15).

#### 7. Anexo

El catálogo no tiene un archivo de plantilla en la guía; lo que se completa es su tabla en la base. Campo por campo:

| Columna o pieza | Pregunta que la completa |
| --- | --- |
| `Codigo` (clave) | ¿Qué número guarda la columna que usa el catálogo, y quién garantiza que no cambie? |
| `Nombre` | ¿Con qué palabra lo ve quien mira la base desde afuera, y coincide con la del contrato de la API? |
| `Descripcion` | ¿Qué es el valor, en una frase del organismo? |
| Columnas opcionales (`Naturaleza`) | ¿Qué falta decidir todavía, y queda nulo en vez de inventado? |
| La clave foránea | ¿Desde qué columna, y con qué acción al borrar (`RESTRICT`)? |
| El origen de las filas | ¿Salen del `enum` del dominio o de una lista propia, y quién la dio? |

**Lista de verificación.**
- [ ] Cada valor del catálogo tiene un código fijo y escrito a mano.
- [ ] La columna que usa el catálogo tiene una clave foránea con `RESTRICT`.
- [ ] Probé un valor fuera de la lista escrito por SQL y la base lo rechazó.
- [ ] Ningún valor inventado: lo que el organismo no dio queda nulo o ILUSTRATIVO, con la marca.

**Fuentes.**
- Microsoft Learn, [*Data Seeding - EF Core*](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding), «Limitations of model managed data».
- PostgreSQL 18, [*Constraints*](https://www.postgresql.org/docs/18/ddl-constraints.html) («Foreign Keys») y [*PostgreSQL Error Codes*](https://www.postgresql.org/docs/18/errcodes-appendix.html) (clase 23), consultadas el 2026-12-09.
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/` (`SALIDA.md`, 2026-12-09; revisión `aa7a889`); `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/` (revisión `8c59f17`); `01-Marco-De-Referencia/Caso-De-Estudio.md` (versión 0.2.0, §4.4, §5).

<a id="t-n2-4-3"></a>
### T-N2.4.3 Datos iniciales de la red

Marca PPS: esencial · Escenarios: E2, E4 · Ejemplos: EJ-N2.9 (AC, ver el ejemplo base de [U-N2.4](#u-n2-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A sembrar la red mínima con la que el sistema puede recibir su primer tramo y su primer bacheo, y a separarla de los datos de prueba.

**Qué se necesita.** La semilla de [T-N2.4.1](#t-n2-4-1); las entidades `Zona`, `Ruta` y `Tramo` de [U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) y su configuración de [U-N2.1](#u-n2-1).

El alta de un tramo pide que su ruta exista (HC-2), y el alta de un bacheo pide un tramo (HC-5). En una base recién creada no hay ninguno. El Plan de Trabajo de la PPS pide para la tarea 7 «datos iniciales y red» con al menos una ruta con tramos, tomada de la exportación del sistema que el organismo usa hoy; el formato de esa exportación todavía no se conoce. La guía siembra una red sintética, la del conjunto de ejemplo del caso, con el mismo mecanismo que el catálogo: dos zonas, tres rutas y dos tramos. Con eso, el bacheo del caso se carga sobre una base nueva sin cargar nada antes.

#### 2. Definición

**¿Con qué red mínima arranca el sistema para poder cargar un tramo?**

**Respuesta: con los datos iniciales de la red: las zonas, las rutas y al menos una ruta con tramos, sembrados en la migración para que toda base nueva los tenga.**

Resuelve que E1 y E2 puedan empezar sobre una base vacía, y que en E4 la base de otra computadora tenga la misma red que la de desarrollo. En EJ-N2.9 la red sembrada es la de `Caso-De-Estudio.md` §3.1, ILUSTRATIVA y sintética. **Qué no es:** el catálogo, que no es red: el catálogo dice qué valores puede tomar un dato; la red son las filas sobre las que se cargan los activos ([T-N2.4.2](#t-n2-4-2)). Tampoco son datos de prueba: en EJ-N2.9, las pruebas de la categoría `Base` borran su base, la migran y cargan lo suyo; las pruebas contra la base son de [U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4). Y no es la red real del organismo, que llega por su exportación, con un formato y un tamaño todavía SIN VERIFICAR.

**¿Por qué el tramo sembrado lleva un identificador escrito a mano, si en la aplicación lo genera el dominio?**

**Respuesta: porque los datos administrados por el modelo necesitan una clave fija para comparar una migración con la siguiente: con una clave nueva en cada compilación, la herramienta vería filas distintas.**

Microsoft lo pone como límite: «The primary key value needs to be specified even if it's usually generated by the database. It will be used to detect data changes between migrations.» (*Data Seeding - EF Core*). En el caso, el `Guid` del tramo no lo genera la base sino `Tramo.Crear`, pero el problema es el mismo. Que con un `Guid` nuevo cada migración borraría y volvería a insertar los tramos se deduce de esa regla y del paso 10 de [T-N2.4.2](#t-n2-4-2); no se corrió con tramos: SIN VERIFICAR. **Qué no es:** un identificador «especial» de la semilla; es un `Guid` común, elegido para que se lea (`…-999900200000` para `RN99990020`).

Término de apoyo: **datos iniciales**, la parte de la semilla que no es catálogo: las filas de la red con las que el sistema empieza a trabajar.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La ruta `RN9999` ya existe en una base nueva: el alta de HC-2 no pide pasos previos | C4: los dos tramos sembrados cubren las dos superficies |
| E2 | El bacheo del caso se carga sobre `RN99990020`, que trajo la migración (paso 9) | — |
| E3 | QGIS encuentra la red sembrada; la geometría de esos tramos no viene en la semilla («datos iniciales sin geometría», anexos del Plan, L390) | C3: la geometría y QGIS son de los Bloques 1 y 2 |
| E4 | En otra computadora, la red llega con las migraciones (paso 13: Zonas 2, Rutas 3, Tramos 2) | C5: la red sintética reemplaza a la real mientras su exportación no llegue; que falte la red real no prueba que falte la función |
| E5, E6, E7 | No aplica: la captura sin conexión, la revisión en oficina y el paso del problema a las tareas no dependen de la red inicial | — |

En C1, con B, el practicante transcribe la red del caso a `HasData`; con C, la especificación nombra la red mínima y la tarea pide la carga del primer tramo sobre una base nueva como evidencia (criterio de esta guía, por analogía con la metodología de la unidad).

#### 4. Ejemplos concretos

**EJ-N2.9 (AC; ver el ejemplo base de [U-N2.4](#u-n2-4)).** De él, esta sección usa la red de ejemplo y su choque con los datos de prueba (pasos 9 y 14 de `SALIDA.md`).

La red, escrita a mano (`src/EJ-N2.9.Tramos.Infrastructure/Persistence/Semilla/RedDeEjemplo.cs`); la llama `OnModelCreating` del contexto ([T-N2.4.1](#t-n2-4-1)):

```csharp
using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Configurations;

namespace Tramos.Infrastructure.Persistence.Semilla;

/// <summary>
/// La red mínima con la que arranca una base nueva: dos zonas, tres rutas y dos tramos, los del conjunto de
/// datos de ejemplo del caso de estudio. Son datos SINTÉTICOS (ILUSTRATIVOS): en el organismo, la primera red
/// sale de su propia exportación, cuyo formato no se conoce todavía.
///
/// Como el catálogo, entra al modelo con HasData y la migración la escribe como InsertData. No son datos de
/// prueba: las pruebas cargan los suyos, y no pueden volver a insertar estas filas.
/// </summary>
public static class RedDeEjemplo
{
    // Los tramos tienen Guid, que en la aplicación genera Tramo.Crear. En la semilla se fija a mano: con un
    // Guid nuevo en cada compilación, cada migración nueva borraría y volvería a insertar los tramos.
    public static readonly Guid TramoRN99990020 = Guid.Parse("00000000-0000-0000-0000-999900200000");
    public static readonly Guid TramoRN99990030 = Guid.Parse("00000000-0000-0000-0000-999900300000");

    public static void Sembrar(ModelBuilder modelBuilder)
    {
        // Zona y ruta se crean con sus métodos Crear: la semilla pasa por las mismas reglas que la aplicación.
        modelBuilder.Entity<Zona>().HasData(
            Zona.Crear(1, "Zona Norte"),
            Zona.Crear(2, "Zona Sur"));

        modelBuilder.Entity<Ruta>().HasData(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));

        // El tramo no: Tramo.Crear genera un Guid nuevo, y la ruta del tramo (RutaCodigo) es una propiedad que la
        // clase no tiene. Va un objeto anónimo con los nombres de las propiedades del modelo.
        modelBuilder.Entity<Tramo>().HasData(
            new
            {
                Id = TramoRN99990020,
                Codigo = CodigoDeTramo.Crear("RN99990020"),
                Superficie = Superficie.Pavimentada,
                ProgresivaOrigenKm = 0m,
                ProgresivaDestinoKm = 12.5m,
                RutaCodigo = "RN9999",
            },
            new
            {
                Id = TramoRN99990030,
                Codigo = CodigoDeTramo.Crear("RN99990030"),
                Superficie = Superficie.NoPavimentada,
                ProgresivaOrigenKm = 12.5m,
                ProgresivaDestinoKm = 20m,
                RutaCodigo = "RN9999",
            });
    }
}
```

Dos decisiones del código, con su porqué:
- **Zona y ruta pasan por `Crear`.** La semilla cumple las mismas reglas del dominio que la aplicación: un nombre vacío o un código de ruta mal formado fallaría al construir el modelo (deducido de las reglas de `Zona.Crear` y `Ruta.Crear`; no se provocó: SIN VERIFICAR).
- **El tramo va como objeto anónimo.** `RutaCodigo` es una propiedad «en la sombra»: existe en el modelo y no en la clase `Tramo` ([U-N2.1](#u-n2-1)). Microsoft lo prevé: «If the entity type has any properties in shadow state […], an anonymous class can be used to provide the values» (*Data Seeding - EF Core*).

El SQL que sale (paso 5, fragmento):

```text
INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
VALUES ('00000000-0000-0000-0000-999900200000', 'RN99990020', 12.5, 0.0, 'RN9999', 1);
INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
VALUES ('00000000-0000-0000-0000-999900300000', 'RN99990030', 20.0, 12.5, 'RN9999', 2);
```

**La red sirve para cargar sin cargar nada antes** (paso 9, `Con_la_red_sembrada_el_bacheo_del_caso_se_carga_sin_cargar_nada_antes`). Sobre una base recién migrada, la prueba lee el tramo que trajo la migración y le carga el bacheo de HC-5:

```text
 Tramo de la semilla: RN99990020, Pavimentada, de 0.000 a 12.500 km
 SQL> INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")
```

**La semilla choca con los datos de prueba.** Las pruebas que vienen de EJ-N2.7 cargaban zonas y rutas; con la red sembrada, esas filas ya están y la clave primaria las rechazaría. Por eso, en EJ-N2.9, las pruebas heredadas dejaron de cargarlas, y la prueba del alta usa `RN99980010`, sobre la ruta sembrada `RN9998`, que no tiene tramos, porque `RN99990030` ya lo trae la semilla (`SALIDA.md`, «Lo que sirve a quien escribe»; `BaseMigradaTests.cs`). El paso 9 lo muestra: «Tramo RN99980010, estado después del alta: Unchanged; RutaCodigo = RN9998».

**Lo que quedó** (paso 14, base `tramos`):

```text
   Codigo   | Superficie | ProgresivaOrigenKm | ProgresivaDestinoKm | RutaCodigo 
------------+------------+--------------------+---------------------+------------
 RN99990020 |          1 |              0.000 |              12.500 | RN9999
 RN99990030 |          2 |             12.500 |              20.000 | RN9999
```

#### 5. Preguntas guía

- ¿De dónde sale la primera ruta?
  - *Pista:* el primer bloque de [T-N2.4.3, parte 2](#t-n2-4-3).
- ¿Qué dato sintético reemplaza al real en la guía, y qué tiene que conservar del real para que el código no cambie cuando llegue?
  - *Pista:* el segundo bloque de [T-N2.4.3, parte 2](#t-n2-4-3) y lo que la parte 3 dice de C5.
- Llega la exportación real: 40 rutas y 900 tramos. ¿Sigue siendo `HasData` el lugar? Pensalo con los límites de Microsoft («Data that is large», «seeding data gets captured in migration snapshots») y con la vía de aplicación por script ([T-N2.4.1](#t-n2-4-1)). Es una pregunta abierta del temario, no tiene respuesta medida.
  - *Pista:* no tiene respuesta medida en la guía: se razona con el límite y el «Criterio» de [T-N2.4.1, parte 2](#t-n2-4-1), y con el script de [T-N2.3.2](#t-n2-3-2).
- Una prueba nueva carga la zona 1 y falla con una clave repetida. ¿Qué cambió en la base de pruebas desde que existe la semilla?
  - *Pista:* «La semilla choca con los datos de prueba», en [T-N2.4.3, parte 4](#t-n2-4-3), y la tabla de la parte 6.
- ¿Cuándo no aplica? Cuando la red ya existe: en una base que recibió la exportación real, la red sintética sobra, y sembrarla en la misma migración la mezclaría con la real. Cómo separarlas en ese momento no lo resuelve esta guía.
  - *Pista:* lo que [T-N2.4.3, parte 3](#t-n2-4-3) dice de C5, y el primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La red se carga con un script de `psql` que tiene cada uno | La red va en la migración y llega a toda base |
| `Guid.NewGuid()` en la semilla | `Guid` fijo y legible, declarado una vez y reutilizado por las pruebas (`RedDeEjemplo.TramoRN99990020`) |
| Filas sembradas con `new Zona { … }` que se saltean las reglas | `Zona.Crear` y `Ruta.Crear`: la semilla pasa por las mismas reglas |
| Las pruebas insertan otra vez las filas sembradas | Las pruebas usan la red sembrada o datos propios que no chocan (`RN99980010`) |
| Una «red de ejemplo» con códigos que parecen reales | Datos sintéticos, marcados ILUSTRATIVOS, del conjunto del caso |

**Antipatrones.** Sembrar datos reales del organismo en el repositorio; sembrar la geometría de los tramos sin el sistema de referencia decidido; usar la red sembrada como dato de prueba que una prueba modifica.

**Lo que esta sección no detecta.** Que la red real quepa en este mecanismo: su formato y su tamaño siguen SIN VERIFICAR. Tampoco comprueba el formato del código del tramo en la base: es un límite de la versión 1 del caso (`Caso-De-Estudio.md` §8).

**Puntos clave.**
- La red mínima (zonas, rutas y al menos una ruta con tramos) es lo que permite la primera alta sobre una base nueva.
- Va en la migración, con el mismo mecanismo que el catálogo, y con claves fijas.
- En la guía es sintética; la real llega por la exportación del organismo.
- La semilla no reemplaza los datos de prueba, y las pruebas tienen que contar con ella.

#### 7. Anexo

La red inicial no tiene plantilla propia; lo que se comenta es la tabla de la red que se siembra. Campo por campo:

| Campo | Pregunta que lo completa |
| --- | --- |
| Zonas (número y nombre) | ¿Qué zonas hacen falta para que exista al menos una ruta, y quién da su número? |
| Rutas (código, nombre, zona) | ¿Hay al menos una ruta con tramos y una sin tramos para las altas? ¿Los códigos respetan el formato del diccionario? |
| Tramos (`Guid`, código, superficie, progresivas, ruta) | ¿El `Guid` está fijo? ¿El código empieza con el de su ruta? ¿Están las dos superficies? |
| Origen | ¿Sintético (ILUSTRATIVO) o de la exportación del organismo, con su fecha? |
| Geometría | ¿Viene o no viene? Los datos iniciales del compromiso van sin geometría |

**Lista de verificación.**
- [ ] Toda ruta sembrada tiene su zona sembrada antes.
- [ ] Todo tramo sembrado tiene un `Guid` fijo y su ruta sembrada.
- [ ] Sobre una base nueva, el alta de un tramo y de un bacheo funciona sin cargar nada antes.
- [ ] Las pruebas no vuelven a insertar filas sembradas.
- [ ] Los datos son sintéticos y llevan la marca ILUSTRATIVO.

**Fuentes.**
- Microsoft Learn, [*Data Seeding - EF Core*](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/` (`SALIDA.md`, 2026-12-09; revisión `aa7a889`) y `01-Marco-De-Referencia/Caso-De-Estudio.md` (versión 0.2.0, §3.1, §8).

<a id="u-n2-5"></a>
## U-N2.5 Trazabilidad y baja lógica

Marca PPS: esencial (fecha y autor desde la aplicación: el compromiso del Plan de Trabajo de la PPS pide «fecha y autor por la vía de la aplicación en tramo y bacheo, con la prueba contra la suplantación por esa vía», Anexo A.3, porción C) · complementario (fecha y autor desde QGIS, que el Plan pone en el Bloque 1: «fecha y autor por la vía de QGIS», Anexo A.3; y la baja lógica, también del Bloque 1: «Bajas lógicas del tramo y de los elementos», Anexo A.3)

**Qué es.** El organismo quiere saber quién dio de alta cada tramo, quién lo cambió por última vez y cuándo, sin que nadie pueda firmar a nombre de otro; y quiere retirar un tramo sin perder que existió. Las dos cosas tienen un problema en común: al tramo no sólo le escribe la aplicación, también le escribe QGIS, directo en la base. Este capítulo enseña dónde tiene que vivir cada regla para que la cumplan las dos vías, y cómo se prueba una vía por vez. La identidad de la persona que usa la aplicación, de donde sale el autor, no se trata aquí: es de [U-N3.6](Arquitectura-NET-Clean-3-API.md#u-n3-6), en la parte 3 de esta guía.

**Para quién.** El practicante del perfil C del Plan (acceso y trazabilidad), que escribe la fecha y el autor de toda escritura (escenarios E1 y E2: el alta del tramo y la del bacheo), y el del perfil A (red, mapa y respaldo), que retira tramos y deja que el técnico los corrija desde QGIS con su propia cuenta (E3). Sirve en el compromiso para la vía de la aplicación y en los Bloques para QGIS (contexto C3), y vale también para filas cargadas a medias (contexto C5). Los escenarios (E1 a E7) y los contextos (C1 a C5) son los del marco de referencia: [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos).

**Qué deja.** Diseñar las columnas de fecha y autor y la marca de baja de una tabla, escribir la regla que las protege donde la cumplan las dos vías, y mostrar con una prueba por vía, contra una base PostgreSQL real, que se cumplen. Se comprueba reproduciendo los pasos 3, 7 y 8 de EJ-N2.11 contra su `SALIDA.md`, y con el punto 5 de la definición de terminado del Plan (Anexo B): «Toda escritura que produce queda con fecha y autor».

**Qué hay que saber antes.**
- [U-N2.2](#u-n2-2) (esta guía, «PostgreSQL con PostGIS desde .NET»), sobre todo [T-N2.2.2](#t-n2-2-2): qué es una cuenta de la base y un permiso, y por qué cada vía entra con la suya.
- [U-N2.3](#u-n2-3) (esta guía, «Evolución versionada del esquema»): generar una migración, leer su SQL antes de aplicarla y editarla a mano con un comentario.
- [T-N2.1.1](#t-n2-1-1) (esta guía): la propiedad en la sombra y el conversor de valor del código; [T-N2.1.5](#t-n2-1-5): la consulta de sólo lectura.
- [T-N2.8.3](#t-n2-8-3) (esta guía): leer el SQL que manda EF Core; las pruebas de este capítulo lo imprimen.
- [U-N3.6](Arquitectura-NET-Clean-3-API.md#u-n3-6) (guía 1, parte 3, «Identidad en la trazabilidad»), sólo para la prueba de que un autor que llega en el cuerpo del pedido no cuenta: este capítulo deja el lugar donde entra la identidad, y esa prueba se escribe cuando la identidad exista. Es el corte del ciclo entre las dos unidades: primero las columnas de fecha y autor (aquí), después la identidad (U-N3.6), y al final la prueba de autor por vía (aquí).
- La historia HC-8 («Fecha y autor sin suplantación»), HC-4 (modificar un tramo) y los datos del caso se dan hechos en `Caso-De-Estudio.md` (§3.2, §3.1 y §4.5).

**Ejemplo base: EJ-N2.11, fecha, autor y baja lógica del tramo.** Atraviesa el capítulo: [T-N2.5.1](#t-n2-5-1) usa su trazabilidad y [T-N2.5.2](#t-n2-5-2) su baja.
- **Estado:** AC, construido y corrido el 2026-12-09, con `SALIDA.md`. La prueba de autor con identidad (un autor en el cuerpo del pedido que no cuenta) está en EJ-N3.15 ([U-N3.6](Arquitectura-NET-Clean-3-API.md#u-n3-6)); la cita [T-N2.5.1](#t-n2-5-1), parte 4.
- **Qué demuestra:** que la fecha la pone la base, venga de donde venga la escritura; que el autor de la aplicación sale de la identidad y que una cuenta que no es la de la aplicación firma con su nombre aunque la fila traiga otro; que el alta no se reescribe; que un tramo dado de baja desaparece de las consultas de EF Core y sigue en la base, donde QGIS lo ve; y que ninguna vía puede borrar.
- **Precondiciones:** las de EJ-N2.7: la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403` (el SDK de `global.json`), la herramienta local `dotnet-ef` 10.0.12 y una base `postgis/postgis:18-3.7` en un contenedor; dos variables de entorno, nunca en el repositorio: `ConnectionStrings__Tramos` (la aplicación y `dotnet ef`) y `ConnectionStrings__TramosPruebas` (las pruebas, con una cuenta que pueda crear bases y roles).
- **Resultado esperado:** sin base, 65 pruebas en verde (40 en Domain, 8 en Application, 15 en Infrastructure y 2 en WebAPI); con base, 85, porque se suman las 20 de la categoría `Base` (7 heredadas de EJ-N2.7 y 13 de la trazabilidad); sin la variable de las pruebas, esas 20 quedan ignoradas, no fallan.
- **Es una copia que crece:** la carpeta es la de EJ-N2.7 completo, el ejemplo base de [U-N2.1](#u-n2-1) (modelo, proveedor y migración `Inicial`), más la migración `Trazabilidad`. No trae la línea del tramo de EJ-N2.10.
- **Dónde:** `Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/` del repositorio de guías, con `README.md` y `SALIDA.md` (pasos 0 a 14), corrida del 2026-12-09 con el SDK 10.0.403 y `postgis/postgis:18-3.7` (PostgreSQL 18 con PostGIS 3.7; digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, en `SALIDA.md`, «Qué se corrió»); revisión `aa7a889`.

```mermaid
flowchart LR
  P[Persona en el panel o la API] -->|identidad| A[Aplicación<br/>IAutorActual + AutorInterceptor<br/>filtro de la baja]
  A -->|cuenta app_tramos<br/>rol tramos_aplicacion| B[(Tabla Tramos<br/>disparador de la trazabilidad<br/>sin DELETE para nadie)]
  Q[Técnico en QGIS] -->|su cuenta, carla_qgis<br/>rol tramos_qgis| B
```

Las dos flechas llegan a la misma tabla, y sólo una pasa por el código de la aplicación. Por eso lo que tiene que valer para las dos (la fecha, el autor de quien no es la aplicación, el alta que no se reescribe, que nadie borre) está en la base, y lo que es de la aplicación (de qué persona es el autor, qué consultas no ven lo retirado) está en Infrastructure.

**Temas.** [T-N2.5.1 Fecha y autor](#t-n2-5-1) · [T-N2.5.2 Baja lógica](#t-n2-5-2)

<a id="t-n2-5-1"></a>
### T-N2.5.1 Fecha y autor

Marca PPS: esencial (desde la aplicación) · complementario (desde QGIS) · Escenarios: E1, E2, E3 · Ejemplos: EJ-N2.11 (AC: trazabilidad por las dos vías, corrida el 2026-12-09, con `SALIDA.md`; ver la apertura); EJ-N3.15 (E: ver [T-N3.6.1](Arquitectura-NET-Clean-3-API.md#t-n3-6-1); la parte 4 cita su prueba de autor con identidad)

#### 1. Resumen ejecutivo

**Qué se aprende.** A guardar quién dio de alta y quién modificó por última vez cada tramo, y cuándo, de modo que ni la aplicación ni QGIS puedan poner una fecha a gusto ni firmar a nombre de otro, y a probarlo con una prueba por vía.

**Qué se necesita.** El modelo y la migración `Inicial` de EJ-N2.7 ([U-N2.1](#u-n2-1)), las cuentas por vía de [T-N2.2.2](#t-n2-2-2), saber generar y editar una migración ([U-N2.3](#u-n2-3)) y una base PostgreSQL en un contenedor.

El Plan de Trabajo de la PPS lo pide en su Anexo C («Trazabilidad»): «Toda alta o modificación de datos del negocio —zona, ruta, tramo, elementos y catálogos— queda con la fecha y el autor de su creación y de su última modificación, venga del panel, de la interfaz de programación o de QGIS»; «La fecha la pone el servidor»; «Nadie puede registrar una escritura a nombre de otra persona ni alterar la fecha y el autor de creación, y una prueba automatizada lo demuestra»; y «No se guardan los valores anteriores». Son cuatro datos por fila, y una sola dificultad: QGIS escribe en la tabla sin pasar por la aplicación, así que una regla escrita sólo en C# no lo alcanza. El Plan lo dice al hablar de las pruebas: «parte de las reglas que protegen el dato viven en la base» (§2.4, «Tecnología y arquitectura propuestas»). Esta sección reparte el trabajo: la base pone la fecha, protege el alta y firma a quien no es la aplicación; la aplicación pone el autor que le da la identidad. Cómo se reparte en el proyecto lo decide el ADR de la tarea 3 ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)); EJ-N2.11 muestra una forma, medida.

#### 2. Definición

**¿Quién cambió este tramo y cuándo, aunque haya sido desde QGIS?**

**Respuesta: lo dicen cuatro columnas de la fila, la fecha y el autor del alta y de la última modificación, que llena alguien en quien no hace falta confiar.**

Resuelve poder responder, mirando la fila, quién cargó el tramo y quién lo tocó por última vez. Las cuatro columnas son la **trazabilidad** del tramo. El autor es el nombre de la cuenta de la persona (`ana.carga`), no su nombre real; el caso lo trata como dato personal: «no va en las capas publicadas y sólo se muestra con sesión» (`Caso-De-Estudio.md` §4.5). **Qué no es:** un historial de valores. La fila dice quién la cambió por última vez, no qué decía antes: el Plan dice «No se guardan los valores anteriores». Saber qué superficie tenía el tramo la semana pasada pediría otra tabla, con una fila por cambio, y no se construye. Tampoco es el registro del SQL de [T-N2.8.3](#t-n2-8-3), que muestra lo que mandó la aplicación y no lo que hizo QGIS.

**¿Qué fecha vale, la del que escribe o la del que guarda?**

**Respuesta: la del reloj de la base, `now()`, que la base pone en cada alta y en cada modificación, aunque la fila traiga otra.**

Resuelve que nadie pueda fechar un cambio a gusto, ni por error (el reloj de una computadora atrasada) ni a propósito. `now()` es la hora del comienzo de la transacción: la documentación lo describe como «Current date and time (start of current transaction)» ([*Date/Time Functions and Operators*](https://www.postgresql.org/docs/18/functions-datetime.html), PostgreSQL 18). Y en EF Core, «all changes in a single call to `SaveChanges` are applied in a transaction» ([*Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions)). Por eso los tramos que se guardan en un mismo `SaveChanges` comparten el instante: se deduce de las dos páginas, no se midió. El Plan dice «La fecha la pone el servidor»; en EJ-N2.11 ese servidor es el de la base, porque es el único que ven las dos vías (criterio de esta guía: el servidor de la aplicación no ve las escrituras de QGIS). **Qué no es:** el valor por defecto de la columna. `DEFAULT (now())` sólo actúa cuando la fila llega sin ese dato: si QGIS manda `2000-01-01`, el valor por defecto no se usa. Lo que pisa la fecha que mandaron es otra pieza, la siguiente.

**¿Qué pieza corrige cada fila que entra en una tabla antes de guardarla, venga del programa que venga?**

**Respuesta: un disparador (*trigger*), una función que la base ejecuta sola antes de guardar cada fila que se inserta o se modifica, y que puede cambiar la fila antes de guardarla.**

Resuelve llevar la regla al único lugar por donde pasan las dos vías. La documentación de PostgreSQL lo dice para los disparadores de fila que corren antes (`BEFORE`): «Returning a row value different from the original value of `NEW` alters the row that will be inserted or updated» ([*Trigger Functions*](https://www.postgresql.org/docs/18/plpgsql-trigger.html), PostgreSQL 18, la que corre el ejemplo). `NEW` es la fila que está por guardarse y `OLD`, la que estaba. **Qué no es:** un interceptor de EF Core (abajo). El interceptor sólo ve lo que pasa por `SaveChanges` de la aplicación; el disparador ve también el `INSERT` que manda QGIS. Y no es una restricción `CHECK` ([T-N2.1.4](#t-n2-1-4)): la restricción rechaza una fila, y el disparador la corrige.

**¿Cómo sabe la base si el autor que llega es de confiar, si la aplicación firma por muchas personas con una sola cuenta?**

**Respuesta: por el rol de la cuenta con que se abrió la sesión: si pertenece al rol de la aplicación, la base guarda el autor que manda; si no, guarda el nombre de esa cuenta.**

Resuelve la mitad de «sin suplantación» que puede resolver la base. Todas las personas que usan el panel escriben con la cuenta de la aplicación ([T-N2.2.2](#t-n2-2-2)), así que la base no las distingue: tiene que creerle a la aplicación, que toma el autor de la identidad. Al técnico de QGIS, en cambio, la base lo conoce por su cuenta y no necesita creerle nada. En PostgreSQL, un **rol** es un usuario o un grupo de usuarios; `pg_has_role(usuario, rol, 'MEMBER')` responde si el usuario pertenece al rol, y `MEMBER` «denotes direct or indirect membership in the role»; `session_user` «Returns the session user's name», la cuenta con que se abrió la conexión ([*System Information Functions*](https://www.postgresql.org/docs/18/functions-info.html), PostgreSQL 18). **Qué no es:** la autorización de la aplicación (los niveles 1 y 2, [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4)), que la base no ve. Tampoco es `current_user`, que la misma página describe como el usuario «of the current execution context» y que puede cambiar dentro de una sesión; si en este caso daría lo mismo, no se corrió: SIN VERIFICAR.

**¿Cómo consigue la aplicación que toda escritura lleve el autor sin que cada caso de uso tenga que acordarse?**

**Respuesta: con un interceptor de EF Core que, antes de cada `SaveChanges`, escribe el autor en los tramos que se dan de alta o se modifican, y lo toma de un puerto que da la identidad (`IAutorActual`).**

Un **interceptor** es una clase que EF Core llama en momentos fijos de su trabajo: «EF Core interceptors enable interception, modification, and/or suppression of EF Core operations. This includes … higher-level operations, such as calls to SaveChanges» ([*Interceptors*](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)). Resuelve que el autor no dependa de la memoria de quien escribe un caso de uso nuevo. El puerto `IAutorActual` está en Application, como `IUnidadDeTrabajo` ([T-N2.1.3](#t-n2-1-3)): Infrastructure lo usa, y quien conoce la identidad lo implementa. **Qué no es:** un campo del pedido ni una propiedad de `Tramo`. Si el autor viniera en el cuerpo del pedido, cualquiera podría firmar por otro; eso lo prueba EJ-N3.15, con la identidad de [T-N3.6.1](Arquitectura-NET-Clean-3-API.md#t-n3-6-1) (la parte 4 lo cita). Tampoco alcanza a toda escritura de la aplicación, sólo a la que pasa por `SaveChanges`: `ExecuteUpdate` guarda «without using EF's traditional change tracking and `SaveChanges()` method» ([*ExecuteUpdate and ExecuteDelete*](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)), y lo mismo pasa con el SQL propio. Como la cuenta de la aplicación está en `tramos_aplicacion`, el disparador tampoco le pone autor a ese `UPDATE`, y la fila queda firmada por el autor anterior, sin error; la fecha sí cambia, porque la pone la base. Lo mide la prueba `Limite_ExecuteUpdate_no_pasa_por_el_interceptor_y_queda_el_autor_anterior` (parte 4). Cómo se cubre esa escritura es una decisión del ADR de la tarea 3 ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)). Y `Tramo` no tiene las cuatro columnas: son propiedades en la sombra ([T-N2.1.1](#t-n2-1-1)), porque quién escribió no es una regla del tramo sino un dato de la persistencia. Quien viene de Spring conoce la misma idea en Spring Data: «`@CreatedBy` and `@LastModifiedBy` to capture the user who created or modified the entity», con una interfaz `AuditorAware<T>` «to tell the infrastructure who the current user or system interacting with the application is» ([*Auditing*](https://docs.spring.io/spring-data/jpa/reference/auditing.html), Spring Data JPA 4.2.0); `IAutorActual` cumple el papel de `AuditorAware`.

El artefacto que deja esta sección, la tabla del tramo con sus cuatro columnas protegidas, es el que usa la pregunta siguiente: si ninguna vía puede borrar una fila, ¿cómo se retira un tramo? ([T-N2.5.2](#t-n2-5-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta y la corrección del tramo (HC-2 y HC-4) dejan el autor de la identidad y la fecha de la base | C3: es la parte esencial, la del compromiso; su prueba es contra la base real ([U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4), guía 2) |
| E2 | El bacheo lleva las mismas cuatro columnas (HC-8, último criterio): la misma receta sobre su tabla | Ningún ejemplo de esta guía la aplica al bacheo; la integración ID-1 sí, desde el incremento I4: las cuatro columnas en el bacheo y su lectura por la API, con su salida (`SALIDA-I4.md`) |
| E3 | El técnico corrige desde QGIS con su cuenta, y la base firma con ella aunque la fila traiga otro autor | C3: complementario, de los Bloques; QGIS se conecta en [U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3). C5: una fila que QGIS carga a medias también recibe fecha y autor |
| E4 | Los roles, los permisos y el disparador viajan en la migración: toda base que se actualiza los tiene, también la de otra computadora | Las cuentas con contraseña no viajan: las crea quien administra la base, y tienen que existir antes de restaurar un volcado ([U-N2.6](#u-n2-6)) |
| E5, E6 · No aplica | E5 es de la guía 7 y E6 no tiene base propia en la guía 1 | — |
| E7 | Elegir dónde vive la regla (la base, la aplicación o las dos) es una decisión de arquitectura: va al ADR de la tarea 3 ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), que sigue abierto en [U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7) | — |

En C1: con el desarrollo tradicional (B), la regla sale de la historia HC-8 y del ADR; con SDD (C), la especificación trae los casos «dado, cuando, entonces» de HC-8, y la guía 2 los convierte en pruebas contra la base. El mecanismo y las pruebas son los mismos.

#### 4. Ejemplos concretos

**EJ-N2.11, la trazabilidad (AC; ver la apertura).** Precondiciones: las de la apertura, y la base migrada con `Inicial` y `Trazabilidad`. Las cuentas `app_tramos` (en el rol `tramos_aplicacion`) y `carla_qgis` (en el rol `tramos_qgis`), su clave y los autores `ana.carga` y `beto.carga` son ILUSTRATIVOS: los crea la preparación de las pruebas. La vía QGIS se prueba con SQL directo y la cuenta `carla_qgis`, como lo mandaría QGIS al guardar una capa; QGIS mismo no se corrió.

**Cómo se corre** (los pasos 3, 7 y 8 que pide «Qué deja», con las órdenes de `SALIDA.md`: «Qué se corrió» y la línea `$` de cada paso). Los dos contenedores, desde la raíz del repositorio de guías; la base deja los datos en memoria (se borran al pararla), y el usuario y la clave son ILUSTRATIVOS (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-11-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-11-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-11-pg
```

En el contenedor del SDK, en la carpeta del ejemplo. `SALIDA.md` muestra las órdenes sin las comillas del filtro y del registrador; se escriben con ellas:

```bash
dotnet tool restore
dotnet build
# paso 3: el SQL de Trazabilidad, leído antes de aplicarlo
dotnet ef migrations script Inicial Trazabilidad --project src/EJ-N2.11.Tramos.Infrastructure \
  --startup-project src/EJ-N2.11.Tramos.WebAPI --no-build
# paso 7: las pruebas de Infrastructure que no piden base, con su salida
dotnet test tests/EJ-N2.11.Tramos.Infrastructure.Tests --no-build --filter "FullyQualifiedName~Migracion" \
  --logger "console;verbosity=detailed" -nologo
# paso 8: las pruebas de la trazabilidad, con base y con su salida
dotnet test tests/EJ-N2.11.Tramos.Infrastructure.Tests --no-build --filter "FullyQualifiedName~TrazabilidadTests" \
  --logger "console;verbosity=detailed" -nologo
```

La base `tramos` de las precondiciones se crea y se migra con `dotnet ef database update --project src/EJ-N2.11.Tramos.Infrastructure --startup-project src/EJ-N2.11.Tramos.WebAPI` (paso 5, orden del `README.md` del ejemplo); las pruebas del paso 8 no la usan: cada una crea y borra `tramos_pruebas`.

**1. Las columnas, en la configuración del tramo.** Lo que se suma a `TramoConfiguration.cs` de EJ-N2.7, en `src/EJ-N2.11.Tramos.Infrastructure/Persistence/Configurations/`:

```csharp
// Trazabilidad: fecha y autor del alta y de la última modificación, en propiedades en la sombra (Tramo no
// las tiene). Las fechas las genera la base: EF Core no las manda en el INSERT ni en el UPDATE, y las lee
// de vuelta (RETURNING). Los autores los manda la aplicación (AutorInterceptor) y la base los controla.
builder.Property<DateTimeOffset>(ColumnasDeTrazabilidad.FechaDeAlta)
    .HasDefaultValueSql("now()")
    .ValueGeneratedOnAdd();
builder.Property<DateTimeOffset>(ColumnasDeTrazabilidad.FechaDeModificacion)
    .HasDefaultValueSql("now()")
    .ValueGeneratedOnAddOrUpdate();
builder.Property<string>(ColumnasDeTrazabilidad.AutorDelAlta)
    .HasMaxLength(ColumnasDeTrazabilidad.LargoDelAutor)
    .IsRequired();
builder.Property<string>(ColumnasDeTrazabilidad.AutorDeLaModificacion)
    .HasMaxLength(ColumnasDeTrazabilidad.LargoDelAutor)
    .IsRequired();
```

`ValueGeneratedOnAdd` y `ValueGeneratedOnAddOrUpdate` le dicen a EF Core que esas columnas las llena la base: no las manda y, después de guardar, las lee, con un `RETURNING` al final del `INSERT` o del `UPDATE`, que hace que la base devuelva esas columnas de la fila guardada. Los nombres, en una clase propia:

```csharp
// src/EJ-N2.11.Tramos.Infrastructure/Persistence/Trazabilidad/ColumnasDeTrazabilidad.cs
namespace Tramos.Infrastructure.Persistence.Trazabilidad;

/// <summary>
/// Las cuatro columnas de la trazabilidad del tramo. Son propiedades «en la sombra»: existen en el modelo y en
/// la tabla, pero no en la clase Tramo. No se guardan los valores anteriores: es la última modificación.
/// </summary>
public static class ColumnasDeTrazabilidad
{
    public const string FechaDeAlta = "FechaDeAlta";
    public const string AutorDelAlta = "AutorDelAlta";
    public const string FechaDeModificacion = "FechaDeModificacion";
    public const string AutorDeLaModificacion = "AutorDeLaModificacion";

    /// <summary>El largo del nombre de cuenta que se guarda como autor.</summary>
    public const int LargoDelAutor = 100;

    /// <summary>El rol de la base al que pertenece la cuenta de la aplicación. Lo crea la migración Trazabilidad.</summary>
    public const string RolDeLaAplicacion = "tramos_aplicacion";
}
```

Los comentarios de los archivos están acortados aquí; el texto completo está en la carpeta.

**2. El autor de la aplicación.** El puerto, en Application, y el interceptor que lo usa, en Infrastructure:

```csharp
// src/EJ-N2.11.Tramos.Application/IAutorActual.cs
namespace Tramos.Application;

/// <summary>
/// Quién está escribiendo: el nombre de cuenta de la persona. Lo implementa quien conoce la identidad
/// (en la API, la del usuario autenticado). El autor sale de la identidad, nunca del cuerpo del pedido.
/// </summary>
public interface IAutorActual
{
    /// <summary>El nombre de la cuenta. Si no hay identidad, lanza: sin autor no se escribe.</summary>
    string NombreDeCuenta { get; }
}
```

```csharp
// src/EJ-N2.11.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Trazabilidad;

/// <summary>Antes de cada SaveChanges, anota el autor en los tramos que se dan de alta o se modifican.</summary>
public class AutorInterceptor : SaveChangesInterceptor
{
    private readonly IAutorActual _autor;

    public AutorInterceptor(IAutorActual autor) => _autor = autor;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        AnotarAutor(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        AnotarAutor(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void AnotarAutor(DbContext? context)
    {
        if (context is null)
            return;

        foreach (var entrada in context.ChangeTracker.Entries<Tramo>())
        {
            if (entrada.State == EntityState.Added)
            {
                entrada.Property(ColumnasDeTrazabilidad.AutorDelAlta).CurrentValue = _autor.NombreDeCuenta;
                entrada.Property(ColumnasDeTrazabilidad.AutorDeLaModificacion).CurrentValue = _autor.NombreDeCuenta;
            }
            else if (entrada.State == EntityState.Modified)
            {
                entrada.Property(ColumnasDeTrazabilidad.AutorDeLaModificacion).CurrentValue = _autor.NombreDeCuenta;
            }
        }
    }
}
```

El interceptor lee los estados `Added` y `Modified` del seguimiento de cambios ([T-N2.7.2](#t-n2-7-2)). Mientras no exista la identidad, el autor es uno que no inventa nada:

```csharp
// src/EJ-N2.11.Tramos.Infrastructure/Persistence/Trazabilidad/SinAutor.cs
using Tramos.Application;

namespace Tramos.Infrastructure.Persistence.Trazabilidad;

/// <summary>El autor cuando todavía nadie dijo quién escribe: no inventa uno, lanza.</summary>
public class SinAutor : IAutorActual
{
    public string NombreDeCuenta => throw new InvalidOperationException(
        "No hay autor: falta registrar IAutorActual con la identidad de quien escribe. Sin autor no se escribe.");
}
```

Y en `DependencyInjection.cs` de Infrastructure, el contexto lleva el interceptor, y `SinAutor` queda registrado sólo si nadie registró otro (`TryAddScoped`):

```csharp
services.AddDbContext<TramosDbContext>((proveedor, opciones) => opciones
    .UseNpgsql(cadenaDeConexion ?? throw new InvalidOperationException(
        "Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos)."))
    .AddInterceptors(proveedor.GetRequiredService<AutorInterceptor>()));

services.TryAddScoped<IAutorActual, SinAutor>();
services.AddScoped<AutorInterceptor>();
```

**3. Lo que EF Core no genera, escrito a mano en la migración.** `dotnet ef migrations add Trazabilidad` generó las cinco columnas ([U-N2.3](#u-n2-3)); al final de `Up` se sumó este SQL con `migrationBuilder.Sql` (el `.Designer.cs` y la instantánea no se tocan). Es el que la herramienta muestra al leer la migración antes de aplicarla (`SALIDA.md`, paso 3):

```sql
ALTER TABLE "Tramos" ALTER COLUMN "AutorDelAlta" DROP DEFAULT,
                     ALTER COLUMN "AutorDeLaModificacion" DROP DEFAULT;

DO $$
BEGIN
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_aplicacion') THEN
    CREATE ROLE tramos_aplicacion NOLOGIN;
  END IF;
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
    CREATE ROLE tramos_qgis NOLOGIN;
  END IF;
END $$;

GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;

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

Leído por partes: `DO $$ … $$` corre un bloque de código una sola vez, al aplicar la migración, y aquí crea los roles sólo si no existen; los roles `NOLOGIN` son grupos, no cuentas (las cuentas de cada persona o programa se suman a uno de ellos); ninguno de los dos tiene `DELETE` ([T-N2.5.2](#t-n2-5-2)); la función está escrita en `plpgsql`, el lenguaje de procedimientos de PostgreSQL, donde `:=` asigna un valor y `TG_OP` es la «operation for which the trigger was fired» ([*Trigger Functions*](https://www.postgresql.org/docs/18/plpgsql-trigger.html)), aquí `'INSERT'` o `'UPDATE'`; el disparador pone las dos fechas con el reloj de la base, en una modificación repone la fecha y el autor del alta que ya estaban, y a quien no es la aplicación le pone su propio nombre. Al principio de `Down`, lo que lo deshace: `DROP TRIGGER`, `DROP FUNCTION` y `REVOKE`, y después borra las cinco columnas; los roles quedan, porque son del servidor y pueden servir a otras bases. El SQL que genera `dotnet ef migrations script Trazabilidad Inicial` trae eso mismo, más el `DELETE` de la fila de `Trazabilidad` en el historial, y ningún `DROP ROLE` (`SALIDA.md`, paso 12); aplicarlo sobre una base no se corrió: SIN VERIFICAR.

⚠ **Los permisos de la tabla entera son una simplificación.** `GRANT SELECT, INSERT, UPDATE ON "Tramos"` les da a las dos vías todas las columnas. EJ-N2.11 no trae la línea del tramo, y para mostrar la trazabilidad alcanza; pero contradice lo que enseña [T-N2.2.2](#t-n2-2-2), los permisos por columna, y la tabla de cuentas del Plan, que a la cuenta de técnico le niega «Modificar otros datos» (Anexo C, «Qué puede hacer cada cuenta»). Con este permiso, la cuenta de QGIS podría cambiar la superficie o deshacer una baja; no se midió: SIN VERIFICAR. Cuando el ejemplo se junte con la línea de EJ-N2.10, rigen los permisos por columna de [T-N2.2.2](#t-n2-2-2).

⚠ **Trampa: el valor por defecto `''` de los autores.** La migración generada agrega los autores con `NOT NULL DEFAULT ''`, para que las filas que ya existían reciban la columna obligatoria. Si se deja, una fila sin autor entra con autor vacío: en una corrida anterior al `DROP DEFAULT`, la prueba `Falla_sin_autor_no_se_escribe` quedó en rojo con `Expected: <Npgsql.PostgresException> But was: null` (`SALIDA.md`, «Lo que sirve a quien escribe»). Por eso el SQL a mano empieza quitándolo. Las filas que ya existían antes de la migración quedarían con autor vacío, porque la columna se agrega con ese valor por defecto: se deduce del código generado, no se midió (SIN VERIFICAR). Es un dato que no se puede inventar.

**4. Las pruebas, una por vía.** Doce pruebas con base, en `tests/EJ-N2.11.Tramos.Infrastructure.Tests/ConBase/TrazabilidadTests.cs`, con la categoría `Base`. Cada una crea la base, la migra con la cuenta de administración y crea las dos cuentas de login. Ésta es la preparación, la parte de la clase que no es una prueba (sin los `using`):

```csharp
[Category("Base")]
[NonParallelizable]
public class TrazabilidadTests
{
    private const string CuentaDeLaAplicacion = "app_tramos";
    private const string CuentaDeQgis = "carla_qgis";
    private const string ClaveDePrueba = "guias"; // ILUSTRATIVA, sólo para el contenedor de prueba

    private string _administrador = "";
    private string _aplicacion = "";
    private string _qgis = "";
    private readonly RegistroDeSql _sql = new();

    [OneTimeSetUp]
    public void LeerLaConexion()
    {
        _administrador = Environment.GetEnvironmentVariable(BaseMigradaTests.Variable) ?? "";
        if (_administrador == "")
            Assert.Ignore($"Sin base: falta la variable {BaseMigradaTests.Variable}.");
        _aplicacion = ConCuenta(CuentaDeLaAplicacion);
        _qgis = ConCuenta(CuentaDeQgis);
    }

    private string ConCuenta(string cuenta) =>
        new NpgsqlConnectionStringBuilder(_administrador) { Username = cuenta, Password = ClaveDePrueba }.ConnectionString;

    /// <summary>Un contexto de la aplicación: su cuenta de base y el autor que da la identidad.</summary>
    private TramosDbContext DeLaAplicacion(IAutorActual autor) =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(_aplicacion)
            .LogTo(_sql.Filtro, _sql.Registrar)
            .AddInterceptors(new AutorInterceptor(autor))
            .Options);

    private TramosDbContext DeLaAplicacion(string autor) => DeLaAplicacion(new AutorFijo(autor));

    [SetUp]
    public async Task BaseMigradaConCuentasAsync()
    {
        _sql.Mostrar = false;
        // Las conexiones que quedaron abiertas en el pool, con otra cuenta, no dejarían borrar la base.
        NpgsqlConnection.ClearAllPools();
        await using (var db = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>()
                         .UseNpgsql(_administrador).Options))
        {
            await db.Database.EnsureDeletedAsync();
            await db.Database.MigrateAsync();
            db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
            db.Rutas.AddRange(
                Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
                Ruta.Crear("RN9998", "Ruta del puerto", 1),
                Ruta.Crear("RH0001", "Ruta del sur", 2));
            await db.SaveChangesAsync();
        }
        await EjecutarAsync(_administrador, $"""
            DO $$
            BEGIN
              IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = '{CuentaDeLaAplicacion}') THEN
                CREATE ROLE {CuentaDeLaAplicacion} LOGIN PASSWORD '{ClaveDePrueba}' IN ROLE tramos_aplicacion;
              END IF;
              IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = '{CuentaDeQgis}') THEN
                CREATE ROLE {CuentaDeQgis} LOGIN PASSWORD '{ClaveDePrueba}' IN ROLE tramos_qgis;
              END IF;
            END $$;
            """);
        _sql.Mostrar = true;
        _sql.Limpiar();
    }

    [TearDown]
    public void CerrarLasConexiones() => NpgsqlConnection.ClearAllPools();
```

Las tres cadenas salen de una sola variable, la de administración: `ConCuenta` copia esa cadena y le cambia el usuario y la clave. `CREATE ROLE … LOGIN … IN ROLE` crea una cuenta que puede abrir sesión y la suma al rol que creó la migración; es lo que en el proyecto hace quien administra la base, una vez, con una clave que no va al repositorio. `RegistroDeSql` y `AutorFijo` son ayudantes de las pruebas: el primero imprime el SQL que manda EF Core ([T-N2.8.3](#t-n2-8-3)), y el segundo es un `IAutorActual` que devuelve el nombre que se le da.

Ésta es la prueba de la vía QGIS, entera:

```csharp
[Test]
public async Task Alta_desde_QGIS_firma_con_la_cuenta_de_la_persona_aunque_la_fila_traiga_otro_autor()
{
    var id = Guid.NewGuid();
    // Como lo guardaría QGIS, con la cuenta de la persona; la fila trae otro autor y otra fecha, y no trae la baja.
    await EjecutarAsync(_qgis, $"""
        INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo",
                              "FechaDeAlta", "AutorDelAlta", "AutorDeLaModificacion")
        VALUES ('{id}', 'RN99990030', 2, 12.5, 20, 'RN9999', '2000-01-01T00:00:00Z', 'ana.carga', 'ana.carga')
        """);

    var fila = await TrazaAsync(id);
    Linea($"QGIS mandó «ana.carga» y 2000-01-01; en la base: {fila}");
    Assert.That(fila.AutorDelAlta, Is.EqualTo(CuentaDeQgis));
    Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(CuentaDeQgis));
    Assert.That(fila.FechaDeAlta.Year, Is.Not.EqualTo(2000));
    Assert.That(fila.DadoDeBaja, Is.False);
}
```

`EjecutarAsync`, `TrazaAsync` y `Linea` son ayudantes del mismo archivo: mandan SQL con una cuenta, leen las cuatro columnas de una fila e imprimen una línea. Lo que salió (`SALIDA.md`, paso 8), por vía. Es un extracto: se omiten las consultas previas al alta y los valores de los parámetros `@p0` a `@p7`, y los dos rótulos `--` son agregados:

```text
-- la aplicación, con el caso de uso del alta y el autor «ana.carga»
SQL> INSERT INTO "Tramos" ("Id", "AutorDeLaModificacion", "AutorDelAlta", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7)
     RETURNING "DadoDeBaja", "FechaDeAlta", "FechaDeModificacion";
En la base: RN99990020 · alta 2026-12-09T10:04:19.0084090+00:00 por ana.carga · modificación 2026-12-09T10:04:19.0084090+00:00 por ana.carga · baja = False
Reloj de la base antes del alta: 2026-12-09T10:04:18.7705650+00:00; después: 2026-12-09T10:04:19.0190640+00:00

-- QGIS, con la cuenta carla_qgis
QGIS mandó «ana.carga» y 2000-01-01; en la base: RN99990030 · alta 2026-12-09T10:04:19.1505760+00:00 por carla_qgis · modificación 2026-12-09T10:04:19.1505760+00:00 por carla_qgis · baja = False
```

El `INSERT` de la aplicación no nombra ninguna fecha y las lee de vuelta con `RETURNING`; la fecha de alta quedó entre las dos lecturas del reloj de la base, y en el alta las dos fechas son iguales. QGIS mandó otro autor y una fecha del año 2000, y la base guardó su cuenta y su reloj. Las otras pruebas de la trazabilidad, con su línea de salida:

| Prueba | Qué muestra | Salida (`SALIDA.md`, paso 8) |
| --- | --- | --- |
| `La_fecha_la_pone_la_base_aunque_quien_escribe_mande_otra` | La cuenta de la aplicación, por SQL, manda `2000-01-01` en las dos fechas | `Mandó 2000-01-01; en la base: RN99990020 · alta 2026-12-09T10:04:19.8895290+00:00 por ana.carga …` |
| `Corregir_desde_la_aplicacion_cambia_la_ultima_modificacion_y_no_toca_el_alta` | HC-4: `beto.carga` corrige con `Tramo.Corregir`; el `UPDATE` sólo nombra lo que cambió y el autor | `Después de la corrección: RN99990020 · alta …19.4394910… por ana.carga · modificación …19.4449500… por beto.carga` |
| `La_aplicacion_no_pisa_a_QGIS_ni_QGIS_a_la_aplicacion` | Cada vía corrige un tramo de la otra; QGIS intenta además cambiar el autor del alta | `Cargado por QGIS, corregido por la aplicación: … alta … por carla_qgis · modificación … por beto.carga`; `Cargado por la aplicación, corregido por QGIS: … alta … por ana.carga · modificación … por carla_qgis` |
| `Para_la_base_es_la_aplicacion_quien_esta_en_el_rol_tramos_aplicacion` | Quién es «la aplicación» para el disparador, y los permisos de la tabla | `app_tramos · superusuario = false · ¿es la aplicación? true`; `carla_qgis · … false`; `postgres · superusuario = true · ¿es la aplicación? true`; `tramos_aplicacion · INSERT, SELECT, UPDATE` |

`Tramo.Corregir`, la operación de HC-4, se suma al dominio en este ejemplo, con las mismas reglas del alta y sus dos pruebas sin base en `CorreccionYBajaTests.cs`:

```csharp
// Se suma a src/EJ-N2.11.Tramos.Domain/Tramo.cs
/// <summary>
/// Corrige la superficie y las progresivas (historia HC-4), con las mismas reglas que el alta. No guarda los
/// valores anteriores: quién corrigió y cuándo lo anota la persistencia, no el tramo.
/// </summary>
public void Corregir(Superficie superficie, decimal progresivaOrigenKm, decimal progresivaDestinoKm)
{
    if (DadoDeBaja)
        throw new DomainException("Un tramo dado de baja no se corrige.");
    RevisarSuperficieYProgresivas(superficie, progresivaOrigenKm, progresivaDestinoKm);

    Superficie = superficie;
    ProgresivaOrigenKm = progresivaOrigenKm;
    ProgresivaDestinoKm = progresivaDestinoKm;
}
```

`RevisarSuperficieYProgresivas` son las reglas que ya usaba `Crear`, sacadas a un método privado para que las dos operaciones las compartan.

**Las fallas provocadas** (`SALIDA.md`, paso 8; ninguna cambia un archivo):

```text
Sin identidad: InvalidOperationException: No hay autor: falta registrar IAutorActual con la identidad de quien escribe. Sin autor no se escribe.
Comandos SQL enviados: 0
La cuenta de la aplicación, sin autor: SqlState 23502, columna AutorDeLaModificacion: null value in column "AutorDeLaModificacion" of relation "Tramos" violates not-null constraint
Sin el disparador, QGIS mandó «ana.carga» y 2000-01-01; en la base: RN99990030 · alta 2000-01-01T00:00:00.0000000+00:00 por ana.carga · modificación 2026-12-09T10:04:19.7321030+00:00 por ana.carga · baja = False
```

La primera es la aplicación sin identidad: falla antes de mandar nada a la base. La segunda, la cuenta de la aplicación por SQL sin autor: la base la rechaza con 23502, el código de PostgreSQL para un nulo en una columna obligatoria. La tercera apaga el disparador dentro de la prueba (`ALTER TABLE "Tramos" DISABLE TRIGGER …`, y lo vuelve a prender al terminar): QGIS firma como `ana.carga` y elige la fecha del alta. Es la prueba de que la regla vive en el disparador y no en otra parte. La fecha de modificación de esa fila no es del año 2000 porque QGIS no la mandó y la columna tomó su valor por defecto.

⚠ **El superusuario cuenta como la aplicación.** `postgres` es superusuario, y para `pg_has_role` pertenece a todos los roles: el disparador le cree el autor que mande. En EJ-N2.7 y en los ejemplos anteriores, la aplicación y las pruebas entran como `postgres` ([T-N2.2.2](#t-n2-2-2), «Una advertencia sobre los ejemplos»); con esa cuenta, cualquiera que tenga la cadena de conexión firma por otro. La aplicación del proyecto entra con una cuenta del rol `tramos_aplicacion`, nunca como superusuario. Y el superusuario no es el único riesgo: quien tenga la cadena de `app_tramos` también firma por cualquiera, porque la base le cree a esa cuenta. Esa cadena es un secreto; el Plan lo dice para todas las cuentas: «Las contraseñas no se guardan en el repositorio» (Anexo C, «Qué puede hacer cada cuenta»). Dónde va la cadena lo muestra [T-N2.2.2](#t-n2-2-2).

**Un límite que la base no cubre.** La base no valida el formato del código del tramo, sólo su largo y que no se repita (`Caso-De-Estudio.md` §8). QGIS puede guardar `RX12`, y la aplicación, que al leer reconstruye el código con su conversor y vuelve a comprobar el formato ([T-N2.1.1](#t-n2-1-1)), falla en la consulta entera, no sólo en esa fila (prueba `Limite_un_codigo_mal_formado_que_entro_por_QGIS_hace_fallar_la_consulta_de_la_aplicacion`, `SALIDA.md`, paso 8):

```text
Leer todos los tramos: DomainException: El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
```

Una fila mal formada que entró por QGIS rompe la lectura de la aplicación. Llevar la regla del formato a la base lo decide el capítulo que integra QGIS en los Bloques ([U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3), complemento de Mapas); hasta entonces, es un límite declarado.

**La prueba de autor con identidad, en EJ-N3.15.** EJ-N2.11 prueba la vía de la aplicación con un autor fijo (`AutorFijo`, una implementación de `IAutorActual` de las pruebas), porque en esta unidad nadie dice todavía qué persona escribe. La prueba de que un pedido que trae otro autor en el cuerpo guarda el de la identidad (HC-8, segundo criterio) está en EJ-N3.15, el ejemplo de [T-N3.6.1](Arquitectura-NET-Clean-3-API.md#t-n3-6-1) (`Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/`, revisión `aa7a889`): suma a la API el ingreso y los niveles de EJ-N3.11 ([U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3) y [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4)) y un adaptador, `AutorDeLaSesion`, que implementa este mismo `IAutorActual` con el nombre de la persona autenticada; el interceptor y el disparador son los de esta sección, sin cambios. EJ-N2.11 no la repite. Son dos pruebas de `tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs`, con la categoría `Base`: `El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo` y `Cada_cuenta_de_carga_firma_con_su_nombre`. La cuenta `operador` manda un alta con tres autores ajenos en el cuerpo; la API responde 201, y la fila, leída en la base, queda firmada por `operador` (`SALIDA.md` de EJ-N3.15, paso 6, recortado):

La salida está en [T-N3.6.1](Arquitectura-NET-Clean-3-API.md#t-n3-6-1), parte 4, y en la `SALIDA.md` de EJ-N3.15: un `POST` que trae otro autor en el cuerpo responde 201, la fila queda firmada por la cuenta de la sesión, y las dos pruebas pasan.

Para correrlas, levantá la base y el contenedor del SDK con las dos órdenes `docker run` de [T-N3.6.1](Arquitectura-NET-Clean-3-API.md#t-n3-6-1), parte 4 («Cómo se corre»); el SDK queda abierto en la carpeta del ejemplo. Dentro, compilá, dale a las pruebas su base y corré las dos (`SALIDA.md`: «Contenedores» y pasos 1, 5 y 6):

```bash
dotnet tool restore
dotnet build EJ-N3.15-Autor-Sin-Suplantacion.slnx
export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test tests/EJ-N3.15.Tramos.WebAPI.Tests --no-build \
  --filter "FullyQualifiedName~AutorSinSuplantacionTests|FullyQualifiedName~AutorDeLaSesionTests" \
  --logger "console;verbosity=normal"
```

La falla provocada es la del paso 7 de esa `SALIDA.md`: si la API toma el autor del cuerpo, la misma alta responde 201 y la fila queda firmada `consulta`, una cuenta que ni siquiera puede dar de alta; las dos pruebas se ponen en rojo, y también la que revisa que el contrato no tenga campo de autor (`Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor`). Una diferencia con lo que midió EJ-N2.11: en EJ-N3.15 la aplicación entra como `postgres`, que para el disparador cuenta como la aplicación (el aviso del superusuario, arriba). La prueba muestra entonces lo que hace la aplicación; lo que hace la base con la cuenta `app_tramos` es lo que midió EJ-N2.11.

**Límite: una escritura sin `SaveChanges`.** La prueba `Limite_ExecuteUpdate_no_pasa_por_el_interceptor_y_queda_el_autor_anterior` (EJ-N2.11, `TrazabilidadTests.cs`) da de alta un tramo como `ana.carga` y lo corrige como `beto.carga`, con la cuenta de la aplicación, pero con `ExecuteUpdate` en lugar de cargar el tramo y confirmar:

```csharp
var filas = await db.Tramos.Where(t => t.Id == id)
    .ExecuteUpdateAsync(s => s.SetProperty(t => t.Superficie, Superficie.NoPavimentada));
```

La salida (`SALIDA.md`, paso 13, extracto):

```text
Después del alta:            RN99990020 · alta 2026-12-09T13:02:54.3735940+00:00 por ana.carga · modificación 2026-12-09T13:02:54.3735940+00:00 por ana.carga · baja = False
SQL> UPDATE "Tramos" AS t
     SET "Superficie" = @p
     WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
ExecuteUpdate devolvió 1
Después de ExecuteUpdate:    RN99990020 · alta 2026-12-09T13:02:54.3735940+00:00 por ana.carga · modificación 2026-12-09T13:02:54.4580510+00:00 por ana.carga · baja = False
```

EF Core manda un `UPDATE` directo, sin pasar por `SaveChanges`, así que el interceptor no anota a `beto.carga`; el disparador no le pone autor a la cuenta de la aplicación, y la fila queda firmada por `ana.carga`, sin error. La fecha de modificación sí cambia: la pone la base. El filtro de la baja también llega a ese `UPDATE` (`WHERE NOT (t."DadoDeBaja")`): un tramo dado de baja no se toca así.


#### 5. Preguntas guía

- ¿Qué fecha vale, la del cliente o la del servidor? Y si el servidor de la aplicación y el de la base no tienen la misma hora, ¿cuál elegís, y qué vía no ve la otra?
  - *Pista:* el segundo bloque de [T-N2.5.1, parte 2](#t-n2-5-1) y la prueba de QGIS de la parte 4 (paso 8).
- ¿Qué prueba muestra que nadie firma por otro? Nombrá una por vía, y la falla provocada que demuestra que la regla está donde decís.
  - *Pista:* «4. Las pruebas, una por vía» y «Las fallas provocadas», en [T-N2.5.1, parte 4](#t-n2-5-1) (paso 8).
- Te pasan una base donde la aplicación se conecta como `postgres`. ¿Qué garantiza todavía la trazabilidad, y qué no?
  - *Pista:* el aviso ⚠ «El superusuario cuenta como la aplicación», en [T-N2.5.1, parte 4](#t-n2-5-1), y la fila de administración del anexo (parte 7).
- Un compañero agrega un caso de uso nuevo que modifica tramos. ¿Qué tiene que hacer para que lleve el autor? ¿Y si escribe con SQL propio, sin `SaveChanges`?
  - *Pista:* el último bloque de [T-N2.5.1, parte 2](#t-n2-5-1) (el interceptor) y «Límite: una escritura sin `SaveChanges`» en la parte 4 (paso 13).
- ¿Cuándo no aplica? Cuando a la tabla le escribe una sola vía, la aplicación: entonces la regla puede vivir sólo en el interceptor, y el disparador no aporta. Y cuando lo que se necesita es saber qué decía antes cada dato: eso es un historial, que esta sección no construye.
  - *Pista:* el primer bloque de [T-N2.5.1, parte 2](#t-n2-5-1), la parte 3 y los puntos clave de la parte 6.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La fecha la manda el panel con `DateTime.Now` | La pone la base con `now()`, y la prueba manda una fecha falsa y comprueba que no quedó |
| El autor llega en el cuerpo del pedido «para que QGIS también lo mande» | La aplicación lo toma de la identidad; a QGIS lo firma la base con su cuenta |
| «El interceptor pone el autor, alcanza» | El interceptor cubre lo que la aplicación guarda con `SaveChanges`; el disparador cubre a todos, y una prueba lo apaga para mostrar qué pasa sin él |
| Las pruebas de la trazabilidad corren como `postgres` | Corren con una cuenta por vía, y una prueba dice quién cuenta como la aplicación |
| El autor vacío pasa como válido | Sin autor no se escribe: falla antes del SQL y, en un alta por SQL, con 23502 |

**Antipatrones.** Guardar los valores anteriores en la misma fila «por las dudas» (es otro artefacto, un historial); dejar el `DEFAULT ''` que pone la migración generada; poner las columnas de la trazabilidad como propiedades públicas de `Tramo`, que cualquier caso de uso podría pisar; confiar en una regla de la aplicación para datos que QGIS escribe directo.

**Puntos clave.**
- La trazabilidad son cuatro columnas: fecha y autor del alta y de la última modificación; no es un historial.
- La fecha es la del reloj de la base, la del comienzo de la transacción; el alta no se reescribe nunca.
- La aplicación firma con el autor de la identidad en cada `SaveChanges`, y la base sólo le cree a la cuenta del rol de la aplicación; a cualquier otra cuenta la firma con su nombre.
- `ExecuteUpdate` y el SQL propio no pasan por el interceptor: cómo llevan el autor lo decide el ADR.
- Lo que tiene que valer para QGIS vive en la base, en un disparador que viaja en la migración.
- Una prueba por vía, contra la base real, con su falla provocada.

#### 7. Anexo

La tabla de trazabilidad por vía, el artefacto de esta sección. No tiene archivo propio en la guía; se completa una por tabla que lleve trazabilidad. Ésta es la del tramo, con lo que midió EJ-N2.11:

| Vía (cuenta, rol) | Quién pone la fecha | Quién pone el autor | ¿Puede cambiar el alta? | ¿Puede borrar? | ¿Puede revertir la baja? | Prueba que lo muestra |
| --- | --- | --- | --- | --- | --- | --- |
| Aplicación (`app_tramos`, `tramos_aplicacion`) | La base (`now()`) | La aplicación, desde `IAutorActual` en cada `SaveChanges`; la base lo acepta. Con `ExecuteUpdate`, queda el anterior | No: el disparador lo repone | No: 42501 | Desde el dominio, no; por SQL con su cuenta, sí, por permiso (no medido) | `Alta_desde_la_aplicacion…`, `Corregir_desde_la_aplicacion…`, `Limite_ExecuteUpdate…` |
| QGIS (`carla_qgis`, `tramos_qgis`) | La base (`now()`) | La base: `session_user` | No: el disparador lo repone | No: sin `DELETE` (no medido con esta cuenta) | Sí, por permiso de tabla entera (no medido) | `Alta_desde_QGIS…`, `La_aplicacion_no_pisa_a_QGIS…` |
| Administración (superusuario) | La base, mientras el disparador esté prendido | La que mande: cuenta como la aplicación | Sí: puede apagar el disparador | Sí, por ser superusuario (no medido) | Sí, por ser superusuario (no medido) | `Para_la_base_es_la_aplicacion…`, `Falla_sin_el_disparador…` |

| Columna | Pregunta que la completa |
| --- | --- |
| Vía | ¿Qué programas escriben en esta tabla, y con qué cuenta de la base entra cada uno? |
| Quién pone la fecha | ¿Qué reloj ven todas las vías? |
| Quién pone el autor | ¿La base conoce a la persona por su cuenta, o tiene que creerle a un programa que firma por muchas? |
| ¿Puede cambiar el alta? | ¿Qué pieza repone la fecha y el autor del alta en una modificación? |
| ¿Puede borrar? | ¿La baja es lógica, y el permiso lo impide? ([T-N2.5.2](#t-n2-5-2)) |
| ¿Puede revertir la baja? | ¿Qué permiso por columna le impide volver la marca a falso? ([T-N2.2.2](#t-n2-2-2)) |
| Prueba que lo muestra | ¿Qué prueba, con qué cuenta, falla si la regla se rompe? |

**Lista de verificación.**
- [ ] Las cuatro columnas existen y son propiedades en la sombra; los autores no tienen valor por defecto.
- [ ] El `INSERT` y el `UPDATE` de la aplicación no nombran las fechas (se ve en el SQL registrado).
- [ ] Hay una prueba por vía, cada una con su cuenta, y ninguna corre como superusuario.
- [ ] Una prueba apaga el disparador y muestra lo que pasa sin él.
- [ ] Sin identidad, la aplicación no escribe; en un alta por SQL, la base devuelve 23502.
- [ ] Ninguna escritura de la tabla usa `ExecuteUpdate` ni SQL propio, o el ADR dice cómo lleva el autor.
- [ ] La migración trae roles, permisos y disparador, y su `Down` deshace el disparador, la función y los permisos (los roles quedan).
- [ ] El autor no se muestra sin sesión ni va en una capa publicada.

**Fuentes.**
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/` (`README.md` y `SALIDA.md`, 2026-12-09; revisión `aa7a889`).
- Documentación de PostgreSQL 18, [*Trigger Functions*](https://www.postgresql.org/docs/18/plpgsql-trigger.html), [*System Information Functions*](https://www.postgresql.org/docs/18/functions-info.html) y [*Date/Time Functions and Operators*](https://www.postgresql.org/docs/18/functions-datetime.html), consultadas el 2026-12-09.
- Microsoft Learn, [*Interceptors - EF Core*](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors) (`updated_at` 2026-10-16), [*ExecuteUpdate and ExecuteDelete - EF Core*](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete) (`updated_at` 2026-06-24) y [*Transactions - EF Core*](https://learn.microsoft.com/en-us/ef/core/saving/transactions) (`updated_at` 2026-08-31), consultadas el 2026-12-09.
- Plan de Trabajo de la PPS: §2.4, Anexo A.3, Anexo B («Definición de terminado», punto 5) y Anexo C («Trazabilidad» y «Qué puede hacer cada cuenta»).
- Spring Data JPA 4.2.0, [*Auditing*](https://docs.spring.io/spring-data/jpa/reference/auditing.html), consultada el 2026-12-09.

<a id="t-n2-5-2"></a>
### T-N2.5.2 Baja lógica

Marca PPS: complementario · Escenarios: E1, E2, E3 · Ejemplos: EJ-N2.11 (AC: la baja del tramo, corrida el 2026-12-09, con `SALIDA.md`; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A retirar un tramo sin borrarlo: que deje de aparecer en las consultas de la aplicación, que siga en la base y que ninguna vía pueda borrarlo de verdad.

**Qué se necesita.** La trazabilidad de [T-N2.5.1](#t-n2-5-1), con sus roles y permisos; la consulta de sólo lectura de [T-N2.1.5](#t-n2-1-5).

Un tramo puede dejar de existir en el camino (se lo absorbe otra ruta, se lo cargó por error), pero el organismo tiene que poder decir que existió, quién lo cargó y quién lo retiró. El Plan de Trabajo de la PPS define la baja lógica como «Marca de inactividad de un registro, que lo conserva en la base en lugar de borrarlo» (Anexo I, Glosario), y en el criterio de cierre de la etapa base pide demostrarla así, para un elemento del inventario: «Da de baja lógica un elemento, que deja de verse en las consultas y en el mapa pero se conserva en la base» (Anexo B). Para el tramo vale lo mismo. Esta sección hace dos partes: la marca y el permiso que impide borrar, en la base; y el filtro que la saca de las consultas, en la aplicación. Lo tercero, el mapa, no se resuelve con el filtro, porque QGIS no lo ve.

#### 2. Definición

**¿Cómo retiro un activo sin perder que existió?**

**Respuesta: con una baja lógica, una marca en la fila (`DadoDeBaja`) que la retira del uso y la deja en la base, y sin permiso de borrar para ninguna vía.**

Resuelve retirar sin perder: la fila conserva sus datos y su trazabilidad, y la modificación que la dio de baja queda firmada como cualquier otra ([T-N2.5.1](#t-n2-5-1)). Dar de baja es una decisión del negocio, por eso la marca y el método `DarDeBaja` están en `Tramo` (Domain); cómo se esconden los retirados al consultar es de Infrastructure. **Qué no es:** el borrado. Un `DELETE` saca la fila de la tabla, y con ella todo lo que decía; la cuenta de la aplicación, que según el Plan no puede «borrar físicamente registros de red e inventario» (Anexo C, «Qué puede hacer cada cuenta»), no tiene ese permiso. Tampoco es un estado del tramo que el usuario cambia y vuelve a cambiar: en EJ-N2.11 la baja no tiene vuelta atrás en el dominio. Quién puede dar de baja (qué nivel) no lo fija la versión del caso (`Caso-De-Estudio.md` §6): esta sección no construye su endpoint.

**¿Cómo consigo que ninguna consulta de la aplicación tenga que acordarse de saltear los retirados?**

**Respuesta: con un filtro global de EF Core, `HasQueryFilter`, que agrega la condición a toda consulta sobre la entidad y que una consulta puede apagar con `IgnoreQueryFilters`.**

Microsoft lo describe para este caso: «Global query filters can be used to filter out soft-deleted rows by default, while still allowing you to access them in specific places by disabling the filter for a specific query», y «Filters may be disabled for individual LINQ queries by using the IgnoreQueryFilters operator» ([*Global Query Filters*](https://learn.microsoft.com/en-us/ef/core/querying/filters)). *Soft deletion* es el nombre en inglés de la baja lógica. Resuelve el olvido: con el filtro, una consulta nueva ya nace sin los retirados. **Qué no es:** una regla de la base. El filtro vive en el modelo de EF Core y aparece como un `WHERE` en el SQL que arma EF; en la base no queda nada (el anexo de mapeos, fila 12, lo midió con el bacheo de EJ-N2.15). Quien lee la tabla sin EF Core, como QGIS, ve todas las filas. Tampoco es una consulta de sólo lectura ([T-N2.1.5](#t-n2-1-5)): `AsNoTracking` cambia el seguimiento, no qué filas vuelven.

El artefacto que deja esta sección, la lista de qué consultas usan el filtro y cuáles lo apagan, es el que usa la pregunta de la capa publicada: ¿qué abre en QGIS quien sólo consulta, para ver lo mismo que la aplicación? ([T-N9.3.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Un tramo dado de baja no aparece en la consulta de tramos ni se encuentra por su id; su código sigue ocupado | C3: la baja del tramo es del Bloque 1 (porción A, tarea 6: «En el Bloque 1: la baja lógica») |
| E2 | Las bajas de los activos (porción B, tarea 6: «En el Bloque 1: las bajas lógicas»): el bacheo lleva la misma marca y el mismo filtro | El filtro del bacheo se midió en EJ-N2.15 (anexo de mapeos, fila 12); su trazabilidad está en la integración ID-1, desde el incremento I4, con su salida (`SALIDA-I4.md`) |
| E3 | QGIS ve las filas dadas de baja con su marca, porque lee la tabla sin EF Core | Lo que «desaparece del mapa» lo resuelve la capa publicada, sin bajas ([T-N9.3.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-3)) |
| E4 | La marca, su valor por defecto y la falta de `DELETE` viajan en la migración | — |
| E5, E6 · No aplica | E5 y E6 no tienen base propia en la guía 1 | — |
| E7 | Dónde vive la baja (la marca y el permiso en la base, el filtro en la aplicación) es una decisión de arquitectura: va al ADR de la tarea 3 ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), que sigue abierto en [U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7) | — |

En C1: con B, la regla sale de la historia de la baja, que el caso deja para los Bloques (`Caso-De-Estudio.md` §8); con C, la especificación trae el caso «deja de verse en las consultas y en el mapa pero se conserva en la base» y la guía 2 lo convierte en prueba.

#### 4. Ejemplos concretos

**EJ-N2.11, la baja (AC; ver la apertura).** Precondiciones: las de [T-N2.5.1](#t-n2-5-1). Lo que se suma a EJ-N2.7, en tres lugares.

En el dominio, la marca y el método (`src/EJ-N2.11.Tramos.Domain/Tramo.cs`):

```csharp
/// <summary>
/// Baja lógica: el tramo se retira sin borrarlo. Deja de aparecer en las consultas de la aplicación, pero la fila
/// queda en la base y se sabe que existió. Es una decisión del negocio, y por eso vive aquí; cómo se filtran los
/// dados de baja al consultar es de Infrastructure.
/// </summary>
public bool DadoDeBaja { get; private set; }

/// <summary>Retira el tramo sin borrarlo. Uno dado de baja no se da de baja otra vez.</summary>
public void DarDeBaja()
{
    if (DadoDeBaja)
        throw new DomainException("El tramo ya está dado de baja.");
    DadoDeBaja = true;
}
```

En la configuración del tramo, el valor por defecto (para las filas que llegan sin la marca, como un alta desde QGIS) y el filtro:

```csharp
builder.Property(t => t.DadoDeBaja).HasDefaultValue(false);
builder.HasQueryFilter(t => !t.DadoDeBaja);
```

Y en el repositorio, la pregunta del alta por el código apaga el filtro:

```csharp
// Un tramo dado de baja sigue ocupando su código: el índice único de la base lo cuenta. Por eso esta pregunta
// apaga el filtro de la baja lógica; sin IgnoreQueryFilters, el alta no lo vería y la base respondería 23505.
public Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
    _context.Tramos.IgnoreQueryFilters().AnyAsync(t => t.Codigo == codigo, ct);
```

**El SQL con el filtro y sin él**, impreso por una prueba sin base (`SALIDA.md`, paso 7):

```text
db.Tramos:
SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
FROM "Tramos" AS t
WHERE NOT (t."DadoDeBaja")
db.Tramos.IgnoreQueryFilters():
SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
FROM "Tramos" AS t
```

**La baja contra la base** (prueba `Baja_logica_desaparece_de_las_consultas_de_EF_y_queda_en_la_base`, `SALIDA.md`, paso 8). Se dan de alta `RN99990020` y `RN99990030`, y `beto.carga` da de baja el segundo. Es un extracto: se omiten la lectura previa a la baja y las líneas `SQL>` de las tres consultas:

```text
SQL> UPDATE "Tramos" SET "AutorDeLaModificacion" = @p0, "DadoDeBaja" = @p1
     WHERE "Id" = @p2
     RETURNING "FechaDeModificacion";
     @p2 = 9670184e-a3a9-405f-ba85-dc69f7f5c0e3
     @p0 = 'beto.carga'
     @p1 = True
Las consultas de la aplicación:
  db.Tramos: RN99990020
  GetByIdAsync del dado de baja: null
  db.Tramos.IgnoreQueryFilters(): RN99990020 (baja = False), RN99990030 (baja = True)
Lo que lee QGIS, por SQL y sin la aplicación:
  RN99990020 · DadoDeBaja = false · modificó ana.carga
  RN99990030 · DadoDeBaja = true · modificó beto.carga
```

La baja es un `UPDATE`, firmado por quien la hizo. El filtro alcanza también a `GetByIdAsync`, que devuelve `null`: para la aplicación, el tramo no existe. QGIS ve los dos.

**Falla provocada: la aplicación intenta borrar** (prueba `Falla_la_cuenta_de_la_aplicacion_no_puede_borrar_un_tramo_42501`, con `db.Tramos.Remove(tramo)`):

```text
DELETE con la cuenta de la aplicación: SqlState 42501: permission denied for table Tramos
Filas en Tramos después del intento: 1
```

42501 es «permiso insuficiente» ([T-N2.2.2](#t-n2-2-2)). Con esto la celda «Borrar filas» de la cuenta de la aplicación en la tabla vía × permiso de [T-N2.2.2](#t-n2-2-2), que allí quedó SIN VERIFICAR, tiene una medida en este ejemplo. Con la cuenta de QGIS no se intentó.

⚠ **Trampa: el código de un tramo dado de baja sigue ocupado** (prueba `El_codigo_de_un_tramo_dado_de_baja_sigue_ocupado`). El índice único del código está en la base, y la base no sabe del filtro. Si el alta preguntara con el filtro puesto, no vería al retirado y llegaría a la base:

```text
¿Existe RN99990020? Con el filtro: False; con IgnoreQueryFilters: True
El alta: DomainException: Ya existe un tramo con el código RN99990020.
Sin preguntar: SqlState 23505, IX_Tramos_Codigo: duplicate key value violates unique constraint "IX_Tramos_Codigo"
```

Con `IgnoreQueryFilters`, el caso de uso rechaza el alta con una excepción del dominio, sin escribir; sin preguntar, la base responde 23505, el código de PostgreSQL para una clave repetida, una excepción que el caso de uso no espera. Qué respondería la API en ese caso no se corrió: SIN VERIFICAR. Toda pregunta de unicidad tiene que ver también lo retirado.

#### 5. Preguntas guía

- ¿Qué consulta todavía ve el tramo dado de baja, y por qué? Nombrá una de la aplicación y una de afuera.
  - *Pista:* el segundo bloque de [T-N2.5.2, parte 2](#t-n2-5-2), «La baja contra la base» (parte 4, paso 8) y el anexo de [T-N2.5.1](#t-n2-5-1) para QGIS.
- ¿Qué cuenta no puede borrar físicamente, y con qué salida lo mostrás?
  - *Pista:* «Falla provocada: la aplicación intenta borrar», en [T-N2.5.2, parte 4](#t-n2-5-2), y la columna «¿Puede borrar?» del anexo de [T-N2.5.1](#t-n2-5-1).
- Agregás una consulta «tramos de una ruta»: ¿tenés que acordarte de la baja? ¿Y en una que pregunta si un código está libre?
  - *Pista:* la lista de consultas del anexo de [T-N2.5.2](#t-n2-5-2) (parte 7) y el comentario de `IgnoreQueryFilters` en la parte 4.
- Un tramo se dio de baja por error. ¿Qué le falta a EJ-N2.11 para volver atrás, y quién debería poder hacerlo?
  - *Pista:* la guía no construye la vuelta atrás: se razona con el dominio de «EJ-N2.11, la baja» ([T-N2.5.2, parte 4](#t-n2-5-2)) y la columna «¿Puede revertir la baja?» del anexo de [T-N2.5.1](#t-n2-5-1).
- ¿Cuándo no aplica? Cuando el dato no tiene valor después de retirado y la ley o el organismo no piden conservarlo (un borrador, una fila de prueba): ahí el borrado es más simple. Y cuando la tabla la leen sobre todo otras herramientas sin EF Core: el filtro no las alcanza, y hace falta otra pieza en la base, como la capa publicada.
  - *Pista:* el primer bloque de [T-N2.5.2, parte 2](#t-n2-5-2) y la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Cada consulta escribe `Where(t => !t.DadoDeBaja)` a mano | Un filtro global, y `IgnoreQueryFilters` sólo donde se necesita ver lo retirado |
| «Con el filtro, el tramo desaparece del mapa» | El filtro es de EF Core; el mapa de QGIS necesita la capa publicada |
| La cuenta de la aplicación puede borrar, «pero el código no lo hace» | La cuenta no tiene `DELETE`, y una prueba recibe 42501 |
| El alta pregunta por el código con el filtro puesto | Pregunta con `IgnoreQueryFilters`: el código del retirado sigue ocupado |

**Antipatrones.** Usar `DELETE` y una tabla de «borrados» aparte; creer que el filtro protege la base; olvidar las preguntas de unicidad; esconder la baja en la API sin marcarla en la base.

**Puntos clave.**
- La baja lógica es una marca en la fila y un permiso que impide borrar.
- El filtro global saca lo retirado de toda consulta de EF Core; `IgnoreQueryFilters` lo apaga en una.
- El filtro no está en la base: QGIS y cualquier SQL directo ven todo.
- Lo retirado sigue contando para la unicidad.

#### 7. Anexo

La lista de consultas de la entidad con baja lógica, el artefacto de esta sección, comentada con las del tramo en EJ-N2.11. No tiene archivo propio en la guía.

| Consulta | ¿Usa el filtro? | Por qué |
| --- | --- | --- |
| `GetByIdAsync` (corregir, dar de baja) | Sí | Lo retirado no se corrige ni se vuelve a dar de baja |
| Consulta de tramos (lectura) | Sí | El Plan: «deja de verse en las consultas» |
| `ExistsByCodigoAsync` (alta) | No: `IgnoreQueryFilters` | El código del retirado sigue ocupado en la base |
| Lectura desde QGIS | No existe el filtro | Lee la tabla; la capa publicada es de [T-N9.3.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-3) |

| Columna | Pregunta que la completa |
| --- | --- |
| Consulta | ¿Qué método o qué herramienta lee la tabla? |
| ¿Usa el filtro? | ¿Pasa por EF Core, y apaga el filtro? |
| Por qué | ¿Qué fallaría si viera, o si no viera, lo retirado? |

**Lista de verificación.**
- [ ] La marca está en la entidad y el filtro en la configuración, con valor por defecto para las filas que llegan sin ella.
- [ ] Ninguna vía tiene `DELETE` sobre la tabla, y una prueba recibe 42501.
- [ ] Toda pregunta de unicidad usa `IgnoreQueryFilters`.
- [ ] Una prueba muestra lo que ve la aplicación y lo que ve una lectura directa de la tabla.
- [ ] La baja deja fecha y autor de la modificación ([T-N2.5.1](#t-n2-5-1)).

**Fuentes.**
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/` (`SALIDA.md`, pasos 7 y 8, 2026-12-09; revisión `aa7a889`).
- Microsoft Learn, [*Global Query Filters - EF Core*](https://learn.microsoft.com/en-us/ef/core/querying/filters) (`updated_at` 2026-06-24), consultada el 2026-12-09.
- Plan de Trabajo de la PPS: tarea 6 (porciones A y B), Anexo B (criterio de cierre de la etapa base), Anexo C («Qué puede hacer cada cuenta») y Anexo I (Glosario).

<a id="u-n2-6"></a>
## U-N2.6 Respaldo y restauración

Marca PPS: complementario

**Qué es.** La base del caso ya tiene sus tablas por migraciones ([U-N2.3](#u-n2-3)) y una cuenta por vía, con sus permisos ([T-N2.2.2](#t-n2-2-2)). Si mañana esa base se rompe, las migraciones vuelven a crear las tablas y la semilla del catálogo ([T-N2.4.1](#t-n2-4-1)), pero no los tramos cargados ni los permisos de cada cuenta: ésos se pierden. Este capítulo responde dos preguntas: cómo se guarda una copia de la base que la devuelva como estaba, y qué tiene que haber en un servidor nuevo, que no tiene nada, para que esa copia vuelva con sus dueños y sus permisos. El respaldo programado, cada cuánto y dónde se guarda fuera del servidor, no se trata en la guía.

**Para quién.** El practicante del perfil A del Plan de Trabajo de la PPS (red, mapa y respaldo), que tiene que demostrar el sistema en otra computadora (E4). Para el compromiso alcanza con levantar la base desde cero; el respaldo es de los Bloques de la tarea 7 (contexto C3): «Bloques: capas, cuentas, QGIS, guía, respaldo», con la evidencia «restauración». Los escenarios (E1 a E7) y los contextos (C1 a C5) son los del marco de referencia: [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos).

**Qué deja.** Volcar la base del caso en dos formatos, guardar aparte las cuentas, y restaurarla en un contenedor limpio con los mismos dueños y los mismos permisos, comprobado con una comparación y no con el código de salida. Se comprueba reproduciendo el paso 0 (el esquema) y los guiones 1 a 3 de EJ-N2.12 contra su `SALIDA.md`, y con la cláusula del Plan que evalúa esta unidad: «Restauración en contenedor limpio con permisos intactos».

**Qué hay que saber antes.**
- [U-N2.2](#u-n2-2) (esta guía), en especial [T-N2.2.2](#t-n2-2-2): qué es una cuenta de la base y un permiso, y la tabla vía × permiso del caso.
- [U-N2.3](#u-n2-3) (esta guía): la migración y el script idempotente ([T-N2.3.2](#t-n2-3-2)), que aquí crea el esquema de la base de ayer.
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno, «Contenedores, imágenes, volúmenes»): la imagen de PostGIS ([T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2)) y el volumen nombrado ([T-N6.2.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-3)). Este capítulo los usa y no los vuelve a explicar.
- Leer un guion corto de `bash` (variables, `&&`, redirección con `>`): se da por sabido; ninguna unidad del temario lo enseña (deuda anotada para el temario).
- El conjunto de datos de ejemplo (zonas 1 y 2, rutas `RN9999`, `RN9998` y `RH0001`, tramos `RN99990020` y `RN99990030`) se da hecho en `Caso-De-Estudio.md` §3.1.

**Ejemplo base: EJ-N2.12, la base de ayer en un contenedor limpio.** Atraviesa el capítulo: [T-N2.6.1](#t-n2-6-1) usa su guion 1 (la base de ayer y su volcado) y [T-N2.6.2](#t-n2-6-2) sus guiones 2 y 3 (restaurar sin las cuentas y con ellas).
- **Estado:** AC, construido y corrido el 2026-12-09, con `SALIDA.md`.
- **Qué demuestra:** que el volcado trae tablas, datos, historial de migraciones, dueños y permisos, y no trae las cuentas; que sin las cuentas, y sin `ON_ERROR_STOP`, la restauración con `psql` termina con código 0 y deja la base sin un solo permiso (con `ON_ERROR_STOP` termina con 3); y que con las cuentas creadas antes los dueños y los permisos quedan iguales a los de la base de ayer, con los dos formatos.
- **Precondiciones:** las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403` (el SDK de `global.json`, con la herramienta local `dotnet-ef` 10.0.12) y `postgis/postgis:18-3.7`; la carpeta de EJ-N2.7, de la que sale el esquema sin copiarla. Las cuentas, sus claves y los datos son ILUSTRATIVOS.
- **Resultado esperado:** en el guion 2, 18 errores `role … does not exist` y código 0; en el guion 3, «dueños y permisos: iguales» dos veces, una con `psql` y otra con `pg_restore`.
- **Dónde:** `Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/` del repositorio de guías, con `README.md` (las órdenes) y `SALIDA.md` (pasos 0 a 3.5), corrida del 2026-12-09 con PostgreSQL 18.7 (la versión sale de la cabecera del volcado), imagen `postgis/postgis:18-3.7` con digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (`SALIDA.md`, «Qué se corrió»); revisión `aa7a889`.

```mermaid
flowchart LR
  subgraph A["Contenedor de ayer"]
    O[("base tramos<br/>volumen guias-ej-n2-12-origen")]
  end
  subgraph R["Volumen guias-ej-n2-12-respaldo"]
    S["tramos.sql<br/>texto"]
    D["tramos.dump<br/>personalizado"]
    P["permisos-origen.txt"]
  end
  O -->|pg_dump| S
  O -->|pg_dump --format=custom| D
  O -->|"\dt y \dp"| P
  C["sql/cuentas.sql<br/>en el repositorio"] -->|primero| L[("contenedor limpio")]
  S -->|psql| L
  D -->|pg_restore| L
  L -->|diff con| P
```

El volumen de la base de ayer se borra entre el guion 1 y los otros dos: así se simula que la base se rompió. El respaldo queda en otro volumen, y las cuentas, en un script del repositorio.

**Temas.** [T-N2.6.1 Volcado lógico](#t-n2-6-1) · [T-N2.6.2 Restauración](#t-n2-6-2)

<a id="t-n2-6-1"></a>
### T-N2.6.1 Volcado lógico

Marca PPS: complementario · Escenarios: E4 · Ejemplos: EJ-N2.12 (AC, con `SALIDA.md`, guion 1; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A guardar la base del caso en un archivo que la vuelve a crear como estaba, a elegir entre los dos formatos de ese archivo y a saber qué queda afuera de él.

**Qué se necesita.** Una base con tablas, datos y cuentas con permisos, como la de [T-N2.2.2](#t-n2-2-2), en un contenedor con su volumen ([T-N6.2.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-3)).

Una base se pierde de muchas formas: se borra el volumen, una migración mal leída tira una columna, alguien corre un `DELETE` sin `WHERE`. Las migraciones vuelven a crear las tablas y la semilla del catálogo ([T-N2.4.1](#t-n2-4-1)), pero no los datos cargados después, ni lo que entró desde QGIS, ni los permisos. En EJ-N2.7, la migración `Inicial` deja las tablas vacías (`SALIDA.md` de EJ-N2.12, paso 0). El volcado lógico guarda la base entera en un archivo: estructura, datos, dueños y permisos. Esta sección muestra qué trae ese archivo, línea por línea, en la base del caso, y qué no trae: las cuentas. Lo que no trae es justo lo que la restauración tiene que preparar antes ([T-N2.6.2](#t-n2-6-2)).

#### 2. Definición

**¿Cómo vuelvo a tener la base de ayer si hoy se rompe?**

**Respuesta: con un volcado lógico, un archivo que escribe `pg_dump` con las órdenes que vuelven a crear la base como estaba en el momento de volcarla.**

Resuelve recuperar la base entera, no sólo su forma: la documentación de PostgreSQL lo describe como «a file with SQL commands that, when fed back to the server, will recreate the database in the same state as it was at the time of the dump» (PostgreSQL 18, *SQL Dump*). `pg_dump` es el programa de PostgreSQL que escribe ese archivo; se corre mientras la base está en uso: «It makes consistent exports even if the database is being used concurrently» (PostgreSQL 18, *pg_dump*). **Qué no es:** no es una migración. El script de la migración `Inicial` de EJ-N2.7 sólo crea las tablas vacías y anota la migración en el historial (`SALIDA.md`, paso 0); el volcado de la misma base trae, además, las filas de cada tabla (`COPY`), los dueños (`OWNER TO`) y los permisos (`GRANT`) (paso 1.7). Tampoco es copiar la carpeta de datos del servidor o su volumen: esas copias son «extremely server-version-specific», mientras que la salida de `pg_dump` «can generally be re-loaded into newer versions of PostgreSQL» (*SQL Dump*). El ejemplo no restauró en otra versión: lo segundo queda como cita, sin medir.

**¿En qué forma queda la copia, y qué programa la devuelve a la base?**

**Respuesta: en texto, un script SQL que corre `psql`, o en formato personalizado, un archivo comprimido que sólo lee `pg_restore`.**

`psql` es el cliente de terminal de PostgreSQL: lee órdenes SQL y las manda al servidor. El formato de texto se abre con cualquier editor y se restaura con `psql`. El personalizado (`pg_dump --format=custom`) «is not a script for psql, but instead must be restored with pg_restore» (*SQL Dump*); va «compressed by default» y permite elegir y reordenar lo que se restaura (*pg_dump*). Además, `pg_restore --list` lee su índice sin restaurarlo. **Qué no es:** el formato no cambia lo que se guarda. EJ-N2.12 restauró los dos volcados de la misma base y los dos dieron los mismos dueños, permisos y filas (pasos 3.3 y 3.5). En la base del caso, chica, el personalizado ocupa 8.614 bytes y el de texto 6.416 (paso 1.6): comprimir no lo achicó. Con una base grande puede ser al revés: SIN VERIFICAR.

**¿Qué parte de lo que la base usa todo el tiempo no viaja en la copia?**

**Respuesta: las cuentas (en PostgreSQL, los roles): son del servidor, no de la base, y `pg_dump` no las vuelca.**

Un **rol** es la cuenta de PostgreSQL con que se entra al servidor y que puede ser dueña de tablas o recibir permisos ([T-N2.2.2](#t-n2-2-2)). La documentación lo dice así: `pg_dump` «does not dump information about roles or tablespaces (because those are cluster-wide rather than per-database)», y para eso está `pg_dumpall`, que «preserves cluster-wide data such as role and tablespace definitions» (*SQL Dump*). En EJ-N2.12, el volcado nombra las cuatro cuentas en sus `OWNER TO` y sus `GRANT`, pero `grep -c "CREATE ROLE"` da 0 (paso 1.7). **Qué no es:** los permisos sí viajan. Los `GRANT` de cada tabla, también los de una sola columna, son de la base y van en el volcado; lo que no va es la cuenta que los recibe. El artefacto de esta sección es, entonces, un par: el volcado y el script de las cuentas. Qué tiene que existir en el servidor nuevo antes de usar ese par es la pregunta de [T-N2.6.2](#t-n2-6-2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Los tramos dados de alta y su consulta viajan en el volcado: las filas de `Tramos`, `Rutas` y `Zonas` | — |
| E2 | Los bacheos viajarían igual, como otra tabla; EJ-N2.12 no tiene la tabla del bacheo: SIN VERIFICAR en el caso | — |
| E3 | Los permisos por columna del técnico (código y ruta) viajan en el volcado (paso 1.7, dos `GRANT UPDATE(…)`); la geometría no está en el esquema de EJ-N2.7, y su volcado no se probó | C3: la cuenta del técnico es de los Bloques |
| E4 | El volcado es lo que se lleva a la otra computadora cuando la base tiene que volver con sus datos, no vacía | C3: en el compromiso se levanta desde cero, con migraciones y semilla; el respaldo es de los Bloques |
| E5 a E7 · No aplica | E5 y E6 no tienen base propia en la guía 1; E7 es anterior al código | — |

En C1 no hay diferencia: con el desarrollo tradicional o con SDD, el volcado se hace igual (temario, detalle del núcleo, «Metodología»: «B y C no difieren»). Con C, la especificación puede pedir la restauración como criterio de aceptación de E4.

#### 4. Ejemplos concretos

**EJ-N2.12, guion 1: la base de ayer y su volcado (AC, con `SALIDA.md`; ver la apertura).** Precondiciones: el esquema generado con el SDK (paso 0) y el contenedor de PostGIS con dos volúmenes, uno para la base y otro para el respaldo. Resultado esperado: dos archivos de volcado, el texto con 4 `OWNER TO`, 4 `COPY` y 14 `GRANT`, y ninguna cuenta adentro. Dónde: `Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/`, `1-origen.sh` y `SALIDA.md`, pasos 1.1 a 1.9.

**La base de ayer.** Cuatro cuentas, una por vía y la dueña del esquema. Los dos scripts que se escriben a mano, completos:

```sql
-- sql/cuentas.sql: las cuentas de la base del caso. Las claves son ILUSTRATIVAS.
CREATE ROLE tramos_duenio   LOGIN PASSWORD 'guias-duenio';   -- dueña de las tablas: aplica las migraciones
CREATE ROLE tramos_app      LOGIN PASSWORD 'guias-app';      -- la aplicación: lee, da de alta y modifica tramos; no borra
CREATE ROLE tramos_tecnico  LOGIN PASSWORD 'guias-tecnico';  -- el técnico QGIS: da de alta tramos y corrige su código y su ruta
CREATE ROLE tramos_consulta LOGIN PASSWORD 'guias-consulta'; -- consulta: sólo lee
```

```sql
-- sql/permisos.sql: lo que puede cada cuenta sobre las tablas que creó la migración. Lo corre la dueña.
GRANT SELECT ON ALL TABLES IN SCHEMA public TO tramos_app, tramos_tecnico, tramos_consulta;
GRANT INSERT, UPDATE ON "Tramos" TO tramos_app;
GRANT INSERT ON "Tramos" TO tramos_tecnico;
GRANT UPDATE ("Codigo", "RutaCodigo") ON "Tramos" TO tramos_tecnico;
```

Los permisos traducen la tabla de cuentas del Plan («App (servicio): lee y escribe según nivel; no toca geometría, no borra físicamente, no cambia estructura. Técnico: alta de tramos, geometría, ruta y código; nada más. Consulta: lee todo; no modifica ni lee cuentas de la app») sobre el esquema de EJ-N2.7, que no tiene geometría. Los nombres de las cuentas son de este ejemplo; la sonda de EJ-N2.10 usa otro nombre para la de la aplicación, `app_tramos` ([T-N2.2.2](#t-n2-2-2)). Los datos son los del conjunto de ejemplo del caso:

```sql
-- sql/datos.sql: zonas y rutas, que carga la dueña (ILUSTRATIVO).
INSERT INTO "Zonas" ("Id", "Nombre") VALUES (1, 'Zona Norte'), (2, 'Zona Sur');
INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId") VALUES
    ('RN9999', 'Ruta de ejemplo', 1),
    ('RN9998', 'Ruta del puerto', 1),
    ('RH0001', 'Ruta del sur', 2);
```

```sql
-- sql/tramos.sql: los dos tramos, dados de alta con la cuenta de la aplicación.
-- Superficie: 1 = pavimentada, 2 = no pavimentada (el enum de Domain).
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo") VALUES
    ('3f1c2a10-0000-4000-8000-000000000020', 'RN99990020', 1, 0, 12.5, 'RN9999'),
    ('3f1c2a10-0000-4000-8000-000000000030', 'RN99990030', 2, 12.5, 20, 'RN9999');
```

El esquema no se escribe a mano: sale de la migración `Inicial` de EJ-N2.7 con `dotnet ef migrations script --idempotent` ([T-N2.3.2](#t-n2-3-2)), sin copiar ni cambiar esa carpeta. Las órdenes, desde la raíz del repositorio, son las del `README.md` del ejemplo. Primero el paso 0, el esquema, con el SDK; deja `generado/esquema.sql`, que el guion 1 aplica. La carpeta `generado/` no se versiona: sin este paso, el guion 1 no tiene esquema.

Las opciones de `docker run` (`--rm`, `-e`, `--tmpfs`, `--network`, `-v`) se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña; aquí van sólo las órdenes de este ejemplo.

```bash
# 0. el esquema: el script de las migraciones de EJ-N2.7 (la cadena de conexión tiene que estar puesta; nadie la abre)
docker run --rm -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash -c 'dotnet tool restore \
    && dotnet build ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI \
    && dotnet ef migrations script --idempotent \
    --project ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure \
    --startup-project ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI --no-build -o generado/esquema.sql'
```

Después, el guion 1:

```bash
# la base de ayer guarda sus datos en un volumen, y el respaldo en otro
cd Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion
docker run --rm --network none -e POSTGRES_PASSWORD=guias \
  -v guias-ej-n2-12-origen:/var/lib/postgresql -v guias-ej-n2-12-respaldo:/respaldo \
  -v "$PWD":/ej:ro -w /ej postgis/postgis:18-3.7 bash 1-origen.sh
```

Tres opciones, en breve: `--network none` deja el contenedor sin red ([T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2)); `-v "$PWD":/ej:ro` monta la carpeta del ejemplo en `/ej`, de sólo lectura (`:ro`; el montaje lo explica [T-N6.2.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-3)), y `-w /ej` hace de `/ej` la carpeta de trabajo, donde el guion encuentra `sql/` y `generado/`.

Dentro del contenedor, el guion arranca el servidor de la imagen y administra como `postgres` por el socket local, sin clave; cada cuenta del caso entra, en cambio, por TCP (`-h 127.0.0.1`) con su clave, como entraría la aplicación (`comun.sh`). Por eso las órdenes de abajo no llevan cuenta: fuera del guion, hay que arrancar el servidor y entrar como `postgres`. El guion crea las cuentas, crea la base con su dueña (`createdb --owner=tramos_duenio tramos`), aplica el esquema, los permisos y los datos, y guarda los dueños y los permisos de la base de ayer para compararlos después (`\dt` lista las tablas con su dueño; `\dp`, sus permisos). El volcado, en los dos formatos, son dos órdenes:

```bash
pg_dump -d tramos -f /respaldo/tramos.sql                    # texto
pg_dump -d tramos --format=custom -f /respaldo/tramos.dump   # personalizado
```

**Qué trae el volcado de texto** (`SALIDA.md`, paso 1.7, recortado: se omiten las líneas de `Rutas` y `Zonas`, y las de `__EFMigrationsHistory` salvo su `COPY`; repiten la forma de las de `Tramos`):

```text
$ grep -nE "^(CREATE TABLE|ALTER TABLE .* OWNER TO|GRANT|COPY)" /respaldo/tramos.sql
43:CREATE TABLE public."Tramos" (
54:ALTER TABLE public."Tramos" OWNER TO tramos_duenio;
...
95:COPY public."Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo") FROM stdin;
...
115:COPY public."__EFMigrationsHistory" ("MigrationId", "ProductVersion") FROM stdin;
...
209:GRANT SELECT,INSERT,UPDATE ON TABLE public."Tramos" TO tramos_app;
210:GRANT SELECT,INSERT ON TABLE public."Tramos" TO tramos_tecnico;
211:GRANT SELECT ON TABLE public."Tramos" TO tramos_consulta;
218:GRANT UPDATE("Codigo") ON TABLE public."Tramos" TO tramos_tecnico;
225:GRANT UPDATE("RutaCodigo") ON TABLE public."Tramos" TO tramos_tecnico;
...
$ grep -c "CREATE ROLE" /respaldo/tramos.sql
0
```

En total, 4 `CREATE TABLE`, 4 `OWNER TO`, 4 `COPY` y 14 `GRANT`, 2 de ellos por columna. El `COPY` de `__EFMigrationsHistory` lleva el historial: la base restaurada sabe qué migraciones tiene. Y ninguna cuenta.

**Leer el volcado personalizado sin restaurarlo** (paso 1.8, recortado):

```text
$ pg_restore --list /respaldo/tramos.dump
; Archive created at 2026-12-09 09:59:06 UTC
;     dbname: tramos
;     TOC Entries: 28
;     Compression: gzip
;     Dump Version: 1.16-0
;     Format: CUSTOM
;     Integer: 4 bytes
;     Offset: 8 bytes
;     Dumped from database version: 18.7 (Debian 18.7-1.pgdg13+5)
;     Dumped by pg_dump version: 18.7 (Debian 18.7-1.pgdg13+5)
...
222; 1259 19041 TABLE public Tramos tramos_duenio
3473; 0 0 ACL public TABLE "Tramos" tramos_duenio
3474; 0 0 ACL public COLUMN "Tramos"."Codigo" tramos_duenio
...
3465; 0 19041 TABLE DATA public Tramos tramos_duenio
```

Cada línea es una entrada del índice (TOC, *table of contents*): la tabla, sus permisos (`ACL`, la lista de acceso), sus datos (`TABLE DATA`), sus restricciones e índices. Prueba que el archivo se lee y qué trae; no prueba que se pueda restaurar: eso lo prueba [T-N2.6.2](#t-n2-6-2).

**Las cuentas, aparte** (paso 1.9, recortado):

```text
$ pg_dumpall --roles-only --no-role-passwords
...
CREATE ROLE tramos_app;
ALTER ROLE tramos_app WITH NOSUPERUSER INHERIT NOCREATEROLE NOCREATEDB LOGIN NOREPLICATION NOBYPASSRLS;
...
CREATE ROLE tramos_tecnico;
ALTER ROLE tramos_tecnico WITH NOSUPERUSER INHERIT NOCREATEROLE NOCREATEDB LOGIN NOREPLICATION NOBYPASSRLS;
```

Con `--no-role-passwords` sale sin claves. Trae también `postgres`, la cuenta de administración de la imagen, y dos líneas `\restrict` y `\unrestrict` con una clave. Que es al azar lo dice la documentación: «If no restrict key is specified, pg_dumpall will generate a random one as needed» (PostgreSQL 18, *pg_dumpall*, opción `--restrict-key`); EJ-N2.12 la vio una sola vez, y que cambie de una corrida a otra no se midió. En EJ-N2.12 las cuentas no se restauran desde esta salida: viven en `sql/cuentas.sql`, versionado, y se corre el mismo script en los dos lados. Es un criterio de esta guía, y deja abierta la cuestión de las claves (parte 6).

**Lo que este ejemplo no muestra:** la geometría (el esquema de EJ-N2.7 no tiene columnas de PostGIS), el respaldo programado y su retención, y la copia del volcado fuera de la computadora.

#### 5. Preguntas guía

- ¿Qué trae el volcado que la migración no trae? Respondé con dos salidas: el script de `Inicial` (paso 0) y el `grep` del volcado (paso 1.7).
  - *Pista:* el paso 0 y «Qué trae el volcado de texto» (paso 1.7), en [T-N2.6.1, parte 4](#t-n2-6-1), leídos con el tercer bloque de la parte 2.
- ¿Cómo sé que el respaldo sirve sin restaurarlo?
  - *Pista:* «Leer el volcado personalizado sin restaurarlo», en [T-N2.6.1, parte 4](#t-n2-6-1) (paso 1.8), y el segundo bloque de [T-N2.6.2, parte 2](#t-n2-6-2).
- Un compañero te pasa `tramos.dump` y te dice «es el respaldo de ayer». ¿Qué te falta para restaurarlo con sus permisos, y dónde lo buscás?
  - *Pista:* el tercer bloque de [T-N2.6.1, parte 2](#t-n2-6-1) y «Las cuentas, aparte» en la parte 4 (paso 1.9).
- ¿Cuándo no aplica? Cuando la base no tiene nada que no se pueda volver a crear: una base de prueba que nace de las migraciones y la semilla ([T-N2.4.1](#t-n2-4-1)) y se borra al terminar. Ahí alcanza con migrar.
  - *Pista:* la parte 3 de [T-N2.6.1](#t-n2-6-1) y el primer bloque de [T-N2.4.1, parte 2](#t-n2-4-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Tengo las migraciones en el repositorio: ése es mi respaldo» | «Las migraciones me dan las tablas y la semilla del catálogo; el volcado me da, además, los tramos cargados, los dueños y los permisos» |
| El volcado queda en el mismo volumen que la base | El volcado queda en otro lugar: en el ejemplo, otro volumen; en el proyecto, fuera de la computadora (sin probar en la guía) |
| Un solo archivo, `tramos.dump`, y nada más | El volcado y el script de las cuentas, juntos |
| «Hice el volcado, terminó con 0, está todo» | «Lo restauré en un contenedor limpio y comparé los dueños y los permisos» ([T-N2.6.2](#t-n2-6-2)); el Plan pide un «respaldo probado una vez con cuentas y permisos» |

**Antipatrones.** Confundir la migración con el respaldo; guardar la copia en el mismo lugar que puede romperse; volcar sin saber qué cuentas nombra el volcado; dar por bueno un respaldo que nunca se restauró.

**Puntos clave.**
- `pg_dump` guarda la base entera: estructura, datos, historial de migraciones, dueños y permisos.
- Dos formatos: texto, que restaura `psql`; personalizado, que restaura `pg_restore` y deja leer su índice.
- Las cuentas no viajan en el volcado: van aparte, en un script o con `pg_dumpall --roles-only`.

#### 7. Anexo

Plantilla comentada de la ficha de respaldo, un artefacto sin archivo propio en la guía (criterio de esta guía):

| Campo | Pregunta que lo completa | En EJ-N2.12 |
| --- | --- | --- |
| Base | ¿Qué base se vuelca, y en qué servidor y versión? | `tramos`, PostgreSQL 18.7 |
| Formato | ¿Texto, para leerlo y correrlo con `psql`, o personalizado, para elegir qué restaurar con `pg_restore`? | Los dos |
| Quién vuelca | ¿Con qué cuenta se corre `pg_dump`, y puede leer todas las tablas? | `postgres`, dentro del contenedor |
| Dónde queda | ¿Sobrevive la copia si se pierde el volumen de la base? | Otro volumen; fuera de la computadora, sin probar |
| Las cuentas | ¿Qué cuentas nombra el volcado, y dónde está el script que las crea? ¿Sin claves? | `sql/cuentas.sql`, versionado; las claves, ILUSTRATIVAS |
| Cada cuánto | ¿Cuántos datos se pueden perder como mucho? | No lo trata el ejemplo |
| Cómo se prueba | ¿Cuándo se restauró por última vez, y dónde está la comparación? | Guion 3: «dueños y permisos: iguales» |

**Lista de verificación.**
- [ ] El volcado de texto tiene un `COPY` por tabla, también `__EFMigrationsHistory`.
- [ ] Cada cuenta que aparece en un `OWNER TO` o en un `GRANT` está en el script de las cuentas.
- [ ] `pg_restore --list` lee el volcado personalizado.
- [ ] La copia no está en el mismo volumen que la base.
- [ ] El respaldo se restauró al menos una vez en un contenedor limpio ([T-N2.6.2](#t-n2-6-2)).

**Fuentes.**
- PostgreSQL 18, *SQL Dump*: https://www.postgresql.org/docs/18/backup-dump.html, consultada el 2026-12-09 (documentación 18.7).
- PostgreSQL 18, *pg_dump*: https://www.postgresql.org/docs/18/app-pgdump.html, consultada el 2026-12-09.
- PostgreSQL 18, *pg_dumpall*: https://www.postgresql.org/docs/18/app-pg-dumpall.html, consultada el 2026-12-09 (documentación 18.7).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/` (`README.md`, `sql/`, `comun.sh`, `1-origen.sh`, `SALIDA.md`, pasos 0 a 1.9, 2026-12-09), revisión `aa7a889`.

<a id="t-n2-6-2"></a>
### T-N2.6.2 Restauración

Marca PPS: complementario · Escenarios: E4 · Ejemplos: EJ-N2.12 (AC, con `SALIDA.md`, guiones 2 y 3; ver la apertura); EJ-N2.I (AC, integración parcial, con `SALIDA.md`; su alcance, en la parte 4)

#### 1. Resumen ejecutivo

**Qué se aprende.** A preparar un servidor nuevo para recibir el volcado, a restaurar cada formato con su herramienta y a comprobar que los dueños y los permisos volvieron, sin fiarse del código de salida.

**Qué se necesita.** El volcado y el script de las cuentas de [T-N2.6.1](#t-n2-6-1); un contenedor de PostGIS nuevo, sin datos ([T-N6.2.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-2-2)).

Restaurar parece la mitad fácil: se le da el archivo a `psql` y listo. EJ-N2.12 muestra que no. Si las cuentas no existen en el servidor nuevo, `psql`, corrido sin más opciones (sin `ON_ERROR_STOP`), muestra 18 errores y termina con código 0; los datos llegan completos, pero las tablas quedan de la cuenta de administración y nadie más tiene permisos. La aplicación ni siquiera puede entrar. Esta sección provoca esa falla, la corrige creando las cuentas primero y deja la comparación que dice si la base volvió como estaba. Es lo que pide la evaluación del Plan: «Restauración en contenedor limpio con permisos intactos».

#### 2. Definición

**¿Qué tiene que existir en el contenedor limpio antes de cargar el volcado?**

**Respuesta: las cuentas que son dueñas de algo o reciben permisos en el volcado, y una base vacía creada para recibirlo.**

Un **contenedor limpio** es un contenedor nuevo de la misma imagen, con la carpeta de datos vacía: en EJ-N2.12, sin volumen, con los datos en memoria (`--tmpfs`). Al arrancar sólo tiene la cuenta de administración de la imagen, `postgres`, que es superusuario: la cuenta que puede todo en el servidor (paso 2.1). La documentación pone la condición: «Before restoring an SQL dump, all the users who own objects or were granted permissions on objects in the dumped database must already exist. If they do not, the restore will fail to recreate the objects with the original ownership and/or permissions» (PostgreSQL 18, *SQL Dump*). Y la base tampoco la crea el volcado de texto: «The database dbname will not be created by this command, so you must create it yourself from template0 before executing psql» (*SQL Dump*). **Qué no es:** no es el volcado. El volcado nombra las cuentas, pero no las crea ([T-N2.6.1](#t-n2-6-1): ningún `CREATE ROLE`); lo que tiene que existir antes es justo lo que el volcado no trae.

**¿Cómo sé que la base volvió con los mismos dueños y permisos, si la orden terminó bien?**

**Respuesta: comparando los dueños y los permisos guardados de la base de ayer con los de la restaurada, y pidiéndole a la herramienta que se detenga en el primer error.**

Resuelve la falla silenciosa. La documentación lo avisa: «By default, the psql script will continue to execute after an SQL error is encountered. You might wish to run psql with the ON_ERROR_STOP variable set to alter that behavior and have psql exit with an exit status of 3 if an SQL error occurs» (*SQL Dump*). `pg_restore` hace lo mismo por omisión: «The default is to continue and to display a count of errors at the end of the restoration», salvo con `--exit-on-error` (PostgreSQL 18, *pg_restore*). **Qué no es:** el código de salida. El código de salida es el número que devuelve una orden al terminar (0 dice que terminó bien); en EJ-N2.12, `psql` sin `ON_ERROR_STOP` mostró 18 errores y devolvió 0 (paso 2.3). Detenerse en el primer error tampoco basta solo: evita seguir con una base a medias, pero no dice si lo que quedó es igual a lo de ayer. Eso lo dice la comparación.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Después de restaurar, la cuenta de consulta lee los tramos y no los modifica, como antes (paso 3.4) | — |
| E2 | No cambia el procedimiento: la tabla del bacheo sería una más; no está en el ejemplo | — |
| E3 | El técnico vuelve a poder corregir la ruta, y no la superficie, porque su permiso por columna volvió (paso 3.4) | C3: la cuenta del técnico es de los Bloques |
| E4 | La restauración en un contenedor limpio es la evidencia de la cláusula 12 del Plan. Con Compose, sobre el servicio y el volumen del sistema entero, la aplica [T-N6.5.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-3), que no repite el procedimiento | C3: en los Bloques; el compromiso levanta desde cero con migraciones ([U-N2.3](#u-n2-3)) |
| E5 a E7 · No aplica | E5 y E6 no tienen base propia en la guía 1; E7 es anterior al código | — |

En C1 no hay diferencia entre B y C (temario, detalle del núcleo, «Metodología»: «B y C no difieren»). Con C, la comparación de dueños y permisos es un buen criterio de aceptación de la especificación, porque se puede correr.

#### 4. Ejemplos concretos

**EJ-N2.12, guiones 2 y 3: el contenedor limpio, sin las cuentas y con ellas (AC, con `SALIDA.md`; ver la apertura).** Precondiciones: el respaldo del guion 1 en su volumen; la base de ayer, borrada. Resultado esperado: la falla del guion 2 con código 0 y la base sin permisos; en el guion 3, «dueños y permisos: iguales» con los dos formatos. Dónde: `Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/`, `2-restaurar-sin-cuentas.sh`, `3-restaurar-con-cuentas.sh`, `probar-permisos.sh` y `SALIDA.md`, pasos 2.1 a 3.5. Los dos guiones cambian una sola cosa: las cuentas.

Las órdenes, desde la carpeta del ejemplo:

```bash
# la base se rompe: se borra su volumen; el respaldo queda en el otro
docker volume rm guias-ej-n2-12-origen

# 2. falla provocada y 3. restauración, cada una en un contenedor limpio (datos en memoria)
docker run --rm --network none -e POSTGRES_PASSWORD=guias --tmpfs /var/lib/postgresql \
  -v guias-ej-n2-12-respaldo:/respaldo:ro -v "$PWD":/ej:ro -w /ej postgis/postgis:18-3.7 bash 2-restaurar-sin-cuentas.sh
docker run --rm --network none -e POSTGRES_PASSWORD=guias --tmpfs /var/lib/postgresql \
  -v guias-ej-n2-12-respaldo:/respaldo:ro -v "$PWD":/ej:ro -w /ej postgis/postgis:18-3.7 bash 3-restaurar-con-cuentas.sh

# al terminar
docker volume rm guias-ej-n2-12-respaldo
```

Los contenedores de PostGIS corren con el usuario de la imagen, sin `--user`: el servidor tiene que ser dueño de su carpeta de datos (`README.md` del ejemplo).

**La falla provocada: sin las cuentas.** Con `ON_ERROR_STOP`, `psql` se detiene en el primer error y deja la base a medias, con una tabla de `postgres` (paso 2.2):

```text
$ psql -X -q -v ON_ERROR_STOP=1 -d tramos -f /respaldo/tramos.sql
psql:/respaldo/tramos.sql:37: ERROR:  role "tramos_duenio" does not exist
[rc=3]
```

Sin `ON_ERROR_STOP`, sobre una base nueva, sigue hasta el final (paso 2.3, recortado):

```text
$ psql -X -q -d tramos -f /respaldo/tramos.sql
psql:/respaldo/tramos.sql:37: ERROR:  role "tramos_duenio" does not exist
psql:/respaldo/tramos.sql:54: ERROR:  role "tramos_duenio" does not exist
...
psql:/respaldo/tramos.sql:243: ERROR:  role "tramos_consulta" does not exist
[rc=0]
```

Son 18 errores: los 4 `OWNER TO` y los 14 `GRANT`. Y el código es 0. Lo que quedó (paso 2.4): las filas, completas (2 zonas, 3 rutas, 2 tramos y 1 migración); las 4 tablas, de `postgres`; la columna de permisos de `\dp`, vacía en las 4; y la aplicación, afuera:

```text
$ PGPASSWORD=guias-app psql -h 127.0.0.1 -U tramos_app -d tramos <<SQL
SELECT count(*) FROM "Tramos";
SQL
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
```

Quien mire sólo las filas ve la base de ayer. Quien mire `\dp`, no.

**Con las cuentas creadas antes.** El guion 3 corre primero el mismo `sql/cuentas.sql` de la base de ayer, crea la base vacía con la misma dueña y restaura el volcado de texto con la dueña, sin superusuario (pasos 3.1 a 3.3). Como en el guion 1, las órdenes sin `-U` van como `postgres` por el socket, y la dueña entra por TCP con su clave ([T-N2.6.1](#t-n2-6-1), parte 4):

```bash
psql -X -v ON_ERROR_STOP=1 -f sql/cuentas.sql
createdb -T template0 --owner=tramos_duenio tramos
PGPASSWORD=guias-duenio psql -X -q -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f /respaldo/tramos.sql
psql -X -d tramos -c "\dt" -c "\dp" > /tmp/permisos-destino.txt
diff /respaldo/permisos-origen.txt /tmp/permisos-destino.txt && echo "dueños y permisos: iguales"
```

```text
dueños y permisos: iguales
[rc=0]
```

`diff` compara los dos archivos línea por línea y no imprime nada si son iguales. El archivo de la base de ayer, guardado en el guion 1, dice, para `Tramos` (paso 1.4, recortado):

```text
 Schema |         Name          | Type  |          Access privileges           |        Column privileges         | Policies 
--------+-----------------------+-------+--------------------------------------+----------------------------------+----------
 public | Tramos                | table | tramos_duenio=arwdDxtm/tramos_duenio+| Codigo:                         +| 
        |                       |       | tramos_app=arw/tramos_duenio        +|   tramos_tecnico=w/tramos_duenio+| 
        |                       |       | tramos_tecnico=ar/tramos_duenio     +| RutaCodigo:                     +| 
        |                       |       | tramos_consulta=r/tramos_duenio      |   tramos_tecnico=w/tramos_duenio | 
```

Cada línea es «cuenta=permisos/quién los dio»; la documentación escribe esa forma `grantee=privilege-abbreviation[*].../grantor` (PostgreSQL 18, *Privileges*). Las letras se leen contra los `GRANT` del volcado (paso 1.7): la consulta tiene `SELECT` y aparece `r`; el técnico, `SELECT,INSERT` y aparece `ar`; la aplicación, `SELECT,INSERT,UPDATE` y aparece `arw`; los dos permisos por columna del técnico aparecen como `w` en la columna de la derecha. La fila de la dueña lleva todas las letras de una tabla. Las otras cinco salen de la tabla «ACL Privilege Abbreviations» de esa página: `d` es `DELETE`, `D` es `TRUNCATE`, `x` es `REFERENCES`, `t` es `TRIGGER` y `m` es `MAINTAIN`; las de arriba, `r` («read») `SELECT`, `a` («append») `INSERT` y `w` («write») `UPDATE`, coinciden con lo medido.

Además, la restaurada tiene las mismas filas y la migración `20261209052518_Inicial` en su historial, y las siete pruebas, repartidas entre las tres cuentas, dan lo mismo que en la base de ayer, orden por orden (paso 3.4):

| Cuenta | Prueba | Base de ayer y restaurada |
| --- | --- | --- |
| Consulta | Leer los tramos | Las 2 filas |
| Consulta | Cambiar la superficie | `permission denied for table Tramos` |
| Aplicación | Cambiar la superficie | `UPDATE 1` |
| Aplicación | Borrar un tramo | `permission denied for table Tramos` |
| Aplicación | Agregar una columna | `must be owner of table Tramos` |
| Técnico | Cambiar la ruta | `UPDATE 1` |
| Técnico | Cambiar la superficie | `permission denied for table Tramos` |

Cada `UPDATE` permitido vuelve a escribir el mismo valor: las pruebas no cambian los datos. De paso, esta tabla mide, sobre el esquema de EJ-N2.7 y con los nombres de cuenta de este ejemplo, celdas que la tabla vía × permiso de [T-N2.2.2](#t-n2-2-2) no había corrido: tres de la aplicación que allí van sin medir o SIN VERIFICAR (cambia la superficie, no borra, no cambia la estructura), y cuatro que allí son ILUSTRATIVAS (la consulta lee y no cambia la superficie; el técnico cambia la ruta y no la superficie).

**¿Por qué pudo restaurar la dueña, sin ser superusuario?** Los `OWNER TO` del volcado «will fail when the script is run unless it is started by a superuser (or the same user that owns all of the objects in the script)» (PostgreSQL 18, *pg_dump*, opción `-O`). En la base del caso, todas las tablas son de `tramos_duenio`, así que la dueña puede. Restaurar con una cuenta que no sea ni la dueña ni superusuario no se probó: SIN VERIFICAR.

**El otro formato.** El volcado personalizado, con `pg_restore`, en una base nueva de la misma dueña, da el mismo resultado (paso 3.5; aquí restauró `postgres`):

```text
$ dropdb tramos && createdb -T template0 --owner=tramos_duenio tramos
[rc=0]
$ pg_restore --exit-on-error -d tramos /respaldo/tramos.dump
[rc=0]
$ psql -X -d tramos -c "\dt" -c "\dp" > /tmp/permisos-destino.txt; diff /respaldo/permisos-origen.txt /tmp/permisos-destino.txt && echo "dueños y permisos: iguales"
dueños y permisos: iguales
[rc=0]
```

Qué hace `pg_restore` sin las cuentas no se corrió: el guion 2 sólo usa el texto. La documentación dice que sigue y cuenta los errores al final; con qué código termina en ese caso: SIN VERIFICAR.

**Lo que EJ-N2.12 no muestra:** restaurar sobre una base que ya tiene datos; restaurar en otra versión de PostgreSQL; la geometría. La base se crea desde `template0` (`createdb -T template0`), como pide la documentación (parte 2); una corrida anterior del guion, sin `-T`, dio en un contenedor limpio el mismo resultado, y con una plantilla `template1` modificada no se probó: SIN VERIFICAR. La documentación también aconseja correr `ANALYZE` después de restaurar, para que el planificador de consultas tenga estadísticas (*SQL Dump*); el ejemplo no lo corre.

**EJ-N2.I, la aplicación levantada desde cero en otra computadora (AC, integración parcial, con `SALIDA.md`).** Junta en una sola aplicación, y la levanta en una computadora nueva:
- el proveedor de PostgreSQL ([T-N2.2.1](#t-n2-2-1));
- las migraciones ([U-N2.3](#u-n2-3));
- la semilla dentro de la migración ([U-N2.4](#u-n2-4)).

Eso, los pasos 1 y 2, es el cierre desde cero del compromiso, el que pide E4: el incremento I5 del marco ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). Sobre esa misma aplicación, el ejemplo restaura después el volcado de la computadora de ayer (los pasos de «Host» y el 3): eso es lo de este capítulo, el respaldo de los Bloques (incremento [I6](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

No integra la fecha, el autor y la baja lógica ([U-N2.5](#u-n2-5)), la geometría ([T-N2.2.3](#t-n2-2-3)) ni las cuentas por vía ([T-N2.2.2](#t-n2-2-2)). Las dos primeras viven en su ejemplo, con su migración (EJ-N2.11 y EJ-N2.10); las cuentas, con su script (`sql/cuentas.sql` de EJ-N2.12).
- **Qué demuestra:** que con sólo el repositorio una computadora nueva levanta la aplicación: la base vacía recibe el esquema por las migraciones, y el catálogo y la red de ejemplo por la semilla, y la API responde con esos datos. Y que lo que se cargó trabajando en otra computadora no viaja con el repositorio: vuelve sólo con el volcado, que trae también el historial de migraciones.
- **Precondiciones:**
  - las imágenes de EJ-N2.12 (ver la apertura); sus *digests* (la huella que identifica la imagen exacta, aunque la etiqueta se mueva), en `SALIDA.md`, «Qué se corrió»;
  - los paquetes de `Directory.Packages.props` (EF Core 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3) y `dotnet-ef` 10.0.12 del manifiesto, con red para el primer *restore* (la descarga de los paquetes que pide la compilación);
  - el código: una copia de EJ-N3.16, el último paso de la cadena de código ([T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)), sin sus pruebas, más el catálogo y la semilla de EJ-N2.9 ([U-N2.4](#u-n2-4)) y la migración `CatalogoYSemilla`, generada con `dotnet ef` sin editarla;
  - la cadena de conexión, en la variable `ConnectionStrings__Tramos`. Las claves y la cuenta `postgres` son ILUSTRATIVAS.
- **Resultado esperado:** en la computadora nueva, sin migrar, `/capas` da 200 y la consulta de tramos da 500, con `3D000: database "tramos" does not exist` en el registro. Después de `dotnet ef database update`, la ruta `RN9999` da los dos tramos de la semilla, y no `RN99990040`, cargado ayer. Sobre la base restaurada, da los tres, y `dotnet ef database update` responde «No migrations were applied».
- **Dónde:** `Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/` del repositorio de guías: `README.md` (las órdenes), los guiones `1-la-de-ayer.sh`, `2-maquina-nueva.sh`, `3-datos-de-ayer.sh` y `comun.sh`, y `SALIDA.md` (pasos 1.1 a 3.2), corrida del 2026-12-09; revisión `aa7a889`.

La «otra computadora» es otro contenedor con otro volumen, en el mismo equipo. Lo que tiene de nueva: la base vacía, ningún paquete ni herramienta descargados, y el repositorio sin `bin/` ni `obj/`, como llegaría con un clon. Los guiones corren dentro del contenedor del SDK, en la red del contenedor de su base, con el repositorio montado en sólo lectura. Las órdenes, desde la raíz del repositorio de guías, están en el `README.md` del ejemplo, con los tres guiones. El guion 2 corre las que se escriben a mano en cualquier computadora nueva, desde la carpeta del ejemplo y con la cadena de conexión en su variable: `dotnet tool restore`, `dotnet build`, `dotnet ef migrations list`, `dotnet ef database update` y la API con `dotnet run`.

**Lo que la computadora nueva no trae.** El SDK viene en la imagen, pero la herramienta `dotnet ef` no (paso 2.1, recortado):

```text
$ dotnet ef --version
Run "dotnet tool restore" to make the "dotnet-ef" command available.
[rc=1]
```

Con `dotnet tool restore` queda `dotnet-ef` 10.0.12 y la solución compila. La restauración avisa que hay una versión más nueva de la herramienta (11.0.1, paso 2.1): no se actualiza, porque el manifiesto la fija en 10.0.12, la misma versión de EF Core que traen los paquetes.

La base `tramos` no existe todavía, y `dotnet ef migrations list` da las tres migraciones pendientes (paso 2.2, recortado). Antes de la lista sale una línea `fail:`: la herramienta intentó conectarse a la base `tramos`, que todavía no existe. No es un error de las migraciones, y la orden termina con 0:

```text
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
20261209052518_Inicial (Pending)
20261209054648_Bacheos (Pending)
20261209123002_CatalogoYSemilla (Pending)
```

**La falla provocada: levantar sin migrar.** La API arranca igual, porque al arrancar no se conecta a la base. El error sale en el primer pedido que la lee (paso 2.3):

```text
$ curl http://127.0.0.1:5080/capas
["Domain","Application","Infrastructure","Contracts"]
(HTTP 200)
$ curl 'http://127.0.0.1:5080/api/tramos?ruta=RN9999'
{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-476e8c92400222dbad1ec6c9aad225d8-eefea10e7487b031-00"}
(HTTP 500)
(API parada)
(el registro de la API: la excepción de la base)
Npgsql.PostgresException (0x80004005): 3D000: database "tramos" does not exist
```

`/capas` devuelve los nombres de las capas, escritos en el código, y no toca la base (`src/EJ-N2.I.Tramos.WebAPI/Program.cs`). Por eso da 200 aunque la base no exista: quien pruebe sólo esa ruta cree que la aplicación levantó. El cliente de la consulta ve un 500 en ProblemDetails, sin el motivo ([T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3)), y el motivo queda en el registro de la API.

**Migrar, sembrar y levantar** (pasos 2.4 a 2.6). `dotnet ef database update` crea la base (`CREATE DATABASE tramos`) y aplica `Inicial`, `Bacheos` y `CatalogoYSemilla`, con los `INSERT` de la semilla, y termina con 0. Al principio sale la misma línea `fail:` del paso 2.2, por el mismo motivo: es de antes de crear la base. La segunda vez no aplica nada:

```text
No migrations were applied. The database is already up to date.
```

La API, levantada otra vez, lee la semilla:

```text
$ curl 'http://127.0.0.1:5080/api/tramos?ruta=RN9999'
[{"id":"00000000-0000-0000-0000-999900200000","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"00000000-0000-0000-0000-999900300000","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
(HTTP 200)
```

En la base nueva quedaron 2 superficies, 2 estados de bacheo, 6 tipos de activo, 2 zonas, 3 rutas, 2 tramos y 3 filas en el historial de migraciones (`SALIDA.md`, «Host: lo que quedó en la base nueva»). Falta `RN99990040`, que se dio de alta por la API en la computadora de ayer (paso 1.3): es un dato del trabajo, no del repositorio.

**Los datos de ayer, con el volcado.** El volcado personalizado de la computadora de ayer se restauró en otra base de la nueva, `tramos_de_ayer`, con `pg_restore --exit-on-error`, y terminó con 0. El historial de migraciones viajó con él: `dotnet ef migrations list` da las tres sin `(Pending)`, y `dotnet ef database update` responde «No migrations were applied. The database is already up to date.» (paso 3.1). La API, apuntada a esa base, da los tres tramos (paso 3.2, recortado):

```text
$ curl 'http://127.0.0.1:5080/api/tramos?ruta=RN9999'
[{…"codigo":"RN99990020"…},{…"codigo":"RN99990030"…},{"id":"e71bec01-46a9-4d1b-98fa-3587d4253809","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":25.000}]
(HTTP 200)
```

El `Guid` de `RN99990040` es el mismo que devolvió el alta en la computadora de ayer. Así quedan, una al lado de la otra, las dos maneras de llevar la base a otra computadora. El repositorio reconstruye el esquema, el catálogo y la red de ejemplo: es lo que hace el compromiso para E4 (parte 3, fila E4). El volcado trae además lo que se cargó trabajando, con su historial.

**Lo que EJ-N2.I no muestra:**
- las cuentas por vía: todo entra como `postgres`, el superusuario de la imagen, y la restauración no tuvo que crear ninguna cuenta antes. Con las cuentas de [T-N2.2.2](#t-n2-2-2) vale el procedimiento de EJ-N2.12, más arriba;
- restaurar el volcado sobre la base ya migrada y sembrada: SIN VERIFICAR;
- migrar sin el SDK, con el script idempotente o el *bundle* ([T-N2.3.2](#t-n2-3-2));
- una computadora de verdad distinta: el repositorio llega copiado, no clonado de un remoto.

El sistema entero levantado con contenedores, sin pasos a mano, como pide E4, es de [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5).

#### 5. Preguntas guía

- ¿Qué cuenta necesito para restaurar? Respondé con lo que corrió: la dueña restauró el texto; `postgres`, el personalizado.
  - *Pista:* «Con las cuentas creadas antes» y «¿Por qué pudo restaurar la dueña, sin ser superusuario?», en [T-N2.6.2, parte 4](#t-n2-6-2).
- ¿Con qué herramienta restauro cada formato, y qué opción la hace detenerse en el primer error?
  - *Pista:* el segundo bloque de [T-N2.6.2, parte 2](#t-n2-6-2) y «El otro formato» en la parte 4 (paso 3.5).
- Una restauración terminó con 0. ¿Qué dos salidas mirás antes de decir que la base quedó como la de ayer?
  - *Pista:* el segundo bloque de [T-N2.6.2, parte 2](#t-n2-6-2) y la comparación de «Con las cuentas creadas antes», en la parte 4.
- Un compañero restauró sin crear las cuentas y dice «los datos están todos». ¿Qué le contestás, y qué prueba le pedís correr?
  - *Pista:* «La falla provocada: sin las cuentas», en [T-N2.6.2, parte 4](#t-n2-6-2) (pasos 2.3 y 2.4), y la comparación del guion 3.
- ¿Cuándo no aplica? Cuando la base se puede volver a crear entera desde las migraciones y la semilla, sin perder nada: la demostración desde cero del compromiso (E4) migra y siembra; no restaura.
  - *Pista:* la parte 3 de [T-N2.6.2](#t-n2-6-2) y «Migrar, sembrar y levantar» de EJ-N2.I, en la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `psql -f tramos.sql` y «terminó bien» | `psql -v ON_ERROR_STOP=1 -f tramos.sql`, y después `diff` de `\dt` y `\dp` contra los de ayer |
| Restaurar como `postgres` y, si falla algo, darle a la aplicación los permisos a mano | Crear primero las cuentas con el mismo script de siempre; los permisos los trae el volcado |
| «Los datos están, así que funciona» | «Los datos están, los dueños y los permisos son los de ayer, y la cuenta de la aplicación entra y puede lo mismo que ayer» |
| Las claves de las cuentas escritas en el script del repositorio del proyecto | Las claves fuera del repositorio, como pide el Plan («Contraseñas fuera del repo»). En EJ-N2.12 van en el script porque son ILUSTRATIVAS y la base se borra; cómo se ponen en el proyecto lo decide el ADR (criterio de esta guía) |

**Antipatrones.** Fiarse del código de salida; restaurar sobre la base equivocada o sobre una que ya tiene datos; crear las cuentas después de restaurar, cuando los `GRANT` ya fallaron; dar permisos de más «para que ande» en lugar de crear las cuentas que faltaban.

**Puntos clave.**
- Antes del volcado, las cuentas y la base vacía.
- Texto con `psql`, personalizado con `pg_restore`; los dos con la opción que detiene en el primer error.
- Sin las cuentas y sin `ON_ERROR_STOP`, `psql` termina con 0 y deja la base sin permisos; con `ON_ERROR_STOP`, se detiene con 3. Con `pg_restore`, SIN VERIFICAR.
- La prueba es comparar dueños y permisos con los de ayer, y probar cada cuenta.

#### 7. Anexo

Plantilla del guion de restauración (sin archivo propio en la guía). Las órdenes que corrió EJ-N2.12 están en la parte 4 de [T-N2.6.2](#t-n2-6-2), «Con las cuentas creadas antes»; cada una responde una fila de esta tabla:

| Campo | Pregunta que lo completa |
| --- | --- |
| Las cuentas | ¿Están todas las que el volcado nombra? ¿Las claves llegan fuera del repositorio? |
| La base | ¿Está vacía, y es de la misma dueña? |
| La herramienta | ¿Qué formato es, y la orden se detiene en el primer error? |
| La cuenta que restaura | ¿Es dueña de todas las tablas del volcado, o superusuario? |
| La comparación | ¿Dónde está la salida de `\dt` y `\dp` de la base de ayer? |
| Las pruebas por cuenta | ¿Cada cuenta puede y no puede lo mismo que ayer? |

**Lista de verificación.**
- [ ] El contenedor es nuevo: `\du` muestra sólo la cuenta de la imagen antes de empezar.
- [ ] Las cuentas existen antes de restaurar.
- [ ] La restauración corrió con `ON_ERROR_STOP=1` o `--exit-on-error`, y terminó con 0.
- [ ] `diff` de `\dt` y `\dp` contra la base de ayer no muestra diferencias.
- [ ] Las filas y el historial de migraciones son los de ayer.
- [ ] La cuenta de la aplicación entra y puede lo mismo que ayer.

**Fuentes.**
- PostgreSQL 18, *SQL Dump*: cita completa en [T-N2.6.1](#t-n2-6-1), parte 7.
- PostgreSQL 18, *pg_dump*: cita completa en [T-N2.6.1](#t-n2-6-1), parte 7.
- PostgreSQL 18, *pg_restore*: https://www.postgresql.org/docs/18/app-pgrestore.html, consultada el 2026-12-09.
- PostgreSQL 18, *Privileges* (tabla «ACL Privilege Abbreviations»): https://www.postgresql.org/docs/18/ddl-priv.html, consultada el 2026-12-09 (documentación 18.7).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/` (`README.md`, `2-restaurar-sin-cuentas.sh`, `3-restaurar-con-cuentas.sh`, `probar-permisos.sh`, `SALIDA.md`, pasos 2.1 a 3.5, 2026-12-09), revisión `aa7a889`.

**Sección 3 · Contraste**

<a id="u-n2-9"></a>
## U-N2.9 Contraste: un DAO tradicional que propaga la transacción, frente a la unidad de trabajo de EF Core

Marca PPS: opcional (el Plan de Trabajo de la PPS no lo necesita, como las transacciones explícitas de [T-N2.1.3](#t-n2-1-3); el temario de las guías)

**Qué es.** El alta de un bacheo puede escribir en dos tablas: el bacheo nuevo y un cambio en su tramo. Si la segunda escritura falla, la base puede quedar a medias: el bacheo registrado y el tramo sin cambiar. Con EF Core, una sola llamada a `SaveChangesAsync` evita eso sin que se vea cómo ([T-N2.1.3](#t-n2-1-3)). Este capítulo escribe la misma alta sin ORM, con el SQL a mano, para que se vea quién abre la transacción, quién la pasa y quién la confirma, y compara tres lugares donde puede vivir esa garantía: el contexto de EF, el servicio y la base. Cierra con dos transacciones al mismo tiempo: qué ve una de lo que escribe y confirma la otra, según el nivel de aislamiento que pidió.

**Para quién.** Quien ya escribió la porción del bacheo (E2) con EF Core y va a encontrarse con código de acceso a datos escrito a mano: un sistema anterior, un ejemplo de internet, o QGIS escribiendo en la misma base. Sirve con el método tradicional y con SDD (C1). Es opcional para la PPS: la guía enseña EF Core, y este capítulo es el contraste que explica qué hace EF por vos. E1 a E7 son los escenarios del caso y C1 a C5, los contextos que cambian la respuesta; los define el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Escribir la misma alta de dos tablas con un DAO sobre Npgsql que recibe la transacción y con EF Core, provocar un fallo en la segunda escritura y explicar, con la captura de la base, qué quedó y quién lo decidió. Se comprueba con el punto 3 de la definición de terminado del Plan de Trabajo de la PPS, «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla», en la parte que toca a la base: la integración contra PostgreSQL con PostGIS que muestra qué queda tras cada variante. Y con una pregunta de identificación: dada una firma con la transacción como parámetro, decir quién la abre y quién la confirma (el temario de las guías). Del último tema, [T-N2.9.4](#t-n2-9-4), deja explicar con una corrida de dos sesiones qué ve cada una según el nivel que pidió, y atrapar el 40001 de SERIALIZABLE para correr la transacción entera de nuevo.

**Qué hay que saber antes.**
- [U-N2.7](#u-n2-7) (guía 1, EF Core): el contexto y su vida ([T-N2.7.1](#t-n2-7-1)) y el seguimiento de cambios ([T-N2.7.2](#t-n2-7-2)).
- [T-N2.1.3](#t-n2-1-3) (guía 1, confirmación y unidad de trabajo): `SaveChangesAsync` y quién confirma.
- [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (guía 1, el caso de uso): el repositorio como puerto ([T-N1.5.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2)) y el caso de uso con dos entidades, el alta del bacheo ([T-N1.5.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-4)).
- Para correr el ejemplo: la base en un contenedor ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), complemento de Entorno) y el proveedor de PostgreSQL para .NET ([T-N2.2.1](#t-n2-2-1)).
- Leer un `INSERT` y un `UPDATE` de SQL: se da por sabido; ninguna unidad del temario enseña SQL desde cero (deuda anotada para el temario).
- La historia HC-5 (alta de un bacheo) y el diccionario de datos v1, filas del tramo y del bacheo: se dan hechos en `Caso-De-Estudio.md` (§3.2, §4.3 y §4.4).

**Ejemplo base: EJ-N2.17, la misma alta en siete variantes.** Atraviesa las tres primeras secciones; cada una lo nombra por id y usa sus variantes. La cuarta, [T-N2.9.4](#t-n2-9-4), usa su propio ejemplo, EJ-N2.18, con dos sesiones contra la misma base.
- **Estado:** AC, construido y con salida capturada.
- **Qué demuestra:** la misma alta de dos tablas, escrita con un DAO y con EF Core, con un fallo provocado en la segunda escritura, y lo que queda en la base después de cada variante. El alta registra un bacheo en un tramo **incompleto** (sin código) y, en el mismo acto, lo completa: le pone su código y, con él, su ruta. Son dos escrituras: el `INSERT` del bacheo y el `UPDATE` del tramo.
- **Precondiciones:** el SDK de `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; los paquetes de `Directory.Packages.props` de la raíz del repo (`Microsoft.EntityFrameworkCore` y `Microsoft.EntityFrameworkCore.Relational` 10.0.12, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; `Npgsql` 10.0.3 llega con el proveedor); una base PostgreSQL vacía (la corrida usó `postgis/postgis:18-3.7`, PostgreSQL 18.7). El programa borra y vuelve a crear sus cuatro tablas: no se corre contra una base con datos.
- **Resultado esperado** (medido en su `SALIDA.md`): con un código libre, las siete variantes escriben las dos tablas; con un código repetido, la base rechaza el `UPDATE` del tramo con `23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"`, y quedan a medias A, B-2 y C-1, mientras que en B, C, B-1 y D no queda nada.
- **No es una copia de la cadena:** es un solo proyecto de consola, con una carpeta por capa y un tramo y un bacheo reducidos a lo que el contraste necesita. Las cuatro tablas son las que dejan las migraciones `Inicial` y `Bacheos` de la cadena (EJ-N3.3), escritas a mano en `Base/esquema.sql`, porque en el mundo del DAO el SQL lo escribe uno.
- **Dónde:** `Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/` del repo de guías, con su `README.md` y su `SALIDA.md`, capturada el 2026-12-09 con el SDK 10.0.403; revisión `c8a6e00` del repo de guías.

| Letra | Variante | Sección que la usa |
| --- | --- | --- |
| A | DAO sin transacción | [T-N2.9.1](#t-n2-9-1) |
| B | DAO con la transacción propagada | [T-N2.9.2](#t-n2-9-2) |
| B-1 | El servicio abre la transacción y no se la pasa a los DAO | [T-N2.9.2](#t-n2-9-2) |
| B-2 | El servicio abre la transacción y un DAO abre su propia conexión | [T-N2.9.2](#t-n2-9-2) |
| C | EF Core, un `SaveChangesAsync` | [T-N2.9.3](#t-n2-9-3) |
| C-1 | EF Core, dos `SaveChangesAsync` | [T-N2.9.3](#t-n2-9-3) |
| D | Un procedimiento en la base, con un solo `CALL` (forma propia del ejemplo) | [T-N2.9.3](#t-n2-9-3) |

A, B y C son las tres del temario. B-1, B-2, C-1 y D se sumaron para responder las preguntas guía del capítulo y la tercera fila de [T-N2.9.3](#t-n2-9-3). El mismo proyecto trae, además, las variantes de [T-N2.7.6](#t-n2-7-6) (D-EF y su control D-EF-1, INY, Q, F-1, F-2 y P-OUT): SQL propio llamado desde el contexto de EF Core. Esta unidad no las usa, y la tabla sigue con las siete.

```mermaid
flowchart LR
  subgraph App[Programa .NET]
    S[Servicio del alta<br/>Application]
    DT[TramoDao]
    DB[BacheoDao]
    CX[ContrasteDbContext<br/>EF Core 10.0.12]
  end
  S -->|B: conexión y transacción| DT
  S -->|B: conexión y transacción| DB
  S -->|C: Add, Completar, SaveChangesAsync| CX
  DT --> PG[(PostgreSQL 18.7)]
  DB --> PG
  CX --> PG
  S -->|D: un CALL| PG
```

Las flechas dicen quién le habla a quién en cada variante; el ejemplo es un solo proyecto, así que no son referencias de proyecto como las de [T-N1.1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-1-2).

**El cambio de estado del tramo.** La ficha del temario pide «alta de un bacheo y cambio de estado de su tramo» (el temario de las guías). El diccionario de datos v1 no le da al tramo un campo de estado; el único estado que nombra es «incompleto», un tramo sin código, que sólo puede llegar desde QGIS (`Caso-De-Estudio.md` §4.3, fila «Código»). El ejemplo usa ese: el cambio de estado es completar el tramo. La historia que completa tramos es de los Bloques 1 y 2 y todavía no está escrita (`Caso-De-Estudio.md` §8): aquí se usa sólo como segunda escritura, y sus datos son ILUSTRATIVOS. El fallo, en cambio, lo da una regla del diccionario: el código del tramo no se repite, y la base lo hace cumplir con su índice único.

**Temas.** [T-N2.9.1 El DAO tradicional](#t-n2-9-1) · [T-N2.9.2 La transacción propagada](#t-n2-9-2) · [T-N2.9.3 Tres lugares para la atomicidad](#t-n2-9-3) · [T-N2.9.4 Niveles de aislamiento](#t-n2-9-4)

<a id="t-n2-9-1"></a>
### T-N2.9.1 El DAO tradicional

Marca PPS: opcional · Escenarios: E2 · Ejemplos: EJ-N2.17 (AC, ejemplo base: los dos DAO y la variante A)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir el acceso a datos de una tabla sin ORM: el SQL a mano, los parámetros, la lectura de la fila y la construcción del objeto. Y a ver qué deja de hacer por vos EF Core cuando no está.

**Qué se necesita.** El repositorio de [T-N1.5.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2) y el seguimiento de cambios de [T-N2.7.2](#t-n2-7-2). Para correr el ejemplo, una base PostgreSQL vacía.

Hasta acá, EF Core armó cada `INSERT` y cada `UPDATE`, siguió los cambios y confirmó. Un objeto de acceso a datos tradicional no hace nada de eso: ejecuta el SQL que le escribiste y te devuelve lo que leyó. Esta sección escribe dos, uno para el tramo y otro para el bacheo, y hace el alta con ellos sin abrir ninguna transacción. Con un código repetido, el resultado es el que este capítulo quiere evitar: el bacheo queda y el tramo no cambia.

#### 2. Definición

**¿Qué escribo yo cuando no hay un ORM que arme el SQL ni siga los cambios?**

**Respuesta: una clase por tabla, con el SQL de cada operación escrito a mano, que lo ejecuta con los parámetros que recibe y arma los objetos con las filas que lee: un objeto de acceso a datos, o DAO (*Data Access Object*).**

Resuelve dónde va el SQL cuando nadie lo genera: en un solo lugar por tabla, fuera del servicio y fuera de la pantalla. El DAO no sabe de casos de uso: ejecuta lo que se le pide. Un **ORM** (*object-relational mapper*) «traduce objetos a filas y al revés, y además sigue los cambios de los objetos que entregó para confirmarlos juntos»; su vecino, el **micro-ORM**, «hace sólo la mitad: recibe el SQL escrito a mano, ejecuta y materializa los objetos del resultado; no arma la consulta, no sigue nada y no confirma nada» (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`). El DAO de esta sección hace todavía menos que un micro-ORM: también materializa a mano. **Materializar** es armar un objeto con los valores de una fila; aquí lo hace `Tramo.DesdeLaBase`. **Qué no es:** el repositorio de Clean ([T-N1.5.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2)). El repositorio es un puerto del dominio, uno por raíz de agregado, con la forma que pide el caso de uso; el DAO es un detalle de Infrastructure, uno por tabla, con la forma de las órdenes SQL. Un repositorio puede implementarse con DAO por dentro, pero el caso de uso no se entera. El ejemplo de este capítulo omite el repositorio a propósito, para que se vea la transacción: su servicio usa los DAO directo, y eso tiene un precio ([T-N2.9.2](#t-n2-9-2)).

**Si mando una orden a la base sin haber abierto nada, ¿cuándo queda escrita?**

**Respuesta: apenas termina bien: la base envuelve cada orden suelta en su propia transacción y la confirma sola.**

Resuelve por qué el alta de la variante A queda a medias. «PostgreSQL actually treats every SQL statement as being executed within a transaction. If you do not issue a `BEGIN` command, then each individual statement has an implicit `BEGIN` and (if successful) `COMMIT` wrapped around it» ([PostgreSQL 18, *Transactions*](https://www.postgresql.org/docs/18/tutorial-transactions.html)). Cuando cada DAO abre su conexión y manda su orden, cada orden es una transacción: el `INSERT` del bacheo ya está confirmado cuando el `UPDATE` del tramo falla, y nadie lo deshace. Este modo, en que cada orden se confirma sola, se llama *autocommit*; así lo nombra, por ejemplo, la consola de PostgreSQL, `psql`, en su variable `AUTOCOMMIT`: «When `on` (the default), each SQL command is automatically committed upon successful completion» ([PostgreSQL 18, *psql*](https://www.postgresql.org/docs/18/app-psql.html)). **Qué no es:** «no hay transacción». Hay una por orden; lo que falta es una que agrupe las dos.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Un alta de una sola escritura con un DAO no queda a medias: cada orden es su transacción. La guía la hace con EF Core ([T-N2.1.3](#t-n2-1-3)) | — |
| E2 | El alta del bacheo con su segunda escritura escrita a mano: dónde va el SQL y por qué, sin transacción, queda a medias | C1: ver el párrafo de abajo. C5: el tramo incompleto es un estado de carga del dato; aquí sólo se usa como segunda escritura |
| E3 | QGIS escribe en las mismas tablas con su propia conexión, como un DAO más: lo que la aplicación agrupe en su transacción no alcanza a QGIS | La edición desde QGIS es de [U-N2.5](#u-n2-5) y del complemento de Mapas |
| E4 | El esquema de `Base/esquema.sql` se crea a mano en cada corrida; en el caso de estudio, el esquema lo crean las migraciones ([U-N2.3](#u-n2-3)) | C3 |
| E5 a E7 · No aplica | E5 guarda en el teléfono con su propia base local; E6 es de la extensión `X`; E7 decide qué construir antes del código | — |

En C1: con el método tradicional (B), el practicante escribe los dos DAO y provoca el fallo; con SDD (C), la tarea pide la captura de la base después de la variante A como evidencia (el temario de las guías).

#### 4. Ejemplos concretos

**EJ-N2.17 (ejemplo base), los DAO y la variante A.** Lo que se escribe a mano en esta sección son los dos DAO, en `src/EJ-N2.17.Contraste/Infrastructure/Dao/`. Cada operación tiene dos firmas: sin transacción, que abre su propia conexión, y con la conexión y la transacción de quien llama, que usa la sección siguiente. `NpgsqlDataSource` es el objeto de Npgsql que reparte conexiones a la base a partir de la cadena de conexión.

```csharp
// src/EJ-N2.17.Contraste/Infrastructure/Dao/TramoDao.cs
using Contraste.Domain;
using Npgsql;

namespace Contraste.Infrastructure.Dao;

/// <summary>
/// El DAO del tramo: una clase por tabla, con el SQL escrito a mano sobre Npgsql. No arma la consulta,
/// no sigue los cambios y no confirma nada: ejecuta lo que se le pide y materializa lo que lee.
/// Cada operación tiene dos firmas: sin transacción (abre su propia conexión y la base confirma sola cada orden)
/// y con la conexión y la transacción de quien la llama (la transacción propagada).
/// </summary>
public class TramoDao(NpgsqlDataSource fuente)
{
    private const string Leer =
        """SELECT "Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm" FROM "Tramos" WHERE "Id" = $1""";

    private const string Completar =
        """UPDATE "Tramos" SET "Codigo" = $1, "RutaCodigo" = $2 WHERE "Id" = $3""";

    // ---- Sin transacción: cada método abre y cierra su conexión.

    public async Task<Tramo?> ObtenerAsync(Guid id)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        return await ObtenerAsync(id, conexion, null);
    }

    public async Task CompletarAsync(Tramo tramo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        Bitacora.Dao("UPDATE \"Tramos\" SET \"Codigo\" …   (conexión propia, sin transacción)");
        await EjecutarCompletarAsync(tramo, conexion, null);
    }

    // ---- Con la transacción propagada: la conexión y la transacción son de quien llama.

    public async Task<Tramo?> ObtenerAsync(Guid id, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        await using var orden = new NpgsqlCommand(Leer, conexion, transaccion);
        orden.Parameters.AddWithValue(id);
        await using var fila = await orden.ExecuteReaderAsync();
        if (!await fila.ReadAsync())
            return null;
        return Tramo.DesdeLaBase(
            fila.GetGuid(0),
            fila.IsDBNull(1) ? null : fila.GetString(1),
            fila.IsDBNull(2) ? null : fila.GetString(2),
            (Superficie)fila.GetInt32(3),
            fila.GetDecimal(4),
            fila.GetDecimal(5));
    }

    public async Task CompletarAsync(Tramo tramo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        Bitacora.Dao("UPDATE \"Tramos\" SET \"Codigo\" …   (conexión del servicio, "
                     + (transaccion is null ? "sin pasarle la transacción)" : "con su transacción)"));
        await EjecutarCompletarAsync(tramo, conexion, transaccion);
    }

    private static async Task EjecutarCompletarAsync(Tramo tramo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        await using var orden = new NpgsqlCommand(Completar, conexion, transaccion);
        orden.Parameters.AddWithValue(tramo.Codigo!);
        orden.Parameters.AddWithValue(tramo.RutaCodigo!);
        orden.Parameters.AddWithValue(tramo.Id);
        await orden.ExecuteNonQueryAsync();
    }
}
```

```csharp
// src/EJ-N2.17.Contraste/Infrastructure/Dao/BacheoDao.cs
using Contraste.Domain;
using Npgsql;

namespace Contraste.Infrastructure.Dao;

/// <summary>
/// El DAO del bacheo. Las mismas dos firmas que el del tramo: sin transacción, o con la de quien llama.
/// </summary>
public class BacheoDao(NpgsqlDataSource fuente)
{
    private const string Insertar =
        """INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") VALUES ($1, $2, $3, $4, $5)""";

    // ---- Sin transacción: abre su conexión, y la base confirma el INSERT apenas termina.
    public async Task InsertarAsync(Bacheo bacheo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        Bitacora.Dao("INSERT INTO \"Bacheos\" …   (conexión propia, sin transacción)");
        await EjecutarAsync(bacheo, conexion, null);
    }

    // ---- Con la transacción propagada: la firma cambia, y cada llamada lleva la conexión y la transacción.
    public async Task InsertarAsync(Bacheo bacheo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        Bitacora.Dao("INSERT INTO \"Bacheos\" …   (conexión del servicio, "
                     + (transaccion is null ? "sin pasarle la transacción)" : "con su transacción)"));
        await EjecutarAsync(bacheo, conexion, transaccion);
    }

    private static async Task EjecutarAsync(Bacheo bacheo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        await using var orden = new NpgsqlCommand(Insertar, conexion, transaccion);
        orden.Parameters.AddWithValue(bacheo.Id);
        orden.Parameters.AddWithValue(bacheo.TramoId);
        orden.Parameters.AddWithValue(bacheo.ProgresivaKm);
        orden.Parameters.AddWithValue(bacheo.AreaM2);
        orden.Parameters.AddWithValue((int)bacheo.Estado);
        await orden.ExecuteNonQueryAsync();
    }
}
```

Tres cosas que EF hacía y aquí escribís vos: los nombres de tabla y de columna en cada orden (entre comillas dobles, escritos igual que en `Base/esquema.sql`, que los crea así); los parámetros posicionales `$1`, `$2`, en el orden en que se agregan, que separan los valores del texto SQL; y la lectura columna por columna, con `IsDBNull` para el código y la ruta, que faltan en un tramo incompleto. `Bitacora.Dao` sólo escribe en la consola lo que pasa, para que la salida lo muestre.

El tramo y el bacheo son los de la cadena reducidos ([T-N1.5.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-4)): `Bacheo.Crear` recibe el tramo y comprueba que la progresiva esté dentro; `Tramo.Completar` le pone el código y la ruta, y rechaza un tramo que ya tiene código o un código mal formado. Están completos en `src/EJ-N2.17.Contraste/Domain/`.

El servicio de la variante A, en `src/EJ-N2.17.Contraste/Application/AltasConDao.cs`, llama a las firmas sin transacción:

```csharp
// src/EJ-N2.17.Contraste/Application/AltasConDao.cs (fragmento: variante A)
/// <summary>A · Sin transacción: cada DAO abre su conexión y la base confirma cada orden apenas termina.</summary>
public async Task SinTransaccionAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
{
    var tramo = await tramos.ObtenerAsync(tramoId) ?? throw new DomainException("El tramo no existe.");
    var bacheo = Bacheo.Crear(tramo, progresivaKm, areaM2);
    tramo.Completar(codigo);

    await bacheos.InsertarAsync(bacheo);   // primera escritura: queda confirmada
    await tramos.CompletarAsync(tramo);    // segunda escritura: si falla, la primera ya no se deshace
}
```

El alta no pregunta si el código ya existe, a propósito, para que el fallo llegue a la base. En la cadena, esa pregunta la hace el caso de uso antes de escribir ([T-N2.1.3](#t-n2-1-3)).

Resultado de la variante A (`SALIDA.md`, «Salida completa»). Con el código libre `RN99990030`, las dos escrituras quedan. Con `RN99990020`, que ya tiene otro tramo:

```text
--- A, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [DAO]      INSERT INTO "Bacheos" …   (conexión propia, sin transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión propia, sin transacción)
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)
```

El bacheo quedó y el tramo sigue incompleto: la base está a medias. 23505 es el código de PostgreSQL para una clave única repetida, y `IX_Tramos_Codigo` es el índice único del código del tramo.

Dónde: EJ-N2.17, `Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/`, `SALIDA.md`, variante A; SDK 10.0.403, PostgreSQL 18.7, 2026-12-09; revisión `c8a6e00`.

Para correrlo (`SALIDA.md`, «Qué se corrió»), desde la raíz del repo de guías se abren dos contenedores, la base y el SDK; las órdenes que siguen al primer bloque se escriben adentro del segundo. El programa corre las siete variantes, cada una con el código libre y con el repetido (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-17-pg -e POSTGRES_PASSWORD=guias -e POSTGRES_DB=contraste \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-17-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Contraste=Host=localhost;Port=5432;Database=contraste;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-17-pg
```

Adentro del SDK, desde la carpeta del ejemplo:

```bash
dotnet build EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo.slnx
dotnet run --no-build --project src/EJ-N2.17.Contraste
```

#### 5. Preguntas guía

- ¿Qué tres trabajos hace EF Core en el alta que el DAO te deja a vos? Señalalos en `TramoDao.cs`.
  *Pista:* [T-N2.9.1, parte 4](#t-n2-9-1), el párrafo que sigue a los dos DAO; y, en la parte 2, qué hace un ORM y qué deja de hacer el DAO.
- ¿Por qué la variante A deja el bacheo en la base si la segunda orden falló? Respondé con lo que hace la base con una orden suelta.
  *Pista:* la segunda pregunta de la [parte 2](#t-n2-9-1), con su cita de PostgreSQL, y el resultado de la variante A al final de la parte 4.
- Si cambiás el orden de las dos escrituras (primero el tramo, después el bacheo), ¿qué queda con el código repetido? No está corrido: razonalo y, si querés, correlo con el ejemplo.
  *Pista:* no está corrido en la guía: se razona con la segunda pregunta de la [parte 2](#t-n2-9-1) y el servicio de la variante A de la parte 4, y se responde con la corrida de EJ-N2.17 con las dos llamadas de `AltasConDao.cs` invertidas.
- ¿Qué diferencia hay entre `TramoDao` e `ITramoRepository`? ¿Quién conoce a cada uno?
  *Pista:* el «Qué no es» de la primera pregunta de la [parte 2](#t-n2-9-1) y la primera fila de la tabla de la parte 6.
- ¿Cuándo no aplica? Cuando el proyecto usa EF Core, como el caso de estudio: el DAO es el contraste, no la forma de la guía. Y una sola escritura no necesita agruparse: con un DAO, ya es su propia transacción.
  *Pista:* la fila E1 de la [parte 3](#t-n2-9-1) y la segunda pregunta de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El SQL armado sumando textos con los valores del usuario | El SQL fijo, con parámetros `$1`, `$2` |
| El servicio arma el SQL y abre las conexiones | El SQL vive en el DAO de su tabla; el servicio llama métodos |
| «El DAO es mi repositorio» | El DAO es por tabla, en Infrastructure; el repositorio es un puerto por agregado y puede usar el DAO por dentro |
| Dos escrituras que van juntas, cada una con su conexión | Las dos en una transacción ([T-N2.9.2](#t-n2-9-2)) |

**Antipatrones.** Leer una columna que admite nulos sin preguntar `IsDBNull`; repetir el mismo SQL en varios DAO; creer que, sin `BEGIN`, no hubo transacción.

**Puntos clave.**
- El DAO ejecuta y materializa; no arma, no sigue y no confirma.
- Sin una transacción que las agrupe, cada orden se confirma sola.
- La variante A deja la base a medias: es el problema del capítulo.

#### 7. Anexo

Plantilla comentada de un DAO, una por tabla:

| Campo | Pregunta que lo completa |
| --- | --- |
| Tabla | ¿Qué tabla atiende, con qué nombre exacto en la base? |
| Órdenes | ¿Qué SQL manda cada método, con qué parámetros y en qué orden? |
| Firmas | ¿Tiene firma sin transacción, con la conexión y la transacción de quien llama, o las dos? |
| Materialización | ¿Qué columnas lee, cuáles pueden venir nulas y qué método del dominio arma el objeto? |
| Qué no hace | ¿Quién decide confirmar? Nunca el DAO |

**Lista de verificación.**
- [ ] Ninguna orden mezcla valores del usuario con el texto SQL.
- [ ] Cada columna que admite nulos se lee con `IsDBNull`.
- [ ] El DAO no abre ni confirma una transacción por su cuenta.
- [ ] Las escrituras que van juntas no usan la firma sin transacción.

**Fuentes.** `ARQ`, en [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md` (versión 2.5.0, revisión `19fa5b9`, consultado el 2026-12-09); [PostgreSQL 18, *Transactions*](https://www.postgresql.org/docs/18/tutorial-transactions.html), consultado el 2026-12-09; [PostgreSQL 18, *psql*](https://www.postgresql.org/docs/18/app-psql.html), variable `AUTOCOMMIT`, consultado el 2026-12-09; `Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/SALIDA.md`, variante A, revisión `c8a6e00`; `Caso-De-Estudio.md`, §4.3 y §4.4.

<a id="t-n2-9-2"></a>
### T-N2.9.2 La transacción propagada

Marca PPS: opcional · Escenarios: E2 · Ejemplos: EJ-N2.17 (ver [T-N2.9.1](#t-n2-9-1)): las variantes B, B-1 y B-2

#### 1. Resumen ejecutivo

**Qué se aprende.** A agrupar las dos escrituras del alta en una transacción que abre el servicio y les pasa a los DAO, a leer en una firma quién abre y quién confirma, y a reconocer los dos olvidos posibles y lo que dejan en la base.

**Qué se necesita.** Los DAO de [T-N2.9.1](#t-n2-9-1), con su firma que recibe la conexión y la transacción.

La variante A dejó la base a medias porque cada orden se confirmó sola. La salida es una transacción que agrupe las dos, y alguien tiene que abrirla: el servicio del alta, que es quien sabe que el bacheo y el tramo van juntos. Para que los DAO escriban dentro de ella, el servicio se la pasa en cada llamada. Esta sección lo hace, provoca el fallo y prueba dos olvidos: no pasar la transacción, y llamar a un DAO que abre su propia conexión. Sólo uno de los dos deja la base a medias, y por qué depende del proveedor.

#### 2. Definición

**Si guardo el bacheo y falla el cambio de estado del tramo, ¿qué queda en la base, y quién lo decidió?**

**Respuesta: no queda nada si quien abrió la transacción, el servicio, les pasó la misma conexión y la misma transacción a los dos DAO y la deshizo al fallar; eso es propagar la transacción.**

Propagar es pasarle a cada método que escribe la misma conexión y la misma transacción (el temario de las guías). Resuelve el alta a medias de [T-N2.9.1](#t-n2-9-1): las dos órdenes van en una transacción, que el servicio confirma una vez al final (`CommitAsync`) o deshace entera si algo falla (`RollbackAsync`). Una **transacción** es un grupo de órdenes que la base aplica entero o no aplica: «it bundles multiple steps into a single, all-or-nothing operation» ([PostgreSQL 18, *Transactions*](https://www.postgresql.org/docs/18/tutorial-transactions.html)). **Qué no es:** la unidad de trabajo de [T-N2.1.3](#t-n2-1-3). La unidad de trabajo junta los cambios en memoria y confirma una vez, sin que ningún método reciba la transacción; la transacción propagada viaja como parámetro por cada llamada, y cada DAO tiene que usarla.

**¿Qué precio paga el servicio por abrir la transacción?**

**Respuesta: tiene que conocer la conexión a la base, que es un detalle de Infrastructure, y por eso la capa de aplicación queda atada al proveedor de datos.**

Para abrir una transacción hace falta una conexión abierta, y la conexión es de Infrastructure: el servicio, que es de Application, no debería conocerla ([T-N1.1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-1-2) fija la regla de dependencia). En el ejemplo se ve en las directivas `using` de `AltasConDao.cs`, y la dependencia es doble: `using Npgsql;`, el proveedor, y `using Contraste.Infrastructure.Dao;`, porque el servicio recibe los DAO concretos, `TramoDao` y `BacheoDao`. La segunda la pone el ejemplo, que omite a propósito el puerto del repositorio ([T-N1.5.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2)) para que se vea la transacción; con el puerto, esa desaparece, y la primera queda, porque la conexión y la transacción siguen siendo de Npgsql. Hay salidas, como un puerto propio que abra y entregue la transacción, pero ninguna sin un costo, y este capítulo no elige una: deja la tensión declarada, como criterio de esta guía. **Qué no es:** la unidad de trabajo, cuyo puerto `IUnidadDeTrabajo` no expone ni conexión ni transacción, y por eso no ata la capa de aplicación al proveedor ([T-N2.1.3](#t-n2-1-3)). Tampoco es un error del ejemplo: es la forma de la transacción propagada.

**Si el servicio abre la transacción pero no se la pasa a los DAO, ¿quién confirma?**

**Respuesta: con Npgsql, la misma transacción del servicio, siempre que los DAO usen su misma conexión: en PostgreSQL la transacción es de la conexión, no de cada orden.**

Es lo que midió la variante B-1, y lo dice la documentación del proveedor: «it isn't necessary to pass the `NpgsqlTransaction` object returned from `BeginTransaction()` to commands you execute», aunque «for maximum portability it's recommended to set the transaction on your commands» ([Npgsql, *Basic Usage*](https://www.npgsql.org/doc/basic-usage.html)). Con otro proveedor de datos el resultado puede ser otro: no se midió y queda SIN VERIFICAR. **Qué no es:** el olvido de la variante B-2, que sí deja la base a medias: un DAO que abre **otra** conexión escribe en otra transacción, que la base confirma sola, y el `RollbackAsync` del servicio no la alcanza. Tampoco es un permiso para no pasar la transacción: pasarla es lo que hace que el código no dependa de una particularidad del proveedor.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo es una sola escritura: no necesita propagar nada | — |
| E2 | El alta del bacheo y el cambio de su tramo quedan juntos o no quedan, con la transacción en manos del servicio | C1: ver el párrafo de abajo |
| E3 | La transacción del servicio no agrupa lo que escribe QGIS, que usa su propia conexión. Si QGIS cambia otra fila, no espera al `COMMIT` del servicio; si cambia la misma fila del tramo, espera a que el servicio confirme o deshaga: «the would-be updater will wait for the first updating transaction to commit or roll back» ([PostgreSQL 18, *Transaction Isolation*](https://www.postgresql.org/docs/18/transaction-iso.html), §13.2.1). El ejemplo no lo corre | La edición desde QGIS es de [U-N2.5](#u-n2-5) |
| E4 | Sin cambios: la transacción es la misma en cualquier base PostgreSQL | — |
| E5 a E7 · No aplica | E5 guarda en el teléfono con su propia transacción local ([T-N13.6.2](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-2)); E6 es de la extensión `X`; E7 decide qué escrituras van juntas en la historia, antes del código | — |

En C1: con el método tradicional (B), el practicante escribe el servicio de la variante B y provoca el fallo; con SDD (C), la tarea pide la captura de la base tras cada variante (el temario de las guías). Con los dos métodos, la pregunta de identificación es la misma: dada una firma con la transacción como parámetro, quién la abre y quién la confirma.

#### 4. Ejemplos concretos

**EJ-N2.17 (ver [T-N2.9.1](#t-n2-9-1)), variantes B, B-1 y B-2.** Se usan los DAO de la sección anterior, con su firma que recibe la conexión y la transacción. Lo que se escribe a mano aquí es el servicio, en `src/EJ-N2.17.Contraste/Application/AltasConDao.cs`. Su encabezado y la variante B:

```csharp
// src/EJ-N2.17.Contraste/Application/AltasConDao.cs (encabezado y variante B)
using Contraste.Domain;
using Contraste.Infrastructure.Dao;
using Npgsql;

namespace Contraste.Application;

/// <summary>
/// El alta de un bacheo que, en el mismo acto, completa su tramo (le pone el código): dos escrituras en dos
/// tablas, primero el INSERT del bacheo y después el UPDATE del tramo. Cuatro formas de hacerla con el DAO.
///
/// La tensión de la transacción propagada se ve en las directivas using de este archivo: el servicio, que es de la capa de
/// aplicación, abre la transacción, y para abrirla necesita una NpgsqlConnection, que es de Infrastructure.
/// </summary>
public class AltasConDao(NpgsqlDataSource fuente, TramoDao tramos, BacheoDao bacheos)
{
    /// <summary>
    /// B · Con la transacción propagada: el servicio abre la conexión y la transacción, se las pasa a cada DAO,
    /// y confirma una vez al final. Si algo falla antes del Commit, la deshace entera.
    /// </summary>
    public async Task ConTransaccionPropagadaAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        await using var transaccion = await conexion.BeginTransactionAsync();
        Bitacora.Servicio("BEGIN: abre la conexión y la transacción");
        try
        {
            var tramo = await tramos.ObtenerAsync(tramoId, conexion, transaccion)
                        ?? throw new DomainException("El tramo no existe.");
            var bacheo = Bacheo.Crear(tramo, progresivaKm, areaM2);
            tramo.Completar(codigo);

            await bacheos.InsertarAsync(bacheo, conexion, transaccion);
            await tramos.CompletarAsync(tramo, conexion, transaccion);

            await transaccion.CommitAsync();
            Bitacora.Servicio("COMMIT");
        }
        catch
        {
            await transaccion.RollbackAsync();
            Bitacora.Servicio("ROLLBACK");
            throw;
        }
    }

    // … las variantes A (T-N2.9.1), B-1, B-2 y D (T-N2.9.3), en el mismo archivo
}
```

Leé la firma de `InsertarAsync(Bacheo, NpgsqlConnection, NpgsqlTransaction?)`: la transacción entra como parámetro, así que el DAO no la abre ni la confirma. La abre quien la crea, `BeginTransactionAsync`, y la confirma quien llama a `CommitAsync`: los dos, el servicio. El `throw;` del `catch` vuelve a lanzar el error después de deshacer, para que quien llamó al servicio se entere.

Las variantes B-1 y B-2 son el mismo método con un olvido cada una. B-1 abre la transacción igual que B, pero les pasa `null` a los DAO:

```csharp
// variante B-1, las tres líneas que cambian respecto de B
var tramo = await tramos.ObtenerAsync(tramoId, conexion, null)
            ?? throw new DomainException("El tramo no existe.");
// …
await bacheos.InsertarAsync(bacheo, conexion, null);   // olvido: no le pasa la transacción
await tramos.CompletarAsync(tramo, conexion, null);    // olvido: tampoco aquí
```

B-2 llama a la firma sin transacción del DAO del bacheo, que abre su propia conexión; el tramo sí va con la transacción. Cambia sólo la primera de estas dos líneas; la segunda es igual que en B y queda para comparar:

```csharp
// variante B-2, la línea que cambia respecto de B, y la que sigue igual
await bacheos.InsertarAsync(bacheo);                       // olvido: otra conexión, otra transacción
await tramos.CompletarAsync(tramo, conexion, transaccion);
```

Resultado con el código repetido `RN99990020` (`SALIDA.md`, «Salida completa»; con el código libre, las tres escriben las dos tablas):

```text
--- B, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión del servicio, con su transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, con su transacción)
    [servicio] ROLLBACK
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

--- B-1, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión del servicio, sin pasarle la transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, sin pasarle la transacción)
    [servicio] ROLLBACK
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

--- B-2, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión propia, sin transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, con su transacción)
    [servicio] ROLLBACK
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)
```

B no deja nada: el servicio deshizo la transacción. B-1 tampoco, medido con Npgsql 10.0.3 y PostgreSQL 18.7: las órdenes fueron por la conexión del servicio y corrieron dentro de su transacción aunque no se la pasaran. B-2 deja el bacheo: su `INSERT` fue por otra conexión, la base lo confirmó solo, y el `ROLLBACK` del servicio deshizo sólo el `UPDATE`.

Dónde: EJ-N2.17, `Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/`, `SALIDA.md`, variantes B, B-1 y B-2; SDK 10.0.403, PostgreSQL 18.7, 2026-12-09; revisión `c8a6e00`.

#### 5. Preguntas guía

- ¿Quién confirma si el servicio olvida pasar la transacción? Respondé para B-1 y para B-2, y decí qué cambia entre las dos.
  *Pista:* el resultado con el código repetido y el párrafo que lo sigue, en la [parte 4](#t-n2-9-2); y la tercera pregunta de la parte 2.
- ¿Qué cambia en la firma de cada método cuando la transacción se propaga? Compará las dos firmas de `InsertarAsync`.
  *Pista:* las dos firmas están en `BacheoDao`, en [T-N2.9.1, parte 4](#t-n2-9-1); qué significa recibir la transacción, en el párrafo que lee la firma, en la [parte 4](#t-n2-9-2).
- Dada la firma `Task CompletarAsync(Tramo tramo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)`, ¿quién abre la transacción y quién la confirma?
  *Pista:* el párrafo que lee la firma de `InsertarAsync`, en la [parte 4](#t-n2-9-2): se aplica igual a esta.
- ¿Por qué el servicio, y no un DAO, es quien abre la transacción del alta? ¿Qué sabe él que el DAO no sabe?
  *Pista:* la primera pregunta de la [parte 2](#t-n2-9-2), y lo que la parte 2 de [T-N2.9.1](#t-n2-9-1) dice que el DAO no sabe.
- ¿Qué tiene que conocer la capa de aplicación para abrir la transacción, y qué regla de dependencia toca eso?
  *Pista:* la segunda pregunta de la [parte 2](#t-n2-9-2), con los `using` de `AltasConDao.cs`, y la regla de dependencia de [T-N1.1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-1-2).
- ¿Cuándo no aplica? Cuando el alta escribe una sola vez, y cuando el acceso a datos es EF Core: ahí la unidad de trabajo confirma una vez sin pasar nada ([T-N2.1.3](#t-n2-1-3)).
  *Pista:* la fila E1 de la [parte 3](#t-n2-9-2) y la primera de las tres filas de [T-N2.9.3, parte 2](#t-n2-9-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El servicio abre la transacción y llama a la firma sin transacción de un DAO (B-2) | Todas las escrituras del alta reciben la conexión y la transacción del servicio |
| «B-1 anduvo, así que no hace falta pasar la transacción» | B-1 anduvo con Npgsql; se pasa igual, para no depender del proveedor |
| Un DAO que hace `CommitAsync` | Confirma sólo quien abrió la transacción |
| `catch` que deshace y no vuelve a lanzar | Deshace y relanza, para que quien llamó sepa que falló |

**Antipatrones.** Abrir una transacción por DAO; confirmar antes de la última escritura; mezclar, en un mismo alta, la firma con transacción y la firma sin ella.

**Puntos clave.**
- Propagar es pasar la misma conexión y la misma transacción a cada escritura.
- Abre y confirma el servicio; el DAO sólo la usa.
- Una conexión distinta es una transacción distinta: B-2 queda a medias.
- El precio: la capa de aplicación conoce la conexión.

#### 7. Anexo

Plantilla comentada de la tabla de identificación, una fila por método que escribe:

| Campo | Pregunta que lo completa |
| --- | --- |
| Método | ¿Qué firma tiene? Copiala entera |
| ¿Recibe la transacción? | ¿Hay un parámetro de conexión y de transacción? |
| Quién la abre | ¿Qué método llama a `BeginTransactionAsync` antes de llamar a este? |
| Quién la confirma | ¿Qué método llama a `CommitAsync`, y dónde se llama a `RollbackAsync`? |
| Qué pasa si se olvida | ¿Usa la misma conexión (B-1) u otra (B-2)? ¿Qué queda en la base? |

**Lista de verificación.**
- [ ] Toda escritura del alta recibe la conexión y la transacción del servicio.
- [ ] Ningún DAO abre, confirma ni deshace una transacción que recibió.
- [ ] El `catch` del servicio deshace y vuelve a lanzar.
- [ ] La captura de la base después del fallo muestra cero filas nuevas.

**Para seguir: compartir la transacción con EF Core.** En una base relacional, EF puede escribir dentro de una transacción abierta por otro código: los contextos tienen que «share both a `DbConnection` and a `DbTransaction`», y el contexto se suma a una transacción abierta con `UseTransaction` ([Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions), «Cross-context transaction» y «Using external DbTransactions»). Ningún ejemplo de esta guía lo corre; la explícita de EF es de [T-N2.1.3](#t-n2-1-3).

**Fuentes.** [PostgreSQL 18, *Transactions*](https://www.postgresql.org/docs/18/tutorial-transactions.html); [PostgreSQL 18, *Transaction Isolation*](https://www.postgresql.org/docs/18/transaction-iso.html), §13.2.1, consultado el 2026-12-09; [Npgsql, *Basic Usage*](https://www.npgsql.org/doc/basic-usage.html), consultado el 2026-12-09; [Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions), consultado el 2026-12-09; EJ-N2.17, `SALIDA.md`, variantes B, B-1 y B-2.

<a id="t-n2-9-3"></a>
### T-N2.9.3 Tres lugares para la atomicidad

Marca PPS: opcional · Escenarios: E2 · Ejemplos: EJ-N2.17 (ver [T-N2.9.1](#t-n2-9-1)): las variantes C, C-1 y D, y la tabla de las siete

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir, frente a un alta de varias escrituras, en qué lugar vive la garantía de que queda entera o no queda, y a reconocer el error que la rompe en cada lugar.

**Qué se necesita.** [T-N2.9.1](#t-n2-9-1) y [T-N2.9.2](#t-n2-9-2), y [T-N2.1.3](#t-n2-1-3) para la unidad de trabajo.

La sección anterior puso la garantía en el servicio. No es el único lugar. EF Core la pone en el contexto: lo que juntaste se escribe en una sola llamada. Y la base puede tenerla sola, en un procedimiento que hace todo el alta en una orden. Esta sección corre la misma alta en esos dos lugares, más un error de EF que se parece a la variante A, y deja una tabla de tres filas para decidir. No es una recomendación: la guía enseña EF Core.

#### 2. Definición

**¿Dónde vive la garantía de que el alta queda entera o no queda: en el contexto, en el servicio o en la base?**

**Respuesta: en uno de tres lugares, según quién agrupe las escrituras: el contexto de EF, con una sola confirmación; el servicio, con la transacción propagada; o la base, con un procedimiento que hace el alta en una sola orden.**

La propiedad de que un grupo de órdenes quede entero o no quede se llama **atomicidad**: «A transaction is said to be *atomic*: from the point of view of other transactions, it either happens completely or not at all» ([PostgreSQL 18, *Transactions*](https://www.postgresql.org/docs/18/tutorial-transactions.html)). Las tres filas:
1. **El contexto, la unidad de trabajo de EF.** Los cambios se juntan en memoria y se escriben con un solo `SaveChangesAsync`: «By default, if the database provider supports transactions, all changes in a single call to `SaveChanges` are applied in a transaction» ([Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions)). Es la forma del caso de estudio, con `IUnidadDeTrabajo` ([T-N2.1.3](#t-n2-1-3)).
2. **El servicio, la transacción propagada** ([T-N2.9.2](#t-n2-9-2)).
3. **La base: un procedimiento** que valida, bloquea la fila, escribe y confirma en la transacción de su propia orden, con cero transacciones en .NET. Un **procedimiento almacenado** es un programa guardado en la base que se ejecuta con una orden (`CALL`). Como el `CALL` es una sola orden, la base lo hace entero o lo deshace entero, siempre que el procedimiento no confirme ni deshaga por dentro, como éste: en un procedimiento llamado con `CALL` «it is possible to end transactions using the commands `COMMIT` and `ROLLBACK`» ([PostgreSQL 18, *Transaction Management*](https://www.postgresql.org/docs/18/plpgsql-transactions.html)). La forma que corre el ejemplo, en PostgreSQL, es propia del ejemplo (parte 4).

**Qué no es:** una decisión de arquitectura, un ADR ([U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)), ni un orden de preferencia: la del caso ya está tomada, EF Core y la primera fila (criterio de esta guía: «EF Core en los ejemplos»). Tampoco es «usar EF basta». Y la tercera fila no protege a todos los que escriben en la base: un procedimiento sólo cubre a quien lo llama. QGIS edita las tablas directo, sin `CALL`, y a él lo alcanzan las restricciones de la tabla: el índice único `IX_Tramos_Codigo` rechaza el código repetido con el mismo 23505 venga de donde venga. Llevar más reglas a restricciones o disparadores de la tabla es otra decisión, y la toma el capítulo que integra QGIS (`Caso-De-Estudio.md` §8).

**Si el alta usa EF Core, ¿la garantía queda puesta sola?**

**Respuesta: no; la pone confirmar una vez: con dos `SaveChangesAsync`, cada uno es su propia transacción y el alta queda a medias, como en la variante A.**

Es lo que midió la variante C-1. La unidad de trabajo no es la biblioteca, es la decisión de confirmar una sola vez cuando todas las reglas pasaron ([T-N2.1.3](#t-n2-1-3)). La documentación lo advierte para quien apaga la transacción automática: «If `SaveChanges` needs to execute multiple commands and a failure occurs, earlier commands may have already been committed, leaving partial changes in the database» (misma página, «Controlling automatic transactions»). **Qué no es:** una falla de EF, ni la transacción explícita de [T-N2.1.3](#t-n2-1-3), que sí agrupa varios `SaveChangesAsync` cuando se abre antes con `BeginTransactionAsync`. C-1 no la abre: EF hizo lo que se le pidió dos veces.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Una sola escritura: las tres filas dan lo mismo | — |
| E2 | Elegir y justificar el lugar de la garantía del alta del bacheo; en el caso de estudio, el contexto, con una confirmación | C1: ver el párrafo de abajo |
| E3 | Si QGIS también completa tramos, ninguna de las tres filas lo alcanza: escribe directo en las tablas, sin `CALL` ni transacción de la aplicación. Lo alcanzan las restricciones de la tabla, como el índice único del código. Llevar más reglas a restricciones o disparadores lo decide el capítulo que integra QGIS (`Caso-De-Estudio.md` §8) | C5: el tramo incompleto es el dato que llega por QGIS |
| E4 | El procedimiento es parte del esquema: si existiera en el caso, lo crearía una migración ([U-N2.3](#u-n2-3)), con `migrationBuilder.Sql` ([T-N2.7.6](#t-n2-7-6); en EJ-N2.19, paso 8, la migración `LineaBase` repone una función, un procedimiento, un `CHECK` y una vista: [T-N2.8.5](#t-n2-8-5)) | C3 |
| E5 a E7 · No aplica | E5 tiene su propia base local en el teléfono; E6 es de la extensión `X`; E7 decide qué escrituras van juntas, no dónde vive la garantía | — |

En C1: con el método tradicional (B), el practicante corre las siete variantes y completa la tabla de la parte 7; con SDD (C), la tarea pide la captura de la base tras cada variante (el temario de las guías), y la especificación fija la fila elegida como restricción.

#### 4. Ejemplos concretos

**EJ-N2.17 (ver [T-N2.9.1](#t-n2-9-1)), variantes C, C-1 y D.** Lo que se escribe a mano en esta sección es el servicio con EF Core, `src/EJ-N2.17.Contraste/Application/AltasConEf.cs`. El procedimiento de la variante D, en `Base/esquema.sql`, se lee con la guía que va debajo de él. El contexto, `ContrasteDbContext`, mapea las mismas dos tablas con la API fluida de [T-N2.1.1](#t-n2-1-1) y registra en la consola cada orden SQL y cada transacción que abre, confirma o deshace EF; está completo en `src/EJ-N2.17.Contraste/Infrastructure/Ef/`. El servicio usa el contexto directo, sin `IUnidadDeTrabajo`, para que se vea qué hace `SaveChangesAsync`.

```csharp
// src/EJ-N2.17.Contraste/Application/AltasConEf.cs
using Contraste.Domain;
using Contraste.Infrastructure.Ef;

namespace Contraste.Application;

/// <summary>
/// La misma alta con EF Core. El contexto sigue los cambios (el bacheo agregado, el tramo modificado) y los escribe
/// cuando se le pide. En la cadena, la confirmación pasa por IUnidadDeTrabajo; aquí se llama al contexto directo,
/// para que se vea qué hace SaveChangesAsync.
/// </summary>
public class AltasConEf(string cadena)
{
    /// <summary>C · Un solo SaveChangesAsync: EF abre la transacción, escribe las dos tablas y confirma.</summary>
    public async Task UnaVezAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var contexto = new ContrasteDbContext(cadena);
        var tramo = await contexto.Tramos.FindAsync(tramoId) ?? throw new DomainException("El tramo no existe.");
        contexto.Bacheos.Add(Bacheo.Crear(tramo, progresivaKm, areaM2));
        tramo.Completar(codigo);

        Bitacora.Servicio("SaveChangesAsync, una vez");
        await contexto.SaveChangesAsync();
    }

    /// <summary>
    /// C-1 · Dos SaveChangesAsync, uno por escritura: cada uno es su propia transacción, como el DAO sin
    /// transacción. La unidad de trabajo es confirmar una vez, no usar EF.
    /// </summary>
    public async Task DosVecesAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var contexto = new ContrasteDbContext(cadena);
        var tramo = await contexto.Tramos.FindAsync(tramoId) ?? throw new DomainException("El tramo no existe.");

        contexto.Bacheos.Add(Bacheo.Crear(tramo, progresivaKm, areaM2));
        Bitacora.Servicio("SaveChangesAsync 1, el bacheo");
        await contexto.SaveChangesAsync();

        tramo.Completar(codigo);
        Bitacora.Servicio("SaveChangesAsync 2, el tramo");
        await contexto.SaveChangesAsync();
    }
}
```

Compará `UnaVezAsync` con la variante B: no hay conexión, ni transacción, ni `Commit`, ni `Rollback`. `Completar` sólo cambia la entidad en memoria; el contexto lo anota como `Modified` ([T-N2.7.2](#t-n2-7-2)) y lo escribe al confirmar.

Resultado de C con el código libre (`SALIDA.md`, «Salida completa»; se omite la consulta inicial del tramo). EF mandó el `INSERT` y el `UPDATE` en un solo lote (las dos órdenes en un mismo envío a la base), dentro de una transacción que abrió él mismo, y la confirmó una vez:

```text
    [servicio] SaveChangesAsync, una vez
    [EF Core]  Began transaction with isolation level 'ReadCommitted'.
    [EF Core]  Executed DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Decimal), @p2='?' (DbType = Int32), @p3='?' (DbType = Decimal), @p4='?' (DbType = Guid), @p7='?' (DbType = Guid), @p5='?', @p6='?'], CommandType='Text', CommandTimeout='30']INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);UPDATE "Tramos" SET "Codigo" = @p5, "RutaCodigo" = @p6WHERE "Id" = @p7;
    [EF Core]  Committed transaction.
```

El registro va en una línea por evento, y esa opción pega el SQL sin espacio en los saltos de línea (`")VALUES`, `@p6WHERE`): es el efecto del registro, no el SQL que se mandó (`SALIDA.md`, «Lo que se lee en la salida»). `isolation level 'ReadCommitted'` es el nivel de aislamiento con que EF abrió la transacción: cuánto ve de lo que otras transacciones cambian al mismo tiempo. «Read Committed is the default isolation level in PostgreSQL» ([PostgreSQL 18, *Transaction Isolation*](https://www.postgresql.org/docs/18/transaction-iso.html), §13.2.1). Este capítulo no lo cambia; los niveles los enseña [T-N2.9.4](#t-n2-9-4).

Resultado con el código repetido `RN99990020`, para C y para C-1:

```text
--- C, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] SaveChangesAsync, una vez
    [EF Core]  Began transaction with isolation level 'ReadCommitted'.
    [EF Core]  Failed executing DbCommand (1ms) […]INSERT INTO "Bacheos" (…)VALUES (…);UPDATE "Tramos" SET "Codigo" = @p5, "RutaCodigo" = @p6WHERE "Id" = @p7;
    Resultado: DbUpdateException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

--- C-1, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] SaveChangesAsync 1, el bacheo
    [EF Core]  Executed DbCommand (0ms) […]INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);
    [servicio] SaveChangesAsync 2, el tramo
    [EF Core]  Failed executing DbCommand (0ms) […]UPDATE "Tramos" SET "Codigo" = @p0, "RutaCodigo" = @p1WHERE "Id" = @p2;
    Resultado: DbUpdateException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)
```

Los `[…]` y `(…)` acortan los parámetros y las columnas, que son los mismos que en la corrida con el código libre; como arriba, también se omite la consulta inicial del tramo en C y en C-1. La salida entera está en `SALIDA.md`. En C no quedó nada. El registro no muestra un evento de reversión: lo que se ve es la captura de la base vacía. En C-1, el primer `SaveChangesAsync` escribió el bacheo sin abrir una transacción explícita y quedó confirmado; el segundo falló solo. La documentación lo explica para el comportamiento por defecto, *WhenNeeded*: «most single SQL statements execute in a transaction implicitly, so EF doesn't create an explicit transaction» ([Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions), «Controlling automatic transactions»); una sola orden ya es su transacción ([T-N2.9.1](#t-n2-9-1)). El resultado es el de la variante A.

**La variante D, el acto en la base (forma propia del ejemplo).** El procedimiento valida, bloquea la fila del tramo hasta el final (`FOR UPDATE`), escribe las dos tablas y termina; la base confirma la orden `CALL` entera. Desde .NET es una sola orden, sin ninguna transacción abierta por el programa:

```sql
-- src/EJ-N2.17.Contraste/Base/esquema.sql (el procedimiento de la variante D)
CREATE OR REPLACE PROCEDURE registrar_bacheo_y_completar_tramo(
    p_bacheo uuid, p_tramo uuid, p_progresiva numeric, p_area numeric, p_codigo varchar)
LANGUAGE plpgsql AS $$
DECLARE
    t "Tramos"%ROWTYPE;
BEGIN
    SELECT * INTO t FROM "Tramos" WHERE "Id" = p_tramo FOR UPDATE;   -- bloquea la fila hasta el final
    IF NOT FOUND THEN
        RAISE EXCEPTION 'El tramo % no existe', p_tramo;
    END IF;
    IF t."Codigo" IS NOT NULL THEN
        RAISE EXCEPTION 'El tramo ya tiene código';
    END IF;
    IF p_progresiva < t."ProgresivaOrigenKm" OR p_progresiva > t."ProgresivaDestinoKm" THEN
        RAISE EXCEPTION 'El bacheo tiene que estar dentro del tramo';
    END IF;
    INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado")
    VALUES (p_bacheo, p_tramo, p_progresiva, p_area, 1);
    UPDATE "Tramos" SET "Codigo" = p_codigo, "RutaCodigo" = left(p_codigo, 6) WHERE "Id" = p_tramo;
END
$$;
```

Cómo se lee, si nunca viste PL/pgSQL, el lenguaje de procedimientos de PostgreSQL («a loadable procedural language for the PostgreSQL database system», [PostgreSQL 18, *Overview*](https://www.postgresql.org/docs/18/plpgsql-overview.html)):
- `LANGUAGE plpgsql AS $$ … $$`: el cuerpo va entre `$$`, que lo encierran como texto sin tener que duplicar las comillas simples de adentro ([*Structure of PL/pgSQL*](https://www.postgresql.org/docs/18/plpgsql-structure.html), §41.2).
- `DECLARE … BEGIN … END`: primero las variables, después las órdenes; «PL/pgSQL is a block-structured language» (misma página).
- `t "Tramos"%ROWTYPE`: una variable con la forma de una fila de `Tramos`: «A row variable can be declared to have the same type as the rows of an existing table or view» ([*Declarations*](https://www.postgresql.org/docs/18/plpgsql-declarations.html), §41.3.4).
- `SELECT … INTO t` e `IF NOT FOUND`: la fila leída va a `t`: «A `SELECT INTO` statement sets `FOUND` true if a row is assigned, false if no row is returned» ([*Basic Statements*](https://www.postgresql.org/docs/18/plpgsql-statements.html), §41.5.5).
- `RAISE EXCEPTION`: corta con un error, y «`EXCEPTION` raises an error (which normally aborts the current transaction)» ([*Errors and Messages*](https://www.postgresql.org/docs/18/plpgsql-errors-and-messages.html), §41.9.1).

Las cinco páginas son de PostgreSQL 18. El procedimiento es código que se lee para entender la variante D; escribirlo desde cero no es parte de lo que deja el capítulo.

```csharp
// src/EJ-N2.17.Contraste/Application/AltasConDao.cs (fragmento: variante D)
public async Task EnLaBaseAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
{
    await using var conexion = await fuente.OpenConnectionAsync();
    await using var orden = new NpgsqlCommand(
        "CALL registrar_bacheo_y_completar_tramo($1, $2, $3, $4, $5)", conexion);
    orden.Parameters.AddWithValue(Guid.NewGuid());
    orden.Parameters.AddWithValue(tramoId);
    orden.Parameters.AddWithValue(progresivaKm);
    orden.Parameters.AddWithValue(areaM2);
    orden.Parameters.AddWithValue(codigo);
    Bitacora.Dao("CALL registrar_bacheo_y_completar_tramo(…)   (conexión propia, sin transacción del programa)");
    await orden.ExecuteNonQueryAsync();
}
```

Resultado de D con el código repetido:

```text
--- D, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [DAO]      CALL registrar_bacheo_y_completar_tramo(…)   (conexión propia, sin transacción del programa)
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)
```

El `CALL` es una sola orden y el procedimiento no confirma por dentro, así que la base la deshizo entera. El procedimiento repite en SQL reglas que el dominio ya tiene (la progresiva dentro del tramo, el tramo sin código): ese es su costo, dos lugares para una regla. La forma vino de un acceso a datos sobre SQL Server; esta, en PostgreSQL, es propia del ejemplo, y que sea la mejor forma en PostgreSQL queda SIN VERIFICAR. La misma llamada hecha desde EF Core, con el `CALL` dentro de la transacción del contexto, es la variante D-EF de [T-N2.7.6](#t-n2-7-6).

**Las siete variantes, con el código repetido** (`SALIDA.md`, «Resultado»; con el código libre, las siete escriben las dos tablas):

| Variante | Dónde vive la garantía | Qué quedó en la base |
| --- | --- | --- |
| A · DAO sin transacción | En ningún lado | **a medias:** el bacheo quedó; el tramo sigue incompleto |
| B · DAO con la transacción propagada | El servicio | nada: el servicio hizo `ROLLBACK` |
| B-1 · el servicio no pasa la transacción | El servicio, por la conexión (Npgsql) | nada |
| B-2 · un DAO abre su conexión | Partida en dos conexiones | **a medias** |
| C · EF Core, un `SaveChangesAsync` | El contexto | nada: EF abrió la transacción y no la confirmó |
| C-1 · EF Core, dos `SaveChangesAsync` | En ningún lado: dos confirmaciones | **a medias**, como A |
| D · el procedimiento en la base | La base | nada: la base deshizo el `CALL` entero |

Dónde: EJ-N2.17, `Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/`, `SALIDA.md`, variantes C, C-1 y D y tabla «Resultado»; SDK 10.0.403, EF Core 10.0.12, Npgsql 10.0.3, PostgreSQL 18.7, 2026-12-09; revisión `c8a6e00`.

#### 5. Preguntas guía

- Para el alta del bacheo del caso de estudio, ¿en qué fila de la tabla vive la garantía, y qué línea del caso de uso la pone?
  *Pista:* los «Puntos clave» de la [parte 6](#t-n2-9-3); la línea del caso de uso, en [T-N2.1.3](#t-n2-1-3).
- ¿Qué tienen en común A, B-2 y C-1, las tres que quedan a medias?
  *Pista:* la tabla de las siete variantes, al final de la [parte 4](#t-n2-9-3), columna «Dónde vive la garantía».
- Si QGIS también completara tramos, ¿lo protegería alguna de las tres filas? ¿Qué lo alcanza, y qué costaría llevar ahí más reglas?
  *Pista:* la fila E3 de la [parte 3](#t-n2-9-3) y el «Qué no es» de la parte 2; el costo, en el párrafo que sigue al resultado de D, en la parte 4.
- ¿Qué regla queda escrita dos veces en la variante D, y qué pasa si cambia una sola?
  *Pista:* el párrafo que sigue al resultado de D, en la [parte 4](#t-n2-9-3), y `Bacheo.Crear` y `Tramo.Completar`, en [T-N2.9.1, parte 4](#t-n2-9-1).
- Mirando sólo el registro de C con el código repetido, ¿podés saber qué quedó en la base? ¿Qué te falta?
  *Pista:* el párrafo que sigue al resultado de C y C-1 con el código repetido, en la [parte 4](#t-n2-9-3), y la última fila de la tabla de la parte 6.
- ¿Cuándo no aplica? Cuando el alta escribe una sola vez: cualquier lugar da lo mismo. Y cuando ya elegiste EF Core, como el caso de estudio: la tabla sirve para leer código ajeno, no para cambiar de forma.
  *Pista:* la fila E1 de la [parte 3](#t-n2-9-3) y el «Qué no es» de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Uso EF Core, así que el alta es atómica» | «Confirmo una vez, al final, con `IUnidadDeTrabajo`» |
| `SaveChangesAsync` después de cada `Add` en un alta de dos escrituras (C-1) | Un solo `SaveChangesAsync` cuando pasaron todas las reglas |
| «El procedimiento es mejor porque es más rápido» | La fila de la base cubre sólo a quien escribe por el `CALL`; se elige si todos lo hacen, y con su costo: la regla en dos lugares |
| Juzgar el resultado por el registro | Juzgarlo por la captura de la base después del fallo |

**Antipatrones.** Mezclar lugares en un mismo alta (parte en un procedimiento, parte con EF, sin una transacción común: cómo se comparte la transacción está en la variante D-EF de [T-N2.7.6](#t-n2-7-6)); confirmar en cada repositorio; elegir el procedimiento sin anotar qué reglas quedan repetidas.

**Puntos clave.**
- La garantía vive en el contexto, en el servicio o en la base.
- En el caso de estudio vive en el contexto: un `SaveChangesAsync`, por `IUnidadDeTrabajo`.
- Usar EF no alcanza: confirmar dos veces queda a medias.
- Lo que se mira es la base, no el registro.

#### 7. Anexo

Plantilla comentada de la tabla de tres lugares, para un alta de varias escrituras:

| Campo | Pregunta que lo completa |
| --- | --- |
| Alta | ¿Qué caso de uso es, y qué escrituras hace, en qué tablas? |
| Contexto (EF) | ¿Todas las escrituras pasan por el mismo contexto y se confirman con un solo `SaveChangesAsync`? |
| Servicio (transacción propagada) | ¿Quién abre la transacción, quién la pasa y quién la confirma? ¿Alguna escritura usa otra conexión? |
| Base (procedimiento) | ¿Quién más escribe en esas tablas, y lo hace por el `CALL` o directo? ¿Qué reglas quedarían escritas dos veces? |
| Lugar elegido | ¿Cuál, con qué motivo, y con qué captura de la base después del fallo se comprueba? |

**Lista de verificación.**
- [ ] La tabla nombra un solo lugar para la garantía del alta.
- [ ] Hay una captura de la base después de un fallo provocado en la última escritura.
- [ ] Si el lugar es el contexto, hay un solo `SaveChangesAsync` en el alta.
- [ ] Si el lugar es la base, están anotadas las reglas repetidas en el dominio.

**Fuentes.** [PostgreSQL 18, *Transactions*](https://www.postgresql.org/docs/18/tutorial-transactions.html); [PostgreSQL 18, *Transaction Isolation*](https://www.postgresql.org/docs/18/transaction-iso.html), §13.2.1; PostgreSQL 18, PL/pgSQL: [*Overview*](https://www.postgresql.org/docs/18/plpgsql-overview.html), [*Structure*](https://www.postgresql.org/docs/18/plpgsql-structure.html), [*Declarations*](https://www.postgresql.org/docs/18/plpgsql-declarations.html), [*Basic Statements*](https://www.postgresql.org/docs/18/plpgsql-statements.html), [*Errors and Messages*](https://www.postgresql.org/docs/18/plpgsql-errors-and-messages.html) y [*Transaction Management*](https://www.postgresql.org/docs/18/plpgsql-transactions.html); [Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions); todas consultadas el 2026-12-09; EJ-N2.17, `SALIDA.md` y `src/EJ-N2.17.Contraste/Base/esquema.sql`; `Caso-De-Estudio.md` §8.

<a id="t-n2-9-4"></a>
### T-N2.9.4 Niveles de aislamiento

Marca PPS: opcional · Escenarios: E2 · Ejemplos: EJ-N2.18 (AC, con salida capturada)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué ve una transacción de lo que otra escribe y confirma mientras ella sigue abierta, a pedir con EF Core el nivel que hace falta y a reconocer, en una corrida con dos sesiones, la lectura no repetible y el fallo de serialización.

**Qué se necesita.** [T-N2.9.3](#t-n2-9-3), donde el registro de EF ya mostró `isolation level 'ReadCommitted'`, y la transacción explícita de [T-N2.1.3](#t-n2-1-3). Para correr el ejemplo, una base PostgreSQL vacía.

Las tres secciones anteriores miraron una sola alta: si queda entera o no queda. Esta mira dos al mismo tiempo. Mientras tu transacción está abierta, otra puede confirmar cambios en las mismas tablas, y la pregunta es cuánto de eso ves. La base lo decide según el nivel que pidió tu transacción. El ejemplo lo muestra con dos sesiones que alternan sus pasos en un orden fijo: con el nivel por defecto, una segunda lectura ve lo que la otra confirmó; con uno más estricto, no; y sólo el más estricto impide que dos altas, correctas cada una por su lado, juntas rompan una regla.

#### 2. Definición

**Mientras mi transacción está abierta, otra confirma un cambio en una fila que ya leí. Si la vuelvo a leer, ¿veo el cambio?**

**Respuesta: depende del nivel de aislamiento que pidió mi transacción: con READ COMMITTED, sí; con REPEATABLE READ, no.**

Un **nivel de aislamiento** es la regla con que la base decide qué ve una transacción de lo que escriben las demás al mismo tiempo. El estándar SQL define cuatro, y PostgreSQL implementa tres distintos: «In PostgreSQL, you can request any of the four standard transaction isolation levels, but internally only three distinct isolation levels are implemented» ([PostgreSQL 18, *Transaction Isolation*](https://www.postgresql.org/docs/18/transaction-iso.html), §13.2). Los dos de esta pregunta:
- **READ COMMITTED**, el nivel por defecto («Read Committed is the default isolation level in PostgreSQL», §13.2.1): cada consulta «sees only data committed before the query began». Dos consultas de la misma transacción pueden ver cosas distintas, y eso es una **lectura no repetible**: «A transaction re-reads data it has previously read and finds that data has been modified by another transaction (that committed since the initial read)» (§13.2).
- **REPEATABLE READ**: la transacción entera «only sees data committed before the transaction began» (§13.2.2). Todas sus consultas leen la misma foto de la base, y la foto se toma con la primera orden que no abre ni cierra la transacción: «sees a snapshot as of the start of the first non-transaction-control statement in the transaction» (§13.2.2). En el ejemplo esa orden es la consulta a `current_setting('transaction_isolation')`, que A corre antes de que B cambie nada.

Resuelve una pregunta que la atomicidad no responde: con qué datos se tomó una decisión. Si un caso de uso lee el estado del tramo, decide con él y lo vuelve a leer, con READ COMMITTED puede encontrar otro valor en el medio. **Qué no es:** la atomicidad de [T-N2.9.3](#t-n2-9-3). La atomicidad dice que lo que escribe mi transacción queda entero o no queda; el aislamiento dice qué veo de lo que escriben las otras. Tampoco es la espera de [T-N2.9.2](#t-n2-9-2) (fila E3), cuando dos transacciones quieren cambiar la misma fila y la segunda espera a la primera. Leer no hizo esperar a nadie en el ejemplo: en `lectura-rr`, B cambió la fila que A había leído, con la transacción de A abierta, y siguió; el programa corre las dos sesiones en un solo hilo, y si B hubiera esperado a A no habría terminado.

**Dos altas leen lo mismo, cada una decide con eso que lo suyo cumple una regla, y cada una escribe una fila distinta. ¿Quién evita que, juntas, rompan la regla?**

**Respuesta: sólo el nivel SERIALIZABLE: la base deja confirmar a una y a la otra le rechaza la confirmación con un fallo de serialización, SQLSTATE 40001, y hay que volver a correrla entera.**

Lo que se rompe así se llama **anomalía de serialización**: «The result of successfully committing a group of transactions is inconsistent with all possible orderings of running those transactions one at a time» (§13.2). Con SERIALIZABLE, la base sigue qué leyó cada transacción y qué escribieron las otras, y si el resultado no coincide con ningún orden de una después de la otra, cancela una. El código que recibe el programa es siempre el mismo: «serialization failures (which always return with an SQLSTATE value of '40001')» (§13.2.3). El SQLSTATE es el código de cinco caracteres con que PostgreSQL informa un error, el `SqlState` de [T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3); el 23505 de la clave repetida de [T-N2.9.1](#t-n2-9-1) es otro. La salida es reintentar: «However, like the Repeatable Read level, applications using this level must be prepared to retry transactions due to serialization failures» (§13.2.3). Para REPEATABLE READ, la misma página pide abortar y correr «the whole transaction from the beginning» (§13.2.2); el ejemplo reintenta así también con SERIALIZABLE. **Qué no es:** REPEATABLE READ. En PostgreSQL ese nivel ya evita la lectura no repetible y la fantasma, pero no esta anomalía: «prevents all of the phenomena described in Table 13.1 except for serialization anomalies» (§13.2.2), y la misma sección advierte: «Attempts to enforce business rules by transactions running at this isolation level are not likely to work correctly without careful use of explicit locks to block conflicting transactions». Tampoco es un 23505: una restricción de la tabla rechaza un valor en cualquier orden; aquí cada fila es válida sola, y lo que se rompe es la suma.

La tabla 13.1 de la página, traducida:

| Nivel | Lectura sucia | Lectura no repetible | Lectura fantasma | Anomalía de serialización |
| --- | --- | --- | --- | --- |
| Read uncommitted | permitida, pero no en PostgreSQL | posible | posible | posible |
| Read committed | no | posible | posible | posible |
| Repeatable read | no | no | permitida, pero no en PostgreSQL | posible |
| Serializable | no | no | no | no |

Una **lectura sucia** es ver lo que otra transacción escribió y todavía no confirmó; una **lectura fantasma**, que una consulta con condición devuelva otro conjunto de filas porque otra transacción confirmó filas que la cumplen (§13.2). El ejemplo corre la columna de la lectura no repetible y la de la anomalía; las otras dos no se corrieron.

**Cómo lo pide EF Core.** Con la sobrecarga de `BeginTransactionAsync` que recibe un `System.Data.IsolationLevel`: «Asynchronously starts a new transaction with a given IsolationLevel» ([Microsoft Learn, `BeginTransactionAsync`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationaldatabasefacadeextensions.begintransactionasync?view=efcore-10.0)), del paquete `Microsoft.EntityFrameworkCore.Relational`. La página de transacciones de EF Core ([Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions), «Controlling transactions») muestra la llamada sin argumentos, la de [T-N2.1.3](#t-n2-1-3); el único nivel que aparece en esa página es `IsolationLevel.ReadCommitted` dentro de `TransactionOptions`, en «Using System.Transactions», la transacción de ambiente, que este ejemplo no usa. En la base, el nivel también se fija con una orden: «To set the transaction isolation level of a transaction, use the command SET TRANSACTION» (§13.2); el ejemplo no la usa.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta de un tramo no lee nada para decidir lo que escribe, y el código repetido lo rechaza el índice único en cualquier orden: el nivel por defecto alcanza (criterio de esta guía; no se corrió) | — |
| E2 | Un alta de bacheo que lee antes de decidir (un cupo, el estado del tramo) mientras otra alta escribe en el mismo tramo: es el caso del ejemplo. El cupo de 10 m² es una regla ILUSTRATIVA, propia del ejemplo; el caso de estudio no la tiene | C1: ver el párrafo de abajo |
| E3 | QGIS escribe con su propia conexión: para la aplicación es otra transacción, y lo que la aplicación ve de esas escrituras lo decide el nivel de su propia transacción. El ejemplo no lo corre con QGIS: las dos sesiones son del mismo programa | C5: el tramo incompleto es el dato que llega por QGIS |
| E4 | El nivel por defecto es de la base, no del programa: la corrida lo leyó con `SHOW default_transaction_isolation` y dio `read committed` en `postgis/postgis:18-3.7`. Es el valor por defecto del parámetro `default_transaction_isolation`: «The default is "read committed"» ([PostgreSQL 18, *Client Connection Defaults*](https://www.postgresql.org/docs/18/runtime-config-client.html)). Vale salvo que la configuración de la base lo cambie, y por eso el programa lo lee | C3 |
| E5 a E7 · No aplica | E5 tiene su propia base local en el teléfono; E6 es de la extensión `X`; E7 decide qué construir antes del código | — |

En C1: con el método tradicional (B), el practicante corre los cinco casos y anota, para cada uno, qué leyó cada sesión y qué quedó en la base; con SDD (C), la especificación de un alta que lee antes de decidir nombra el nivel que pide, y la tarea pide la corrida con dos sesiones como evidencia (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N2.18 (AC, con salida capturada).**
- **Qué demuestra:** dos sesiones, A y B, contra el mismo PostgreSQL, en cinco casos: la lectura repetida con READ COMMITTED y con REPEATABLE READ (`lectura-rc`, `lectura-rr`), y un cupo de bacheo con los tres niveles (`cupo-rc`, `cupo-rr`, `cupo-ser`). Cada sesión es un `DbContext` con su propia conexión; cada transacción se abre con `BeginTransactionAsync(IsolationLevel)`, y dentro de ella el programa le pregunta a la base con qué nivel quedó (`current_setting('transaction_isolation')`): lo que se muestra es lo que dice la base, no sólo lo que pidió el programa.
- **Precondiciones:** las versiones de EJ-N2.17 ([apertura](#u-n2-9)): el SDK 10.0.403, EF Core 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3, con `Npgsql` 10.0.3; sin paquetes nuevos. Una base PostgreSQL vacía: la corrida usó `postgis/postgis:18-3.7`, PostgreSQL 18.7, sin usar PostGIS. El programa crea sus dos tablas si no existen y en cada caso las vacía y las vuelve a sembrar: no se corre contra una base con datos.
- **Resultado esperado** (medido en su `SALIDA.md`): la tabla de los cinco casos, al final de esta parte.
- **Dónde:** `Ejemplos/01-Clean/EJ-N2.18-Niveles-De-Aislamiento/` del repo de guías, con su `README.md` y su `SALIDA.md`, capturada el 2026-12-10 con el SDK 10.0.403 y PostgreSQL 18.7.

No es una porción de la cadena: es una consola con un tramo (código y estado) y un bacheo (tramo y área), y sus datos son ILUSTRATIVOS. Los pasos de A y B se alternan en un orden fijo, escrito en el código, sin hilos ni esperas, así que la corrida se repite igual. Los tres archivos de `src/EJ-N2.18.Aislamiento/` se escriben a mano; el `.csproj` sólo referencia `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Relational` y `Npgsql.EntityFrameworkCore.PostgreSQL`, con las versiones de la raíz del repo.

El modelo y el contexto. Cada instancia del contexto abre su propia conexión, así que dos instancias son dos sesiones de la base. `LogTo` filtra el registro de EF a los eventos de transacción y a las órdenes que fallan, con el nombre de la sesión adelante:

```csharp
// src/EJ-N2.18.Aislamiento/Modelo.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Aislamiento;

/// <summary>
/// El tramo, reducido a lo que el ejemplo necesita: su código y el estado del último relevamiento.
/// </summary>
public class Tramo
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Estado { get; set; } = "";
}

/// <summary>
/// Un bacheo de la jornada en un tramo, reducido a su área.
/// </summary>
public class Bacheo
{
    public Guid Id { get; set; }
    public Guid TramoId { get; set; }
    public decimal AreaM2 { get; set; }
}

/// <summary>
/// El contexto de una sesión. Cada instancia abre su propia conexión: dos instancias son dos sesiones de la base.
/// Registra en la consola, con el nombre de la sesión, sólo los eventos de transacción de EF y las órdenes que fallan.
/// </summary>
public class AislamientoDbContext(string cadena, string sesion) : DbContext
{
    public DbSet<Tramo> Tramos => Set<Tramo>();
    public DbSet<Bacheo> Bacheos => Set<Bacheo>();

    protected override void OnConfiguring(DbContextOptionsBuilder opciones) => opciones
        .UseNpgsql(cadena)
        .LogTo(mensaje => Console.WriteLine($"    [{sesion} · EF] {mensaje.Trim()}"),
            (evento, _) => evento.Id == RelationalEventId.TransactionStarted.Id
                        || evento.Id == RelationalEventId.TransactionCommitted.Id
                        || evento.Id == RelationalEventId.TransactionRolledBack.Id
                        || evento.Id == RelationalEventId.CommandError.Id,
            DbContextLoggerOptions.SingleLine);

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Tramo>(e =>
        {
            e.ToTable("Tramos");
            e.Property(t => t.Codigo).HasMaxLength(10);
            e.Property(t => t.Estado).HasMaxLength(10);
            e.HasIndex(t => t.Codigo).IsUnique();
        });
        modelo.Entity<Bacheo>(e =>
        {
            e.ToTable("Bacheos");
            e.Property(b => b.AreaM2).HasPrecision(7, 2);
            e.HasOne<Tramo>().WithMany().HasForeignKey(b => b.TramoId);
        });
    }
}
```

Los casos. `LecturaAsync` hace la lectura repetida; `CupoAsync` corre el cupo y, si B recibe un 40001, lo vuelve a correr entero; `IntentoAsync` fija el orden de los pasos: A lee, B lee, A escribe, B escribe, A confirma, B confirma.

```csharp
// src/EJ-N2.18.Aislamiento/Casos.cs
using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Aislamiento;

/// <summary>
/// Los casos del ejemplo. Cada uno siembra los mismos datos, abre dos sesiones (A y B) y alterna sus pasos en un
/// orden fijo, escrito en el código: no hay hilos ni esperas, así que la corrida se repite igual cada vez.
/// </summary>
public class Casos(string cadena)
{
    const string Codigo = "RN99990020";
    const decimal CupoM2 = 10m;      // el cupo de bacheo del tramo en la jornada (regla ILUSTRATIVA del ejemplo)
    const decimal PedidoM2 = 4m;     // lo que pide registrar cada sesión

    AislamientoDbContext Sesion(string nombre) => new(cadena, nombre);

    /// <summary>
    /// Crea las tablas si la base está vacía (EnsureCreated: el ejemplo no usa migraciones). Si ya existen, no hace
    /// nada: cada caso vacía las tablas y siembra de nuevo.
    /// </summary>
    public async Task CrearEsquemaAsync()
    {
        await using var ctx = Sesion("esquema");
        await ctx.Database.EnsureCreatedAsync();
    }

    /// <summary>Vacía las tablas y siembra un tramo «Regular» con un bacheo de 4 m² ya registrado.</summary>
    async Task<Guid> SembrarAsync()
    {
        await using var ctx = Sesion("siembra");
        await ctx.Bacheos.ExecuteDeleteAsync();
        await ctx.Tramos.ExecuteDeleteAsync();
        var tramo = new Tramo { Id = Guid.NewGuid(), Codigo = Codigo, Estado = "Regular" };
        ctx.Tramos.Add(tramo);
        ctx.Bacheos.Add(new Bacheo { Id = Guid.NewGuid(), TramoId = tramo.Id, AreaM2 = 4m });
        await ctx.SaveChangesAsync();
        Console.WriteLine($"  Datos: el tramo {Codigo} en estado «Regular», con 4 m² de bacheo ya registrados; cupo {CupoM2} m².");
        return tramo.Id;
    }

    /// <summary>El nivel que la base dice tener dentro de la transacción abierta (no el que pidió EF).</summary>
    static async Task<string> NivelEnLaBaseAsync(AislamientoDbContext ctx) =>
        (await ctx.Database
            .SqlQueryRaw<string>("SELECT current_setting('transaction_isolation') AS \"Value\"")
            .ToListAsync())[0];

    // ------------------------------------------------------------------------------------------------------------
    // Lectura: A lee el estado del tramo dos veces; entre las dos lecturas, B lo cambia y confirma.
    // ------------------------------------------------------------------------------------------------------------
    public async Task LecturaAsync(IsolationLevel nivel)
    {
        await SembrarAsync();
        await using var a = Sesion("A");
        await using var b = Sesion("B");

        await using var tx = await a.Database.BeginTransactionAsync(nivel);
        Console.WriteLine($"  A abre su transacción; la base dice: transaction_isolation = {await NivelEnLaBaseAsync(a)}");

        // AsNoTracking: con esta proyección a string no cambia nada, porque una proyección sin entidades no se sigue.
        // Leer el Tramo entero con seguimiento sí devolvería el objeto que el contexto ya sigue, con los valores
        // de la primera lectura, y escondería lo que hace la base.
        var primera = await a.Tramos.AsNoTracking().Where(t => t.Codigo == Codigo).Select(t => t.Estado).SingleAsync();
        Console.WriteLine($"  A lee el estado: {primera}");

        var tramo = await b.Tramos.SingleAsync(t => t.Codigo == Codigo);
        tramo.Estado = "Malo";
        await b.SaveChangesAsync();
        Console.WriteLine("  B cambia el estado a «Malo» con un SaveChangesAsync, sin transacción propia: la base lo confirma al terminar la orden");

        var segunda = await a.Tramos.AsNoTracking().Where(t => t.Codigo == Codigo).Select(t => t.Estado).SingleAsync();
        Console.WriteLine($"  A vuelve a leer, en la misma transacción: {segunda}");
        Console.WriteLine(primera == segunda
            ? "  => A leyó lo mismo las dos veces: no ve lo que B confirmó después de que A empezó"
            : "  => lectura no repetible: la misma consulta, en la misma transacción, dio otro resultado");

        await tx.CommitAsync();
        var despues = await a.Tramos.AsNoTracking().Where(t => t.Codigo == Codigo).Select(t => t.Estado).SingleAsync();
        Console.WriteLine($"  A confirma; una lectura nueva, fuera de la transacción, ve: {despues}");
    }

    // ------------------------------------------------------------------------------------------------------------
    // Cupo: A y B leen cuánto bacheo tiene el tramo, ven que entran 4 m² más, y cada una registra los suyos.
    // Ninguna escribe la fila que lee la otra: no hay bloqueo de filas que las separe.
    // ------------------------------------------------------------------------------------------------------------
    public async Task CupoAsync(IsolationLevel nivel)
    {
        var tramoId = await SembrarAsync();
        var fallo = await IntentoAsync(tramoId, nivel, "B");
        if (fallo is not null)
        {
            Console.WriteLine($"  B atrapa el {fallo} y vuelve a empezar: contexto nuevo, transacción nueva, lectura nueva");
            await using var b2 = Sesion("B, 2.º intento");
            await using var tx = await b2.Database.BeginTransactionAsync(nivel);
            var suma = await b2.Bacheos.Where(x => x.TramoId == tramoId).SumAsync(x => x.AreaM2);
            Console.WriteLine($"  B (2.º intento) lee: {suma} m² registrados; {suma} + {PedidoM2} = {suma + PedidoM2}");
            if (suma + PedidoM2 > CupoM2)
            {
                Console.WriteLine($"  B (2.º intento) no registra: se pasaría del cupo de {CupoM2} m²");
                await tx.RollbackAsync();
            }
            else
            {
                b2.Bacheos.Add(new Bacheo { Id = Guid.NewGuid(), TramoId = tramoId, AreaM2 = PedidoM2 });
                await b2.SaveChangesAsync();
                await tx.CommitAsync();
            }
        }

        await using var control = Sesion("control");
        var total = await control.Bacheos.Where(x => x.TramoId == tramoId).SumAsync(x => x.AreaM2);
        var filas = await control.Bacheos.CountAsync(x => x.TramoId == tramoId);
        Console.WriteLine($"  Quedó en la base: {filas} bacheos, {total} m² (cupo {CupoM2} m²)"
                          + (total > CupoM2 ? " => SE PASÓ DEL CUPO" : " => dentro del cupo"));
    }

    /// <summary>
    /// Los pasos de A y B, en este orden: A lee, B lee, A escribe, B escribe, A confirma, B confirma.
    /// Devuelve la descripción del fallo de serialización de B, o null si B confirmó.
    /// </summary>
    async Task<string?> IntentoAsync(Guid tramoId, IsolationLevel nivel, string nombreB)
    {
        await using var a = Sesion("A");
        await using var b = Sesion(nombreB);
        await using var txA = await a.Database.BeginTransactionAsync(nivel);
        await using var txB = await b.Database.BeginTransactionAsync(nivel);
        Console.WriteLine($"  A y B abren sus transacciones; la base dice: A = {await NivelEnLaBaseAsync(a)}, B = {await NivelEnLaBaseAsync(b)}");

        var sumaA = await a.Bacheos.Where(x => x.TramoId == tramoId).SumAsync(x => x.AreaM2);
        Console.WriteLine($"  A lee: {sumaA} m² registrados; {sumaA} + {PedidoM2} = {sumaA + PedidoM2}: {Entra(sumaA)}");
        var sumaB = await b.Bacheos.Where(x => x.TramoId == tramoId).SumAsync(x => x.AreaM2);
        Console.WriteLine($"  B lee: {sumaB} m² registrados; {sumaB} + {PedidoM2} = {sumaB + PedidoM2}: {Entra(sumaB)}");

        a.Bacheos.Add(new Bacheo { Id = Guid.NewGuid(), TramoId = tramoId, AreaM2 = PedidoM2 });
        await a.SaveChangesAsync();
        Console.WriteLine($"  A registra {PedidoM2} m² (SaveChangesAsync)");

        string? fallo = await PasoAsync("B registra 4 m² (SaveChangesAsync)", async () =>
        {
            b.Bacheos.Add(new Bacheo { Id = Guid.NewGuid(), TramoId = tramoId, AreaM2 = PedidoM2 });
            await b.SaveChangesAsync();
        });

        await txA.CommitAsync();
        Console.WriteLine("  A confirma");

        fallo ??= await PasoAsync("B confirma", () => txB.CommitAsync());
        return fallo;
    }

    static string Entra(decimal suma) => suma + PedidoM2 <= CupoM2 ? $"entra en el cupo de {CupoM2} m²" : "no entra";

    /// <summary>Corre un paso de B; si la base lo rechaza con 40001, lo muestra y devuelve el fallo.</summary>
    static async Task<string?> PasoAsync(string descripcion, Func<Task> paso)
    {
        try
        {
            await paso();
            Console.WriteLine($"  {descripcion}");
            return null;
        }
        catch (Exception ex) when (FalloDeSerializacion(ex) is { } pg)
        {
            Console.WriteLine($"  {descripcion}: FALLA ({ex.GetType().Name})");
            Console.WriteLine($"    SQLSTATE {pg.SqlState}: {pg.MessageText}");
            if (pg.Detail is not null) Console.WriteLine($"    Detalle: {pg.Detail}");
            if (pg.Hint is not null) Console.WriteLine($"    Sugerencia: {pg.Hint}");
            return $"SQLSTATE {pg.SqlState}";
        }
    }

    /// <summary>El PostgresException con SQLSTATE 40001 (serialization_failure), suelto o envuelto por EF.</summary>
    static PostgresException? FalloDeSerializacion(Exception? ex)
    {
        for (; ex is not null; ex = ex.InnerException)
            if (ex is PostgresException { SqlState: PostgresErrorCodes.SerializationFailure } pg)
                return pg;
        return null;
    }
}
```

El programa: lee la cadena de conexión, muestra las versiones y el nivel por defecto de la base, y corre los casos pedidos.

```csharp
// src/EJ-N2.18.Aislamiento/Program.cs
using System.Data;
using Aislamiento;
using Microsoft.EntityFrameworkCore;
using Npgsql;

// EJ-N2.18 · Niveles de aislamiento: qué ve una transacción de lo que escribe otra.
// Dos sesiones, A y B (dos DbContext, cada uno con su conexión), contra el mismo PostgreSQL. Cada transacción se abre
// con BeginTransactionAsync(IsolationLevel), y la base dice con qué nivel quedó.
//   - lectura-rc, lectura-rr: A lee el estado de un tramo, B lo cambia y confirma, A vuelve a leer.
//   - cupo-rc, cupo-rr, cupo-ser: A y B leen cuánto bacheo hay, ven que entra el suyo y cada una lo registra.
// Uso: dotnet run -- [casos]    (sin casos, corren todos, en este orden)

var cadena = Environment.GetEnvironmentVariable("ConnectionStrings__Aislamiento")
             ?? throw new InvalidOperationException("Falta la variable ConnectionStrings__Aislamiento.");
// El detalle de los errores de la base (el «Detail» de PostgreSQL): Npgsql lo oculta si no se lo pide.
cadena = new NpgsqlConnectionStringBuilder(cadena) { IncludeErrorDetail = true }.ConnectionString;

var casos = new Casos(cadena);
var lista = new (string Nombre, string Titulo, Func<Task> Correr)[]
{
    ("lectura-rc", "Lectura con READ COMMITTED",  () => casos.LecturaAsync(IsolationLevel.ReadCommitted)),
    ("lectura-rr", "Lectura con REPEATABLE READ", () => casos.LecturaAsync(IsolationLevel.RepeatableRead)),
    ("cupo-rc",    "Cupo con READ COMMITTED",     () => casos.CupoAsync(IsolationLevel.ReadCommitted)),
    ("cupo-rr",    "Cupo con REPEATABLE READ",    () => casos.CupoAsync(IsolationLevel.RepeatableRead)),
    ("cupo-ser",   "Cupo con SERIALIZABLE",       () => casos.CupoAsync(IsolationLevel.Serializable)),
};
var pedidos = args.Select(a => a.ToLowerInvariant()).ToHashSet();

Console.WriteLine($"Npgsql {typeof(NpgsqlConnection).Assembly.GetName().Version}, " +
                  $"EF Core {typeof(DbContext).Assembly.GetName().Version}");
await using (var fuente = NpgsqlDataSource.Create(cadena))
{
    await using var version = fuente.CreateCommand("SELECT version()");
    Console.WriteLine($"Base: {await version.ExecuteScalarAsync()}");
    await using var porDefecto = fuente.CreateCommand("SHOW default_transaction_isolation");
    Console.WriteLine($"Nivel por defecto de la base: {await porDefecto.ExecuteScalarAsync()}");
}
await casos.CrearEsquemaAsync();
Console.WriteLine("Esquema creado: Tramos y Bacheos.");

foreach (var (nombre, titulo, correr) in lista)
{
    if (pedidos.Count > 0 && !pedidos.Contains(nombre)) continue;
    Console.WriteLine();
    Console.WriteLine($"== {nombre} · {titulo} ==");
    await correr();
}
```

Las lecturas de A van con `AsNoTracking()`, la consulta sin seguimiento de [T-N2.1.5](#t-n2-1-5); el seguimiento es de [T-N2.7.2](#t-n2-7-2). En este código, según la documentación, no cambia nada: las dos lecturas son proyecciones a `string` (`.Select(t => t.Estado)`), y una proyección sin entidades no se sigue: «If the result set doesn't contain any entity types, then no tracking is done» ([Microsoft Learn, *Tracking vs. No-Tracking Queries*](https://learn.microsoft.com/en-us/ef/core/querying/tracking), «Tracking and custom projections»). El comentario de `LecturaAsync` vale para otra lectura: la del `Tramo` entero. Con seguimiento, la segunda consulta devolvería el objeto que el contexto ya sigue, y «EF Core doesn't overwrite current and original values of the entity's properties in the entry with the database values» (misma página): A vería «Regular» también con READ COMMITTED, y eso escondería lo que hace la base. El ejemplo no corrió ni la lectura sin `AsNoTracking()` ni la del `Tramo` entero: las dos quedan SIN VERIFICAR en esta guía.

Para correrlo (`SALIDA.md`, «Qué se corrió»), desde la raíz del repo de guías se abren dos contenedores, la base y el SDK, como en [T-N2.9.1](#t-n2-9-1); las órdenes que siguen al primer bloque se escriben adentro del segundo:

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-18-pg -e POSTGRES_PASSWORD=guias -e POSTGRES_DB=aislamiento \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7
docker exec ej-n2-18-pg pg_isready -h 127.0.0.1 -U postgres -d aislamiento   # hasta que diga «accepting connections»

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-18-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.18-Niveles-De-Aislamiento \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Aislamiento=Host=localhost;Port=5432;Database=aislamiento;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-18-pg
```

Adentro del SDK, desde la carpeta del ejemplo:

```bash
dotnet build EJ-N2.18-Niveles-De-Aislamiento.slnx
dotnet run --no-build --project src/EJ-N2.18.Aislamiento              # los cinco casos
dotnet run --no-build --project src/EJ-N2.18.Aislamiento -- cupo-ser  # sólo los casos que se nombran
```

El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS. Al arrancar, el programa muestra las versiones y `Nivel por defecto de la base: read committed` (`SALIDA.md`, «Salida completa»).

Las dos lecturas. Las líneas `[A · EF]` son el registro de EF; las demás, las escribe el programa:

```text
== lectura-rc · Lectura con READ COMMITTED ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'ReadCommitted'.
  A abre su transacción; la base dice: transaction_isolation = read committed
  A lee el estado: Regular
  B cambia el estado a «Malo» con un SaveChangesAsync, sin transacción propia: la base lo confirma al terminar la orden
  A vuelve a leer, en la misma transacción: Malo
  => lectura no repetible: la misma consulta, en la misma transacción, dio otro resultado
    [A · EF] Committed transaction.
  A confirma; una lectura nueva, fuera de la transacción, ve: Malo

== lectura-rr · Lectura con REPEATABLE READ ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'RepeatableRead'.
  A abre su transacción; la base dice: transaction_isolation = repeatable read
  A lee el estado: Regular
  B cambia el estado a «Malo» con un SaveChangesAsync, sin transacción propia: la base lo confirma al terminar la orden
  A vuelve a leer, en la misma transacción: Regular
  => A leyó lo mismo las dos veces: no ve lo que B confirmó después de que A empezó
    [A · EF] Committed transaction.
  A confirma; una lectura nueva, fuera de la transacción, ve: Malo
```

Con READ COMMITTED, la segunda consulta de A vio lo que B confirmó entre las dos. Con REPEATABLE READ, A siguió viendo la foto del comienzo de su transacción, y sólo una lectura nueva, después de confirmar, vio «Malo». El `SaveChangesAsync` de B es una sola orden, y EF no abrió transacción para ella: no hay ningún «Began transaction» de B. Es el comportamiento por defecto que [T-N2.9.3](#t-n2-9-3) cita para la variante C-1.

El orden de los pasos de `cupo-ser`, el que fija `IntentoAsync`, con lo que respondió la base en la corrida:

```mermaid
sequenceDiagram
  participant A as Sesión A
  participant PG as PostgreSQL 18.7
  participant B as Sesión B
  A->>PG: BeginTransactionAsync(Serializable)
  B->>PG: BeginTransactionAsync(Serializable)
  A->>PG: SUM(AreaM2) del tramo
  PG-->>A: 4.00 m²
  B->>PG: SUM(AreaM2) del tramo
  PG-->>B: 4.00 m²
  A->>PG: INSERT de 4 m² (SaveChangesAsync)
  B->>PG: INSERT de 4 m² (SaveChangesAsync)
  A->>PG: COMMIT
  PG-->>A: confirmada
  B->>PG: COMMIT
  PG-->>B: SQLSTATE 40001
  Note over B: 2.º intento, con contexto, transacción y lectura nuevos
  B->>PG: SUM(AreaM2) del tramo
  PG-->>B: 8.00 m²
  B->>PG: ROLLBACK (8 + 4 no entra en el cupo)
```

El cupo con SERIALIZABLE. `cupo-rc` y `cupo-rr` siguen los mismos pasos hasta «B registra 4 m²», y ahí las dos sesiones confirman y la última línea dice «3 bacheos, 12.00 m² (cupo 10 m²) => SE PASÓ DEL CUPO»; están enteros en `SALIDA.md`:

```text
== cupo-ser · Cupo con SERIALIZABLE ==
    [siembra · EF] Began transaction with isolation level 'ReadCommitted'.
    [siembra · EF] Committed transaction.
  Datos: el tramo RN99990020 en estado «Regular», con 4 m² de bacheo ya registrados; cupo 10 m².
    [A · EF] Began transaction with isolation level 'Serializable'.
    [B · EF] Began transaction with isolation level 'Serializable'.
  A y B abren sus transacciones; la base dice: A = serializable, B = serializable
  A lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  B lee: 4.00 m² registrados; 4.00 + 4 = 8.00: entra en el cupo de 10 m²
  A registra 4 m² (SaveChangesAsync)
  B registra 4 m² (SaveChangesAsync)
    [A · EF] Committed transaction.
  A confirma
  B confirma: FALLA (PostgresException)
    SQLSTATE 40001: could not serialize access due to read/write dependencies among transactions
    Detalle: Reason code: Canceled on identification as a pivot, during commit attempt.
    Sugerencia: The transaction might succeed if retried.
  B atrapa el SQLSTATE 40001 y vuelve a empezar: contexto nuevo, transacción nueva, lectura nueva
    [B, 2.º intento · EF] Began transaction with isolation level 'Serializable'.
  B (2.º intento) lee: 8.00 m² registrados; 8.00 + 4 = 12.00
  B (2.º intento) no registra: se pasaría del cupo de 10 m²
    [B, 2.º intento · EF] Rolled back transaction.
  Quedó en la base: 2 bacheos, 8.00 m² (cupo 10 m²) => dentro del cupo
```

| Caso | Nivel que pidió EF y que dijo la base | Qué pasó |
| --- | --- | --- |
| `lectura-rc` | `ReadCommitted` / `read committed` | A leyó «Regular» y, en la misma transacción, «Malo»: **lectura no repetible** |
| `lectura-rr` | `RepeatableRead` / `repeatable read` | A leyó «Regular» las dos veces; después de confirmar, una lectura nueva vio «Malo» |
| `cupo-rc` | `ReadCommitted` / `read committed` | A y B confirmaron: 3 bacheos, 12 m², **más que el cupo de 10** |
| `cupo-rr` | `RepeatableRead` / `repeatable read` | lo mismo: 12 m² |
| `cupo-ser` | `Serializable` / `serializable` | A confirmó; **B falló al confirmar con SQLSTATE 40001**. En el reintento leyó 8 m² y no registró: 2 bacheos, 8 m² |

Lo que se lee en la salida (cada punto dice de dónde sale):
- **En `cupo-rr` cada sesión leyó una sola vez, con su foto,** y aun así se pasó del cupo. Ninguna escribe la fila que lee la otra: cada una agrega un bacheo y suma los que había, y decidió con una suma que la otra estaba por cambiar (`README.md`, «En los casos de cupo…», y la salida de `cupo-rr` en `SALIDA.md`, «Salida completa»).
- **Dónde falla B:** con SERIALIZABLE, el `INSERT` de B (su `SaveChangesAsync`) pasó, y la base lo rechazó en el `COMMIT`, con el detalle «Canceled on identification as a pivot, during commit attempt» y la sugerencia «The transaction might succeed if retried» (`SALIDA.md`, «Lo que se lee en la salida»).
- **El tipo de la excepción:** el 40001 llegó como `PostgresException`, la excepción de Npgsql, desde `CommitAsync`, sin envolver en `DbUpdateException` (`SALIDA.md`, «Lo que se lee en la salida»). Un `catch` que espere sólo `DbUpdateException`, como el 23505 de [T-N2.9.3](#t-n2-9-3), que salió de `SaveChangesAsync`, no lo atrapa. Por eso `FalloDeSerializacion`, en `Casos.cs`, recorre la excepción y sus internas: así sirve en los dos lugares. Que el 40001 aparezca alguna vez en `SaveChangesAsync`, envuelto, no se corrió: SIN VERIFICAR.
- **El reintento es del programa, no de EF:** B empieza de nuevo, con otro contexto, otra transacción y otra lectura (`SALIDA.md`, «Lo que se lee en la salida»). EF no lo hace solo con una transacción abierta a mano: «Manually controlling transactions in this way is incompatible with implicitly invoked retrying execution strategies» ([Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions), «Controlling transactions»). La otra vía es una estrategia de reintento que envuelve la transacción entera: con una transacción abierta a mano, la página de EF pide usar «the execution strategy returned by 'DbContext.Database.CreateExecutionStrategy()' to execute all the operations in the transaction as a retriable unit» ([Microsoft Learn, *Connection Resiliency*](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency), «Execution strategies and transactions»), y Npgsql 10.0.3 cuenta el 40001 entre los errores transitorios (`PostgresException.IsTransient`, caso `SerializationFailure`, [fuente v10.0.3](https://github.com/npgsql/npgsql/blob/v10.0.3/src/Npgsql/PostgresException.cs)). Que esa estrategia reintente el 40001 de `cupo-ser` no se corrió: SIN VERIFICAR.
- **La segunda corrida** de `cupo-ser`, sobre la misma base, dio lo mismo (`SALIDA.md`, «Salida completa», la corrida con `-- cupo-ser`).

Lo que el ejemplo no corre, y queda SIN VERIFICAR en esta guía: la lectura sucia y la fantasma; dos transacciones REPEATABLE READ que cambian la misma fila, donde la página también anuncia fallos de serialización («Applications using this level must be prepared to retry transactions due to serialization failures», §13.2.2); y la salida que la página nombra para hacer cumplir reglas con REPEATABLE READ, los bloqueos explícitos.

Dónde: EJ-N2.18, `Ejemplos/01-Clean/EJ-N2.18-Niveles-De-Aislamiento/`, `SALIDA.md`, los cinco casos, la tabla «Resultado» y la segunda corrida de `cupo-ser`; SDK 10.0.403, EF Core 10.0.12, Npgsql 10.0.3, PostgreSQL 18.7, 2026-12-10.

#### 5. Preguntas guía

- En `lectura-rc`, ¿qué consulta de A vio el cambio de B, y por qué la misma consulta en `lectura-rr` no lo vio?
  *Pista:* las dos citas de la primera pregunta de la [parte 2](#t-n2-9-4), y las salidas de las dos lecturas en la parte 4.
- En `cupo-rr` cada sesión leyó una sola vez y aun así quedaron 12 m². ¿Qué no evita REPEATABLE READ, y qué nivel lo evita?
  *Pista:* el «Qué no es» de la segunda pregunta de la [parte 2](#t-n2-9-4) y la tabla 13.1; el primer punto de «Lo que se lee en la salida», en la parte 4.
- Si el servicio del alta atrapa sólo `DbUpdateException`, ¿atrapa el 40001 de `cupo-ser`? ¿De qué llamada sale, y qué hay que repetir?
  *Pista:* el tercer y el cuarto punto de «Lo que se lee en la salida», en la [parte 4](#t-n2-9-4), y `CupoAsync` en `Casos.cs`.
- Si quitás `AsNoTracking()` de las lecturas de A, ¿cambia la corrida? ¿Y si A leyera el `Tramo` entero, con seguimiento, en vez de su estado?
  *Pista:* el párrafo que sigue al código, en la [parte 4](#t-n2-9-4); la consulta sin seguimiento, en [T-N2.1.5](#t-n2-1-5). La segunda pregunta no está corrida: se responde cambiando la proyección por `SingleAsync(t => t.Codigo == Codigo)` sin `AsNoTracking()` y corriendo `lectura-rc`.
- Mirando sólo el registro de EF, ¿sabés con qué nivel quedó la transacción en la base? ¿Qué agrega la línea «la base dice»?
  *Pista:* «Qué demuestra», en la [parte 4](#t-n2-9-4), y `NivelEnLaBaseAsync` en `Casos.cs`.
- ¿Cuándo no aplica? Cuando el alta no lee nada para decidir lo que escribe, cuando la regla la hace cumplir una restricción de la tabla, que rechaza en cualquier orden, y cuando nadie más escribe esas tablas al mismo tiempo.
  *Pista:* la fila E1 de la [parte 3](#t-n2-9-4) y el último «Qué no es» de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Está en una transacción, así que no le afecta lo que hagan los demás» | La transacción da la atomicidad; qué ve de los demás lo dice su nivel, y se nombra |
| Controlar un cupo leyendo una suma con READ COMMITTED o REPEATABLE READ (`cupo-rc`, `cupo-rr`) | SERIALIZABLE con el reintento ante el 40001 (`cupo-ser`) |
| Pasar a SERIALIZABLE sin escribir el reintento | Atrapar el 40001 y correr la transacción entera de nuevo: contexto, transacción y lectura nuevos |
| Probar el nivel con una sola sesión, o leyendo entidades con seguimiento | Dos sesiones, lecturas que no devuelven una entidad ya seguida (una proyección o `AsNoTracking()`) y el nivel leído en la base |

**Antipatrones.** Reintentar sólo el `CommitAsync` que falló, con el mismo contexto y lo que ya se leyó; dar por aplicado el nivel pedido sin preguntárselo a la base; subir todo a SERIALIZABLE por las dudas, cuando seguir las dependencias tiene su costo: «The monitoring of read/write dependencies has a cost, as does the restart of transactions which are terminated with a serialization failure» (§13.2.3).

**Puntos clave.**
- La atomicidad es lo mío entero o nada; el aislamiento, cuánto veo de lo de otros.
- READ COMMITTED, el de PostgreSQL por defecto: cada consulta ve lo confirmado hasta que empieza.
- REPEATABLE READ: una sola foto por transacción, tomada con su primera consulta, pero dos altas pueden romper juntas una regla.
- SERIALIZABLE lo impide con un 40001 que el programa atrapa y reintenta entero.

#### 7. Anexo

Plantilla comentada de la ficha de nivel, una por caso de uso que lee antes de escribir:

| Campo | Pregunta que lo completa |
| --- | --- |
| Caso de uso | ¿Qué lee para decidir, y qué escribe con eso? |
| Quién más escribe | ¿Qué otra transacción puede cambiar lo que leí mientras la mía está abierta: otra alta, QGIS? |
| Riesgo | ¿Es una lectura no repetible (vuelvo a leer lo mismo) o una regla que cumplen dos altas por separado y no juntas? |
| Nivel pedido | ¿Qué `IsolationLevel` pasa a `BeginTransactionAsync`, y con qué motivo? |
| Comprobación | ¿Qué dice `current_setting('transaction_isolation')` dentro de la transacción? ¿Qué corrida con dos sesiones lo muestra? |
| Ante el 40001 | ¿Dónde se atrapa (`SaveChangesAsync` o `CommitAsync`), cuántas veces se reintenta y qué se hace al agotar los intentos? |

**Lista de verificación.**
- [ ] El caso de uso que lee antes de escribir nombra su nivel.
- [ ] El nivel se leyó en la base, no sólo en el registro de EF.
- [ ] Con SERIALIZABLE, el reintento corre la transacción entera, con un contexto nuevo.
- [ ] La corrida con dos sesiones no lee entidades ya seguidas: proyecta o usa `AsNoTracking()`.

**Fuentes.** [PostgreSQL 18, *Transaction Isolation*](https://www.postgresql.org/docs/18/transaction-iso.html), §13.2 (tabla 13.1), §13.2.1, §13.2.2 y §13.2.3; [PostgreSQL 18, *Client Connection Defaults*](https://www.postgresql.org/docs/18/runtime-config-client.html), `default_transaction_isolation`; [Microsoft Learn, *Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions), «Controlling transactions» y «Using System.Transactions»; [Microsoft Learn, `RelationalDatabaseFacadeExtensions.BeginTransactionAsync`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationaldatabasefacadeextensions.begintransactionasync?view=efcore-10.0), la sobrecarga con `IsolationLevel`; [Microsoft Learn, *Tracking vs. No-Tracking Queries*](https://learn.microsoft.com/en-us/ef/core/querying/tracking), «Tracking and custom projections»; [Microsoft Learn, *Connection Resiliency*](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency), «Execution strategies and transactions»; [Npgsql v10.0.3, `PostgresException.cs`](https://github.com/npgsql/npgsql/blob/v10.0.3/src/Npgsql/PostgresException.cs), `IsTransient`; todas consultadas el 2026-12-10; EJ-N2.18, `README.md` y `SALIDA.md`.
