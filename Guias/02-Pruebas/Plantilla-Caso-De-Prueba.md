# Casos de prueba — <historia o módulo>

<!--
  Plantilla de la guía 2 (Pruebas). Se comenta en T-N5.6.1, parte 7, y se usa desde U-N5.2.
  Campos tomados de «Test Cases» de Lab-Documentos (§4.1 y §7, repositorio público hdcm-dev/Lab-Documentos,
  Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Cases.md, en 82b2fe1), más cuatro
  campos que suma esta guía como criterio propio, porque son sus preguntas guía: capa (T-N5.1.4), cuenta con
  que escribe (U-N5.4), vista en rojo (U-N5.2) y origen (T-N5.8.2).
  Cada comentario dice la pregunta que completa el campo. Los datos van siempre inventados (ILUSTRATIVO).
  Ejemplo completo: EJ-N5.9, en Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/.
-->

## 1. Alcance

<!-- ¿Qué historias o qué módulo cubre este documento? ¿Dónde vive el código de las pruebas automatizadas?
     ¿Qué numeración usan los casos (TC-<nnn>)? -->

## 2. Criterios

<!-- ¿Qué criterios de aceptación tiene cada historia? Se copian de la historia, sin cambiar una palabra, con
     un número por su lugar en la historia (HC-2.3 = el tercer criterio de HC-2). El criterio pertenece al
     requisito: no se edita para que una prueba pase. Esta lista va aparte de la matriz: así un criterio sin
     caso se ve. -->

| Historia | Criterio | Dado, cuando, entonces |
| --- | --- | --- |
| | | |

## 3. Matriz criterio → caso

<!-- ¿Qué prueba instrumenta cada criterio, y cubre todo su «entonces» o sólo una parte?
     Una fila por prueba. «Cubre»: «todo», o «parte: <qué le falta>». Un criterio queda demostrado sólo si al
     menos una prueba que cubre todo pasó. Las filas «parte» y los criterios sin fila no se borran: son la
     razón de tener la matriz. Si se puede, la matriz se genera desde el código (propiedades de la prueba). -->

| Criterio | Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- | --- |
| | | | | | |

## 4. Datos de prueba comunes

<!-- ¿Qué entidades y qué usuarios comparten los casos, con sus valores exactos? Separados de los pasos, para
     cambiarlos en un solo lugar. En el caso de estudio, el conjunto de ejemplo de Caso-De-Estudio.md §3.1. -->

## 5. Casos

### TC-<nnn> · <título que dice qué verifica>

| Campo | Valor |
| --- | --- |
| Traza | <!-- ¿Qué criterio, de qué historia, demuestra? (HC-…; o el RF- del requisito) --> |
| Nivel | <!-- ¿Cuánto de lo real participa? unitaria / integración en proceso / integración contra la base / E2E (T-N5.1.2) --> |
| Capa | <!-- ¿Cuál es la capa más adentro donde se puede responder su pregunta? Domain / Application / API / base / pantalla (T-N5.1.4) --> |
| Prioridad | <!-- ¿Qué tan grave es que falle? crítica / alta / media / baja --> |
| Tipo | <!-- ¿positivo, negativo o borde? --> |
| Automatizado | <!-- ¿Dónde está la prueba (ruta del archivo y método)? Si es manual, ¿por qué? --> |
| Cuenta con que escribe | <!-- ¿Con qué cuenta de la base escribe la API en esta prueba? La de la aplicación, la de técnico o ninguna (U-N5.4) --> |
| Vista en rojo | <!-- ¿Cómo se vio fallar? Qué se rompió a propósito y qué dijo la salida (U-N5.2) --> |
| Origen | <!-- ¿Quién escribió la prueba: a mano, generada con IA o desde la spec? Si la generó un asistente, ¿con qué herramienta, modelo y versión, y cuándo? (T-N5.8.2) --> |

**Precondiciones**
<!-- ¿Qué estado exacto hace falta antes de empezar? «Sistema funcionando» no es una precondición. -->

**Datos**
<!-- ¿Qué valores concretos usa? Inventados, fuera de los pasos. -->

**Pasos**
<!-- ¿Qué acciones, numeradas, una por paso? La verificación no va acá. -->

**Resultado esperado**
<!-- ¿Qué se observa que decide si pasó? En afirmativo, con valores concretos. Incluir lo que NO tiene que
     pasar: una prueba que mira sólo el código de respuesta deja pasar un sistema que rechaza y además guarda. -->

**Poscondiciones**
<!-- ¿En qué estado queda todo después, y quién lo restaura? Sin esto, el caso contamina al siguiente. -->

**Notas**
<!-- ¿Qué ambigüedad del criterio resolvió este caso, con quién y cuándo? Lo que la historia no dice vuelve a
     quien la escribió; no se resuelve dentro del caso. -->

## 6. Lista de verificación

- [ ] Cada criterio está en la sección 2, copiado sin cambios.
- [ ] Cada criterio tiene en la matriz al menos una prueba que cubre todo, o queda «parte» o sin fila, a la vista.
- [ ] Cada caso tiene un id TC- estable, su nivel y su capa.
- [ ] El resultado esperado dice también lo que no tiene que pasar.
- [ ] Cada prueba que cubre todo se vio fallar alguna vez.
- [ ] Los datos son inventados.
