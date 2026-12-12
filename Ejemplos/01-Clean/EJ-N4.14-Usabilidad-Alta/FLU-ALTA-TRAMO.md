# FLU-ALTA-TRAMO · El alta de un tramo desde el panel, con sus ramas de error

> **Copia del flujo de EJ-N4.10,** sin cambios en las ramas: es la tarea que EJ-N4.14 pone a prueba con un usuario (`USABILIDAD/Guion.md`). Donde este documento remite a `SALIDA.md` y a sus pasos, es la de [`../EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md`](../EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md).

**Historia:** HC-2 del caso de estudio («Dar de alta un tramo con su superficie»). **Quién:** la persona de carga. **Objetivo:** que el tramo quede registrado y se pueda consultar. **Precondición:** el panel y la API de tramos corren; la ruta del tramo existe. **Datos de ejemplo** (ILUSTRATIVOS, los del caso): el tramo `RN99990040`, pavimentado, de 20 a 31,5 km, sobre la ruta `RN9999`.

**Dónde vive cada cosa.** La pantalla es `src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor` (`/tramos/nuevo`); la traducción de cada respuesta HTTP a un estado, `Alta/ClienteDeTramos.cs`; los estados, `Alta/EstadoDelAlta.cs`; los textos, `Alta/TextosDelAlta.cs`. Las reglas no están en el panel: las deciden el caso de uso y el dominio, detrás de `POST /api/tramos`. Cada rama de este flujo tiene su prueba en `tests/EJ-N4.14.Tramos.Panel.Tests/Alta/` (sin API, `FlujoDelAltaTests`; contra la API, `AltaContraLaApiTests`), y su salida está en `SALIDA.md`.

## El flujo

```mermaid
flowchart TD
    Inicio(["La persona elige «Nuevo tramo» en Tramos"]) --> Form["Pantalla de alta<br/>estado: Vacio"]
    Form --> Datos["Carga código, superficie<br/>y las dos progresivas"]
    Datos --> Guardar["Elige Guardar<br/>estado: Enviando<br/>Guardar deshabilitado"]
    Guardar --> Resp{"¿Respondió la API?"}
    Resp -->|"No · sin conexión o 10 s"| Indisp["Estado Indisponible:<br/>aviso; lo cargado queda"]
    Indisp --> Guardar
    Resp -->|"Sí"| Codigo{"¿Qué respondió?"}
    Codigo -->|"201"| Leer["Lee el tramo en la<br/>ubicación del 201"]
    Leer --> Exito(["Estado Exito:<br/>«Tramo RN99990040 guardado.»<br/>y los datos que publicó la API"])
    Codigo -->|"400 · falta un dato"| Forma["Estado ErrorDeEntrada:<br/>texto del panel en el campo"]
    Codigo -->|"422 · rompe una regla"| Regla["Estado ErrorDeEntrada:<br/>texto de la regla en su campo"]
    Forma --> Corrige["Corrige el campo marcado<br/>(su mensaje se va)"]
    Regla --> Corrige
    Corrige --> Guardar
    Codigo -->|"401 · 403"| Permiso["Estado SinPermiso:<br/>dice quién lo da"]
    Codigo -->|"502 · 503 · 504"| Indisp
    Codigo -->|"otro, por ejemplo 500"| Inesp["Estado ErrorInesperado:<br/>avisar a quien administra"]
    Exito --> Otro{"¿Carga otro?"}
    Otro -->|"Sí"| Form
    Otro -->|"No"| Lista(["Ver los tramos"])
```

**Las ramas del 422**, una por regla del alta, con el campo que nombra la API (`errors`) y el texto que la persona lee al lado de ese campo (medidos contra la API: los cuerpos, en `SALIDA.md`, paso 7; la pantalla, paso 9):

| Regla (quién la decide) | Campo | Texto |
| --- | --- | --- |
| El código repetido (caso de uso) | Código | «Ya existe un tramo con el código RN99990040.» |
| La ruta que no existe (caso de uso) | Código | «La ruta RN1234 no existe.» |
| El formato del código (dominio) | Código | «El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).» |
| El código vacío (caso de uso) | Código | «El código de tramo es obligatorio.» |
| El destino igual o menor que el origen (dominio) | Progresiva de destino | «La progresiva de destino tiene que ser mayor que la de origen.» |
| La progresiva negativa (dominio) | Progresiva de origen | «La progresiva de origen no puede ser negativa.» |
| Más de 999999.999 km (dominio) | La progresiva que la pasa | «La progresiva de origen no puede pasar de 999999.999 km.» |
| Más de tres decimales (dominio) | La progresiva que los tiene | «La progresiva de destino admite hasta tres decimales: un metro.» |

El 400 es la forma del pedido: falta la superficie o una progresiva. La API lo dice en inglés («The Superficie field is required.»), y el panel pone su texto en el campo: «Elegí la superficie: pavimentada o no pavimentada.», «Escribí la progresiva de origen, en km.», «Escribí la progresiva de destino, en km.».

## La tabla de estados

Una fila por estado de `EstadoDelAlta`. La pantalla expone el estado en `data-estado`, en el bloque del contenido.

| Estado | Qué se muestra | Qué puede hacer la persona | Texto exacto | Qué lo abandona |
| --- | --- | --- | --- | --- |
| `Vacio` | El formulario con los cuatro campos vacíos; ningún aviso | Cargar y Guardar; Cancelar vuelve a Tramos | Botón «Guardar» | Guardar → `Enviando` |
| `Enviando` | El formulario con lo cargado; Guardar deshabilitado y con `aria-busy="true"` | Esperar. Un segundo envío no manda otro pedido | Botón «Guardando…» | La respuesta de la API, o su falta |
| `ErrorDeEntrada` | Aviso de error arriba; cada mensaje debajo de su campo, y el campo marcado; lo cargado, intacto | Corregir y volver a guardar | Arriba: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.» Debajo del campo: el texto de la regla (422) o el del panel (400) | Cambiar el campo marcado borra su mensaje; Guardar → `Enviando` |
| `SinPermiso` | Aviso de error; el formulario con lo cargado | Pedir el permiso; Cancelar | «No tenés permiso para dar de alta tramos. Si lo necesitás, pedíselo a quien administra el panel.» | Guardar → `Enviando` |
| `Indisponible` | Aviso de advertencia (no de error); lo cargado, intacto | Volver a guardar más tarde | «No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.» | Guardar → `Enviando` |
| `ErrorInesperado` | Aviso de error; lo cargado, intacto | Avisar a quien administra; volver a guardar no lo arregla | «No se pudo guardar por un error del servicio de tramos (respuesta 500). Lo que cargaste sigue en el formulario. Si vuelve a pasar, avisale a quien administra el panel.» | Guardar → `Enviando` |
| `Exito` | Aviso de éxito y los datos del tramo como los publicó la API; el formulario se va | «Cargar otro tramo» o «Ver los tramos» | «Tramo RN99990040 guardado.» (el código, como lo guardó la API) | «Cargar otro tramo» → `Vacio` |

**Los seis mínimos de la guía de UX** (vacío, cargando, con datos, error recuperable, error no recuperable, sin permiso) quedan así: vacío es `Vacio`; cargando es `Enviando` (el alta no carga nada al abrir); con datos es `Exito`; error recuperable son `ErrorDeEntrada` e `Indisponible`; error no recuperable es `ErrorInesperado`; sin permiso es `SinPermiso`. Los dos de Blazor Interactive Server, el circuito cortado y el reconectado, los muestra el aviso de reconexión de la plantilla (`Components/Layout/ReconnectModal.razor`), sin cambios: este ejemplo no los prueba (SIN VERIFICAR).

**Lo que este flujo no decide.** Si el alta llegó a guardarse cuando el circuito se cortó durante `Enviando`: el flujo de la guía de UX vuelve a consultar antes de mostrar nada; este no, y queda A CONSTRUIR. La API todavía no pide identidad, así que `SinPermiso` sólo se provoca con la API falsa de las pruebas.
