# Cambios

Lo que entra en cada versión del material, por guía. La versión del material es la de sus guías (el campo `version` del frontmatter de cada documento); cada una dice sobre qué versión del [temario](00-Temario/README.md) se escribió. La más nueva va primero.

<a id="cl-sin-publicar-2-2"></a>
## Sin publicar · temario 2.2

Lo que ya está escrito sobre la versión 2.2 del temario y todavía no tiene número: lo fija la publicación.

- **Guía 1:** tres temas nuevos, [T-N2.7.6](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-6) (SQL propio desde EF Core: consultas, funciones y procedimientos), en [U-N2.7](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7), y [T-N2.8.4](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-4) (tres estrategias para el esquema) y [T-N2.8.5](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-5) (de una base existente a migraciones: la línea base), en [U-N2.8](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-8). Los acompañan las variantes nuevas de [EJ-N2.17](Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/), las filas 14 (entidad sin clave) y 15 (función mapeada) de [EJ-N2.15](Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/) y [EJ-N2.19](Ejemplos/01-Clean/EJ-N2.19-Base-Existente-Y-Linea-Base/), nuevo, con su `SALIDA.md`; ninguno suma paquetes. El [anexo de mapeos](Guias/01-Arquitectura-NET-Clean/Anexo-Mapeos-EF-Core.md) suma dos filas; la LG-01, los tres temas, y pasa a la 2.2.2; el [glosario](Anexos/Glosario.md), once términos (base primero, camino mixto, clase primero, entidad sin clave, fuente de verdad, función mapeada, ingeniería inversa, línea base, Model First, parámetro de salida y SQL interpolado), y amplía procedimiento almacenado e inyección de SQL; las [preguntas de consulta](02-Mapa-Conceptual/Preguntas-De-Consulta.md), dos. Quedan SIN VERIFICAR: SQL Server (`EXEC`, `OUTPUT`), que va sólo de fuente; el aviso EF1002 con texto interpolado en `FromSqlRaw`; `SqlQuery` compuesto sobre un `CALL`; el error de un procedimiento que confirma dentro de la transacción; y `Name=` en una aplicación de consola. Que a la fila 14 le falte `ExcludeFromMigrations` lo ve la prueba de la función, que mira el modelo de diseño; la de la migración y el modelo, no. El [temario](00-Temario/README.md) sigue en 98 unidades y pasa a 347 temas.

- **Guía 6:** dos temas nuevos en [U-N12.4](Guias/06-Capa-IA/Capa-IA.md#u-n12-4), [T-N12.4.4](Guias/06-Capa-IA/Capa-IA.md#t-n12-4-4) (dos modelos y un almacén) y [T-N12.4.5](Guias/06-Capa-IA/Capa-IA.md#t-n12-4-5) (búsqueda híbrida con RRF), con [EJ-N12.27](Ejemplos/06-Capa-IA/EJ-N12.27-Almacen-Y-Busqueda-Hibrida/), que corre sin modelo, con un almacén PostgreSQL con pgvector en contenedor y, opcional, contra el servidor Ollama local con un modelo de embeddings; las tres corridas están capturadas en su `SALIDA.md`. Voyage AI y los demás proveedores que piden clave se nombran y no se corrieron: quedan SIN VERIFICAR. La LG-06 los suma en su paso 5 y pasa a la 2.3; el póster LG-06E (embeddings y búsqueda vectorial en .NET) entra en la carpeta de la guía. El ejemplo suma tres paquetes a [Directory.Packages.props](Directory.Packages.props): Microsoft.Extensions.VectorData.Abstractions 10.8.2, CommunityToolkit.VectorData.InMemory 1.0.1 y CommunityToolkit.VectorData.PgVector 1.0.2. El [glosario](Anexos/Glosario.md) suma nueve términos (almacén vectorial, búsqueda híbrida, búsqueda por términos, conector, fragmento, modelo de embeddings, RAG, RRF y similitud coseno) y las [preguntas de consulta](02-Mapa-Conceptual/Preguntas-De-Consulta.md), dos. El [temario](00-Temario/README.md) sigue en 98 unidades y pasa a 344 temas.

- **Guía 7:** pasa a UICascaron 0.2.0 (etiqueta `v0.2.0`, commit `252f9ca`), la versión que instala el lector. Con ella corrieron [EJ-N13.1](Ejemplos/07-Movil/EJ-N13.1-Compilar/), [EJ-N13.3](Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/) (108 comprobaciones), [EJ-N13.6](Ejemplos/07-Movil/EJ-N13.6-Firmar-Y-Romper/), [EJ-N13.10](Ejemplos/07-Movil/EJ-N13.10-Compuerta/) y [EJ-N13.14](Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/), cada uno con su sección nueva en `SALIDA.md`. Rodeos quitados: el `chmod +x` y el `bash` de la primera llamada, porque la plantilla ya deja los guiones con permiso de ejecución. La declaración del contenido de [T-N13.4.2](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-4-2) pasa al puente 2 (`>=2.0.0 <3.0.0`, con `auth.session` en `requires`). La autenticación ([T-N13.6.5](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-5)) muestra en práctica el ingreso con la API del producto, sin Keycloak, corrido con `curl` ([EJ-N13.9](Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/), `SALIDA.md` §8), y deja OIDC como teoría. Quedan SIN VERIFICAR con la 0.2.0: todo lo del teléfono y el emulador (EJ-N13.7 y las capturas de EJ-N13.9, que siguen en su versión), el desbloqueo con `Api`, el modo `Oidc`, GitHub Packages, las capturas de EJ-N13.3 y que un receptor propio acepte el token del ingreso `Api`. La 0.3.0, que cambia el desbloqueo, se nombra y no se corrió.

<a id="cl-0-1-0"></a>
## 0.1.0 · 2026-12-10 · temario 2.1.3

Primera versión de las guías: ocho guías y dos complementos, en estado «borrador», escritos sobre la versión 2.1.3 del temario (98 unidades y 342 temas). Cada guía entra con su documento, su lámina con la fuente y el generador, sus plantillas y sus ejemplos corridos, con la salida capturada. Lo que no se corrió va marcado «A CONSTRUIR» o «SIN VERIFICAR».

<a id="cl-0-1-0-revision"></a>
### Antes de la revisión

Lo que cambió en esta versión desde su primera entrega, para quien ya la había empezado a leer:

- **Dos temas del temario 2.1.3, escritos:** [T-N2.9.4](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-9-4) (niveles de aislamiento), con [EJ-N2.18](Ejemplos/01-Clean/EJ-N2.18-Niveles-De-Aislamiento/), y [T-N11.3.4](Guias/04-Agentes/Agentes.md#t-n11-3-4) (el prompt estructurado), con [EJ-N11.17](Ejemplos/04-Agentes/09-Prompt-Estructurado/). La LG-01 y la LG-04 los suman, y el glosario trae «serialización» y los términos de los niveles de aislamiento.
- **Las láminas dicen lo mismo que sus capítulos:** la LG-08 sigue a U-N14.1 y U-N14.6, y los rótulos de las láminas nombran el temario y los capítulos, no documentos de trabajo.
- **Los capítulos dicen lo que dan las salidas:** los dos avisos `NU1903` de la guía 6, y la compuerta de la guía 7 (EJ-N13.10): con el commit `e63fe48` de UICascaron daba rojo por dos dependencias con aviso de seguridad, y no por el código del lector; con la 0.1.5 queda en verde, y también con la 0.2.0, la versión que instala el lector: el arreglo es subir de versión.
- **ID-1, en I5:** las 309 pruebas pasan; la aceptación sale con 1 porque cuatro criterios quedan parciales en la matriz, y el [README de ID-1](Integracion/ID-1-Compromiso-Desde-Cero/README.md) los nombra.
- **El mapa conceptual:** U-N13.8, de la parte 2 de la guía 7, va sin enlace y con «A CONSTRUIR»; las guías son ocho, y RL-1 suma la guía 8.
- **El [temario](00-Temario/README.md):** sin los restos de las notas de trabajo, como los números de renglón de las fuentes o la puntuación suelta que dejaban.
- **Las revisiones de los ejemplos:** cada «revisión» citada en las guías 1 y 2 es la última de la carpeta que la precede, y no la de la carpeta vecina. Donde el texto dice sobre qué revisión se corrió o se transcribió algo (el complemento de entorno y el anexo de mapeos de la guía 1), queda esa revisión.

<a id="cl-0-1-0-guias"></a>
### Por guía

| Guía | Lo que entra | Ejemplos |
| --- | --- | --- |
| [1 · Arquitectura .NET Clean](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md) | Un índice común y cuatro partes, por núcleo: Clean y el arranque (U-N1.0 a U-N1.10, con el comparativo U-N1.9), persistencia con EF Core (U-N2.1 a U-N2.9), la API (U-N3.1 a U-N3.7) y el panel (U-N4.1 a U-N4.10). El anexo de mapeos de EF Core y la LG-01 | [`Ejemplos/01-Clean/`](Ejemplos/01-Clean/), 55 carpetas |
| [2 · Pruebas: unitarias, de integración y E2E](Guias/02-Pruebas/Pruebas.md#u-n5-1) | U-N5.1 a U-N5.8. La LG-02 y las plantillas de plan de pruebas y de caso de prueba | [`Ejemplos/02-Pruebas/`](Ejemplos/02-Pruebas/), 10 carpetas |
| [3 · Desarrollo tradicional](Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1) | U-N7.1 a U-N7.7: disciplinas, Scrum y del problema a la tarea. La LG-03, que ahora dice qué es la línea C, y la plantilla de historia de usuario | [`Ejemplos/03-Tradicional/`](Ejemplos/03-Tradicional/), 6 carpetas |
| [4 · Agentes, orquestación, skills y memoria](Guias/04-Agentes/Agentes.md#u-n11-1) | U-N11.1 a U-N11.6, con los marcos para construir y para organizar agentes. La LG-04 | [`Ejemplos/04-Agentes/`](Ejemplos/04-Agentes/), 8 carpetas, más los datos y las tareas comunes en `00-Comun/` |
| [5 · SDD (Spec Kit)](Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0) | **Rediseñada sobre Spec Kit 1.4.9,** con ese título. U-N8.0 (el mapa de la estructura) a U-N8.4. Temas nuevos: [T-N8.0.5](Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-5) (las capas de la estructura), [T-N8.0.6](Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-6) (quién orquesta: las variantes), [T-N8.3.4](Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-4) (checklist y analyze) y [T-N8.4.4](Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-4) (converge). Sale el puente a Scrum, y la guía ya no pide la 3: espera la 4. La LG-05E es su lámina; la LG-05, «Variante: SDD continuo», va como complementaria. Las plantillas de spec, plan y tareas llevan el texto de Spec Kit y su aviso MIT | [`Ejemplos/05-SDD/`](Ejemplos/05-SDD/), 7 carpetas; el mapa de la estructura SDD, en [`02-Mapa-Conceptual/`](02-Mapa-Conceptual/Mapa-De-La-Estructura-SDD.md) |
| [6 · Capa de IA y aplicaciones conversacionales](Guias/06-Capa-IA/Capa-IA.md#u-n12-1) | U-N12.1 a U-N12.9, con la consola conversacional del panel (U-N12.9) y tres proveedores detrás de un puerto. [T-N12.3.5](Guias/06-Capa-IA/Capa-IA.md#t-n12-3-5) pasa a «Montar tu ecosistema de IA local con Compose», y entra [T-N12.3.6](Guias/06-Capa-IA/Capa-IA.md#t-n12-3-6), «Conectar el editor a tu servidor local» (opcional). La LG-06 | [`Ejemplos/06-Capa-IA/`](Ejemplos/06-Capa-IA/), 10 carpetas |
| [7 · Aplicaciones móviles con UICascaron](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1) | **La parte 1:** U-N13.1 a U-N13.7. La LG-07 y las plantillas de capacidad del puente y de publicación de contenido | [`Ejemplos/07-Movil/`](Ejemplos/07-Movil/), 7 carpetas |
| [8 · SDD en equipo](Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1) | **Guía nueva** (núcleo N14): U-N14.1 a U-N14.7, lo que Spec Kit no trae cuando varias personas trabajan sobre el mismo repositorio, con la convención de issues. La LG-08 y cuatro plantillas en [`Plantillas/`](Guias/08-SDD-En-Equipo/Plantillas/): formulario de requerimiento, plantilla de pull request, `CODEOWNERS` y reglas de la rama principal | [`Ejemplos/08-SDD-En-Equipo/`](Ejemplos/08-SDD-En-Equipo/), 5 carpetas |
| [Complemento · Entorno, contenedores, Git y CI](Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) | U-N6.1 a U-N6.6. La LG-ENT | [`Ejemplos/Complementos/Entorno/`](Ejemplos/Complementos/Entorno/), 5 carpetas |
| [Complemento · Mapas y GIS](Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) | U-N9.1 a U-N9.5. La LG-MAP | [`Ejemplos/Complementos/Mapas/`](Ejemplos/Complementos/Mapas/), 2 carpetas |

Las cuentas de ejemplos son carpetas en `Ejemplos/`; algunos ejemplos viven en la pieza que los usa (el mapa conceptual, métodos y marcos, la integración), y el catálogo completo, con su estado, está en [`Ejemplos/README.md`](Ejemplos/README.md).

<a id="cl-0-1-0-resto"></a>
### Alrededor de las guías

- [`00-Temario/`](00-Temario/README.md): el temario 2.1.3, por guía, con cada id enlazado a su sección.
- [`01-Marco-De-Referencia/`](01-Marco-De-Referencia/Marco-De-Referencia.md#mr-resumen): el marco y el [caso de estudio](01-Marco-De-Referencia/Caso-De-Estudio.md#cde-resumen).
- [`02-Mapa-Conceptual/`](02-Mapa-Conceptual/README.md#mc-que-es): la lámina del conjunto (LC-00), «estoy acá → qué aplico», las preguntas de consulta, las rutas de lectura RL-1 a RL-6, el mapa simple y el mapa de la estructura SDD.
- [`03-Metodos-Y-Marcos/`](03-Metodos-Y-Marcos/README.md): la línea tradicional frente a SDD, con sus dos tablas de consulta.
- [`Anexos/`](Anexos/Glosario.md): el glosario común y las listas de verificación de las guías 2 y 5.
- [`Integracion/`](Integracion/ID-1-Compromiso-Desde-Cero/README.md): ID-1 (el compromiso desde cero, I0 a I5), ID-2 (la misma porción con B y con C, y su comparación), ID-3 (el tramo en el mapa sobre el sistema del caso) y las pruebas de concepto PdC-1 a PdC-6. **En I5, las 309 pruebas pasan y la aceptación sale con 1:** cuatro criterios quedan parciales en la matriz ([`SALIDA-I5.md`](Integracion/ID-1-Compromiso-Desde-Cero/SALIDA-I5.md)).
- [`Presentaciones/Presentacion-001/`](Presentaciones/Presentacion-001/Guion.md): el guion, las láminas y el instructivo de Jira, para quien presenta el material.
- [`tools/laminas/`](tools/laminas/): el generador de cada lámina.

<a id="cl-0-1-0-falta"></a>
### Lo que no entra en esta versión

- La parte 2 de la guía 7, U-N13.8: la integración de la app de captura con la API de la guía 1.
- Un tema del temario 2.1.3 sin escribir: T-N13.4.4 (cámara, audio y GPS), de la parte 2 de la guía 7.
- La plantilla de ADR de la guía 1 y las de `CLAUDE.md`, agente y skill de la guía 4.
- En la integración: I6 e I7 de ID-1, las specs de los niveles y el autor y del sistema desde cero en la línea C de ID-2, y la etapa I7 de ID-3.
