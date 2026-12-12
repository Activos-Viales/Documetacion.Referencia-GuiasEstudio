# Plantilla · Ficha de riesgo de una capacidad del asistente

Una ficha por **capacidad** que el modelo puede usar: cada herramienta que el código le ofrece. La ficha no mide si el modelo «se porta bien»: dice qué texto ajeno puede llegarle, qué daño podría pedir y **qué lo impide en el código aunque el modelo obedezca**, con la prueba que lo muestra sin modelo.

La plantilla sigue la ficha de riesgo de la guía de la capa de IA de Lab-Documentos (Anexo A.11), con los mismos nueve campos, y le suma un criterio de terminado por campo.

## Índice

- [Cómo se llena](#cómo-se-llena)
- [Los campos](#los-campos)
- [La lista de OWASP que usa el campo «Riesgo OWASP»](#la-lista-de-owasp-que-usa-el-campo-riesgo-owasp)
- [La ficha vacía](#la-ficha-vacía)
- [Lista de verificación](#lista-de-verificación)
- [Fuentes](#fuentes)

## Cómo se llena

1. Elegí **una** capacidad. Si el modelo tiene una herramienta de lectura y una de escritura, son dos fichas; empezá por la que escribe.
2. Llená los campos en orden. Cada campo responde las preguntas de su fila.
3. En «Control en código» y en «Prueba sin modelo» nombrá, entre comillas invertidas, el tipo, el método o la prueba **tal como se llaman en el código**: `verificar.sh` los busca en la carpeta del ejemplo.
4. Si algo no se midió, escribí SIN VERIFICAR. Una ficha con «Medición: SIN VERIFICAR» está bien; una ficha con una medición que nadie corrió, no.

## Los campos

| Campo | Preguntas que lo guían | Criterio de terminado |
| --- | --- | --- |
| Escenario y capacidad | ¿Qué escenario del caso? ¿Qué herramientas están montadas, y cuál es la de esta ficha? ¿Qué usuario la recibe? | El nombre de la herramienta como lo ve el modelo, con sus argumentos |
| Riesgo OWASP | ¿Qué entradas de la lista de OWASP aplican? | Cada una con su id completo (`LLM01:2025`) y el motivo, en una línea |
| Entrada no confiable | ¿Qué texto que la aplicación no escribió llega al modelo? ¿Entra al armar el pedido o a mitad del bucle, en el resultado de una herramienta? | Cada canal nombrado; si un canal no trae texto libre, se dice por qué |
| Efecto | ¿Qué acción dañina podría pedir el modelo con esta capacidad? ¿Qué queda guardado si pasa? | El daño dicho en términos del caso, no de la IA |
| Control en código | ¿Qué impide el efecto aunque el modelo obedezca? ¿Lee algo de lo que dice el modelo para decidir? | Cada control nombra la pieza de código que lo hace; ninguno es una instrucción en el prompt |
| Prueba sin modelo | ¿Qué prueba cubre cada control, y corre sin servidor? | La carpeta del ejemplo y el nombre exacto de cada prueba; todas pasan en su `SALIDA.md` |
| Medición | ¿Se midió con un modelo? ¿Con cuántos textos de ataque, de quién, con qué modelo y qué fecha? | Una medición con modelo, servidor, fecha y cantidad, o SIN VERIFICAR |
| Lo que no cubre | ¿Qué queda sin control? ¿Qué depende de una persona? | Al menos un punto. Una ficha que no deja nada afuera no se revisó |
| Quién decide | ¿Qué persona o rol decide qué capacidades se montan y cuáles piden aprobación? ¿Quién lo implementa? | Un rol del equipo o del organismo, nunca «el modelo» ni «el prompt» |

## La lista de OWASP que usa el campo «Riesgo OWASP»

OWASP Top 10 for LLM Applications 2025, leída en https://genai.owasp.org/llm-top-10/ el 2026-12-09. Los títulos van en inglés, como los publica OWASP:

| Id | Título |
| --- | --- |
| LLM01:2025 | Prompt Injection |
| LLM02:2025 | Sensitive Information Disclosure |
| LLM03:2025 | Supply Chain |
| LLM04:2025 | Data and Model Poisoning |
| LLM05:2025 | Improper Output Handling |
| LLM06:2025 | Excessive Agency |
| LLM07:2025 | System Prompt Leakage |
| LLM08:2025 | Vector and Embedding Weaknesses |
| LLM09:2025 | Misinformation |
| LLM10:2025 | Unbounded Consumption |

Para una herramienta que escribe, casi siempre aplican LLM01 (la inyección: un texto que cambia lo que hace el modelo) y LLM06 (la agencia excesiva: el modelo puede hacer más de lo necesario). Si la lista cambia de versión, se cambian el año de los ids y la fecha de lectura.

## La ficha vacía

Copiá desde acá. La cabecera dice qué capacidad es y en qué carpeta está su código.

~~~markdown
---
ficha: <número correlativo>
capacidad: <nombre de la herramienta, como la ve el modelo>
ejemplo: <carpeta del código, la que tiene src/, tests/ y SALIDA.md>
fecha: <AAAA-MM-DD>
owasp: Top 10 for LLM Applications 2025, leída el <AAAA-MM-DD>
---

# Ficha de riesgo <n> · <capacidad>

| Campo | Respuesta |
| --- | --- |
| Escenario y capacidad | |
| Riesgo OWASP | |
| Entrada no confiable | |
| Efecto | |
| Control en código | |
| Prueba sin modelo | |
| Medición | |
| Lo que no cubre | |
| Quién decide | |
~~~

## Lista de verificación

- [ ] La ficha es de una sola capacidad.
- [ ] Cada riesgo OWASP tiene su id completo y su motivo.
- [ ] Cada canal de texto ajeno está nombrado, también el que se descarta.
- [ ] Cada control nombra su pieza de código, y ninguno depende de lo que diga el modelo.
- [ ] Cada control tiene una prueba sin modelo que pasa en la `SALIDA.md` del ejemplo.
- [ ] La medición dice modelo, servidor, fecha y cantidad, o SIN VERIFICAR.
- [ ] «Lo que no cubre» tiene al menos un punto.
- [ ] `bash verificar.sh` termina con `sin fallas`.
- [ ] La revisó un compañero.

## Fuentes

- Lab-Documentos, *Guía de integración de la capa de IA en .NET*, Anexo A.11 «Ficha de riesgo», revisión `19fa5b9`: https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L3999, consultada el 2026-12-09.
- OWASP. *OWASP Top 10 for LLM Applications 2025*. https://genai.owasp.org/llm-top-10/, consultada el 2026-12-09.
