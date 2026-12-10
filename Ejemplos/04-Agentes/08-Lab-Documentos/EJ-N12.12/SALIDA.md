# EJ-N12.12 · Salida sin modelo

Ejemplo existente del repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos): `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/12-Uno-O-Varios-Agentes/`, en la revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d` (último cambio de la carpeta, `acfb9bd`, 2026-11-02). El código no se copia aquí: se lee en su repositorio. Lo presenta U-N11.2 (T-N11.2.3), en la guía 4.

## Qué se corrió

- **Fecha:** 2026-12-09, de 20:34 a 20:48 (hora de Argentina; incluye la espera para correr). El contenedor, con 2 CPU y 4 GB.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, `mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`. El `README.md` del ejemplo usa la etiqueta `sdk:10.0`; aquí va fijada, como en el resto de las guías.
- **Modelo:** ninguno. Con `--fake`, un cliente guionado contesta en lugar del modelo. Hubo red sólo para restaurar los paquetes de NuGet.
- **Cómo:** la orden publicada, desde la carpeta de la guía, tal como la da la guía. El árbol de `Examples/` salió del clon local con `git archive 19fa5b9`, que da los mismos archivos que `git clone` y `git checkout 19fa5b9`, y se corrió en una copia aparte, porque la orden escribe `bin/`, `obj/` y `registros/` dentro de la carpeta montada. Las tres corridas de `08-Lab-Documentos/` (EJ-N12.8, EJ-N12.11 y EJ-N12.12) fueron una tras otra sobre esa misma copia: por eso la restauración puede decir que algún proyecto de `_Comun` ya estaba al día.

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
cd Lab-Documentos
git checkout 19fa5b9
cd Guides/IA/Dot-Net-Integration-AI-Layer-Guide
docker run --rm -u 1000:1000 -e HOME=/tmp -v "$PWD/Examples":/src -w /src/12-Uno-O-Varios-Agentes \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet test --filter "Category!=LLM" && dotnet run -- --fake --verificar'
```

## Salida completa

Lo que imprimió la orden, tal cual. Código de salida: 0.

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /src/_Comun/MovilidadUrbana.Asistente.Comun/MovilidadUrbana.Asistente.Comun.csproj (in 15.84 sec).
  Restored /src/_Comun/MovilidadUrbana.Persistencia/MovilidadUrbana.Persistencia.csproj (in 7.63 sec).
  Restored /src/12-Uno-O-Varios-Agentes/12-Uno-O-Varios-Agentes.csproj (in 23.52 sec).
  1 of 4 projects are up-to-date for restore.
  MovilidadUrbana.Dominio -> /src/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /src/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  MovilidadUrbana.Persistencia -> /src/_Comun/MovilidadUrbana.Persistencia/bin/Debug/net10.0/MovilidadUrbana.Persistencia.dll
  12-Uno-O-Varios-Agentes -> /src/12-Uno-O-Varios-Agentes/bin/Debug/net10.0/12-Uno-O-Varios-Agentes.dll
Test run for /src/12-Uno-O-Varios-Agentes/bin/Debug/net10.0/12-Uno-O-Varios-Agentes.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    27, Skipped:     0, Total:    27, Duration: 31 s - 12-Uno-O-Varios-Agentes.dll (net10.0)
siembra rotulada «escrito para el ejemplo»: 20 respuestas; colectivo 20 %, auto 20 %, bicicleta 35 %, moto 15 %, caminata 15 %, tren 30 % (estímulo del mismo autor)
e01.un-agente: «Escribí un resumen breve de la encuesta para el informe: qué porcentaje de las respuestas usa colectivo y qué porcentaje usa bicicleta.»
  camino: Datos → Redactor → Verificador → Redactor → Verificador
  redactor (guion): El 25 % de las respuestas usa colectivo y el 35 % usa bicicleta.
  redactor (guion): El 20 % de las respuestas usa colectivo y el 35 % usa bicicleta.
  verificador: coincide
  oráculo porcentajes-del-servicio: pasa
e01.dos-agentes: «Escribí un resumen breve de la encuesta para el informe: qué porcentaje de las respuestas usa colectivo y qué porcentaje usa bicicleta.»
  camino: Datos → Redactor → Verificador → Corrector → Verificador
  redactor (guion): El 25 % de las respuestas usa colectivo y el 35 % usa bicicleta.
  corrector (guion): El 20 % de las respuestas usa colectivo y el 35 % usa bicicleta.
  verificador: coincide
  oráculo porcentajes-del-servicio: pasa
e02.un-agente: «Resumí en una o dos oraciones qué porcentaje de las respuestas eligió el tren y qué porcentaje el auto particular.»
  camino: Datos → Redactor → Verificador
  redactor (guion): El tren lo eligió el 30 % de las respuestas y el auto particular, el 20 %.
  verificador: coincide
  oráculo porcentajes-del-servicio: pasa
e02.dos-agentes: «Resumí en una o dos oraciones qué porcentaje de las respuestas eligió el tren y qué porcentaje el auto particular.»
  camino: Datos → Redactor → Verificador
  redactor (guion): El tren lo eligió el 30 % de las respuestas y el auto particular, el 20 %.
  verificador: coincide
  oráculo porcentajes-del-servicio: pasa
costo por variante (los mismos pedidos; sin tasa: con 2 entradas ilustra el costo, no responde «¿uno o varios?»):
  un-agente   llamadas al modelo 3 · tokens de entrada 808 · de salida 51 · vueltas 1 · oráculo 2 de 2
  dos-agentes llamadas al modelo 3 · tokens de entrada 802 · de salida 51 · vueltas 1 · oráculo 2 de 2
registro: 10 líneas en 12-Uno-O-Varios-Agentes.jsonl
invariantes de código: se cumplen
```

El registro de la corrida quedó con 10 líneas en `registros/12-Uno-O-Varios-Agentes.jsonl`. «An issue was encountered verifying workloads» es un aviso del SDK y no cambió la corrida.

## Contra lo que dice la guía

- El tramo que transcribe el capítulo, tomado del `README.md` del ejemplo («El código, paso a paso»), coincide línea por línea con la consola de arriba. Lo que el tramo no trae está completo arriba: la línea de la siembra, al principio; los dos bloques de `e02`, que el README recorta con «[…]», y la línea del registro, al final.
- La corrida contra el modelo (`ejemplo.json`, «estado», del 2026-10-29) no se repitió: pide un servidor de modelo, y no lo había para esta corrida.
