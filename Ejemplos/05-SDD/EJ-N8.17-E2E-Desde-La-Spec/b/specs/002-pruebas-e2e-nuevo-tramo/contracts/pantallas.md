# Contrato: lo que la batería espera de las pantallas del panel

**Feature**: `002-pruebas-e2e-nuevo-tramo` | Decisiones: [research.md](../research.md) E-07, E-08, E-09

Es la superficie de la pantalla de la que dependen las pruebas. Se tomó del panel que entregó la
001 (`src/EJ-N1.11.Tramos.Panel/Components/`), **sin cambiarlo** (FR-009). Si el panel deja de
cumplir algo de esta tabla, la prueba correspondiente queda en rojo (FR-013) y la corrección va en
otro cambio.

Regla general: controles por **etiqueta**; botones y enlaces por **rol y nombre exacto**. Ningún
caso usa `id`, `data-*` ni posiciones.

## Menú (todas las páginas)

| Qué | Cómo se encuentra | Uso |
|-----|-------------------|-----|
| Menú | `role=navigation` | contenedor de los enlaces |
| «Ingresar» | enlace, dentro del menú | Llegar |
| «Nuevo tramo» | enlace, dentro del menú | Llegar |
| «Tramos de una ruta» | enlace, dentro del menú | Verificar |

## Primer dibujo del circuito

| Señal | Cómo se observa |
|-------|-----------------|
| El circuito dibujó la página | primer marco recibido por el WebSocket `/_blazor` que contiene `JS.RenderBatch` (E-07) |

Se espera una vez por caso, después de abrir la raíz del panel y antes de tocar nada.

## «Ingresar» (`/ingresar`)

| Qué | Cómo se encuentra | Esperado |
|-----|-------------------|----------|
| Token | etiqueta «Token» (`textarea`) | se pega el token |
| Ingresar | botón «Ingresar» | envía |
| Ingreso confirmado | `role=status` con el texto «Ingresaste» | aparece tras ingresar; la batería lo espera antes de seguir |

## «Nuevo tramo» (`/tramos/nuevo`)

| Qué | Cómo se encuentra | Valores |
|-----|-------------------|---------|
| Código | etiqueta «Código» | texto libre |
| Superficie | etiqueta «Superficie» (`select`) | `(elegir)` = sin elegir, `Pavimentada`, `NoPavimentada` |
| Progresiva inicial | etiqueta «Progresiva inicial (km)» (`input type=number`) | con punto decimal |
| Progresiva final | etiqueta «Progresiva final (km)» (`input type=number`) | con punto decimal |
| Guardar | botón «Guardar» | envía |

### Resultado

| Qué | Cómo se encuentra | Cuándo |
|-----|-------------------|--------|
| Confirmación | `role=status` que contiene el encabezado (`role=heading`) «Tramo creado» | alta aceptada |
| Dato de la confirmación | el `dd` que sigue al `dt` «Identificador», «Código», «Superficie», «Progresiva inicial», «Progresiva final» | alta aceptada; las progresivas terminan en « km» |
| Motivos de un campo | los `.validation-message` dentro del mismo contenedor que el control de esa etiqueta | rechazo 400 o 422 |
| Aviso | `role=alert` | rechazo que no es de un campo (403 y otros) |

### Textos que verifican los casos

Se comparan por **contenido** (la prueba busca la frase clave, no el texto completo), para que un
cambio de redacción menor no rompa la batería pero sí lo haga un motivo distinto. Las frases
salen de la API (Domain y Application de la 001) y del panel (`RespuestaDeLaApi.Aviso`).

| Caso | Junto a | Contiene |
|------|---------|----------|
| Sin superficie (E2E-2.1, 2.3) | «Superficie» | «obligatoria», «Pavimentada» y «NoPavimentada» |
| Sin código (E2E-2.2) | «Código» | «obligatorio» |
| Formato (E2E-3.2) | «Código» | «RN, RH o RI, seguido de ocho dígitos» |
| Negativa (E2E-3.1, 3.2) | alguna progresiva | «no pueden ser negativas» |
| Final no mayor (E2E-3.1) | alguna progresiva | «debe ser mayor que la inicial» |
| Precisión (E2E-3.1) | alguna progresiva | «hasta tres decimales» |
| Código existente (E2E-4.x) | «Código» | «Ya existe» y el código normalizado |
| Sin permiso (E2E-5.1) | aviso (`role=alert`) | «Sin permiso» |

«Alguna progresiva» es la unión de los motivos junto a «Progresiva inicial (km)» y «Progresiva
final (km)»: la spec pide los motivos «junto a los campos de progresivas», y la API asigna cada uno
al campo que corresponde.

## «Tramos de una ruta» (`/rutas/{codigo}`)

| Qué | Cómo se encuentra | Esperado |
|-----|-------------------|----------|
| Ruta | etiqueta «Ruta» | se escribe `RN9999` |
| Buscar | botón «Buscar» | envía |
| Lista | `role=table`; cada tramo es una fila (`role=row`) con celdas Código, Superficie, Progresiva inicial (km), Progresiva final (km) | la fila de un código es la que tiene una celda con ese texto exacto |
| Ruta vacía | texto «no tiene tramos cargados» | alternativa a la tabla |

La lectura de la lista espera primero la tabla, el texto de ruta vacía o un aviso (E-09); recién
después cuenta las filas del código.
