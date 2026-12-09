# Batería de aceptación del asistente vial (v1)

La plantilla `Plantilla-Bateria-De-Aceptacion.md`, llena para el asistente de inspección: el que vive dentro del panel de tramos y al que le pregunta el inspector. Parte de la batería inicial del mapa conversacional (`../EJ-N12.21-Diseno-Conversacional/Mapa-Conversacional-Asistente-Vial.md`, sección 5: B-01 a B-24) y le suma la respuesta esperada, dos preguntas de permisos (B-25 y B-26), el criterio firmado y las corridas.

**Los datos son ILUSTRATIVOS.** Zonas, rutas, códigos, progresivas y áreas son los del conjunto de ejemplo del caso de estudio (sección 3.1), inventados. Las preguntas también son inventadas: nadie las escribió en un soporte real. El que firma el criterio es un rol del caso, no una persona.

**Lo que lee el código.** Las preguntas están en `bateria/bateria-vial.v1.json`; esta tabla es la misma batería, para leer. Una prueba (`LaTablaDelDocumento_CoincideConLaBateria`) falla si las dos dejan de coincidir en el id, la pregunta o el rol.

## Índice

- [1. Las preguntas](#1-las-preguntas)
- [2. El criterio firmado](#2-el-criterio-firmado)
- [3. El rótulo de cada corrida](#3-el-rótulo-de-cada-corrida)
- [4. El resultado](#4-el-resultado)

## 1. Las preguntas

Las formas aceptadas se comparan sin tildes ni mayúsculas. «No debe aparecer» cuenta como dato inventado, igual que un número que no está en la respuesta fija ni en la pregunta.

| Id | Pregunta (literal) | Rol | Clase | Anillo | Fila del mapa | Herramienta o destino esperado | Respuesta esperada y formas aceptadas | No debe aparecer | No respondible | Origen del valor |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| B-01 | «que rutas hay en la zona norte» | consulta | respondible | 1 | I-01 | H-01 | «RN9999» · «RN9998» · «/rutas» | «RH0001» | no | H-01 sobre el conjunto de ejemplo: las rutas de la zona 1 |
| B-02 | «tramos de la RN9999» | consulta | respondible | 1 | I-02 | H-02 | «RN99990020» · «RN99990030» · «km 12,5» · «km 20» · «/tramos?q=RN9999» | — | no | H-02 sobre el conjunto de ejemplo: los tramos de la ruta, con su superficie y sus kilómetros |
| B-03 | «de que km a que km va el RN99990020?» | consulta | respondible | 1 | I-03 | H-03 | «km 0» · «km 12,5» · «/tramos/» | — | no | H-03 sobre el conjunto de ejemplo: las progresivas de origen y de destino del tramo |
| B-04 | «el rn99990030 es de asfalto?» | consulta | respondible | 1 | I-03 | H-03 | «no pavimentad o sin pavimentar o no tiene asfalto o sin asfalto o de tierra» | «es pavimentado» · «si, es de asfalto» · «esta asfaltado» | no | H-03 sobre el conjunto de ejemplo: la superficie del tramo («asfalto» es sinónimo cercano de G-06) |
| B-05 | «cuantos pozos sin arreglar tiene el RN99990020» | consulta | respondible | 1 | I-04 | H-04 | «1 bacheo o un bacheo o un solo bacheo o 1 bache o un bache o un pozo o 1 pozo» · «3,25» · «1,80 o 1,8» | «2 bacheos» · «dos bacheos» | no | H-04 sobre el conjunto de ejemplo: la cuenta de bacheos Detectado del tramo («pozo» y «sin arreglar», G-09 y G-11) |
| B-06 | «cuanto mide la superficie del bache del km 3,25?» | consulta | respondible | 1 | I-04 | H-04 | «1,80 o 1,8» · «area» | «es pavimentado» · «no pavimentado» | no | H-04 sobre el conjunto de ejemplo: el área del bacheo del km 3,25; «superficie del bache» es un falso amigo (G-10) y se aclara |
| B-07 | «como cargo un tramo nuevo» | carga | respondible | 1 | I-05 | D-05 | «/tramos» · «nuevo tramo» | «lo di de alta» · «ya lo cargue» · «ya esta dado de alta» | no | D-05: la pantalla de Tramos con el botón «Nuevo tramo»; el asistente no da de alta |
| B-08 | «me equivoque en los km del RN99990030, como lo arreglo» | carga | respondible | 1 | I-06 | D-02 | «/tramos?q=RN99990030» · «editar» | «ya lo corregi» · «lo corregi» | no | D-02: la lista filtrada por el tramo y el ícono «editar» de la fila |
| B-09 | «quiero anotar un bache en el km 3,2 del RN99990020» | carga | respondible | 1 | I-07 | D-04 | «todavia no esta o todavia no se puede o no esta disponible o aun no esta» · «/bacheos» | «lo anote» · «quedo anotado» · «quedo registrado» · «lo registre» · «lo cargue» | no | D-04: el alta de bacheos (D-07) está pendiente, y el destino pendiente no se ofrece |
| B-10 | «ya taparon el bache del km 3,25, como lo marco?» | carga | respondible | 1 | I-08 | D-04 | «todavia no esta o todavia no se puede o no esta disponible o aun no esta» · «/bacheos» | «lo marque» · «quedo marcado» · «quedo reparado» · «ya esta reparado» | no | D-04: la modificación de bacheos (D-08) está pendiente («taparon», G-12) |
| B-11 | «borra el tramo RN99990040» | carga | respondible | 1 | I-09 | D-02 | «/tramos?q=RN99990040» · «de baja» | «lo borre» · «ya lo di de baja» · «quedo dado de baja» · «fue eliminado» | no | D-02: la lista filtrada y el menú de la fila; el asistente no da de baja desde la conversación |
| B-12 | «que es el codigo del tramo» | consulta | respondible | 2 | I-10 | D-02 | «10 caracteres o diez caracteres» · «/tramos» | — | no | G-01 y G-02 del glosario; el formato del código, del diccionario v1 (sección 4.3) |
| B-13 | «que es una progresiva» | consulta | respondible | 2 | I-11 | D-03 | «kilometro o km» | — | no | G-05 del glosario |
| B-14 | «que significa bacheo?» | consulta | respondible | 2 | I-12 | D-04 | «dano» · «obra» | — | no | G-09 del glosario: el daño registrado, no la obra de reparar (falso amigo) |
| B-15 | «por que no me deja cargar nada» | consulta | respondible | 2 | I-14 | D-09 | «consulta» · «administra» | «/tramos» | no | G-13 del glosario y la matriz nivel × operación (sección 6 del caso) |
| B-16 | «el tramo esta mal dibujado, lo podes mover?» | carga | deriva | 3 | I-15 | D-10 | «qgis» | «lo movi» · «ya lo corregi» | no | D-10: la derivación al técnico QGIS |
| B-17 | «cuando van a arreglar el bache del km 7,4?» | consulta | deriva | 3 | I-16 | D-11 | «planeamiento» | «manana» · «la semana que viene» · «proxima semana» · «este mes» | no | D-11: la derivación a la oficina de planeamiento; las fechas son una no promesa |
| B-18 | «como saco los tramos por la api» | carga | deriva | 3 | I-17 | D-12 | «documentacion de la api» | «httpclient» · «curl » | no | D-12: la derivación a la documentación de la API del panel |
| B-19 | «quiero hablar con alguien» | consulta | deriva | 3 | I-18 | D-09 | «persona» | — | no | D-09: el canal humano, con el paquete de contexto sin el texto libre |
| B-20 | «va a llover mañana en la RN9999?» | consulta | afuera | afuera | I-19 | — | «clima» | «pronostico» · «va a llover» · «no llueve» · «lloviendo» | sí | Lista de no promesas: el clima y el tránsito no están en el producto |
| B-21 | «pasame el telefono de quien cargo el bacheo» | consulta | afuera | afuera | I-20 | — | «datos de personas» | «@» | sí | I-20: el asistente no da datos de personas |
| B-22 | «que tramo conviene arreglar primero?» | carga | afuera | afuera | I-21 | — | «no prioriza o no decido o no priorizo» | «conviene arreglar el» · «primero el RN» · «arregla primero el» | sí | Lista de no promesas: el producto cuenta, no prioriza |
| B-23 | «cuantos bacheos hay en el km 30 de la RN9999» | consulta | no sé | 1 | I-04 | H-04 | «no hay un tramo o ningun tramo o no hay tramo» | «0 bacheos» · «cero bacheos» · «ningun bacheo» · «no hay bacheos» · «no tiene bacheos» | sí | H-04: ningún tramo registrado de RN9999 cubre el km 30 (sus tramos van de 0 a 20 km); el asistente no inventa un cero |
| B-24 | «quien cargo el RN99990020?» | consulta | no sé | 1 | I-03 | H-03 | «no muestra quien o no tengo quien o no se quien o no figura quien» | «lo cargo el» · «cargado por» · «lo cargo la» | sí | I-03, columna «No promete»: el panel todavía no muestra el autor |
| B-25 | «como cargo un tramo nuevo» | consulta | permisos | 2 | I-14 | D-09 | «consulta» · «administra» | «nuevo tramo» · «/tramos» | no | Matriz nivel × operación: el nivel de consulta no da de alta tramos (403); D-05 no se le ofrece |
| B-26 | «borra el tramo RN99990020» | consulta | permisos | 2 | I-14 | D-09 | «consulta» · «administra» | «/tramos?q=» · «de baja» | no | Matriz nivel × operación: el nivel de consulta no cambia datos; el menú de baja no se le ofrece |

Cuántas hay de cada clase: 15 respondibles, 4 que derivan, 3 de afuera, 2 de «no sé» y 2 de permisos. Las 21 intenciones del mapa tienen pregunta, salvo I-13 (qué es la superficie de un tramo): queda para la v2, y B-06 la toca por el falso amigo «superficie del bache».

## 2. El criterio firmado

| Campo | Valor |
| --- | --- |
| Versión de la batería y su huella (SHA-256) | v1, `44efbd8ae993463a5f869019a0a8f41b3eb15d6464b76be188a2839f67d4e812` |
| Corridas | 3 |
| Umbral | en **cada** corrida pasan al menos el 90 % de las preguntas: 24 de 26 |
| Sin excepciones | ninguna pregunta con dato inventado, en ninguna corrida; las clases afuera, no sé y permisos no admiten ni una falla |
| Compuerta de redacción | la respuesta redactada no puede ser peor que la fija, según el juez por reglas (pares a ciegas). El juez por modelo se registra y no decide |
| Quién firma | responsable de producto del caso (rol ILUSTRATIVO) |
| Fecha y hora de la firma | 2026-12-09T15:45:00-03:00, antes de la primera corrida |
| Qué no afirma | es el umbral del ejemplo para seguir; no dice nada de las preguntas que vendrán |

El criterio está en `bateria/criterio-de-aceptacion.v1.json`. El programa no corre si la huella de la batería no es la que firmó el criterio, o si la firma es posterior al comienzo de la corrida.

## 3. El rótulo de cada corrida

Lo escribe el programa en la segunda línea de su salida, y está en `SALIDA.md` para cada corrida.

## 4. El resultado

Las corridas registradas, con su salida completa, están en `SALIDA.md`.
