# Corridas de ejemplos de Lab-Documentos (guía 4)

**Qué es.** Las salidas de tres ejemplos existentes que presenta la guía 4 y que no son de este repositorio. El código está en el repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), en `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/`, revisión `19fa5b9` (`19fa5b9b4edd788e3c94485f5fa160e2df16af5d`). Aquí no se copia: sólo se guarda lo que imprimió cada uno corrido con la orden que da la guía.

| Carpeta | Ejemplo de Lab-Documentos | Lo presenta |
| --- | --- | --- |
| `EJ-N12.8/` | `08-Primera-Herramienta-Solo-Lectura/` | U-N11.1, T-N11.1.2 |
| `EJ-N12.11/` | `11-Agente-Con-Aprobacion/` | U-N11.2, T-N11.2.1 |
| `EJ-N12.12/` | `12-Uno-O-Varios-Agentes/` | U-N11.2, T-N11.2.3 |

**Cómo se corrió.** Las tres sin modelo, con `--fake` (un cliente guionado contesta en lugar del modelo), con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, el 2026-12-09. Las órdenes y las salidas completas están en el `SALIDA.md` de cada carpeta.

**Lo que no está.** La corrida contra un modelo. La registra cada ejemplo en su `ejemplo.json` («estado», 2026-10-29), y no se repitió.
