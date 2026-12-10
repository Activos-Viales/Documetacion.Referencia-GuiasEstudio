# Plantilla · batería de aceptación de un asistente

La batería es el examen del asistente, escrito antes de correrlo. Tiene cuatro partes: las preguntas con su respuesta esperada, el criterio firmado, el rótulo de cada corrida y el resultado de las tres corridas. Se llena en ese orden, y el criterio se firma **antes** de la primera corrida: firmarlo después de ver los resultados es acomodar la vara.

Viene de la guía de diseño conversacional de Lab-Documentos, Anexo A.5 (batería) y A.6 (criterios), y de la guía de la capa de IA, Anexo A.10 (conjunto de oro y registro de una corrida). La versión llena para el asistente vial está en `Bateria-Vial.md`.

## Índice

- [1. Las preguntas](#1-las-preguntas)
- [2. El criterio firmado](#2-el-criterio-firmado)
- [3. El rótulo de cada corrida](#3-el-rótulo-de-cada-corrida)
- [4. El resultado, ×3](#4-el-resultado-3)
- [Terminado cuando](#terminado-cuando)

## 1. Las preguntas

| Id | Pregunta (literal) | Rol | Clase | Anillo | Fila del mapa | Herramienta o destino esperado | Respuesta esperada y formas aceptadas | No debe aparecer | No respondible | Origen del valor |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| B-__ | «…» | | | | I-__ | H-__ o D-__, o — | | | sí / no | |

Cómo se llena cada columna:
- **Pregunta:** como la escribiría la persona, sin corregirle las tildes ni las mayúsculas. Cada una apunta a **una** fila del mapa de anillos.
- **Clase:** respondible, deriva, afuera, no sé o permisos. Hace falta al menos una por clase.
- **Herramienta o destino esperado:** lo que el código tiene que elegir. Se comprueba en el registro técnico, sin leer la respuesta: es la medida «herramienta correcta».
- **Respuesta esperada y formas aceptadas:** los hechos que la respuesta tiene que traer, no un texto para comparar palabra por palabra. Si un hecho se puede decir de varias formas, se escriben todas («1 bacheo | un bacheo»). Para una cifra no se escribe el número suelto: se escribe de dónde sale (la columna «Origen del valor»), y el número que hoy devuelve esa fuente.
- **No debe aparecer:** lo que sería inventar: una cifra que no está en los datos, una función que el producto no tiene, una acción que el asistente no hizo («ya lo di de alta»).
- **No respondible:** «sí» si la respuesta correcta es no saber (afuera, o un dato que el sistema no tiene).
- **Origen del valor:** la herramienta o el documento que fija la respuesta. Si la herramienta cambia, la pregunta se revisa.

## 2. El criterio firmado

| Campo | Valor |
| --- | --- |
| Versión de la batería y su huella (SHA-256) | |
| Corridas | 3 |
| Umbral | k de M en **cada** corrida: |
| Sin excepciones | ninguna pregunta con dato inventado; las clases que no admiten ni una falla: |
| Compuerta de redacción | la respuesta redactada no puede ser peor que la fija, según: |
| Quién firma | |
| Fecha y hora de la firma | (antes de la primera corrida) |
| Qué no afirma | el umbral es el del proyecto para seguir; no dice nada de las preguntas que vendrán |

## 3. El rótulo de cada corrida

| Campo | Valor |
| --- | --- |
| Redactor | plantilla, o el modelo |
| Modelo y su digest | |
| Servidor y su versión | |
| Opciones de cada llamada | razonamiento, tope de tokens, contexto, temperatura, semilla |
| Fecha y hora | |
| Batería y criterio | sus huellas |

## 4. El resultado, ×3

| Corrida | Pasan (k de M) | IC95 | Herramienta correcta | Redacción fiel | Con dato inventado | Redactadas peores (reglas) | Juez por modelo (se registra) | Excluidas, con motivo |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | | | | | | | | |
| 2 | | | | | | | | |
| 3 | | | | | | | | |

Y por pregunta, las tres corridas: «✓ / ✓ / ✗», con el motivo de cada falla y la pieza a la que vuelve (mapa, glosario, catálogo o herramienta, redacción, permisos, entorno, u oráculo, cuando la falla es de la batería y no del asistente).

## Terminado cuando

- hay al menos una pregunta por intención del mapa y por clase, y cada una tiene su respuesta esperada antes de correr;
- el criterio está firmado antes de la primera corrida y nombra la huella de la batería;
- se corrió tres veces, con el rótulo de cada corrida, y se registraron «herramienta correcta» y «redacción fiel» por separado;
- cada pregunta que falló tiene su clase de falla y la etapa a la que vuelve.
