# Plan de pruebas — <porción o incremento>

<!--
  Plantilla de la guía 2 (Pruebas). Se comenta en T-N5.7.1, parte 7, su tema dueño. La guía 3 la aplica en su
  capítulo de pruebas, y la guía 7 le suma una fila para el puente con el teléfono (U-N13.7).
  Campos tomados de la plantilla comentada de «Test Plan» de Lab-Documentos (§7, repositorio público
  hdcm-dev/Lab-Documentos, Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Plan.md, en
  82b2fe1), reducidos a una página. Las secciones 8 (métricas) y 9 (firmas) van en la misma página por criterio
  de esta guía: son las respuestas a «¿qué decidimos no probar, y quién lo firmó?».
  Cada comentario dice la pregunta que completa el campo. Se escribe antes de la primera corrida de la porción;
  los resultados no van aquí: van al informe de aceptación (EJ-N5.9) y al de usabilidad (EJ-N5.10).
  Los datos van siempre inventados (ILUSTRATIVO). Ejemplo lleno: T-N5.7.1, parte 4.
-->

Versión del plan: <n> · Fecha: <aaaa-mm-dd, anterior a la primera corrida> · Escribe: <perfil>

## 1. Alcance y porción

<!-- ¿Qué historias del compromiso cubre, con cuántos criterios, y de qué porción e incremento?
     ¿Qué porciones tienen su propio plan? Las historias se nombran por id (HC-…); sus criterios no se copian. -->

## 2. Niveles

<!-- ¿Qué va en unitaria, en integración en proceso, en integración contra la base, en aceptación y en
     usabilidad? (T-N5.1.2, T-N5.1.4). Cada nivel responde a un riesgo; si no responde a ninguno, ¿por qué está? -->

| Nivel | Qué verifica | Dónde corre | Quién |
| --- | --- | --- | --- |
| | | | |

## 3. Exclusiones

<!-- ¿Qué decidimos no probar, por qué, qué riesgo se acepta y hasta cuándo? Cada fila la acepta quien firma
     en la sección 9. Lo que no está aquí ni en la sección 2 no está excluido: está sin decidir.
     Lo que el Plan de Trabajo pide (por ejemplo, la autorización y la suplantación) no se excluye. -->

| Qué no se prueba | Por qué | Riesgo que se acepta | Hasta cuándo |
| --- | --- | --- | --- |
| | | | |

## 4. Entrada y salida

<!-- Entrada: ¿qué tiene que estar listo para que probar tenga sentido? (compila, pruebas de los niveles de
     abajo en verde, base levantada desde cero y sembrada, matriz con un caso por criterio).
     Salida: ¿qué tienen que mostrar los informes para dar la porción por cerrada? Cada umbral, con quién
     autoriza la excepción: sin esa columna, el criterio se elude en silencio. Los umbrales que el Plan de
     Trabajo deja al equipo dicen «lo fija el equipo» hasta que se fijen; no se inventan. -->

Entrada: <…>

| Criterio de salida | Umbral | Quién autoriza la excepción |
| --- | --- | --- |
| Historias del alcance en el informe de aceptación | | |
| Sesión de usabilidad | | |
| Defectos abiertos críticos | | |
| Defectos abiertos mayores | | |
| Defectos abiertos menores | | |

## 5. Casos por criterio

<!-- ¿Dónde está el caso que demuestra cada criterio? Se remite a la matriz criterio → caso (U-N5.6);
     el plan no lista casos: si una fila cambia cuando se agrega un requisito, es un caso, no el plan. -->

## 6. Entorno

<!-- ¿Dónde corre, con qué versiones? La base del Compose (U-N5.4), la imagen de la base y el SDK de
     global.json; en qué se parece y en qué no al entorno de la demostración (E4). -->

## 7. Defectos

<!-- ¿Dónde se registra cada defecto, con qué campos, y quién lo cierra? Con qué se verifica el cierre:
     el caso de la matriz o la sesión que lo volvió a mirar (T-N5.7.2). -->

## 8. Métricas de calidad

<!-- ¿Qué métricas de la tarea 4 se verifican en esta porción, y con qué prueba o medición? Las que todavía
     no tienen umbral van también a la sección 3 (T-N5.7.3). -->

## 9. Firmas

<!-- ¿Quién escribió el plan, y quién aceptó las exclusiones? En el caso, las acepta el tutor de la entidad
     (criterio de esta guía). La fecha de la firma es anterior a la primera corrida. -->

| Papel | Quién | Fecha |
| --- | --- | --- |
| Escribió el plan | | |
| Aceptó las exclusiones | | |
