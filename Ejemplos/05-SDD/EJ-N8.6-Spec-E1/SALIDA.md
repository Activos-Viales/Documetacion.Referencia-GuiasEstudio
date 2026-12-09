# SALIDA · EJ-N8.6

**Fecha:** 2026-12-09. **Herramientas:** Spec Kit 1.4.9 (el repo de EJ-N8.5); Claude Code 2.1.310, modelo `claude-opus-5-5`, **sin interfaz interactiva** (`claude -p`). Las dos sesiones corrieron a la vez, cada una sobre su copia del repositorio después de SK-1.

## 1. La frase (versión buena)

**La consigna** (literal):

```text
/speckit-specify Como persona de carga, quiero dar de alta un tramo de una ruta con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar; cada criterio de aceptación tiene que quedar cubierto por una prueba automatizada que se pueda correr (unitaria para las reglas del tramo, y de integración contra PostgreSQL con PostGIS real para lo que se guarda), y la spec tiene que pedir esas pruebas.
```

**La sesión** (salida del agente pasada a texto; resultados recortados a 300 caracteres; rutas relativas al repo):

```text
modelo informado: claude-opus-5-5; modelos usados: claude-opus-5-5; Claude Code 2.1.310; turnos 7; duración 87 s; permiso acceptEdits
[herramienta Bash] ls -a; ls specs 2>/dev/null; cat .specify/extensions.yml 2>/dev/null; cat .specify/init-options.json; cat .specify/memory/constitution.md; ls -R | grep -v node_modules | head -80
  [resultado] . ⏎ .. ⏎ .claude ⏎ Directory.Packages.props ⏎ EJ-N1.11-Esqueleto.slnx ⏎ .git ⏎ .gitignore ⏎ global.json ⏎ .specify ⏎ src ⏎ tests ⏎ { ⏎   "ai": "claude", ⏎   "ai_skills": true, ⏎   "allow_symlinks": false, ⏎   "feature_numbering": "sequential", ⏎   "here": true, ⏎   "integration": "claude", ⏎   "scri…
[herramienta Bash] .specify/scripts/bash/resolve-template.sh spec-template --json | python3 -c 'import json,sys;print(json.load(sys.stdin)["TEMPLATE_CONTENT"])'; ls tests/*; cat src/*/Capa.cs | head -30
  [resultado ERROR] This Bash command contains multiple operations. The following part requires approval: python3 -c 'import json,sys;print(json.load(sys.stdin)["TEMPLATE_CONTENT"])'; ls tests/*; cat src/*/Capa.cs
[herramienta Bash] .specify/scripts/bash/resolve-template.sh spec-template --json
  [resultado] {"TEMPLATE_NAME":"spec-template","TEMPLATE_CONTENT":"# Feature Specification: [FEATURE NAME]\n\n**Feature Branch**: `[###-feature-name]`\n\n**Created**: [DATE]\n\n**Status**: Draft\n\n**Input**: User description: \"$ARGUMENTS\"\n\n## User Scenarios & Testing *(mandatory)*\n\n<!--\n  IMPORTANT: User …
[herramienta Bash] mkdir -p specs/001-alta-tramo/checklists && printf '{\n  "feature_directory": "specs/001-alta-tramo"\n}\n' > .specify/feature.json
  [resultado] (Bash completed with no output)
[herramienta Write] specs/001-alta-tramo/spec.md
  [resultado] File created successfully at: specs/001-alta-tramo/spec.md (file state is current in your context — no need to Read it back)
[agente] Ya escribí la spec y ahora genero el checklist de calidad para validarla.
[herramienta Write] specs/001-alta-tramo/checklists/requirements.md
  [resultado] File created successfully at: specs/001-alta-tramo/checklists/requirements.md (file state is current in your context — no need to Read it back)
[agente] Escribí la especificación del alta de tramo. El checklist de calidad pasa completo en la primera revisión y no quedaron preguntas sin resolver. No hice commit.

- **Spec:** `specs/001-alta-tramo/spec.md`
- **Checklist:** `specs/001-alta-tramo/checklists/requirements.md`
- `.specify/feature.json` apunta a `specs/001-alta-tramo`. No existe `.specify/extensions.yml`, así que no había hooks que correr ni se creó una rama.

**Qué contiene la spec**
- **Tres historias:**
  - **P1:** alta de un tramo válido.
  - **P1:** rechazo de un tramo inválido.
  - **P2:** consulta por código y por ruta.
- **20 criterios** «dado, cuando, entonces», numerados `CA-1.1` a `CA-3.4`. Cada uno indica qué tipo de prueba lo cubre: **[U]** unitaria o **[I]** de integración.
- **Las pruebas que pediste** están en FR-013 a FR-016:
  - cada criterio tiene al menos una prueba que se corre con un solo comando y que nombra el criterio que cubre;
  - las reglas del tramo se prueban con pruebas unitarias, sin base de datos;
  - todo lo que se guarda se prueba contra PostgreSQL con PostGIS real, sin base en memoria ni sustitutos;
  - si una prueba falla, el cambio no se integra.
- **Constitución:** la fecha y el autor de cada alta los pone el sistema (principio VII) y no los que mande quien carga.

**Decisiones que tomé por mi cuenta** (conviene revisarlas con `/speckit-clarify` si el negocio piensa distinto):
- **Superposición:** dos tramos de la misma ruta no pueden superponerse. Que uno termine justo donde empieza el otro sí está permitido.
- **Código:**
  - es único en toda la red, sin distinguir mayúsculas;
  - tiene hasta 20 caracteres entre letras, dígitos y guion;
  - se guarda sin espacios alrededor y en mayúsculas.
- **Ruta:** se escribe junto con el tramo (por ejemplo, `RN 3`). No hay una lista de rutas cargada aparte.
- **Superficies:** asfalto, hormigón, adoquín, ripio y tierra.
- **Progresivas:** en kilómetros, con tres decimales (precisión de metro).
- **Fuera de alcance:** el trazado del tramo, la modificación y la baja.

**Única excepción a la regla de no nombrar tecnología:** FR-015 menciona PostgreSQL con PostGIS porque lo pediste vos y la constitución lo fija. Lo dejé anotado en el checklist.

**Siguiente paso:** `/speckit-clarify` si querés confirmar esas decisiones, o directamente `/speckit-plan`.
```

## 2. El pedido suelto (versión mala)

**La consigna** (literal):

```text
/speckit-specify Agregá el alta de tramos.
```

**La sesión:**

```text
modelo informado: claude-opus-5-5; modelos usados: claude-opus-5-5; Claude Code 2.1.310; turnos 8; duración 77 s; permiso acceptEdits
[herramienta Bash] ls -la; cat .specify/extensions.yml 2>&1; cat .specify/init-options.json; ls specs 2>&1; cat .specify/memory/constitution.md; git ls-files | grep -v '^.specify\|^.claude' | head -50
  [resultado] total 88 ⏎ drwxr-xr-x   7 usuario usuario  4096 dic  9 15:37 . ⏎ drwx------ 247 usuario usuario 36864 dic  9 15:40 .. ⏎ drwxr-xr-x   3 usuario usuario  4096 dic  9 15:37 .claude ⏎ -rw-rw-r--   1 usuario usuario 11436 dic  9 15:37 Directory.Packages.props ⏎ -rw-r--r--   1 usuario usuario  1…
[herramienta Bash] cat src/*/Capa.cs src/EJ-N1.11.Tramos.WebAPI/Program.cs src/EJ-N1.11.Tramos.Panel/Components/Pages/Home.razor; grep -i -r "tramo" --include=*.cs --include=*.razor --include=*.md . | grep -v '^./.specify\|^./.claude' | head -30; git log --format='%B' -3; .specify/scripts/bash/resolve-template.sh spec-template --json | head -c 300
  [resultado] namespace Tramos.Application; ⏎  ⏎ /// <summary> ⏎ /// Marca de la capa. No es lógica del caso: sirve para ver, al compilar, qué capas alcanza ⏎ /// cada proyecto por sus referencias. ⏎ /// </summary> ⏎ public static class Capa ⏎ { ⏎     public const string Nombre = "Application"; ⏎ } ⏎ namespace Tr…
[herramienta Bash] mkdir -p specs/001-alta-tramos/checklists && .specify/scripts/bash/resolve-template.sh spec-template --json | python3 -c 'import json,sys; c=json.load(sys.stdin)["TEMPLATE_CONTENT"]; open("specs/001-alta-tramos/spec.md","w").write(c); print(c)' && printf '{\n  "feature_directory": "specs/001-alta-tramos"\n}\n' > .specify/feature.json
  [resultado ERROR] This Bash command contains multiple operations. The following part requires approval: python3 -c 'import json,sys; c=json.load(sys.stdin)["TEMPLATE_CONTENT"]; open("specs/001-alta-tramos/spec.md","w").write(c); print(c)' && printf '{\n "feature_directory": "specs/001-alta-tramos"\n}\n'
[herramienta Bash] mkdir -p specs/001-alta-tramos/checklists && .specify/scripts/bash/resolve-template.sh spec-template --json | jq -r .TEMPLATE_CONTENT
  [resultado] # Feature Specification: [FEATURE NAME] ⏎  ⏎ **Feature Branch**: `[###-feature-name]` ⏎  ⏎ **Created**: [DATE] ⏎  ⏎ **Status**: Draft ⏎  ⏎ **Input**: User description: "$ARGUMENTS" ⏎  ⏎ ## User Scenarios & Testing *(mandatory)* ⏎  ⏎ <!-- ⏎   IMPORTANT: User stories should be PRIORITIZED as user jour…
[herramienta Write] specs/001-alta-tramos/spec.md
  [resultado] File created successfully at: specs/001-alta-tramos/spec.md (file state is current in your context — no need to Read it back)
[agente] Creé la especificación y quedan dos preguntas abiertas. Ahora guardo el archivo de checklist y `feature.json`.
[herramienta Write] .specify/feature.json
  [resultado] File created successfully at: .specify/feature.json (file state is current in your context — no need to Read it back)
[herramienta Write] specs/001-alta-tramos/checklists/requirements.md
  [resultado] File created successfully at: specs/001-alta-tramos/checklists/requirements.md (file state is current in your context — no need to Read it back)
[agente] Escribí la especificación del alta de tramos en `specs/001-alta-tramos/spec.md`, pero todavía no está lista para planificar: quedan dos preguntas abiertas que necesito que respondas.

**Qué cubre la especificación** (las historias están en formato «dado, cuando, entonces», como pide la constitución):
- **Historia 1 (P1): registrar un tramo.** Se hace por la API. La fecha y el autor los pone siempre el servidor; si quien carga informa otros, se ignoran.
- **Historia 2 (P1): rechazar un tramo inválido.** Se rechazan el código repetido, las progresivas incoherentes o negativas, un trazado que no sea una línea válida y la falta de datos obligatorios. Cada rechazo dice qué dato falló y por qué, y no queda ningún registro.
- **Historia 3 (P2): alta desde el panel.** Recién después de que el alta funcione por la API.

El repositorio todavía no define qué datos tiene un tramo, así que los propuse yo y los anoté como supuestos en la especificación:
- **Obligatorios:** código único, ruta, progresiva inicial y final en km, y trazado como una línea en latitud y longitud.
- **Opcionales:** denominación y observaciones.
- **Fuera de alcance:** consultar, modificar y dar de baja tramos, y dibujar el trazado sobre un mapa.

Revisalos y corregí lo que no corresponda.

**Checklist** (`specs/001-alta-tramos/checklists/requirements.md`): cumple todos los puntos menos uno, porque quedan las dos preguntas sin responder.

---

## Pregunta 1: Tramos superpuestos en una misma ruta

**Contexto**: Historia 2, escenario 5 (y FR-006): «Dado un tramo ya registrado en la ruta `RN-3` entre las progresivas 10,000 y 20,000, cuando se intenta registrar otro tramo de la ruta `RN-3` entre 15,000 y 25,000…»

**Qué necesito saber**: ¿qué hace el sistema si el tramo nuevo se superpone con otro de la misma ruta?

| Opción | Respuesta | Qué implica |
|--------|-----------|-------------|
| A | Se rechaza el alta | Una ruta queda dividida en tramos sin superposición; es la opción que propongo. Necesita una prueba de integración con dos altas simultáneas. |
| B | Se acepta con una advertencia | Es más flexible, pero pueden quedar tramos duplicados en el inventario. |
| C | Se acepta sin control | Es lo más simple, pero los tramos pueden contarse dos veces en los informes. |
| Custom | Otra regla (por ejemplo, permitir que se toquen en los extremos y rechazar el resto) | Describila. |

## Pregunta 2: Quién puede dar de alta tramos

**Contexto**: FR-010: «Sólo DEBEN poder dar de alta tramos [¿cualquier usuario autenticado o sólo quienes tengan un permiso específico?]»

**Qué necesito saber**: ¿qué permiso hace falta para dar un alta?

| Opción | Respuesta | Qué implica |
|--------|-----------|-------------|
| A | Cualquier usuario autenticado | Es lo más simple; la autoría igual queda registrada. |
| B | Sólo quien tenga un permiso de edición del inventario | Hay que definir ese permiso y cómo se asigna. |
| C | Por ahora cualquier usuario autenticado; los permisos se ven en otra funcionalidad | Esta funcionalidad no se demora, pero queda pendiente explícita la restricción de permisos. |
| Custom | Otra regla | Describila. |

**Tu elección**: respondé, por ejemplo, «P1: A, P2: C». Con eso actualizo la especificación y el checklist. Después el siguiente paso es `/speckit-plan`, o `/speckit-clarify` si querés revisar algo más antes.
```

## 3. Lado a lado

Medido sobre los dos `spec.md` con `wc -c` y `grep -c`:

| | Frase con las pruebas | Pedido suelto |
| --- | --- | --- |
| Tamaño | 14.206 bytes | 10.022 bytes |
| Escenarios «dado, cuando, entonces» | 20, numerados `CA-1.1` a `CA-3.4`, cada uno marcado `[U]` (unitaria) o `[I]` (integración) | 11 |
| Requisitos `FR-…` | 16 | 13 |
| Líneas que dicen «prueba» | 15 | 2 |
| Requisitos de pruebas | FR-013 a FR-016 | ninguno |
| PostGIS | nombrado (FR-015) | no aparece |
| `[NEEDS CLARIFICATION]` | 0 | 3 |
| Historias | P1 alta válida, P1 rechazo de un tramo inválido, P2 consulta | P1 registrar, P1 rechazar, P2 alta desde el panel |

**Lo que se ve:**
- Las pruebas aparecen porque la frase las pidió. Con el pedido suelto, la spec no pide ninguna.
- Con el pedido suelto, el agente inventó los datos del tramo (un trazado como línea, denominación, observaciones) y dejó preguntas abiertas.
- Con la frase, el agente tampoco preguntó: completó como «decisiones que tomé por mi cuenta» el formato del código (hasta 20 caracteres), la ruta como texto libre (`RN 3`), cinco superficies (asfalto, hormigón, adoquín, ripio y tierra) y la prohibición de superponer tramos. Ninguna de esas cuatro coincide con la hoja de requisitos del caso, y la lista de control de la spec dio todo aprobado igual. Se corrigen en EJ-N8.7.
- Ninguna de las dos sesiones creó una rama: no hay `.specify/extensions.yml`, y en Spec Kit 1.4.9 la rama la crea el gancho `before_specify` de la extensión `git` («Branch creation is handled by the `before_specify` hook (git extension)», `.claude/skills/speckit-specify/SKILL.md:282`). La carpeta `specs/001-…` la crea el comando igual.
