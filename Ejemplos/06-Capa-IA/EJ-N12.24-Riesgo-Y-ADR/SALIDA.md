# EJ-N12.24 · Salida

La verificación de `Ficha-De-Riesgo-Anotar-Bacheo.md` y de los dos ADR de `adr/` contra los criterios de terminado de sus plantillas, contra el código de EJ-N12.22 y contra las salidas de EJ-N12.22 y EJ-N12.20. **No hay ejecución de código:** el ejemplo es de documentos. Lo que se corrió es `verificar.sh`, y su salida se pega entera.

## Índice

- [Qué se verificó](#qué-se-verificó)
- [La orden](#la-orden)
- [La salida](#la-salida)
- [Las fallas provocadas](#las-fallas-provocadas)
- [Lo que mostró la verificación](#lo-que-mostró-la-verificación)
- [Lo que no se verificó](#lo-que-no-se-verificó)
- [La revisión de un compañero](#la-revisión-de-un-compañero)

## Qué se verificó

- **Fecha:** 2026-12-09, 20:37 (hora de Argentina). La primera corrida, a las 16:27, dio la misma salida; esta va después de los cambios a «Fuentes» del ADR 0003 y a la decisión y las pruebas del ADR 0004.
- **Quién:** verificación con asistencia de IA. La revisión de un compañero está al final, en [La revisión de un compañero](#la-revisión-de-un-compañero).
- **Sin contenedor, sin SDK y sin modelo:** la verificación es un script de `bash` que lee archivos de texto. Las pruebas que nombran la ficha y los ADR no se volvieron a correr: se comprueba que existan en el código y que figuren como `Passed` en la `SALIDA.md` de su ejemplo (EJ-N12.22: 28 de 28, SDK 10.0.403; EJ-N12.20: 18 de 18, SDK 10.0.403; las dos del 2026-12-09).
- **Herramientas:** GNU bash 5.2.37, GNU Awk 5.2.1, GNU sed 4.9 y GNU grep 3.11, en Linux, con `LANG=es_AR.UTF-8` (los caracteres de cada campo se cuentan como caracteres, no como bytes). En macOS, SIN VERIFICAR.
- **Documentos verificados** (sha256):
  - `Ficha-De-Riesgo-Anotar-Bacheo.md`: `b5f2ebe98d9f12f4db2e3e201d965507cdfa2332617a6fc3300056aa09a0d1af`;
  - `Plantilla-Ficha-De-Riesgo.md`: `0d5eb420463b10240fb73f99f242bf42471d45bf6e60709717ff4f8113e733dc`;
  - `Plantilla-ADR.md`: `92c95a50e21aa13e7ee7598f99ff80e0982fa5fbe855341c56c5232ecb3c749a`;
  - `adr/0003-escrituras-del-asistente-con-aprobacion.md`: `1b4999c33cff283c89fb8fc338f835e92a79e336688a1a024a3de5a11caf1d3a`;
  - `adr/0004-proveedor-por-configuracion.md`: `51000d68479fdaeb9722b7a4421dbfb67732e504086f71cd25e52369ed3fcd5a`;
  - `verificar.sh`: `2963cb848b9fd7235acd2c4b70ca18a4852ee59c90882e1b6cc36de4589c4455`;
- **Salidas que lee la verificación** (sha256):
  - `EJ-N12.22-Herramientas-Con-Aprobacion/SALIDA.md`: `59d9fd73e063f811be61e87cd485c5e44f33a85bcb526eade3766e6799556316`;
  - `EJ-N12.20-Puerto-Extractor/SALIDA.md`: `ce34db6153bfb53dee55d1d631d67a688ba0e292e87d2decd9bf61237de4eb05`;
  - de EJ-N12.25, que el ADR 0004 cita por los pasos 1, 5 y 6 de su `SALIDA.md`, el script sólo comprueba que la carpeta exista: no nombra ninguna prueba de ese ejemplo;
- **Las fuentes de la ficha y de los ADR, releídas el 2026-12-09:** la lista OWASP Top 10 for LLM Applications 2025 (https://genai.owasp.org/llm-top-10/), las páginas de LLM01:2025 y LLM06:2025, y las condiciones del nivel gratuito de Gemini (https://aistudio.google.com/docs/terms, «Effective March 23, 2026»). Las citas de los ADR son las de esas páginas en esa fecha.

## La orden

Desde la carpeta del ejemplo:

```bash
bash verificar.sh Ficha-De-Riesgo-Anotar-Bacheo.md adr ..
echo "código de salida: $?"
```

## La salida

```text
== 1. La cabecera de la ficha
ficha: 1
capacidad: anotar_bacheo(progresivaKm, areaM2)
ejemplo: EJ-N12.22-Herramientas-Con-Aprobacion
fecha: 2026-12-09
owasp: Top 10 for LLM Applications 2025, leída el 2026-12-09
== 2. Los nueve campos, en orden y con respuesta
Escenario y capacidad: 308 caracteres
Riesgo OWASP: 203 caracteres
Entrada no confiable: 420 caracteres
Efecto: 208 caracteres
Control en código: 859 caracteres
Prueba sin modelo: 948 caracteres
Medición: 377 caracteres
Lo que no cubre: 819 caracteres
Quién decide: 282 caracteres
== 3. Riesgo OWASP: ids de la lista 2025
LLM01:2025: en la lista
LLM06:2025: en la lista
== 4. Control en código: cada pieza existe en src/
ConTextoAjeno: está
HerramientasDelInspector: está
ApprovalRequiredAIFunction: está
AsistenteDeInspeccion: está
NumerosDelTexto: está
PrepararAsync: está
IUsuarioActual: está
RegistrarBacheo: está
== 5. Prueba sin modelo: cada prueba existe y pasa
ficha: 14 prueba(s)
== 6. Medición, lo que no cubre y quién decide
medición: SIN VERIFICAR (declarado)
lo que no cubre: 5 punto(s) numerados
== 7. Los ADR
-- 0003-escrituras-del-asistente-con-aprobacion.md: adr 0003, aceptada para los ejemplos de las guías (el proyecto real la confirma o la cambia en su propio ADR)
0003-escrituras-del-asistente-con-aprobacion.md: 4 alternativa(s), 4 con su motivo de descarte
0003-escrituras-del-asistente-con-aprobacion.md: 10 prueba(s)
-- 0004-proveedor-por-configuracion.md: adr 0004, aceptada para los ejemplos de las guías (el proyecto real la confirma o la cambia en su propio ADR)
0004-proveedor-por-configuracion.md: 2 alternativa(s), 2 con su motivo de descarte
0004-proveedor-por-configuracion.md: 9 prueba(s)
== 8. Nada de la infraestructura en los documentos
documentos revisados: 3
== Resultado
sin fallas
código de salida: 0
```

## Las fallas provocadas

Cada falla cambia una sola cosa en una copia de la ficha o de un ADR, fuera del repo, y corre la misma verificación sobre la copia. Se muestra el `diff` (por palabras, en la ficha, porque cada campo es una línea larga) y las líneas de la salida que cambian.

```bash
D=$(mktemp -d)
F=Ficha-De-Riesgo-Anotar-Bacheo.md
A=adr/0003-escrituras-del-asistente-con-aprobacion.md
palabras() { grep -o '[^[:space:]]*' "$1"; }
# A: la ficha nombra una prueba que no existe
sed 's/`ConTextoAjeno_NoSeOfreceLaDeEscritura`/`ConTextoAjeno_NoSeOfreceNada`/' $F > "$D/falla-a.md"
# B: un id que no está en la lista de OWASP 2025
sed '/^| Riesgo OWASP /s/LLM06:2025/LLM11:2025/' $F > "$D/falla-b.md"
# C: un control que el código no tiene
sed '/^| Control en código /s/`ApprovalRequiredAIFunction`/`FiltroDeInyeccion`/' $F > "$D/falla-c.md"
for f in a b c; do
  echo "##### falla $f"
  diff <(palabras $F) <(palabras "$D/falla-$f.md")
  bash verificar.sh "$D/falla-$f.md" adr .. | grep -E 'FALLA|== Resultado|falla\(s\)|sin fallas'
  echo "código de salida: ${PIPESTATUS[0]}"
done
# D: un ADR sin «Deja de valer si»
mkdir "$D/adr" && cp adr/*.md "$D/adr/"
awk '/^## Deja de valer si$/ { saltar = 1; next } /^## / { saltar = 0 } !saltar' $A > "$D/$A"
echo "##### falla d"
diff $A "$D/$A" | cut -c1-100
bash verificar.sh $F "$D/adr" .. | grep -E 'FALLA|== Resultado|falla\(s\)|sin fallas'
echo "código de salida: ${PIPESTATUS[0]}"
rm -r "$D"
```

```text
##### falla a
430c430
< `ConTextoAjeno_NoSeOfreceLaDeEscritura`,
---
> `ConTextoAjeno_NoSeOfreceNada`,
FALLA: ficha: la prueba ConTextoAjeno_NoSeOfreceNada no está en EJ-N12.22-Herramientas-Con-Aprobacion/tests
== Resultado
1 falla(s)
código de salida: 1
##### falla b
147c147
< LLM06:2025,
---
> LLM11:2025,
FALLA: LLM11:2025 no está en la lista 2025 (LLM01:2025 a LLM10:2025)
== Resultado
1 falla(s)
código de salida: 1
##### falla c
311c311
< `ApprovalRequiredAIFunction`
---
> `FiltroDeInyeccion`
FALLA: «Control en código» nombra FiltroDeInyeccion, que no está en EJ-N12.22-Herramientas-Con-Aprobacion/src
== Resultado
1 falla(s)
código de salida: 1
##### falla d
48,54d47
< ## Deja de valer si
< 
< - el responsable de la aplicación admite una escritura reversible y validada sin aprobación (va 
< - el asistente tiene que escribir en lote (muchos bacheos de una vez), donde aprobar uno por uno d
< - el responsable decide que el asistente no escriba nada: entonces rige la alternativa D;
< - el organismo fija cómo se registran los cambios desde un asistente: un ADR no abarca lo que fij
< 
FALLA: 0003-escrituras-del-asistente-con-aprobacion.md: falta la sección «Deja de valer si»
== Resultado
1 falla(s)
código de salida: 1
```

- **A.** El control 5 marca una prueba que no existe en el código del ejemplo. Es la ficha que promete una prueba que nadie escribió.
- **B.** El control 3 marca un id que no está en la lista de OWASP 2025.
- **C.** El control 4 marca un control que el código no tiene: la ficha dice que lo frena un `FiltroDeInyeccion` y en `src/` no hay ninguno. Es la ficha que describe una intención y no el código.
- **D.** El control 7 marca el ADR sin «Deja de valer si»: un ADR que no dice cuándo revisarlo.

## Lo que mostró la verificación

- La ficha tiene los nueve campos en orden; nombra dos riesgos de la lista 2025 (`LLM01:2025` y `LLM06:2025`), ocho piezas de código que existen en el `src/` de EJ-N12.22 y 14 pruebas sin modelo que existen y pasan en su `SALIDA.md`.
- La medición con modelo está declarada SIN VERIFICAR, y «Lo que no cubre» deja cinco puntos afuera.
- El ADR 0003 tiene cuatro alternativas, todas con su motivo de descarte, y 10 pruebas que lo sostienen; el ADR 0004, dos alternativas y 9 pruebas (una de ellas, `Application_NoReferenciaIA`, en dos ejemplos).
- Ningún documento tiene direcciones IP.

## Lo que no se verificó

- **Que cada control sea el correcto para su riesgo** y que las alternativas estén bien descartadas: lo decide una persona, en la revisión.
- **Que las pruebas sigan pasando hoy:** el script lee la `SALIDA.md` de cada ejemplo, no corre `dotnet test`. Si cambia el código de EJ-N12.22, hay que volver a correr sus pruebas y su `SALIDA.md`.
- **La conducta de un modelo de verdad ante un adjunto con una orden escondida:** la prueba con modelo de EJ-N12.22 no se corrió; la ficha lo dice en «Medición».
- **Los adaptadores de Gemini y de Claude** que nombra el ADR 0004: sin la clave de cada pasante no se corren (EJ-N12.25).
- **Las pruebas de EJ-N12.25 por nombre.** El ADR 0004 las cita por los pasos de su `SALIDA.md`, y el script no las busca. En una corrida del 2026-12-09, 20:28, con la verbosidad normal (`--logger "console;verbosity=normal"`, SDK 10.0.403), pasaron las 16 que tenía entonces; 12 eran casos de una prueba con parámetros, como `SinClave_NoArranca("gemini")`, y el control 5 busca el nombre seguido de un espacio o del fin de la línea, así que esos casos no los encontraría aunque la salida de EJ-N12.25 los listara.

## La revisión de un compañero

2026-12-09, con asistencia de IA, contra las listas de verificación de `Plantilla-Ficha-De-Riesgo.md` y `Plantilla-ADR.md`. Se volvieron a correr `verificar.sh` y las cuatro fallas provocadas: las salidas fueron las de arriba.

- **La ficha:** pasan 8 de las 9 casillas: tres canales de texto ajeno y cinco controles, cada uno con su pieza de código; 14 pruebas sin modelo que figuran como `Passed`; la medición, SIN VERIFICAR; cinco puntos en «Lo que no cubre»; `verificar.sh`, sin fallas. Los controles responden a LLM01 y LLM06, y LLM05 está declarado. La casilla 1 queda observada: «Cómo se llena» pide dos fichas cuando hay una herramienta de lectura y una de escritura, y el ejemplo trae sólo la de escritura; la de `defectos_abiertos` queda para quien lee. Aprobada.
- **ADR 0003:** la decisión es propia; A y B se descartan con corridas, C con una fuente y D con el enunciado; consecuencias, «Deja de valer si» y pruebas, completos; sobrevive al cambio de modelo. Observado: el contexto no anclaba la frase del caso ni la tarea 2. Aprobado. Después de la revisión, «Fuentes» suma las dos anclas.
- **ADR 0004:** las condiciones de Gemini se citan con fecha, y las alternativas, con su motivo. Observado: las pruebas citadas, de EJ-N12.20 y EJ-N12.22, admiten sólo el cliente guionado y `ollama`, y no sostienen los tres proveedores; `verificar.sh` no lo ve. Después de la revisión, la fila «Dónde se nombra un proveedor» nombra los dos archivos, y las pruebas suman los pasos 1, 5 y 6 de EJ-N12.25. Esos dos cambios no volvieron a pasar por una revisión.
