# EJ-N12.15 · Pruebas y evaluación: las tres capas (ejemplo existente)

**Qué demuestra.** Las tres capas de prueba sobre lo que produjo otro ejemplo de la guía de la capa de IA, el de RAG con citas: el cableado con un cliente guionado; tres evaluadores deterministas, sin modelo (cita válida, afirmación central y valor fuera de catálogo), y el juez por modelo, después (`README.md` del ejemplo, L9-L15). Usa el caso de esa guía, Movilidad Urbana, no el vial.

**Tema.** T-N12.6.2 (cliente guionado y contrato), en el capítulo de U-N12.6; T-N12.6.3 y T-N12.6.4 lo citan.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión. Esta carpeta sólo trae este `README.md` y la salida capturada (`SALIDA.md`).
- Repositorio: https://github.com/hdcm-dev/Lab-Documentos
- Revisión: `19fa5b9b4edd788e3c94485f5fa160e2df16af5d` (2026-11-27). El último cambio de la carpeta del ejemplo es `acfb9bd` (2026-11-02).
- Carpeta: `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/15-Pruebas-Y-Evaluacion/`, con su `README.md` y `Pruebas/CableadoTests.cs`; el cliente guionado común está en `Examples/_Comun/MovilidadUrbana.Asistente.Comun/Pruebas/GuionChatClient.cs`.
- Versiones: las de `Examples/Directory.Packages.props`, entre ellas `Microsoft.Extensions.AI` 10.11.0 y `Microsoft.Extensions.AI.Evaluation` 10.11.0.

**Precondiciones.** Git y Docker, con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. Para el juez, además, un servidor Ollama local.

**Cómo se corre sin modelo.** Desde `Examples/`, con el repositorio en esa revisión. Es la orden del README del ejemplo con el SDK fijado: el README dice `sdk:10.0`, sin parche.

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
git -C Lab-Documentos checkout 19fa5b9
cd Lab-Documentos/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples
docker run --rm -u "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/src -w /src/15-Pruebas-Y-Evaluacion \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet test --filter "Category!=LLM"
```

**Resultado esperado sin modelo.** Las pruebas de cableado pasan: 37 de 37 en la corrida de `SALIDA.md`. Son garantías del código y no dicen nada del juez. `Pruebas/ConModeloTests.cs` (`[Category("LLM")]`) queda afuera por el filtro.

**Lo que no se corrió.** Ni `--fake --verificar` ni la corrida con modelo. Lo que el README del ejemplo registra contra el juez (corrida del 2026-10-29, `qwen3.5:4b`: «no medido», 41/52 salidas interpretables contra un mínimo de 45/52) no se volvió a medir.
