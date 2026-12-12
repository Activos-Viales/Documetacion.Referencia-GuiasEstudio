# EJ-N12.10 · El escalón aplicado: workflow y contraejemplo (ejemplo existente)

**Qué demuestra.** El criterio de salto por el lado de arriba. La encuesta de tres pasos del caso de la guía de la capa de IA (Movilidad Urbana, no el caso vial) escrita dos veces, como función y como workflow, con las mismas entradas: las dos dan lo mismo, y el workflow «no pierde por roto, sino porque **no compra nada** que este caso necesite» (`README.md` del ejemplo, L18). No usa modelo.

**Tema.** T-N12.5.2 (caso de uso como herramienta), en el capítulo de U-N12.5. El contraste entre workflow y agente es de U-N11.2, en la guía 4.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión. Esta carpeta sólo trae este `README.md` y la salida capturada (`SALIDA.md`).
- Repositorio: https://github.com/hdcm-dev/Lab-Documentos
- Revisión: `19fa5b9b4edd788e3c94485f5fa160e2df16af5d` (2026-11-27). El último cambio de la carpeta del ejemplo y de `Examples/_Comun/` es `acfb9bd` (2026-11-02).
- Carpeta: `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/10-Workflow-Y-Contraejemplo/`, con su `README.md`, `Application/` y `Pruebas/WorkflowYFuncionTests.cs`.

**Precondiciones.** Git y Docker, con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. No hace falta servidor de modelos: su `ejemplo.json` dice «recurso: ninguno».

**Cómo se corre.** Desde la carpeta de la guía de la capa de IA, con el repositorio en esa revisión:

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
git -C Lab-Documentos checkout 19fa5b9
cd Lab-Documentos/Guides/IA/Dot-Net-Integration-AI-Layer-Guide
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/guia -w /guia/Examples/10-Workflow-Y-Contraejemplo \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM" --logger "console;verbosity=normal"
```

**Resultado esperado.** Las pruebas sin modelo pasan: 11 de 11 en la corrida de `SALIDA.md`. El README del ejemplo no da un número de pruebas.

**Lo que no se corrió.** `dotnet run -- --fake --verificar`, la orden de su `ejemplo.json`.
