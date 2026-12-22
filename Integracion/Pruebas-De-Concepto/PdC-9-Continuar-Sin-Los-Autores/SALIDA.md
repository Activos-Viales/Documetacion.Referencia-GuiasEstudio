# PdC-9 · Continuar sin los autores — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Las corridas](#2-las-corridas)
3. [Las preguntas al traspaso](#3-las-preguntas-al-traspaso)
4. [La pieza: rojo y verde](#4-la-pieza-rojo-y-verde)
5. [La firma de recibido](#5-la-firma-de-recibido)
6. [El veredicto](#6-el-veredicto)

## 1. Qué se corrió

- **El 2026-12-22, en tres partes** (hora de Argentina): preparar, de 11:23 a 11:26, sin contenedores; levantar, de 12:54 a 13:02; la pieza, de 13:01 a 13:11. Una evaluación aparte, de 13:10 a 13:13, comprobó cada resultado contra las salidas y clasificó las preguntas.
- **Un clon nuevo** del repositorio público, con el envío deshabilitado (`remote set-url --push origin SIN-PUSH`), en `id1-i5` = `e06c32b`. El archivo de variables, fuera del clon, con permisos 600 y las nueve variables de `.env.example`; sus valores no se miraron: los puertos los leyó un subshell sin imprimirlos.
- **Sin imágenes del sistema ni volúmenes previos**, imágenes construidas sin caché y un archivo de Compose de más, al final, con los límites de CPU y memoria del equipo (base, 2 CPU y 3 GiB; API y panel, 1 CPU y 2 GiB). Las imágenes base ya estaban en el equipo.
- **PdC-1 y la ruta de `INSTALACION.md` en serie**, nunca a la vez: dos `probar.sh` a la vez escriben la misma respuesta temporal (`SALIDA-I5.md` de ID-1, sección 6).

## 2. Las corridas

Recortadas: la orden y las últimas líneas.

**A. PdC-1 sobre `id1-i5`** (12:55 a 12:58):

```text
$ INTEGRACION_EXTRA="-f limites-integracion.yaml" bash pruebas/desde-cero.sh <clon> id1-i5 <dir-nuevo> <archivo-de-variables> -f limites.yaml
  paso 5: comprobaciones: 96 bien, 0 mal
  paso 6: Passed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano
  paso 7: rc=1 (se espera distinto de 0)
$ docker image rm tramos-api:<etiqueta> tramos-panel:<etiqueta>
$ docker ps -a --filter name=guias-id1-cero      (vacío)
$ docker volume ls --filter name=guias-id1-cero  (vacío)
rc=0
```

**B. `INSTALACION.md`, sección 8, con otro proyecto** (`-p <proyecto>`):

| Orden | Resultado |
| --- | --- |
| `build --no-cache`; `up -d --wait` | rc 0; la base, sana al primer intento |
| `COMPOSE_PROJECT_NAME=<proyecto> bash pruebas/probar.sh <API_PUERTO> <PANEL_PUERTO> <archivo-de-variables>` | `comprobaciones: 96 bien, 0 mal`, rc 0 |
| `down -v`; `up -d --wait` (base nueva) | rc 0 |
| La aceptación, con `integracion.yaml` y el archivo de límites | rc 1: suites 57 + 31 + 13 + 121 + 69 + 13 = **304 en verde, 5 ignoradas, 0 en rojo**; no aceptadas sólo HC-7.3 (sin caso), HC-8.3, HC-9.1 y RNF-M.1 (parciales), como dice el traspaso |
| `down -v` | 0 contenedores, 0 volúmenes |

**C. Lo anterior, sobre la rama con la pieza** (13:05 a 13:11, misma ruta B): `probar.sh` 96 bien, 0 mal, rc 0; aceptación rc 1 con 57 + 31 + 13 + **122** + 69 + 13 = 305 en verde (la prueba nueva suma una a WebAPI), 5 ignoradas, 0 en rojo, por los mismos cuatro criterios. Al final, `down -v`, las imágenes borradas, y ningún contenedor, volumen ni red del proyecto. PdC-1 no se corrió sobre la pieza: toma una etiqueta (pregunta 13).

## 3. Las preguntas al traspaso

13 preguntas, unos 37 minutos en total: 5 de clase a, 4 de b y 4 de c (las clases, en `README.md`). Las de clase a se corrigieron en `Ejemplos/03-Tradicional/EJ-N7.14-Traspaso-Desde-I5/TRASPASO.md`.

| # | Qué faltaba | Clase | Corrección en el traspaso |
| --- | --- | --- | --- |
| 1 | El encabezado dice que todas las rutas son de la carpeta de la integración; las de las secciones 2 y 3 son desde la raíz | a | Encabezado: las que empiezan con `Ejemplos/`, `Guias/`, `Integracion/` o `01-Marco-De-Referencia/` son desde la raíz; las demás, desde la carpeta |
| 2 | El marco de referencia, sin ruta (secciones 3 y 6) | a | `01-Marco-De-Referencia/Marco-De-Referencia.md`, secciones 5 y 4 |
| 3 | «309 pruebas en verde»: son 304 en verde y 5 ignoradas; el error viene de la línea 3 de `SALIDA-I5.md` | a | Sección 1, fila I5: «304 en verde y 5 ignoradas (309 en total)»; D3 suma esa línea de `SALIDA-I5.md` |
| 4 | La corrida citada fue sobre `ec0b2e6` más tres archivos, no sobre `e06c32b`, que cambia `probar.sh` y tres archivos más | a | Sección 1, fila I5, «Corrida»: la de `ec0b2e6` más tres archivos, y la de `e06c32b` tal cual, la de esta prueba |
| 5 | De dónde salen los puertos de `probar.sh` | c | — (`INSTALACION.md`: viven en el archivo de variables y van como argumentos) |
| 6 | Correr con otro nombre de proyecto | c | — (lo eligió el grupo por el equipo compartido) |
| 7 | Si PdC-1 corre también la aceptación | b | — (`INSTALACION.md`, sección 8, citada en la sección 4; mejora: nombrar `aceptacion.sh`) |
| 8 | Qué hacer si la base queda `unhealthy` | b | — (`INSTALACION.md`, sección 8) |
| 9 | Dónde están las historias de I6 y sus criterios | a | Sección 3, fila I6: `01-Marco-De-Referencia/Caso-De-Estudio.md`, sección 3.3 |
| 10 | Que casi todo se compila por ruta desde `Ejemplos/` | b | — (`README.md` de ID-1, «compila por su ruta») |
| 11 | Cómo toma su política un controlador nuevo | b | — (`README.md` de ID-1: la matriz como convención, en `PoliticasDeLaMatriz.cs`) |
| 12 | Cómo correr una sola prueba de base | c | — (`dotnet test --filter`) |
| 13 | Si PdC-1 acepta una rama además de una etiqueta | c | — (`git clone --branch` acepta rama; no se probó) |

Las preguntas 9 a 13 son de seguir construyendo, no de levantar, y costaron unos 14 minutos: el traspaso dice cómo levantar el sistema, pero no cómo se trabaja en su código.

## 4. La pieza: rojo y verde

HC-10, primer criterio (`01-Marco-De-Referencia/Caso-De-Estudio.md`, sección 3.3): el tramo recién dado de alta existe sin línea, la capa no lo trae y avisa que le falta el dibujo. Es la más chica de I6 con código nuevo y una prueba. Sigue la forma de las consultas de ID-1: `IConsultaDeLaCapa`, `ConsultaDeLaCapa`, `CapaController` con `GET /api/capa` y «Capa» en `PoliticasDeLaMatriz`; la prueba, `CapaDelCompromisoTests`, categoría `Base`. De ID-3 tomó sólo nombres (la ruta, el tipo `application/geo+json` y el encabezado `X-Tramos-Sin-Dibujo`), no código. El parche, en `pieza/`.

**Rojo** (13:04, antes del controlador): el alta da 201 y la ruta no existe.

```text
$ docker compose ... run --rm integracion ... dotnet test tests/ID-1.Tramos.WebAPI.Tests --filter FullyQualifiedName~CapaDelCompromiso
  Expected: OK
  But was:  NotFound
 > GET /api/capa
Total tests: 1
rc=1
```

**Verde** (13:05):

```text
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --filter FullyQualifiedName~CapaDelCompromiso
> GET /api/capa
  Passed El_tramo_recien_dado_de_alta_no_va_en_la_capa_y_la_capa_avisa_que_le_falta_el_dibujo [2 s]
Total tests: 1
rc=0
```

La evaluación aplicó el parche sobre `id1-i5` con `git apply --check` (rc 0, seis archivos) y lo comparó con ID-3: misma ruta, mismo tipo y mismo encabezado; la política que toma por convención es la misma «Lectura» (niveles 1, 2 y 4). Un comentario del parche nombra sólo los niveles 1 y 2.

## 5. La firma de recibido

Sobre la etiqueta `id1-i5`:

- [x] Levantó el sistema con PdC-1 desde un clon limpio: `desde-cero.sh` salió con 0 y `probar.sh` dio 96 de 96 (corrida A; también B).
- [x] Corrió la aceptación sobre una base nueva: ninguna en rojo; el informe sale con 1 por HC-7.3, HC-8.3, HC-9.1 y RNF-M.1 (corrida B).
- [x] Vio que el `README.md` de `id1-i3` e `id1-i4` describe I2 (D2) y las dos frases viejas de `id1-i5` (D3).
- [x] `grep -niE 'password|contraseña|secret|token' TRASPASO.md` sólo muestra el nombre `POSTGRES_PASSWORD` y la línea de la firma.
- [x] Abrió cada ADR de la sección 2 y cada fuente de la sección 3.

Recibido: el grupo que continúa, el 2026-12-22.

## 6. El veredicto

**Pasa con fallas.** Con el traspaso, el repositorio y el archivo de variables, el grupo levantó el sistema, comprobó cada dato de la firma y sumó una pieza de I6 sin romper lo anterior. Las fallas son las cinco preguntas de clase a: dos datos mal (309 y el commit de la corrida) y tres rutas que faltaban; ya están corregidas en el traspaso. Queda para la plantilla de traspaso de la guía 3, sin aplicar: una parte «Cómo se sigue construyendo» (el mapa del código, las convenciones que fallan en silencio, cómo correr una prueba sola y cómo verificar un cambio que no es una etiqueta); en la sección 1, el commit de la corrida aparte del de la etiqueta; y la regla de las rutas en el encabezado.
