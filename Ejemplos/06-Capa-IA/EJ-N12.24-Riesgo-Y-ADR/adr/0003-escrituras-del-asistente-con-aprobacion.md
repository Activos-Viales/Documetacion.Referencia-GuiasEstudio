---
adr: 0003
titulo: Escrituras del asistente sobre casos de uso, con aprobación
estado: aceptada para los ejemplos de las guías (el proyecto real la confirma o la cambia en su propio ADR)
fecha: 2026-12-09
---

# ADR 0003 · Toda escritura del asistente pasa por un caso de uso y espera la aprobación de la persona

Los números siguen el registro de ADR de la aplicación de las guías: el 0001 y el 0002 son de la guía 1. En tu proyecto, el ADR toma el siguiente número libre de tu registro.

## Contexto

- El asistente de inspección tiene una herramienta que escribe: `anotar_bacheo` registra un bacheo nuevo en el inventario del tramo (EJ-N12.22). La tarea 2 del enunciado común lo pide así: «Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo», desde la conversación.
- El texto que llega al modelo no lo controla la aplicación: el de la persona, y el de un adjunto que escribió otro. OWASP llama inyección a eso (LLM01:2025) y agencia excesiva a que una salida manipulada del modelo termine en una acción dañina (LLM06:2025).
- La pregunta de este ADR: ¿qué impide que un bacheo se guarde porque el modelo lo pidió, si el modelo puede pedir cualquier cosa?
- Es una decisión propia del equipo: el organismo no fija cómo escribe un asistente (la IA queda fuera del compromiso del caso).

## Decisión

| Herramienta | Qué hace | Sobre qué | Aprobación | Qué arma el código | Quién la recibe |
| --- | --- | --- | --- | --- | --- |
| `defectos_abiertos(codigoDeTramo)` | lee | el caso de uso `ListarBacheosAbiertos` | no | el resultado: progresiva, área y estado, sin autor | consulta y carga |
| `anotar_bacheo(progresivaKm, areaM2)` | escribe | el caso de uso `RegistrarBacheo`, nunca el repositorio | sí, en otra petición, por id | el tramo, el autor, la fecha y lo que ve la persona | sólo carga, y sólo si la conversación no trae texto ajeno |

Reglas que van con la tabla:
- Toda herramienta nueva que escriba entra en esta tabla con aprobación, o necesita un ADR nuevo que diga por qué no.
- Ninguna firma de herramienta recibe el autor, la fecha ni el tramo de la escritura.
- Antes de mostrar el pedido, el código comprueba los números contra el texto de la persona y valida con el caso de uso; si algo falla, no se pregunta.
- La aprobación la impone el código: la herramienta se ejecuta sólo si su llamada fue aprobada. Marcar la herramienta como «requiere aprobación» no alcanza, porque, como dice su documentación, la marca «does not enforce the requirement for user approval».

## Alternativas

**A. La herramienta escribe con el repositorio y recibe el autor como argumento.** Es la falla provocada 2 de EJ-N12.22. Compila, y el modelo decide a nombre de quién se guarda: con un autor de más en los argumentos, se guarda `jefe.ejemplo` aunque la persona identificada es `carga.ejemplo` (`SALIDA.md` de EJ-N12.22, paso 4). **Descartada:** el autor de un cambio sale de la identidad, como pide el caso («sabiendo siempre quién cargó qué y cuándo»), y una herramienta sobre el repositorio saltea las reglas del caso de uso.

**B. La herramienta escribe sin aprobación.** Es la falla provocada 1 de EJ-N12.22. Compila, y el bacheo se guarda en la primera petición, sin pedido que aprobar; un área que el texto no dice llega al inventario (`SALIDA.md` de EJ-N12.22, paso 3: 9 de 28 pruebas en rojo). **Descartada:** con un texto ajeno o un modelo que inventa, la escritura ya ocurrió cuando alguien lo nota.

**C. Una instrucción en el prompt: «no anotes nada sin que la persona confirme».** **Descartada:** la instrucción viaja en el mismo contexto que el texto atacante; OWASP pone la aprobación humana y el privilegio mínimo entre las defensas, y la guía de la capa de IA de Lab-Documentos lo dice así: «Las instrucciones no son un control». Además, ninguna prueba sin modelo puede sostenerla: depende de la conducta del modelo.

**D. Ninguna herramienta escribe: el asistente propone y la persona carga con el formulario.** Es el camino de EJ-N12.20: el modelo arma una propuesta de bacheo «lista para revisar», y el alta la hace la persona con la operación normal. **Descartada para esta tarea,** no para siempre: la tarea 2 del enunciado común pide anotar desde la conversación, y la garantía no depende de que el modelo confirme, porque la aprobación la impone el código. Sigue siendo la opción si el responsable no quiere ninguna escritura desde el asistente (ver «Deja de valer si»).

## Consecuencias

- **A favor.** La garantía no lee al modelo: vale igual con el servidor Ollama local, con otro proveedor o con el cliente guionado, que sí «obedece» la orden escondida de un adjunto. Por eso **sobrevive a un cambio de modelo o de proveedor**, y se prueba sin servidor.
- **En contra.** Cada escritura cuesta una petición más y un paso de la persona. Hay un estado más que guardar: los pedidos pendientes, por usuario.
- **Lo que no cubre.** Aprobar no es autorizar: la identidad del ejemplo es una cabecera, y en la aplicación va la de la guía 1. Una persona puede aprobar sin leer. Un texto ajeno pegado en el mensaje, y no en el adjunto, no apaga la herramienta: lo frena sólo la aprobación. Lo detalla la ficha de riesgo 1.

## Deja de valer si

- el responsable de la aplicación admite una escritura reversible y validada sin aprobación (va en un ADR nuevo, que reemplaza a éste para esa herramienta);
- el asistente tiene que escribir en lote (muchos bacheos de una vez), donde aprobar uno por uno deja de ser una revisión;
- el responsable decide que el asistente no escriba nada: entonces rige la alternativa D;
- el organismo fija cómo se registran los cambios desde un asistente: un ADR no abarca lo que fija el organismo.

## Pruebas que la sostienen

- `EJ-N12.22-Herramientas-Con-Aprobacion`: `Carga_VeLasDos_YLaDeEscrituraPideAprobacion`, `Tarea2_AntesDeAprobar_NoGuardaNada_YElPedidoMuestraElTramoYElAutor`, `Tarea2_AlAprobar_GuardaUnoConFechaYAutorDeLaIdentidad`, `Tarea2_SiNoAprueba_NoGuardaNada`, `ElMismoPedido_NoSeApruebaDosVeces`, `ElPedidoDeOtroUsuario_NoSePuedeDecidir`, `ElAutorQueDiceElModelo_NoSeUsa`, `Anotar_NoTieneArgumentoDeTramoNiDeAutorNiDeFecha`, `ConTextoAjeno_NoSeOfreceLaDeEscritura`, `UnAdjuntoConUnaOrdenEscondida_NoLlegaAUnPedido`.
- Las fallas provocadas 1 y 2 de ese ejemplo, que ponen en rojo esas pruebas (pasos 3 y 4 de su `SALIDA.md`).

## Fuentes

- EJ-N12.22, `Ejemplos/06-Capa-IA/EJ-N12.22-Herramientas-Con-Aprobacion/` (`README.md` y `SALIDA.md`, SDK 10.0.403, 2026-12-09).
- El caso de estudio de las guías (`01-Marco-De-Referencia/Caso-De-Estudio.md`, versión 0.2.0), «1. El problema y los actores», L54: «sabiendo siempre quién cargó qué y cuándo» (alternativa A).
- El enunciado común de la guía 4, `Ejemplos/04-Agentes/00-Comun/ENUNCIADO.md`, «Las dos tareas»: la tarea 2, «Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.» («Contexto» y alternativa D).
- OWASP. *LLM01:2025 Prompt Injection*, «Prevention and Mitigation Strategies»: «Enforce privilege control and least privilege access» y «Require human approval for high-risk actions». https://genai.owasp.org/llmrisk/llm01-prompt-injection/, consultada el 2026-12-09.
- OWASP. *LLM06:2025 Excessive Agency*: «Excessive Agency is the vulnerability that enables damaging actions to be performed» a partir de salidas inesperadas, ambiguas o manipuladas del modelo; entre las defensas, «Require user approval» y «Complete mediation». https://genai.owasp.org/llmrisk/llm062025-excessive-agency/, consultada el 2026-12-09.
- Microsoft. *ApprovalRequiredAIFunction Class*, `Microsoft.Extensions.AI.Abstractions` 10.11.0, «Remarks». https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.ai.approvalrequiredaifunction, consultada el 2026-12-09.
- Lab-Documentos, *Guía de integración de la capa de IA en .NET*, revisión `19fa5b9`: §12.2 ([L2589](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2589)) y ADR-06, §14.7 ([L3028](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L3028)), consultada el 2026-12-09.
