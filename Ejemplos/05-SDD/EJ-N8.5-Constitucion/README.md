# EJ-N8.5 · Spec Kit fijado, `specify init` y la constitución del caso vial

**Temas:** T-N8.2.1 (la constitución, SK-1); lo cita T-N8.0.5 (preparar el repo, SK-0). Guía 5, «SDD (Spec Kit)».

**Qué muestra.** Los dos pasos que se hacen una vez por proyecto:
1. **SK-0.** Spec Kit 1.4.9, instalado con la versión fijada, prepara un repositorio que ya tiene código: el esqueleto de seis capas de la guía 1 (EJ-N1.11). Deja `.specify/` (21 archivos) y las 9 skills de Claude Code en `.claude/skills/`.
2. **SK-1.** El agente escribe `.specify/memory/constitution.md` con `/speckit-constitution`, a partir de los principios del sistema vial: código abierto, .NET 10, arquitectura limpia, regla → API → pantalla, PostgreSQL con PostGIS, pruebas unitarias y de integración contra PostGIS real, fecha y autor, historias «dado, cuando, entonces» y la definición de terminado.

**Qué hay en la carpeta.** El repositorio de trabajo tal como quedó después de SK-1, sin `.git`:
- `src/` y `tests/`, `EJ-N1.11-Esqueleto.slnx`, `global.json` y `Directory.Packages.props`: el esqueleto de partida, sin cambios;
- `.specify/` y `.claude/skills/`: lo que dejó `specify init`;
- `.specify/memory/constitution.md`: la constitución que escribió el agente.

**Cómo se reproduce** (necesitás Python 3.11 o más, git, `uv` y Claude Code):

```bash
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.9
specify version
cd mi-repo            # un repositorio git con el esqueleto EJ-N1.11
specify init --here --force --integration claude --script sh
claude                # y adentro: /speckit-constitution <los principios>
```

Los principios que se le pasaron al agente están, literales, en `SALIDA.md`. Los datos del caso son ILUSTRATIVOS.

**Lo que sigue:** EJ-N8.6 escribe la spec del alta de tramo sobre este mismo repositorio.

Spec Kit es de GitHub, con licencia MIT («Copyright GitHub, Inc.»): los archivos de `.specify/` y `.claude/skills/` son suyos, en la etiqueta `v1.4.9`.
