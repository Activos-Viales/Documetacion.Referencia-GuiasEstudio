# EJ-N4.6 · Un asistente de pasos que ya existe: la encuesta del laboratorio Lab-E2E.WebBlazor

**Qué demuestra.** Un acto divisible (una encuesta de tres pasos) resuelto con un componente asistente, `Wizard`, y un paso por `WizardStep`. Lo cargado vive en un solo modelo de la página, que comparten los tres pasos. El paso vigente está en la dirección (`/encuesta/{Paso:int}`), pero la página no deja saltar pasos: si la dirección pide el 3 sin haber pasado por el 1, muestra el 1.

**Tema.** T-N4.4.1 (asistente de pasos), en el capítulo de U-N4.4.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión.
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `1f02f402054f8b256489e875e10879852dcfc16d` (`HEAD` de `main` el 2026-12-09). El último commit que tocó la página es `946d0232b69766109ea5ab3b5888d243a64377c3` (2026-09-18).
- Archivos: `src/MovilidadUrbana.Web/Components/Pages/Encuesta.razor` (el uso, `Wizard` en la línea 29) y `Encuesta.razor.cs` (la regla «no saltar pasos», `OnParametersSet`); el componente, en `src/MovilidadUrbana.Web/Components/Shared/Wizard.razor` y `WizardStep.razor`.

**Qué estilo tiene.** El del laboratorio (clases `mq-…`), no el sistema de diseño del panel. Se usa como ejemplo del concepto; los componentes que comparte el panel están en EJ-N4.13.

**Cómo se corre** (`SALIDA.md` tiene las órdenes y la salida completa):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
docker run --rm -it -p 5090:5090 -v "$PWD":/lab -w /lab/src/MovilidadUrbana.Web \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  dotnet run --urls http://0.0.0.0:5090
# en el navegador: http://localhost:5090/encuesta
```

Las pruebas de punta a punta del laboratorio recorren la encuesta en un navegador (`tests/MovilidadUrbana.E2ETests/EncuestaTests.cs`, con Playwright). Este ejemplo no las corre: muestra la primera respuesta del servidor (el HTML prerenderizado) para cada dirección.
