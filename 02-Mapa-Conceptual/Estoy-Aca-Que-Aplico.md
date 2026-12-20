# Estoy acá → ¿qué aplico?

<a id="ea-que-es"></a>
## Qué es

Es la entrada del mapa conceptual para quien sabe qué está haciendo, pero no qué parte de las guías le sirve. Tiene tres tablas, una por cada manera de decir «estoy acá»:
- **por escenario:** «estoy dando de alta un tramo», «tengo que levantar el sistema en otra computadora»;
- **por contexto:** «trabajo con SDD», «la aplicación tiene que andar sin señal»;
- **por artefacto:** «tengo que escribir una historia», «me pidieron el plan de pruebas».

Cada fila lleva a las unidades y los temas que aplican, por su id: una unidad (`U-…`) es un capítulo de una guía y un tema (`T-…`), una sección. Esta página no explica ninguno: remite a su sección dueña.

**Para quién.** El desarrollador que recién empieza, que entra por la ruta RL-1, y quien vuelve a las guías con una situación concreta entre manos.

**Qué hay que leer antes.** El [marco de referencia](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-resumen): los escenarios E1 a E7 están en su [§2](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), cada uno con la pregunta que tiene que poder responder quien trabaja en él; los contextos C1 a C5, en su [§3](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos), y los incrementos I0 a I7, en su [§5](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos). Las piezas del caso que se dan hechas (historias, diccionario, catálogo y matriz) están en el [caso de estudio dado](../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-resumen).

**Cómo se lee una fila.** «Por dónde entro» dice qué leer primero; es criterio de esta página, tomado del orden en que crece el caso (los incrementos del marco). «Qué aplico» lista, guía por guía, las unidades que el temario asigna a ese escenario o contexto: sólo las que tocan la fila. Qué unidades toma cada ruta de lectura está en [`Rutas-De-Lectura.md`](Rutas-De-Lectura.md).

<a id="ea-indice"></a>
## Índice

1. [Por escenario](#ea-escenario)
2. [Por contexto](#ea-contexto)
3. [Por artefacto](#ea-artefacto)
4. [Fuentes](#ea-fuentes)

---

<a id="ea-escenario"></a>
## 1. Por escenario

Un escenario es una situación típica en la que se aplica lo que enseñan las guías. El hilo que se sigue de punta a punta es E1 → E2: el alta del tramo entrega la fila que usa el alta del bacheo, y los demás escenarios son variaciones ([marco, §1](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)).

Los escenarios se encadenan en el orden en que crece el caso; cada caja lleva su incremento ([marco, §5](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)):

```mermaid
flowchart LR
  E7["E7 · I0<br/>del problema a las tareas"] -->|I1 · esqueleto| E1["E1 · I2<br/>alta del tramo"]
  E1 --> E2["E2 · I3<br/>alta del bacheo"]
  E2 --> E4["E4 · I5<br/>demostración desde cero"]
  E4 --> E3["E3 · I6<br/>edición desde QGIS"]
  E4 -.-> X["E5 y E6 · X<br/>opcionales: sin señal y revisión en oficina"]
```

<a id="ea-e1"></a>
### E1 · Alta de un tramo con superficie y consulta de sólo lectura

**Estoy acá si** tengo que registrar un tramo con su tipo de superficie y mostrarlo a quien sólo puede consultar, sin que pueda cambiarlo.

**Por dónde entro.** Si el proyecto no existe todavía, primero I0 e I1, que arman el esqueleto sin geometría ([marco, §5](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). Después, el incremento I2, la porción A del caso, que empieza por [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4), lo que es verdad del tramo, y sigue con [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5), [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1) a [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3), [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) y [U-N3.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-2), [U-N5.2](../Guias/02-Pruebas/Pruebas.md#u-n5-2) y [U-N5.3](../Guias/02-Pruebas/Pruebas.md#u-n5-3), y [U-N4.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) a [U-N4.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-3).

| Guía | Qué aplico |
| --- | --- |
| 1 · Arquitectura .NET Clean | N1: [U-N1.0](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0) a [U-N1.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7), [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9) y [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10). N2: [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), [U-N2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2), [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3), [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5), [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7) y [U-N2.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-8). N3: [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) a [U-N3.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6). N4: [U-N4.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1), [U-N4.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2), [U-N4.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-3), [U-N4.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-5), [U-N4.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-7), [U-N4.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-9) y [U-N4.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10) |
| 2 · Pruebas | [U-N5.1](../Guias/02-Pruebas/Pruebas.md#u-n5-1), [U-N5.2](../Guias/02-Pruebas/Pruebas.md#u-n5-2), [U-N5.3](../Guias/02-Pruebas/Pruebas.md#u-n5-3), [U-N5.5](../Guias/02-Pruebas/Pruebas.md#u-n5-5) y [U-N5.7](../Guias/02-Pruebas/Pruebas.md#u-n5-7) |
| Complemento de Entorno | [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) y [U-N6.4](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-4) |
| Complemento de Mapas | [U-N9.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1), [U-N9.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2) y [U-N9.4](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4) |
| 4 · Agentes | [U-N11.1](../Guias/04-Agentes/Agentes.md#u-n11-1), [U-N11.4](../Guias/04-Agentes/Agentes.md#u-n11-4) y [U-N11.6](../Guias/04-Agentes/Agentes.md#u-n11-6), sin la aplicación: un asistente de consola con datos inventados |
| 5 · SDD (Spec Kit) | [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0) a [U-N8.4](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4): la guía entera construye el alta del tramo como funcionalidad |
| 6 · Capa de IA | [U-N12.1](../Guias/06-Capa-IA/Capa-IA.md#u-n12-1), [U-N12.2](../Guias/06-Capa-IA/Capa-IA.md#u-n12-2), [U-N12.4](../Guias/06-Capa-IA/Capa-IA.md#u-n12-4) a [U-N12.9](../Guias/06-Capa-IA/Capa-IA.md#u-n12-9): la consulta por el asistente |
| 7 · Aplicaciones móviles | [T-N13.1.1](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-1-1): la app sólo baja los tramos, para que la cuadrilla elija dónde está; el alta sigue en el panel |

**Dónde se ve junto.** En ID-1, el compromiso desde cero, que recorre E1 → E2 → E4; en ID-2, que hace la porción E1 con las dos líneas, B y C, y las compara en `Comparacion.md`; y en ID-3, que lleva el tramo al mapa ([marco, §6](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones)).

<a id="ea-e2"></a>
### E2 · Alta de un activo (bacheo) con valores de catálogo

**Estoy acá si** tengo que registrar un bacheo sobre un tramo que ya existe, con valores del catálogo, y rechazar lo que no respeta el diccionario.

**Por dónde entro.** Por el incremento I3, la porción B: [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1) y [U-N2.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4), [U-N4.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-3) y [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3). Pide E1 hecho: el bacheo cuelga de un tramo.

| Guía | Qué aplico |
| --- | --- |
| 1 · Arquitectura .NET Clean | N1: [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2), [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4), [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) y [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9). N2: [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), [U-N2.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4), [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5), [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7) y [U-N2.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-9). N3: [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) a [U-N3.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6). N4: [U-N4.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1), [U-N4.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2), [U-N4.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-3), [U-N4.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-4), [U-N4.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-7), [U-N4.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-9) y [U-N4.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10) |
| 2 · Pruebas | [U-N5.1](../Guias/02-Pruebas/Pruebas.md#u-n5-1) a [U-N5.4](../Guias/02-Pruebas/Pruebas.md#u-n5-4), [U-N5.6](../Guias/02-Pruebas/Pruebas.md#u-n5-6) y [U-N5.7](../Guias/02-Pruebas/Pruebas.md#u-n5-7) |
| 3 · Desarrollo tradicional | [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3), para las historias del bacheo |
| Complemento de Entorno | [U-N6.4](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-4) |
| Complemento de Mapas | [U-N9.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2) y [U-N9.4](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4) |
| 4 · Agentes | [U-N11.1](../Guias/04-Agentes/Agentes.md#u-n11-1), [U-N11.2](../Guias/04-Agentes/Agentes.md#u-n11-2), [U-N11.4](../Guias/04-Agentes/Agentes.md#u-n11-4) y [U-N11.6](../Guias/04-Agentes/Agentes.md#u-n11-6), sin la aplicación |
| 5 · SDD (Spec Kit) | [U-N8.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3) y [U-N8.4](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4) |
| 6 · Capa de IA | [U-N12.1](../Guias/06-Capa-IA/Capa-IA.md#u-n12-1), [U-N12.2](../Guias/06-Capa-IA/Capa-IA.md#u-n12-2), [U-N12.3](../Guias/06-Capa-IA/Capa-IA.md#u-n12-3) y [U-N12.5](../Guias/06-Capa-IA/Capa-IA.md#u-n12-5) a [U-N12.9](../Guias/06-Capa-IA/Capa-IA.md#u-n12-9): el registro, con aprobación |
| 7 · Aplicaciones móviles | [U-N13.6](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-6) y [U-N13.8](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-8): el alta desde la app |

**Dónde se ve junto.** En ID-1, después de E1.

<a id="ea-e3"></a>
### E3 · Edición de geometría desde QGIS con cuenta propia

**Estoy acá si** un técnico tiene que corregir la geometría de un tramo desde QGIS, con su propia cuenta, y tiene que quedar registrado quién la cambió y cuándo.

**Por dónde entro.** Por el incremento I6, el Bloque 1: [U-N9.3](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3), [U-N4.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6) y [U-N9.4](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4), en ese orden, con [U-N2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2) (geometría), [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) (baja lógica) y [U-N2.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6).

| Guía | Qué aplico |
| --- | --- |
| Complemento de Mapas | [U-N9.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1), [U-N9.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2) y [U-N9.3](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3) |
| 1 · Arquitectura .NET Clean | [U-N2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2), [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5), [U-N3.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-5) y [U-N3.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6) (este, en la ampliación) |
| 2 · Pruebas | [U-N5.4](../Guias/02-Pruebas/Pruebas.md#u-n5-4), en los Bloques |

**Dónde se ve junto.** En ID-3, el tramo en el mapa. Ni la guía 3 ni la 5 usan este escenario.

<a id="ea-e4"></a>
### E4 · Demostración en otra computadora, contenedores desde cero

**Estoy acá si** tengo que mostrar que el sistema levanta en una computadora que nunca lo tuvo, sólo con contenedores y sin pasos a mano.

**Por dónde entro.** Con E1 y E2 hechos, por el incremento I5, el cierre del compromiso: primero [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) en otra computadora, después [U-N5.6](../Guias/02-Pruebas/Pruebas.md#u-n5-6), y [U-N4.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-7) antes de [U-N5.7](../Guias/02-Pruebas/Pruebas.md#u-n5-7).

| Guía | Qué aplico |
| --- | --- |
| Complemento de Entorno | [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) a [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) |
| 1 · Arquitectura .NET Clean | [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10), [U-N2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2), [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3), [U-N2.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4), [U-N2.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6), [U-N2.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-8) y [U-N3.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-5) |
| 2 · Pruebas | [U-N5.4](../Guias/02-Pruebas/Pruebas.md#u-n5-4), [U-N5.7](../Guias/02-Pruebas/Pruebas.md#u-n5-7) y [U-N5.8](../Guias/02-Pruebas/Pruebas.md#u-n5-8) |
| 6 · Capa de IA | [U-N12.7](../Guias/06-Capa-IA/Capa-IA.md#u-n12-7) |
| 7 · Aplicaciones móviles | [U-N13.7](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7), la demostración de la app; y, por sus temas, [T-N13.3.4](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-3-4) (componentes y publicación) y [T-N13.4.3](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-4-3) (el contrato) |

**Dónde se ve junto.** En ID-1, que cierra con E4, y en la prueba de concepto PdC-1, desde cero: no vale con una imagen o un volumen ya cargados, sino desde un clon limpio ([marco, §6](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones)).

<a id="ea-e5"></a>
### E5 · Relevamiento sin señal: un toque crea el hallazgo

**Estoy acá si** una persona de la cuadrilla tiene que registrar en el camino, sin señal y con un solo toque, un hallazgo ya clasificado.

**Por dónde entro.** Por [U-N4.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-8), que explica por qué el panel web no sirve sin señal, y de ahí a la guía 7, desde [U-N13.1](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1). Es de la extensión opcional `X`, fuera del compromiso.

| Guía | Qué aplico |
| --- | --- |
| 7 · Aplicaciones móviles | [U-N13.1](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1) a [U-N13.7](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7), y [U-N13.8](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-8), la integración |
| 1 · Arquitectura .NET Clean | [U-N4.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-8), que nombra la app en una línea y remite a la guía 7 |
| Complemento de Mapas | [U-N9.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-5), el mapa en el campo |

**Dónde se ve junto.** En la prueba de concepto PdC-8, captura sin conexión, que es de la guía 7.

<a id="ea-e6"></a>
### E6 · Revisión en oficina: agrupamiento y tareas correctivas

**Estoy acá si** planeamiento tiene que convertir lo relevado en tareas correctivas, y varias observaciones cercanas describen el mismo problema.

**Por dónde entro.** Por [U-N9.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-5), en su parte de agrupamiento por radio. Es de la extensión opcional `X`. En las tablas de unidades del temario, es la única que lo nombra.

| Guía | Qué aplico |
| --- | --- |
| Complemento de Mapas | [U-N9.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-5) |

<a id="ea-e7"></a>
### E7 · Del problema a las tareas del equipo

**Estoy acá si** tengo que decidir qué construir, en qué orden y con qué criterio de terminado, partiendo del problema del organismo y antes de escribir código.

**Por dónde entro.** Por el incremento I0, que no tiene código: la guía 3 de [U-N7.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1) a [U-N7.5](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5), con [U-N7.7](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-7) y lo esencial de [U-N7.6](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6). El recorrido es el del [mapa simple](Mapa-Simple.md).

| Guía | Qué aplico |
| --- | --- |
| 3 · Desarrollo tradicional | [U-N7.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1) a [U-N7.7](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-7): la guía entera |
| 1 · Arquitectura .NET Clean | [U-N1.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7), en su parte de registro de decisiones ([T-N1.7.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)) |
| 2 · Pruebas | [U-N5.6](../Guias/02-Pruebas/Pruebas.md#u-n5-6), la definición de terminado |
| Complemento de Entorno | [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) y [U-N6.6](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) |
| 4 · Agentes | [U-N11.2](../Guias/04-Agentes/Agentes.md#u-n11-2), [U-N11.3](../Guias/04-Agentes/Agentes.md#u-n11-3), [U-N11.5](../Guias/04-Agentes/Agentes.md#u-n11-5) y [U-N11.6](../Guias/04-Agentes/Agentes.md#u-n11-6) |

La guía 5 no entra por aquí: parte de una funcionalidad ya elegida, no del problema ni de una historia del Sprint. Cómo se ubica SDD frente a la línea tradicional lo enseña [T-N8.1.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1).

**Sin escenario.** [U-N1.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-8) y [U-N3.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-7) no entran en ninguna fila: dicen qué estilos y qué mecanismos de seguridad se dejan para más adelante, y por qué.

---

<a id="ea-contexto"></a>
## 2. Por contexto

Un contexto es una variante dentro de un mismo escenario que cambia la respuesta. La columna «Qué aplico» lista las unidades que el temario marca con ese contexto.

| Si estoy en… | Qué cambia | Por dónde entro | Qué aplico |
| --- | --- | --- | --- |
| **C1 · Método:** tradicional (B) o SDD (C) | El camino del problema al código; la arquitectura y el resultado no cambian | Con B, la guía 3, desde [U-N7.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1). Con C, la guía 5, desde [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0). Para compararlos, [T-N8.1.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1) | [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2), [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5), [U-N1.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7), [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9); [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3), [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7), [U-N2.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-8), [U-N2.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-9); [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1), [U-N3.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-2); [U-N5.1](../Guias/02-Pruebas/Pruebas.md#u-n5-1), [U-N5.6](../Guias/02-Pruebas/Pruebas.md#u-n5-6); [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1), [U-N6.6](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6); [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0) a [U-N8.4](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4); [U-N13.7](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7) |
| **C2 · Cliente:** web Blazor Server, o captura MAUI sin conexión | Si la aplicación puede trabajar sin red | Web: la guía 1, desde [U-N4.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1). Sin conexión: [U-N4.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-8) y la guía 7, desde [U-N13.1](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1) | [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2), [U-N1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3), [U-N1.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6), [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9), [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10); [U-N3.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3); [U-N4.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1), [U-N4.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-8), [U-N4.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-9), [U-N4.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10); [U-N5.5](../Guias/02-Pruebas/Pruebas.md#u-n5-5); [U-N12.9](../Guias/06-Capa-IA/Capa-IA.md#u-n12-9); [U-N13.1](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1) a [U-N13.6](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-6) y [U-N13.8](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-8) |
| **C3 · Alcance:** el compromiso, los Bloques 1 y 2, o el Bloque 3 | Cuánto del sistema se construye | Por la ruta de la PPS, RL-4, en [`Rutas-De-Lectura.md`](Rutas-De-Lectura.md), y la marca PPS de cada unidad | [U-N1.0](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0), [U-N1.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-1), [U-N1.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7), [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10); [U-N2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2), [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3), [U-N2.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6), [U-N2.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-8); [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1); [U-N5.4](../Guias/02-Pruebas/Pruebas.md#u-n5-4); [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) |
| **C4 · Superficie del tramo** | Es el único contexto que cambia el cálculo | Por [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4), lo que es verdad del tramo | [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4); [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3), [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7); [U-N5.2](../Guias/02-Pruebas/Pruebas.md#u-n5-2); [U-N8.2](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) |
| **C5 · Estado de carga del dato** | Datos parciales o desiguales: que falte un dato no prueba que falte la función | Por [U-N2.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4), catálogo y semilla | [U-N2.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4), [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5); [U-N4.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2); [U-N5.4](../Guias/02-Pruebas/Pruebas.md#u-n5-4); [U-N13.6](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-6) y [U-N13.8](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-8) |
| **CTX-EXISTENTE · Aplicación que ya existe** | La capa de IA se agrega a una aplicación en marcha, la de la guía 1 | Por la guía 6, desde [U-N12.1](../Guias/06-Capa-IA/Capa-IA.md#u-n12-1) | La guía 6 entera, de [U-N12.1](../Guias/06-Capa-IA/Capa-IA.md#u-n12-1) a [U-N12.9](../Guias/06-Capa-IA/Capa-IA.md#u-n12-9) |

C2 y C5 aparecen en el caso sólo en la extensión `X` y en el tramo incompleto del Bloque 2 ([marco, §3](../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

---

<a id="ea-artefacto"></a>
## 3. Por artefacto

Un artefacto es lo que deja una respuesta: un documento, un archivo o un código que lleva a la pregunta siguiente. La tabla dice qué tema enseña a producir cada uno, quién lo usa y dónde hay uno hecho para comparar.

| Tengo que producir… | Lo enseña | Lo usa | Hecho o modelo |
| --- | --- | --- | --- |
| El problema, la visión y el objetivo del producto (Product Goal) | Guía 3: [T-N7.2.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-2-1), [T-N7.2.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-2-2) y [T-N7.2.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-2-3) | La guía 3, para las épicas | — |
| Las épicas y las historias con criterios «dado, cuando, entonces» | Guía 3: [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) ([T-N7.3.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-1), [T-N7.3.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-3) y [T-N7.3.4](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-4)) | Guía 1 ([U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5), [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1), [U-N3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4)); guía 2 ([U-N5.6](../Guias/02-Pruebas/Pruebas.md#u-n5-6)); ID-1 | Las historias HC-1 a HC-9, en `Caso-De-Estudio.md`, §3; la plantilla de historia de usuario de la guía 3 |
| Las tareas técnicas por capa | Guía 3: [T-N7.4.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-4-2) y [T-N7.4.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-4-3) | Guía 1, que las implementa | — |
| La lista ordenada del trabajo (Product Backlog) | Guía 3: [T-N7.5.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1) | El Sprint | — |
| El objetivo y el trabajo del período (Sprint Goal y Sprint Backlog) | Guía 3: [T-N7.6.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-6-2) y [T-N7.6.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-6-3) | El período de trabajo | — |
| El diccionario de datos, traducido a esquema | Guía 1: [T-N2.1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4). Escribirlo desde cero no lo enseña ningún tema | Guía 1 ([U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4), [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), [U-N2.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4), [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1)); guía 2 ([U-N5.2](../Guias/02-Pruebas/Pruebas.md#u-n5-2), [U-N5.3](../Guias/02-Pruebas/Pruebas.md#u-n5-3)); ID-1 | El diccionario v1, en `Caso-De-Estudio.md`, §4 |
| El catálogo de valores | Ninguna guía: es un dato del organismo | Guía 1 ([U-N2.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4)); guía 2, en las pruebas de E2; ID-1 | El catálogo v1, en `Caso-De-Estudio.md`, §5 |
| La matriz nivel × operación | Guía 1: [T-N3.4.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-4-3) | Guía 1 ([U-N3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4), [U-N3.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6)); guía 2 ([U-N5.3](../Guias/02-Pruebas/Pruebas.md#u-n5-3)); ID-1 | La matriz, en `Caso-De-Estudio.md`, §6 |
| Un registro de decisión de arquitectura (ADR) | Guía 1: [T-N1.7.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2) | Quien decide algo que va a durar | — |
| El contrato de la API (OpenAPI) | Guía 1: [U-N3.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-2) | Guía 5 ([T-N8.4.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1)) | — |
| Una migración del esquema | Guía 1: [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3) | E1 y E4 | — |
| El caso de prueba que sale de un criterio | Guía 2: [U-N5.6](../Guias/02-Pruebas/Pruebas.md#u-n5-6) | Las pruebas de cada capa | La plantilla de caso de prueba de la guía 2 |
| La definición de terminado | Guía 2: [T-N5.6.3](../Guias/02-Pruebas/Pruebas.md#t-n5-6-3) | Cada historia, al cerrarse | — |
| El plan de pruebas | Guía 2: [T-N5.7.1](../Guias/02-Pruebas/Pruebas.md#t-n5-7-1) | Guías 3 y 7, que usan la misma plantilla | La plantilla de plan de pruebas de la guía 2 |
| La imagen de la aplicación | Complemento de Entorno: [U-N6.4](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-4) | [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) | — |
| El sistema entero con Compose | Complemento de Entorno: [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) | E4; PdC-1 | — |
| La integración continua | Complemento de Entorno: [U-N6.6](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) | Guía 2 ([U-N5.8](../Guias/02-Pruebas/Pruebas.md#u-n5-8)) | — |
| Un respaldo y su restauración | Guía 1: [U-N2.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6) | E4; el Bloque 1 | — |
| La constitución del proyecto | Guía 5: [T-N8.2.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1) | Toda funcionalidad con SDD | — |
| La especificación de una funcionalidad (`spec.md`) | Guía 5: [T-N8.2.2](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2) | El plan | La plantilla de spec de la guía 5 |
| El plan (`plan.md`) y las tareas (`tasks.md`) | Guía 5: [T-N8.3.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1) y [T-N8.3.2](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2) | El código, con el agente | Las plantillas de plan y de tareas de la guía 5 |
| Una skill (`SKILL.md`) y la memoria del proyecto | Guía 4: [T-N11.3.1](../Guias/04-Agentes/Agentes.md#t-n11-3-1) y [T-N11.3.2](../Guias/04-Agentes/Agentes.md#t-n11-3-2); cuál conviene, [T-N11.3.3](../Guias/04-Agentes/Agentes.md#t-n11-3-3) | Guía 5, donde Spec Kit los trae empaquetados | — |
| Una capa KML o KMZ | Complemento de Mapas: [T-N9.2.4](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-4) | El Bloque 2 (I7) | — |
| La capa publicada, para quien sólo consulta | Complemento de Mapas: [T-N9.3.3](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-3) | [U-N9.4](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4), el mapa del panel | — |

Si lo que uno tiene que producir no está en la tabla, la pregunta va a [`Preguntas-De-Consulta.md`](Preguntas-De-Consulta.md).

<a id="ea-fuentes"></a>
## 4. Fuentes

- El temario de las guías, versión 2.1.2 (`00-Temario/`): los escenarios con sus núcleos, los contextos, y el escenario y el contexto de cada unidad en sus tablas por guía.
- `01-Marco-De-Referencia/Marco-De-Referencia.md`, §1 a §6: los escenarios, los contextos, los incrementos con sus unidades y las integraciones.
- `01-Marco-De-Referencia/Caso-De-Estudio.md`, §7: qué guía enseña cada pieza del caso y cuál la usa.
