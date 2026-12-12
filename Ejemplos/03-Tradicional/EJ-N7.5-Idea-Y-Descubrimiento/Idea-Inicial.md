# Idea inicial del caso: la red vial y su inventario

> **Para qué sirve este documento.** Es el punto de partida del proyecto del caso de estudio. Un equipo lo lee para descubrir qué hay que construir, y de ahí saca sus historias y su backlog. Dice **qué** necesita el organismo; el **cómo** lo decide el equipo después.
>
> **Los datos son inventados (ILUSTRATIVO).** Este documento lo redacta el ejemplo EJ-N7.5 desde el caso de estudio dado (`01-Marco-De-Referencia/Caso-De-Estudio.md`, secciones 1 y 3). No es un documento del organismo.

| Pregunta del equipo | Dónde se responde |
| --- | --- |
| ¿Qué problema queremos resolver? | [1. El problema](#1-el-problema) |
| ¿Quiénes participan? | [2. Quiénes participan](#2-quiénes-participan) |
| ¿Qué producto imaginamos? | [3. El producto que imaginamos](#3-el-producto-que-imaginamos) |
| ¿Qué necesita cada usuario? | [4. Lo que pide cada usuario](#4-lo-que-pide-cada-usuario) |
| ¿Qué no sabemos todavía? | [5. Lo que la idea no dice](#5-lo-que-la-idea-no-dice) |

## 1. El problema

Un organismo vial tiene que registrar su red, es decir, sus zonas, sus rutas y los tramos de cada ruta, y también los elementos que cuelgan de cada tramo, empezando por los bacheos. Unas personas sólo consultan esos datos y otras los cargan. El organismo necesita saber siempre quién cargó cada dato y cuándo.

Hoy el organismo trabaja con un sistema que quiere reemplazar por uno propio, que pueda mantener sin depender de un proveedor.

## 2. Quiénes participan

| Quién | Qué hace con los datos |
| --- | --- |
| Persona de consulta | Lee la red y el inventario. No cambia nada |
| Persona de carga | Da de alta y corrige tramos y bacheos |
| El organismo | Quiere datos confiables y saber quién cargó qué |
| Quien evalúa el trabajo (tutor) | Comprueba que el sistema funciona en una computadora que nunca lo tuvo |

## 3. El producto que imaginamos

Un sistema web donde quien carga registra cada tramo con su superficie y cada bacheo sobre su tramo, y donde quien consulta ve todo sin poder cambiarlo. Cada dato queda con su autor y su fecha.

## 4. Lo que pide cada usuario

Son pedidos sueltos, tal como aparecen en una primera charla. Todavía no son historias.

**Persona de consulta**
- Quiero ver las zonas y las rutas.
- Quiero ver los tramos de una ruta.

**Persona de carga**
- Quiero cargar los tramos de cada ruta.
- Quiero corregir un tramo mal cargado.
- Quiero cargar los bacheos que se encuentran en un tramo.
- Quiero marcar un bacheo como reparado.
- Quiero borrar un tramo cargado por error.
- Quiero ver los tramos dibujados en un mapa.

**El organismo**
- Quiero que quien sólo consulta no pueda cambiar nada.
- Quiero saber quién cargó cada dato y cuándo.
- Quiero que el sistema sea rápido.

**Quien evalúa**
- Quiero ver el sistema andando en otra computadora.

## 5. Lo que la idea no dice

Son las preguntas que el equipo lleva a la primera entrevista con el organismo.

1. ¿Cómo se arma el código de un tramo? ¿Hay una regla de codificación?
2. ¿Qué datos de un tramo y de un bacheo son la información básica, la que se consulta todo el tiempo?
3. ¿De dónde salen las zonas y las rutas: se cargan una vez al empezar o las carga alguien en el sistema?
4. ¿Qué tipos de superficie existen? ¿Y qué estados puede tener un bacheo?
5. ¿Qué pasa con un dato que alguien corrige? ¿Se guarda quién lo cambió?

## 6. De los pedidos a las historias

Un pedido de la sección 4 no se copia como historia. El equipo lo pregunta en la entrevista, lo acota y le suma criterios que un compañero pueda comprobar. Esta tabla muestra adónde llegó cada pedido en el caso de estudio dado.

| Pedido | Adónde llegó | Qué le faltaba al pedido |
| --- | --- | --- |
| Ver las zonas y las rutas | HC-1 · Consultar zonas y rutas | Que zonas y rutas son de sólo lectura para todos |
| Ver los tramos de una ruta | HC-3 · Consultar un tramo y los tramos de una ruta | Qué datos muestra la consulta y qué pasa si el tramo no existe |
| Cargar los tramos de cada ruta | HC-2 · Dar de alta un tramo con su superficie | La superficie, las progresivas, el formato del código y los rechazos |
| Corregir un tramo mal cargado | HC-4 · Modificar un tramo | Qué se puede corregir: la superficie y las progresivas, no el código ni la ruta |
| Cargar los bacheos de un tramo | HC-5 · Dar de alta un bacheo sobre un tramo | La progresiva dentro del tramo y el área mayor que cero |
| Marcar un bacheo como reparado | HC-6 · Modificar un bacheo | Que un bacheo ya reparado no se vuelve a marcar |
| Que quien consulta no cambie nada | HC-7 · Quien consulta ve todo y no modifica | Que la negativa vale también llamando a la API, no sólo en el panel |
| Saber quién cargó cada dato y cuándo | HC-8 · Fecha y autor sin suplantación | Que nadie pueda registrar a nombre de otro |
| Ver el sistema en otra computadora | HC-9 · Levantar el sistema desde cero en otra computadora | Que se levante sólo con contenedores y sin pasos a mano |
| Borrar un tramo cargado por error | Ninguna historia en esta versión | La baja es de los Bloques 1 y 2 |
| Ver los tramos en un mapa | Ninguna historia en esta versión | La geometría y el mapa son del Bloque 1 |
| Que el sistema sea rápido | No es una historia | Es una métrica de calidad del plan de incrementos, con su medida |

Las respuestas a las preguntas de la sección 5 también están en el caso: la regla del código que fija el caso, en el diccionario de datos (el organismo puede fijar otra); la superficie y los estados, en el catálogo, con valores ILUSTRATIVOS; las zonas y rutas de sólo lectura, en HC-1; el autor de la última modificación, en HC-8.
