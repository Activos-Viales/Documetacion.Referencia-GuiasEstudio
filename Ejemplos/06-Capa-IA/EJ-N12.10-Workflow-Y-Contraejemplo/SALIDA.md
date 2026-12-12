# EJ-N12.10 · Salida

Las pruebas sin modelo del ejemplo existente, en Lab-Documentos `19fa5b9` (ver `README.md`).

## Qué se corrió

- **Fecha:** 2026-12-09, de 19:16:24 a 19:16:50 UTC (16:16, hora de Argentina).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`), con `--user` y `HOME=/tmp`, 2 CPU y 4 GB, en una máquina Linux x86_64.
- **Sin modelo:** sólo `dotnet test --filter "Category!=LLM"`.
- **Cómo se corrió:** la carpeta de la guía se montó en sólo lectura y se copió dentro del contenedor a `/tmp/guia`, para no dejar `bin/` ni `obj/` en el clon; por eso las rutas de la salida empiezan con `/tmp/guia`. La orden de `README.md`, con la carpeta montada en `/guia`, no se capturó en esa forma.
- **Recortes:** sin las líneas en blanco.

## La orden

Desde la carpeta de la guía de la capa de IA (`Guides/IA/Dot-Net-Integration-AI-Layer-Guide/`):

```bash
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/guia -w /guia/Examples/10-Workflow-Y-Contraejemplo \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM" --logger "console;verbosity=normal"
```

## La salida

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Restored /tmp/guia/Examples/_Comun/MovilidadUrbana.Dominio/MovilidadUrbana.Dominio.csproj (in 73 ms).
  Restored /tmp/guia/Examples/_Comun/MovilidadUrbana.Asistente.Comun/MovilidadUrbana.Asistente.Comun.csproj (in 5.75 sec).
  Restored /tmp/guia/Examples/10-Workflow-Y-Contraejemplo/10-Workflow-Y-Contraejemplo.csproj (in 8.19 sec).
  MovilidadUrbana.Dominio -> /tmp/guia/Examples/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /tmp/guia/Examples/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  10-Workflow-Y-Contraejemplo -> /tmp/guia/Examples/10-Workflow-Y-Contraejemplo/bin/Debug/net10.0/10-Workflow-Y-Contraejemplo.dll
Test run for /tmp/guia/Examples/10-Workflow-Y-Contraejemplo/bin/Debug/net10.0/10-Workflow-Y-Contraejemplo.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Total tests: 11
     Passed: 11
 Total time: 7.5112 Seconds
```

Las 11, por nombre, con las dos líneas que imprime la prueba de las trampas de los *executors*:

```text
declarado: salida=localidad: Goya; error=(ninguno)
sin declarar: salida=(ninguna); error=InvalidOperationException: Cannot output object of type String. Expecting one of [].
  Passed Invariantes_DetectanRehidratadoDistinto_YCheckpointsDeMenos [8 ms]
  Passed ConYieldDeclarado_Funciona [88 ms]
  Passed SinDeclararYield_CompilaYFallaAlEjecutar [4 ms]
  Passed Estimulo_ValoresDeCatalogo_YNegativosDeclarados [11 ms]
  Passed Funcion_RechazaElMedioFueraDeCatalogo_ConElMismoValidarPaso [6 ms]
  Passed Funcion_SinRespuestas_QuedaIncompletaEnElPaso1 [1 ms]
  Passed Entrada_e01 [3 s]
  Passed Entrada_e02 [993 ms]
  Passed Entrada_e03 [1 s]
  Passed Entrada_e04 [924 ms]
  Passed Workflow_EmiteUnCheckpointPorSuperstep [5 ms]
```

## Qué mirar

- Las cuatro `Entrada_e0n` son una por entrada de `Entradas.Leer()` (`Pruebas/WorkflowYFuncionTests.cs`, L12), sin modelo.
- `SinDeclararYield_CompilaYFallaAlEjecutar` es una falla provocada del propio ejemplo: un *executor* que no declara lo que emite compila y falla al ejecutar («Cannot output object of type String. Expecting one of []»).
