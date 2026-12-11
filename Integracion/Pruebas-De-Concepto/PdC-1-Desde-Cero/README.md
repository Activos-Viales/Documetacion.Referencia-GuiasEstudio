# PdC-1 · Desde cero

**Estado:** construida el 2026-12-09 y corrida el 2026-12-10 (`SALIDA.md`). La última corrida, de las 05:28, sale de un clon limpio con la prueba del recorrido corregida: el sistema levanta, la base nace migrada y sembrada, `probar.sh` da 96 de 96 y, sobre una base nueva, las pruebas de integración pasan y `DesdeCero` da 5 de 5. La falla provocada que separa un volumen cargado corrió en la corrida anterior, de las 01:54: el guion se detiene en el paso 0. Desde las 06:14, el guion sale con 1 si falla un paso y sigue mostrando lo mismo (`SALIDA.md`, sección 7): se probó con una falla provocada en cada paso, y la corrida entera desde un clon limpio de `id1-i5` da `DesdeCero` 5 de 5 y sale con 0.

**Qué valida.** La primera cláusula del cierre del compromiso: «Desde otra computadora, con el sistema levantado con contenedores desde cero». Y el final del punto 4 de la definición de terminado del Plan: «el sistema completo levanta con contenedores desde cero». En la historia del caso, HC-9: con un clon limpio y un equipo sin datos previos, siguiendo los pasos del `README.md`, la base se crea, se migra y se siembra sin pasos a mano; el sistema recién levantado hace lo de HC-1 a HC-4; y cada escritura se prueba contra PostgreSQL con PostGIS de verdad.

**Qué la pasaría sin validar.** Un compose que encuentra la imagen o el volumen ya cargados. En el equipo donde se construyó todo, `up` levanta aunque falte un paso: la imagen ya está, y la base ya tiene sus tablas y sus datos de una corrida anterior. Mirar que el sistema responde no alcanza. Por eso la prueba se combina con dos cosas que un sistema cargado no tiene: un clon limpio, en un directorio nuevo, y la semilla dentro de las migraciones (EJ-N2.I), para que la base nazca completa sin ningún paso a mano. Lo que separa los dos casos es que la prueba mira, antes y después, qué existía.

| Lo que la prueba mira | Un sistema levantado desde cero | Un compose con imagen o volumen ya cargados |
| --- | --- | --- |
| Antes de empezar: el directorio, el volumen del proyecto y las imágenes con esa etiqueta | no existen | existen: la prueba se detiene |
| Las imágenes de la API y del panel | creadas después del inicio de la prueba, sin caché | más viejas que la prueba |
| Los volúmenes de la base y del anillo de claves | creados por este `up` | creados antes |
| La prueba `DesdeCero` sobre la base | se espera verde: la base trae sólo lo que sembraron las migraciones y el conjunto de ejemplo | rojo sólo si una corrida anterior de las pruebas escribió en ella; sobre un volumen cargado por un `up` sin pruebas, verde (medido: `SALIDA.md`, B.2) |

La última fila es la falla provocada del guion (paso 7, abajo): después de una primera vuelta, la prueba baja el sistema sin borrar el volumen, lo vuelve a levantar y corre la misma prueba de HC-9, que da rojo porque el tramo que da de alta ya existe. Ese rojo viene de lo que escribió la misma corrida, no de un volumen cargado de antes. Contra el modelo malo de arriba, lo que separa los dos casos son las tres primeras filas, y se midió (`SALIDA.md`, B): con un volumen cargado por un `up` sin pruebas, `DesdeCero` da verde en todo lo que mira de la base, y el guion se detiene en el paso 0 (`ALTO: hay un volumen previo`, rc 3). La fecha de los volúmenes del paso 3 se imprime, pero el guion no la compara con el inicio.

**El límite: «otra computadora».** La prueba corre en el mismo equipo donde se escribió el sistema, como un clon limpio en un directorio nuevo, con otro nombre de proyecto de Compose (`guias-id1-cero`), imágenes construidas sin caché y sin volumen ni imagen del sistema previos. No prueba otra máquina: las imágenes base (`mcr.microsoft.com/dotnet/sdk:10.0.403`, `mcr.microsoft.com/dotnet/aspnet:10.0.14` y `postgis/postgis:18-3.7`) ya están en el equipo y no se bajan, y nada del equipo, fuera de Docker y Git, se pone a prueba. La prueba en otra máquina es el ensayo de E4 entre pares de U-N6.5: otro practicante levanta el sistema con la guía de instalación.

**De qué se compone.** No construye código: usa el sistema de ID-1 de la etiqueta que se le pide, desde un clon.

| Parte | De dónde | Temas |
| --- | --- | --- |
| El sistema con Compose: la base, la API y el panel, y el arranque ordenado | EJ-N6.11, la carpeta de ID-1 (`Integracion/ID-1-Compromiso-Desde-Cero/`) | U-N6.5 |
| Las imágenes de la API y del panel | Los Dockerfile de ID-1, con la forma de EJ-N6.10 (`Ejemplos/Complementos/Entorno/EJ-N6.10/`) | U-N6.4 |
| PostGIS en un contenedor con un volumen nombrado | EJ-N6.6 (`Ejemplos/Complementos/Entorno/EJ-N6.6/`) | U-N6.2 |
| El esquema por migraciones y la semilla del catálogo | EJ-N2.I (`Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/`), que ID-1 compila por su ruta desde I5 | U-N2.3; U-N2.4 |
| Las claves en un archivo fuera del clon | EJ-N3.14 (`Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/`) | U-N3.5 |
| Las pruebas de HC-9: `probar.sh`, las de integración y `SistemaDesdeCeroTests` | ID-1, I5 | U-N5.4; U-N5.6 |

**Qué hace `pruebas/desde-cero.sh`, paso por paso.**
0. **Antes:** se detiene si ya existen el directorio, un volumen del proyecto o las imágenes `tramos-api` y `tramos-panel` con la etiqueta del archivo de variables.
1. **El clon limpio:** `git clone --branch` de la etiqueta pedida en el directorio nuevo, y muestra que `git status --short --ignored` está vacío y que no hay `bin`, `obj` ni archivos `.env`.
2. **Las imágenes, sin caché:** `build --no-cache`, y comprueba que cada imagen se creó después del inicio de la prueba.
3. **El sistema:** `up -d --wait`, y la fecha de creación de los dos volúmenes.
4. **Primera cláusula de HC-9:** con la cuenta de la API, las migraciones aplicadas, los recuentos de zonas, rutas, tramos y bacheos, los valores del catálogo y las rutas de la zona 1.
5. **Segunda cláusula:** `pruebas/probar.sh` de ID-1.
6. **Tercera cláusula:** baja el sistema con `down -v` y lo vuelve a levantar, porque `probar.sh` escribió en la base y `DesdeCero` la compara con la semilla; sobre esa base nueva, las pruebas de integración de ID-1 contra el PostGIS del sistema. Su código de salida es el de `integracion.sh`, que da 1 si falla alguna.
7. **La falla provocada:** `down` sin `-v`, `up` otra vez, y la prueba `DesdeCero` sobre el volumen ya cargado.
8. **Al terminar:** `down -v`, borra las dos imágenes y muestra que no quedan contenedores ni volúmenes del proyecto.

**El código de salida.** 0 si todo dio lo esperado; 3 si el guion se detuvo (`ALTO`); 1 si un paso falló y el guion siguió hasta el final: una consulta del paso 4, `probar.sh`, las pruebas de integración, un `up` o un volumen que falta, un paso 7 que no da rojo, o algo que el paso 8 no dejó limpio. Cada paso guarda su falla y el guion sale con ella al final, como `integracion.sh` de ID-1: lo que muestra es lo mismo.

**Cómo se corre.** Desde esta carpeta, con un archivo de variables fuera del repositorio: una copia de `.env.example` de ID-1 con las claves completas, `CUENTAS_DE_PRUEBA_CLAVE` incluida (ver `INSTALACION.md` de ID-1, sección 7), y en `ETIQUETA_ID1` una etiqueta que el equipo no tenga, porque la prueba exige que no haya imagen previa. La API y el panel se publican en los puertos `API_PUERTO` y `PANEL_PUERTO` de ese archivo. El directorio nuevo tiene que no existir.

```bash
bash pruebas/desde-cero.sh <dirección-del-repositorio> id1-i5 ../../../../cero ../../../../cero.env
```

Si el equipo pide límites de CPU y memoria para los contenedores, se le pasan como un archivo de Compose más, al final (`-f <archivo>`); al servicio de las pruebas de integración, en la variable `INTEGRACION_EXTRA`. Ninguno cambia un servicio. En un equipo cargado, la base puede tardar en arrancar o en apagarse después de sus guiones de inicio. Para el apagado, `compose.yaml` de ID-1 ya le da a la base `PGCTLTIMEOUT: "600"` (`SALIDA.md`, sección 8); el mismo archivo de límites puede alargar la espera del `healthcheck` (`healthcheck: {start_period: 600s}`, `SALIDA.md`, secciones 1 y 7).

**Datos.** Los del conjunto de ejemplo del caso de estudio, que siembra ID-1. ILUSTRATIVOS.
