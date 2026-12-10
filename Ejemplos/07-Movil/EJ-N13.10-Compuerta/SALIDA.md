# EJ-N13.10 · La compuerta en verde y tres rojos provocados — salida

## Índice

1. Qué se corrió
2. Resultado, corrida por corrida
3. Las órdenes
4. Diferencias entre la corrida y las órdenes del lector
5. Hallazgos (para UICascaron)
6. Salida completa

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
