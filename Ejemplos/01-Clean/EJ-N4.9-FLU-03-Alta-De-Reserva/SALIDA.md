# EJ-N4.9 · Salida

El flujo `FLU-03` de la guía de UX, en su revisión pública, medido: sus decisiones, sus ramas y los estados que nombra.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 07:51 (hora de Argentina; 10:51 UTC, como la muestra el contenedor).
- **Fuente:** https://github.com/hdcm-dev/Lab-Documentos, revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`, archivo `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md` (sacado con `git archive`, sin cambios).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, sólo por sus herramientas de texto (`sed`, `grep`, `sort`), desde la carpeta del archivo.

## Resultado

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | Líneas 197 a 232 | el título, la precondición y los datos sintéticos, el `mermaid` (líneas 202 a 229) y lo que el diagrama fija |
| 2 | Transiciones (`-->`) del diagrama | 27 |
| 3 | Decisiones (rombos) | 6: capacidad, permiso, circuito activo, «¿Se creó?», validación del servidor, sala libre |
| 4 | Ramas con rótulo | 12: un «Sí» y un «No» por decisión; la del conflicto dice «No · HTTP 409» |
| 5 | Estados nombrados en las cajas | vacío, cargando, con datos, enviando, sin resultados, sin permiso, desconectado, conflicto |
| 6 | Línea 103 | los seis mínimos: vacío, cargando, con datos, error recuperable, error no recuperable y sin permiso, más dos de Blazor Interactive Server |
| 7 | El diagrama de estados (líneas 237 a 257) | 12 estados de origen, entre ellos `SinPermiso`, `ErrorValidacion`, `Desconectado` y `Resincronizando` |

## Lo que sirve a quien escribe

- **El patrón:** cada caja dice el estado en que queda la pantalla («estado: cargando»), y cada rombo tiene sus dos salidas rotuladas. Las ramas de error vuelven a un paso anterior sin perder lo cargado («se conservan asistentes cargados»).
- **Lo que el diagrama fija y un mockup no** (el párrafo que sigue al diagrama): cuándo se verifica, qué queda deshabilitado mientras tanto, qué se conserva ante un 409 y qué se consulta al reconectar. «Esas cuatro afirmaciones generan cuatro casos de prueba»: EJ-N4.10 hace lo mismo, una prueba por rama.
- **«Sin permiso» está en la guía de UX** (en el flujo y en el diagrama de estados), y no en el `SurfaceState` del laboratorio (EJ-N4.3).

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio; la corrida sigue con EJ-N4.3, que tiene la hora de fin.

````text
2026-12-09T10:51:07+00:00
### EJ-N4.9. FLU-03 de DOC-UX, en la revisión 19fa5b9 de Lab-Documentos
$ sed -n '197,232p' UX-UI-y-Flujo-de-Usuario.md
### Flujo `FLU-03` — Alta de reserva, con sus ramas de error

Se documenta el flujo completo del sistema de reserva de salas, en Blazor *interactive server*. Precondición: usuario autenticado con rol `Empleado`. Objetivo: obtener una reserva confirmada. Datos de ejemplo sintéticos: sala `S-204`, 14 de agosto de 2026, 10:00 a 11:30, cuatro asistentes.

```mermaid
flowchart TD
    Inicio(["Usuario abre Nueva reserva"]) --> Form["Pantalla de alta<br/>estado: vacío"]
    Form --> Datos["Ingresa fecha, hora y cantidad de asistentes"]
    Datos --> Consulta{"¿Hay salas con<br/>capacidad suficiente?"}
    Consulta -->|"No"| SinSalas["Estado sin resultados:<br/>sugerir franjas cercanas<br/>o reducir asistentes"]
    SinSalas --> Datos
    Consulta -->|"Sí"| Lista["Lista de salas disponibles<br/>estado: con datos"]
    Lista --> Elige["Selecciona S-204"]
    Elige --> Verif["Verificación de disponibilidad<br/>estado: cargando<br/>Confirmar deshabilitado"]
    Verif --> Perm{"¿Tiene permiso<br/>sobre esa sala?"}
    Perm -->|"No"| SinPermiso["Estado sin permiso:<br/>explicar quién autoriza<br/>y ofrecer solicitud"]
    SinPermiso --> Lista
    Perm -->|"Sí"| Confirmar["Habilita Confirmar"]
    Confirmar --> Envia["Usuario confirma<br/>estado: enviando"]
    Envia --> Circuito{"¿Circuito activo?"}
    Circuito -->|"No"| Recon["Estado desconectado:<br/>reintento de conexión"]
    Recon --> Resync["Al reconectar: consultar<br/>estado real de la reserva"]
    Resync --> Result{"¿Se creó?"}
    Result -->|"Sí"| Exito
    Result -->|"No"| Envia
    Circuito -->|"Sí"| Valida{"¿Validación de servidor<br/>correcta?"}
    Valida -->|"No"| ErrVal["Error de validación por campo<br/>se conservan asistentes cargados"]
    ErrVal --> Datos
    Valida -->|"Sí"| Conflicto{"¿Sala libre en<br/>el momento del commit?"}
    Conflicto -->|"No · HTTP 409"| ErrConf["Estado conflicto:<br/>ofrecer 3 horarios cercanos<br/>sin perder los asistentes"]
    ErrConf --> Lista
    Conflicto -->|"Sí"| Exito(["Reserva confirmada<br/>RSV-2026-0814-0031"])
    Exito --> Correo["Notificación por correo<br/>fuera del circuito"]
```

Lo que el diagrama fija y un mockup no puede fijar: que la verificación de disponibilidad ocurre al seleccionar la sala y no al confirmar; que Confirmar permanece deshabilitado mientras esa verificación está en curso; que un `409` conserva los asistentes ya cargados; y que ante reconexión se consulta el estado real antes de mostrar cualquier cosa, porque la reserva pudo haberse creado con el circuito ya caído. Esas cuatro afirmaciones generan cuatro casos de prueba.
[rc=0]

$ sed -n '202,229p' UX-UI-y-Flujo-de-Usuario.md | grep -c -- '-->'
27
[rc=0]

$ sed -n '202,229p' UX-UI-y-Flujo-de-Usuario.md | grep -o '[A-Za-z]*{"[^"]*"}' | sed 's/<br\/>/ /g'
Consulta{"¿Hay salas con capacidad suficiente?"}
Perm{"¿Tiene permiso sobre esa sala?"}
Circuito{"¿Circuito activo?"}
Result{"¿Se creó?"}
Valida{"¿Validación de servidor correcta?"}
Conflicto{"¿Sala libre en el momento del commit?"}
[rc=0]

$ sed -n '202,229p' UX-UI-y-Flujo-de-Usuario.md | grep -o '\-\->|"[^"]*"|' 
-->|"No"|
-->|"Sí"|
-->|"No"|
-->|"Sí"|
-->|"No"|
-->|"Sí"|
-->|"No"|
-->|"Sí"|
-->|"No"|
-->|"Sí"|
-->|"No · HTTP 409"|
-->|"Sí"|
[rc=0]

$ sed -n '202,229p' UX-UI-y-Flujo-de-Usuario.md | grep -io 'estado[^"<]*' | sort | uniq -c
      1 Estado conflicto:
      1 Estado desconectado:
      1 Estado sin permiso:
      1 Estado sin resultados:
      1 estado real de la reserva
      1 estado: cargando
      1 estado: con datos
      1 estado: enviando
      1 estado: vacío
[rc=0]

$ sed -n '103p' UX-UI-y-Flujo-de-Usuario.md
**Inventario de estados.** Para cada pantalla o componente relevante, la enumeración explícita de sus estados con el contenido y las acciones disponibles en cada uno. El conjunto mínimo que esta guía exige en `CTX-1` es de seis: vacío, cargando, con datos, error recuperable, error no recuperable y sin permiso. En Blazor *interactive server* se agregan dos propios de la tecnología: circuito desconectado y circuito reconectado con estado potencialmente obsoleto.
[rc=0]

$ sed -n '237,257p' UX-UI-y-Flujo-de-Usuario.md | grep -o '^ *[A-Za-z]* -->' | sed 's/ -->//; s/^ *//' | sort -u
Cargando
ConDatos
Confirmado
Conflicto
Desconectado
Enviando
ErrorRecuperable
ErrorValidacion
Resincronizando
SinPermiso
SinResultados
Vacio
[rc=0]

````
