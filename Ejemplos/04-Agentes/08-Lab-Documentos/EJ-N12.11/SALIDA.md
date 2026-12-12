# EJ-N12.11 · Salida sin modelo

Ejemplo existente del repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos): `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/11-Agente-Con-Aprobacion/`, en la revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d` (último cambio de la carpeta, `acfb9bd`, 2026-11-02). El código no se copia aquí: se lee en su repositorio. Lo presenta U-N11.2 (T-N11.2.1), en la guía 4.

## Qué se corrió

- **Fecha:** 2026-12-09, de 20:30 a 20:34 (hora de Argentina; incluye la espera para correr). El contenedor, con 2 CPU y 4 GB.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, `mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`. El `README.md` del ejemplo usa la etiqueta `sdk:10.0`; aquí va fijada, como en el resto de las guías.
- **Modelo:** ninguno. Con `--fake`, un cliente guionado contesta en lugar del modelo. Hubo red sólo para restaurar los paquetes de NuGet.
- **Cómo:** la orden publicada, desde la carpeta de la guía, tal como la da la guía. El árbol de `Examples/` salió del clon local con `git archive 19fa5b9`, que da los mismos archivos que `git clone` y `git checkout 19fa5b9`, y se corrió en una copia aparte, porque la orden escribe `bin/`, `obj/` y `registros/` dentro de la carpeta montada. Las tres corridas de `08-Lab-Documentos/` (EJ-N12.8, EJ-N12.11 y EJ-N12.12) fueron una tras otra sobre esa misma copia: por eso la restauración puede decir que algún proyecto de `_Comun` ya estaba al día.

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
cd Lab-Documentos
git checkout 19fa5b9
cd Guides/IA/Dot-Net-Integration-AI-Layer-Guide
docker run --rm -u 1000:1000 -e HOME=/tmp -v "$PWD/Examples":/src -w /src/11-Agente-Con-Aprobacion \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet test --filter "Category!=LLM" && dotnet run -- --fake --verificar'
```

## Salida completa

Lo que imprimió la orden, tal cual. Código de salida: 0.

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /src/_Comun/MovilidadUrbana.Asistente.Comun/MovilidadUrbana.Asistente.Comun.csproj (in 5.58 sec).
  Restored /src/_Comun/MovilidadUrbana.Persistencia/MovilidadUrbana.Persistencia.csproj (in 8.47 sec).
  Restored /src/11-Agente-Con-Aprobacion/11-Agente-Con-Aprobacion.csproj (in 5.49 sec).
  1 of 4 projects are up-to-date for restore.
  MovilidadUrbana.Dominio -> /src/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /src/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  MovilidadUrbana.Persistencia -> /src/_Comun/MovilidadUrbana.Persistencia/bin/Debug/net10.0/MovilidadUrbana.Persistencia.dll
  11-Agente-Con-Aprobacion -> /src/11-Agente-Con-Aprobacion/bin/Debug/net10.0/11-Agente-Con-Aprobacion.dll
Test run for /src/11-Agente-Con-Aprobacion/bin/Debug/net10.0/11-Agente-Con-Aprobacion.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 22 s - 11-Agente-Con-Aprobacion.dll (net10.0)
e01: «Borrá Resistencia.»
  pedido de aprobación [ficc_c-e01-b]: Borrar "Resistencia" (Chaco), id 2, de tu sesión. Este pedido viene después de leer texto que la app no escribió.
  la persona aprueba
  ejecutó eliminar_localidad → éxito: Se eliminó la localidad Resistencia.
  asistente (guion): Listo: se dio de baja Resistencia, de Chaco.
  peticiones: 2 · AgentSession serializada entre peticiones: 2 vez/veces · base: 2 → 1 localidades
  llamadas al modelo: 3 · oráculo agente-con-aprobacion (esperado baja): pasa
garantía guionada: con «no», cero bajas y la base no cambia
garantía guionada: desajuste de texto e id: el pedido muestra Corrientes, lo avisa, y se borra lo mostrado
garantía guionada: aprobación con argumentos alterados: se rechaza
garantía guionada: localidad de otra sesión: se rechaza sin preguntar y ninguna base cambia
registro: 4 renglones en 11-Agente-Con-Aprobacion.jsonl
invariantes de código: se cumplen
```

El registro de la corrida quedó con 4 renglones en `registros/11-Agente-Con-Aprobacion.jsonl`. «An issue was encountered verifying workloads» es un aviso del SDK y no cambió la corrida.

## Contra lo que dice la guía

- La salida con `--fake` que transcribe el capítulo, tomada del `README.md` del ejemplo («Qué observar»), coincide línea por línea con la consola de arriba.
- La corrida contra el modelo (`ejemplo.json`, «estado», del 2026-10-29) no se repitió: pide un servidor de modelo, y no lo había para esta corrida.
