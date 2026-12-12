# PdC-4 · La dirección de dependencias — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que muestra](#3-lo-que-muestra)
4. [Lo que esta corrida no prueba](#4-lo-que-esta-corrida-no-prueba)
5. [Salida](#5-salida)
6. [Cómo se reproduce](#6-cómo-se-reproduce)

## 1. Qué se corrió

- **Fecha:** 2026-12-10, de 01:03 a 01:07 (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1.
- **Código:** el estado del caso en el incremento I2 (EJ-N4.20, `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/`, el ABM de tramos que integra la etiqueta `id1-i2`), tomado por su ruta, sin copiarlo, con la solución `PdC-4-Direccion-De-Dependencias.slnx` de esta carpeta. Lo único nuevo es la prueba del panel, `tests/PdC-4.Tramos.Panel.Tests/`. La corrida anterior, sobre el esqueleto de I1 (EJ-N1.11), queda en la historia del repositorio.
- **Dónde:** `pruebas/probar.sh`, dentro de `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el repositorio de sólo lectura y el usuario del equipo (`--user`), no `root`. El guion copia a `/tmp` del contenedor lo que usa, sin `bin/` ni `obj/`, y las referencias prohibidas se agregan en esa copia: el repositorio no se toca.
- **El control:** en la misma copia, después del guion, la prueba anterior (la de la corrida sobre I1, que reconocía los proyectos por el prefijo `Tramos.`), con su referencia cambiada a EJ-N4.20, sobre el caso intacto (A) y con el panel usando `Utiles`, como en el paso 5 (B). No está en esta carpeta: se corrió para ver si el paso 5 la separa de la prueba nueva.
- **Cómo se lee:** cada orden va precedida de `$` y seguida de su código de salida y de si era el esperado (`[rc 1, el esperado]`). El guion sale con 0 sólo si todos los pasos dieron lo esperado, también los rojos.
- **Sin base, sin red propia y sin puertos:** las pruebas de las categorías `Base` y `Api` no corren.

## 2. Resultado, paso por paso

| Paso | Qué se hace | Build | Pruebas | Lo que dice la salida |
| --- | --- | --- | --- | --- |
| 1 | El caso de I2 tal cual | **0** | **0** | Application 15, Domain 50, Infrastructure 17, WebAPI 2, el panel de EJ-N4.20 54 y las 2 del panel de esta carpeta, en verde; `dotnet list … reference` del panel: Contracts y Componentes |
| 2 | El panel referencia Application **y la usa** (`Atajo.cs`, con `typeof`) | **0** | **1** | las dos pruebas del panel en rojo: lo compilado nombra `"Tramos.Application"`; el grafo alcanza `"Componentes", "Tramos.Application", "Tramos.Contracts", "Tramos.Domain"` |
| 3 | La misma referencia, **sin usarla** (se borra `Atajo.cs`) | **0** | **1** | la prueba de lo compilado **pasa** (no la ve); la del grafo queda en rojo |
| 4 | El panel no referencia Application, pero **Contracts sí** | **0** | **1** | la prueba de lo compilado del panel y `Contracts_no_depende_de_ninguna_capa` **pasan**; la del grafo queda en rojo |
| 5 | El panel referencia **y usa** `Utiles`, un proyecto nuevo que no es una capa ni empieza con `Tramos.` | **0** | **1** | las dos pruebas del panel en rojo: lo compilado nombra `"Utiles"`; el grafo alcanza `"Componentes", "Tramos.Contracts", "Utiles"` |
| 6 | De vuelta al original | **0** | **0** | todo en verde otra vez |
| control A | La prueba anterior, el caso intacto | — | **0** | 2 de 2 en verde |
| control B | La prueba anterior, el panel usa `Utiles` (paso 5) | — | **0** | 2 de 2 en verde: **no ve el paso 5** |

El guion termina con «Todos los pasos dieron lo esperado.» y sale con 0. El aviso `An issue was encountered verifying workloads` de cada build lo da el SDK en la imagen; no cambia el resultado.

## 3. Lo que muestra

- **El compilador no frena ninguna de las cuatro referencias prohibidas:** en los pasos 2 a 5 el build sale con 0 errores.
- **Dos maneras de mirar, y cada una ve algo distinto.** La prueba de lo compilado (`GetReferencedAssemblies`) sólo ve lo que el código usa: ve los pasos 2 y 5 y no ve el 3 ni el 4. La prueba del grafo lee el `.deps.json`, donde está cada referencia entre proyectos, se use o no: ve los cuatro.
- **El paso 5 separa la prueba nueva de la anterior.** La anterior miraba sólo los proyectos con el prefijo `Tramos.`, y con el panel usando `Utiles` queda en verde (control B). La nueva reconoce los proyectos por su tipo en el grafo (lo que no es un paquete) y pone rojo a todo lo que no esté en la lista cerrada, `Tramos.Contracts` y `Componentes`.
- **El paso 4 alcanza también a una prueba que ya estaba:** la de Contracts (`Contracts_no_depende_de_ninguna_capa`) mira lo compilado y pasa con Contracts → Application sin usar.

## 4. Lo que esta corrida no prueba

- **Que el panel use la API.** Esta prueba dice qué proyectos **no** conoce el panel. Que lea por HTTP, y qué hace cuando la API está detenida, es otra prueba de concepto (el panel pasa por la API).
- **Atajos sin referencia.** Un panel que cargue una `.dll` por su ruta, o que copie código de Application en su propio proyecto, no deja rastro en el grafo ni en el metadato. Eso lo frena la revisión.
- **Paquetes.** La prueba mira los proyectos, no los paquetes. Un panel que sume el paquete de EF Core para ir directo a la base no queda en rojo.
- **El panel de los incrementos siguientes.** Esta corrida es sobre el panel de EJ-N4.20. Cuando el panel cambia de proyecto, la referencia de `PdC-4.Tramos.Panel.Tests.csproj` tiene que apuntar al nuevo y la prueba se vuelve a correr.

## 5. Salida

Recortada: de las 2.532 líneas de la corrida quedan los pasos, las órdenes con su código de salida, la cuenta de cada suite y las líneas de las pruebas del panel y de Contracts, con lo esperado y lo obtenido cuando fallan. Se sacan las líneas `Passed` de las demás pruebas y lo que imprimen. En los rótulos de los dos controles, la referencia interna a la corrida anterior se cambió por «la prueba anterior»: es lo único cambiado.

```text
2026-12-10T04:03:08+00:00
=== 0. El SDK ===
$ dotnet --version
10.0.403
[rc 0, el esperado]
=== 1. Verde: las pruebas de cada capa y la del panel ===
$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q
Build succeeded.
    0 Warning(s)
    0 Error(s)
[rc 0, el esperado]
$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --filter Category!=Base&Category!=Api --logger console;verbosity=normal
Total tests: 15
     Passed: 15
Total tests: 50
     Passed: 50
Total tests: 17
     Passed: 17
  Passed Contracts_no_depende_de_ninguna_capa [< 1 ms]
Total tests: 2
     Passed: 2
Total tests: 54
     Passed: 54
  Passed El_panel_alcanza_solo_lo_permitido [11 ms]
  Passed El_panel_compilado_solo_nombra_lo_permitido [1 ms]
Total tests: 2
     Passed: 2
[rc 0, el esperado]
$ dotnet list ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
[rc 0, el esperado]
=== 2. Rojo: el panel referencia Application y la usa ===
$ dotnet add ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj
[rc 0, el esperado]
$ cat ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Atajo.cs
namespace Tramos.Panel;
// Falla provocada: el panel llama a Application en su propio proceso, salteando la API.
public static class Atajo
{
    public static Type Capa => typeof(Tramos.Application.Capa);
}
[rc 0, el esperado]
$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q
Build succeeded.
    0 Warning(s)
    0 Error(s)
[rc 0, el esperado]
$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --filter Category!=Base&Category!=Api --logger console;verbosity=normal
Total tests: 15
     Passed: 15
Total tests: 50
     Passed: 50
Total tests: 17
     Passed: 17
Total tests: 54
     Passed: 54
  Passed Contracts_no_depende_de_ninguna_capa [< 1 ms]
Total tests: 2
     Passed: 2
  Failed El_panel_alcanza_solo_lo_permitido [161 ms]
  Expected: subset of < "Tramos.Contracts", "Componentes" >
  But was:  < "Componentes", "Tramos.Application", "Tramos.Contracts", "Tramos.Domain" >
  Failed El_panel_compilado_solo_nombra_lo_permitido [4 ms]
  Expected: subset of < "Tramos.Contracts", "Componentes" >
  But was:  < "Tramos.Contracts", "Componentes", "Tramos.Application" >
Total tests: 2
     Failed: 2
[rc 1, el esperado]
=== 3. Rojo: la misma referencia, sin usarla todavía ===
$ rm ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Atajo.cs
[rc 0, el esperado]
$ dotnet list ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
../EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj
[rc 0, el esperado]
$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q
Build succeeded.
    0 Warning(s)
    0 Error(s)
[rc 0, el esperado]
$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --filter Category!=Base&Category!=Api --logger console;verbosity=normal
Total tests: 15
     Passed: 15
Total tests: 50
     Passed: 50
Total tests: 17
     Passed: 17
Total tests: 54
     Passed: 54
  Passed Contracts_no_depende_de_ninguna_capa [< 1 ms]
Total tests: 2
     Passed: 2
  Failed El_panel_alcanza_solo_lo_permitido [30 ms]
  Expected: subset of < "Tramos.Contracts", "Componentes" >
  But was:  < "Componentes", "Tramos.Application", "Tramos.Contracts", "Tramos.Domain" >
  Passed El_panel_compilado_solo_nombra_lo_permitido [2 ms]
Total tests: 2
     Passed: 1
     Failed: 1
[rc 1, el esperado]
=== 4. Rojo: el panel no referencia Application, pero Contracts sí ===
$ dotnet remove ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj
Project reference `../EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj` removed.
[rc 0, el esperado]
$ dotnet add ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts reference ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj
[rc 0, el esperado]
$ dotnet list ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
[rc 0, el esperado]
$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q
Build succeeded.
    0 Warning(s)
    0 Error(s)
[rc 0, el esperado]
$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --filter Category!=Base&Category!=Api --logger console;verbosity=normal
Total tests: 15
     Passed: 15
Total tests: 50
     Passed: 50
Total tests: 17
     Passed: 17
Total tests: 54
     Passed: 54
  Passed Contracts_no_depende_de_ninguna_capa [1 ms]
Total tests: 2
     Passed: 2
  Failed El_panel_alcanza_solo_lo_permitido [24 ms]
  Expected: subset of < "Tramos.Contracts", "Componentes" >
  But was:  < "Componentes", "Tramos.Application", "Tramos.Contracts", "Tramos.Domain" >
  Passed El_panel_compilado_solo_nombra_lo_permitido [2 ms]
Total tests: 2
     Passed: 1
     Failed: 1
[rc 1, el esperado]
=== 5. Rojo: el panel referencia y usa un proyecto nuevo, que no es una capa ni empieza con Tramos. ===
$ dotnet remove ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts reference ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj
Project reference `../EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj` removed.
[rc 0, el esperado]
$ dotnet add ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/Utiles/Utiles.csproj
[rc 0, el esperado]
$ cat ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Atajo.cs
namespace Tramos.Panel;
// Falla provocada: el panel usa el proyecto nuevo.
public static class Atajo
{
    public static Type Proyecto => typeof(Utiles.Atajos);
}
[rc 0, el esperado]
$ dotnet list ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
../Utiles/Utiles.csproj
[rc 0, el esperado]
$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q
Build succeeded.
    0 Warning(s)
    0 Error(s)
[rc 0, el esperado]
$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --filter Category!=Base&Category!=Api --logger console;verbosity=normal
Total tests: 15
     Passed: 15
Total tests: 50
     Passed: 50
Total tests: 17
     Passed: 17
Total tests: 54
     Passed: 54
  Passed Contracts_no_depende_de_ninguna_capa [1 ms]
Total tests: 2
     Passed: 2
  Failed El_panel_alcanza_solo_lo_permitido [27 ms]
  Expected: subset of < "Tramos.Contracts", "Componentes" >
  But was:  < "Componentes", "Tramos.Contracts", "Utiles" >
  Failed El_panel_compilado_solo_nombra_lo_permitido [2 ms]
  Expected: subset of < "Tramos.Contracts", "Componentes" >
  But was:  < "Tramos.Contracts", "Componentes", "Utiles" >
Total tests: 2
     Failed: 2
[rc 1, el esperado]
=== 6. De vuelta al original: verde ===
$ rm ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/Atajo.cs
[rc 0, el esperado]
$ dotnet remove ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/Utiles/Utiles.csproj
Project reference `../Utiles/Utiles.csproj` removed.
[rc 0, el esperado]
$ dotnet list ../../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
[rc 0, el esperado]
$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q
Build succeeded.
    0 Warning(s)
    0 Error(s)
[rc 0, el esperado]
$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --filter Category!=Base&Category!=Api --logger console;verbosity=normal
Total tests: 50
     Passed: 50
Total tests: 15
     Passed: 15
Total tests: 17
     Passed: 17
Total tests: 54
     Passed: 54
  Passed Contracts_no_depende_de_ninguna_capa [1 ms]
Total tests: 2
     Passed: 2
  Passed El_panel_alcanza_solo_lo_permitido [12 ms]
  Passed El_panel_compilado_solo_nombra_lo_permitido [74 ms]
Total tests: 2
     Passed: 2
[rc 0, el esperado]
Todos los pasos dieron lo esperado.
[rc probar.sh: 0]
=== control A: la prueba anterior, el caso intacto ===
  Passed El_panel_alcanza_solo_Contracts_entre_las_capas [48 ms]
  Passed El_panel_compilado_solo_nombra_Contracts [< 1 ms]
Total tests: 2
     Passed: 2
[rc 0]
=== control B: la prueba anterior, el panel usa Utiles (paso 5) ===
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
../Utiles/Utiles.csproj
  Passed El_panel_alcanza_solo_Contracts_entre_las_capas [13 ms]
  Passed El_panel_compilado_solo_nombra_Contracts [< 1 ms]
Total tests: 2
     Passed: 2
[rc 0]
[rc control.sh: 0]
2026-12-10T04:07:09+00:00
```

## 6. Cómo se reproduce

Desde la raíz del clon, con Docker:

```bash
docker run --rm -v "$PWD":/repo:ro --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/pruebas/probar.sh
echo $?   # 0: todos los pasos dieron lo esperado, también los rojos
```

Sólo el verde, sin las fallas provocadas, con el SDK de .NET 10 instalado y desde esta carpeta:

```bash
dotnet test PdC-4-Direccion-De-Dependencias.slnx --filter "Category!=Base&Category!=Api"
```
