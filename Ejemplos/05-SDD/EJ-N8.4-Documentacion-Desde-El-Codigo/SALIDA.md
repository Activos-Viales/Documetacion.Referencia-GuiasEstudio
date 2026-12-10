# EJ-N8.4 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, 20:31 (hora de Argentina).
- **Herramienta:** `git` 2.47.3, con un clon nuevo del repositorio público, sin credenciales. El `HEAD` del clon era `ed622b1`; la orden lista la revisión `4510b22`, no el `HEAD`, así que la salida no cambia con los commits que vengan después.
- **Las órdenes:**

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
git -C Lab-Documentos ls-tree -r --name-only 4510b22 -- Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo
```

## La salida (código de salida 0)

```text
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/README.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/contracts/openapi.json
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/_requisitos.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/ayuda/alta-de-localidad.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/fichas/RN-LOC-01.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/fichas/RN-LOC-02.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/tecnica/arquitectura.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/tecnica/compilar-y-primer-pedido.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/source.lock
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/verificar.sh
```

Son diez archivos. Ninguno es una spec: `git ls-tree … | grep -ci spec` da 0.

## Las citas del capítulo, en la misma revisión

Con `git grep -n -F '<texto>' 4510b22 -- <carpeta>`:

| Texto | Dónde está |
| --- | --- |
| «ficha propia, sin SDD» | `README.md`, líneas 57 y 58 (las dos fichas, `RN-LOC-01` y `RN-LOC-02`) |
| `ruta#Símbolo@SHA` | `README.md`, línea 39 (la definición de «Ancla») |
| «El caso real: RN-LOC-01 y el 60/80» | `README.md`, línea 372 (título de la sección 7) |
| «Entre 3 y 60 caracteres» | `README.md`, línea 374, y `docs/ayuda/alta-de-localidad.md`, líneas 50 y 55 |
| «dice lo que el código hace y deja la decisión a una persona» | `README.md`, línea 376 |

`source.lock` fija el código documentado por su SHA: `repo: https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git` y `sha: 8fb4c3a8b1cc629027f456c7c3ce19e041164c06`.
