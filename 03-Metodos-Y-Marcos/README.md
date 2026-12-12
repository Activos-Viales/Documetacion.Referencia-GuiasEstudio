# Métodos y marcos: una arquitectura y dos maneras de construirla

Esta carpeta **resume y remite**. No enseña ningún tema: cada uno tiene una sola sección dueña en su guía, y aquí sólo queda el mapa para ubicarse y las dos tablas de consulta que lo acompañan. Si es la primera vez que leés las guías, empezá por el marco de referencia ([Las tres líneas: A, B y C](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)) y volvé aquí cuando necesites comparar.

## Índice

1. [Las tres líneas](#1-las-tres-líneas)
2. [Clean frente al esquema vista, servicio y DAL](#2-clean-frente-al-esquema-vista-servicio-y-dal)
3. [Tradicional frente a SDD](#3-tradicional-frente-a-sdd)
4. [Qué hay en esta carpeta](#4-qué-hay-en-esta-carpeta)

## 1. Las tres líneas

Las guías enseñan **una arquitectura (A)** y **dos procesos para construirla (B y C)**. Las letras son las del marco de referencia; no son los perfiles de los practicantes ni las porciones del compromiso, que usan las mismas letras para otra cosa ([marco, actores](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)).

```mermaid
flowchart LR
  B["B · Tradicional<br/>del problema a la tarea<br/>(guía 3)"] --> A["A · Clean en .NET<br/>la misma arquitectura<br/>(guía 1)"]
  C["C · SDD con Spec Kit<br/>de una funcionalidad a la spec<br/>(guía 5)"] --> A
  B -. "contraste, no integración" .- C
```

- **A · Clean en .NET.** Es lo que se construye: capas con una regla de dependencia que apunta hacia el dominio, para que la regla del tramo no dependa de la base. La enseña la guía 1, desde [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2), donde la regla de dependencia recibe su nombre. La guía 1 abre con el esquema que el lector probablemente ya conoce, vista, servicio y acceso a datos, y lo compara con Clean en [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9) (sección 2).
- **B · Tradicional.** Es un proceso de equipo: las disciplinas del desarrollo y Scrum, con el descenso que va del problema del organismo a la tarea de cada persona (problema, visión, Product Goal, épica, historia, tarea, backlog, Sprint, incremento, hito). Lo enseña la guía 3, «Desarrollo tradicional: disciplinas, Scrum y del problema a la tarea», de [U-N7.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1) a [U-N7.7](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-7).
- **C · SDD (Spec Kit).** Es el desarrollo guiado por especificaciones tal como lo plantea Spec Kit, la herramienta abierta de GitHub: un desarrollador con su agente de código, por funcionalidad. Parte de una funcionalidad dicha en una frase, no de una historia que baja de un Sprint, y la lleva al código por una cadena de comandos que la persona corre de a uno, revisando cada resultado: constitution (constitución, una vez por proyecto), specify (especificar), clarify (aclarar), plan (planificar), checklist (revisar los requisitos), tasks (tareas), analyze (analizar), implement (implementar) y converge (contrastar y completar). No todos son obligatorios: clarify, checklist y analyze son revisiones optativas ([T-N8.1.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-3)). Lo enseña la guía 5, «SDD (Spec Kit)»: el mapa de piezas en [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0), el método y el ciclo en [U-N8.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1), y cada paso en su capítulo, de [U-N8.2](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) a [U-N8.4](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4).

**Lo que no cambia entre B y C.** El esqueleto de la solución, el entorno, el contrato de la API, la definición de terminado y los datos inventados del caso son los mismos en las dos líneas. B y C difieren en el camino hasta el código, no en lo que se construye.

**Lo que no hay que leer en el dibujo.** B y C se ponen lado a lado para compararlas; ninguna se convierte en la otra ni «baja» a la otra. La guía 5 no depende de la guía 3: arranca de una funcionalidad, y la guía 3 queda como lectura recomendada. Cómo trabaja un equipo entero con SDD no es tema de la guía 5.

## 2. Clean frente al esquema vista, servicio y DAL

**Dónde se enseña.** En la guía 1, el capítulo [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9), «Del esquema vista, servicio y DAL a Clean: problemas, preguntas y clases», que se lee en dos bloques:
- **la apertura,** al principio de la guía: el esquema conocido y su modelo de persistencia ([T-N1.9.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-1)) y las cuatro problemáticas que aparecen al leer el alta de un tramo escrita así ([T-N1.9.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2));
- **el cierre,** después de [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5): las preguntas que ubican cada pieza en su capa ([T-N1.9.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-3)) y la misma historia traducida a clases en los dos esquemas ([T-N1.9.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-4)).

El esquema clásico no es un error: con una aplicación y pocas reglas es una arquitectura legítima. La guía lo compara para mostrar qué cuesta comprobar una regla o agregar una columna en cada uno.

**La tabla de consulta.** [`Historia-Clase-Capa-Pregunta.md`](Historia-Clase-Capa-Pregunta.md) (EJ-N1.18) junta las dos tablas del cierre: historia → clase → capa → pregunta, y la traducción de nombres del alta escrita en el esquema clásico (EJ-N1.17) a la cadena Clean. Su comprobación está al lado, en [`Historia-Clase-Capa-Pregunta.SALIDA.md`](Historia-Clase-Capa-Pregunta.SALIDA.md).

**CON-2 pasa por aquí.** La pregunta de consulta «¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?» llega desde la guía 3 ([U-N7.4](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4)), pasa por el cierre de este capítulo y sigue en [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5). La paráfrasis CON-8, «¿Cómo se identifican las clases?», entra en cambio por su apertura. El recorrido completo de las dos está en [`Preguntas-De-Consulta.md`](../02-Mapa-Conceptual/Preguntas-De-Consulta.md).

## 3. Tradicional frente a SDD

**Dónde se enseña.** En la guía 5, [T-N8.1.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1), «SDD y sus vecinos», que es el tema dueño: qué es SDD y en qué se diferencia del pedido suelto a un agente, de la cascada y de la documentación que se escribe mirando el código. El ciclo de Spec Kit, con sus pasos obligatorios y opcionales, está en [T-N8.1.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-3).

**La tabla de consulta.** [`Tradicional-Frente-A-SDD.md`](Tradicional-Frente-A-SDD.md) (EJ-N8.12) pone las dos líneas lado a lado, eje por eje (punto de partida, qué fija el comportamiento, reglas de siempre, dudas, diseño y tareas, cómo se comprueba, un cambio, lo que C no trae y lo que queda fijo), con el ancla de cada fila en las guías y en Spec Kit. Su comprobación está en [`Tradicional-Frente-A-SDD.SALIDA.md`](Tradicional-Frente-A-SDD.SALIDA.md). La tabla no dice cuál conviene. El criterio lo da [T-N8.0.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3): depende del tamaño del cambio; el trabajo de construcción grande se especifica, y el cambio chico puede quedarse en un issue y un PR.

**El mapa de las piezas.** [`Mapa-De-La-Estructura-SDD.md`](../02-Mapa-Conceptual/Mapa-De-La-Estructura-SDD.md) (EJ-N8.18) dibuja qué piezas hay entre lo que se pide y el código y quién orquesta cada paso; lo enseña [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0).

**La misma funcionalidad hecha de las dos maneras.** La comparación sobre el alta de un tramo es la integración ID-2, `Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md` (EJ-N8.10, A CONSTRUIR).

## 4. Qué hay en esta carpeta

| Archivo | Qué es | Tema dueño |
| --- | --- | --- |
| `README.md` | Este resumen | — |
| [`Historia-Clase-Capa-Pregunta.md`](Historia-Clase-Capa-Pregunta.md) y su `SALIDA.md` | EJ-N1.18: las tablas del cierre de U-N1.9 | [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9) |
| [`Tradicional-Frente-A-SDD.md`](Tradicional-Frente-A-SDD.md) y su `SALIDA.md` | EJ-N8.12: la tabla B ↔ C | [T-N8.1.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1) |

Los términos que esta página usa sin definir (capa, regla de dependencia, funcionalidad, agente de código, spec, artefacto, issue, PR) están en el [glosario común](../Anexos/Glosario.md).
