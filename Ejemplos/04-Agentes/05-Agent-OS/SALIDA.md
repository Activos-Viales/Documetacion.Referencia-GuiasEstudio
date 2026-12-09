# EJ-N11.14 · Salida

La etiqueta `v3.0.0` de Agent OS se clona bien, pero su instalación en el proyecto no termina: sin `--profile` no encuentra el perfil `test-profile`, y con `--profile default` corta en silencio después de «Configuration:». En el proyecto no queda ningún archivo nuevo. El diagnóstico muestra la línea donde corta y la regla de bash que lo explica. No se usó ningún modelo.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 10:51 (instalación) y 10:54 (diagnóstico), hora de Argentina. El contenedor imprime la hora en UTC.
- **Imagen:** `node:26.14.0-slim`, `node@sha256:0266f6c9d930c7e62881a56f737231ea23fc02b0e96703da0784a09032f71389`; Debian 13.8, bash 5.2.37. Docker 29.10.1.
- **Paquetes:** `git` 1:2.47.3-0+deb13u1 (Debian, con `apt-get`, dentro del contenedor). Agent OS, en la etiqueta `v3.0.0` (commit `809fb4e3e20451e3dd9ad9b253111776db373518`).
- **Instalación base:** el repositorio clonado en `/tmp/agent-os`, que en el contenedor es `~/agent-os` (`HOME=/tmp`).
- **Proyecto:** una copia de `../00-Comun/` en `/tmp/asistente-inspeccion`.
- **Cómo:** las órdenes de abajo, una tras otra, dentro del contenedor, como root (para `apt-get`). La orden para reproducirlo está en el README, «Cómo se corre».

## Resultado

| Qué | Resultado |
| --- | --- |
| `git clone --branch v3.0.0` | Sale con 0; commit `809fb4e…`. La base trae un solo perfil, `profiles/default/`, y `config.yml` dice `default_profile: test-profile` |
| `project-install.sh`, sin opciones | Sale con 1: «✗ Profile not found: test-profile». No crea `agent-os/` |
| `project-install.sh --profile default` | Sale con 1 después de imprimir «Configuration:», sin mensaje de error. No crea ningún archivo |
| Diagnóstico con `bash -x` | La última línea ejecutada es `(( chain_depth++ ))`, con `chain_depth` en 0 |
| La regla de bash, aislada | Con `set -e`, `n=0; ((n++))` corta con 1; `n=1; ((n++))` sigue |

## Salida completa: la instalación

Lo que imprimió cada orden. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin. Se quitaron las secuencias de control de la terminal (colores). La salida de `apt-get update` no se muestra: sólo su código de salida. Las órdenes después de la instalación buscan los archivos que tendría que haber dejado: sus errores confirman que no hay ninguno.

````text
2026-12-09T13:51:38+00:00
$ cat /etc/debian_version
13.8
[rc=0]

$ command -v git || echo "git: no está en la imagen"
git: no está en la imagen
[rc=0]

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

== La instalación base: el repositorio, en la etiqueta v3.0.0, en ~/agent-os
$ git clone --depth 1 --branch v3.0.0 https://github.com/buildermethods/agent-os.git /tmp/agent-os
Cloning into '/tmp/agent-os'...
Note: switching to '809fb4e3e20451e3dd9ad9b253111776db373518'.

You are in 'detached HEAD' state. You can look around, make experimental
changes and commit them, and you can discard any commits you make in this
state without impacting any branches by switching back to a branch.

If you want to create a new branch to retain commits you create, you may
do so (now or later) by using -c with the switch command. Example:

  git switch -c <new-branch-name>

Or undo this operation with:

  git switch -

Turn off this advice by setting config variable advice.detachedHead to false

[rc=0]

$ git -C /tmp/agent-os rev-parse HEAD
809fb4e3e20451e3dd9ad9b253111776db373518
[rc=0]

$ cd /tmp/agent-os && find . -path ./.git -prune -o -type f -print | sort
./.github/CODE_OF_CONDUCT.md
./.github/CONTRIBUTING.md
./.github/ISSUE_TEMPLATE/config.yml
./.github/PULL_REQUEST_TEMPLATE.md
./.github/SECURITY.yml
./.github/SUPPORT.md
./.github/workflows/pr-decline.yml
./.github/workflows/stale.yml
./.gitignore
./CHANGELOG.md
./LICENSE
./README.md
./commands/agent-os/discover-standards.md
./commands/agent-os/index-standards.md
./commands/agent-os/inject-standards.md
./commands/agent-os/plan-product.md
./commands/agent-os/shape-spec.md
./config.yml
./profiles/default/global/tech-stack.md
./scripts/common-functions.sh
./scripts/project-install.sh
./scripts/sync-to-profile.sh
[rc=0]

$ cat /tmp/agent-os/config.yml
version: 3.0
default_profile: test-profile

# Optional: define inheritance relationships for profiles
# Profiles not listed here still work, they just have no inheritance
profiles:
  test-profile:
    inherits_from: mid-profile
  mid-profile:
    inherits_from: base-profile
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

== Falla: la instalación con el perfil que fija config.yml
$ /tmp/agent-os/scripts/project-install.sh

=== Agent OS Project Installation ===

✗ Profile not found: test-profile
[rc=1]

$ ls -a; test -d agent-os && echo "agent-os/ existe" || echo "agent-os/ no existe"
.
..
ENUNCIADO.md
README.md
SALIDA.md
datos
falla
referencia
verificar.py
agent-os/ no existe
[rc=0]

== Con el perfil default
$ /tmp/agent-os/scripts/project-install.sh --profile default

=== Agent OS Project Installation ===


Configuration:
[rc=1]

$ find . -path ./datos -prune -o -path ./referencia -prune -o -path ./falla -prune -o -newer /tmp/agent-os/config.yml -type f -print | sort
./ENUNCIADO.md
./README.md
./SALIDA.md
./verificar.py
[rc=0]

$ cat agent-os/standards/index.yml
cat: agent-os/standards/index.yml: No such file or directory
[rc=1]

$ diff -s agent-os/standards/global/tech-stack.md /tmp/agent-os/profiles/default/global/tech-stack.md
diff: agent-os/standards/global/tech-stack.md: No such file or directory
[rc=2]

$ for f in .claude/commands/agent-os/*.md; do echo "--- $f"; head -n 3 "$f"; done
--- .claude/commands/agent-os/*.md
head: cannot open '.claude/commands/agent-os/*.md' for reading: No such file or directory
[rc=1]

$ grep -n "agent-os/" .claude/commands/agent-os/*.md | grep -o "agent-os/[a-zA-Z0-9_./{}-]*" | sort | uniq -c
grep: .claude/commands/agent-os/*.md: No such file or directory
[rc=0]

2026-12-09T13:51:50+00:00
````

## Salida completa: el diagnóstico

Otro contenedor con la misma imagen y la misma etiqueta; `git` se instaló como arriba, sin mostrar la salida. La orden con `bash -x` imprime cada línea del script antes de ejecutarla; se muestran las 12 últimas.

````text
2026-12-09T13:54:05+00:00
$ git --version
git version 2.47.3
[rc=0]

$ git -C /tmp/agent-os rev-parse HEAD
809fb4e3e20451e3dd9ad9b253111776db373518
[rc=0]

$ bash --version
GNU bash, version 5.2.37(1)-release (x86_64-pc-linux-gnu)
Copyright (C) 2022 Free Software Foundation, Inc.
License GPLv3+: GNU GPL version 3 or later <http://gnu.org/licenses/gpl.html>

This is free software; you are free to change and redistribute it.
There is NO WARRANTY, to the extent permitted by law.
[rc=0]

== La misma orden, con bash -x: las últimas líneas que ejecutó antes de cortar
$ bash -x /tmp/agent-os/scripts/project-install.sh --profile default 2>&1 | tail -n 12
Configuration:
+ local chain_depth=0
+ local chain_display=
++ echo default
++ tac
+ local reversed_chain=default
+ IFS=
+ read -r profile_name
+ [[ -z default ]]
+ [[ 0 -eq 0 ]]
+ chain_display='  Profile: default'
+ (( chain_depth++ ))
[rc=0]

== La regla de bash, sola: (( )) devuelve 1 cuando la expresión vale 0, y set -e corta
$ bash -c "set -e; n=0; ((n++)); echo no llega"; echo "rc=$?"
rc=1
[rc=0]

$ bash -c "set -e; n=1; ((n++)); echo sigue, n=\$n"
sigue, n=2
[rc=0]

2026-12-09T13:54:17+00:00
````

## Lo que no se comprobó

- Una instalación que termine, y los archivos que deja: la etiqueta fija no la logra. Los dos errores están corregidos en la rama `main` del repositorio (commits `e3398ea` y `b6f23b6`), sin etiqueta nueva: esa corrida no está aquí.
- Los comandos de Agent OS dentro de un agente de código.
