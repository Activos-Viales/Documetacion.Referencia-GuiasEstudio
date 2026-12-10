# EJ-N12.26 · La consola conversacional en el panel

**Qué demuestra.** Una consola conversacional montada una sola vez en el layout del panel de la guía 1, sobre su sistema de diseño, que se ve en todas las pantallas:
- sus **seis piezas**, cada una un componente: cabecera, chip de contexto, lista del diálogo, tarjeta de respuesta, sugerencias y compositor; cada respuesta lleva su **rótulo de origen**, «Respuesta fija» o «Redactado con IA: verificá»;
- sus **diez estados**, cada uno con una prueba de componente (bUnit) y una captura a 1280, 768 y 390 px: vacío, pensando, redactando (sólo con redacción por partes), respuesta, error, sin permiso, aclaración, IA apagada, consola apagada y conversación no disponible;
- sus **tres superficies**, sobre el mismo elemento y el mismo estado del hilo: lateral desde 992 px, hoja inferior de 561 a 991 px y pantalla completa hasta 560 px, siempre debajo de la barra; su capa es el token `--capa-consola` de la escala de T-N4.4.4, y el menú de sesión queda arriba de ella;
- **teclado, foco y anuncio**: Enter envía y Shift+Enter hace otra línea; al abrir, el foco va al compositor; Escape cierra y el foco vuelve al botón que la abrió; si la consulta falla, el texto vuelve al campo con el foco; lo que llega se anuncia en una región viva con un resumen de una línea;
- **lo que no hace**: no escribe ni borra datos; «Revisar y registrar» abre el alta del panel con los datos que armó el código, y la persona confirma en el asistente del alta; un enlace sale sólo del catálogo de destinos; no guarda texto en el navegador; no lleva registro de lo conversado.

**Temas.** T-N12.9.1 a T-N12.9.5, del capítulo U-N12.9 (guía 6). Usa el cascarón de U-N4.9, los diálogos de U-N4.4 y su escala de capas (T-N4.4.4), y el mapa conversacional de EJ-N12.21 (los ids de destino D-02 a D-06).

**Sin modelo y con modelo.** Las respuestas salen siempre de un guion (`RespuestasFijas`). Lo que cambia es la redacción, según `Consola:Redaccion`: por omisión está apagada; con `guionada`, la redacción por partes la hace un cliente guionado sin red (`ChatGuionado`), que no es IA: devuelve fragmentos escritos de antemano para que se vea el estado «Redactando»; con `modelo`, la hace un `Redactor` sobre el cliente de chat que arma la raíz de IA de EJ-N12.25 (`../EJ-N12.25-Tres-Proveedores/`) con la sección `IA`. Cambian la raíz de composición (`Program.cs`) y una referencia del csproj del panel; la consola no cambia.

## Lo que se suma

Es el panel de EJ-N4.20 más la consola. Contracts y la biblioteca de componentes (`Dialog` y `Wizard`) no se copian: el panel los referencia en `../../01-Clean/EJ-N4.20-ABM-Tramos/src/`. El panel sí se copia, porque la consola entra en su layout; lo que cambia está en `SALIDA.md`, paso 4 (`diff -ru`).

| Se suma o cambia | Dónde |
| --- | --- |
| La consola: sus seis piezas, su estado y sus dos puertos (`IRespondedor` y `Redactor`, sobre `IChatClient`) | `src/EJ-N12.26.Consola/` (biblioteca Razor; no conoce el panel) |
| El catálogo de destinos (D-02 a D-06) y las pantallas que reconoce el chip | `src/EJ-N12.26.Tramos.Panel/Datos/ConsolaDelPanel.cs` |
| La raíz de composición: el guion, la redacción (apagada salvo `Consola:Redaccion=guionada` o `Consola:Redaccion=modelo`) y la conversación por circuito | `Program.cs`, `appsettings.json` (sección `Consola`) |
| La referencia a la raíz de IA de EJ-N12.25 (`EJ-N12.25.Proveedores`, que trae el puerto de EJ-N12.20), para `Consola:Redaccion=modelo` | `EJ-N12.26.Tramos.Panel.csproj` |
| La consola en el layout, con su hoja de estilo | `Components/Layout/MainLayout.razor`, `Components/App.razor`, `_Imports.razor` |
| La barra con su token de capa, y que suba a la capa de menú mientras tiene un menú abierto | `wwwroot/css/panel.css` |
| El alta abierta con los campos puestos (`tramos?alta=1&codigo=…&superficie=…&desde=…&hasta=…`): el destino D-06, que el mapa de EJ-N12.21 dejaba pendiente | `Components/Pages/ListaDeTramos.razor`, `Components/Abm/AbmDeTramos.razor` |
| Las pruebas de componente, una por estado y una por regla | `tests/EJ-N12.26.Consola.Tests/` |
| La corrida en el SDK y la del navegador, con las capturas | `corrida/sdk.sh`, `capturas/navegador.sh`, `capturas/navegador.mjs`, `capturas/*.png`; el foco cuando el control se va: `capturas/navegador-foco.sh`, `capturas/navegador-foco.mjs` y `capturas/navegador-foco-ref.mjs` |
| La corrida con modelo | `corrida/sdk-modelo.sh`, `capturas/navegador-modelo.sh`, `capturas/navegador-modelo.mjs`, `capturas/n12.26-m*.png` |

## La tabla de estados

| Estado | Qué ve la persona | Qué puede hacer | Adónde va el foco | Qué se anuncia | Prueba de componente | Captura |
| --- | --- | --- | --- | --- | --- | --- |
| Vacío | «¿Qué querés saber de los tramos y los bacheos?», el alcance y las sugerencias como tarjetas | elegir una sugerencia o escribir | al compositor, al abrir | nada | `E01_Vacio…` | `n12.26-01-vacio-*.png` |
| Pensando | su pregunta y «Buscando…»; a los 5 s, «Sigue buscando…» | teclear; Enviar queda con `aria-disabled` | se queda en el campo | «Buscando…» y «Sigue buscando…» | `E02_Pensando…` | `n12.26-02-pensando-*.png` |
| Redactando | el borrador, marcado «Borrador, sin verificar» y oculto al lector, con «Detener» arriba | detener | no se mueve | nada de cada fragmento | `E03_Redactando…` | `n12.26-03-redactando-*.png` |
| Respuesta | la tarjeta: texto, destinos, hora y rótulo de origen | ir a un destino, seguir preguntando | no se mueve | el resumen de una línea | `E04_Respuesta…` | `n12.26-04-respuesta-*.png` |
| Error | «No pudimos responder ahora. Tu texto quedó en el campo.», sin destino ni rótulo | volver a enviar | al campo, con el texto repuesto | el mismo texto | `E05_Error…`, `E05b_Error_por_corte_de_espera` | `n12.26-05-error-*.png` |
| Sin permiso | la negativa útil: qué no puede, qué sí y a quién pedir | seguir preguntando | no se mueve | el mismo texto | `E06_Sin_permiso…` | `n12.26-06-sin-permiso-*.png` |
| Aclaración | «¿De qué bache hablás?» y las opciones con rótulos humanos | elegir: la burbuja muestra la elección | no se mueve | «Elegí una opción.» | `E07_Aclaracion…` | `n12.26-07-aclaracion-*.png` |
| IA apagada | la cabecera dice el motivo; las respuestas son fijas; no hay «Detener» | todo lo demás | igual que sin modelo | nada aparte | `E08_IA_apagada…` | `n12.26-08-ia-apagada-*.png` |
| Consola apagada | nada: ni botón ni panel | — | — | — | `E09_Consola_apagada…` | `n12.26-09-consola-apagada-*.png` |
| No disponible | «Esta conversación ya no está disponible.» y «Empezar una nueva» | empezar otra | al compositor, al empezar | el mismo texto | `E10_Conversacion_no_disponible…` | `n12.26-10-no-disponible-*.png` |

## Cómo se corre

Desde esta carpeta, con el SDK que fija `global.json` (10.0.403):

```bash
dotnet test EJ-N12.26-Consola-Panel.slnx            # las pruebas de componente: sin base, sin API, sin modelo

# el panel con la consola, sin modelo (la IA apagada, con su motivo)
dotnet run --project src/EJ-N12.26.Tramos.Panel --urls http://127.0.0.1:5081

# el panel con la redacción guionada (sin red), para ver «Redactando»
Consola__Redaccion=guionada dotnet run --project src/EJ-N12.26.Tramos.Panel --urls http://127.0.0.1:5081

# otro rol, o la consola apagada
Consola__Rol=consulta dotnet run --project src/EJ-N12.26.Tramos.Panel --urls http://127.0.0.1:5081
Consola__Encendida=false dotnet run --project src/EJ-N12.26.Tramos.Panel --urls http://127.0.0.1:5081
```

Con modelo, `Consola__Redaccion=modelo` y la sección `IA` (`IA__Proveedor`, `IA__Endpoint`, `IA__Modelo`), con el servidor Ollama local de EJ-N12.25 levantado: las órdenes están en `SALIDA.md`, «Con modelo».

El panel busca la API de tramos en `Api:BaseUrl` (`http://127.0.0.1:5080/`), como en EJ-N4.20: la consola no la usa, pero la lista de tramos sí. Sin API, la consola funciona igual. Las frases del guion son las sugerencias de cada pantalla y, además: «¿Cómo está el bache?» (aclaración), «¿Cuántos bacheos hay en toda la provincia?» (tarda más que la espera máxima: pensando y después error) y «Retomá la conversación de ayer» (conversación no disponible).

**Resultado esperado**, fallas provocadas y capturas: en `SALIDA.md`.

## Decisiones de este ejemplo

1. **Las respuestas sin modelo son un guion, con datos ILUSTRATIVOS** (las rutas y tramos del conjunto de ejemplo del panel). En la aplicación, cada dato sale de una herramienta de lectura (U-N12.5): el guion sólo deja ver cada estado.
2. **El modelo sólo redacta lo ya calculado.** `Redactor` reescribe una respuesta fija y su texto se valida antes de mostrarse: cada número y cada código que trae tiene que estar en la respuesta fija, y no puede traer marcas ni direcciones. Si no pasa, o si la persona detiene, queda la respuesta fija con su aviso.
3. **«IA apagada» es un modo, no un estado del hilo**: se suma a cualquiera de los otros nueve. Por omisión la redacción está apagada, con el motivo «no hay un modelo configurado.».
4. **El rol es ILUSTRATIVO** (`Consola:Rol`): llega de la identidad cuando el panel tenga ingreso (U-N3.4).
5. **El alta con los campos puestos (D-06)** es un cambio del ABM: lee `alta`, `codigo`, `superficie`, `desde` y `hasta` de la dirección, abre el asistente del alta una sola vez y propone los valores. Nada se guarda hasta «Dar de alta».
6. **La barra sube a la capa de menú mientras tiene un menú abierto** (`.topbar:has(.is-open)`). La barra crea su propio contexto de apilamiento: sin esa regla, el menú de sesión, que vive dentro de ella, queda debajo de la consola (falla provocada en `SALIDA.md`).
7. **La consola mide la barra en el navegador** (`SelectorDeLaBarra=".topbar"`, `consola.js`): se pone debajo de su borde de abajo y vuelve a medir si la barra cambia de tamaño. Con un alto escrito a mano (65 px), la primera corrida la encontró tapando la barra: mide 68,19 px a 1280 y 87,38 px a 390 (`SALIDA.md`, C).
8. **Fuera de este ejemplo:** el historial de conversaciones, el voto, «Copiar», la página propia (expandir al centro) y la región del teclado virtual en un teléfono real. La conversación vive en el servidor, una por circuito, y se pierde al cerrar la pestaña.
