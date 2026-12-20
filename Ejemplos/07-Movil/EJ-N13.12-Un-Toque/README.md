# EJ-N13.12 · Un toque crea el hallazgo, y la alerta

**Qué demuestra.** Una sola pantalla, sin mapa ni formulario: cada botón crea un hallazgo ya clasificado, con su fecha y hora. Sin señal, el hallazgo queda en el outbox del teléfono y sale solo cuando vuelve. Hay unos segundos para deshacer antes de que llegue al outbox, y la lista del día muestra lo hecho. La casilla «Avisar a planeamiento» marca el hallazgo (`alertaPlaneamiento`): el aviso lo da el servidor en cuanto lo recibe, no el teléfono sin red. El cuerpo que arma el contenido se manda después al receptor de EJ-N13.14: 201 la primera vez, 200 «repetido» la segunda, con el autor del token.

**Temas.** T-N13.8.1 (un toque) y T-N13.8.2 (la alerta), del capítulo U-N13.8. Usa EJ-N13.11 (la app generada con la plantilla de UICascaron) y EJ-N13.14 (el receptor).

**De dónde sale.** De la plantilla `uicascaron-app` de UICascaron `v0.5.3` (https://github.com/UICascaron-Framework/UICascaron, commit `48fd43b`) y de su puente simulado, `Demo/src/UICascaron.Content/Testing/puente-simulado.js`. La plantilla no trae el simulador: se toma del clon. Este ejemplo suma dos archivos a la app generada:
- `src/Hallazgo.razor`: la pantalla, en `src/GuiaMovil.Content/Pages/`. Llama a `BridgeClient.EjecutarAccionAsync("hallazgos.alta", …)` (`acciones.ejecutar`).
- `src/AccionesDeLaApp.cs`: reemplaza el de `src/GuiaMovil.Shell/Hosting/`. Declara `hallazgos.alta` como `Encolable`.

Las pruebas, en `tests/`: `correr.sh` publica el contenido, corre `recorrido.mjs` en Chromium y manda el cuerpo al receptor. El simulador de la etiqueta trae sólo las acciones de su demo: `recorrido.mjs` le suma `hallazgos.alta` como encolable, igual que la declara `src/AccionesDeLaApp.cs`.

**Precondiciones.** Docker. El clon de UICascaron en `v0.5.3` y la app de EJ-N13.11 (`GuiaMovil`, generada con `UICascaron.Templates@0.5.3`), una al lado de la otra.

**Cómo se corre** (desde la raíz de este repositorio):

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git ../UICascaron && git -C ../UICascaron checkout -q v0.5.3
mkdir -p ../lector && cd ../lector
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.3
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd -
Ejemplos/07-Movil/EJ-N13.12-Un-Toque/tests/correr.sh ../UICascaron ../lector/GuiaMovil
```

`dotnet new install` baja la plantilla de GitHub Packages, que pide un token también para paquetes públicos (`wiki/Instalar-los-paquetes.md` de UICascaron en `v0.5.3`, §1; la guía 7, T-N13.1.2, parte 4). Ese camino queda SIN VERIFICAR: la corrida usó un feed local, armado con `Demo/scripts/paquetes.sh salida/feed` y pasado con `--add-source` (`SALIDA.md`, §3 y §4).

**Resultado esperado.** El contenido se publica sin errores. El recorrido imprime 10 comprobaciones y deja tres capturas (412 × 915) en `salida-navegador/resultado/` de la app, con el cuerpo en `cuerpo.json`. El receptor responde `201 Created` «nuevo», luego `200 OK` «repetido» con la misma hora, y `GET /envios` lista un solo registro, de `agente.norte`.

Con `v0.5.3`, 10 comprobaciones y 0 fallas. El contenido manda `ubicacion = null`, porque la ubicación es A CONSTRUIR, y el sobre llega sin `ubicacion`: el contrato omite las propiedades nulas (`Demo/src/UICascaron.Core/Contracts/JsonDelContrato.cs`, L20, `JsonIgnoreCondition.WhenWritingNull`). La comprobación espera eso: que `ubicacion` no esté. Lo que falta se lee como «sin dato». Está en `SALIDA.md`, §5.

**Qué no prueba.** El cascarón real, el WebView de Android ni el salto del outbox del teléfono a la API: el simulador vacía el outbox sin mandar nada, y el cuerpo va al receptor por `curl`. La ubicación no está en el catálogo de la `v0.5.3` (A CONSTRUIR). El ejemplo integrador de UICascaron, EJ-N13.15, todavía no existe.

**Datos.** Clasificaciones y cuenta inventadas. ILUSTRATIVOS.

**Salida:** `SALIDA.md`. Capturas: `capturas/`.
