# EJ-N12.24 · La ficha de riesgo y los ADR de la capa de IA

**Qué demuestra.** Cómo se deja escrito, sin código nuevo, qué puede romper un texto que no escribió la aplicación y qué decisión de la capa tiene que sobrevivir a un cambio de modelo. Son dos documentos sobre el asistente de inspección que ya existe en EJ-N12.22 (las herramientas con aprobación) y en EJ-N12.20 (el puerto del extractor):
- la **ficha de riesgo** de la herramienta que escribe, `anotar_bacheo`: los riesgos de la lista de OWASP que aplican, el texto ajeno que puede llegar al modelo, el daño posible, los cinco controles que lo impiden en el código aunque el modelo obedezca, las pruebas sin modelo que los sostienen y lo que queda sin cubrir;
- dos **ADR** (registros de decisión de arquitectura): el 0003, toda escritura del asistente pasa por un caso de uso y espera la aprobación de la persona; el 0004, el proveedor del modelo se elige por configuración y a un proveedor en la nube sólo van datos inventados.

**Temas.** T-N12.7.1 (inyección y agencia excesiva) usa la ficha y el ADR 0003. T-N12.7.4 (decisiones de la capa) usa los dos ADR. T-N12.7.2 (datos hacia el modelo) usa el contexto y la decisión del ADR 0004.

**Los datos son ILUSTRATIVOS.** Tramos, bacheos y usuarios son los del conjunto de ejemplo de las guías: inventados.

**No hay código.** Es un ejemplo de documentos: no tiene `src/` ni `tests/` propios, y no corre ningún contenedor. Lo que se verifica es que la ficha y los ADR cumplan los criterios de sus plantillas y que lo que nombran exista: cada pieza de código en el `src/` de EJ-N12.22, y cada prueba en el `tests/` de su ejemplo y como `Passed` en su `SALIDA.md`.

## Índice

- [Qué hay en la carpeta](#qué-hay-en-la-carpeta)
- [Precondiciones](#precondiciones)
- [Cómo se usa](#cómo-se-usa)
- [Cómo se verifica](#cómo-se-verifica)
- [Resultado esperado](#resultado-esperado)
- [Fuentes](#fuentes)

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `Plantilla-Ficha-De-Riesgo.md` | La plantilla vacía de la ficha: nueve campos, cada uno con sus preguntas y su criterio de terminado, y la lista OWASP 2025 que usa el campo «Riesgo OWASP» |
| `Ficha-De-Riesgo-Anotar-Bacheo.md` | La ficha llena para `anotar_bacheo`, la herramienta de escritura de EJ-N12.22 |
| `Plantilla-ADR.md` | La plantilla de ADR de la guía 1 (U-N1.7), sin cambios |
| `adr/0003-escrituras-del-asistente-con-aprobacion.md` | El ADR de las escrituras con aprobación |
| `adr/0004-proveedor-por-configuracion.md` | El ADR del proveedor por configuración y los datos hacia la nube |
| `verificar.sh` | La verificación: ocho controles, en `bash`, `awk`, `sed` y `grep` |
| `SALIDA.md` | La salida de la verificación y de cuatro fallas provocadas |

Los ADR llevan los números 0003 y 0004 porque el 0001 y el 0002 son de la guía 1. En tu proyecto, cada ADR toma el siguiente número libre de tu registro.

## Precondiciones

- Haber leído U-N12.5 (las herramientas con aprobación) y tener a mano EJ-N12.22 y EJ-N12.20 con sus `SALIDA.md`: la ficha y los ADR se apoyan en sus pruebas.
- Haber leído U-N1.7 (los ADR de la guía 1) y U-N3.5 (los secretos).
- Para verificar: `bash` 5, GNU `awk`, GNU `sed` y GNU `grep`. En macOS, `grep` y `sed` son los de BSD y pueden comportarse distinto (SIN VERIFICAR en macOS).

## Cómo se usa

1. Leé `Plantilla-Ficha-De-Riesgo.md` de punta a punta, con sus criterios de terminado.
2. Antes de mirar la ficha llena, escribí la tuya para `anotar_bacheo`, mirando sólo el código de EJ-N12.22: ¿qué texto ajeno llega?, ¿qué lo frena en el código?, ¿qué prueba lo muestra sin modelo?
3. Comparala con `Ficha-De-Riesgo-Anotar-Bacheo.md`. Si tu «Lo que no cubre» quedó vacío, buscá el punto 2 de la ficha: el texto ajeno que no llega por el adjunto.
4. Hacé lo mismo con un ADR: elegí una decisión de la capa que tenga que sobrevivir a un cambio de modelo, llenala con `Plantilla-ADR.md` y comparala con los ADR de `adr/`.
5. Pasá tu ficha y tus ADR por `verificar.sh` (abajo).

## Cómo se verifica

Desde esta carpeta:

```bash
bash verificar.sh Ficha-De-Riesgo-Anotar-Bacheo.md adr ..
echo "código de salida: $?"
```

El primer argumento es la ficha; el segundo, la carpeta de los ADR, y el tercero, la carpeta donde están los ejemplos que la ficha y los ADR nombran (acá, `Ejemplos/06-Capa-IA/`). Los ocho controles:
1. la cabecera de la ficha, con la carpeta de su ejemplo;
2. los nueve campos, en el orden de la plantilla, una vez cada uno y con respuesta;
3. cada id del campo «Riesgo OWASP» está en la lista 2025 (`LLM01:2025` a `LLM10:2025`);
4. cada pieza nombrada en «Control en código» existe en el `src/` del ejemplo;
5. cada prueba nombrada en «Prueba sin modelo» existe en `tests/` y figura como `Passed` en la `SALIDA.md` de su ejemplo;
6. la medición tiene fecha o dice SIN VERIFICAR; «Lo que no cubre» deja algo afuera; quien decide no es el modelo;
7. cada ADR: número de cuatro cifras igual al del archivo y sin repetir, estado válido, las secciones de la plantilla en orden y con contenido, cada alternativa con su «Descartada», cada prueba que lo sostiene existe y pasa, y cada fuente con enlace tiene fecha de consulta;
8. ninguna dirección IP en los documentos, salvo `127.0.0.1` y `0.0.0.0`.

## Resultado esperado

La salida termina con `sin fallas` y el código de salida es 0. Una falla se imprime como `FALLA: …` y el código de salida es 1. La salida completa y las cuatro fallas provocadas están en `SALIDA.md`.

Lo que el script **no** puede ver: que el control sea el correcto para el riesgo, que la alternativa descartada lo esté por un buen motivo o que «Lo que no cubre» esté completo. Eso lo decide la revisión de un compañero.

## Fuentes

- La ficha de riesgo de la guía de la capa de IA de Lab-Documentos, Anexo A.11, y su registro de decisiones, capítulo 14 y Anexo A.13, revisión `19fa5b9`: https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md, consultada el 2026-12-09.
- OWASP. *OWASP Top 10 for LLM Applications 2025*. https://genai.owasp.org/llm-top-10/, consultada el 2026-12-09.
- Google. *Gemini API Additional Terms of Service*. https://aistudio.google.com/docs/terms, vigentes desde el 2026-03-23, consultadas el 2026-12-09.
