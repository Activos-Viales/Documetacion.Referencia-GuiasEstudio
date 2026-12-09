---
adr: 0001
titulo: Capas como proyectos
estado: aceptada para los ejemplos de las guías (el proyecto real la confirma o la cambia en su propio ADR)
fecha: 2026-12-09
---

# ADR 0001 · Cada capa del backend es un proyecto

Un ADR (registro de decisión de arquitectura) es, como lo define el glosario del Plan de Trabajo de la PPS, un «Documento breve con una decisión de diseño propia, su contexto, alternativas y consecuencias; no abarca las decisiones fijadas por el organismo». Éste tiene esas cuatro partes, y dos más que ayudan a mantenerlo vivo: cuándo deja de valer y qué pruebas lo sostienen.

## Contexto

- El caso de las guías es el registro de tramos de ruta y sus activos. El backend tiene cuatro capas: dominio, aplicación, infraestructura y la API. El panel es otra aplicación, que consume la API por HTTP y comparte con ella sólo los tipos del contrato (`Contracts`).
- El Plan de Trabajo de la PPS pide «Arquitectura limpia: reglas de negocio escritas una vez en el centro, probadas sin base ni pantalla, compartidas por panel y API», y en la tarea 3, «Capas según [7] (dominio, aplicación, infraestructura, API, panel)» y «justificar la plataforma con fuentes oficiales y ADR».
- La regla de dependencia dice que el dominio no nombra a las capas de afuera. La pregunta de este ADR es quién la hace cumplir: el compilador o una prueba.

## Decisión

Cada capa es un proyecto de la solución, con las referencias permitidas y nada más:

| Proyecto | Referencia a |
| --- | --- |
| `Tramos.Domain` | nada |
| `Tramos.Application` | `Domain` |
| `Tramos.Infrastructure` | `Application` (y `Domain`, por transitividad) |
| `Tramos.Contracts` | nada |
| `Tramos.WebAPI` | `Application`, `Infrastructure` (sólo para registrar servicios), `Contracts` |
| `Tramos.Panel` | `Contracts` |

Además, una prueba por capa vigila lo que el compilador no ve (ver «Consecuencias»).

## Alternativas

**A. Las capas como carpetas de un solo proyecto, vigiladas por una prueba.** Es la decisión del ADR 0003 de Lab-E2E.WebBlazor, «Capas como carpetas de un ensamblado, vigiladas por una prueba» ([`docs/adr/0003-capas.md`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/1f02f402054f8b256489e875e10879852dcfc16d/docs/adr/0003-capas.md), revisión `1f02f40`). Ese repositorio descartó los proyectos por capa con este motivo: «rompería la regla del repositorio (un proyecto por aplicación, tres aplicaciones independientes)». **Descartada:**
- esa regla es de aquel repositorio y no rige en este caso;
- con carpetas, el compilador no ve la regla: un tipo del dominio que nombra a `Infrastructure` compila (`SALIDA.md`, pasos 3 y 4);
- todo queda a cargo de la prueba, que ve sólo lo que mira: la de este ejemplo encuentra el tipo prohibido en una propiedad (paso 3) y no lo encuentra dentro de un método (paso 4).

**B. Un solo proyecto, sin separar las capas.** Es el primer escalón de la escalera de opciones de la guía de arquitectura .NET de Lab-Documentos (§9.2), y alcanza mientras no aparezca una señal para subir. **Descartada:** las señales ya están en el caso. Las flechas de esa escalera dicen «una regla se repite o se necesita probarla» y «segundo cliente (E-B)»; el Plan pide reglas «probadas sin base ni pantalla», y el panel consume la API desde otra aplicación, como cliente remoto (la fila «Cliente remoto (E-B)» de §8.3 de la misma guía).

## Consecuencias

- **A favor.** El compilador hace cumplir la regla: si el dominio nombra a `Infrastructure`, el build falla con `error CS0234` (`SALIDA.md`, paso 5, y `EJ-N1.11-Esqueleto/SALIDA.md`, paso 5). Agregar la referencia prohibida no lo arregla: forma un ciclo y el build falla con `error MSB4006` (EJ-N1.11, paso 6).
- **En contra.** Hay más proyectos que mantener, uno de pruebas por capa incluido.
- **Lo que el compilador no ve.** Una referencia prohibida que no forma ciclo, como `Domain → Contracts`, compila; la detecta la prueba de la capa (EJ-N1.11, paso 7). Por eso la decisión lleva igual una prueba por capa, pero la prueba ya no carga con toda la regla.

## Deja de valer si

- una regla del repositorio obliga a un proyecto por aplicación, que es el motivo de la alternativa A;
- o el organismo fija la estructura: un ADR no abarca las decisiones fijadas por el organismo.

## Pruebas que la sostienen

- `EJ-N1.11-Esqueleto/SALIDA.md`: pasos 5 (CS0234), 6 (MSB4006) y 7 (la prueba de la capa).
- `EJ-N1.15-ADR-Capas/SALIDA.md`: pasos 3 y 4 (con carpetas, la falla compila) y paso 5 (la misma falla, con proyectos, no compila).

## Fuentes

- Guía de arquitectura .NET de Lab-Documentos, §8.2: «Solo las referencias entre proyectos la hacen cumplir; las carpetas y las *solution folders* ordenan la vista» ([L2405](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md#L2405)); §8.3, las referencias permitidas ([L2409](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md#L2409)); §9.2, la escalera ([L2473](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9b4edd788e3c94485f5fa160e2df16af5d/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md#L2473)). Revisión `19fa5b9`, consultada el 2026-12-09.
- Lab-E2E.WebBlazor, ADR 0003, revisión `1f02f40` (enlace arriba), consultado el 2026-12-09.
- Plan de Trabajo de la PPS: el glosario (definición de ADR) y el cuerpo del plan (la estructura y la tarea 3), citados textualmente arriba.
