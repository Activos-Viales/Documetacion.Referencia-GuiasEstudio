# EJ-N12.15 · Salida

Las pruebas sin modelo del ejemplo existente, en Lab-Documentos `19fa5b9` (ver `README.md`).

## Qué se corrió

- **Fecha:** 2026-12-09, de 18:47:29 a 18:47:41 UTC (15:47, hora de Argentina).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); `dotnet --version` = `10.0.403`. Con `--user` y `HOME=/tmp`, 2 CPU y 4 GB, en una máquina Linux x86_64.
- **Sin modelo:** sólo `dotnet test --filter "Category!=LLM"`; la red, sólo para restaurar los paquetes.
- **Cómo se corrió:** `Examples/` se montó en sólo lectura y se copió dentro del contenedor a `/tmp/ld`, para no dejar `bin/` ni `obj/` en el clon; por eso las rutas de la salida empiezan con `/tmp/ld`. La orden de `README.md`, con la carpeta montada en `/src`, no se capturó en esa forma.

## La orden

Desde `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/`:

```bash
docker run --rm -u "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/src -w /src/15-Pruebas-Y-Evaluacion \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"
```

## La salida, completa

```text
  Determining projects to restore...
  Restored /tmp/ld/_Comun/MovilidadUrbana.Dominio/MovilidadUrbana.Dominio.csproj (in 76 ms).
  Restored /tmp/ld/_Comun/MovilidadUrbana.Asistente.Comun/MovilidadUrbana.Asistente.Comun.csproj (in 3.75 sec).
  Restored /tmp/ld/15-Pruebas-Y-Evaluacion/15-Pruebas-Y-Evaluacion.csproj (in 3.86 sec).
  MovilidadUrbana.Dominio -> /tmp/ld/_Comun/MovilidadUrbana.Dominio/bin/Debug/net10.0/MovilidadUrbana.Dominio.dll
  MovilidadUrbana.Asistente.Comun -> /tmp/ld/_Comun/MovilidadUrbana.Asistente.Comun/bin/Debug/net10.0/MovilidadUrbana.Asistente.Comun.dll
  15-Pruebas-Y-Evaluacion -> /tmp/ld/15-Pruebas-Y-Evaluacion/bin/Debug/net10.0/PruebasYEvaluacion.dll
Test run for /tmp/ld/15-Pruebas-Y-Evaluacion/bin/Debug/net10.0/PruebasYEvaluacion.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    37, Skipped:     0, Total:    37, Duration: 896 ms - PruebasYEvaluacion.dll (net10.0)
(código de salida: 0)
```

## Qué mirar

- Las 37 son las pruebas de cableado de `Pruebas/CableadoTests.cs`: garantías del código, sin modelo. No dicen nada del juez.
- La consola `--fake` del README del ejemplo (52 llamadas y sus cuentas) también es de cableado: la fija el guion.
