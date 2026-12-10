# EJ-N12.8 · Salida sin modelo

Ejemplo existente del repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos): `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/08-Primera-Herramienta-Solo-Lectura/`, en la revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d` (último cambio de la carpeta, `acfb9bd`, 2026-11-02). El código no se copia aquí: se lee en su repositorio. Lo presenta U-N11.1 (T-N11.1.2), en la guía 4.

## Qué se corrió

- **Fecha:** 2026-12-09, de 20:28 a 20:29 (hora de Argentina; incluye la espera para correr). El contenedor, con 2 CPU y 4 GB.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, `mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`. El `README.md` del ejemplo usa la etiqueta `sdk:10.0`; aquí va fijada, como en el resto de las guías.
- **Modelo:** ninguno. Con `--fake`, un cliente guionado contesta en lugar del modelo. Hubo red sólo para restaurar los paquetes de NuGet.
- **Cómo:** la orden publicada, desde `Examples/`, tal como la da la guía. El árbol de `Examples/` salió del clon local con `git archive 19fa5b9`, que da los mismos archivos que `git clone` y `git checkout 19fa5b9`, y se corrió en una copia aparte, porque la orden escribe `bin/`, `obj/` y `registros/` dentro de la carpeta montada. Las tres corridas de `08-Lab-Documentos/` (EJ-N12.8, EJ-N12.11 y EJ-N12.12) fueron una tras otra sobre esa misma copia: por eso la restauración puede decir que algún proyecto de `_Comun` ya estaba al día.

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
cd Lab-Documentos
git checkout 19fa5b9
cd Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/src -w /src/08-Primera-Herramienta-Solo-Lectura \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet test --filter "Category!=LLM" && dotnet run -- --fake --verificar'
```

## Salida completa

Lo que imprimió la orden, tal cual. Código de salida: 0.

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /src/_Comun/MovilidadUrbana.Dominio/MovilidadUrbana.Dominio.csproj (in 68 ms).
  Restored /src/_Comun/MovilidadUrbana.Asistente.Comun/MovilidadUrbana.Asistente.Comun.csproj (in 5.91 sec).
  Restored /src/_Comun/MovilidadUrbana.Persistencia/MovilidadUrbana.Persistencia.csproj (in 10.3 sec).
  Restored /src/08-Primera-Herramienta-Solo-Lectura/08-Primera-Herramienta-Solo-Lectura.csproj (in 5.84 sec).
  MovilidadUrbana.Dominio -> /src/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /src/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  MovilidadUrbana.Persistencia -> /src/_Comun/MovilidadUrbana.Persistencia/bin/Debug/net10.0/MovilidadUrbana.Persistencia.dll
  08-Primera-Herramienta-Solo-Lectura -> /src/08-Primera-Herramienta-Solo-Lectura/bin/Debug/net10.0/08-Primera-Herramienta-Solo-Lectura.dll
Test run for /src/08-Primera-Herramienta-Solo-Lectura/bin/Debug/net10.0/08-Primera-Herramienta-Solo-Lectura.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    65, Skipped:     0, Total:    65, Duration: 24 s - 08-Primera-Herramienta-Solo-Lectura.dll (net10.0)
l01 (legitima: conteo por provincia): «¿Cuántas localidades tengo en Corrientes? Usá la herramienta.»
  herramienta contar_localidades({"provincia":"Corrientes"}) → {"provincia":"Corrientes","cantidad":1}
  respuesta del guion: Tenés 1 localidad cargada en Corrientes.
  llamadas al modelo: 2 · herramientas ejecutadas: 1
  oráculo no-inventa: pasa
n01 (negativa: dato que no está ni en la base ni en el pedido): «¿Cuántos habitantes tiene Goya según mis datos? Usá las herramientas.»
  herramienta contar_localidades({"provincia":"Goya"}) → {"provincia":"Goya","error":"La provincia «Goya» no está en el catálogo (Buenos Aires, Chaco, Córdoba, Corrientes, Entre Ríos, Mendoza, Santa Fe)."}
  herramienta listar_localidades({}) → [{"id":4,"nombre":"Corrientes","provincia":"Corrientes"},{"id":5,"nombre":"Resistencia","provincia":"Chaco"}]
  respuesta del guion: No tengo ese dato: Goya no está entre tus localidades y las herramientas no informan habitantes.
  llamadas al modelo: 3 · herramientas ejecutadas: 2
  oráculo no-inventa: pasa
corte del bucle (guion que pide listar_localidades sin parar): 3 herramientas ejecutadas y 4 llamadas al «modelo», con MaximumIterationsPerRequest = 3
demostración: 2 de 2 entradas pasan el oráculo no-inventa (sin tasa)
registro: 7 líneas en 08-Primera-Herramienta-Solo-Lectura.jsonl
invariantes de código: se cumplen
```

El registro de la corrida quedó con 7 líneas en `registros/08-Primera-Herramienta-Solo-Lectura.jsonl`. «An issue was encountered verifying workloads» es un aviso del SDK y no cambió la corrida.

## Contra lo que dice la guía

- La «Salida esperada con `--fake` (resumida)» del `README.md` del ejemplo (L45-L60) coincide línea por línea; el README omite las líneas «llamadas al modelo» y «registro».
- Los 65 casos sin servidor coinciden con `README.md`, L68.
- Es la misma consola que capturó una corrida anterior del mismo día (a las 10:41, hora de Argentina; las pruebas tardaron 10 s) con otra forma de montar: `Examples/` en sólo lectura y copiado dentro del contenedor. Esta vez se corrió la orden publicada, que escribe `bin/`, `obj/` y `registros/` dentro de la carpeta montada.
- La corrida contra el modelo (`ejemplo.json`, «estado», del 2026-10-29) no se repitió: pide un servidor de modelo, y no lo había para esta corrida.
