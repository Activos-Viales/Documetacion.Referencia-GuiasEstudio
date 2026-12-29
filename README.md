# Guías de estudio y ejemplos: el sistema de inventario vial

Ocho guías de estudio, tres complementos y sus ejemplos corridos, para aprender a construir una aplicación .NET por capas, probarla, llevarla con un método de trabajo tradicional o con desarrollo guiado por especificaciones (SDD), sumarle IA y una aplicación móvil. Todas las guías trabajan sobre un mismo caso: el inventario de una red vial, con sus tramos, sus activos y sus relevamientos.

<a id="rg-indice"></a>
## Índice

1. [Qué es este material](#rg-que-es)
2. [Para quién](#rg-para-quien)
3. [Por dónde empezar: las rutas de lectura](#rg-rutas)
4. [Las guías](#rg-guias)
5. [El árbol del repositorio](#rg-arbol)
6. [Los ejemplos y la integración](#rg-ejemplos)
7. [Cómo se corre](#rg-como-se-corre)
8. [Lo que todavía no está](#rg-falta)
9. [Cambios](#rg-cambios)

<a id="rg-que-es"></a>
## 1. Qué es este material

Es material de **consulta**, ordenado por tema: nadie tiene que leerlo entero ni de corrido. Cada guía es un documento autocontenido, partido en capítulos (por ejemplo, «U-N1.2») y secciones («T-N1.2.1»), y cada tema tiene **una sola sección dueña**: las demás guías lo resumen en una o dos líneas y remiten a ella por su id.

Cada guía trae:
- **su lámina**, una pizarra que muestra la guía entera de un vistazo, con su fuente (SVG y `.def.json`) al lado y su generador en [`tools/laminas/`](tools/laminas/);
- **sus plantillas**, cuando la guía enseña a producir un documento;
- **sus ejemplos**, en [`Ejemplos/`](Ejemplos/README.md): cada uno demuestra un tema, remite a él por su id y trae la salida capturada de su corrida (`SALIDA.md`). Lo que no se corrió se dice: «A CONSTRUIR» o «SIN VERIFICAR».

Alrededor de las guías:
- el [marco de referencia](01-Marco-De-Referencia/Marco-De-Referencia.md#mr-resumen) define una sola vez el caso, los escenarios E1 a E7, los contextos C1 a C5, los incrementos I0 a I7 y las líneas A, B y C, y el [caso de estudio](01-Marco-De-Referencia/Caso-De-Estudio.md#cde-resumen) da sus historias, su diccionario y sus datos;
- el [mapa conceptual](02-Mapa-Conceptual/README.md#mc-que-es) ubica: la lámina del conjunto (LC-00), [qué aplicar desde cada situación](02-Mapa-Conceptual/Estoy-Aca-Que-Aplico.md), las [preguntas de consulta](02-Mapa-Conceptual/Preguntas-De-Consulta.md) y las [rutas de lectura](02-Mapa-Conceptual/Rutas-De-Lectura.md);
- [métodos y marcos](03-Metodos-Y-Marcos/README.md) compara la línea tradicional con la de SDD sobre la misma arquitectura;
- los [anexos](Anexos/Glosario.md): el glosario común y las [listas de verificación](Anexos/Listas-De-Verificacion/README.md) de las guías 2 y 5;
- un [resumen de consulta sobre la primera entrevista](Resumenes/Primera-Entrevista.md): cómo prepararla y conducirla, con el método y su aplicación a la PPS;
- el [temario](00-Temario/README.md), versión 2.5: cada unidad y cada tema, con su objetivo, su marca PPS y la pregunta que lo identifica; cada id lleva a su sección.

<a id="rg-para-quien"></a>
## 2. Para quién

- **El desarrollador que recién empieza:** sabe C# básico y todavía no sabe qué preguntas hacerse para decidir qué construir. Las guías parten de esas preguntas, que salen del caso.
- **El practicante de la PPS** (la práctica profesional supervisada), con los perfiles A, B y C que define el [marco](01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores), y los tutores que evalúan lo que produce.
- **Quien vuelve a buscar un tema suelto:** entra por una pregunta y llega a la sección dueña.

Lo vial es ilustrativo: los datos del caso son inventados, y ningún ejemplo con IA usa datos reales.

<a id="rg-rutas"></a>
## 3. Por dónde empezar: las rutas de lectura

Una ruta de lectura dice qué leer y en qué orden, según para qué venís. Hay ocho. El detalle, paso a paso y con los capítulos de cada paso, está en [`Rutas-De-Lectura.md`](02-Mapa-Conceptual/Rutas-De-Lectura.md); si no sabés cuál te toca, empezá por su sección 2. Dentro de cada guía, el orden lo da su apertura, y los complementos se leen en el paso de la ruta que los usa, no enteros al principio.

| Ruta | Para quién | Recorrido |
| --- | --- | --- |
| RL-1 | Quien empieza | El [caso](01-Marco-De-Referencia/Caso-De-Estudio.md#cde-problema) y [qué aplicar desde cada situación](02-Mapa-Conceptual/Estoy-Aca-Que-Aplico.md); las guías [1](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md), [2](Guias/02-Pruebas/Pruebas.md#u-n5-1) y [3](Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1), con el complemento de Entorno en sus pasos ([U-N6.1](Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) a [U-N6.3](Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3) antes de la guía 1) y [U-N9.1](Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) y [U-N9.2](Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2) antes de [U-N7.3](Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3); después, las guías [4](Guias/04-Agentes/Agentes.md#u-n11-1) y [5](Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0) si vas a trabajar con SDD, y la [8](Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1) si trabajás en equipo con SDD |
| RL-2 | Quien conoce el ciclo tradicional y pasa a SDD | Las guías [1](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md), [2](Guias/02-Pruebas/Pruebas.md#u-n5-1), [4](Guias/04-Agentes/Agentes.md#u-n11-1) y [5](Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0); y la [8](Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1), si trabajás en equipo con SDD. La guía 5 pide [U-N11.2](Guias/04-Agentes/Agentes.md#u-n11-2) y [U-N11.3](Guias/04-Agentes/Agentes.md#u-n11-3) antes de su primer capítulo |
| RL-3 | Quien integra IA en la aplicación | Las guías [1](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md), [2](Guias/02-Pruebas/Pruebas.md#u-n5-1), [4](Guias/04-Agentes/Agentes.md#u-n11-1) y [6](Guias/06-Capa-IA/Capa-IA.md#u-n12-1), más [U-N7.3](Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) de la guía 3 antes de [U-N12.2](Guias/06-Capa-IA/Capa-IA.md#u-n12-2), que la pide |
| RL-4 | El practicante de la PPS | La que fija su Plan de Trabajo, por tramos de horas y con las marcas PPS de cada unidad (sección 6 de [`Rutas-De-Lectura.md`](02-Mapa-Conceptual/Rutas-De-Lectura.md)). De la guía 8 toma, como complementarias, [T-N14.2.1](Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-2-1), [T-N14.2.4](Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-2-4) y [T-N14.6.1](Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-1) a [T-N14.6.3](Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-3) |
| RL-5 | Quien consulta un tema suelto | Por pregunta, desde las [preguntas de consulta](02-Mapa-Conceptual/Preguntas-De-Consulta.md) y el [mapa conceptual](02-Mapa-Conceptual/README.md#mc-que-es), hasta la sección dueña del tema |
| RL-6 | Quien construye la app de captura | Las guías [1](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md) y [2](Guias/02-Pruebas/Pruebas.md#u-n5-1); los complementos de Entorno ([U-N6.1](Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) a [U-N6.6](Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6), que piden [U-N13.5](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-5) y [U-N13.7](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7)) y de [Mapas](Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1); y la guía [7](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1) |
| RL-7 | Quien quiere ver Entity Framework y Clean, sin el recorrido entero | El [problema del caso](01-Marco-De-Referencia/Caso-De-Estudio.md#cde-problema); de la guía 1, Clean ([U-N1.1](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-1) a [U-N1.6](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6)) y EF Core ([U-N2.1](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), [U-N2.7](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7), [U-N2.3](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3) y [U-N2.8](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-8)), con el [anexo de mapeos](Guias/01-Arquitectura-NET-Clean/Anexo-Mapeos-EF-Core.md); salta la API, el panel y las guías 2 a 8 (sección 9 de [`Rutas-De-Lectura.md`](02-Mapa-Conceptual/Rutas-De-Lectura.md#9-rl-7--entity-framework-y-clean)) |
| RL-8 | Quien recibe un sistema que hizo otro grupo | El traspaso recibido, leído con [T-N7.8.1](Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-1), y lo que quedó sin decidir; levantar el sistema desde la última etiqueta y verificarlo antes de cambiar ([T-N7.8.2](Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-2)), leyendo código ajeno sin tocarlo ([U-N1.9](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9)); los ADR heredados ([T-N1.7.4](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-4)) y lo pendiente como lista de trabajo ([T-N7.8.3](Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-3)); una pieza del incremento siguiente; y el traspaso propio, con su plantilla (sección 10 de [`Rutas-De-Lectura.md`](02-Mapa-Conceptual/Rutas-De-Lectura.md#10-rl-8--recibo-un-sistema-hecho)) |

<a id="rg-guias"></a>
## 4. Las guías

El orden de las guías es por tema: 1 → 2 → 3 → 4 → 5 → 6 → 7, y la 8 después de la 5. Cada guía se apoya en las anteriores; la 5 espera la 4, no la 3.

| Guía | Documento | Capítulos | Lámina | Plantillas |
| --- | --- | --- | --- | --- |
| 1 · Arquitectura .NET Clean | [Índice común](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md) y cuatro partes: [1 · Clean y el arranque](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0), [2 · Persistencia con EF Core](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), [3 · La API](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) y [4 · El panel](Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1); más el [anexo de mapeos de EF Core](Guias/01-Arquitectura-NET-Clean/Anexo-Mapeos-EF-Core.md#anexo-mapeos) | U-N1.0 a U-N1.10, U-N2.1 a U-N2.9, U-N3.1 a U-N3.7 y U-N4.1 a U-N4.10 (37) | LG-01 | — |
| 2 · Pruebas: unitarias, de integración y E2E | [`Pruebas.md`](Guias/02-Pruebas/Pruebas.md#u-n5-1) | U-N5.1 a U-N5.8 (8) | LG-02 | Plan de pruebas y caso de prueba |
| 3 · Desarrollo tradicional | [`Desarrollo-Tradicional.md`](Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1) | U-N7.1 a U-N7.8 (8) | LG-03 | Historia de usuario |
| 4 · Agentes, orquestación, skills y memoria | [`Agentes.md`](Guias/04-Agentes/Agentes.md#u-n11-1) | U-N11.1 a U-N11.6 (6) | LG-04 | — |
| 5 · SDD (Spec Kit) | [`Desarrollo-Con-SDD.md`](Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0) | U-N8.0 a U-N8.4 (5) | LG-05E; la LG-05, «Variante: SDD ágil», es complementaria | Spec, plan y tareas, con el texto de Spec Kit y su aviso MIT |
| 6 · Capa de IA y aplicaciones conversacionales | [`Capa-IA.md`](Guias/06-Capa-IA/Capa-IA.md#u-n12-1) | U-N12.1 a U-N12.9 (9) | LG-06 | — |
| 7 · Aplicaciones móviles con UICascaron | [`Aplicaciones-Moviles-UICascaron.md`](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1) | U-N13.1 a U-N13.8 (8) | LG-07 | Capacidad del puente y publicación de contenido |
| 8 · SDD en equipo | [`SDD-En-Equipo.md`](Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1) | U-N14.1 a U-N14.7 (7) | LG-08 | En [`Plantillas/`](Guias/08-SDD-En-Equipo/Plantillas/): el formulario de requerimiento, la plantilla del pull request, `CODEOWNERS` y el conjunto de reglas de la rama principal |
| Complemento · Entorno, contenedores, Git y CI | [`Complemento-Entorno-Contenedores-Git-CI.md`](Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) | U-N6.1 a U-N6.6 (6) | LG-ENT | — |
| Complemento · Mapas y GIS | [`Complemento-Mapas-Y-GIS.md`](Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) | U-N9.1 a U-N9.5 (5) | LG-MAP | — |
| Complemento · CDD (consulta opcional) | [`Complemento-CDD.md`](Guias/Complemento-CDD/Complemento-CDD.md#u-n15-1) | U-N15.1 a U-N15.3 (3) | — (cita LG-05E y LG-05) | — |

**Spec Kit,** la herramienta que sigue la guía 5 (versión 1.4.9), es abierta (licencia MIT): la creó y la mantiene GitHub. No es una norma. La guía 8 lleva ese ciclo a varias personas sobre el mismo repositorio: separa lo que pone Spec Kit, lo que pone GitHub (issues, pull requests y reglas de la rama) y lo que decide el equipo.

Cada documento abre con su frontmatter (versión, estado, audiencia, prerrequisitos y los ids que cubre). La versión vigente es la 0.7.3 ([cambios](CHANGELOG.md#cl-0-7-3)), sobre el temario 2.5: suma un resumen de consulta, la primera entrevista, cómo prepararla y conducirla; las guías no cambian. La 0.7.2 ([cambios](CHANGELOG.md#cl-0-7-2)), sobre el temario 2.5, sumó la Presentación 002, para un grupo que recibe el sistema hecho en la etiqueta `id1-i5` y lo continúa; las guías no cambian. La 0.7.1 ([cambios](CHANGELOG.md#cl-0-7-1)), sobre el temario 2.5, sumó la prueba de concepto PdC-9, continuar sin los autores, y corrigió con lo que ella encontró el traspaso de ejemplo EJ-N7.14; las guías no cambian. La 0.7.0 ([cambios](CHANGELOG.md#cl-0-7-0)), sobre el temario 2.5, sumó U-N7.8, el traspaso de un sistema entre grupos (qué se le deja al grupo que sigue y cómo se recibe un sistema hecho), con la plantilla `Plantilla-Traspaso.md` de la guía 3 y su ejemplo lleno EJ-N7.14; T-N1.7.4, leer un ADR heredado, con la `Plantilla-ADR.md` de la guía 1; la ruta RL-8 «Recibo un sistema hecho» y las preguntas de consulta CON-16 y CON-17. La 0.6.0 ([cambios](CHANGELOG.md#cl-0-6-0)), sobre el temario 2.4, sumó T-N4.1.3, un tema de consulta de la guía 1 sobre dónde corre el código de Blazor en cada modo y cómo llega a los datos, con su ejemplo EJ-N4.22; la llevaron la parte 4 de la guía 1, el glosario y las preguntas de consulta. La 0.5.0 ([cambios](CHANGELOG.md#cl-0-5-0)), sobre el temario 2.3, sumó el complemento de CDD, una consulta opcional para comparar maneras de especificar con agentes, y la variante de la guía 5 pasó a llamarse «SDD ágil»; la llevan el complemento y la guía 5. La 0.4.1 ([cambios](CHANGELOG.md#cl-0-4-1)) sólo cambió la Presentación 001. La 0.4.0 ([cambios](CHANGELOG.md#cl-0-4-0)) la llevan los documentos que cambió, que son la guía 7, las partes 3 y 4 de la guía 1, el complemento de mapas y el marco de referencia; los que cambió la 0.2.0 y no esta siguen en la 0.2.0, y los demás, en la 0.1.0. Todos están en estado «borrador».

<a id="rg-arbol"></a>
## 5. El árbol del repositorio

```text
.
├── README.md                     este archivo
├── CHANGELOG.md                  lo que entra en cada versión
├── global.json                   el SDK de .NET fijado
├── Directory.Packages.props      las versiones de los paquetes NuGet, en un solo lugar
├── 00-Temario/                   el temario 2.5: unidades y temas, con enlace a su sección
├── 01-Marco-De-Referencia/       el marco (escenarios, contextos, incrementos, líneas) y el caso de estudio
├── 02-Mapa-Conceptual/           la lámina del conjunto (LC-00), «estoy acá → qué aplico»,
│                                 preguntas de consulta, rutas de lectura, mapa simple
│                                 y mapa de la estructura SDD
├── 03-Metodos-Y-Marcos/          la línea tradicional frente a SDD, con sus dos tablas de consulta
├── Anexos/                       glosario y listas de verificación
├── Guias/
│   ├── 01-Arquitectura-NET-Clean/          índice, cuatro partes, anexo de mapeos y LG-01
│   ├── 02-Pruebas/                         documento, LG-02 y dos plantillas
│   ├── 03-Desarrollo-Tradicional/          documento, LG-03 y una plantilla
│   ├── 04-Agentes/                         documento y LG-04
│   ├── 05-Desarrollo-Con-SDD/              documento, LG-05E, LG-05 y tres plantillas
│   ├── 06-Capa-IA/                         documento y LG-06
│   ├── 07-Aplicaciones-Moviles-UICascaron/ documento, LG-07 y dos plantillas
│   ├── 08-SDD-En-Equipo/                   documento, LG-08 y Plantillas/
│   ├── Complemento-CDD/                    documento; consulta opcional, sin lámina propia
│   ├── Complemento-Entorno-Contenedores-Git-CI/
│   └── Complemento-Mapas-Y-GIS/
├── Ejemplos/                     Ejemplos.sln y un ejemplo por carpeta, agrupados por guía
│   ├── 01-Clean/  02-Pruebas/  03-Tradicional/  04-Agentes/  05-SDD/
│   ├── 06-Capa-IA/  07-Movil/  08-SDD-En-Equipo/
│   └── Complementos/             Entorno/ y Mapas/
├── Integracion/                  el caso integrado y las pruebas de concepto
│   ├── ID-1-Compromiso-Desde-Cero/
│   ├── ID-2-Misma-Porcion-B-Y-C/   B-Tradicional/, C-Con-SDD/ y Comparacion.md
│   ├── ID-3-Tramo-En-El-Mapa/
│   └── Pruebas-De-Concepto/        PdC-1 a PdC-6
├── Presentaciones/
│   ├── Presentacion-001/         guion, láminas e instructivo de Jira, para quien expone
│   └── Presentacion-002/         guion y tres láminas, para un grupo que hereda el sistema
├── Resumenes/                    resúmenes de consulta: la primera entrevista
└── tools/
    └── laminas/                  el generador de cada lámina: LC-00, LG-01 a LG-08, LG-05E, LG-ENT, LG-MAP
```

Cada lámina lleva, en la carpeta de su guía, el PNG (también en versión para pantalla), el SVG y su `.def.json`; su explicación está en el documento de la guía.

<a id="rg-ejemplos"></a>
## 6. Los ejemplos y la integración

**Los ejemplos puntuales** están en [`Ejemplos/`](Ejemplos/README.md), una carpeta por guía y un ejemplo por carpeta, con su catálogo en el `README.md` de esa carpeta. Cada ejemplo trae `README.md` (qué demuestra, precondiciones, cómo se corre y resultado esperado) y `SALIDA.md`, con la salida capturada y el SDK con que se obtuvo.

**La integración** junta lo que enseñan las guías en el sistema del caso:

| Pieza | Qué es | Estado |
| --- | --- | --- |
| [ID-1](Integracion/ID-1-Compromiso-Desde-Cero/README.md) · El compromiso desde cero | La base, la API y el panel con un solo comando; crece por incrementos, cada uno en una etiqueta de git (`id1-i1` a `id1-i5`) | I0 a I4, construidos y corridos. I5, corrido desde cero el 2026-12-10, con la prueba del recorrido corregida (toma el id de `Location`): el sistema levanta, `probar.sh` da 96 de 96 y la aceptación corre sus 309 pruebas en verde, con HC-1 a HC-6 aceptadas; el informe no da por cumplido el compromiso por cuatro criterios que la matriz no cubre entera (HC-7.3 sin caso; HC-8.3, HC-9.1 y RNF-M.1 parciales). El detalle, en [`SALIDA-I5.md`](Integracion/ID-1-Compromiso-Desde-Cero/SALIDA-I5.md). I6 e I7, A CONSTRUIR |
| [ID-2](Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md) · La misma porción con B y con C | El alta del tramo por el método tradicional ([B](Integracion/ID-2-Misma-Porcion-B-Y-C/B-Tradicional/README.md)) y con SDD ([C](Integracion/ID-2-Misma-Porcion-B-Y-C/C-Con-SDD/README.md)), y su comparación | B, compuesta con las piezas que enlaza. C, en las etiquetas `id2c-i1` a `id2c-i3`: la spec del bacheo llegó a «Converged», con un hallazgo crítico abierto, a propósito. Las specs de los niveles y el autor, y del sistema desde cero, A CONSTRUIR |
| [ID-3](Integracion/ID-3-Tramo-En-El-Mapa/README.md) · El tramo en el mapa | El tramo en el mapa, de punta a punta, y su integración con el sistema de ID-1 en [`sistema/`](Integracion/ID-3-Tramo-En-El-Mapa/sistema/README.md) | Construido y corrido desde cero el 2026-12-10. La etapa I7 (el tramo incompleto y el KMZ en QGIS), A CONSTRUIR |
| Pruebas de concepto | [PdC-1](Integracion/Pruebas-De-Concepto/PdC-1-Desde-Cero/README.md) desde cero; [PdC-2](Integracion/Pruebas-De-Concepto/PdC-2-El-Panel-Pasa-Por-La-API/README.md) el panel pasa por la API; [PdC-3](Integracion/Pruebas-De-Concepto/PdC-3-Autor-Sin-Suplantacion/README.md) autor sin suplantación; [PdC-4](Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/README.md) la dirección de dependencias; [PdC-5](Integracion/Pruebas-De-Concepto/PdC-5-Tramo-En-El-Mapa/README.md) el tramo en el mapa; [PdC-6](Integracion/Pruebas-De-Concepto/PdC-6-Dos-Metodos/README.md) dos métodos | Cada una con su `SALIDA.md`. PdC-1, el clon limpio, tiene las mismas dos rojas en la aceptación; la pata de QGIS de PdC-3, A CONSTRUIR |

<a id="rg-como-se-corre"></a>
## 7. Cómo se corre

- **El SDK de .NET** lo fija [`global.json`](global.json) (10.0.403) y las versiones de los paquetes, [`Directory.Packages.props`](Directory.Packages.props). Comprobá el tuyo con `dotnet --version` desde la raíz del repositorio.
- **Los ejemplos .NET, de un tirón:** `dotnet build Ejemplos/Ejemplos.sln` y `dotnet test Ejemplos/Ejemplos.sln`. Las pruebas que piden base, navegador o modelo llevan categoría, para correr las demás sin ellas.
- **Lo que no es .NET** (Python, Node, QGIS) y **lo que pide contenedores** se corre con las órdenes del `README.md` de su ejemplo o de su pieza de integración.
- **La IA:** la guía 6 trabaja con tres proveedores detrás de un mismo puerto ([T-N12.3.4](Guias/06-Capa-IA/Capa-IA.md#t-n12-3-4)); el servidor Ollama local, el que corre en tu máquina, se monta con [T-N12.3.5](Guias/06-Capa-IA/Capa-IA.md#t-n12-3-5).

<a id="rg-falta"></a>
## 8. Lo que todavía no está

- **Lo que UICascaron todavía no ofrece, en la guía 7:** el audio, el video, la ubicación y el GPS, la vibración y las teselas sin señal ([T-N13.4.4](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-4-4)); la cola reanudable de evidencias en la app ([T-N13.8.4](Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-8-4)), y EJ-N13.15, el ejemplo integrador de UICascaron. Van con «A CONSTRUIR».
- **Plantillas:** la de ADR de la guía 1 y las de `CLAUDE.md`, agente y skill de la guía 4.
- **La integración:** la aceptación de I5 en verde, I6 e I7 de ID-1, las specs pendientes de la línea C de ID-2 y la etapa I7 de ID-3.
- **Los ejemplos marcados A CONSTRUIR** en el catálogo de [`Ejemplos/`](Ejemplos/README.md) y en el [temario](00-Temario/README.md).

<a id="rg-cambios"></a>
## 9. Cambios

Lo que entra en cada versión, por guía, está en [`CHANGELOG.md`](CHANGELOG.md).
