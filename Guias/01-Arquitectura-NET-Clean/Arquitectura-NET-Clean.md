---
doc_id: guia-01-arquitectura-net-clean
doc_type: study-guide
title: Guía 1 · Arquitectura .NET Clean
version: 0.7.0
status: borrador
origin: ai-assisted
confidence: alta en lo capturado; media en lo rotulado como criterio de esta guía
owner: "<responsable del repo de guías>"
last_review: 2026-12-21
audience: [desarrollador que recién empieza, practicante de la Tecnicatura en Programación]
prerequisites: ["Git y la base en contenedor (complemento de Entorno, U-N6.1 a U-N6.3)", "los datos del caso (01-Marco-De-Referencia/Caso-De-Estudio.md)"]
sdk_validado: "SDK 10.0.403, 10.0.400; Node.js 22.23.5, 24.18.1; PostgreSQL 18.7, 17.6; PostGIS 3.7.0; Playwright 1.62.1; Android 13; WebView 94, 83, 155"
traces: [U-N1.0, U-N1.9, U-N1.1, U-N1.10, U-N1.2, U-N1.3, U-N1.4, U-N1.5, U-N1.6, U-N1.7, U-N1.8, U-N2.1, U-N2.7, U-N2.2, U-N2.3, U-N2.8, U-N2.4, U-N2.5, U-N2.6, U-N2.9, U-N3.1, U-N3.2, U-N4.1, U-N4.9, U-N3.3, U-N3.4, U-N3.5, U-N3.6, U-N3.7, U-N4.2, U-N4.3, U-N4.4, U-N4.5, U-N4.6, U-N4.10, U-N4.7, U-N4.8, T-N1.0.1, T-N1.0.2, T-N1.9.1, T-N1.9.2, T-N1.9.3, T-N1.9.4, T-N1.1.1, T-N1.1.2, T-N1.1.3, T-N1.10.1, T-N1.10.2, T-N1.10.3, T-N1.10.5, T-N1.10.6, T-N1.10.8, T-N1.10.4, T-N1.10.7, T-N1.2.1, T-N1.2.2, T-N1.2.3, T-N1.2.4, T-N1.3.1, T-N1.3.2, T-N1.3.3, T-N1.4.1, T-N1.4.2, T-N1.4.3, T-N1.4.4, T-N1.5.1, T-N1.5.2, T-N1.5.3, T-N1.5.4, T-N1.6.1, T-N1.6.2, T-N1.6.3, T-N1.7.1, T-N1.7.2, T-N1.7.3, T-N1.7.4, T-N2.1.4, T-N2.1.1, T-N2.1.2, T-N2.1.3, T-N2.1.5, T-N2.7.1, T-N2.7.2, T-N2.7.3, T-N2.7.4, T-N2.7.5, T-N2.7.6, T-N2.2.1, T-N2.2.2, T-N2.2.3, T-N2.3.1, T-N2.3.2, T-N2.3.3, T-N2.3.4, T-N2.8.1, T-N2.8.2, T-N2.8.3, T-N2.8.4, T-N2.8.5, T-N2.4.1, T-N2.4.2, T-N2.4.3, T-N2.5.1, T-N2.5.2, T-N2.6.1, T-N2.6.2, T-N2.9.1, T-N2.9.2, T-N2.9.3, T-N2.9.4, T-N3.1.1, T-N3.1.2, T-N3.1.3, T-N3.1.4, T-N3.1.5, T-N3.2.1, T-N3.2.2, T-N3.2.3, T-N3.2.4, T-N4.1.1, T-N4.1.2, T-N4.1.3, T-N4.9.1, T-N4.9.2, T-N4.9.3, T-N3.3.1, T-N3.3.2, T-N3.3.3, T-N3.4.1, T-N3.4.2, T-N3.4.3, T-N3.4.4, T-N3.4.5, T-N3.5.1, T-N3.5.2, T-N3.5.3, T-N3.6.1, T-N3.6.2, T-N4.2.1, T-N4.2.2, T-N4.2.3, T-N4.3.1, T-N4.3.2, T-N4.3.3, T-N4.3.4, T-N4.3.5, T-N4.4.1, T-N4.4.2, T-N4.4.3, T-N4.4.4, T-N4.4.5, T-N4.4.6, T-N4.5.1, T-N4.5.2, T-N4.6.1, T-N4.10.1, T-N4.10.2, T-N4.10.3, T-N4.10.4, T-N4.7.1, T-N4.7.2, T-N4.7.3, T-N4.7.4, T-N4.8.1, T-N4.8.2, T-N4.8.3, H-1, EJ-N1.12, EJ-N1.13, EJ-N1.17, EJ-N1.19, EJ-N1.18, EJ-N1.1, EJ-N1.21, EJ-N1.3, EJ-N1.22, EJ-N1.2, EJ-N1.7, EJ-N1.11, EJ-N1.10, EJ-N1.14, EJ-N1.4, EJ-N2.7, EJ-N3.3, EJ-N1.5, EJ-N1.16, EJ-N1.6, EJ-N1.8, EJ-N1.15, EJ-N1.9, EJ-N7.14, EJ-N2.1, EJ-N2.2, EJ-N2.3, EJ-N2.14, EJ-N2.15, EJ-N2.17, EJ-N2.19, EJ-N2.6, EJ-N2.10, EJ-N2.8, EJ-N2.5, EJ-N2.13, EJ-N2.4, EJ-N2.16, EJ-N2.9, EJ-N2.11, EJ-N3.15, EJ-N2.12, EJ-N2.I, EJ-N2.18, EJ-N3.2, EJ-N1.20, EJ-N3.16, EJ-N3.6, EJ-N3.5, EJ-N4.1, EJ-N4.2, EJ-N4.4, EJ-N4.22, EJ-N4.19, EJ-N3.9, EJ-N3.8, EJ-N3.11, EJ-N3.12, EJ-N4.12, EJ-N3.14, EJ-N4.9, EJ-N4.10, EJ-N4.3, EJ-N4.5, EJ-N4.11, EJ-N4.20, EJ-N4.6, EJ-N4.13, EJ-N4.7, EJ-N4.8, EJ-N4.18, EJ-N4.21, EJ-N4.14, EJ-N4.16, EJ-N4.15, EJ-N13.12]
related: [Guias/02-Pruebas/, Guias/03-Desarrollo-Tradicional/, Guias/04-Agentes/, Guias/05-Desarrollo-Con-SDD/, Guias/06-Capa-IA/, Guias/07-Aplicaciones-Moviles-UICascaron/, Guias/Complemento-Entorno-Contenedores-Git-CI/, Guias/Complemento-Mapas-Y-GIS/, Ejemplos/01-Clean/]
guia: 1
nucleos: [N1, N2, N3, N4]
escenarios: [E1, E2, E3, E4, E5, E6, E7]
---

# Guía 1 · Arquitectura .NET Clean

<a id="indice"></a>
## Índice

- [Los cuatro documentos](#partes)

<a id="lamina"></a>
## La lámina de la guía

![LG-01](LG-01-pantalla.png)

Es una sola hoja que reúne **todos los capítulos y todos los temas** de la guía 1, con el lenguaje del mapa-simple. Quien la recorre de arriba abajo ve el arco de la guía, del alta de un tramo escrita en el esquema clásico a la aplicación .NET 10 en capas Clean, con su base, su API y su panel. Ve también cada paso con su pregunta, el artefacto que deja, un ejemplo del caso vial y lo que no es cada concepto.

Archivos: [LG-01-pantalla.png](LG-01-pantalla.png) (pantalla), [LG-01.png](LG-01.png) (impresión), [LG-01.svg](LG-01.svg) y su definición, [LG-01.def.json](LG-01.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

**Lámina complementaria, LG-01E.** ![LG-01E](LG-01E-pantalla.png)

Es el póster «Mapeos de EF Core», la tabla del anexo de mapeos de la guía 1 dibujada para buscar: cada fila con su línea de configuración, lo que queda en la base y su tema dueño. Un pórtico de autopista con cuatro paneles, uno por lo que se necesita (que la base rechace un repetido, que rechace una referencia a algo que no existe, guardar un tipo de C# con otra forma, ocultar filas sin borrarlas), un carril por panel y un poste por fila; las filas 1 y 3 cuelgan del panel blanco «por el caso», la 13 va aparte porque no es un mapeo, y las 14 y 15, «leer lo que calcula la base, con una función», entran en el tramo en obra con su caso y su dueño. Arriba a la derecha, el tablero lleva por caso o por ejemplo vial al carril de cada fila. Sirve para buscar, no para enseñar: cada fila remite a su dueño, como el anexo.

Archivos: [LG-01E-pantalla.png](LG-01E-pantalla.png) (pantalla), [LG-01E.png](LG-01E.png) (impresión), [LG-01E.svg](LG-01E.svg) y su definición, [LG-01E.def.json](LG-01E.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

**Lámina complementaria, HC-01E.** ![HC-01E](HC-01E-pantalla.png)

Es la hoja compañera del póster «Mapeos de EF Core»: las filas 14 y 15 (la entidad sin clave y la función mapeada), que el póster deja en el tramo en obra, con sus postes completos.

Archivos: [HC-01E-pantalla.png](HC-01E-pantalla.png) (pantalla), [HC-01E.png](HC-01E.png) (impresión), [HC-01E.svg](HC-01E.svg) y su definición, [HC-01E.def.json](HC-01E.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

<a id="partes"></a>
## Los cuatro documentos

La guía 1 se lee en cuatro documentos, uno por núcleo, en este orden:

- [Parte 1 · Clean y el arranque](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md)
- [Parte 2 · Persistencia con EF Core](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md)
- [Parte 3 · La API](Arquitectura-NET-Clean-3-API.md)
- [Parte 4 · El panel](Arquitectura-NET-Clean-4-Panel.md)
- [Anexo · Mapeos de EF Core](Anexo-Mapeos-EF-Core.md)
