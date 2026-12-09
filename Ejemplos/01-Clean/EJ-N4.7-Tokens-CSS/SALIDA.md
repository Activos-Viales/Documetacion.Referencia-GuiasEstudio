# EJ-N4.7 · Salida

`Tokens.css` del laboratorio, en su revisión pública: la aplicación lo sirve y lo enlaza antes que la hoja de componentes; se mide si el resto del código respeta la regla de su encabezado (ningún color fuera de los tokens), qué tokens se usan y el contraste de cada token de texto.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:56:05 a 06:56:31 (hora de Argentina; 09:56:05 a 09:56:31 UTC, como la muestra el contenedor). Es la misma corrida que EJ-N4.6 (pasos 0 a 5 en su `SALIDA.md`).
- **Código:** https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f402054f8b256489e875e10879852dcfc16d`, carpeta `src/MovilidadUrbana.Web`, sin cambios; y `contraste.cs`, de esta carpeta.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, SDK 10.0.403. La aplicación se compila y arranca como dice la `SALIDA.md` de EJ-N4.6. `contraste.cs` corre con `dotnet run` desde esta carpeta (toma el `global.json` del repo de guías; no usa paquetes).
- **Las búsquedas** (`grep`) corren en `src/MovilidadUrbana.Web`, sin `bin/` ni `obj/`, sobre `.css`, `.razor` y `.cs`.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 6 | las hojas que enlaza `/encuesta` | 0 | primero `css/Tokens.…css` y después `css/Componentes.…css` (con huella en el nombre). `/css/Tokens.css`: **200** `text/css`, igual byte a byte al archivo del repo |
| 7 | tokens definidos y usados | 0 | **61** tokens definidos. Los más usados: `--space-2` (40 veces), `--space-4` (23), `--space-5` y `--space-3` (21), `--color-text-secondary` (17), `--color-brand-primary` (16) |
| 8 | tokens usados que `Tokens.css` no define | 0 | **ninguno** |
| 9 | colores literales fuera de `Tokens.css` | 1 | **ninguno** (el `grep` no encuentra nada y sale con 1): la regla del encabezado se cumple en esta revisión |
| 10 | dónde se usa `--color-text-tertiary` | 0 | 6 lugares de `Componentes.css` (líneas 212, 358, 370, 390, 695 y 890) |
| 11 | contraste de los tokens de texto (`contraste.cs`) | **1** | 8 pares pasan 4,5:1; **`--color-text-tertiary` no**: 3,48:1 sobre el fondo primario y 3,08:1 sobre el secundario |

## Lo que sirve a quien escribe

- **La regla «ningún color fuera de los tokens» se puede verificar, y aquí se cumple** (pasos 8 y 9): ningún `var(--…)` apunta a un token que no existe y no hay un solo color literal fuera de `Tokens.css`. Un criterio que sólo contara `<style` en las páginas no lo vería: un `style="color:#c00"` pasaría; el `grep` del paso 9 lo atrapa.
- **Lo que el `grep` no ve:** un color con nombre (`red`), `hsl(…)` o un valor que entra por C# armado en tiempo de ejecución. El patrón busca hexadecimales de 3 y 6 cifras y `rgb(`/`rgba(`.
- **Tokens no es lo mismo que accesible** (paso 11): `--color-text-tertiary` (`#8A8A82`) da 3,48:1 sobre blanco. El piso de WCAG 2.2 para texto normal es 4,5:1 (criterio 1.4.3); 3:1 vale sólo para texto grande. Se usa como color de texto en `Componentes.css` (paso 10); qué texto pinta cada una de esas reglas, y de qué tamaño, no se midió. `contraste.cs` sale con 1 por ese par, así que sirve de compuerta en una integración continua.
- **La fórmula** es la de WCAG 2.2 (https://www.w3.org/TR/WCAG22/, consultado el 2026-12-09): luminancia relativa con el umbral `RsRGB <= 0.04045` y «L = 0.2126 * R + 0.7152 * G + 0.0722 * B»; relación «(L1 + 0.05) / (L2 + 0.05)».
- El estilo es el del laboratorio (nombres `--color-…`, `--space-…`): es ejemplo del concepto. La hoja del panel usa otros nombres (EJ-N4.13, `componentes.css`).
- Ruido que no es del ejemplo: el paso 12 muestra el arranque de la aplicación (EF Core crea las tablas de SQLite).

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos (la numeración es la de la corrida común con EJ-N4.6, de la que aquí van los pasos 0 a 2 y 6 a 12). La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T09:56:05+00:00
### 0. El SDK
$ dotnet --version
10.0.403
[rc=0]

### 1. La aplicación del laboratorio, en la revisión 1f02f40: compila
$ dotnet build 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:13.94
[rc=0]

### 2. La aplicación corre
listo a los 3 s

### 6. EJ-N4.7: la página enlaza las dos hojas, primero la de tokens
$ grep -oE '<link rel="stylesheet" href="[^"]*css/[^"]*"' /tmp/e1.html
<link rel="stylesheet" href="css/Tokens.6kljhbj10y.css"
<link rel="stylesheet" href="css/Componentes.d4s9dw80fq.css"
[rc=0]
$ curl -s -o /tmp/tokens.css -w 'HTTP %{http_code} %{content_type}\n' http://127.0.0.1:5090/css/Tokens.css
HTTP 200 text/css
[rc=0]
$ cmp /tmp/tokens.css wwwroot/css/Tokens.css && echo 'igual al archivo del repo'
igual al archivo del repo
[rc=0]

### 7. EJ-N4.7: cuántos tokens define Tokens.css y cuántos usa el resto
$ grep -cE '^\s*--[a-z0-9-]+:' wwwroot/css/Tokens.css
61
[rc=0]
$ grep -rhoE 'var\(--[a-z0-9-]+' --include=*.css --include=*.razor --include=*.cs --exclude-dir=bin --exclude-dir=obj . | sort | uniq -c | sort -rn | head -n 12
     40 var(--space-2
     23 var(--space-4
     21 var(--space-5
     21 var(--space-3
     17 var(--color-text-secondary
     16 var(--color-brand-primary
     13 var(--font-size-body
     13 var(--border-hairline
     11 var(--color-background-primary
     10 var(--font-size-caption
      9 var(--space-1
      9 var(--font-weight-body-strong
[rc=0]

### 8. EJ-N4.7: tokens que se usan y Tokens.css no define
$ comm -13 /tmp/definidos /tmp/usados
[rc=0]

### 9. EJ-N4.7: colores literales fuera de Tokens.css (la regla de su línea 4)
$ grep -rnE '#[0-9A-Fa-f]{6}\b|#[0-9A-Fa-f]{3}\b|rgba?\(' --include=*.css --include=*.razor --include=*.cs --exclude-dir=bin --exclude-dir=obj . | grep -v '^./wwwroot/css/Tokens.css:'
[rc=1]

### 10. EJ-N4.7: dónde se usa el texto terciario
$ grep -rnE 'color-text-tertiary' --include=*.css --include=*.razor --exclude-dir=bin --exclude-dir=obj . | grep -v '^./wwwroot/css/Tokens.css:'
./wwwroot/css/Componentes.css:212:    color: var(--color-text-tertiary);
./wwwroot/css/Componentes.css:358:    color: var(--color-text-tertiary);
./wwwroot/css/Componentes.css:370:    color: var(--color-text-tertiary);
./wwwroot/css/Componentes.css:390:    color: var(--color-text-tertiary);
./wwwroot/css/Componentes.css:695:    color: var(--color-text-tertiary);
./wwwroot/css/Componentes.css:890:.mq-serie-6 { fill: var(--color-text-tertiary); background-color: var(--color-text-tertiary); }
[rc=0]

### 11. EJ-N4.7: el contraste de cada token de texto (contraste.cs)
$ dotnet run contraste.cs -- /lab/src/MovilidadUrbana.Web/wwwroot/css/Tokens.css :root --color-text-primary:--color-background-primary --color-text-secondary:--color-background-primary --color-text-tertiary:--color-background-primary --color-text-tertiary:--color-background-secondary --color-text-danger:--color-background-primary --color-text-on-brand:--color-brand-primary --color-text-success:--color-background-success --color-text-warning:--color-background-warning --color-text-error:--color-background-error --color-text-info:--color-background-info
Tokens.css, :root
  --color-text-primary #1A1A18 sobre --color-background-primary #FFFFFF: 17.43:1, pasa 4,5:1
  --color-text-secondary #5C5C57 sobre --color-background-primary #FFFFFF: 6.72:1, pasa 4,5:1
  --color-text-tertiary #8A8A82 sobre --color-background-primary #FFFFFF: 3.48:1, NO pasa 4,5:1 (sólo texto grande, 3:1)
  --color-text-tertiary #8A8A82 sobre --color-background-secondary #F1F1EF: 3.08:1, NO pasa 4,5:1 (sólo texto grande, 3:1)
  --color-text-danger #A03030 sobre --color-background-primary #FFFFFF: 7.09:1, pasa 4,5:1
  --color-text-on-brand #FFFFFF sobre --color-brand-primary #0F6E56: 6.20:1, pasa 4,5:1
  --color-text-success #0F6E56 sobre --color-background-success #E1F5EE: 5.46:1, pasa 4,5:1
  --color-text-warning #854F0B sobre --color-background-warning #FAEEDA: 5.87:1, pasa 4,5:1
  --color-text-error #A03030 sobre --color-background-error #FBEAF0: 6.12:1, pasa 4,5:1
  --color-text-info #185FA5 sobre --color-background-info #E7F0F9: 5.66:1, pasa 4,5:1
[rc=1]

### 12. Lo que registró la aplicación al arrancar (primeras líneas)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (19ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      PRAGMA journal_mode = 'wal';
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Encuestas" (
          "Id" INTEGER NOT NULL CONSTRAINT "PK_Encuestas" PRIMARY KEY AUTOINCREMENT,
          "SessionId" TEXT NOT NULL,
          "Nombre" TEXT NOT NULL,
          "Edad" INTEGER NOT NULL,
          "Localidad" TEXT NOT NULL,
          "Medios" TEXT NOT NULL,
2026-12-09T09:56:31+00:00
```
