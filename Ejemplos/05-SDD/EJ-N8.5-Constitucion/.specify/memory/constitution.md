<!--
Informe de impacto de sincronización (borrador para revisión; se quita antes del commit)
- Versión: (plantilla sin completar) → 1.0.0
- Principios: los cinco marcadores de la plantilla se reemplazan por nueve principios:
  I. Código abierto sin excepciones
  II. C# sobre .NET 10 (LTS)
  III. Arquitectura limpia: las reglas en el centro
  IV. Regla, después API, después pantalla
  V. Datos en PostgreSQL con PostGIS
  VI. Pruebas unitarias y de integración contra PostGIS real
  VII. Trazabilidad de toda escritura
  VIII. Requisitos como historias «dado, cuando, entonces»
  IX. Empaquetado en contenedores
- Secciones agregadas: «Pila y capas del esqueleto», «Flujo de trabajo y definición de terminado»,
  «Gobierno».
- Secciones quitadas: ninguna.
- Plantillas dependientes: no se modifican (leen la constitución al ejecutarse).
- Pendientes: ninguno. La fecha de ratificación es la de esta primera adopción (2026-12-09).
-->

# Constitución del Sistema de Activos Viales

Sistema de activos viales del organismo. Los datos del caso son ILUSTRATIVOS: sirven para
ejercitar las reglas y no representan activos, personas ni registros reales.

## Core Principles

### I. Código abierto sin excepciones

- El lenguaje, el marco de trabajo, las librerías y los servicios de los que depende el sistema
  (base de datos, extensiones, imágenes de contenedor) DEBEN tener licencia de código abierto
  reconocida por la OSI.
- No se admite ningún componente privativo, ni siquiera como dependencia transitiva, de prueba
  o de desarrollo. Toda librería nueva DEBE declarar su licencia al incorporarse.

Razón: el organismo debe poder auditar, mantener y redistribuir el sistema sin depender de un
proveedor.

### II. C# sobre .NET 10 (LTS)

- El código se escribe en C# sobre .NET 10, la versión de soporte extendido (LTS). Todos los
  proyectos apuntan a `net10.0`; el SDK queda fijado en `global.json`.
- Las versiones de los paquetes NuGet se fijan en un único lugar, `Directory.Packages.props`;
  los proyectos referencian los paquetes sin versión.
- Pasar a otra versión de .NET o subir de versión mayor un paquete requiere una enmienda o una
  corrida que la pruebe, registrada en el repositorio.

Razón: una sola plataforma con soporte largo evita migraciones forzadas durante la vida del
sistema.

### III. Arquitectura limpia: las reglas en el centro

- Las reglas de negocio se escriben una sola vez, en el centro: Domain (entidades e invariantes)
  y Application (casos de uso).
- Las capas son las del esqueleto del repositorio y su regla de dependencia es obligatoria:
  - **Domain** sólo usa la biblioteca base de .NET (`System.*`) y, cuando haga falta geometría,
    las librerías de geometría fijadas para él; no conoce otra capa.
  - **Application** sólo depende de Domain.
  - **Infrastructure** implementa lo que piden Application y Domain; no conoce a la WebAPI ni a
    Contracts.
  - **Contracts** (los DTO de la API) no depende de ninguna capa.
  - **WebAPI** compone Application, Infrastructure y Contracts.
  - **Panel** (Blazor) sólo conoce Contracts y usa las reglas a través de la API.
- Las reglas DEBEN poder probarse sin base de datos y sin pantalla. Ni la API ni el panel
  duplican una regla: si la necesitan, la piden al centro.
- Las pruebas de referencias del esqueleto (`*ReferenciasDe*Tests`, `SuperficieTests`) son el
  control automático de esta regla y NO se debilitan para hacer pasar un cambio.

Razón: una regla escrita una vez se prueba una vez y se comporta igual en el panel y en la API.

### IV. Regla, después API, después pantalla

- Cada caso de uso sigue este orden: (1) la regla en Application con sus pruebas unitarias;
  (2) su exposición en la API (ASP.NET Core Web API documentada con OpenAPI) con sus pruebas;
  (3) recién entonces su pantalla en el panel (Blazor en modo Interactive Server).
- No se construye una pantalla para un caso de uso que no esté expuesto y probado en la API.
- Todo punto de la API DEBE aparecer en el documento OpenAPI con sus tipos de entrada, de
  salida y sus respuestas de error.

Razón: la API es la superficie que comparten el panel y otros clientes; probarla primero
garantiza que la pantalla no esconda lógica.

### V. Datos en PostgreSQL con PostGIS

- La persistencia es PostgreSQL con la extensión PostGIS; la geometría de los activos se
  guarda en tipos espaciales de PostGIS.
- El esquema se versiona con migraciones dentro del repositorio; no se modifica la base a mano.
- Las reglas que viven en la base (restricciones, índices, funciones espaciales) se declaran
  explícitamente en las migraciones y quedan cubiertas por pruebas de integración (principio VI).

Razón: los activos viales son datos geográficos; PostGIS es el estándar abierto para
guardarlos y consultarlos.

### VI. Pruebas unitarias y de integración contra PostGIS real

- Toda regla de Domain y Application tiene pruebas unitarias, sin base ni pantalla.
- Toda operación que escribe, y toda regla que dependa de la base, tiene pruebas de integración
  contra PostgreSQL con PostGIS real (en contenedor), nunca contra una base en memoria ni un
  sustituto, porque parte de las reglas viven en la base.
- La API se prueba como la ve quien la llama (en proceso, sin puerto).
- Una prueba que falla bloquea la integración del cambio.

Razón: una base simulada no ejecuta las restricciones ni las funciones espaciales; sólo la
base real demuestra que la regla se cumple.

### VII. Trazabilidad de toda escritura

- Toda escritura (alta, modificación y baja) registra fecha y autor.
- El servidor asigna esos valores: la fecha la toma del reloj del servidor y el autor de la
  identidad autenticada. Los valores que informe el cliente se ignoran.
- La asignación ocurre en un único punto común a toda escritura, no repetida en cada caso de
  uso, y está cubierta por una prueba de integración.

Razón: la auditoría del organismo no puede depender de que cada cliente informe bien quién
hizo qué y cuándo.

### VIII. Requisitos como historias «dado, cuando, entonces»

- Cada requisito se escribe como historia de usuario («como…, quiero…, para…») con criterios de
  aceptación en la forma «dado, cuando, entonces».
- Cada criterio es verificable y se corresponde con al menos una prueba o una demostración.

Razón: un criterio en esa forma se lee igual para quien lo pide y para quien lo prueba.

### IX. Empaquetado en contenedores

- La base, la API y el panel corren en contenedores Docker, definidos en el repositorio y
  levantados juntos con un único archivo de composición.
- El entorno es igual en cada equipo: imágenes con versión fija, sin dependencias instaladas a
  mano fuera de los contenedores.
- El sistema DEBE levantar desde cero (sin base previa ni estado local) con un solo comando.

Razón: si el sistema levanta igual en todos los equipos, lo que se demuestra en uno vale para
todos.

## Pila y capas del esqueleto

| Aspecto            | Decisión                                                         |
|--------------------|------------------------------------------------------------------|
| Lenguaje y SDK     | C# sobre .NET 10 (LTS), SDK fijado en `global.json`              |
| Reglas de negocio  | `Tramos.Domain` y `Tramos.Application`                           |
| Persistencia       | `Tramos.Infrastructure`, PostgreSQL con PostGIS                  |
| API                | `Tramos.WebAPI`, ASP.NET Core Web API con OpenAPI                |
| Contratos          | `Tramos.Contracts`, DTO compartidos con los clientes de la API   |
| Panel              | `Tramos.Panel`, Blazor en modo Interactive Server                |
| Pruebas            | Un proyecto de pruebas por capa en `tests/`                      |
| Versiones          | `Directory.Packages.props` (gestión central de paquetes)        |
| Empaquetado        | Contenedores Docker para base, API y panel                      |

Agregar una capa, un proyecto de producción o un componente de la pila requiere justificarlo
en el plan de la funcionalidad frente a esta constitución.

## Flujo de trabajo y definición de terminado

Una historia está terminada sólo cuando cumple las seis condiciones:

1. Los criterios de aceptación se demuestran ante un compañero.
2. La regla está en la capa de aplicación con pruebas unitarias.
3. Está expuesta en la API y, si escribe, tiene su prueba de integración contra PostGIS antes
   de construir la pantalla.
4. Está revisada, integrada, y el sistema levanta desde cero.
5. Registra fecha y autor en toda escritura.
6. La documentación y el registro de avance están al día.

Cada cambio entra por revisión de un compañero, que verifica estas condiciones y el
cumplimiento de los principios. Un cambio que no cumple alguna no se integra.

## Governance

- Esta constitución prevalece sobre cualquier otra práctica o guía del proyecto. Las
  especificaciones, planes y tareas DEBEN verificarse contra ella; toda desviación se justifica
  por escrito en el plan o se rechaza.
- Enmiendas: se proponen por escrito con su motivo y su impacto, se revisan con un compañero y
  se integran actualizando la versión y la fecha de última enmienda.
- Versionado semántico de la constitución:
  - MAYOR: se quita o se redefine un principio de forma incompatible.
  - MENOR: se agrega un principio o una sección, o se amplía materialmente una guía.
  - PARCHE: aclaraciones, redacción y correcciones sin cambio de sentido.
- Revisión de cumplimiento: cada revisión de cambios verifica los principios y la definición de
  terminado; la planificación de cada funcionalidad incluye la verificación frente a esta
  constitución.

**Version**: 1.0.0 | **Ratified**: 2026-12-09 | **Last Amended**: 2026-12-09
