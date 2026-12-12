---
adr: 0004
titulo: Proveedor del modelo por configuración, y sólo datos inventados hacia la nube
estado: aceptada para los ejemplos de las guías (el proyecto real la confirma o la cambia en su propio ADR)
fecha: 2026-12-09
---

# ADR 0004 · El proveedor del modelo se elige por configuración, y a un proveedor en la nube sólo van datos inventados

## Contexto

- Las guías usan tres proveedores: el servidor Ollama local, que cada pasante monta en un contenedor; Gemini, en su nivel gratuito, y Claude, por su API. El que no cuesta nada y no saca datos de la máquina es el servidor Ollama local.
- Los modelos y sus versiones cambian más rápido que la aplicación. La pregunta de este ADR: ¿qué tiene que pasar en el código cuando cambia el modelo o el proveedor, y qué datos pueden salir hacia cada uno?
- Las condiciones del nivel gratuito de Gemini (vigentes desde el 23 de marzo de 2026, leídas el 2026-12-09) dicen que Google «uses the content you submit to the Services and any generated responses to provide, improve, and develop» sus productos, que «human reviewers may read, annotate, and process your API input and output», y piden: «Do not submit sensitive, confidential, or personal information to the Unpaid Services».
- Es una decisión propia del equipo para los ejemplos. Qué proveedor puede recibir datos del organismo no lo decide el equipo (ver «Deja de valer si»).

## Decisión

| Qué | Cómo |
| --- | --- |
| Elegir el proveedor y el modelo | Con la configuración: `IA__Proveedor`, `IA__Endpoint` e `IA__Modelo`, sin recompilar |
| Dónde se nombra un proveedor | En un solo archivo por ejemplo: en EJ-N12.20, `DependencyInjection` de Infrastructure, que admite sólo el cliente guionado y `ollama`; en EJ-N12.25, `RaizDeIA.cs`, que suma Gemini y Claude. Domain, Application, la API y el programa que usa la raíz no referencian ningún paquete de un proveedor |
| Si falta la configuración | La aplicación no arranca, y el mensaje dice qué variable falta |
| Por omisión | El cliente guionado, sin red (`appsettings.json` de la API: `"Proveedor": "guion"`); para correr con un modelo, el servidor Ollama local |
| Datos hacia un proveedor en la nube | Sólo los inventados de los ejemplos (ILUSTRATIVOS), nunca del organismo ni de personas |
| Claves de un proveedor | Fuera del repositorio; ninguna en el código, en la configuración versionada ni en las salidas |

## Alternativas

**A. El proveedor fijo en el código, con su SDK directo.** **Descartada:** cambiar de modelo o de proveedor es recompilar, y el paquete del proveedor termina referenciado desde Application. La prueba de arquitectura de EJ-N12.20 (`Application_NoReferenciaIA`) se pone en rojo si Application referencia un paquete de IA (`SALIDA.md` de EJ-N12.20, falla provocada: con `Microsoft.Extensions.AI` en Application, compila y la prueba falla).

**B. Mandar datos del organismo a la nube, anonimizados antes.** **Descartada:** las condiciones del nivel gratuito dicen que lo enviado se usa para mejorar los productos y que personas pueden leerlo; y anonimizar después es una defensa probabilística donde hace falta una garantía (la guía de la capa de IA de Lab-Documentos, §12.4: «otro modelo que revise si hay datos personales es una defensa probabilística donde hace falta una garantía»). Lo que no sale no hay que anonimizarlo.

## Consecuencias

- **A favor.** Cambiar de modelo o de proveedor es cambiar tres variables: la decisión **sobrevive al cambio de modelo**. Las pruebas sin modelo corren con el cliente guionado y no dependen de ningún servidor.
- **En contra.** Cambiar de adaptador no prueba que otro modelo se porte igual: la conducta se vuelve a medir con la batería de aceptación (EJ-N12.23) para cada proveedor. Cada proveedor que se suma trae su adaptador y su paquete.
- **Lo que no cubre.** Los adaptadores de Gemini y de Claude de las guías (EJ-N12.25) no se corren sin la clave propia de cada pasante: lo que responden queda SIN VERIFICAR. La regla de los datos inventados la cumple quien escribe los ejemplos; ningún código la comprueba.

## Deja de valer si

- el organismo fija el proveedor o la política de datos: entonces sale de este ADR;
- las condiciones del proveedor cambian (se vuelven a leer, con fecha, antes de cada uso);
- un proveedor que hace falta no tiene adaptador de `IChatClient`, o lo esencial de ese proveedor queda fuera del contrato común.

## Pruebas que la sostienen

- `EJ-N12.20-Puerto-Extractor`: `ConOllama_ElModeloSaleDeLaConfiguracion`, `ConOllama_SinEndpoint_NoArranca`, `SinProveedor_NoArranca`, `Application_NoReferenciaIA`, `Domain_NoReferenciaIA`, `WebAPI_NoReferenciaIA`, `Infrastructure_EsLaQueReferenciaIA`.
- `EJ-N12.22-Herramientas-Con-Aprobacion`: `Application_NoReferenciaIA`, `Infrastructure_EsLaQueReferenciaIA`.
- `EJ-N12.25-Tres-Proveedores`: su `SALIDA.md`, paso 1 (las pruebas sin modelo, todas en verde, entre ellas las de `RaizDeIATests` y `ArquitecturaTests`), paso 5 (Gemini o Claude sin clave: no arranca, código 2) y paso 6 (un solo archivo nombra los adaptadores, `RaizDeIA.cs`). Aquí no se nombran una por una: ese paso 1 se corrió con la verbosidad mínima, que no lista los nombres.

## Fuentes

- EJ-N12.20, `Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/` (`README.md` y `SALIDA.md`, SDK 10.0.403, 2026-12-09); EJ-N12.22, `Ejemplos/06-Capa-IA/EJ-N12.22-Herramientas-Con-Aprobacion/SALIDA.md`; EJ-N12.25, `Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/` (`src/EJ-N12.25.Proveedores/RaizDeIA.cs` y `SALIDA.md`, pasos 1, 5 y 6, 2026-12-09).
- Google. *Gemini API Additional Terms of Service*, «Unpaid Services». https://aistudio.google.com/docs/terms, vigentes desde el 2026-03-23, consultadas el 2026-12-09.
- Lab-Documentos, *Guía de integración de la capa de IA en .NET*, revisión `19fa5b9`: §12.4 ([L2612](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2612)) y ADR-02, §14.3 ([L2980](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2980)), consultada el 2026-12-09.
