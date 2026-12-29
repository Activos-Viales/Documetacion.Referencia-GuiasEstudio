# La primera entrevista: cómo prepararla y conducirla

Un resumen de consulta para cualquier equipo que empieza un sistema escuchando a quien lo pide. Explica el método y lo aplica a la PPS del caso de estas guías: el módulo de red vial e inventario del sistema de gestión de la conservación vial. Lo que es método vale para cualquier proyecto; lo que es de la PPS sale del Plan de Trabajo de la práctica y lo dice.

## Índice

1. [Para qué sirve](#1-para-qué-sirve)
2. [Palabras que usa](#2-palabras-que-usa)
3. [Lo que ya está decidido antes de entrar](#3-lo-que-ya-está-decidido-antes-de-entrar)
4. [Qué es la primera reunión](#4-qué-es-la-primera-reunión)
5. [Qué llevan preparado](#5-qué-llevan-preparado)
6. [El guion: las diez partes de la hoja de entrevista](#6-el-guion-las-diez-partes-de-la-hoja-de-entrevista)
7. [Los insumos para confirmar](#7-los-insumos-para-confirmar)
8. [Cómo se reparten tres personas](#8-cómo-se-reparten-tres-personas)
9. [Después de la reunión, el mismo día](#9-después-de-la-reunión-el-mismo-día)
10. [Fuentes](#10-fuentes)

## 1. Para qué sirve

Para no llegar a la primera reunión con las manos vacías ni salir de ella con una pantalla imaginada. La primera entrevista no diseña nada: busca tres cosas.

- **Para qué** quieren el sistema, que no es lo mismo que el sistema que piden.
- **Quiénes más** tienen algo en juego: quien carga, quien consulta, quien mantiene los equipos.
- **Qué se hace hoy:** el proceso, los papeles y las palabras con que se trabaja.

Lo que no se sabe no se supone: se anota como pregunta y se pregunta después. El fondo teórico, el análisis de negocio, está en la guía 3, [T-N7.1.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-1-1).

## 2. Palabras que usa

| Palabra | Qué significa en este resumen |
|---|---|
| Relevamiento funcional | Conocer cómo trabaja hoy la organización: su proceso, sus papeles y sus datos. Es la tarea 1 del Plan de Trabajo. No es el relevamiento de campo, el de la cuadrilla que recorre tramos, que define el [marco](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario) |
| Interesado (*stakeholder*) | Toda persona que tiene algo en juego en el sistema: lo paga, lo usa, recibe lo que produce o lo mantiene andando |
| La carpeta del análisis | Las hojas que deja el análisis, cada una con número y fecha. En el repositorio es la carpeta `docs/analisis/`, y cada hoja es un archivo Markdown |
| Hoja de entrevista (el anotador) | Una hoja por entrevista, con diez partes fijas. Lo que la persona dice va textual y entre comillas; lo que no dijo se anota como pregunta |
| Pregunta abierta | Algo que no se sabe y hay que preguntar. Lleva número (P1, P2…) y vive hasta que alguien la responde |
| Insumo | Algo que el organismo o la facultad tiene que entregar o confirmar para que la práctica avance: un archivo, un acceso, una regla, un dato |
| Minuta de arranque | El primer entregable de la tarea 1 del Plan: lo que se habló en la reunión de arranque y qué insumos quedaron confirmados |
| Tutor de la entidad | Quien representa al organismo en la práctica. Aprueba lo que arman los practicantes |
| Tutor de la facultad | El docente que supervisa la práctica. El Plan le pide que revise el guion de las entrevistas |
| SAER | El sistema que el organismo usa hoy y quiere reemplazar. El Plan deja pendiente el desarrollo de la sigla |
| QGIS | Un sistema de información geográfica libre, que algunas áreas del organismo ya usan para dibujar tramos |
| KMZ | Un archivo con líneas dibujadas sobre el mapa. Los dos que entregó el organismo salen del SAER |

## 3. Lo que ya está decidido antes de entrar

En un proyecto cualquiera, la primera reunión empieza casi de cero. En la PPS no: el Plan de Trabajo ya trae decisiones del organismo, tomadas por escrito. No se vuelven a discutir en la entrevista; se confirman y se construye sobre ellas.

- **El sistema:** web, propio, de código abierto y documentado, para reemplazar al SAER, que el organismo describe como «viejo, sin actualización, riesgo de obsolescencia». Con el tiempo tiene que relevar la red, evaluar su estado, priorizar y armar un plan anual.
- **Lo que hace la práctica:** sólo la primera etapa, el módulo de red vial e inventario. Con el mínimo de horas, lo comprometido es esto:
  - zonas y rutas cargadas;
  - el tramo con su tipo de superficie;
  - el primer tipo de elemento, el bacheo o daño de pavimento;
  - quién cargó cada dato y cuándo, por la vía de la aplicación;
  - el sistema en contenedores, su documentación y el informe de traspaso;
  - el estudio de factibilidad del trabajo con la geometría, sin la prueba exploratoria.
- **La geometría:** se dibuja en QGIS o llega en archivos KMZ. No se programa dibujo en el mapa web.
- **Los seis tipos de elemento, en este orden:** bacheo o daño de pavimento, señal horizontal, señal vertical, banquina, alcantarilla y defensa.
- **Quién aprueba:** todo lo que armen los practicantes lo aprueba el tutor de la entidad.

## 4. Qué es la primera reunión

El Plan la llama **reunión de arranque** (tarea 1). Sirve para conocer el problema, los niveles de usuario, el flujo de trabajo y los insumos disponibles. De ella salen dos cosas: la **minuta de arranque**, con los insumos confirmados, y el **registro de la entrevista**.

El Plan nombra por separado la reunión de arranque y la primera entrevista. Hacer la primera entrevista en esa misma reunión es una propuesta de este resumen: conviene preguntarlo a los tutores al pedir la reunión.

El Plan pide además dos reglas:

- **Quién la conduce:** un practicante, con el tutor de la facultad o el de la entidad presente. Las entrevistas siguientes las hacen los practicantes solos.
- **El guion:** lo revisa el tutor de la facultad. El Plan pide esa revisión antes de la primera entrevista. Como propuesta: mandárselo por escrito un par de días antes y anotar la fecha.

## 5. Qué llevan preparado

Cada documento sale de un formulario. Los formularios en blanco, con ejemplos llenos, están en el [Anexo D del análisis de arquitectura .NET](https://github.com/hdcm-dev/Lab-Documentos/blob/main/Guides/Dot-NET-Arquitectura-Guide/Analisis-Arquitectura-Dot-NET-General-Servicios/Anexo-D-Formularios-Y-Repositorio.md), que es de donde sale este método; los códigos F0 a F7 son los de ese anexo.

| Documento | Qué lleva | Formulario | Archivo en el repositorio |
|---|---|---|---|
| Portada del proyecto | Qué es, para quién, en qué estado está («análisis, paso 1») y por dónde empezar a leer | F0 | `README.md` |
| Carátula | El pedido con las palabras del organismo, quién lo hizo y cuándo | F2 | `docs/analisis/00-caratula.md` |
| Índice | Cada hoja de la carpeta, con su número y su fecha | F2 | `docs/analisis/00-indice.md` |
| Lista para antes de salir | Si está todo listo: día, hora, con quién, la carpeta abierta y las preguntas escritas | F1 | `docs/analisis/01-escuchar/preparar.md` |
| Pedido de la reunión | Para qué, cuánto tiempo, dónde, la ayuda que se pide y la respuesta | F3 | en `preparar.md` |
| Guion de la entrevista | Las preguntas de la sección 6, sobre la hoja de entrevista en blanco | F4 | `docs/analisis/01-escuchar/guion-E01.md` |
| Lista de insumos a confirmar | La tabla de la sección 7 | — | en `preparar.md` |

En la PPS, la carátula lleva el pedido con las palabras del organismo: un «sistema web propio, accesible desde cualquier máquina, de código abierto y documentado, que releve la red, evalúe su estado, la priorice con un motor propio y arme un plan anual básico».

El pedido de la reunión, para adaptar:

```text
Asunto: Reunión para entender lo que necesitan

Buenos días. Somos los practicantes del equipo de desarrollo. Para entender bien lo que
necesitan del sistema de gestión de la conservación vial, le proponemos una primera reunión
de una hora con usted, esta semana. Le vamos a preguntar para qué quieren el sistema y
quiénes más trabajan con lo que se va a construir. Si puede, le pedimos ayuda para coordinar
charlas cortas, de media hora, con esas personas.
¿Le queda bien el martes o el jueves a la mañana?
```

## 6. El guion: las diez partes de la hoja de entrevista

La hoja de entrevista tiene diez partes, y el guion pregunta por cada una. Las preguntas de la tercera columna son las de la PPS; en otro proyecto se cambian por las de su tema.

| Parte | Qué se busca | Preguntas de la PPS |
|---|---|---|
| 1. Qué hace hoy | El proceso actual, con sus actores | ¿Cómo inventarían hoy la red? ¿Quién releva, con qué planillas y dónde se carga? ¿Cómo se dibuja un tramo: en QGIS o en Google Earth, y con qué fuente? |
| 2. Qué pide | El pedido, con sus palabras | Que lo cuente él, aunque ya esté en el Plan |
| 3. Para qué | La necesidad detrás del pedido | ¿Qué deciden con el inventario? ¿Cómo se darían cuenta de que el módulo salió bien? |
| 4. Palabras del negocio | El vocabulario, para el glosario | Que defina cada palabra que use: zona, ruta, tramo, progresiva, elemento, bacheo, banquina, defensa… El glosario es un entregable de la tarea 1 |
| 5. Reglas | Lo que se cumple siempre | ¿Hay una regla para codificar los tramos? ¿Quién puede corregir qué? |
| 6. Cantidades y tiempos | Los números | ¿Cuántas rutas, tramos y kilómetros? ¿Cada cuánto se releva? Si no da cifras, queda como pregunta abierta |
| 7. Ejemplos | Un caso real | Recorrer con él un tramo de uno de los dos KMZ que entregó |
| 8. Lo que no entra | El límite | Confirmar lo que el Plan dejó afuera: la vinculación con HDM-4 y la certificación de obra |
| 9. Quién más | Los otros interesados | ¿Quién carga los datos, qué técnico usa QGIS y quién consulta? El Plan pide entrevistar al menos uno por perfil. ¿Quién mantiene el SAER y los servidores? Casi nadie lo nombra, y su interés pesa en el diseño |
| 10. Preguntas abiertas | Lo que quedó sin responder | Cada una con su número: P1, P2… |

Para abrir sirve algo así: «No venimos con una solución: queremos entender cómo trabajan y qué necesitan. ¿Le molesta que tomemos nota?». Para cerrar: «¿Nos puede pasar una copia de las planillas, formularios o informes que usan hoy?». Lo que se pida entra al inventario de documentos aunque todavía no haya llegado.

## 7. Los insumos para confirmar

El Plan de Trabajo tiene un anexo, el H, con todo lo que el organismo y la facultad tienen que aportar, y cuándo. Estas son las principales filas que caen al empezar, en las primeras horas o en el primer encuentro: conviene llevarlas impresas y tildarlas en la reunión.

| Fila del anexo H | Qué confirmar |
|---|---|
| 4 | Las planillas y notas con la lista de elementos que releva el organismo, que prometió entregar al empezar |
| 5 | La regla de codificación de los tramos, si existe |
| 6 y 7 | El acceso de consulta al SAER, o una exportación y una demostración guiada, y el análisis comparativo con el SAER |
| 8 y 42 | Los dos archivos KMZ, que ya llegaron, y el sistema de referencia de coordenadas que se usa en QGIS |
| 9 | Los catálogos vigentes: tipos de superficie, clasificación de ruta y condiciones |
| 10 | Los usuarios clave para las entrevistas |
| 34 | Si autoriza a versionar datos reales; si no, el repositorio lleva sólo datos de prueba |
| 39 | Con qué capas cruza su red y de dónde las toma, y quiénes usan QGIS, para qué y con qué soltura (en las horas 1 a 16) |
| 40 | Qué es información básica y de consulta rápida: la ficha del tramo ya está aprobada, falta la del elemento y la del listado |
| 41 | Dónde guarda los resultados de sus análisis en QGIS: en archivos fuera del sistema o en la misma base |
| 44 | La revisión de tres puntos de sus especificaciones técnicas, prevista antes del primer encuentro |

## 8. Cómo se reparten tres personas

El Plan sólo dice que la primera entrevista la conduce un practicante. Este reparto es una propuesta, para cuando los tres empiezan juntos: el Plan deja abierto si lo hacen.

- **A conduce.** Hace las preguntas y, al principio, es la única voz: tres personas preguntando a la vez se parecen a un interrogatorio.
- **B anota textual.** Lo que dice va entre comillas; lo que no dijo no se completa y se anota como pregunta.
- **C tilda los insumos.** Anota las personas y los puestos que se nombran, los papeles que se piden y las preguntas que quedan abiertas, y cuida el tiempo.

Al salir, los tres juntos pasan en limpio una sola hoja de entrevista, el mismo día.

## 9. Después de la reunión, el mismo día

| Hoja | Qué lleva | Formulario | Archivo |
|---|---|---|---|
| Minuta de arranque | Lo que se habló y los insumos confirmados (la tabla de la sección 7, tildada) | — | `docs/analisis/01-escuchar/minuta-de-arranque.md` |
| Entrevista 1 | Las diez partes, con las palabras textuales | F4 | `docs/analisis/01-escuchar/E01-tutor-de-la-entidad.md` |
| Mapa de interesados, versión 1 | Cada interesado por puesto, con qué le importa, su interés, su poder y si ya se lo escuchó | F5 | `docs/analisis/interesados.md` |
| Inventario de documentos | Cada papel recibido o pedido, con quién lo dio y cuándo, y dónde está | F6 | `docs/analisis/documentos.md` |
| Preguntas abiertas | P1, P2…, cada una con su origen | F7 | `docs/analisis/preguntas-abiertas.md` |

Y se actualiza el índice. Una regla que no se negocia: los papeles con datos de personas no entran al repositorio; van a una carpeta aparte, con acceso restringido, y en el inventario queda la fila.

Así queda el repositorio esa noche:

```text
el-repositorio-del-proyecto/
├── README.md                              la portada
└── docs/
    └── analisis/
        ├── 00-indice.md                   el índice
        ├── 00-caratula.md                 el pedido, con las palabras del organismo
        ├── interesados.md                 el mapa, versión 1
        ├── documentos.md                  el inventario
        ├── preguntas-abiertas.md          P1, P2…
        └── 01-escuchar/
            ├── preparar.md                la lista, el pedido de la reunión y los insumos
            ├── guion-E01.md               el guion revisado
            ├── minuta-de-arranque.md      lo que se habló y lo que se confirmó
            └── E01-tutor-de-la-entidad.md la entrevista 1
```

Lo que sigue son las entrevistas con los otros perfiles, cada una con su guía; después, el objetivo y el alcance, y el cierre del paso. El recorrido completo, con un ejemplo hoja por hoja, está en el análisis de arquitectura .NET, [§1.1, «Escuchar»](https://github.com/hdcm-dev/Lab-Documentos/blob/main/Guides/Dot-NET-Arquitectura-Guide/Analisis-Arquitectura-Dot-NET-General-Servicios/Analisis-Arquitectura-Dot-NET-General.md#11-escuchar-quién-más-tiene-algo-que-decir-paso-de-análisis-an1).

## 10. Fuentes

- El método (la carpeta del análisis, la hoja de entrevista en diez partes, el mapa de interesados, las preguntas abiertas y los formularios): el análisis de arquitectura .NET de Lab-Documentos, [§1.1](https://github.com/hdcm-dev/Lab-Documentos/blob/main/Guides/Dot-NET-Arquitectura-Guide/Analisis-Arquitectura-Dot-NET-General-Servicios/Analisis-Arquitectura-Dot-NET-General.md#11-escuchar-quién-más-tiene-algo-que-decir-paso-de-análisis-an1) y su [Anexo D](https://github.com/hdcm-dev/Lab-Documentos/blob/main/Guides/Dot-NET-Arquitectura-Guide/Analisis-Arquitectura-Dot-NET-General-Servicios/Anexo-D-Formularios-Y-Repositorio.md).
- Lo de la PPS (las decisiones del organismo, la tarea 1 y los insumos del anexo H): el Plan de Trabajo de la práctica, en sus secciones 2.1 y 2.2, la tarea 1 y el anexo H.
- El fondo teórico del análisis de negocio: la guía 3, [T-N7.1.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-1-1).
