# Requisitos de accesibilidad del alta de un tramo

Dos requisitos de nivel A de WCAG 2.2, escritos para que una prueba los pueda hacer fallar: cada uno tiene un ID, el criterio que cita, lo que se comprueba y la prueba que lo comprueba. Lo que la prueba no alcanza está dicho al final de cada uno.

Fuente: WCAG 2.2, Recomendación del W3C (https://www.w3.org/TR/WCAG22/), y sus páginas «Understanding» de cada criterio (https://www.w3.org/WAI/WCAG22/Understanding/keyboard.html y https://www.w3.org/WAI/WCAG22/Understanding/error-identification.html), consultadas el 2026-12-09.

## A11Y-ALTA-1 · El alta se completa sólo con teclado

- **Criterio:** WCAG 2.2, 2.1.1 Keyboard (nivel A): «All functionality of the content is operable through a keyboard interface».
- **Qué se comprueba:**
  1. Ningún elemento de la pantalla de alta ni de la barra y el menú tiene un manejador del puntero (`@onclick` y parecidos) si no es un control nativo (`button`, `input`, `select`, `textarea`, `form`) o un enlace con `href`. Un `div` con `@onclick` no recibe el foco ni responde a Enter: el teclado no llega (la falla F54 de WCAG: «using only pointing-device-specific event handlers»).
  2. Ningún control lleva `tabindex` negativo: ni un control nativo, ni un enlace con `href`, ni un elemento con un manejador del puntero. El destino de un foco programático (un aviso al que el código lleva el foco) puede llevar `tabindex="-1"`: no es un control y no sale del recorrido de `Tab` nada que el teclado tenga que usar.
  3. Cada campo del formulario tiene su etiqueta (`label for`), y «Guardar» es el botón de envío del formulario.
  4. Las excepciones se escriben con su equivalente de teclado, y el equivalente tiene su prueba. Hay una: el fondo oscuro que cierra el menú lateral con un clic; con teclado, lo cierra el mismo botón que lo abrió.
- **Pruebas:** `tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/AccesibilidadDelAltaTests.cs`, las que empiezan con `A11Y_ALTA_1`, y `El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado`. Miran el formulario vacío, después de un rechazo, después del alta y la barra con el menú abierto.
- **Cómo falla:** si al botón «Cargar otro tramo» se le pone `tabindex="-1"`, el clic sigue andando y la prueba del flujo que lo usa sigue en verde; la de accesibilidad falla y nombra el botón, porque el Tab ya no llega a él (`SALIDA.md`, paso 7).
- **Lo que no comprueba** (SIN VERIFICAR): el recorrido real con Tab en un navegador, el orden del foco y que el foco se vea (2.4.7). Las pruebas leen el HTML que dibuja bUnit, sin navegador.

## A11Y-ALTA-2 · Un dato rechazado queda identificado y descrito en texto

- **Criterio:** WCAG 2.2, 3.3.1 Error Identification (nivel A): «If an input error is automatically detected, the item that is in error is identified and the error is described to the user in text».
- **Qué se comprueba,** cuando el servicio de tramos rechaza un dato (un 422 de una regla o un 400 del contrato):
  1. El campo que lo rompió lleva `aria-invalid="true"`, y ningún otro.
  2. El `aria-describedby` del campo nombra el elemento que tiene el texto del error, y ese texto es el de la regla (o el del panel, en el 400). El borde rojo solo no alcanza: el error se describe en texto y queda asociado a su campo.
  3. Arriba del formulario, un aviso con `role="alert"` dice que hay datos marcados.
  4. Al corregir el campo, la marca y el mensaje se van.
- **Pruebas:** las `A11Y_ALTA_2` de `AccesibilidadDelAltaTests.cs` (sin API, con un manejador falso) y de `AccesibilidadContraLaApiTests.cs` (contra la API de verdad: la ruta que no existe, la progresiva fuera del diccionario, el destino igual al origen y la superficie que falta).
- **Cómo falla:** si al campo «Código» se le borra el `aria-describedby`, el mensaje sigue debajo y se ve igual, y las pruebas del flujo de EJ-N4.10 siguen en verde; la de accesibilidad falla, porque el lector de pantalla no lo asocia al campo (`SALIDA.md`, paso 6).
- **Lo que no comprueba** (SIN VERIFICAR): qué anuncia un lector de pantalla real, y en qué orden.

## Lo que no es

Un requisito como «el panel es accesible» no se puede hacer fallar: no dice qué criterio, qué nivel ni qué prueba. Estos dos dicen las tres cosas, y cubren sólo lo que dicen.
