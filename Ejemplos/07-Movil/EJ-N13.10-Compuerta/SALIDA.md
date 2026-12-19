# EJ-N13.10 · La compuerta en verde y tres rojos provocados — salida

## Índice

1. Qué se corrió
2. Resultado, corrida por corrida
3. Las órdenes
4. Diferencias entre la corrida y las órdenes del lector
5. Hallazgos (para UICascaron)
6. Salida completa
7. Un clon con base `main`: el rojo de la instantánea del contrato y la compilación sin `CI` (2026-12-10)
8. Desde la máquina: `ci-local.sh` con `scripts/contenedor.sh` (2026-12-10)
9. Con la 0.1.5: la compuerta en verde sin `NuGetAudit=false`, el rojo del contrato y `ci-local.sh` desde la máquina (2026-12-11)
10. Con la 0.2.0: la compuerta en verde y el rojo del contrato, los dos desde la máquina (2026-12-18)
11. Con la base fija: `FC_BASE_REF=v0.2.0`, la compuerta en verde y el rojo del contrato (2026-12-18)
12. Corrida con UICascaron 0.5.0: `FC_BASE_REF=v0.5.0`, la compuerta en verde y el rojo del contrato (2026-12-19)
13. Corrida con UICascaron 0.5.1: `FC_BASE_REF=v0.5.1`, la compuerta en verde y el rojo del contrato (2026-12-19)
14. Corrida con UICascaron 0.5.2: `FC_BASE_REF=v0.5.2`, la compuerta en verde y el rojo del contrato (2026-12-19)

## 1. Qué se corrió

Los ejercicios 2 a 4 de la guía del framework (`Developer-Guide.md`, L286-L340, y la tabla de §7, L487-L501), sobre la demo del commit `e63fe48`, exportada con `git archive` a una carpeta fuera de git, como pide la guía del framework para su ejercicio 2 («Copia fuera de git (como esta guía)»). Cinco corridas de `scripts/ci-local.sh`:

1. la compuerta en verde, `--hasta 4` (ejercicio 2);
2. el parche `M-validador-largo-minimo.patch`, `--hasta 4` (ejercicio 3, con el parche que hoy trae `Demo/etapas/`: ver §5);
3. el parche `aviso-promovido-a-error.patch`, `--hasta 1` (ejercicio 4);
4. el parche `error-de-compilacion-en-el-cascaron.patch`, la compuerta completa, pasos 0 a 6 (§7 de la guía del framework, «APK (paso 6)»);
5. la compuerta completa en verde, sin parche, para ver que el paso 6 pasa sin él y que el rojo de la corrida 4 es del parche.

- **UICascaron:** commit `e63fe48` (`e63fe48b4c1180ab682072d0063acd50c38a1a72`) del repo público `UICascaron-Framework/UICascaron`. En la etiqueta `v0.1.3` (`c7b7ff4`), `Demo/etapas/` (los tres parches y su `README.md`), `ci-local.sh`, `imagen.sh` y `contenedor/Dockerfile` son iguales (`git diff --stat e63fe48 c7b7ff4` sobre esas rutas: sin cambios). `contenedor.sh` suma en `v0.1.3` el paso del token de GitHub Packages, que la demo no usa. Las pruebas sí cambian (`Demo/tests`: 5 archivos), así que los totales de la 0.1.3 pueden ser otros: no se corrió.
- **Imagen de compilación:** `fc-demo-build:f327f6144f9b`, id `sha256:46289915b34c4cc100063ad91b528d0d3bb1b073f49d1c7b382994e80506704d`. La etiqueta es la huella de la receta: los primeros 12 caracteres del `sha256sum` de `Demo/contenedor/Dockerfile` en `e63fe48` dan `f327f6144f9b` (`Demo/scripts/imagen.sh`, L12).
- **Dentro de la imagen:** SDK 10.0.400 (lo imprime la compuerta); `git` está; `patch` no está.
- **Fuera de la imagen:** GNU `patch`, para aplicar y deshacer los parches (versión 2.8, en la corrida de una sola copia de §6).
- **Recursos del contenedor:** 2 CPU y 4 GB de memoria.
- **Fecha:** 2026-12-09, de 18:12:14 a 18:15:32 UTC. La corrida de una sola copia (§6, «Una sola copia») es del mismo día, a las 23:41 UTC, sólo con `git`, `patch` y `diff`.

## 2. Resultado, corrida por corrida

| Corrida | Orden | Paso que falla | Qué pasa | Salida |
| --- | --- | --- | --- | --- |
| 1. Verde | `ci-local.sh --hasta 4` | ninguno | Paso 0: «base: la demo no está en un repositorio git → base vacía». Build 0 advertencias, 0 errores. `Core.Tests` 194 de 194; `Update.Tests` 102 de 102; `Gate.Tests` 71 de 71 | 0 |
| 2. Validador | `patch -p1 < etapas/M-validador-largo-minimo.patch` y `ci-local.sh --hasta 4` | 2, `Core.Tests` | El build pasa. «Con error: 3, Superado: 191, Omitido: 0, Total: 194»: `Texto_respeta_el_largo_minimo_sin_contar_espacios("Ana",True)`, el mismo caso con `"  Ana  "`, y `ValidarPaso_devuelve_un_error_por_pregunta_invalida_con_su_mensaje`, que recibe un error de más en `nombre`. La compuerta se corta ahí: los pasos 3 y 4 no corren | **1** |
| 3. Aviso | `patch -p1 < etapas/aviso-promovido-a-error.patch` y `ci-local.sh --hasta 1` | 1, build | `VersionSemantica.cs(47,13): error CS0219: La variable 'sinUso' está asignada pero su valor nunca se usa`; «0 Advertencia(s), 1 Errores» | **1** |
| 4. Cascarón | `patch -p1 < etapas/error-de-compilacion-en-el-cascaron.patch` y `ci-local.sh` | 6, APK | Pasos 1 a 5 en verde (194, 102 y 71; el contenido se publica y se empaqueta). En el 6: `App.cs(20,34): error CS0029: No se puede convertir implícitamente el tipo 'string' en 'int'` | **1** |
| 5. Verde completo | `ci-local.sh` | ninguno | Pasos 1 a 4 como en la corrida 1. Paso 5: `contenido-1.0.0.zip`, 47 archivos, 3.782.290 B. Paso 6: «Compilación correcta», 0 advertencias, 0 errores, en 1 min 34 s; `com.uicascaron.demo-Signed.apk`, 53.139.751 B | 0 |

Después de las corridas, `patch -R -p1 < etapas/<parche>` deshizo cada parche, y `diff -rq` de `src/` contra la copia verde (sin `bin/` ni `obj/`) no dio diferencias en las copias del validador y del aviso. En la del cascarón quedó un solo archivo de más, `src/UICascaron.Shell/App.cs.orig` (ver §5).

Lo que enseña la corrida 4: el contenedor nativo no está en `UICascaron.Demo.SinMaui.slnf`, así que su error no lo ve el build del paso 1 ni ninguna suite. Sólo lo ve el paso 6. Con `--hasta 4` la compuerta queda en verde con el cascarón roto.

Duración de cada corrida (`time`, dentro del contenedor): verde 31,7 s (con la primera restauración NuGet); validador 11,4 s; aviso 3,0 s; cascarón 42,0 s; verde completo 1 min 50 s.

## 3. Las órdenes

### Las órdenes, como las corre el lector

```bash
# 1. La demo de e63fe48, fuera de git (así el paso 0 arma una base vacía, como en la guía del framework)
git clone https://github.com/UICascaron-Framework/UICascaron.git
mkdir -p ~/compuerta
git -C UICascaron archive e63fe48 Demo | tar -x -C ~/compuerta --strip-components=1
cd ~/compuerta

# 2. La compuerta en verde (la primera vez construye la imagen fc-demo-build:f327f6144f9b)
scripts/ci-local.sh --hasta 4

# 3. Un rojo en las unitarias
patch -p1 < etapas/M-validador-largo-minimo.patch
scripts/ci-local.sh --hasta 4
patch -R -p1 < etapas/M-validador-largo-minimo.patch

# 4. Un aviso que se vuelve error
patch -p1 < etapas/aviso-promovido-a-error.patch
scripts/ci-local.sh --hasta 1
patch -R -p1 < etapas/aviso-promovido-a-error.patch

# 5. Un error que sólo ve el APK: la compuerta completa
patch -p1 < etapas/error-de-compilacion-en-el-cascaron.patch
scripts/ci-local.sh
patch -R -p1 < etapas/error-de-compilacion-en-el-cascaron.patch
rm -f src/UICascaron.Shell/App.cs.orig

# Después de deshacer: tu copia contra una copia limpia del mismo commit
mkdir -p ~/verde
git -C ~/UICascaron archive e63fe48 Demo | tar -x -C ~/verde --strip-components=1
diff -rq ~/verde/src ~/compuerta/src -x bin -x obj

# 6. La compuerta completa en verde
scripts/ci-local.sh
```

En `git -C`, poné la ruta de tu clon del paso 1. Si el código quedó igual, `diff -rq` no nombra ningún archivo.

`scripts/ci-local.sh` corre cada paso dentro de la imagen con `scripts/contenedor.sh`, que monta la demo en `/work` y guarda la caché NuGet en el volumen Docker `fc-nuget` (lo crea si falta). Al terminar se pueden borrar `salida/`, `bin/` y `obj/`, y el volumen con `docker volume rm fc-nuget`.

### Las órdenes de la corrida

Cuatro copias de la demo de `e63fe48`, una por caso, exportadas con `git archive` como en el paso 1 del lector. Los parches se aplicaron fuera del contenedor, uno por copia. Las cinco corridas, en un solo contenedor:

```bash
docker run --rm --cpus 2 --memory 4g \
  --user "$(id -u):$(id -g)" \
  -e HOME=/tmp/home -e DOTNET_CLI_HOME=/tmp/home -e NUGET_PACKAGES=/nuget/packages \
  -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v "$COPIAS":/w -v "$CACHE_NUGET":/nuget -w /w \
  fc-demo-build:f327f6144f9b bash /w/correr.sh
```

`correr.sh`:

```bash
#!/usr/bin/env bash
# Corre la compuerta de la demo (e63fe48) en cuatro copias: verde y tres rojos provocados.
set -u
L=/w/log; mkdir -p $L
echo "inicio $(date -Iseconds)"; echo "git en la imagen: $(command -v git || echo 'no')"; echo "patch: $(command -v patch || echo 'no')"
caso(){ local c=$1; shift; echo; echo "##### $c: scripts/ci-local.sh $* · $(date -Iseconds)"
  ( cd /w/$c && time bash scripts/ci-local.sh "$@" ) > $L/$c.log 2>&1; local rc=$?
  echo "rc=$rc" >> $L/$c.log; echo "##### $c rc=$rc · $(date -Iseconds)"; }
caso verde --hasta 4
cp $L/verde.log $L/verde-hasta-4.log
caso rojo-m --hasta 4
caso rojo-aviso --hasta 1
caso rojo-cascaron
caso verde
cp $L/verde.log $L/verde-completo.log
echo "fin $(date -Iseconds)"
```

## 4. Diferencias entre la corrida y las órdenes del lector

- **Dónde corre la compuerta.** El lector corre `scripts/ci-local.sh` en su máquina: el paso 0 corre ahí y los pasos 1 a 6, dentro de la imagen, con `contenedor.sh`. En la corrida, `ci-local.sh` corrió dentro de la misma imagen: como ahí hay `dotnet` (`ci-local.sh`, L113), corre los mismos pasos sin levantar otro contenedor. El paso 0 da lo mismo en los dos casos, porque la copia no es un repositorio git: «base vacía».
- **La caché NuGet** fue una carpeta propia montada en `/nuget`, no el volumen `fc-nuget`.
- **Los parches** se aplicaron fuera del contenedor, porque la imagen no trae `patch`. El lector los aplica en su máquina, igual.
- **Cuatro copias en lugar de una.** El lector aplica y deshace los parches sobre la misma copia. La corrida usó una copia por caso. Que `patch -R` deja el código como el verde se comprobó con `diff -rq` después de las corridas (§2). La secuencia del lector sobre una sola copia, con `patch`, `patch -R`, `rm -f` y la comparación con una copia limpia, se corrió aparte y sin la compuerta entre parche y parche (§6, «Una sola copia»): lo que se comprobó es el código, no los rojos.
- **La corrida 5** (verde completo) no está en la guía del framework: se sumó para comparar el paso 6 con y sin el parche del cascarón.

## 5. Hallazgos (para UICascaron)

1. **El parche del ejercicio 3 ya no existe.** `Developer-Guide.md` (ejercicio 3, L316-L328, y §7, L491) pide `etapas/M-13-codigo-postal-cinco-digitos.patch` y espera «Con error: 6, Superado: 205 … Total: 211». En `e63fe48`, y también en `v0.1.3`, `Demo/etapas/` no lo trae. Su lugar lo ocupa `M-validador-largo-minimo.patch`, que, según `etapas/README.md`, «Reemplaza al parche M-13 sobre `LocalidadRules`, que salió con el dominio de la encuesta en el corte». Con el parche nuevo el rojo es de 3 fallas sobre 194.
2. **Las cifras del ejercicio 2 son de otra versión.** La guía del framework registra 211, 102 y 52 pruebas (corrida del 2026-10-26). En `e63fe48` son 194, 102 y 71.
3. **La pregunta del ejercicio 3** («¿Por qué el parche M-12 (cambiar sólo la constante) no serviría? Respuesta en `etapas/README.md`») no tiene respuesta: el `README.md` de `e63fe48` no nombra M-12.
4. **El parche del cascarón entra corrido dos líneas.** `error-de-compilacion-en-el-cascaron.patch` dice L15 y la línea está en la L17 de `App.cs`: `patch` lo aplica igual («Hunk #1 succeeded at 17 (offset 2 lines)»), y al deshacerlo deja `src/UICascaron.Shell/App.cs.orig`, una copia con el error. No se compila (no es `.cs`), pero queda en la carpeta.
5. **Sin verificar:** que, como dice `etapas/README.md`, sin `CI` el parche del aviso compile con un aviso. La corrida 3 fue sólo con `CI=true`, que `ci-local.sh` fija siempre.

## 6. Salida completa

Las rutas `/w/<copia>/` son las de cada copia dentro del contenedor: `verde`, `rojo-m` (validador), `rojo-aviso` y `rojo-cascaron`. Cada registro termina con el `time` de la corrida y su código de salida (`rc`).

### Lo que imprimió el contenedor

```text
inicio 2026-12-09T18:12:14+00:00
git en la imagen: /usr/bin/git
patch: no

##### verde: scripts/ci-local.sh --hasta 4 · 2026-12-09T18:12:14+00:00
##### verde rc=0 · 2026-12-09T18:12:45+00:00

##### rojo-m: scripts/ci-local.sh --hasta 4 · 2026-12-09T18:12:45+00:00
##### rojo-m rc=1 · 2026-12-09T18:12:57+00:00

##### rojo-aviso: scripts/ci-local.sh --hasta 1 · 2026-12-09T18:12:57+00:00
##### rojo-aviso rc=1 · 2026-12-09T18:13:00+00:00

##### rojo-cascaron: scripts/ci-local.sh  · 2026-12-09T18:13:00+00:00
##### rojo-cascaron rc=1 · 2026-12-09T18:13:42+00:00

##### verde: scripts/ci-local.sh  · 2026-12-09T18:13:42+00:00
##### verde rc=0 · 2026-12-09T18:15:32+00:00
fin 2026-12-09T18:15:32+00:00
```

### Corrida 1 · verde, --hasta 4

```text

=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /w/verde/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 116 ms).
  Se ha restaurado /w/verde/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 4 s).
  Se ha restaurado /w/verde/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 3,96 s).
  Se ha restaurado /w/verde/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 8,12 s).
  Se ha restaurado /w/verde/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 4 ms).
  Se ha restaurado /w/verde/src/UICascaron.Core/UICascaron.Core.csproj (en 1 ms).
  Se ha restaurado /w/verde/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 1,59 s).
  Se ha restaurado /w/verde/src/UICascaron.Content/UICascaron.Content.csproj (en 4,73 s).
  UICascaron.Core -> /w/verde/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Update.Tests -> /w/verde/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Shell.Diseno -> /w/verde/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Core.Tests -> /w/verde/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /w/verde/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/verde/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Content -> /w/verde/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/verde/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /w/verde/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:25.41

=== 2. Core.Tests ===
Serie de pruebas para /w/verde/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   194, Omitido:     0, Total:   194, Duración: 262 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /w/verde/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   102, Omitido:     0, Total:   102, Duración: 605 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /w/verde/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:    71, Omitido:     0, Total:    71, Duración: 1 s - UICascaron.Gate.Tests.dll (net10.0)

real	0m31,656s
user	0m23,817s
sys	0m3,138s
rc=0
```

### Corrida 2 · validador, --hasta 4

```text

=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /w/rojo-m/src/UICascaron.Core/UICascaron.Core.csproj (en 109 ms).
  Se ha restaurado /w/rojo-m/src/UICascaron.Content/UICascaron.Content.csproj (en 259 ms).
  Se ha restaurado /w/rojo-m/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 382 ms).
  Se ha restaurado /w/rojo-m/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 1 ms).
  Se ha restaurado /w/rojo-m/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 15 ms).
  Se ha restaurado /w/rojo-m/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 11 ms).
  Se ha restaurado /w/rojo-m/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 2 ms).
  Se ha restaurado /w/rojo-m/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 100 ms).
  UICascaron.Core -> /w/rojo-m/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Update.Tests -> /w/rojo-m/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Shell.Diseno -> /w/rojo-m/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Core.Tests -> /w/rojo-m/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /w/rojo-m/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/rojo-m/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Content -> /w/rojo-m/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/rojo-m/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /w/rojo-m/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:09.02

=== 2. Core.Tests ===
Serie de pruebas para /w/rojo-m/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.
  Con error Texto_respeta_el_largo_minimo_sin_contar_espacios("Ana",True) [14 ms]
  Mensaje de error:
     Assert.That(DefinicionValidator.EsValida(P("nombre"), valor), Is.EqualTo(valida))
  Expected: True
  But was:  False

  Seguimiento de la pila:
     at UICascaron.Core.Tests.DefinicionValidatorTests.Texto_respeta_el_largo_minimo_sin_contar_espacios(String valor, Boolean valida) in /w/rojo-m/tests/UICascaron.Core.Tests/DefinicionValidatorTests.cs:line 25

1)    at UICascaron.Core.Tests.DefinicionValidatorTests.Texto_respeta_el_largo_minimo_sin_contar_espacios(String valor, Boolean valida) in /w/rojo-m/tests/UICascaron.Core.Tests/DefinicionValidatorTests.cs:line 25


  Con error Texto_respeta_el_largo_minimo_sin_contar_espacios("  Ana  ",True) [< 1 ms]
  Mensaje de error:
     Assert.That(DefinicionValidator.EsValida(P("nombre"), valor), Is.EqualTo(valida))
  Expected: True
  But was:  False

  Seguimiento de la pila:
     at UICascaron.Core.Tests.DefinicionValidatorTests.Texto_respeta_el_largo_minimo_sin_contar_espacios(String valor, Boolean valida) in /w/rojo-m/tests/UICascaron.Core.Tests/DefinicionValidatorTests.cs:line 25
   at InvokeStub_DefinicionValidatorTests.Texto_respeta_el_largo_minimo_sin_contar_espacios(Object, Span`1)

1)    at UICascaron.Core.Tests.DefinicionValidatorTests.Texto_respeta_el_largo_minimo_sin_contar_espacios(String valor, Boolean valida) in /w/rojo-m/tests/UICascaron.Core.Tests/DefinicionValidatorTests.cs:line 25
   at InvokeStub_DefinicionValidatorTests.Texto_respeta_el_largo_minimo_sin_contar_espacios(Object, Span`1)


  Con error ValidarPaso_devuelve_un_error_por_pregunta_invalida_con_su_mensaje [3 ms]
  Mensaje de error:
     Assert.That(errores.Keys, Is.EquivalentTo(new[] { "edad", "medida" }))
  Expected: equivalent to < "edad", "medida" >
  But was:  < "nombre", "edad", "medida" >
  Extra (1): < "nombre" >

  Seguimiento de la pila:
     at UICascaron.Core.Tests.DefinicionValidatorTests.ValidarPaso_devuelve_un_error_por_pregunta_invalida_con_su_mensaje() in /w/rojo-m/tests/UICascaron.Core.Tests/DefinicionValidatorTests.cs:line 82

1)    at UICascaron.Core.Tests.DefinicionValidatorTests.ValidarPaso_devuelve_un_error_por_pregunta_invalida_con_su_mensaje() in /w/rojo-m/tests/UICascaron.Core.Tests/DefinicionValidatorTests.cs:line 82



Con error! - Con error:     3, Superado:   191, Omitido:     0, Total:   194, Duración: 396 ms - UICascaron.Core.Tests.dll (net10.0)

real	0m11,397s
user	0m4,748s
sys	0m0,651s
rc=1
```

### Corrida 3 · aviso, --hasta 1

```text

=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /w/rojo-aviso/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 108 ms).
  Se ha restaurado /w/rojo-aviso/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 219 ms).
  Se ha restaurado /w/rojo-aviso/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 19 ms).
  Se ha restaurado /w/rojo-aviso/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 8 ms).
  Se ha restaurado /w/rojo-aviso/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 466 ms).
  Se ha restaurado /w/rojo-aviso/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 23 ms).
  Se ha restaurado /w/rojo-aviso/src/UICascaron.Core/UICascaron.Core.csproj (en 0,9 ms).
  Se ha restaurado /w/rojo-aviso/src/UICascaron.Content/UICascaron.Content.csproj (en 17 ms).
/w/rojo-aviso/src/UICascaron.Core/Contracts/VersionSemantica.cs(47,13): error CS0219: La variable 'sinUso' está asignada pero su valor nunca se usa [/w/rojo-aviso/src/UICascaron.Core/UICascaron.Core.csproj]

ERROR al compilar.

/w/rojo-aviso/src/UICascaron.Core/Contracts/VersionSemantica.cs(47,13): error CS0219: La variable 'sinUso' está asignada pero su valor nunca se usa [/w/rojo-aviso/src/UICascaron.Core/UICascaron.Core.csproj]
    0 Advertencia(s)
    1 Errores

Tiempo transcurrido 00:00:02.68

real	0m2,973s
user	0m1,993s
sys	0m0,295s
rc=1
```

### Corrida 4 · cascarón, completa

```text

=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /w/rojo-cascaron/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 405 ms).
  Se ha restaurado /w/rojo-cascaron/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 411 ms).
  Se ha restaurado /w/rojo-cascaron/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 2 ms).
  Se ha restaurado /w/rojo-cascaron/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 65 ms).
  Se ha restaurado /w/rojo-cascaron/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 61 ms).
  Se ha restaurado /w/rojo-cascaron/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 1 ms).
  Se ha restaurado /w/rojo-cascaron/src/UICascaron.Core/UICascaron.Core.csproj (en 0,7 ms).
  Se ha restaurado /w/rojo-cascaron/src/UICascaron.Content/UICascaron.Content.csproj (en 19 ms).
  UICascaron.Core -> /w/rojo-cascaron/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /w/rojo-cascaron/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Update.Tests -> /w/rojo-cascaron/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /w/rojo-cascaron/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /w/rojo-cascaron/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/rojo-cascaron/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Content -> /w/rojo-cascaron/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/rojo-cascaron/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /w/rojo-cascaron/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:06.92

=== 2. Core.Tests ===
Serie de pruebas para /w/rojo-cascaron/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   194, Omitido:     0, Total:   194, Duración: 214 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /w/rojo-cascaron/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   102, Omitido:     0, Total:   102, Duración: 424 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /w/rojo-cascaron/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:    71, Omitido:     0, Total:    71, Duración: 973 ms - UICascaron.Gate.Tests.dll (net10.0)

=== 5. Publish del contenido y empaquetado ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /w/rojo-cascaron/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Content -> /w/rojo-cascaron/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/rojo-cascaron/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  UICascaron.Content -> /w/rojo-cascaron/salida/compuerta/publicado/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/compuerta/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
  archivos: 47 (9789600 B sin comprimir), zip: 3782288 B
  sha256: 56161c0e631db688d9f22d6a28466352ecebc7aabe2bf7e40f875f9cf97f4437
  compatibleConPuente: >=1.1.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.

=== 6. APK del cascarón (android-arm64) ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /w/rojo-cascaron/src/UICascaron.Core/UICascaron.Core.csproj (en 126 ms).
  Se ha restaurado /w/rojo-cascaron/src/UICascaron.Shell/UICascaron.Shell.csproj (en 10,04 s).
  UICascaron.Core -> /w/rojo-cascaron/src/UICascaron.Core/bin/Debug/net10.0/UICascaron.Core.dll
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
/w/rojo-cascaron/src/UICascaron.Shell/App.cs(20,34): error CS0029: No se puede convertir implícitamente el tipo 'string' en 'int' [/w/rojo-cascaron/src/UICascaron.Shell/UICascaron.Shell.csproj::TargetFramework=net10.0-android]

ERROR al compilar.

/w/rojo-cascaron/src/UICascaron.Shell/App.cs(20,34): error CS0029: No se puede convertir implícitamente el tipo 'string' en 'int' [/w/rojo-cascaron/src/UICascaron.Shell/UICascaron.Shell.csproj::TargetFramework=net10.0-android]
    0 Advertencia(s)
    1 Errores

Tiempo transcurrido 00:00:19.12

real	0m41,980s
user	0m28,408s
sys	0m3,379s
rc=1
```

### Corrida 5 · verde completo

```text

=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /w/verde/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Update.Tests -> /w/verde/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Shell.Diseno -> /w/verde/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Core.Tests -> /w/verde/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /w/verde/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/verde/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Content -> /w/verde/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/verde/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /w/verde/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:02.41

=== 2. Core.Tests ===
Serie de pruebas para /w/verde/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   194, Omitido:     0, Total:   194, Duración: 145 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /w/verde/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   102, Omitido:     0, Total:   102, Duración: 458 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /w/verde/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:    71, Omitido:     0, Total:    71, Duración: 760 ms - UICascaron.Gate.Tests.dll (net10.0)

=== 5. Publish del contenido y empaquetado ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /w/verde/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Content -> /w/verde/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/verde/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  UICascaron.Content -> /w/verde/salida/compuerta/publicado/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/compuerta/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
  archivos: 47 (9789600 B sin comprimir), zip: 3782290 B
  sha256: 99cfe054c50aa07e9c961a91a37b2f8e7f704c05f3be44c59e5b1dfe9ca91cd2
  compatibleConPuente: >=1.1.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.

=== 6. APK del cascarón (android-arm64) ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /w/verde/src/UICascaron.Core/UICascaron.Core.csproj (en 147 ms).
  Se ha restaurado /w/verde/src/UICascaron.Shell/UICascaron.Shell.csproj (en 299 ms).
  UICascaron.Core -> /w/verde/src/UICascaron.Core/bin/Debug/net10.0/UICascaron.Core.dll
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
  UICascaron.Shell -> /w/verde/src/UICascaron.Shell/bin/Debug/net10.0-android/android-arm64/UICascaron.Shell.dll
  UICascaron.Core -> /w/verde/src/UICascaron.Core/bin/Debug/net10.0/UICascaron.Core.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:01:34.18
-rw-r--r-- 1 ubuntu ubuntu 53139751 dic  9 18:15 src/UICascaron.Shell/bin/Debug/net10.0-android/android-arm64/com.uicascaron.demo-Signed.apk

real	1m50,109s
user	2m29,328s
sys	0m7,518s
rc=0
```

### Deshacer los parches (fuera del contenedor)

```text
$ patch -R -p1 < etapas/M-validador-largo-minimo.patch
patching file src/UICascaron.Core/Definiciones/DefinicionValidator.cs
$ patch -R -p1 < etapas/aviso-promovido-a-error.patch
patching file src/UICascaron.Core/Contracts/VersionSemantica.cs
$ patch -R -p1 < etapas/error-de-compilacion-en-el-cascaron.patch
patching file src/UICascaron.Shell/App.cs
Hunk #1 succeeded at 17 (offset 2 lines).
$ diff -rq verde/src rojo-cascaron/src -x bin -x obj
Sólo en rojo-cascaron/src/UICascaron.Shell: App.cs.orig
```

### Una sola copia: aplicar, deshacer y comparar (fuera del contenedor)

Las órdenes del lector de §3, pasos 1, 3, 4 y 5, y la comparación del final, sobre una sola copia, sin `scripts/ci-local.sh` entre parche y parche (eso pide Docker; lo que se mira acá es el código). El clon del paso 1 es uno local del mismo repositorio, en `~/UICascaron`, y `~` es una carpeta de prueba. Se suman órdenes que el lector no necesita: `patch --version`; el `ls` y el `cmp`, que muestran qué guarda `App.cs.orig` después de aplicar, y el `grep`, que muestra qué guarda después de deshacer. La comparación corre dos veces: antes del `rm -f` (la contraprueba: `diff -rq` nombra `App.cs.orig`) y después, como la escribe el lector.

```text
$ patch --version | head -1
GNU patch 2.8
[rc 0]
$ git -C ~/UICascaron rev-parse e63fe48
e63fe48b4c1180ab682072d0063acd50c38a1a72
[rc 0]
$ mkdir -p ~/compuerta
[rc 0]
$ git -C ~/UICascaron archive e63fe48 Demo | tar -x -C ~/compuerta --strip-components=1
[rc 0]
$ cd ~/compuerta
[rc 0]
## 3. validador
$ patch -p1 < etapas/M-validador-largo-minimo.patch
patching file src/UICascaron.Core/Definiciones/DefinicionValidator.cs
[rc 0]
$ patch -R -p1 < etapas/M-validador-largo-minimo.patch
patching file src/UICascaron.Core/Definiciones/DefinicionValidator.cs
[rc 0]
## 4. aviso
$ patch -p1 < etapas/aviso-promovido-a-error.patch
patching file src/UICascaron.Core/Contracts/VersionSemantica.cs
[rc 0]
$ patch -R -p1 < etapas/aviso-promovido-a-error.patch
patching file src/UICascaron.Core/Contracts/VersionSemantica.cs
[rc 0]
## 5. cascarón
$ patch -p1 < etapas/error-de-compilacion-en-el-cascaron.patch
patching file src/UICascaron.Shell/App.cs
Hunk #1 succeeded at 17 (offset 2 lines).
[rc 0]
$ ls src/UICascaron.Shell/ | grep -c "App.cs.orig"
1
[rc 0]
$ git -C ~/UICascaron show e63fe48:Demo/src/UICascaron.Shell/App.cs | cmp - src/UICascaron.Shell/App.cs.orig
[rc 0]
$ patch -R -p1 < etapas/error-de-compilacion-en-el-cascaron.patch
patching file src/UICascaron.Shell/App.cs
Hunk #1 succeeded at 17 (offset 2 lines).
[rc 0]
$ grep -c errorDeCompilacion src/UICascaron.Shell/App.cs.orig
1
[rc 0]
## contraprueba: antes del rm -f, diff -rq contra una copia limpia
$ mkdir -p ~/verde
[rc 0]
$ git -C ~/UICascaron archive e63fe48 Demo | tar -x -C ~/verde --strip-components=1
[rc 0]
$ diff -rq ~/verde/src ~/compuerta/src -x bin -x obj
Sólo en ~/compuerta/src/UICascaron.Shell: App.cs.orig
[rc 1]
## el final del punto 1, como lo escribe el lector
$ rm -f src/UICascaron.Shell/App.cs.orig
[rc 0]
$ diff -rq ~/verde/src ~/compuerta/src -x bin -x obj
[rc 0]
$ diff -rq ~/verde ~/compuerta -x bin -x obj
[rc 0]
```

## 7. Un clon con base `main`: el rojo de la instantánea del contrato y la compilación sin `CI`

### 7.1 Qué se corrió

Lo que la corrida de §1 a §6 no cubre, porque usó una copia fuera de git: la compuerta en un clon del repositorio, donde el paso 0 arma la base con la demo de `origin/main`. Sobre ese clon:

1. la compuerta en verde, `--hasta 4`;
2. el rojo de la instantánea del contrato que describe la estrategia de pruebas del framework («Cambiar la forma de un método sin subir el puente», `04-Estrategia-De-Pruebas.md`, §4.1): el parámetro `id` de `documents.get` pasa de `string` a `int` en `src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs`, y la versión del puente sigue en 1.4.0;
3. el mismo cambio, con `contrato.json` regenerado sin subir la versión (`dotnet run --project tools/UICascaron.Tools -c Release -- contrato`): ahora el código y `contrato.json` coinciden, y sólo la comparación con la base lo ve;
4. el parche `aviso-promovido-a-error.patch` compilado con `dotnet build UICascaron.Demo.SinMaui.slnf -c Release --no-incremental` sin la variable `CI`, y después con `CI=true`.

Entre el caso 3 y el 4, `git checkout -- Demo` deshizo los cambios; al final, `git status --short` no nombró ningún archivo.

- **UICascaron:** clon de `https://github.com/UICascaron-Framework/UICascaron.git`, rama `main` en `d4df442` (`d4df442d39184a35f532ed37f1865d430c012a20`), igual a `origin/main`. No es el commit de §1 (`e63fe48`): entre los dos cambian 92 archivos de `Demo/`, y en `d4df442` las suites tienen 226, 102 y 71 pruebas. `ci-local.sh` suma en `d4df442` un paso «0. Receta y comando del devcontainer».
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`), no la imagen de compilación de la demo: los pasos 0 a 4 no usan el contenedor nativo. `global.json` pide 10.0.400 con `latestPatch`, así que 10.0.403 vale. La imagen trae `git` 2.43.0 y no trae `patch`: el parche se aplicó con `git apply`. Los mensajes de `dotnet` salen en inglés.
- **Recursos del contenedor:** 2 CPU y 4 GB de memoria; el clon montado en `/w`.
- **Fecha:** 2026-12-10, 08:50 UTC (primera corrida) y de 08:56:23 a 08:57:47 UTC (segunda).

### 7.2 Resultado

**Primera corrida: la compuerta en rojo sin tocar el código.** Con el clon sin cambios, el paso 1 no compila: la restauración avisa de dos paquetes con una vulnerabilidad de severidad alta, y con `CI=true` el aviso NU1903 es un error («3 Error(s)», código de salida 1). Los dos paquetes (`Microsoft.Extensions.Validation` 10.0.11 y `Microsoft.Bcl.Cryptography` 10.0.2) no se nombran en ningún `.csproj` ni `.props` de la demo (`grep` en `Demo/`): llegan como dependencias de otros. El aviso cita un aviso de seguridad publicado (`GHSA-rqwp-67g9-2w53` y `GHSA-jhxf-6qff-p2jg`), no una línea del código; si la misma compuerta, con el mismo commit, pasaba antes de esos avisos no se comprobó. Como el rojo está en el paso 1, los casos 1 a 3 de esta corrida dieron el mismo error y no mostraron nada del contrato. Sin `CI`, el caso 4 compiló con el aviso CS0219 y siete avisos en total, entre ellos los NU1903.

**Segunda corrida: la misma, con `NuGetAudit=false`** en el entorno del contenedor, para que la restauración no consulte la base de vulnerabilidades:

| Caso | Orden | Paso que falla | Qué pasa | Salida |
| --- | --- | --- | --- | --- |
| 1. Verde | `ci-local.sh --hasta 4` | ninguno | «base: origin/main:Demo → salida/compuerta/base». Build 0 avisos, 0 errores. `Core.Tests` 226 de 226; `Update.Tests` 102 de 102; `Gate.Tests` 71 de 71. 24,9 s | 0 |
| 2. Código frente a `contrato.json` | cambio en `TablaDeMetodos.cs` y `ci-local.sh --hasta 4` | 4, `Gate.Tests` | Falla `ElCodigoCoincideConContratoJson`: «el contrato cambió y la versión del puente sigue en 1.4.0; corresponde subir el MAYOR (P3)», con la diferencia «[Mayor] «documents.get», parámetros: «id» cambió de tipo string → int». 1 de 71 | **1** |
| 3. `contrato.json` frente a la base | además, `contrato` regenerado («contrato 1.4.0 escrito en src/UICascaron.Core/Contracts/contrato.json») y `ci-local.sh --hasta 4` | 4, `Gate.Tests` | Falla `LaVersionSubeSegunLaClasificacionFrenteALaBase`: «Base del PR (1.4.0) frente a este PR (1.4.0): el contrato cambió y la versión del puente sigue en 1.4.0; corresponde subir el MAYOR (P3)». 1 de 71 | **1** |
| 4a. Sin `CI` | `git apply` del parche y `dotnet build … --no-incremental` | ninguno | `warning CS0219`; «Build succeeded», 1 aviso, 0 errores | 0 |
| 4b. Con `CI=true` | el mismo build | build | `error CS0219`; «Build FAILED», 0 avisos, 1 error, en 3,4 s | **1** |

Lo que enseña el caso 3: el código y la instantánea coinciden, así que mirando sólo el cambio no hay nada que falle. Lo detecta la comparación con lo publicado en `main`. Con una copia fuera de git (§2), la base queda vacía y esa prueba no tiene con qué comparar.

### 7.3 Las órdenes, como las corre el lector

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron/Demo

# 1. La compuerta en verde: la base es la demo de origin/main
scripts/ci-local.sh --hasta 4

# 2. Cambiar la forma de un método sin subir el puente: en src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs,
#    en documents.get, C("id", "string") pasa a C("id", "int")
scripts/ci-local.sh --hasta 4

# 3. Regenerar la instantánea sin subir la versión: ahora sólo la base lo ve
dotnet run --project tools/UICascaron.Tools -c Release -- contrato
scripts/ci-local.sh --hasta 4
git checkout -- .

# 4. El aviso, sin CI y con CI
patch -p1 < etapas/aviso-promovido-a-error.patch
dotnet build UICascaron.Demo.SinMaui.slnf -c Release --no-incremental
CI=true dotnet build UICascaron.Demo.SinMaui.slnf -c Release --no-incremental
patch -R -p1 < etapas/aviso-promovido-a-error.patch
```

El paso 3 y el 4 piden `dotnet` en tu máquina; sin `dotnet`, cada uno se corre con `scripts/contenedor.sh` delante. Si la compuerta queda en rojo en el paso 1 con NU1903 sin que hayas tocado nada, es el caso de la primera corrida de §7.2: para ver los rojos del contrato, corré con `NuGetAudit=false` en el entorno.

### 7.4 Diferencias entre la corrida y las órdenes del lector

- **Dónde corre.** Todo corrió dentro de `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el clon montado: como ahí hay `dotnet`, `ci-local.sh` corre los pasos sin levantar otro contenedor, y el paso 0 usa el `git` de la imagen.
- **`NuGetAudit=false`** en la segunda corrida (§7.2).
- **El cambio de la tabla** se hizo con `sed` sobre el bloque de `documents.get`, y el parche con `git apply`, porque la imagen no trae `patch`.
- **La caché NuGet** fue una carpeta propia montada en `/nuget`.

### 7.5 Salida completa

#### Primera corrida, caso 1 (verde, `--hasta 4`): NU1903

```text

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.403

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determining projects to restore...
/w/Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj : error NU1903: Warning As Error: Package 'Microsoft.Bcl.Cryptography' 10.0.2 has a known high severity vulnerability, https://github.com/advisories/GHSA-jhxf-6qff-p2jg [/w/Demo/UICascaron.Demo.SinMaui.slnf]
  Failed to restore /w/Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (in 8.27 sec).
  Restored /w/Demo/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (in 14.61 sec).
  Restored /w/Demo/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (in 6.79 sec).
  Restored /w/Demo/tools/UICascaron.Tools/UICascaron.Tools.csproj (in 1 ms).
  Restored /w/Demo/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (in 2 ms).
  Restored /w/Demo/src/UICascaron.Core/UICascaron.Core.csproj (in 0.8 ms).
  Restored /w/Demo/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (in 3.45 sec).
/w/Demo/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj : error NU1903: Warning As Error: Package 'Microsoft.Extensions.Validation' 10.0.11 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/w/Demo/UICascaron.Demo.SinMaui.slnf]
  Failed to restore /w/Demo/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (in 1.23 sec).
/w/Demo/src/UICascaron.Content/UICascaron.Content.csproj : error NU1903: Warning As Error: Package 'Microsoft.Extensions.Validation' 10.0.11 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/w/Demo/UICascaron.Demo.SinMaui.slnf]
  Failed to restore /w/Demo/src/UICascaron.Content/UICascaron.Content.csproj (in 12.02 sec).

Build FAILED.

/w/Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj : error NU1903: Warning As Error: Package 'Microsoft.Bcl.Cryptography' 10.0.2 has a known high severity vulnerability, https://github.com/advisories/GHSA-jhxf-6qff-p2jg [/w/Demo/UICascaron.Demo.SinMaui.slnf]
/w/Demo/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj : error NU1903: Warning As Error: Package 'Microsoft.Extensions.Validation' 10.0.11 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/w/Demo/UICascaron.Demo.SinMaui.slnf]
/w/Demo/src/UICascaron.Content/UICascaron.Content.csproj : error NU1903: Warning As Error: Package 'Microsoft.Extensions.Validation' 10.0.11 has a known high severity vulnerability, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/w/Demo/UICascaron.Demo.SinMaui.slnf]
    0 Warning(s)
    3 Error(s)

Time Elapsed 00:00:28.89

real	0m29.288s
user	0m15.443s
sys	0m1.861s
rc=1
```

#### Segunda corrida, caso 1: verde, `--hasta 4`

```text

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.403

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determining projects to restore...
  Restored /w/Demo/src/UICascaron.Core/UICascaron.Core.csproj (in 103 ms).
  Restored /w/Demo/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (in 16 ms).
  Restored /w/Demo/src/UICascaron.Content/UICascaron.Content.csproj (in 138 ms).
  Restored /w/Demo/tools/UICascaron.Tools/UICascaron.Tools.csproj (in 2 ms).
  Restored /w/Demo/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (in 34 ms).
  Restored /w/Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (in 30 ms).
  Restored /w/Demo/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (in 3 ms).
  Restored /w/Demo/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (in 71 ms).
  Restored /w/Demo/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (in 7 ms).
  UICascaron.Core -> /w/Demo/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /w/Demo/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /w/Demo/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /w/Demo/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/Demo/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.40

=== 2. Core.Tests ===
Test run for /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:   226, Skipped:     0, Total:   226, Duration: 166 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Test run for /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:   102, Skipped:     0, Total:   102, Duration: 11 s - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Test run for /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    71, Skipped:     0, Total:    71, Duration: 862 ms - UICascaron.Gate.Tests.dll (net10.0)

real	0m24.890s
user	0m9.514s
sys	0m1.097s
rc=0
```

#### Caso 2: el código frente a `contrato.json`

```text

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.403

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determining projects to restore...
  All projects are up-to-date for restore.
  UICascaron.Core -> /w/Demo/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /w/Demo/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Update.Tests -> /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Content.Kit -> /w/Demo/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Core.Tests -> /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /w/Demo/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/Demo/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Content -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.47

=== 2. Core.Tests ===
Test run for /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:   226, Skipped:     0, Total:   226, Duration: 403 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Test run for /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:   102, Skipped:     0, Total:   102, Duration: 5 s - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Test run for /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed ElCodigoCoincideConContratoJson [53 ms]
  Error Message:
   Código frente a src/UICascaron.Core/Contracts/contrato.json: el contrato cambió y la versión del puente sigue en 1.4.0; corresponde subir el MAYOR (P3). Diferencias:
  - [Mayor] «documents.get», parámetros: «id» cambió de tipo string → int
Después de subir ContratoDelPuente.Version, regenerá la instantánea con: dotnet run --project tools/UICascaron.Tools -- contrato
  Stack Trace:
     at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /w/Demo/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40

1)    at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /w/Demo/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40



Failed!  - Failed:     1, Passed:    70, Skipped:     0, Total:    71, Duration: 788 ms - UICascaron.Gate.Tests.dll (net10.0)

real	0m19.694s
user	0m11.424s
sys	0m1.076s
rc=1
```

#### Caso 3: `contrato` regenerado

```text
contrato 1.4.0 escrito en src/UICascaron.Core/Contracts/contrato.json

real	0m2.508s
user	0m1.749s
sys	0m0.168s
rc=0
```

#### Caso 3: `contrato.json` frente a la base

```text

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.403

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determining projects to restore...
  Restored /w/Demo/src/UICascaron.Core/UICascaron.Core.csproj (in 70 ms).
  Restored /w/Demo/tools/UICascaron.Tools/UICascaron.Tools.csproj (in 121 ms).
  7 of 9 projects are up-to-date for restore.
  UICascaron.Core -> /w/Demo/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /w/Demo/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Update.Tests -> /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Content.Kit -> /w/Demo/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Tools -> /w/Demo/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/Demo/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Content -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.59

=== 2. Core.Tests ===
Test run for /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:   226, Skipped:     0, Total:   226, Duration: 283 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Test run for /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:   102, Skipped:     0, Total:   102, Duration: 9 s - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Test run for /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed LaVersionSubeSegunLaClasificacionFrenteALaBase [15 ms]
  Error Message:
     Base del PR (1.4.0) frente a este PR (1.4.0): el contrato cambió y la versión del puente sigue en 1.4.0; corresponde subir el MAYOR (P3). Diferencias:
  - [Mayor] «documents.get», parámetros: «id» cambió de tipo string → int
Assert.That(problema, Is.Null)
  Expected: null
  But was:  "el contrato cambió y la versión del puente sigue en 1.4.0; corresponde subir el MAYOR (P3)"

  Stack Trace:
     at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.LaVersionSubeSegunLaClasificacionFrenteALaBase() in /w/Demo/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 64

1)    at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.LaVersionSubeSegunLaClasificacionFrenteALaBase() in /w/Demo/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 64



Failed!  - Failed:     1, Passed:    70, Skipped:     0, Total:    71, Duration: 666 ms - UICascaron.Gate.Tests.dll (net10.0)

real	0m21.516s
user	0m9.556s
sys	0m0.979s
rc=1
```

#### Caso 4a: sin `CI`

```text
  Determining projects to restore...
  Restored /w/Demo/src/UICascaron.Core/UICascaron.Core.csproj (in 65 ms).
  Restored /w/Demo/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (in 41 ms).
  Restored /w/Demo/src/UICascaron.Content/UICascaron.Content.csproj (in 141 ms).
  Restored /w/Demo/tools/UICascaron.Tools/UICascaron.Tools.csproj (in 2 ms).
  Restored /w/Demo/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (in 32 ms).
  Restored /w/Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (in 16 ms).
  Restored /w/Demo/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (in 43 ms).
  Restored /w/Demo/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (in 5 ms).
  Restored /w/Demo/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (in 18 ms).
/w/Demo/src/UICascaron.Core/Contracts/VersionSemantica.cs(47,13): warning CS0219: The variable 'sinUso' is assigned but its value is never used [/w/Demo/src/UICascaron.Core/UICascaron.Core.csproj]
  UICascaron.Core -> /w/Demo/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /w/Demo/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Update.Tests -> /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Content.Kit -> /w/Demo/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Core.Tests -> /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /w/Demo/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/Demo/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Content -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Build succeeded.

/w/Demo/src/UICascaron.Core/Contracts/VersionSemantica.cs(47,13): warning CS0219: The variable 'sinUso' is assigned but its value is never used [/w/Demo/src/UICascaron.Core/UICascaron.Core.csproj]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.74

real	0m10.968s
user	0m4.344s
sys	0m0.429s
rc=0
```

#### Caso 4b: con `CI=true`

```text
  Determining projects to restore...
  Restored /w/Demo/tools/UICascaron.Tools/UICascaron.Tools.csproj (in 75 ms).
  Restored /w/Demo/src/UICascaron.Core/UICascaron.Core.csproj (in 2 ms).
  Restored /w/Demo/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (in 94 ms).
  Restored /w/Demo/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (in 14 ms).
  Restored /w/Demo/src/UICascaron.Content/UICascaron.Content.csproj (in 52 ms).
  Restored /w/Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (in 5 ms).
  Restored /w/Demo/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (in 3 ms).
  Restored /w/Demo/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (in 36 ms).
  Restored /w/Demo/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (in 9 ms).
/w/Demo/src/UICascaron.Core/Contracts/VersionSemantica.cs(47,13): error CS0219: The variable 'sinUso' is assigned but its value is never used [/w/Demo/src/UICascaron.Core/UICascaron.Core.csproj]

Build FAILED.

/w/Demo/src/UICascaron.Core/Contracts/VersionSemantica.cs(47,13): error CS0219: The variable 'sinUso' is assigned but its value is never used [/w/Demo/src/UICascaron.Core/UICascaron.Core.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:02.15

real	0m3.356s
user	0m1.933s
sys	0m0.281s
rc=1
```

## 8. Desde la máquina: `ci-local.sh` con `scripts/contenedor.sh`

### 8.1 Qué se corrió

El camino del lector que §4 deja afuera: `scripts/ci-local.sh` corrido en una máquina sin `dotnet`, así que cada paso va dentro de la imagen de compilación por `scripts/contenedor.sh`. La demo es la de §1, `e63fe48`, exportada fuera de git como en el paso 1 del lector. Dos órdenes: la compuerta en verde (`--hasta 4`) y el aviso que se vuelve error (`--hasta 1`, con el parche aplicado y deshecho con `patch`).

- **La imagen** se construyó desde `contenedor/Dockerfile` de `e63fe48`, sin caché, con la misma orden que da `scripts/imagen.sh` la primera vez (§8.4). Tardó 20 min 40 s y pesa 8.754.314.414 B. La huella es la misma, `f327f6144f9b`.
- **El volumen de la caché NuGet** es nuevo y vacío, como en una máquina limpia: lo crea `contenedor.sh`.
- **Recursos de cada contenedor:** 2 CPU y 4 GB de memoria.
- **Fecha:** 2026-12-10, de 08:50 a 09:21 UTC.

### 8.2 Resultado

| Intento | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| 1 | `scripts/ci-local.sh --hasta 4` | El paso 0 dice «base: la demo no está en un repositorio git → base vacía» y el SDK es 10.0.400. En el paso 1, la restauración no puede escribir en la caché: «error : Access to the path '/nuget/packages' is denied.» | **1** |
| 2 | el volumen con el dueño de quien llama (§8.3) y `scripts/ci-local.sh --hasta 4` | El paso 1 restaura y se corta con dos `error NU1903: Advertencia como error`: «El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida» (en `UICascaron.Content`) y lo mismo de `Microsoft.Bcl.Cryptography` 10.0.2 (en `UICascaron.Receptor`). «0 Advertencia(s), 2 Errores» | **1** |
| 2 | el parche del aviso y `scripts/ci-local.sh --hasta 1` | Los mismos dos NU1903; el build no llega a compilar `VersionSemantica.cs`, así que no aparece CS0219 | **1** |

Lo que muestra la corrida:

1. **El volumen nuevo es de `root`.** `contenedor.sh` crea `fc-nuget` con `docker volume create` y corre el contenedor con el usuario de quien llama (`-u "$(id -u):$(id -g)"`). El volumen nuevo se monta con dueño `root:root` y permisos 755 (lo leyó `stat` dentro de la imagen), y ese usuario no puede escribir en él. En la máquina del lector, la primera compuerta falla así hasta que el volumen cambia de dueño. El guion de la app ya lo hace con otro volumen, el del almacén de claves (`Demo/scripts/guion.sh` en `v0.1.3`, L318: `docker run --rm -u 0 … --entrypoint chown`); con `fc-nuget`, `contenedor.sh` no lo hace.
2. **La compuerta del 2026-12-09 hoy queda en rojo.** Con el mismo commit, la misma receta y el mismo SDK que la corrida 1 de §2, el paso 1 no pasa: la restauración avisa de dos dependencias con una vulnerabilidad publicada y `CI=true` vuelve el aviso error. Los dos paquetes no se nombran en ningún proyecto de la demo. Por qué el 2026-12-09 no salió el aviso no se comprobó. En un clon de `main` pasa lo mismo, y con `NuGetAudit=false` la compuerta queda en verde (§7.2).
3. **Las rutas empiezan por `/work/`.** Los mensajes del paso 1 nombran `/work/src/UICascaron.Content/UICascaron.Content.csproj` y `/work/UICascaron.Demo.SinMaui.slnf`: es la carpeta donde `contenedor.sh` monta la demo.

### 8.3 Las órdenes

```bash
cd ~/compuerta                     # la demo de e63fe48, fuera de git (§3, paso 1)
scripts/ci-local.sh --hasta 4      # la primera vez construye la imagen y crea el volumen fc-nuget

# Si el paso 1 dice «Access to the path '/nuget/packages' is denied», el volumen es de root:
docker run --rm -u 0 -v fc-nuget:/nuget --entrypoint chown fc-demo-build:f327f6144f9b "$(id -u):$(id -g)" /nuget
scripts/ci-local.sh --hasta 4

patch -p1 < etapas/aviso-promovido-a-error.patch
scripts/ci-local.sh --hasta 1
patch -R -p1 < etapas/aviso-promovido-a-error.patch
```

### 8.4 Diferencias entre la corrida y las órdenes del lector

- **La imagen** se construyó con `docker build --no-cache -t <otro nombre>:f327f6144f9b contenedor/`, la orden de `scripts/imagen.sh` (L17) con otra etiqueta, y se le pasó a `contenedor.sh` con `FC_IMAGEN`: así la construcción ocurre aunque la máquina ya tenga una imagen con esa huella. `--no-cache` hace que ninguna capa salga de una construcción anterior, como en una máquina limpia.
- **El volumen y el contenedor** se llamaron de otra manera (`FC_NUGET` y `FC_NOMBRE`), y las opciones de recursos y etiquetas fueron por `FC_DOCKER`. El cambio de dueño del volumen se hizo con la orden de §8.3, con esa imagen.
- **El tiempo de la imagen** (20 min 40 s) es el de una máquina con otras cargas: la instalación de los paquetes del sistema tardó 636 s; el SDK de Android, 274 s; la carga de trabajo de MAUI, 139 s; y exportar las capas, 126 s.

### 8.5 Salida completa

#### La imagen: `docker build --no-cache` (sólo el encabezado y el cierre de cada paso; el registro completo tiene 604 líneas)

```text
#1 [internal] load build definition from Dockerfile
#1 DONE 2.8s
#2 [internal] load metadata for mcr.microsoft.com/dotnet/sdk:10.0.400-noble@sha256:4beef5b8919dcaa2dc924233bd069257e883cc7a061e09088a97d152d6a48510
#2 DONE 1.0s
#3 [internal] load .dockerignore
#3 DONE 0.1s
#4 [1/7] FROM mcr.microsoft.com/dotnet/sdk:10.0.400-noble@sha256:4beef5b8919dcaa2dc924233bd069257e883cc7a061e09088a97d152d6a48510
#5 [2/7] RUN apt-get update && apt-get install -y --no-install-recommends         openjdk-17-jdk-headless         unzip zip curl git ca-certificates         libicu-dev locales         python3 openssl     && rm -rf /var/lib/apt/lists/*
#5 DONE 636.5s
#6 [3/7] RUN sed -i 's/^# es_AR.UTF-8/es_AR.UTF-8/; s/^# en_US.UTF-8/en_US.UTF-8/' /etc/locale.gen && locale-gen
#6 DONE 5.8s
#7 [4/7] RUN mkdir -p /opt/android-sdk/cmdline-tools     && curl -fsSL -o /tmp/cmdline.zip         https://dl.google.com/android/repository/commandlinetools-linux-13114758_latest.zip     && unzip -q /tmp/cmdline.zip -d /opt/android-sdk/cmdline-tools     && mv /opt/android-sdk/cmdline-tools/cmdline-tools /opt/android-sdk/cmdline-tools/latest     && rm /tmp/cmdline.zip
#7 DONE 18.8s
#8 [5/7] RUN yes | sdkmanager --licenses > /dev/null     && sdkmanager --install         "platform-tools"         "platforms;android-36"         "platforms;android-35"         "build-tools;36.0.0"         "build-tools;35.0.0"     && rm -rf /opt/android-sdk/.temp     && chmod -R a+rX /opt/android-sdk
#8 DONE 274.4s
#9 [6/7] RUN dotnet workload install maui-android --version 10.0.400.1 --skip-sign-check     && dotnet nuget locals all --clear
#9 DONE 139.4s
#10 [7/7] WORKDIR /work
#10 DONE 2.7s
#11 exporting layers 101.5s done
#11 naming to docker.io/library/<otro-nombre>:f327f6144f9b done
#11 DONE 125.5s
real	20m39,999s
user	0m0,957s
sys	0m0,455s
rc=0
```

#### El dueño del volumen, antes y después del cambio

```text
volumen antes: root:root 755
volumen después: 1000:1000 755
```

#### Intento 1: `scripts/ci-local.sh --hasta 4`

```text

=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 118 ms).
/usr/share/dotnet/sdk/10.0.400/NuGet.targets(198,5): error : Access to the path '/nuget/packages' is denied. [/work/UICascaron.Demo.SinMaui.slnf]
/usr/share/dotnet/sdk/10.0.400/NuGet.targets(198,5): error :   Permission denied [/work/UICascaron.Demo.SinMaui.slnf]

ERROR al compilar.

/usr/share/dotnet/sdk/10.0.400/NuGet.targets(198,5): error : Access to the path '/nuget/packages' is denied. [/work/UICascaron.Demo.SinMaui.slnf]
/usr/share/dotnet/sdk/10.0.400/NuGet.targets(198,5): error :   Permission denied [/work/UICascaron.Demo.SinMaui.slnf]
    0 Advertencia(s)
    1 Errores

Tiempo transcurrido 00:00:07.72

real	2m3,789s
user	0m0,059s
sys	0m0,067s
rc=1
```

#### Intento 2: `scripts/ci-local.sh --hasta 4`

```text

=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 10,75 s).
  Se ha restaurado /work/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 17,61 s).
/work/src/UICascaron.Content/UICascaron.Content.csproj : error NU1903: Advertencia como error: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/work/UICascaron.Demo.SinMaui.slnf]
  No se pudo restaurar /work/src/UICascaron.Content/UICascaron.Content.csproj (en 16,22 s).
  Se ha restaurado /work/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 9,81 s).
  Se ha restaurado /work/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 1 ms).
/work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj : error NU1903: Advertencia como error: El paquete "Microsoft.Bcl.Cryptography" 10.0.2 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-jhxf-6qff-p2jg [/work/UICascaron.Demo.SinMaui.slnf]
  No se pudo restaurar /work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 3,33 s).
  2 de 8 proyectos están actualizados para la restauración.

ERROR al compilar.

/work/src/UICascaron.Content/UICascaron.Content.csproj : error NU1903: Advertencia como error: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/work/UICascaron.Demo.SinMaui.slnf]
/work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj : error NU1903: Advertencia como error: El paquete "Microsoft.Bcl.Cryptography" 10.0.2 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-jhxf-6qff-p2jg [/work/UICascaron.Demo.SinMaui.slnf]
    0 Advertencia(s)
    2 Errores

Tiempo transcurrido 00:00:31.83

real	1m3,963s
user	0m0,074s
sys	0m0,043s
rc=1
```

#### Intento 2: el parche del aviso y `scripts/ci-local.sh --hasta 1`

```text

=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
/work/src/UICascaron.Content/UICascaron.Content.csproj : error NU1903: Advertencia como error: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/work/UICascaron.Demo.SinMaui.slnf]
/work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj : error NU1903: Advertencia como error: El paquete "Microsoft.Bcl.Cryptography" 10.0.2 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-jhxf-6qff-p2jg [/work/UICascaron.Demo.SinMaui.slnf]
  No se pudo restaurar /work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 1,67 s).
  No se pudo restaurar /work/src/UICascaron.Content/UICascaron.Content.csproj (en 1,87 s).
  6 de 8 proyectos están actualizados para la restauración.

ERROR al compilar.

/work/src/UICascaron.Content/UICascaron.Content.csproj : error NU1903: Advertencia como error: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53 [/work/UICascaron.Demo.SinMaui.slnf]
/work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj : error NU1903: Advertencia como error: El paquete "Microsoft.Bcl.Cryptography" 10.0.2 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-jhxf-6qff-p2jg [/work/UICascaron.Demo.SinMaui.slnf]
    0 Advertencia(s)
    2 Errores

Tiempo transcurrido 00:00:04.53

real	0m15,144s
user	0m0,071s
sys	0m0,027s
rc=1
```

## 9. Con la 0.1.5: la compuerta en verde sin `NuGetAudit=false`, el rojo del contrato y `ci-local.sh` desde la máquina

### 9.1 Qué se corrió

Lo de §7 y §8 con la versión 0.1.5 de UICascaron, sin `NuGetAudit=false`, en un clon del repositorio:

1. la compuerta en verde, `--hasta 4`, dentro de la imagen de compilación, con el clon montado (como §7);
2. el rojo de la instantánea del contrato de §7, caso 2: el parámetro `id` de `documents.get` pasa de `string` a `int` en `src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs`, sin subir el puente;
3. `scripts/ci-local.sh --hasta 4` desde la máquina, sin `dotnet`, en una sola corrida: el paso 0 con el `git` de la máquina y los pasos 1 a 4 en la imagen, por `scripts/contenedor.sh` (como §8).

Entre el caso 2 y el 3, `git checkout -- .` deshizo el cambio, y `git status --short` no nombró ningún archivo.

- **UICascaron:** clon con la etiqueta `v0.1.5` (`492255b3368f326c0886d756219de1d5840ca155`). `origin/main` está en el mismo commit, así que la base del paso 0 es la demo de `v0.1.5`.
- **Imagen:** `fc-demo-build:f327f6144f9b` (id `sha256:46289915b34c…`), la de §8, en los tres casos. La receta de `v0.1.5` da la misma huella. No se usó `mcr.microsoft.com/dotnet/sdk:10.0.403` como en §7: en la 0.1.5, `ci-local.sh` corre `python3 scripts/tokens.py --verificar` antes del paso 1, y la imagen de compilación trae `python3` (3.12.3), que instala su receta. Dentro, SDK 10.0.400.
- **La caché NuGet:** un volumen creado por `contenedor.sh` de la 0.1.5, con el dueño de quien llama y la etiqueta `uicascaron.dueno` (EJ-N13.1, `SALIDA.md` §10). Ya tenía paquetes de una corrida anterior: no es la máquina limpia de §8.
- **Recursos de cada contenedor:** 2 CPU y 4 GB de memoria.
- **Fecha:** 2026-12-11, de 02:05:26 a 02:08:10 UTC.

### 9.2 Resultado

| Caso | Orden | Paso que falla | Qué pasa | Salida |
| --- | --- | --- | --- | --- |
| 1. Verde, en la imagen | `scripts/ci-local.sh --hasta 4` | ninguno | «base: origin/main:Demo → salida/compuerta/base»; «tokens: las 3 salidas al día y 24 pares de contraste en su piso»; build 0 avisos, 0 errores; `Core.Tests` 226 de 226; `Update.Tests` 102 de 102; `Gate.Tests` 71 de 71. 37 s | 0 |
| 2. Código frente a `contrato.json` | el cambio en `TablaDeMetodos.cs` y `scripts/ci-local.sh --hasta 4` | 4, `Gate.Tests` | Falla `ElCodigoCoincideConContratoJson`: «el contrato cambió y la versión del puente sigue en 1.4.0; corresponde subir el MAYOR (P3)», con «[Mayor] «documents.get», parámetros: «id» cambió de tipo string → int». 70 de 71 | **1** |
| 3. Verde, desde la máquina | `scripts/ci-local.sh --hasta 4` | ninguno | Lo mismo que el caso 1, con las rutas en `/work/`. 1 min 35 s | 0 |

Lo que muestra la corrida:

1. **El rojo de hoy (§7.2 y §8.2) no está.** Sin `NuGetAudit=false`, la restauración no da `NU1903` y la compuerta queda en verde: la 0.1.5 sube ASP.NET Core a 10.0.16 y fija `Microsoft.Bcl.Cryptography` en 10.0.16 en el receptor (`Demo/Directory.Build.props` y `Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj`).
2. **La compuerta sigue cortando:** el cambio de forma de un método sin subir el puente da rojo en el paso 4, como en §7.2.
3. **Desde la máquina, sin cambiar el dueño del volumen.** El caso 3 no necesita la orden de `chown` de §8.3: el volumen nace con el dueño de quien llama.
4. **Un paso más antes del 1:** «Tokens de estilo al día y contraste en su piso», que pide `python3` donde corren los pasos.

### 9.3 Las órdenes, como las corre el lector

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron && git checkout v0.1.5 && cd Demo

# 1. La compuerta en verde, desde la máquina: sin dotnet, cada paso va en el contenedor de compilación
scripts/ci-local.sh --hasta 4

# 2. Cambiar la forma de un método sin subir el puente: en src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs,
#    en documents.get, C("id", "string") pasa a C("id", "int")
scripts/ci-local.sh --hasta 4
git checkout -- .
```

### 9.4 Diferencias entre la corrida y las órdenes del lector

- **Dónde corren los casos 1 y 2.** Dentro de la imagen de compilación, con el `contenedor.sh` del clon y el clon entero montado en `/w` (`FC_DOCKER="… -v <clon>:/w -w /w/Demo"`): como ahí hay `dotnet`, `ci-local.sh` corre los pasos sin levantar otro contenedor, y el paso 0 usa el `git` de la imagen. El caso 3 es la orden 1 del lector, tal cual.
- **El orden.** El lector corre el verde desde la máquina y después el rojo; la corrida hizo el verde y el rojo en la imagen, y después el verde desde la máquina.
- **El cambio de la tabla** se hizo con `sed` sobre el bloque de `documents.get`; el `git diff` está en la salida.
- **El volumen, el contenedor y los recursos** se pasaron con `FC_NUGET`, `FC_HOME`, `FC_NOMBRE` y `FC_DOCKER`. La caché NuGet no estaba vacía (§9.1).
- **El clon** se hizo desde una copia local del repositorio, en la etiqueta `v0.1.5`, con `origin/main` en el mismo commit.

El guion de los casos 1 y 2, montado en `/compuerta7.sh`:

```bash
#!/usr/bin/env bash
# Corre dentro de la imagen de compilación, con el clon en /w. Caso 1: verde; caso 2: rojo del contrato.
set -u
cd /w/Demo
echo "##### $(date -u +%FT%TZ) · git rev-parse HEAD origin/main"; git rev-parse HEAD origin/main
echo "##### python3 --version"; python3 --version
echo "##### caso 1 (verde): scripts/ci-local.sh --hasta 4 · $(date -u +%FT%TZ)"
scripts/ci-local.sh --hasta 4; echo "##### caso 1 rc=$? · $(date -u +%FT%TZ)"
sed -i '/new("documents.get",/,/\]),/ s/C("id", "string")/C("id", "int")/' src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
echo "##### git diff"; git diff
echo "##### caso 2 (contrato): scripts/ci-local.sh --hasta 4 · $(date -u +%FT%TZ)"
scripts/ci-local.sh --hasta 4; echo "##### caso 2 rc=$? · $(date -u +%FT%TZ)"
git checkout -- .
echo "##### git status --short (vacío si no quedó nada)"; git status --short; echo "##### fin"
```

### 9.5 Salida completa

`<clon>` es la carpeta del clon en la máquina.

#### Casos 1 y 2, en la imagen

```text
##### 2026-12-11T02:05:26Z · git rev-parse HEAD origin/main
492255b3368f326c0886d756219de1d5840ca155
492255b3368f326c0886d756219de1d5840ca155
##### python3 --version
Python 3.12.3
##### caso 1 (verde): scripts/ci-local.sh --hasta 4 · 2026-12-11T02:05:26Z

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 3 salidas al día y 24 pares de contraste en su piso

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /w/Demo/src/UICascaron.Core/UICascaron.Core.csproj (en 62 ms).
  Se ha restaurado /w/Demo/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (en 781 ms).
  Se ha restaurado /w/Demo/src/UICascaron.Content/UICascaron.Content.csproj (en 916 ms).
  Se ha restaurado /w/Demo/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 1 ms).
  Se ha restaurado /w/Demo/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 6,2 s).
  Se ha restaurado /w/Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 72 ms).
  Se ha restaurado /w/Demo/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 2 ms).
  Se ha restaurado /w/Demo/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 8,72 s).
  Se ha restaurado /w/Demo/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 1,53 s).
  UICascaron.Core -> /w/Demo/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /w/Demo/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /w/Demo/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Core.Tests -> /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Update.Tests -> /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Tools -> /w/Demo/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/Demo/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:26.19

=== 2. Core.Tests ===
Serie de pruebas para /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   226, Omitido:     0, Total:   226, Duración: 331 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   102, Omitido:     0, Total:   102, Duración: 4 s - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:    71, Omitido:     0, Total:    71, Duración: 1 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 1 rc=0 · 2026-12-11T02:06:03Z
##### git diff
diff --git a/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs b/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
index a6754b9..7c6c37e 100644
--- a/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
+++ b/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
@@ -31,7 +31,7 @@ public static class TablaDeMetodos
         // --- Documentos del contenido (P5: el contenido no hace DDL; guarda documentos JSON) ---
         new("documents.get",
             "Lee un documento por colección e id.",
-            [C("coleccion", "string"), C("id", "string")],
+            [C("coleccion", "string"), C("id", "int")],
             [C("documento", "Documento", opcional: true)]),
 
         new("documents.list",
##### caso 2 (contrato): scripts/ci-local.sh --hasta 4 · 2026-12-11T02:06:03Z

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 3 salidas al día y 24 pares de contraste en su piso

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /w/Demo/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /w/Demo/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Update.Tests -> /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Content.Kit -> /w/Demo/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Core.Tests -> /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /w/Demo/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /w/Demo/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Content -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /w/Demo/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:03.99

=== 2. Core.Tests ===
Serie de pruebas para /w/Demo/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   226, Omitido:     0, Total:   226, Duración: 403 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /w/Demo/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   102, Omitido:     0, Total:   102, Duración: 2 s - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /w/Demo/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.
  Con error ElCodigoCoincideConContratoJson [144 ms]
  Mensaje de error:
   Código frente a src/UICascaron.Core/Contracts/contrato.json: el contrato cambió y la versión del puente sigue en 1.4.0; corresponde subir el MAYOR (P3). Diferencias:
  - [Mayor] «documents.get», parámetros: «id» cambió de tipo string → int
Después de subir ContratoDelPuente.Version, regenerá la instantánea con: dotnet run --project tools/UICascaron.Tools -- contrato
  Seguimiento de la pila:
     at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /w/Demo/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40

1)    at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /w/Demo/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40



Con error! - Con error:     1, Superado:    70, Omitido:     0, Total:    71, Duración: 1 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 2 rc=1 · 2026-12-11T02:06:17Z
##### git status --short (vacío si no quedó nada)
##### fin
```

#### Caso 3, desde la máquina

```text
2026-12-11T02:06:35Z
$ scripts/ci-local.sh --hasta 4

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 3 salidas al día y 24 pares de contraste en su piso

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 1,52 s).
  Se ha restaurado /work/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 1,53 s).
  Se ha restaurado /work/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 2 ms).
  Se ha restaurado /work/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 36 ms).
  Se ha restaurado /work/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 3 ms).
  Se ha restaurado /work/src/UICascaron.Core/UICascaron.Core.csproj (en 2 ms).
  Se ha restaurado /work/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 55 ms).
  Se ha restaurado /work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (en 1,4 s).
  Se ha restaurado /work/src/UICascaron.Content/UICascaron.Content.csproj (en 1,62 s).
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:16.87

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   226, Omitido:     0, Total:   226, Duración: 275 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   102, Omitido:     0, Total:   102, Duración: 1 s - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:    71, Omitido:     0, Total:    71, Duración: 923 ms - UICascaron.Gate.Tests.dll (net10.0)

real	1m35,328s
user	0m0,159s
sys	0m0,119s
rc=0
2026-12-11T02:08:10Z
```

## 10. Con la 0.2.0: la compuerta en verde y el rojo del contrato, los dos desde la máquina

### 10.1 Qué se corrió

Las órdenes de §9.3 con la versión 0.2.0 de UICascaron, tal cual, en un clon del repositorio: el caso 1 (verde, `--hasta 4`) y el caso 2 (el parámetro `id` de `documents.get` pasa de `string` a `int` en `src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs`, sin subir el puente), los dos con `scripts/ci-local.sh` desde la máquina, sin `dotnet`: el paso 0 con el `git` de la máquina y los demás en la imagen, por `scripts/contenedor.sh`. Después, `git checkout -- .` y `git status --short`, vacío.

- **UICascaron:** clon en la etiqueta `v0.2.0` (`252f9ca3261a46ad3fcbc454b73d428010c777c5`). `git rev-parse origin/main` da el mismo commit: la base del paso 0 es la demo de `v0.2.0` («base: origin/main:Demo»).
- **Imagen:** `fc-demo-build:f327f6144f9b` (id `sha256:46289915b34c…`); la receta de `v0.2.0` da la misma huella. Dentro, SDK 10.0.400.
- **La caché NuGet:** un volumen de `contenedor.sh` que ya tenía los paquetes de EJ-N13.1, §11: no es una máquina limpia.
- **Recursos:** 2 CPU y 4 GB. **Fecha:** 2026-12-18, de 16:05:01 a 16:05:37 UTC.

### 10.2 Resultado

| Caso | Orden | Paso que falla | Qué pasa | Salida |
| --- | --- | --- | --- | --- |
| 1. Verde | `scripts/ci-local.sh --hasta 4` | ninguno | «tokens: las 3 salidas al día y 26 pares de contraste en su piso»; build 0 avisos, 0 errores; `Core.Tests` 267 de 267; `Update.Tests` 112 de 112; `Gate.Tests` 100 de 100. 25 s | 0 |
| 2. Código frente a `contrato.json` | el cambio en `TablaDeMetodos.cs` y `scripts/ci-local.sh --hasta 4` | 4, `Gate.Tests` | Falla `ElCodigoCoincideConContratoJson`: «el contrato cambió y la versión del puente sigue en 2.0.0; corresponde subir el MAYOR (P3)», con «[Mayor] «documents.get», parámetros: «id» cambió de tipo string → int». 99 de 100. 11 s | **1** |

Lo que muestra la corrida:

1. **La compuerta sigue cortando** con el mismo mensaje de §9.2; la versión del puente que nombra es ahora la 2.0.0.
2. **Los recuentos crecen** frente a §9.2 (226, 102 y 71 pruebas; 24 pares de contraste): la 0.2.0 suma pruebas (no se miró cuáles).
3. **Dos líneas nuevas antes del paso 1:** «0. Receta y comando del devcontainer» comprueba que `contenedor/Dockerfile` abre `.devcontainer/Dockerfile` y que el comando de la compuerta es el mismo en `dev.sh prueba` y en `compuerta.yml`.

### 10.3 Las órdenes, como las corre el lector

Las de §9.3, con la etiqueta `v0.2.0`:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron && git checkout v0.2.0 && cd Demo
scripts/ci-local.sh --hasta 4
# en src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs, en documents.get, C("id", "string") pasa a C("id", "int")
scripts/ci-local.sh --hasta 4
git checkout -- .
```

### 10.4 Los rodeos

Las órdenes del lector de §9.3 no tenían rodeos de la versión: el clon trae los guiones con su permiso. El rodeo de la corrida de §9 (los casos 1 y 2 dentro de la imagen, con el clon montado en `/w`, §9.4) ya no se usa: los dos casos corrieron desde la máquina, con salida 0 y 1 (§10.5).

### 10.5 Diferencias entre la corrida y las órdenes del lector

- **El clon** se hizo desde una copia local del repositorio, en la etiqueta `v0.2.0`, con `origin/main` en el mismo commit.
- **El cambio de la tabla** se hizo con el `sed` de §9.4; el `git diff` está en la salida.
- **El volumen, el contenedor y los recursos** fueron por `FC_NUGET`, `FC_HOME`, `FC_NOMBRE` y `FC_DOCKER`.

### 10.6 Salida completa

```text
##### git rev-parse HEAD origin/main · 2026-12-18T16:05:01Z
252f9ca3261a46ad3fcbc454b73d428010c777c5
252f9ca3261a46ad3fcbc454b73d428010c777c5
##### caso 1 (verde): scripts/ci-local.sh --hasta 4 · 2026-12-18T16:05:01Z

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 3 salidas al día y 26 pares de contraste en su piso

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 144 ms).
  Se ha restaurado /work/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 5,39 s).
  Se ha restaurado /work/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 6,94 s).
  Se ha restaurado /work/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 1 ms).
  Se ha restaurado /work/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 1 ms).
  Se ha restaurado /work/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 578 ms).
  Se ha restaurado /work/src/UICascaron.Core/UICascaron.Core.csproj (en 0,6 ms).
  Se ha restaurado /work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (en 5 ms).
  Se ha restaurado /work/src/UICascaron.Content/UICascaron.Content.csproj (en 11 ms).
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:14.91

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   267, Omitido:     0, Total:   267, Duración: 171 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   112, Omitido:     0, Total:   112, Duración: 323 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   100, Omitido:     0, Total:   100, Duración: 3 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 1 rc=0 (25 s)
##### git diff · 2026-12-18T16:05:26Z
diff --git a/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs b/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
index dda78a9..2a5433e 100644
--- a/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
+++ b/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
@@ -32,7 +32,7 @@ public static class TablaDeMetodos
         // --- Documentos del contenido (P5: el contenido no hace DDL; guarda documentos JSON) ---
         new("documents.get",
             "Lee un documento por colección e id.",
-            [C("coleccion", "string"), C("id", "string")],
+            [C("coleccion", "string"), C("id", "int")],
             [C("documento", "Documento", opcional: true)]),
 
         new("documents.list",
##### caso 2 (contrato): scripts/ci-local.sh --hasta 4 · 2026-12-18T16:05:26Z

=== 0. Base del PR ===
base: origin/main:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 3 salidas al día y 26 pares de contraste en su piso

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:03.53

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   267, Omitido:     0, Total:   267, Duración: 132 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   112, Omitido:     0, Total:   112, Duración: 272 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.
  Con error ElCodigoCoincideConContratoJson [35 ms]
  Mensaje de error:
   Código frente a src/UICascaron.Core/Contracts/contrato.json: el contrato cambió y la versión del puente sigue en 2.0.0; corresponde subir el MAYOR (P3). Diferencias:
  - [Mayor] «documents.get», parámetros: «id» cambió de tipo string → int
Después de subir ContratoDelPuente.Version, regenerá la instantánea con: dotnet run --project tools/UICascaron.Tools -- contrato
  Seguimiento de la pila:
     at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40

1)    at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40



Con error! - Con error:     1, Superado:    99, Omitido:     0, Total:   100, Duración: 3 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 2 rc=1 (11 s)
##### git status --short (vacío si no quedó nada) · 2026-12-18T16:05:37Z
##### fin · 2026-12-18T16:05:37Z
```

## 11. Con la base fija: `FC_BASE_REF=v0.2.0`, la compuerta en verde y el rojo del contrato (2026-12-18)

### 11.1 Qué se corrió

Las órdenes de §10.3 cambian de resultado sin que cambie el código: el paso 0 de `ci-local.sh` toma por defecto como base la demo de `origin/main`, y `origin/main` pasó a ser la `v0.3.0` (`ec645ce6e5cd…`), con el puente 2.1.0. Contra esa base, el código de la `v0.2.0` (puente 2.0.0) da rojo, porque la versión del puente baja. Ese rojo no se corrió: se comprobó con `git rev-parse` (las primeras líneas de §11.5). La corrida repite los casos 1 y 2 de §10 con `FC_BASE_REF=v0.2.0`, que `ci-local.sh` ya acepta en la `v0.2.0` (línea 17, en el uso; línea 99, `REF="${FC_BASE_REF:-origin/main}"`).

- **UICascaron:** clon en la etiqueta `v0.2.0` (`252f9ca3261a46ad3fcbc454b73d428010c777c5`); `origin/main` y `v0.3.0` dan `ec645ce6e5cd162c7b09c1b028646e1e18c3f2d6`.
- **Imagen:** `fc-demo-build:f327f6144f9b`, la de §10 (la receta de `v0.2.0` da esa huella).
- **La caché NuGet:** un volumen nuevo y vacío, sólo para esta corrida; los paquetes los bajó el primer intento (§11.4).
- **Recursos:** 2 CPU y 4 GB. **Fecha:** 2026-12-18, de 18:37:51 a 18:38:11 UTC.

### 11.2 Resultado

| Caso | Orden | Paso que falla | Qué pasa | Salida |
| --- | --- | --- | --- | --- |
| 1. Verde | `FC_BASE_REF=v0.2.0 scripts/ci-local.sh --hasta 4` | ninguno | «base: v0.2.0:Demo → salida/compuerta/base»; «tokens: las 3 salidas al día y 26 pares de contraste en su piso»; build 0 avisos, 0 errores; `Core.Tests` 267 de 267; `Update.Tests` 112 de 112; `Gate.Tests` 100 de 100. 10 s | 0 |
| 2. Código frente a `contrato.json` | el cambio en `TablaDeMetodos.cs` y `FC_BASE_REF=v0.2.0 scripts/ci-local.sh --hasta 4` | 4, `Gate.Tests` | Falla `ElCodigoCoincideConContratoJson`: «el contrato cambió y la versión del puente sigue en 2.0.0; corresponde subir el MAYOR (P3)», con «[Mayor] «documents.get», parámetros: «id» cambió de tipo string → int». 99 de 100. 10 s | **1** |

Lo que muestra la corrida:

1. **Con la base fija, el resultado es el de §10.2:** el mismo mensaje y los mismos recuentos (267, 112 y 100 pruebas; 26 pares de contraste).
2. **La línea del paso 0 nombra la base:** «base: v0.2.0:Demo», donde §10.6 decía «base: origin/main:Demo».

### 11.3 Las órdenes, como las corre el lector

Las de §10.3, con `FC_BASE_REF=v0.2.0`. `origin/main` avanza con cada versión que se publica; para probar una etiqueta, la base tiene que ser esa misma etiqueta, o la compuerta compara su código con el contrato de otra versión.

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron && git checkout v0.2.0 && cd Demo
FC_BASE_REF=v0.2.0 scripts/ci-local.sh --hasta 4
# en src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs, en documents.get, C("id", "string") pasa a C("id", "int")
FC_BASE_REF=v0.2.0 scripts/ci-local.sh --hasta 4
git checkout -- .
```

### 11.4 Diferencias entre la corrida y las órdenes del lector

En esta sección, `<corrida>` reemplaza el nombre de la corrida en los volúmenes, el contenedor y sus etiquetas.

- **El clon** se hizo desde una copia local del repositorio, en la etiqueta `v0.2.0`; en esa copia, `main` es la `v0.3.0`.
- **El guion** se llamó con `bash scripts/ci-local.sh`.
- **El cambio de la tabla** se hizo con un `sed` limitado a `documents.get` (`sed -i '/new("documents.get"/,+3 s/C("coleccion", "string"), C("id", "string")/C("coleccion", "string"), C("id", "int")/'`); el `git diff` está en la salida. Un primer intento, a las 18:36:58, usó el `sed` sin ese límite: cambió `id` en los cuatro métodos que lo tienen y la compuerta listó cuatro diferencias «[Mayor]». Se repitieron los dos casos con el `sed` limitado. Ese intento también llenó el volumen NuGet vacío (8 proyectos restaurados; caso 1 en 33 s, salida 0); la corrida de §11.5 lo encontró lleno.
- **El volumen, el contenedor y los recursos** fueron por `FC_NUGET=<corrida>-nuget`, `FC_HOME=<corrida>-home`, `FC_NOMBRE=<corrida>` y `FC_DOCKER="--cpus 2 --memory 4g"` con las etiquetas de `<corrida>`. Al terminar se borraron los dos volúmenes y el clon.

### 11.5 Salida completa

```text
##### git rev-parse HEAD v0.2.0 origin/main v0.3.0 · 2026-12-18T18:37:51Z
252f9ca3261a46ad3fcbc454b73d428010c777c5
252f9ca3261a46ad3fcbc454b73d428010c777c5
ec645ce6e5cd162c7b09c1b028646e1e18c3f2d6
ec645ce6e5cd162c7b09c1b028646e1e18c3f2d6
##### caso 1 (verde): FC_BASE_REF=v0.2.0 scripts/ci-local.sh --hasta 4 · 2026-12-18T18:37:51Z

=== 0. Base del PR ===
base: v0.2.0:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 3 salidas al día y 26 pares de contraste en su piso

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:03.20

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   267, Omitido:     0, Total:   267, Duración: 129 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   112, Omitido:     0, Total:   112, Duración: 261 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   100, Omitido:     0, Total:   100, Duración: 2 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 1 rc=0 (10 s)
##### git diff · 2026-12-18T18:38:01Z
diff --git a/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs b/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
index dda78a9..2a5433e 100644
--- a/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
+++ b/Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
@@ -32,7 +32,7 @@ public static class TablaDeMetodos
         // --- Documentos del contenido (P5: el contenido no hace DDL; guarda documentos JSON) ---
         new("documents.get",
             "Lee un documento por colección e id.",
-            [C("coleccion", "string"), C("id", "string")],
+            [C("coleccion", "string"), C("id", "int")],
             [C("documento", "Documento", opcional: true)]),
 
         new("documents.list",
##### caso 2 (contrato): FC_BASE_REF=v0.2.0 scripts/ci-local.sh --hasta 4 · 2026-12-18T18:38:01Z

=== 0. Base del PR ===
base: v0.2.0:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 3 salidas al día y 26 pares de contraste en su piso

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:03.31

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   267, Omitido:     0, Total:   267, Duración: 144 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   112, Omitido:     0, Total:   112, Duración: 251 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.
  Con error ElCodigoCoincideConContratoJson [33 ms]
  Mensaje de error:
   Código frente a src/UICascaron.Core/Contracts/contrato.json: el contrato cambió y la versión del puente sigue en 2.0.0; corresponde subir el MAYOR (P3). Diferencias:
  - [Mayor] «documents.get», parámetros: «id» cambió de tipo string → int
Después de subir ContratoDelPuente.Version, regenerá la instantánea con: dotnet run --project tools/UICascaron.Tools -- contrato
  Seguimiento de la pila:
     at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40

1)    at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40



Con error! - Con error:     1, Superado:    99, Omitido:     0, Total:   100, Duración: 2 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 2 rc=1 (10 s)
##### git status --short (vacío si no quedó nada) · 2026-12-18T18:38:11Z
##### fin · 2026-12-18T18:38:11Z
```

## 12. Corrida con UICascaron 0.5.0: `FC_BASE_REF=v0.5.0`, la compuerta en verde y el rojo del contrato (2026-12-19)

### 12.1 Qué se corrió

Las órdenes de §11.3 con la etiqueta `v0.5.0` y `FC_BASE_REF=v0.5.0`.

- **UICascaron:** clon en `v0.5.0` (`HEAD` = `e91bd9657e346dd5fb10ee2043fc7662c9a4e345`; la etiqueta es anotada: `git rev-parse v0.5.0` da el objeto de la etiqueta, `ff9920a…`). En la copia de la que se clonó, `main` es esa misma `e91bd96`.
- **Imagen:** `fc-demo-build:f327f6144f9b` (la receta de `v0.5.0` da esa huella). Dentro, SDK 10.0.400.
- **La caché NuGet:** un volumen propio de la corrida, ya usado por EJ-N13.1 §12 (no vacío, a diferencia de §11).
- **Recursos:** 2 CPU y 4 GB. **Fecha:** 2026-12-19, de 12:22:50 a 12:23:48 UTC.

### 12.2 Resultado

| Caso | Orden | Paso que falla | Qué pasa | Salida |
| --- | --- | --- | --- | --- |
| 1. Verde | `FC_BASE_REF=v0.5.0 scripts/ci-local.sh --hasta 4` | ninguno | «base: v0.5.0:Demo → salida/compuerta/base»; «tokens: las 4 salidas al día, 29 pares de contraste en su piso y el reemplazo probado…»; build 0 avisos, 0 errores; `Core.Tests` 350 de 350; `Update.Tests` 117 de 117; `Gate.Tests` 129 de 129. 33 s | 0 |
| 2. Código frente a `contrato.json` | el cambio en `TablaDeMetodos.cs` y la misma orden | 4, `Gate.Tests` | Falla `ElCodigoCoincideConContratoJson`: «el contrato cambió y la versión del puente sigue en 2.2.0; corresponde subir el MAYOR (P3)», con «[Mayor] «documents.get», parámetros: «id» cambió de tipo string → int». 128 de 129. 12 s | **1** |

Lo que cambia frente a §11:

1. **La compuerta sigue cortando** el mismo cambio de contrato, con el mismo texto; la versión del puente que nombra pasa de 2.0.0 a 2.2.0.
2. **Más pruebas:** 350, 117 y 129 (eran 267, 112 y 100).
3. **El paso de tokens prueba el reemplazo del estilo (ADR-0003):** 4 salidas y 29 pares de contraste (eran 3 y 26), y un paso nuevo, «Reemplazo del estilo por MSBuild»: «el alternativo cambió --primario a #2E6B3F; el sin contraste falló con UIC0002».
4. **El aviso P12 no sale** en ninguno de los dos casos (`grep P12`: 0 líneas); `ci-local.sh` no publica contenido, y en EJ-N13.1 §12 tampoco sale al publicar.

### 12.3 Las órdenes, como las corre el lector

Las de §11.3 con `v0.5.0` en las tres líneas que nombran la versión:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron && git checkout v0.5.0 && cd Demo
FC_BASE_REF=v0.5.0 scripts/ci-local.sh --hasta 4
# en src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs, en documents.get, C("id", "string") pasa a C("id", "int")
FC_BASE_REF=v0.5.0 scripts/ci-local.sh --hasta 4
git checkout -- .
```

### 12.4 Diferencias entre la corrida y las órdenes del lector

En esta sección, `<tmp>` es una carpeta temporal del contenedor.

- **El clon** se hizo desde una copia local del repositorio, en la etiqueta `v0.5.0`.
- **El cambio de la tabla**, con el `sed` limitado a `documents.get` de §11.4; el `git diff` está en la salida.
- **El volumen, el contenedor y los recursos** fueron por `FC_NUGET`, `FC_HOME`, `FC_NOMBRE` y `FC_DOCKER` con nombres y etiquetas de la corrida. Al terminar se borraron los volúmenes y el clon.

### 12.5 Salida completa

```text
##### git rev-parse HEAD v0.5.0 origin/main · 2026-12-19T12:22:50Z
e91bd9657e346dd5fb10ee2043fc7662c9a4e345
ff9920a0f8b754e660c7cdb91536a420357eba84
e91bd9657e346dd5fb10ee2043fc7662c9a4e345
##### caso 1 (verde): FC_BASE_REF=v0.5.0 scripts/ci-local.sh --hasta 4 · 2026-12-19T12:22:50Z

=== 0. Base del PR ===
base: v0.5.0:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 4 salidas al día, 29 pares de contraste en su piso y el reemplazo probado (el alternativo pasa y cambia CSS y XAML; el sin contraste y un nombre fuera del contrato fallan)

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 146 ms).
  Se ha restaurado /work/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 5,7 s).
  Se ha restaurado /work/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 1 ms).
  Se ha restaurado /work/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 10,1 s).
  Se ha restaurado /work/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 2 ms).
  Se ha restaurado /work/src/UICascaron.Core/UICascaron.Core.csproj (en 2 ms).
  Se ha restaurado /work/src/UICascaron.Content/UICascaron.Content.csproj (en 22 ms).
  Se ha restaurado /work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (en 4 ms).
  Se ha restaurado /work/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 7,97 s).
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:21.35

=== Reemplazo del estilo por MSBuild (ADR-0003): el alternativo cambia la hoja; el sin contraste falla ===
  tokens: escrito <tmp>/estilo.css
reemplazo: el alternativo cambió --primario a #2E6B3F; el sin contraste falló con UIC0002

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   350, Omitido:     0, Total:   350, Duración: 262 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   117, Omitido:     0, Total:   117, Duración: 288 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   129, Omitido:     0, Total:   129, Duración: 4 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 1 rc=0 (33 s)
##### git diff · 2026-12-19T12:23:36Z
 Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
-            [C("coleccion", "string"), C("id", "string")],
+            [C("coleccion", "string"), C("id", "int")],
##### caso 2 (contrato): FC_BASE_REF=v0.5.0 scripts/ci-local.sh --hasta 4 · 2026-12-19T12:23:36Z

=== 0. Base del PR ===
base: v0.5.0:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 4 salidas al día, 29 pares de contraste en su piso y el reemplazo probado (el alternativo pasa y cambia CSS y XAML; el sin contraste y un nombre fuera del contrato fallan)

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:03.39

=== Reemplazo del estilo por MSBuild (ADR-0003): el alternativo cambia la hoja; el sin contraste falla ===
  tokens: escrito <tmp>/estilo.css
reemplazo: el alternativo cambió --primario a #2E6B3F; el sin contraste falló con UIC0002

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   350, Omitido:     0, Total:   350, Duración: 258 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   117, Omitido:     0, Total:   117, Duración: 272 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.
  Con error ElCodigoCoincideConContratoJson [30 ms]
  Mensaje de error:
   Código frente a src/UICascaron.Core/Contracts/contrato.json: el contrato cambió y la versión del puente sigue en 2.2.0; corresponde subir el MAYOR (P3). Diferencias:
  - [Mayor] «documents.get», parámetros: «id» cambió de tipo string → int
Después de subir ContratoDelPuente.Version, regenerá la instantánea con: dotnet run --project tools/UICascaron.Tools -- contrato
  Seguimiento de la pila:
     at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40

1)    at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40



Con error! - Con error:     1, Superado:   128, Omitido:     0, Total:   129, Duración: 4 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 2 rc=1 (12 s)
##### git status --short (vacío si no quedó nada) · 2026-12-19T12:23:48Z
##### fin · 2026-12-19T12:23:48Z
```

## 13. Corrida con UICascaron 0.5.1: `FC_BASE_REF=v0.5.1`, la compuerta en verde y el rojo del contrato (2026-12-19)

### 13.1 Qué se corrió

Las órdenes de §12.3 con la etiqueta `v0.5.1` y `FC_BASE_REF=v0.5.1`.

- **UICascaron:** clon en `v0.5.1` (`HEAD` = `60bacf44e437253baa7705ae74e23c4b35939f6d`; la etiqueta es anotada: `git rev-parse v0.5.1` da el objeto de la etiqueta, `46cf931…`). En la copia de la que se clonó, `main` seguía en `e91bd96` (la `v0.5.0`).
- **Imagen:** `fc-demo-build:f327f6144f9b`, la misma de §12 (la receta no cambia entre `v0.5.0` y `v0.5.1`). Dentro, SDK 10.0.400.
- **La caché NuGet:** un volumen propio de la corrida, ya usado por EJ-N13.1 §13.
- **Recursos:** 2 CPU y 4 GB. **Fecha:** 2026-12-19, de 12:43:45 a 12:44:24 UTC.

### 13.2 Resultado

| Caso | Orden | Paso que falla | Qué pasa | Salida |
| --- | --- | --- | --- | --- |
| 1. Verde | `FC_BASE_REF=v0.5.1 scripts/ci-local.sh --hasta 4` | ninguno | «base: v0.5.1:Demo → salida/compuerta/base»; «tokens: las 4 salidas al día, 29 pares de contraste en su piso y el reemplazo probado…»; build 0 avisos, 0 errores; `Core.Tests` 350 de 350; `Update.Tests` 117 de 117; `Gate.Tests` 130 de 130. 27 s | 0 |
| 2. Código frente a `contrato.json` | el cambio en `TablaDeMetodos.cs` y la misma orden | 4, `Gate.Tests` | Falla `ElCodigoCoincideConContratoJson`: «el contrato cambió y la versión del puente sigue en 2.3.0; corresponde subir el MAYOR (P3)», con «[Mayor] «documents.get», parámetros: «id» cambió de tipo string → int». 129 de 130. 12 s | **1** |

### 13.3 Las órdenes, como las corre el lector

Las de §12.3 con `v0.5.1` en las tres líneas que nombran la versión:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron && git checkout v0.5.1 && cd Demo
FC_BASE_REF=v0.5.1 scripts/ci-local.sh --hasta 4
# en src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs, en documents.get, C("id", "string") pasa a C("id", "int")
FC_BASE_REF=v0.5.1 scripts/ci-local.sh --hasta 4
git checkout -- .
```

### 13.4 Diferencias con la corrida de la 0.5.0

1. **`Gate.Tests` suma una prueba:** 130 (eran 129); el rojo queda en 129 de 130. `Core.Tests` y `Update.Tests` siguen en 350 y 117.
2. **El rojo nombra el puente 2.3.0** (antes 2.2.0), con el mismo texto y la misma diferencia `[Mayor]`.
3. **El paso de tokens** da el mismo resultado: 4 salidas, 29 pares de contraste y el reemplazo del estilo probado.

### 13.5 Diferencias entre la corrida y las órdenes del lector

Las de §12.4. En esta sección, `<tmp>` es una carpeta temporal del contenedor.

### 13.6 Salida completa

```text
##### git rev-parse HEAD v0.5.1 origin/main · 2026-12-19T12:43:45Z
60bacf44e437253baa7705ae74e23c4b35939f6d
46cf9312de0cb118a75a540ba3cb2a926abb18f8
e91bd9657e346dd5fb10ee2043fc7662c9a4e345
##### caso 1 (verde): FC_BASE_REF=v0.5.1 scripts/ci-local.sh --hasta 4 · 2026-12-19T12:43:45Z

=== 0. Base del PR ===
base: v0.5.1:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 4 salidas al día, 29 pares de contraste en su piso y el reemplazo probado (el alternativo pasa y cambia CSS y XAML; el sin contraste y un nombre fuera del contrato fallan)

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 59 ms).
  Se ha restaurado /work/src/UICascaron.Core/UICascaron.Core.csproj (en 1 ms).
  Se ha restaurado /work/src/UICascaron.Content/UICascaron.Content.csproj (en 91 ms).
  Se ha restaurado /work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (en 2 ms).
  Se ha restaurado /work/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 4,8 s).
  Se ha restaurado /work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 4 ms).
  Se ha restaurado /work/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 1 ms).
  Se ha restaurado /work/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 1,19 s).
  Se ha restaurado /work/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 6,1 s).
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:15.11

=== Reemplazo del estilo por MSBuild (ADR-0003): el alternativo cambia la hoja; el sin contraste falla ===
  tokens: escrito <tmp>/estilo.css
reemplazo: el alternativo cambió --primario a #2E6B3F; el sin contraste falló con UIC0002

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   350, Omitido:     0, Total:   350, Duración: 231 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   117, Omitido:     0, Total:   117, Duración: 292 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   130, Omitido:     0, Total:   130, Duración: 4 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 1 rc=0 (27 s)
##### git diff · 2026-12-19T12:44:12Z
 Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
-            [C("coleccion", "string"), C("id", "string")],
+            [C("coleccion", "string"), C("id", "int")],
##### caso 2 (contrato): FC_BASE_REF=v0.5.1 scripts/ci-local.sh --hasta 4 · 2026-12-19T12:44:12Z

=== 0. Base del PR ===
base: v0.5.1:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 4 salidas al día, 29 pares de contraste en su piso y el reemplazo probado (el alternativo pasa y cambia CSS y XAML; el sin contraste y un nombre fuera del contrato fallan)

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:03.23

=== Reemplazo del estilo por MSBuild (ADR-0003): el alternativo cambia la hoja; el sin contraste falla ===
  tokens: escrito <tmp>/estilo.css
reemplazo: el alternativo cambió --primario a #2E6B3F; el sin contraste falló con UIC0002

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   350, Omitido:     0, Total:   350, Duración: 211 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   117, Omitido:     0, Total:   117, Duración: 262 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.
  Con error ElCodigoCoincideConContratoJson [30 ms]
  Mensaje de error:
   Código frente a src/UICascaron.Core/Contracts/contrato.json: el contrato cambió y la versión del puente sigue en 2.3.0; corresponde subir el MAYOR (P3). Diferencias:
  - [Mayor] «documents.get», parámetros: «id» cambió de tipo string → int
Después de subir ContratoDelPuente.Version, regenerá la instantánea con: dotnet run --project tools/UICascaron.Tools -- contrato
  Seguimiento de la pila:
     at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40

1)    at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40



Con error! - Con error:     1, Superado:   129, Omitido:     0, Total:   130, Duración: 4 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 2 rc=1 (12 s)
##### git status --short (vacío si no quedó nada) · 2026-12-19T12:44:24Z
##### fin · 2026-12-19T12:44:24Z
```

## 14. Corrida con UICascaron 0.5.2: `FC_BASE_REF=v0.5.2`, la compuerta en verde y el rojo del contrato (2026-12-19)

### 14.1 Qué se corrió

Las órdenes de §13.3 con la etiqueta `v0.5.2` y `FC_BASE_REF=v0.5.2`.

- **UICascaron:** clon en `v0.5.2` (`HEAD` = `0d3c710b9682f527995313d1dc6f646604c68d49`; la etiqueta es anotada: `git rev-parse v0.5.2` da el objeto de la etiqueta, `d81a017…`). En la copia de la que se clonó, `main` ya estaba en `0d3c710`.
- **Imagen:** `fc-demo-build:f327f6144f9b`, la misma de §12 y §13 (la receta no cambia entre `v0.5.1` y `v0.5.2`). Dentro, SDK 10.0.400.
- **La caché NuGet:** un volumen propio de la corrida, ya usado por EJ-N13.1 §14.
- **Recursos:** 2 CPU y 4 GB. **Fecha:** 2026-12-19, de 13:18:02 a 13:18:47 UTC.

### 14.2 Resultado

| Caso | Orden | Paso que falla | Qué pasa | Salida |
| --- | --- | --- | --- | --- |
| 1. Verde | `FC_BASE_REF=v0.5.2 scripts/ci-local.sh --hasta 4` | ninguno | «base: v0.5.2:Demo → salida/compuerta/base»; tokens: 4 salidas y 29 pares de contraste; build 0 avisos, 0 errores; `Core.Tests` 350/350, `Update.Tests` 117/117, `Gate.Tests` 134/134 (32 s) | 0 |
| 2. Código frente a `contrato.json` | el cambio en `TablaDeMetodos.cs` y la misma orden | 4, `Gate.Tests` | Falla `ElCodigoCoincideConContratoJson`: «el contrato cambió y la versión del puente sigue en 2.3.0; corresponde subir el MAYOR (P3)», con «[Mayor] «documents.get», parámetros: «id» cambió de tipo string → int»; 133 de 134 (13 s) | 1 |

### 14.3 Las órdenes, como las corre el lector

Las de §13.3 con `v0.5.2` en las tres líneas que nombran la versión:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron && git checkout v0.5.2 && cd Demo
FC_BASE_REF=v0.5.2 scripts/ci-local.sh --hasta 4
# en src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs, en documents.get, C("id", "string") pasa a C("id", "int")
FC_BASE_REF=v0.5.2 scripts/ci-local.sh --hasta 4
git checkout -- .
```

### 14.4 Diferencias con la corrida de la 0.5.1

1. **`Gate.Tests` suma cuatro pruebas:** 134 (eran 130), las de `Cascaron/PantallasDelCascaronTests.cs`, nuevo: sin colores `#…` escritos a mano en las pantallas, cada `{StaticResource X}` existe en `Tokens.xaml` o `Componentes.xaml`, el arranque y el ícono declarados, y el `Primario` como color de los dos. El rojo queda en 133 de 134. `Core.Tests` y `Update.Tests` siguen en 350 y 117.
2. **El rojo** tiene el mismo texto y la misma diferencia `[Mayor]`: el puente sigue en 2.3.0.
3. **El paso de tokens** da el mismo resultado: 4 salidas, 29 pares de contraste y el reemplazo del estilo probado.

### 14.5 Diferencias entre la corrida y las órdenes del lector

Las de §12.4, con el clon en la etiqueta `v0.5.2`. En esta sección, `<tmp>` es una carpeta temporal del contenedor.

### 14.6 Salida completa

```text
##### git rev-parse HEAD v0.5.2 origin/main · 2026-12-19T13:18:02Z
0d3c710b9682f527995313d1dc6f646604c68d49
d81a01746ba1fea2b770c2f76732ea944bcb68fb
0d3c710b9682f527995313d1dc6f646604c68d49
##### caso 1 (verde): FC_BASE_REF=v0.5.2 scripts/ci-local.sh --hasta 4 · 2026-12-19T13:18:02Z

=== 0. Base del PR ===
base: v0.5.2:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 4 salidas al día, 29 pares de contraste en su piso y el reemplazo probado (el alternativo pasa y cambia CSS y XAML; el sin contraste y un nombre fuera del contrato fallan)

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/tools/UICascaron.Tools/UICascaron.Tools.csproj (en 61 ms).
  Se ha restaurado /work/src/UICascaron.Core/UICascaron.Core.csproj (en 1 ms).
  Se ha restaurado /work/src/UICascaron.Content/UICascaron.Content.csproj (en 934 ms).
  Se ha restaurado /work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj (en 2 ms).
  Se ha restaurado /work/tests/UICascaron.Core.Tests/UICascaron.Core.Tests.csproj (en 4,65 s).
  Se ha restaurado /work/tools/UICascaron.Receptor/UICascaron.Receptor.csproj (en 254 ms).
  Se ha restaurado /work/tests/UICascaron.Update.Tests/UICascaron.Update.Tests.csproj (en 2 ms).
  Se ha restaurado /work/tests/UICascaron.Gate.Tests/UICascaron.Gate.Tests.csproj (en 1,5 s).
  Se ha restaurado /work/tools/UICascaron.Shell.Diseno/UICascaron.Shell.Diseno.csproj (en 7,16 s).
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:21.23

=== Reemplazo del estilo por MSBuild (ADR-0003): el alternativo cambia la hoja; el sin contraste falla ===
  tokens: escrito <tmp>/estilo.css
reemplazo: el alternativo cambió --primario a #2E6B3F; el sin contraste falló con UIC0002

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   350, Omitido:     0, Total:   350, Duración: 316 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   117, Omitido:     0, Total:   117, Duración: 341 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   134, Omitido:     0, Total:   134, Duración: 5 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 1 rc=0 (32 s)
##### git diff · 2026-12-19T13:18:34Z
 Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
-            [C("coleccion", "string"), C("id", "string")],
+            [C("coleccion", "string"), C("id", "int")],
##### caso 2 (contrato): FC_BASE_REF=v0.5.2 scripts/ci-local.sh --hasta 4 · 2026-12-19T13:18:34Z

=== 0. Base del PR ===
base: v0.5.2:Demo → salida/compuerta/base

=== 0. Receta y comando del devcontainer ===
receta: las 34 líneas de instrucciones de contenedor/Dockerfile abren .devcontainer/Dockerfile
comando: «bash Demo/scripts/ci-local.sh --hasta 4» es el de dev.sh prueba y el de compuerta.yml

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== Tokens de estilo al día y contraste en su piso (estilo/tokens.json, T1-12) ===
tokens: las 4 salidas al día, 29 pares de contraste en su piso y el reemplazo probado (el alternativo pasa y cambia CSS y XAML; el sin contraste y un nombre fuera del contrato fallan)

=== 1. Build sin el cascarón MAUI, avisos como error ===
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  UICascaron.Core -> /work/src/UICascaron.Core/bin/Release/net10.0/UICascaron.Core.dll
  UICascaron.Shell.Diseno -> /work/tools/UICascaron.Shell.Diseno/bin/Release/net10.0/UICascaron.Shell.Diseno.dll
  UICascaron.Content.Kit -> /work/src/UICascaron.Content.Kit/bin/Release/net10.0/UICascaron.Content.Kit.dll
  UICascaron.Core.Tests -> /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll
  UICascaron.Update.Tests -> /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll
  UICascaron.Tools -> /work/tools/UICascaron.Tools/bin/Release/net10.0/UICascaron.Tools.dll
  UICascaron.Receptor -> /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll
  UICascaron.Gate.Tests -> /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll
  UICascaron.Content -> /work/src/UICascaron.Content/bin/Release/net10.0/UICascaron.Content.dll
  UICascaron.Content (Blazor output) -> /work/src/UICascaron.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:03.48

=== Reemplazo del estilo por MSBuild (ADR-0003): el alternativo cambia la hoja; el sin contraste falla ===
  tokens: escrito <tmp>/estilo.css
reemplazo: el alternativo cambió --primario a #2E6B3F; el sin contraste falló con UIC0002

=== 2. Core.Tests ===
Serie de pruebas para /work/tests/UICascaron.Core.Tests/bin/Release/net10.0/UICascaron.Core.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   350, Omitido:     0, Total:   350, Duración: 319 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Serie de pruebas para /work/tests/UICascaron.Update.Tests/bin/Release/net10.0/UICascaron.Update.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.

Correctas! - Con error:     0, Superado:   117, Omitido:     0, Total:   117, Duración: 267 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Serie de pruebas para /work/tests/UICascaron.Gate.Tests/bin/Release/net10.0/UICascaron.Gate.Tests.dll (.NETCoreApp,Version=v10.0)
1 archivos de prueba en total coincidieron con el patrón especificado.
  Con error ElCodigoCoincideConContratoJson [30 ms]
  Mensaje de error:
   Código frente a src/UICascaron.Core/Contracts/contrato.json: el contrato cambió y la versión del puente sigue en 2.3.0; corresponde subir el MAYOR (P3). Diferencias:
  - [Mayor] «documents.get», parámetros: «id» cambió de tipo string → int
Después de subir ContratoDelPuente.Version, regenerá la instantánea con: dotnet run --project tools/UICascaron.Tools -- contrato
  Seguimiento de la pila:
     at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40

1)    at UICascaron.Gate.Tests.Contrato.InstantaneaDelContratoTests.ElCodigoCoincideConContratoJson() in /work/tests/UICascaron.Gate.Tests/Contrato/InstantaneaDelContratoTests.cs:line 40



Con error! - Con error:     1, Superado:   133, Omitido:     0, Total:   134, Duración: 4 s - UICascaron.Gate.Tests.dll (net10.0)
##### caso 2 rc=1 (13 s)
##### git status --short (vacío si no quedó nada) · 2026-12-19T13:18:47Z
##### fin · 2026-12-19T13:18:47Z
```
