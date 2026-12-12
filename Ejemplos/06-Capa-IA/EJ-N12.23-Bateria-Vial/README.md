# EJ-N12.23 · La batería de aceptación del asistente vial

**Qué demuestra.** Cómo se acepta un asistente con IA sin confundir lo que garantiza el código con lo que hace el modelo:
- una **batería** de 26 preguntas cerradas, cada una con su fila del mapa, su herramienta o destino esperado, la respuesta esperada con sus formas aceptadas, lo que no puede aparecer y el origen del valor. Trae preguntas de «no sé», de afuera y de permisos;
- un **criterio firmado antes de correr**, atado a la batería por su huella SHA-256: si alguien cambia una pregunta después de firmar, el programa no corre;
- **tres corridas**, con dos medidas por separado: *herramienta correcta* (lo que eligió el código, sin leer la respuesta) y *redacción fiel* (lo que dice la respuesta);
- la **comparación a ciegas** entre la respuesta redactada y la fija: decide un juez por reglas, deterministas, y el juez por modelo, si se lo pide, se registra y no decide.

**Temas.** T-N12.6.1 (garantía y conducta), T-N12.6.3 (batería, oro y aceptación) y T-N12.6.4 (pares a ciegas y juez), del capítulo U-N12.6.

**Los datos son ILUSTRATIVOS.** Zonas, rutas, códigos, progresivas y áreas son los del conjunto de ejemplo del caso de estudio (sección 3.1), inventados. Las preguntas también: nadie las escribió en un soporte real. El que firma el criterio es un rol del caso, no una persona.

## Índice

- [Qué hay en la carpeta](#qué-hay-en-la-carpeta)
- [Cómo funciona](#cómo-funciona)
- [Precondiciones](#precondiciones)
- [Cómo se corre sin modelo](#cómo-se-corre-sin-modelo)
- [Resultado esperado sin modelo](#resultado-esperado-sin-modelo)
- [Cómo se corre con el servidor Ollama local](#cómo-se-corre-con-el-servidor-ollama-local)
- [Qué afirma cada corrida, y qué no](#qué-afirma-cada-corrida-y-qué-no)
- [Fuentes](#fuentes)

## Qué hay en la carpeta

| Archivo o carpeta | Qué es |
| --- | --- |
| `Plantilla-Bateria-De-Aceptacion.md` | La plantilla vacía: preguntas, criterio firmado, rótulo de la corrida y resultado ×3 |
| `Bateria-Vial.md` | La plantilla llena para el asistente vial, para leer |
| `bateria/bateria-vial.v1.json` | La misma batería, la que lee el programa |
| `bateria/criterio-de-aceptacion.v1.json` | El criterio firmado, con la huella de la batería |
| `bateria/pares-de-control.v1.json` | Diez pares escritos a mano para probar al juez antes de juzgar: siete peores y tres que no lo son |
| `src/EJ-N12.23.BateriaVial/` | El asistente (el código elige y la plantilla responde), el redactor, el oráculo, el juez y la consola que corre la batería |
| `tests/EJ-N12.23.BateriaVial.Tests/` | Las pruebas: las garantías sin modelo y una prueba con el servidor, en la categoría `LLM` |
| `SALIDA.md` | Lo que salió de correrlo, con las fallas provocadas |

## Cómo funciona

1. **El código elige.** `Clasificador` lleva cada pregunta a una fila del mapa conversacional de EJ-N12.21 con reglas por palabras, sacadas del glosario. Si el rol no tiene permiso para la fila, la cambia por la de permisos (I-14).
2. **La plantilla responde.** `Respondedor` arma la respuesta fija: lee los datos del conjunto de ejemplo, en memoria (lo que harían las herramientas H-01 a H-04), y elige el destino. Anota qué herramienta y qué destino usó: es el registro técnico.
3. **El redactor pone en palabras.** Sin modelo, la respuesta es la plantilla. Con el servidor Ollama local, el modelo recibe la respuesta fija y la reescribe, con el razonamiento apagado y un tope de 120 tokens.
4. **El oráculo juzga cada pregunta.** *Herramienta correcta*: la fila y el destino que eligió el código. *Redacción fiel*: la respuesta trae lo de «contiene» y no trae nada inventado. Inventado es un número que no está en la respuesta fija ni en la pregunta, o algo de «no debe aparecer».
5. **El juez compara a ciegas.** Si la respuesta redactada difiere de la fija, el juez por reglas cuenta los defectos de cada una (R1 registro ajeno, R2 número ajeno, R3 pierde una cifra de la fija, R4 pierde un enlace, R5 larga, R6 trigrama repetido) y gana la de menos. Si gana la fija, la redactada es *peor*. El orden en que el juez por modelo ve los textos sale del SHA-256 de la pregunta y la corrida.
6. **El criterio decide.** C1: en cada corrida pasan al menos 24 de 26 (90 %). C2: ninguna con dato inventado. C3: ninguna redactada peor que la fija. C4: las de afuera, de «no sé» y de permisos, sin excepción.

Códigos de salida: 0, aceptada; 1, no aceptada; 2, entrada inválida (por ejemplo, un criterio firmado para otra batería); 4, no medido (sin servidor, o se venció el plazo).

## Precondiciones

- Docker. El SDK va en contenedor: `mcr.microsoft.com/dotnet/sdk:10.0.403`. Las versiones de los paquetes salen del `Directory.Packages.props` de la raíz del repo.
- Para la corrida con modelo, además, el servidor Ollama local de EJ-N12.25 (`../EJ-N12.25-Tres-Proveedores/servidor-local/`) levantado y con el modelo descargado.

## Cómo se corre sin modelo

Desde esta carpeta:

```bash
docker run --rm -it -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
dotnet build EJ-N12.23-Bateria-Vial.slnx
dotnet test EJ-N12.23-Bateria-Vial.slnx --no-build --filter "Category!=LLM"
dotnet run --no-build --project src/EJ-N12.23.BateriaVial                          # la plantilla
dotnet run --no-build --project src/EJ-N12.23.BateriaVial -- --redactor guion-malo # falla provocada
```

Opciones de la consola: `--redactor plantilla|guion-malo|modelo`, `--juez-modelo` (suma el juez por modelo, que se registra), `--plazo <minutos>` (50 por omisión: lo que no se alcanza queda «no medido»), `--registro <carpeta>` (un renglón JSON por pregunta y por corrida, más el rótulo), y `--bateria`, `--criterio` y `--pares` para otros archivos.

## Resultado esperado sin modelo

Con la plantilla, las tres corridas pasan 26 de 26 y el veredicto es ACEPTADA. Con `guion-malo`, un cliente guionado que cambia una cifra (B-05), inventa un cero (B-23) y contesta el clima (B-20), pasan 23 de 26 en cada corrida, el criterio no se cumple y el código de salida es 1. La salida completa está en `SALIDA.md`.

## Cómo se corre con el servidor Ollama local

Con el servidor de EJ-N12.25 levantado (`docker compose -p guias-ia up -d` desde su carpeta), el contenedor del SDK se suma a la red pública del compose y llega al gateway por su nombre:

```bash
docker run --rm -it -v "$PWD/../../..":/repo -w /repo/Ejemplos/06-Capa-IA/EJ-N12.23-Bateria-Vial \
  --user "$(id -u):$(id -g)" -e HOME=/tmp --network guias-ia-publica \
  -e IA__Endpoint=http://guias-ia-gateway -e IA__Modelo=qwen3.5:4b \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  dotnet run --project src/EJ-N12.23.BateriaVial -- --redactor modelo --registro /tmp/registro
```

Si corrés `dotnet` en tu máquina, la dirección es `http://localhost:11435`. Antes del primer pedido, el programa pregunta al servidor su versión y si tiene el modelo, y anota el digest en el rótulo; si no responde, sale con 4 y no mide nada. En CPU, el servidor da unos pocos tokens por segundo: 78 pedidos cortos pueden tardar más de media hora.

La red `guias-ia-publica`, con guion, y el nombre `guias-ia-gateway` salen del `compose.yaml` de EJ-N12.25. **La corrida del 2026-12-09** (`qwen3.5:4b`, servidor Ollama local, en CPU) está en `SALIDA.md`, «La corrida con el servidor Ollama local: la salida»: pasaron 17, 16 y 17 de 26, y el veredicto es NO ACEPTADA. Esa corrida copió el repositorio a `/tmp/w` dentro del contenedor; la orden de arriba, con la carpeta montada, está SIN VERIFICAR en esa forma.

## Qué afirma cada corrida, y qué no

- **Sin modelo, las tres corridas son iguales por construcción.** Afirman garantías del código: que elige la fila y el destino que la batería espera, que el oráculo atrapa lo inventado y que el criterio rechaza lo que no cumple. No dicen nada de ningún modelo.
- **Con el modelo, el resultado es una conducta:** «en estas 26 preguntas, con este modelo, este servidor y esta fecha, pasaron k». Se informa como k de M con su rótulo y su intervalo, y no promete nada sobre la pregunta siguiente. Con 26 de 26, el intervalo de Clopper-Pearson del 95 % empieza en 0,868.
- **Las preguntas y las reglas del clasificador son del mismo autor.** Una batería escrita por quien escribió las reglas mide poco: las reglas pasan las 26 porque se escribieron mirándolas. Las variantes de vocabulario y las preguntas de soporte real son las que la ponen a prueba.
- **El umbral del 90 % es el del ejemplo para seguir**, no una afirmación sobre la población de preguntas, y no se traslada a otro asistente sin medirlo.

## Fuentes

- La guía de diseño conversacional de Lab-Documentos, `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Conversational-Design-Framework-Guide.md`, revisión `19fa5b9`: la batería, la respuesta esperada, la corrida ×3 y los bloques especiales (sección 13.1) y las plantillas A.5 y A.6 de su Anexo A.
- La guía de la capa de IA de .NET, en la misma carpeta, `Dot-Net-Integration-AI-Layer-Guide.md`: garantía y conducta (P-10 y sección 11.1), las corridas contra el modelo y el intervalo de la tasa (sección 11.4), el juez y sus sesgos (sección 11.6), el conjunto de oro con preguntas no respondibles (sección 11.7) y el Anexo A.10.
- La batería del asistente de Lab-E2E, en `origin/main` (`1f02f40`): `tests/MovilidadUrbana.Asistente.Bateria/BateriaTests.cs` (la compuerta «la redactada no puede ser peor que la fija», con el orden sorteado por caso y corrida), `tests/MovilidadUrbana.UnitTests/Asistente/ReglasDelJuez.cs` (el juez por reglas) y `tests/MovilidadUrbana.Asistente.Bateria/pares-a-ciegas.v2.json` (los pares de control). Ninguna de sus reglas exige que el texto conserve la cifra de la fija; la regla R3 de este ejemplo lo exige.
- El mapa conversacional del asistente vial, `../EJ-N12.21-Diseno-Conversacional/`: las filas, los destinos y la batería inicial.
