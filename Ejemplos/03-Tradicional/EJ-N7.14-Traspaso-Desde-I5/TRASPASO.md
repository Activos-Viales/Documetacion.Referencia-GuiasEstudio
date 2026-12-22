# Traspaso de ID-1 · El compromiso desde cero

- Etiqueta que se entrega: `id1-i5` (commit `e06c32b`)
- Fecha del traspaso: `<aaaa-mm-dd>` (ILUSTRATIVO; las corridas citadas abajo tienen su fecha real)
- Entrega: el grupo que llegó a I5 (ILUSTRATIVO: perfiles A, B y C salientes)
- Revisó: el tutor del organismo, el `<aaaa-mm-dd>` (ILUSTRATIVO)
- Recibió: el grupo que continúa, el `<aaaa-mm-dd>`, después de levantar el sistema desde la etiqueta (ILUSTRATIVO; ver la firma al final)

Las rutas que empiezan con `Ejemplos/`, `Guias/`, `Integracion/` o `01-Marco-De-Referencia/` son desde la raíz del repositorio; las demás, desde la carpeta de la integración, `Integracion/ID-1-Compromiso-Desde-Cero/`. Cada dato se puede comprobar con `git show <etiqueta>:<ruta>`.

## 1. El estado de cada incremento

| Incremento | Etiqueta | Pruebas y resultado | Corrida | Defecto conocido |
| --- | --- | --- | --- | --- |
| I0 · Del problema a la lista | ninguna | Sin código propio: reúne documentos y ejemplos con su `SALIDA.md` | 2026-12-09, `README.md`, sección I0 | — |
| I1 · El esqueleto | `id1-i1` (`fd95a76`) | 5 pruebas de la regla de dependencia y la superficie, en verde | 2026-12-09, `SALIDA.md` en la etiqueta (`SALIDA-I1.md` desde `id1-i3`) | — |
| I2 · La porción A: el tramo | `id1-i2` (`09991a8`) | 138 sin base y 53 de integración contra PostgreSQL con PostGIS, en verde; 0 fallas en el registro de la API | 2026-12-09, `SALIDA-I2.md` | — |
| I3 · La porción B: el bacheo | `id1-i3` (`f8b1f82`) | 176 sin base y 67 de integración, en verde | 2026-12-09, `SALIDA-I3.md` | **D2:** el `README.md` de la etiqueta describe I2 |
| I4 · La porción C: niveles y autor | `id1-i4` (`987e043`) | `compilar.sh`: 0 advertencias y 186 en verde; integración `Base`, 90, y `CuentaDeLaApp`, 8, en verde | 2026-12-09, `SALIDA-I4.md` | **D2:** el `README.md` de la etiqueta describe I2 |
| I5 · El cierre desde cero | `id1-i5` (`e06c32b`) | `probar.sh` 96 de 96; aceptación con 304 pruebas en verde y 5 ignoradas (309 en total), HC-1 a HC-6 aceptadas; el informe sale con 1 por cuatro criterios que la matriz no cubre entera | 2026-12-10, `SALIDA-I5.md`, secciones 2, 5 y 6, sobre `ec0b2e6` más tres archivos; `e06c32b` tal cual: 2026-12-22, PdC-1 con 0, 96 de 96, 304 en verde y 5 ignoradas (`Integracion/Pruebas-De-Concepto/PdC-9-Continuar-Sin-Los-Autores/SALIDA.md`) | **D1:** HC-9 no queda aceptada (abajo). **D3:** el `README.md` de la etiqueta tiene dos frases viejas |

**Los defectos declarados.**

- **D1 · La aceptación de HC-9.** En las corridas A y B del 2026-12-10 (`SALIDA-I5.md`, sección 2), la prueba del recorrido quedó en rojo: HC-9.2 falla (y HC-1.1, que usa la misma prueba). La causa, según la salida: la prueba leía el id del tramo nuevo del cuerpo del 201 (`JsonDocument.Parse`, `SistemaDesdeCeroTests.cs`), y la API lo manda en la cabecera `Location`. El defecto era de la prueba; el alta funcionaba. **Se arregló después:** en la corrida de las 04:54 (sección 6) la prueba toma el id de `Location` y HC-9.2 cumple. **Lo que sigue abierto:** el informe da HC-9 «no aceptada» porque HC-9.1 es parcial en la matriz; la cláusula la completa PdC-1, el clon limpio (`SALIDA-I5.md`, sección 3).
- **D2 · El `README.md` de `id1-i3` e `id1-i4` describe I2.** Su línea de estado dice «I0, I1 e I2, construidos y corridos» y no tiene las secciones de I3 ni de I4. La documentación de esas etapas se lee en `id1-i5` o en la rama, y las órdenes se corren con la carpeta en su etiqueta.
- **D3 · Dos frases viejas en el `README.md` de `id1-i5`.** Esta etiqueta sí trae las secciones de I3 a I5 (su `README.md` es igual al de la rama), pero dice que la prueba del recorrido de HC-9 «falla por un defecto propio», cuando `SALIDA-I5.md` la da por corregida, y dice que en `id1-i5` el `README.md` «todavía describe I2», lo que vale para `id1-i3` e `id1-i4`, no para esta etiqueta. Y la línea 3 de `SALIDA-I5.md` dice «309 en verde»: son 304 en verde y 5 ignoradas (sección 6, paso 3). Manda la salida.

## 2. Las decisiones con su ADR

ID-1 no tiene una carpeta de ADR propia: las decisiones que hereda están en los ejemplos de las guías, aceptadas «para los ejemplos» y con la indicación de que el proyecto real las confirma o las cambia en su propio ADR.

| Decisión | ADR | Estado |
| --- | --- | --- |
| Cada capa del backend es un proyecto (Domain, Application, Infrastructure, WebAPI y el panel aparte; las suites de pruebas siguen esa partición) | `Ejemplos/01-Clean/EJ-N1.15-ADR-Capas/docs/adr/0001-capas-como-proyectos.md` | aceptada para los ejemplos; ID-1 la sigue sin ADR propio |
| Toda escritura del asistente pasa por un caso de uso y espera la aprobación de la persona | `Ejemplos/06-Capa-IA/EJ-N12.24-Riesgo-Y-ADR/adr/0003-escrituras-del-asistente-con-aprobacion.md` | aceptada para los ejemplos; no rige en ID-1: la capa de IA queda fuera de I0 a I7 (marco, «La IA en el caso») |
| El proveedor del modelo se elige por configuración, y a la nube sólo van datos inventados | `Ejemplos/06-Capa-IA/EJ-N12.24-Riesgo-Y-ADR/adr/0004-proveedor-por-configuracion.md` | igual que la anterior |

## 3. Lo que queda por construir

| Pendiente | Qué es | De dónde sale |
| --- | --- | --- |
| I6 | Bloque 1: geometría, mapa, QGIS con autor (E3) | Historias HC-10 a HC-14 y sus criterios: `01-Marco-De-Referencia/Caso-De-Estudio.md`, sección 3.3; el incremento: `01-Marco-De-Referencia/Marco-De-Referencia.md`, sección 5, tabla de incrementos |
| I7 | Bloque 2: tramo incompleto, KMZ en QGIS | `01-Marco-De-Referencia/Marco-De-Referencia.md`, sección 5 |
| HC-7.3 | El panel con el nivel 1: sin caso que lo pruebe, y SIN VERIFICAR en el navegador | `SALIDA-I5.md`, sección 3 |
| HC-8.3, HC-9.1, RNF-M.1 | Criterios cubiertos en parte por la matriz de aceptación (HC-9.1 lo completa PdC-1) | `SALIDA-I5.md`, sección 3 |
| ADR propio de ID-1 | Confirmar o reemplazar el ADR 0001 de las capas para el sistema real | Sección 2 de este traspaso |
| `CODEOWNERS` | El repositorio del caso no lo tiene; hay una plantilla en `Guias/08-SDD-En-Equipo/Plantillas/CODEOWNERS` | Árbol de `id1-i5` |
| D2 y D3 | Corregir la documentación vieja de las etiquetas (en la rama, sin mover etiquetas) | Sección 1 |

**Como referencia, no como trabajo hecho para este sistema:** ID-3 (`Integracion/ID-3-Tramo-En-El-Mapa/`) ya construyó I6, las historias HC-10 a HC-14, y la corrió desde cero el 2026-12-10 sobre el código de ID-1 en `id1-i5` (`sistema/README.md` y `sistema/SALIDA.md`). Muestra un camino posible; el que llega decide si lo sigue.

## 4. Cómo se levanta desde cero

1. Desde un clon limpio, `git switch --detach id1-i5` (la tabla «Los estados de la carpeta» del `README.md`).
2. Las órdenes de `INSTALACION.md`, sección 8, «Desde I5: desde cero, en un equipo que nunca lo tuvo»: copiar `.env.example` a un archivo **fuera del repositorio**, completar las claves (secciones 2 y 7), `build --no-cache`, `up -d --wait` y `pruebas/probar.sh`.
3. O, de una vez, la prueba de concepto PdC-1 (`Integracion/Pruebas-De-Concepto/PdC-1-Desde-Cero/README.md`): `pruebas/desde-cero.sh` con la etiqueta `id1-i5` clona, construye sin caché, levanta y corre las tres cláusulas de HC-9. Sale con 0 si todo dio lo esperado.
4. Se ve que levantó cuando la base nace migrada y sembrada y `probar.sh` da 96 de 96 sobre una base nueva (PdC-1, línea de estado). La aceptación va sobre **otra** base nueva: `probar.sh` escribe en la base y la aceptación compara con la semilla (`SALIDA-I5.md`, sección 2).

## 5. Los issues abiertos

Ninguno tiene número todavía: se abren con el traspaso, uno por pendiente. Los dueños son roles ILUSTRATIVOS.

| Issue | Tema | Dueño saliente | Dueño entrante |
| --- | --- | --- | --- |
| a abrir | Caso de prueba para HC-7.3 y verificación en el navegador | Practicante saliente, perfil C | Practicante entrante, perfil C |
| a abrir | Completar en la matriz HC-8.3 (autor) y RNF-M.1 | Practicante saliente, perfil C | Practicante entrante, perfil C |
| a abrir | HC-9.1 en la matriz, con la corrida de PdC-1 | Practicante saliente, perfil A | Practicante entrante, perfil A |
| a abrir | D2 y D3: la documentación vieja de las etiquetas | Practicante saliente, perfil B | Practicante entrante, perfil B |
| a abrir | ADR propio de ID-1 y `CODEOWNERS` | Tutor del organismo | Practicante entrante, perfil A |

## 6. Quién toma cada perfil y los dueños del repositorio

Perfiles según el marco de referencia (`01-Marco-De-Referencia/Marco-De-Referencia.md`), sección 4: A, red, mapa y respaldo; B, inventario; C, acceso y trazabilidad. Nombres ILUSTRATIVOS de roles.

| Perfil o carpeta | Antes | Desde el traspaso |
| --- | --- | --- |
| Perfil A · red, mapa y respaldo | Practicante saliente A | Practicante entrante A |
| Perfil B · inventario | Practicante saliente B | Practicante entrante B |
| Perfil C · acceso y trazabilidad | Practicante saliente C | Practicante entrante C |
| `Integracion/ID-1-Compromiso-Desde-Cero/` | Sin `CODEOWNERS`: aprobaba el grupo saliente | Practicante entrante A y tutor del organismo, cuando exista el `CODEOWNERS` |

## 7. Dónde están las claves, sin escribirlas

| Archivo | Dónde vive | Quién lo entrega | Variables (sin valores) |
| --- | --- | --- | --- |
| El archivo de variables (`viales.env` en `INSTALACION.md`, sección 8) | Fuera del repositorio, con permisos 600; las órdenes lo leen con `--env-file` | El tutor del organismo (ILUSTRATIVO) | Las de `.env.example`: `POSTGRES_PASSWORD`, `TRAMOS_DUENIO_CLAVE`, `TRAMOS_APP_CLAVE`, `API_PUERTO`, `PANEL_PUERTO`, `ETIQUETA_ID1`, `CUENTAS_DE_PRUEBA_CLAVE`, `ADMINISTRADOR_USUARIO`, `ADMINISTRADOR_CLAVE` |

## Firma de recibido (ILUSTRATIVA)

El grupo que continúa firma después de comprobar, sobre la etiqueta `id1-i5`:

- [x] Levantó el sistema con PdC-1 desde un clon limpio: `desde-cero.sh` salió con 0 y `probar.sh` dio 96 de 96.
- [x] Corrió la aceptación sobre una base nueva: ninguna prueba en rojo; el informe sale con 1 por HC-7.3, HC-8.3, HC-9.1 y RNF-M.1, como dice la sección 1 (D1).
- [x] Vio con `git show id1-i3:…/README.md` e `id1-i4` que describen I2 (D2), y las dos frases viejas de `id1-i5` (D3).
- [x] `grep -niE 'password|contraseña|secret|token' TRASPASO.md` sólo muestra nombres de variables.
- [x] Abrió cada ADR de la sección 2 y cada fuente de la sección 3.

Recibido: Practicante entrante A, B y C (ILUSTRATIVO), el `<aaaa-mm-dd>`.
