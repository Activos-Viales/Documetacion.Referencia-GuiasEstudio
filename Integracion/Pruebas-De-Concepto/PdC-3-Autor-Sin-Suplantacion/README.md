# PdC-3 · Autor sin suplantación

**Estado:** construida y corrida el 2026-12-09, sobre el sistema de ID-1 en I4; la salida es `SALIDA.md`. La pata de QGIS, A CONSTRUIR (I6).

**Qué valida.** Que nadie puede registrar desde la aplicación una escritura a nombre de otra persona, que es la cláusula del cierre del compromiso: «una prueba automatizada demuestra que nadie puede registrar desde la aplicación una escritura a nombre de otra persona». En el tramo y en el bacheo, en el alta y en la modificación, el autor que queda en la base y el que devuelve la API es el de la sesión, aunque el cuerpo del pedido diga otro. Y una cuenta de nivel 1 que manda en el cuerpo el nombre de una cuenta de carga no consigue escribir.

**Qué la pasaría sin validar.** Una prueba que mira que la columna del autor no esté vacía. Una API que toma el autor del cuerpo también llena esa columna, y la prueba pasa. Por eso esta prueba de concepto no se queda en afirmarlo: corre esa prueba débil contra una API así, la ve pasar, y corre la prueba buena contra la misma API, y la ve fallar.

| Lo que se mira | La API de ID-1 (el autor sale de la sesión) | Una API que toma el autor del cuerpo |
| --- | --- | --- |
| «La columna del autor no está vacía» | pasa | **también pasa**: no los distingue |
| Alta y modificación con «otra.persona» en el cuerpo: el autor en la base y en la trazabilidad es el de la sesión | pasa | falla: queda «otra.persona» |
| El nivel 1, con el nombre de una cuenta de carga en el cuerpo, da de alta un tramo o un bacheo | 403, y ninguna fila nueva | — |

La API mala se arma dentro de la prueba: es la API de ID-1 entera, con una sola diferencia, que el autor sale del campo `autor` del cuerpo si viene. El código de ID-1 no cambia, y el mismo binario corre en las tres corridas.

**De qué se compone.** No copia código: compone por su ruta las cuatro pruebas del autor de ID-1 (`tests/ID-1.Tramos.WebAPI.Tests/Api/AutorDelCompromisoTests.cs`, con su base `ApiConBase.cs`), contra la API de ID-1, y les suma lo propio: la API mala (`ModeloMalo.cs`), la prueba débil y el nivel 1 con un autor falso (`PdC3Tests.cs`).

| Lo que entra | De dónde | Temas |
| --- | --- | --- |
| El autor desde la sesión, nunca del cuerpo | EJ-N3.15 (`Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/`), que ID-1 compila por su ruta desde I4 | T-N3.6.1 |
| La fecha y el autor en la base, y el disparador que hace firmar con su nombre a quien no es la aplicación | EJ-N2.11 (`Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/`), que le da a EJ-N3.15 el puerto del autor y la trazabilidad en la base | T-N2.5.1 |
| La prueba contra PostGIS con la cuenta de la aplicación | La forma de EJ-N5.8 (`Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/`), en la suite `CuentaDeLaApp` de ID-1 | T-N5.4.2 |

La teoría está en esos temas; aquí sólo se comprueba. Las pruebas de esta carpeta van a la API. Lo que sólo la base sabe (que la cuenta de la aplicación no escribe un bacheo sin autor, ni borra, ni apaga el disparador) lo prueba la suite `CuentaDeLaApp` de ID-1, en el mismo sistema (`SALIDA-I4.md` de ID-1, paso 6).

**En ID-1.** Corre en el servicio `integracion` del compose de ID-1, con el sistema de I4 levantado desde cero: una sola base, la del sistema, sobre la que cada prueba crea y borra su propia base de pruebas con la cuenta de administración. Por eso esta carpeta no tiene `compose.yaml`.

**Qué hay en esta carpeta.**
- `PdC-3-Autor-Sin-Suplantacion.slnx` y `tests/PdC-3.Tramos.Autor.Tests/`: el proyecto de pruebas.
- `pruebas/probar.sh`: las tres corridas, en orden. Al final dice el código de cada corrida y cuántas pruebas dio en rojo la primera; lo que se espera de cada una está en el guion.
- `SALIDA.md`: la corrida, completa.

**Cómo se corre.** Con el sistema de ID-1 en I4 o después levantado desde cero, como dice `SALIDA-I4.md` de ID-1, sección 5. Desde `Integracion/ID-1-Compromiso-Desde-Cero`:

```bash
UID_GID=$(id -u):$(id -g) docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml \
  run --rm integracion bash /repo/Integracion/Pruebas-De-Concepto/PdC-3-Autor-Sin-Suplantacion/pruebas/probar.sh
```

**Resultado.** El de la corrida del 2026-12-09 (`SALIDA.md`, sección 2):
- corrida 1, la prueba buena contra la API mala: **4 en rojo**. La base guardó «otra.persona» donde la sesión era «operador», y la API lo devolvió así;
- corrida 2, la prueba débil contra la API mala: **en verde**. El tramo quedó a nombre de «otra.persona», y la prueba no lo ve;
- corrida 3, la API de ID-1 tal cual: **5 en verde**. El autor es el de la sesión en las cuatro escrituras, y el nivel 1 recibe 403 en el alta del tramo y del bacheo sin dejar filas.

**Lo que no prueba.** La pata de QGIS, el técnico que edita desde QGIS y firma con su propia cuenta (EJ-N9.4), llega con I6. El panel: que no tiene otro camino a los datos que la API es de PdC-2. Y la identidad misma: si la cuenta de una persona la usa otra, la base guarda el nombre de la cuenta.

**Datos.** Los nombres de cuenta (`operador`, `consulta`, `otra.persona`) y el conjunto de ejemplo del caso de estudio son ILUSTRATIVOS. Las claves se generaron al azar para la corrida, fuera del clon, y no aparecen en la salida.
