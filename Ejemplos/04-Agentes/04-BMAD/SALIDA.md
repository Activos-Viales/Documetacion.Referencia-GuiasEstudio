# EJ-N11.13 · Salida

Sin `git`, la instalación falla: la CLI `skills` no puede clonar el repositorio del método y no se instala nada. Con `git`, `bmad-method` 7.2.1 instala los módulos Core Tools y Method, fijados en la etiqueta `v7.2.1`: 26 skills en `.claude/skills/` y un `skills-lock.json` con el commit `5b9138e610fb5f9d16e302b4be3f5f031f440864`. No se usó ningún modelo ni se abrió ninguna sesión con un agente.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 10:50 (hora de Argentina). El contenedor imprime la hora en UTC (13:50).
- **Imagen:** `node:26.14.0-slim`, `node@sha256:0266f6c9d930c7e62881a56f737231ea23fc02b0e96703da0784a09032f71389`; Node 26.14.0, npm 11.21.3, Debian 13.8. Docker 29.10.1.
- **Paquetes:** `bmad-method` 7.2.1 y, como su dependencia, `skills` 1.9.1 (npm, con `npx`); `git` 1:2.47.3-0+deb13u1 (Debian, con `apt-get`, dentro del contenedor).
- **Proyecto:** una copia de `../00-Comun/` en `/tmp/asistente-inspeccion`, dentro del contenedor.
- **Cómo:** las órdenes de abajo, una tras otra, dentro del contenedor, como root (para `apt-get`) y con `HOME=/tmp`. Además de `--no-telemetry`, el contenedor tenía `DO_NOT_TRACK=1`. La orden para reproducirlo está en el README, «Cómo se corre».

## Resultado

| Qué | Resultado |
| --- | --- |
| La instalación sin `git` (falla provocada) | Sale con 1: «Failed to clone https://github.com/bmad-code-org/BMAD-METHOD.git: Error: spawn git ENOENT», dos veces, una por módulo. No queda ningún `SKILL.md` |
| La instalación con `git` 2.47.3 | Sale con 0. «BMad is installed»: Core Tools y Method, para Claude Code |
| `.claude/skills/` | 26 carpetas con `SKILL.md`: 24 skills y los registros `bmod-core-tools` y `bmod-method` |
| `skills-lock.json` | 26 entradas, todas de `bmad-code-org/BMAD-METHOD`, `ref` `v7.2.1`, commit `5b9138e…` |
| `npx bmad-method@7.2.1 status` | Sale con 1: «limited check — uv is not installed»; cuenta 26 skills instaladas |
| Aviso de `uv` | El instalador avisa que no encuentra `uv` y sigue: «BMad skills still install fine» |

## Salida completa

Lo que imprimió cada orden. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin. Se quitaron las secuencias de control de la terminal (colores y cursor); el logotipo en letras grandes y el indicador que gira se reemplazaron por una línea entre corchetes. La salida de `apt-get update` no se muestra: sólo su código de salida.

````text
2026-12-09T13:50:33+00:00
$ node --version
v26.14.0
[rc=0]

$ npm --version
11.21.3
[rc=0]

$ command -v git || echo "git: no está en la imagen"
git: no está en la imagen
[rc=0]

$ cat /etc/debian_version
13.8
[rc=0]

== Proyecto: una copia de 00-Comun en /tmp/asistente-inspeccion
$ ls
ENUNCIADO.md
README.md
SALIDA.md
datos
falla
referencia
verificar.py
[rc=0]

$ npx --yes bmad-method@7.2.1 --version
7.2.1
npm notice
npm notice New major version of npm available! 11.21.3 -> 12.2.3
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
[rc=0]

$ npx --yes bmad-method@7.2.1 --list-tools | head -n 15
aider-desk       AiderDesk           .aider-desk/skills
amp              Amp                 .agents/skills
antigravity      Antigravity         .agents/skills
antigravity-cli  Antigravity CLI     .agents/skills
astrbot          AstrBot             data/skills
autohand-code    Autohand Code CLI   .autohand/skills
augment          Augment             .augment/skills
bob              IBM Bob             .bob/skills
claude-code      Claude Code         .claude/skills
openclaw         OpenClaw            skills
cline            Cline               .agents/skills
codearts-agent   CodeArts Agent      .codeartsdoer/skills
codebuddy        CodeBuddy           .codebuddy/skills
codemaker        Codemaker           .codemaker/skills
codestudio       Code Studio         .codestudio/skills
[rc=0]

== Falla provocada: la instalación sin git en la máquina
$ npx --yes bmad-method@7.2.1 install -d . -m core-tools#v7.2.1,method#v7.2.1 -t claude-code -y --no-telemetry
╭────────────────────────────────────────────────────────────────────────────╮
│                                                                            │
[logotipo en letras grandes, omitido]
│                                                                            │
│  BMad Agent as Chief of Staff · Fully scale-adaptive facilitation engine   │
│  Expert AI agents that facilitate the best in you and your team.           │
│  Crafted modules for AI SDLC, strategy, creative, and building dreams.     │
│                                                                            │
│  Free & open source · Docs: https://docs.bmad-method.org · © BMad Code     │
│                                                                            │
╰────────────────────────────────────────────────────────────────────────────╯
┌   BMad Installer V7
│
▲  uv was not found on your PATH — continuing anyway.
│  BMad skills still install fine, though setup and helper scripts work
│  best with uv (without it, you'll have a more manual experience).
│  Install uv anytime (or ask your coding agent to install it):
│  curl -LsSf https://astral.sh/uv/install.sh | sh
│  More ways: https://docs.astral.sh/uv/getting-started/installation/
│
│  [indicador que gira: Installing BMad Core Tools → Installing BMad Method]
■  Failed to install : Failed to clone repository
│  Failed to clone https://github.com/bmad-code-org/BMAD-METHOD.git: Error: spawn git ENOENT
│      at ChildProcess._handle.onexit (node:internal/child_process:316:19)
│      at onErrorNT (node:internal/child_process:554:16)
│      at process.processTicksAndRejections (node:internal/process/task_queues:90:21)
│  Failed to install : Failed to clone repository
│  Failed to clone https://github.com/bmad-code-org/BMAD-METHOD.git: Error: spawn git ENOENT
│      at ChildProcess._handle.onexit (node:internal/child_process:316:19)
│      at onErrorNT (node:internal/child_process:554:16)
│      at process.processTicksAndRejections (node:internal/process/task_queues:90:21)
└

[rc=1]

$ find . -name SKILL.md | wc -l
0
[rc=0]

== Con git
$ apt-get update && apt-cache policy git
[apt-get update rc=0]
git:
  Installed: (none)
  Candidate: 1:2.47.3-0+deb13u1
  Version table:
     1:2.47.3-0+deb13u1 500
        500 http://deb.debian.org/debian trixie/main amd64 Packages

$ apt-get install -y --no-install-recommends git=1:2.47.3-0+deb13u1 ca-certificates >/tmp/apt-install.log 2>&1; tail -n 3 /tmp/apt-install.log
0 added, 0 removed; done.
Running hooks in /etc/ca-certificates/update.d...
done.
[rc=0]

$ git --version
git version 2.47.3
[rc=0]

$ npx --yes bmad-method@7.2.1 install -d . -m core-tools#v7.2.1,method#v7.2.1 -t claude-code -y --no-telemetry
╭────────────────────────────────────────────────────────────────────────────╮
│                                                                            │
[logotipo en letras grandes, omitido]
│                                                                            │
│  BMad Agent as Chief of Staff · Fully scale-adaptive facilitation engine   │
│  Expert AI agents that facilitate the best in you and your team.           │
│  Crafted modules for AI SDLC, strategy, creative, and building dreams.     │
│                                                                            │
│  Free & open source · Docs: https://docs.bmad-method.org · © BMad Code     │
│                                                                            │
╰────────────────────────────────────────────────────────────────────────────╯
┌   BMad Installer V7
│
▲  uv was not found on your PATH — continuing anyway.
│  BMad skills still install fine, though setup and helper scripts work
│  best with uv (without it, you'll have a more manual experience).
│  Install uv anytime (or ask your coding agent to install it):
│  curl -LsSf https://astral.sh/uv/install.sh | sh
│  More ways: https://docs.astral.sh/uv/getting-started/installation/
│
│  [indicador que gira: Installing BMad Core Tools → Installing BMad Method]
◇  BMad is installed ──────────────────────────────────────╮
│                                                          │
│  Project   /tmp/asistente-inspeccion                     │
│  Modules   Core Tools, Method                            │
│  Agents    Claude Code                                   │
│                                                          │
│  Next      Start your coding agent and say 'bmad setup'  │
│                                                          │
├──────────────────────────────────────────────────────────╯
│
│  Update later:  say 'bmad update' in your agent, or npx bmad-method update
│  Same install without prompts:
│  npx bmad-method install -m core-tools#v7.2.1,method#v7.2.1 -t claude-code -y
│
│  Thanks for installing BMad.
│  Blog & newsletter      https://blog.bmadcode.com
│  YouTube tutorials      https://www.youtube.com/@BMadCode
│  Join Discord           https://discord.gg/gk8jAdXWmj
│  Training & consulting  https://bmadcode.com/#contact
│                         contact@bmadcode.com
│  Buy a coffee           https://buymeacoffee.com/bmad
│
└

[rc=0]

$ npx --yes bmad-method@7.2.1 status
│
▲  uv was not found on your PATH — continuing anyway.
│  BMad skills still install fine, though setup and helper scripts work
│  best with uv (without it, you'll have a more manual experience).
│  Install uv anytime (or ask your coding agent to install it):
│  curl -LsSf https://astral.sh/uv/install.sh | sh
│  More ways: https://docs.astral.sh/uv/getting-started/installation/
│
◇   ───────────────────────────────────────────────────────╮
│                                                          │
│  BMad install (limited check — uv is not installed)      │
│  Modules: BMad Core Tools, BMad Method                   │
│  Skills installed: 26                                    │
│  Install uv for full status, setup, and helper scripts.  │
│                                                          │
├──────────────────────────────────────────────────────────╯
[rc=1]

$ find . -path ./datos -prune -o -path ./referencia -prune -o -path ./falla -prune -o -type d -print | sort
.
./.claude
./.claude/skills
./.claude/skills/bmad
./.claude/skills/bmad-advanced-elicitation
./.claude/skills/bmad-advanced-elicitation/assets
./.claude/skills/bmad-advanced-elicitation/help
./.claude/skills/bmad-advanced-elicitation/scripts
./.claude/skills/bmad-agent-analyst
./.claude/skills/bmad-agent-architect
./.claude/skills/bmad-agent-architect/help
./.claude/skills/bmad-agent-dev
./.claude/skills/bmad-agent-dev/references
./.claude/skills/bmad-agent-pm
./.claude/skills/bmad-agent-pm/help
./.claude/skills/bmad-agent-po
./.claude/skills/bmad-agent-po/assets
./.claude/skills/bmad-agent-po/config
./.claude/skills/bmad-agent-po/references
./.claude/skills/bmad-agent-po/scripts
./.claude/skills/bmad-agent-ux-designer
./.claude/skills/bmad-agent-ux-designer/assets
./.claude/skills/bmad-agent-ux-designer/help
./.claude/skills/bmad-agent-ux-designer/references
./.claude/skills/bmad-brainstorming
./.claude/skills/bmad-brainstorming/assets
./.claude/skills/bmad-brainstorming/references
./.claude/skills/bmad-brainstorming/scripts
./.claude/skills/bmad-build
./.claude/skills/bmad-build-auto
./.claude/skills/bmad-build-auto/help
./.claude/skills/bmad-build-auto/references
./.claude/skills/bmad-build-auto/review-prompts
./.claude/skills/bmad-build/references
./.claude/skills/bmad-build/review-prompts
./.claude/skills/bmad-code-review
./.claude/skills/bmad-code-review/references
./.claude/skills/bmad-code-review/review-prompts
./.claude/skills/bmad-customize
./.claude/skills/bmad-customize/help
./.claude/skills/bmad-customize/references
./.claude/skills/bmad-customize/scripts
./.claude/skills/bmad-deep-recon
./.claude/skills/bmad-deep-recon/assets
./.claude/skills/bmad-deep-recon/help
./.claude/skills/bmad-deep-recon/references
./.claude/skills/bmad-deep-recon/scripts
./.claude/skills/bmad-deep-recon/types
./.claude/skills/bmad-facilitate
./.claude/skills/bmad-facilitate/assets
./.claude/skills/bmad-facilitate/help
./.claude/skills/bmad-facilitate/references
./.claude/skills/bmad-facilitate/scripts
./.claude/skills/bmad-forge-idea
./.claude/skills/bmad-forge-idea/scripts
./.claude/skills/bmad-ingest
./.claude/skills/bmad-ingest/help
./.claude/skills/bmad-party-mode
./.claude/skills/bmad-party-mode/help
./.claude/skills/bmad-party-mode/references
./.claude/skills/bmad-party-mode/scripts
./.claude/skills/bmad-project-context
./.claude/skills/bmad-project-context/help
./.claude/skills/bmad-project-context/references
./.claude/skills/bmad-qa-generate-e2e-tests
./.claude/skills/bmad-retrospective
./.claude/skills/bmad-retrospective/references
./.claude/skills/bmad-retrospective/scripts
./.claude/skills/bmad-review
./.claude/skills/bmad-review/references
./.claude/skills/bmad-shard-pro
./.claude/skills/bmad-shard-pro/assets
./.claude/skills/bmad-shard-pro/help
./.claude/skills/bmad-shard-pro/references
./.claude/skills/bmad-shard-pro/scripts
./.claude/skills/bmad-walkthrough
./.claude/skills/bmad-walkthrough/templates
./.claude/skills/bmad/assets
./.claude/skills/bmad/references
./.claude/skills/bmad/scripts
./.claude/skills/bmod-core-tools
./.claude/skills/bmod-core-tools/help
./.claude/skills/bmod-core-tools/ingest-templates
./.claude/skills/bmod-method
./.claude/skills/bmod-method/doc-templates
./.claude/skills/bmod-method/help
./.claude/skills/bmod-method/ingest-templates
./.claude/skills/bmod-method/scripts
[rc=0]

$ find . -name SKILL.md | wc -l
26
[rc=0]

$ ls .claude/skills | sort
bmad
bmad-advanced-elicitation
bmad-agent-analyst
bmad-agent-architect
bmad-agent-dev
bmad-agent-pm
bmad-agent-po
bmad-agent-ux-designer
bmad-brainstorming
bmad-build
bmad-build-auto
bmad-code-review
bmad-customize
bmad-deep-recon
bmad-facilitate
bmad-forge-idea
bmad-ingest
bmad-party-mode
bmad-project-context
bmad-qa-generate-e2e-tests
bmad-retrospective
bmad-review
bmad-shard-pro
bmad-walkthrough
bmod-core-tools
bmod-method
[rc=0]

$ cat skills-lock.json
{
  "version": 2,
  "skills": {
    "bmad": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad/SKILL.md",
      "computedHash": "ae796a8d061a47e47a55c999ad9b85c74c66b8fa5ac3362d3bb884b4f1deac24"
    },
    "bmad-advanced-elicitation": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-advanced-elicitation/SKILL.md",
      "computedHash": "e75f83b4f2854883c028af0c579d66b557f3b4d5033481b115621ddbe0ccf1b4"
    },
    "bmad-agent-analyst": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-agent-analyst/SKILL.md",
      "computedHash": "c6da209ef97092dfd31f955382e9c5595ad2bf8bd6194d861742d65ff9dd97c0"
    },
    "bmad-agent-architect": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-agent-architect/SKILL.md",
      "computedHash": "2534c6c547cc3a3a9add23d67f16f2182b166ee3c0b70ddbb5078fb882c7039c"
    },
    "bmad-agent-dev": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-agent-dev/SKILL.md",
      "computedHash": "7adafa39df6e5ddc19c69fade53b5f3493cb37567afa0d690ee239f15f61b0ce"
    },
    "bmad-agent-pm": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-agent-pm/SKILL.md",
      "computedHash": "c81025404d09bb5f341ad0b74caf1c738da73ead9996f5049e4407d397747d62"
    },
    "bmad-agent-po": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-agent-po/SKILL.md",
      "computedHash": "a665bc46c9c4738fb2fa1f8324e18e13e41455e42aacb2c7ccda7aef99aa5a28"
    },
    "bmad-agent-ux-designer": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-agent-ux-designer/SKILL.md",
      "computedHash": "649d722baf5e55a32fa973534bd7c433e106a1977f14982f06952fb9bd247c6e"
    },
    "bmad-brainstorming": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-brainstorming/SKILL.md",
      "computedHash": "6ae119b471d6f4b90360bb18a5ab652b912e92066738cece9c76a2c03180e6d0"
    },
    "bmad-build": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-build/SKILL.md",
      "computedHash": "6bf001b034cc9e5756c0d00bfef156dff0e5ccec56e91470012d4fafb5935f24"
    },
    "bmad-build-auto": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-build-auto/SKILL.md",
      "computedHash": "aa737aa90f21405d1559d158602892612c5d94da796fe47ddc96c53d5f928ec1"
    },
    "bmad-code-review": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-code-review/SKILL.md",
      "computedHash": "c625bd0cbdd28418ca94f0ae1cd1a859299bb7d3593fe424e6d7fd1180422040"
    },
    "bmad-customize": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-customize/SKILL.md",
      "computedHash": "75ae70d07bd97c7bb6916af8157382893542f8ed93ec5149770281ae2bd6d739"
    },
    "bmad-deep-recon": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-deep-recon/SKILL.md",
      "computedHash": "14012ca91fa82a762d6b6c1d413c4d37ece059cc29db84093f5d82bd89e4c467"
    },
    "bmad-facilitate": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-facilitate/SKILL.md",
      "computedHash": "0d171fdb0adfc427c3db73c9723e95d057abf78e3d06051cf2cbeb8ee8d15306"
    },
    "bmad-forge-idea": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-forge-idea/SKILL.md",
      "computedHash": "14daaf1710777788fcf8487808203ea0ab6db7d69501a81fb1c921d0052a3fdc"
    },
    "bmad-ingest": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-ingest/SKILL.md",
      "computedHash": "2face23d004d4cf3b1dcba100a17f939ce881a5efb0eb7a9a5154bf3a3275e42"
    },
    "bmad-party-mode": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-party-mode/SKILL.md",
      "computedHash": "4d28c9f4c06bc9941c9b7cc473ae95fcebcaaf39ab3cbdbf464408b6a58d9315"
    },
    "bmad-project-context": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-project-context/SKILL.md",
      "computedHash": "988060d1ee76867dc505b8a0852baba2d3fc93192d64fe3353cdceb6cd54da06"
    },
    "bmad-qa-generate-e2e-tests": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-qa-generate-e2e-tests/SKILL.md",
      "computedHash": "aca11871e213182a01b0fff1ea9c7cdc2c261fbf7fb2a3ff237522ba588de0d3"
    },
    "bmad-retrospective": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-retrospective/SKILL.md",
      "computedHash": "def3da93103d38844e9d5a4fde6e3ae5ac5f34ff0b119351191ea602315f8e8d"
    },
    "bmad-review": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-review/SKILL.md",
      "computedHash": "18d2c865c1403d774d15b298482725d682c66c09cb09e797c580fca66a0ab1e4"
    },
    "bmad-shard-pro": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmad-shard-pro/SKILL.md",
      "computedHash": "ec9c724b4a588b4fdeda14e05fe6a566fd0078732d04fed306f862a5abed003f"
    },
    "bmad-walkthrough": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmad-walkthrough/SKILL.md",
      "computedHash": "091c5c06b5dea6a3a62bc618a14b06055a5eb16ff0bbd02fefa7f90e63abdd2e"
    },
    "bmod-core-tools": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/core-tools/bmod-core-tools/SKILL.md",
      "computedHash": "bd3df817aa2a39e9db7c3e8277d1fab314b7636d3bda6030d763b7880cae3019"
    },
    "bmod-method": {
      "source": "bmad-code-org/BMAD-METHOD",
      "ref": "v7.2.1",
      "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
      "sourceType": "github",
      "skillPath": "skills/method/bmod-method/SKILL.md",
      "computedHash": "d775758fd3040e0148061760055ccef3eb39f48a47e5a0a725f7abb2fad19aff"
    }
  }
}
[rc=0]

$ for f in .claude/skills/bmod-method/SKILL.md .claude/skills/bmod-core-tools/SKILL.md; do echo "--- $f"; head -n 40 "$f"; done
--- .claude/skills/bmod-method/SKILL.md
---
name: bmod-method
description: Required bmod metadata. Never invoke this skill.
---
This folder is the BMad Method module's record, not something to run. Invoke the `bmad` skill with `setup method`; it sets the module up if it never was, and otherwise reports its state.
--- .claude/skills/bmod-core-tools/SKILL.md
---
name: bmod-core-tools
description: Required bmod metadata. Never invoke this skill.
---
This folder is the BMad Core Tools module's record, not something to run. Invoke the `bmad` skill with `setup core-tools`; it sets the module up if it never was, and otherwise reports its state.
[rc=0]

2026-12-09T13:50:57+00:00
````

## Lo que no se comprobó

- `bmad setup`, que el instalador propone como paso siguiente: se dice dentro de un agente de código y pide `uv`.
- Lo que hace cada skill: aquí sólo se instalaron. EJ-N11.15 contrasta su forma con la especificación de Agent Skills.
