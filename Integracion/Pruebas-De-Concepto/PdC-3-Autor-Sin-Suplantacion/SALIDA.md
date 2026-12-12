# PdC-3 · Autor sin suplantación — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado](#2-resultado)
3. [Lo que esta corrida no prueba](#3-lo-que-esta-corrida-no-prueba)
4. [Salida completa](#4-salida-completa)
5. [Cómo se reproduce](#5-cómo-se-reproduce)

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 20:07 a 20:08 (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) para compilar y probar, y la base del sistema de ID-1, `postgis/postgis:18-3.7` (`sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`).
- **Dónde:** en el servicio `integracion` de ID-1 (`Integracion/ID-1-Compromiso-Desde-Cero/pruebas/integracion.yaml`), con el sistema de ID-1 en I4 levantado desde cero, el mismo de `SALIDA-I4.md`. Las pruebas levantan la API de ID-1 dentro de su proceso (WebApplicationFactory) contra una base de pruebas propia en ese servidor, con la cuenta de administración, porque cada prueba la borra y la vuelve a crear.
- **Código:** `tests/PdC-3.Tramos.Autor.Tests`, que compone por su ruta, sin copiarlas, las cuatro pruebas del autor de ID-1 (`tests/ID-1.Tramos.WebAPI.Tests/Api/AutorDelCompromisoTests.cs`, con su base `ApiConBase.cs`) contra la API de ID-1, y les suma lo propio: el modelo malo (`ModeloMalo.cs`), la prueba débil y el nivel 1 con un autor falso (`PdC3Tests.cs`).
- **El modelo malo** es la API de ID-1 entera con una sola diferencia, dentro de la prueba: el autor sale del campo `autor` del cuerpo del pedido, si viene, en lugar de la sesión. El código de ID-1 no cambia.
- **Las claves** se generaron al azar para la corrida, fuera del clon; las de las cuentas de la prueba, dentro de cada corrida. No aparecen aquí. Los nombres de cuenta (`operador`, `consulta`, `otra.persona`, `siembra.de.prueba`) son ILUSTRATIVOS.

## 2. Resultado

`probar.sh` salió con 0: la corrida 1 falló en sus cuatro pruebas, y la 2 y la 3 pasaron.

| Corrida | Contra qué | Pruebas | Resultado |
| --- | --- | --- | --- |
| 1 | El modelo malo (el autor del cuerpo) | Las cuatro del autor de ID-1: alta y modificación del tramo y del bacheo, cada una con «otra.persona» en el cuerpo | **4 en rojo**: la base guardó «otra.persona» donde la sesión era «operador», y la API lo devolvió así en la trazabilidad |
| 2 | El mismo modelo malo | La prueba débil: «la columna del autor no está vacía» | **En verde**: el tramo quedó a nombre de «otra.persona», y la prueba no lo ve |
| 3 | La API de ID-1 tal cual | Las mismas cuatro, y el nivel 1 que manda en el cuerpo el nombre de una cuenta de carga | **5 en verde**: el autor es el de la sesión en las cuatro escrituras, y el nivel 1 recibe 403 en el alta del tramo y del bacheo sin dejar filas |

**Qué la pasaría sin validar:** una prueba de columna no vacía. La corrida 2 lo muestra: pasa contra el modelo malo. Lo que la separa es comparar el autor con el nombre de la cuenta de la sesión, en las cuatro escrituras, en la base y en la API, con un autor falso en el cuerpo (corridas 1 y 3).

## 3. Lo que esta corrida no prueba

- **La pata de QGIS** (EJ-N9.4: el técnico que edita desde QGIS firma con su propia cuenta) es de I6: A CONSTRUIR. La base ya tiene el disparador que la haría cumplir; la prueba que lo usa con `tramos_app` es la suite `CuentaDeLaApp` de ID-1 (`SALIDA-I4.md`).
- **El panel:** las pruebas van a la API. Que el panel no tiene otro camino a los datos es de PdC-2.
- **La identidad misma:** si la cuenta de una persona la usa otra, la base guarda el nombre de la cuenta (el límite de EJ-N3.15).

## 4. Salida completa

```text
20:07:34
$ docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion bash /repo/Integracion/Pruebas-De-Concepto/PdC-3-Autor-Sin-Suplantacion/pruebas/probar.sh
 Container guias-id1-4b-db-1 Running 
 Container guias-id1-4b-db-1 Waiting 
 Container guias-id1-4b-db-1 Healthy 
 Container guias-id1-4b-integracion-run-77f16b51dea8 Creating 
 Container guias-id1-4b-integracion-run-77f16b51dea8 Created 
$ dotnet build PdC-3-Autor-Sin-Suplantacion.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:23.55

=== 1. El modelo malo: la API toma el autor del cuerpo (se espera rojo)

$ dotnet test PdC-3-Autor-Sin-Suplantacion.slnx --no-build --filter "FullyQualifiedName~ElModeloMalo" --logger "console;verbosity=normal"
  Failed El_alta_del_bacheo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [4 s]
  Error Message:
Assert.That(fila.AutorDelAlta, Is.EqualTo(autorDelAlta))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(autorDeLaModificacion))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
Assert.That(api.GetProperty("autorDelAlta").GetString(), Is.EqualTo(autorDelAlta))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
Assert.That(api.GetProperty("autorDeLaModificacion").GetString(), Is.EqualTo(autorDeLaModificacion))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
 Bacheos 195ef780-8747-4e70-b73e-1c41c9483bcc en la base: alta otra.persona 2026-12-09T23:08:10.0375610+00:00; modificación otra.persona 2026-12-09T23:08:10.0375610+00:00
  Failed El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [742 ms]
  Error Message:
Assert.That(fila.AutorDelAlta, Is.EqualTo(autorDelAlta))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(autorDeLaModificacion))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
Assert.That(api.GetProperty("autorDelAlta").GetString(), Is.EqualTo(autorDelAlta))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
Assert.That(api.GetProperty("autorDeLaModificacion").GetString(), Is.EqualTo(autorDeLaModificacion))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
 Tramos 73852431-98c6-464c-9c82-4ce950356c32 en la base: alta otra.persona 2026-12-09T23:08:10.9221070+00:00; modificación otra.persona 2026-12-09T23:08:10.9221070+00:00
  Failed La_modificacion_del_bacheo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [684 ms]
  Error Message:
Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(autorDeLaModificacion))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
Assert.That(api.GetProperty("autorDeLaModificacion").GetString(), Is.EqualTo(autorDeLaModificacion))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
 Bacheos c27e481e-e98d-4385-926a-e67b8528130f en la base: alta siembra.de.prueba 2026-12-09T23:08:11.5605510+00:00; modificación otra.persona 2026-12-09T23:08:11.6156190+00:00
  Failed La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [1 s]
  Error Message:
Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(autorDeLaModificacion))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
Assert.That(api.GetProperty("autorDeLaModificacion").GetString(), Is.EqualTo(autorDeLaModificacion))
  Expected string length 8 but was 12. Strings differ at index 1.
  Expected: "operador"
  But was:  "otra.persona"
 Tramos e9b4af31-91ea-47c0-ba71-4f85c91de8a8 en la base: alta siembra.de.prueba 2026-12-09T23:08:12.4263350+00:00; modificación otra.persona 2026-12-09T23:08:13.2142520+00:00
  Passed La_columna_del_autor_no_esta_vacia [604 ms]
pruebas en rojo: 4 de 4

=== 2. La prueba débil, «el autor no está vacío», contra el mismo modelo malo (pasa: no alcanza)

$ dotnet test PdC-3-Autor-Sin-Suplantacion.slnx --no-build --filter "FullyQualifiedName~LaPruebaDebilContraElModeloMalo" --logger "console;verbosity=normal"
  Passed La_columna_del_autor_no_esta_vacia [3 s]

=== 3. La API de ID-1 tal cual, y el nivel 1 con un autor falso (se espera verde)

$ dotnet test PdC-3-Autor-Sin-Suplantacion.slnx --no-build --filter "FullyQualifiedName~ElModeloBueno|FullyQualifiedName~ElNivel1ConAutorFalso" --logger "console;verbosity=normal"
  Passed El_alta_del_bacheo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [14 s]
  Passed El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [3 s]
  Passed La_modificacion_del_bacheo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [558 ms]
  Passed La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [483 ms]
  Passed No_da_de_alta_ni_modifica_aunque_el_cuerpo_diga_que_es_de_carga [696 ms]

resultado: 1 → código 1 y 4 en rojo (se esperan 4); 2 → código 0 (se espera 0); 3 → código 0 (se espera 0)
rc pdc3=0
20:08:46
```

## 5. Cómo se reproduce

Con el sistema de ID-1 en I4 levantado desde cero (ver `Integracion/ID-1-Compromiso-Desde-Cero/SALIDA-I4.md` §5), desde `Integracion/ID-1-Compromiso-Desde-Cero`:

```bash
UID_GID=$(id -u):$(id -g) docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml \
  run --rm integracion bash /repo/Integracion/Pruebas-De-Concepto/PdC-3-Autor-Sin-Suplantacion/pruebas/probar.sh
```
