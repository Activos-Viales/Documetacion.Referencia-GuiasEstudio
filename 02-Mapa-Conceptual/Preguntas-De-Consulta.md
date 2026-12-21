# Preguntas de consulta

Este documento **resume y remite**: no enseña ningún tema. Es la entrada de la ruta RL-5 ([`Rutas-De-Lectura.md`](Rutas-De-Lectura.md), §7): venís con una pregunta concreta y querés llegar a la sección que la responde sin leer una guía entera. Cada pregunta trae su **recorrido**: las secciones que la responden, en orden, y qué te llevás de cada una.

## Índice

1. [Cómo se usa](#1-cómo-se-usa)
2. [El criterio: las preguntas que las guías tienen que responder](#2-el-criterio-las-preguntas-que-las-guías-tienen-que-responder)
3. [CON-1 · ¿Cómo diseño la capa de aplicación?](#3-con-1--cómo-diseño-la-capa-de-aplicación)
4. [CON-2 · ¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?](#4-con-2--cómo-traduzco-el-backlog-funcional-en-clases-c-en-qué-capa-van)
5. [Las candidatas: CON-4 a CON-17](#5-las-candidatas-con-4-a-con-17)
6. [Si tu pregunta no está](#6-si-tu-pregunta-no-está)
7. [Fuentes](#7-fuentes)

## 1. Cómo se usa

- **Buscá tu pregunta,** o la más parecida, y seguí su recorrido en orden: cada paso supone el anterior. Los ids (U-… es un capítulo; T-…, una sección) y la guía de cada uno se explican en [`Rutas-De-Lectura.md`](Rutas-De-Lectura.md), §1.
- **Las preguntas van textuales,** como las hizo quien encargó estas guías. La única que no es textual, CON-8, lo dice.
- **Responder no es nombrar.** Al final del recorrido tenés que poder contestar con algo del caso de estudio: una clase, una tabla, un artefacto. Si en una sección sólo encontrás el término, volvé a su «Qué se necesita»: dice qué leer antes.

## 2. El criterio: las preguntas que las guías tienen que responder

Las guías se piensan como referencia: quien trabaja en el proyecto las consulta «ante un tema que traten». El encargo da como ejemplo el de alguien que necesita un tema puntual:

> «¿Cómo diseño la capa de aplicación? ¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?»

Esas preguntas son el **criterio de aceptación del conjunto**: las guías se dan por terminadas sólo si cada una tiene su recorrido completo, hasta secciones que la responden.

| Id | Pregunta | Recorrido |
| --- | --- | --- |
| CON-1 | «¿Cómo diseño la capa de aplicación?» | §3 |
| CON-2 | «¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?» | §4 |

**No hay CON-3.** «¿En qué capa van?» habla de las clases de la pregunta anterior, así que va con ella, en CON-2, y su número quedó sin usar.

**Dos preguntas cubren poco.** El criterio es necesario, no suficiente. El conjunto se amplía sólo con preguntas reales de tutores y practicantes: no se inventan preguntas.

## 3. CON-1 · ¿Cómo diseño la capa de aplicación?

Está en la guía 1, en [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (Application: caso de uso y prueba). Antes, hace falta saber dónde está esa capa (el paso 1). También pide [U-N1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3) (inversión e inyección) y [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) (la entidad del dominio).

| Paso | Sección | Qué te llevás |
| --- | --- | --- |
| 1 | [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2) Regla de dependencia y Clean | Hacia dónde puede apuntar cada referencia entre capas, y por qué la capa de aplicación no conoce la base de datos |
| 2 | [T-N1.5.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-1) Caso de uso, command, query, handler | Cómo poner lo que el usuario quiere hacer en clases de la capa de aplicación: un *command* con los datos del pedido y un *handler* con los pasos; y qué regla va en el *handler* y cuál en la entidad |
| 3 | [T-N1.5.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2) Repositorio como puerto | Cómo darle al caso de uso lo que necesita de afuera (guardar, buscar, preguntar, confirmar) por interfaces escritas con palabras del caso, sin nombrar la base, y en qué proyecto se declara cada una |

**Al final tenés** el caso de uso del alta de un tramo, `AltaDeTramo`, con su *handler* y sus puertos.

## 4. CON-2 · ¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?

Cruza tres guías: de la historia a las tareas, en la 3; de las tareas a las clases y sus capas, en la 1; y de las clases a sus pruebas, en la 2.

| Paso | Sección | Qué te llevás |
| --- | --- | --- |
| 1 | [U-N7.4](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4) De la historia a la tarea técnica: [T-N7.4.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-4-2) Tarea técnica y [T-N7.4.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-4-3) Porción vertical (guía 3) | Cómo partir una historia en tareas técnicas, una por capa, y por qué una persona lleva la funcionalidad de punta a punta |
| 2 | [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2) ([T-N1.2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)) Regla de dependencia (guía 1) | Por qué cada capa ve sólo hacia adentro |
| 3 | [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) Domain: lo que es verdad del tramo, y [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) ([T-N1.5.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-1)) | La entidad con sus reglas en el dominio y el caso de uso en la capa de aplicación |
| 4 | [T-N1.9.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-3) Las preguntas que ubican cada pieza; si no leíste la apertura del capítulo, antes [T-N1.9.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-1) y [T-N1.9.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2) | Seis preguntas fijas que dicen en qué capa va una clase, preguntándole por qué motivo cambiaría |
| 5 | [T-N1.9.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-4) Del backlog a las clases: el alta del tramo en los dos esquemas | La respuesta directa: una historia del backlog llevada a sus clases C#, cada una en su capa |
| 6 | [U-N1.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) Estructura física | En qué proyecto queda cada clase |
| 7 | [T-N5.1.4](../Guias/02-Pruebas/Pruebas.md#t-n5-1-4) La prueba depende de la capa (guía 2) | Qué prueba lleva cada clase, según la capa donde vive su regla |

**Con SDD:** [U-N8.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3) Del plan al código sobre Clean (guía 5). El plan y las tareas que sigue el agente de código ordenan el mismo trabajo por capa, sobre el esqueleto de la guía 1.

**Para tener a mano:** [`Historia-Clase-Capa-Pregunta.md`](../03-Metodos-Y-Marcos/Historia-Clase-Capa-Pregunta.md), la tabla historia → clase → capa → pregunta del alta de un tramo, en los dos esquemas.

## 5. Las candidatas: CON-4 a CON-17

Se responden igual, con el mismo instrumento, pero no forman parte del criterio de aceptación. Las cuatro primeras llegan juntas, en una misma frase sobre el [mapa-simple](Mapa-Simple.md):

> «En el mapa-simple está claro el ciclo de desarrollo del software. Ahora, ¿qué cambia con el uso de spec? ¿Cómo son los pasos? ¿Qué preguntas me hago para identificar qué paso debo aplicar? ¿Cómo construyo los agentes?»

| Id | Pregunta | Recorrido |
| --- | --- | --- |
| CON-4 | «¿qué cambia con el uso de spec?» | [T-N8.0.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-1) → [T-N8.1.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1) (guía 5) |
| CON-5 | «¿Cómo son los pasos?» | [T-N8.1.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-3) (guía 5) |
| CON-6 | «¿Qué preguntas me hago para identificar qué paso debo aplicar?» | [T-N8.0.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3) (guía 5) |
| CON-7 | «¿Cómo construyo los agentes?» | [U-N11.2](../Guias/04-Agentes/Agentes.md#u-n11-2) y [U-N11.3](../Guias/04-Agentes/Agentes.md#u-n11-3) (guía 4); desde la guía 5, [T-N8.0.5](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-5) remite |
| CON-8 | PARÁFRASIS: «¿Cómo se identifican las clases?» | [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9) (apertura) → [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) → [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) → U-N1.9 (cierre) (guía 1) |
| CON-9 | «¿Dónde guardo los vectores?» | [T-N12.4.4](../Guias/06-Capa-IA/Capa-IA.md#t-n12-4-4) (guía 6) |
| CON-10 | «La búsqueda no encuentra un código» | si el código es un dato, [T-N12.4.1](../Guias/06-Capa-IA/Capa-IA.md#t-n12-4-1); si está dentro de un texto, [T-N12.4.5](../Guias/06-Capa-IA/Capa-IA.md#t-n12-4-5) (guía 6) |
| CON-11 | «migraciones para cuando hay cambios de esquemas desde la clase primero y despues base - y que pasa cuando hay base primero y despues clase» | [T-N2.8.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-4) → [T-N2.8.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-5) (guía 1) |
| CON-12 | «como llamos [llamamos] los procedimientos almacenados desde EF» | [T-N2.7.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-6) (guía 1) |
| CON-13 | «¿Hay otra manera de especificar con agentes, además de Spec Kit?» | [T-N15.3.1](../Guias/Complemento-CDD/Complemento-CDD.md#t-n15-3-1) (complemento de CDD, consulta opcional) |
| CON-14 | «¿Qué es un corpus de requisitos y qué es una parcela?» | [T-N15.2.1](../Guias/Complemento-CDD/Complemento-CDD.md#t-n15-2-1) (complemento de CDD, consulta opcional) |
| CON-15 | «¿Cómo llega a la base una página que corre en el navegador?» | [T-N4.1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-3) (guía 1, consulta complementaria); para trabajar sin conexión, [T-N13.6.1](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1) (guía 7) |
| CON-16 | «¿Cómo empiezo con un sistema que hizo otro grupo?» | [T-N7.8.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-2) → [T-N1.7.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-4) → [T-N7.8.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-3) (guías 3 y 1); para el recorrido entero, la RL-8 de [`Rutas-De-Lectura.md`](Rutas-De-Lectura.md#10-rl-8--recibo-un-sistema-hecho) |
| CON-17 | «¿Qué le dejo al grupo que sigue?» | [T-N7.8.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-1) → `Plantilla-Traspaso.md` → EJ-N7.14 (guía 3) |

CON-9 y CON-10 no llegan con esa frase: las suma la guía 6, con sus temas de embeddings y búsqueda. CON-11 y CON-12 tampoco: llegan juntas, en un mismo pedido sobre EF Core, y las suma la guía 1. Van recortadas de ese pedido, con su ortografía; el corchete de CON-12 completa la palabra. CON-13 y CON-14 no son textuales: las suma el complemento de CDD, con las preguntas que identifican sus temas, para quien quiera comparar maneras de especificar. CON-16 la suma la guía 3, con su capítulo del traspaso, para quien continúa un sistema que construyó otro grupo; CON-17, la arista opuesta, para quien lo entrega.

### CON-4 · «¿qué cambia con el uso de spec?»

1. [T-N8.0.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-1) **De una funcionalidad a la spec.** La entrada: qué se escribe antes del código cuando una funcionalidad se construye con SDD, en qué orden y quién lo escribe.
2. [T-N8.1.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1) **SDD y sus vecinos,** la sección dueña. Qué es una spec y qué es SDD, y en qué se diferencia del pedido suelto a un agente, de la cascada y de la documentación escrita después del código. Trae la línea tradicional frente a SDD, lado a lado.

Antes pide [T-N11.2.1](../Guias/04-Agentes/Agentes.md#t-n11-2-1) (guía 4): qué es un agente de código.

**Para tener a mano:** [`Tradicional-Frente-A-SDD.md`](../03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md), la tabla de las dos líneas.

### CON-5 · «¿Cómo son los pasos?»

[T-N8.1.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-3) **El ciclo estándar.** El orden en que Spec Kit produce los artefactos de una funcionalidad, qué pasos son obligatorios y cuáles opcionales, qué se hace una vez por proyecto y qué se repite, y por dónde vuelve el trabajo. «Estándar», ahí, es el ciclo que documenta Spec Kit, la herramienta que sigue la guía, no una norma. Antes pide [T-N8.1.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1) y el mapa de piezas de [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0).

### CON-6 · «¿Qué preguntas me hago para identificar qué paso debo aplicar?»

[T-N8.0.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3) **Ubicarse: qué paso aplico.** Dos preguntas, en orden: si el cambio pasa por el ciclo, y si pasa, en qué paso estás, mirando sólo los artefactos que hay en el repositorio. Antes pide la tabla del ciclo de [T-N8.0.4](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-4).

**Para tener a mano:** [`Mapa-De-La-Estructura-SDD.md`](Mapa-De-La-Estructura-SDD.md#4-ubicarse-qué-paso-aplico), §4, la misma tabla resumida.

### CON-7 · «¿Cómo construyo los agentes?»

1. [U-N11.2](../Guias/04-Agentes/Agentes.md#u-n11-2) **Agente, subagente y orquestación** (guía 4). Quién decide el paso siguiente, el código o el modelo, y cuándo conviene pasarle una parte del trabajo a otro agente con su propio contexto. La construcción está en [T-N11.2.2](../Guias/04-Agentes/Agentes.md#t-n11-2-2): te llevás el agente definido, escrito una vez en un archivo para que esté en cada sesión.
2. [U-N11.3](../Guias/04-Agentes/Agentes.md#u-n11-3) **Skills y memoria.** Dónde se escribe, una sola vez, lo que el agente tiene que seguir o saber: el procedimiento, en una skill; lo que vale en todas las sesiones, en el archivo de memoria del proyecto. Te llevás un `SKILL.md` que pasa el verificador de la sección y el `CLAUDE.md` del repositorio.

Antes pide [U-N11.1](../Guias/04-Agentes/Agentes.md#u-n11-1). Quien llega desde la guía 5 encuentra la remisión en [T-N8.0.5](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-5), que ubica al agente, las skills y la memoria entre las piezas de SDD.

### CON-8 · PARÁFRASIS: «¿Cómo se identifican las clases?»

No es una pregunta textual: el encargo lo describe como tema, «cómo se identifica la capa de aplicación, cómo se identifican las clases», junto con un comparativo con el esquema vista, servicio y DAL.

1. [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9) **Del esquema vista, servicio y DAL a Clean,** la apertura del comparativo ([T-N1.9.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-1) y [T-N1.9.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2)). Lee el alta de un tramo escrita en el esquema clásico y marca dónde duele.
2. [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) **Domain: lo que es verdad del tramo.** Qué clases van en el dominio: la entidad y las reglas que valen siempre.
3. [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) **Application: caso de uso y prueba.** Qué clases van en la capa de aplicación: el caso de uso y sus puertos.
4. **El cierre del comparativo** ([T-N1.9.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-3) y [T-N1.9.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-4)). Las preguntas que ubican cada clase, aplicadas al alta del tramo. Se lee después de U-N1.4 y U-N1.5, porque las usa.

### CON-9 · «¿Dónde guardo los vectores?»

[T-N12.4.4](../Guias/06-Capa-IA/Capa-IA.md#t-n12-4-4) **Dos modelos y un almacén** (guía 6), la sección dueña. Dónde viven los vectores entre una pregunta y la siguiente: en la memoria del proceso, con código propio que los recalcula al arrancar, o en un almacén que los conserva, al que la aplicación llega por `Microsoft.Extensions.VectorData` y el conector de esa base. Se elige con los cinco criterios del registro de decisión del almacén vectorial (ADR-05): origen, tamaño, instancias, búsqueda híbrida y permisos. Antes pide [T-N12.4.3](../Guias/06-Capa-IA/Capa-IA.md#t-n12-4-3): qué es un fragmento y cómo se convierte en un vector.

### CON-10 · «La búsqueda no encuentra un código»

Se bifurca según dónde está el código.

1. **Si el código es un dato,** como el tramo RN99990020: [T-N12.4.1](../Guias/06-Capa-IA/Capa-IA.md#t-n12-4-1) **El dato exacto se consulta** (guía 6). Contar o listar por un código no es buscar: lo calcula un caso de uso, y la recuperación no interviene.
2. **Si está dentro de un texto,** como «FL-3» en el manual: [T-N12.4.5](../Guias/06-Capa-IA/Capa-IA.md#t-n12-4-5) **Búsqueda híbrida con RRF** (guía 6). La búsqueda por significado puede no distinguir dos fragmentos que sólo difieren en un código; la búsqueda por términos lo encuentra, y la fusión por puesto junta las dos listas.

### CON-11 · «migraciones para cuando hay cambios de esquemas desde la clase primero y despues base - y que pasa cuando hay base primero y despues clase»

Se recorre en dos pasos.

1. [T-N2.8.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-4) **Tres estrategias para el esquema** (guía 1), la sección dueña. Primero se decide quién manda en el esquema, la clase o la base. Si manda la clase, el cambio va por una migración ([U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3)); si manda la base, el cambio se hace en la base y el código la sigue, con el *scaffold* regenerado o a mano. La tercera: la base se lee una vez y desde ahí manda la clase; Model First, la del diseñador de EF6, se nombra como antecedente.
2. [T-N2.8.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-5) **De una base existente a migraciones: la línea base** (guía 1). Cómo se pasa una base que ya tiene datos de la base primero a la clase primero sin recrearla: la primera migración se anota en la base sin correrla, y una base nueva tiene que salir igual.

### CON-12 · «como llamos [llamamos] los procedimientos almacenados desde EF»

[T-N2.7.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-6) **SQL propio desde EF Core: consultas, funciones y procedimientos** (guía 1), la sección dueña. En PostgreSQL, un procedimiento se llama con `ExecuteSql($"CALL …")`, y entra en la transacción del contexto si se la abre antes de guardar; lo que devuelve filas es una función, que se lee con `FromSql` o `SqlQuery<T>`, y una función escalar se mapea con `HasDbFunction` para usarla en LINQ. Cada `{…}` viaja como un parámetro, no como texto. Antes pide [T-N2.1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-3): la unidad de trabajo. Quien venga de SQL Server encuentra la diferencia en un recuadro del mismo tema. El procedimiento del ejemplo se escribe en [T-N2.9.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-9-3) (opcional).

### CON-13 · «¿Hay otra manera de especificar con agentes, además de Spec Kit?»

[T-N15.3.1](../Guias/Complemento-CDD/Complemento-CDD.md#t-n15-3-1) **Un mismo pedido, cuatro maneras,** en el complemento de CDD, que es una consulta opcional: la guía 5 sigue siendo la que enseña a especificar. El mismo pedido vial, «no registrar dos veces el mismo bache», especificado con el tradicional, con SDD (Spec Kit), con SDD ágil y con CDD; la tabla comparativa viene en la sección siguiente del complemento.

### CON-14 · «¿Qué es un corpus de requisitos y qué es una parcela?»

[T-N15.2.1](../Guias/Complemento-CDD/Complemento-CDD.md#t-n15-2-1) **Las palabras de CDD,** la sección dueña: el corpus es todo lo especificado del producto, una pieza por archivo y con versión, y la parcela es el recorte que cabe en un sprint y declara qué lee y qué modifica. Ahí también están las decisiones K0 a K3.

### CON-15 · «¿Cómo llega a la base una página que corre en el navegador?»

[T-N4.1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-3) **Interactive Server frente a WebAssembly: dónde corre el código y cómo llega a los datos** (guía 1), la sección dueña. Una página en modo Interactive WebAssembly corre en el navegador, que no la deja conectarse directo a una base: le pide los datos a una API del servidor, y es la API la que usa EF Core. En Interactive Server el C# corre en el servidor y puede usar EF Core directo, con una fábrica de contextos; en Auto, una interfaz con dos implementaciones tapa la diferencia. El panel del caso pasa por la API en cualquier modo. Antes pide [T-N4.1.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-1): el modo y el circuito. Si la pregunta es trabajar sin señal, no es una página web: es la app de la guía 7, con base local ([T-N13.6.1](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)).

### CON-16 · «¿Cómo empiezo con un sistema que hizo otro grupo?»

[T-N7.8.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-2) **Recibir: levantar desde la etiqueta y verificar antes de cambiar** (guía 3), la sección dueña. Primero se lee el `TRASPASO.md` que dejó el grupo anterior, dentro de la etiqueta que entregó; después se levanta el sistema desde esa etiqueta, como dice el traspaso, y cada afirmación se marca como verificada o no, antes de cambiar una línea. Las decisiones heredadas se leen con [T-N1.7.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-4) (guía 1): se siguen mientras sus señales de «Deja de valer si» no se cumplan, o se reemplazan con un ADR nuevo. Lo que quedó sin hacer se ordena como trabajo propio con [T-N7.8.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-3). Qué lleva cada parte del traspaso, en [T-N7.8.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-1); el recorrido completo, en la RL-8.

### CON-17 · «¿Qué le dejo al grupo que sigue?»

[T-N7.8.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-1) **Qué lleva el informe de traspaso y cómo se llena** (guía 3), la sección dueña. El grupo que se va llena un `TRASPASO.md` con siete partes: el estado de cada incremento con su etiqueta y sus pruebas, las decisiones con su ADR, lo que queda por construir, cómo se levanta desde cero, los issues con dueño saliente y entrante, quién toma cada perfil y dónde están las claves, sin escribirlas. Se copia de `Plantilla-Traspaso.md` (guía 3) y se compara con el ejemplo lleno, EJ-N7.14, sobre `id1-i5`, que declara sus defectos en vez de esconderlos.

## 6. Si tu pregunta no está

- **Desde dónde estás:** [`Estoy-Aca-Que-Aplico.md`](Estoy-Aca-Que-Aplico.md) lleva de un escenario, un contexto o un artefacto a la guía que aplica.
- **Desde un término:** el [glosario](../Anexos/Glosario.md) lleva cada término a la sección que lo define.
- **Para estudiar una guía entera:** [`Rutas-De-Lectura.md`](Rutas-De-Lectura.md).

## 7. Fuentes

- **Las preguntas:** textuales del encargo de estas guías, salvo CON-8, que lo dice; CON-13 y CON-14, que salen del complemento de CDD, y CON-15, que sale de la pregunta de T-N4.1.3. El encargo no está publicado.
- **Las guías de este repositorio:** cada recorrido remite a sus capítulos y secciones por id.
