---
doc_id: complemento-entorno-contenedores-git-ci
doc_type: study-guide
title: "Complemento · Entorno, contenedores, Git y CI"
version: 0.1.0
status: borrador
origin: ai-assisted
confidence: "alta en lo capturado con salida; media en lo rotulado como criterio de esta guía y en la plataforma de CI, que es supuesto"
owner: "<responsable del repo de guías>"
last_review: 2026-12-09
audience: [practicantes que trabajan en equipo y tienen que levantar el sistema en otra computadora]
prerequisites: ["terminal y editor", "guía 1 (U-N1.6, U-N2.2, U-N2.4, U-N2.6, U-N3.1, U-N4.1) para la parte 2", "guía 2 (U-N5.4) para la parte 3"]
sdk_validado: "SDK 10.0.403 (global.json; mcr.microsoft.com/dotnet/sdk:10.0.403, sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e; git 2.43.0 de esa imagen en EJ-N6.3); runtime ASP.NET Core 10.0.14 (mcr.microsoft.com/dotnet/aspnet:10.0.14, sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c); PostgreSQL 18.7 con PostGIS 3.7.0 (postgis/postgis:18-3.7, sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269); Docker Engine 29.10.1 y Docker Compose v5.8.1 (2026-12-09). La corrida de EJ-N6.15 en GitHub Actions (ubuntu-latest) y el pull request de EJ-N6.3: SIN VERIFICAR, se capturan con la publicación; Docker Desktop y Windows: SIN VERIFICAR"
traces: [U-N6.1, U-N6.2, U-N6.3, U-N6.4, U-N6.5, U-N6.6,
         T-N6.1.1, T-N6.1.2, T-N6.1.3, T-N6.1.4, T-N6.2.1, T-N6.2.2, T-N6.2.3, T-N6.2.4,
         T-N6.3.1, T-N6.3.2, T-N6.3.3, T-N6.3.4, T-N6.4.1, T-N6.4.2,
         T-N6.5.1, T-N6.5.2, T-N6.5.3, T-N6.5.4, T-N6.6.1, T-N6.6.2,
         EJ-N6.1, EJ-N6.3, EJ-N6.4, EJ-N6.5, EJ-N6.6, EJ-N6.7, EJ-N6.8, EJ-N6.9,
         EJ-N6.10, EJ-N6.11, EJ-N6.12, EJ-N6.13, EJ-N6.14, EJ-N6.15, EJ-N6.16, EJ-N6.17,
         H-2]
related: [Guias/01-Arquitectura-NET-Clean/, Guias/02-Pruebas/, Guias/Complemento-Mapas-Y-GIS/, Ejemplos/Complementos/Entorno/, Integracion/ID-1-Compromiso-Desde-Cero/]
guia: complemento-entorno
nucleos: [N6]
escenarios: [E1, E2, E4, E7]
---

# Complemento · Entorno, contenedores, Git y CI

<a id="indice"></a>
## Índice

- [U-N6.1 Git y ramas cortas](#u-n6-1)
  - [T-N6.1.1 Repositorio, commit, historia](#t-n6-1-1)
  - [T-N6.1.2 GitHub flow](#t-n6-1-2)
  - [T-N6.1.3 Secretos y `.gitignore`](#t-n6-1-3)
  - [T-N6.1.4 Licencia, autoría, avisos](#t-n6-1-4)
- [U-N6.2 Contenedores, imágenes, volúmenes](#u-n6-2)
  - [T-N6.2.1 Contenedor frente a VM](#t-n6-2-1)
  - [T-N6.2.2 Imagen de PostGIS](#t-n6-2-2)
  - [T-N6.2.3 Volumen y bind mount](#t-n6-2-3)
  - [T-N6.2.4 El motor](#t-n6-2-4)
- [U-N6.3 Entorno fijado](#u-n6-3)
  - [T-N6.3.1 Capas del entorno](#t-n6-3-1)
  - [T-N6.3.2 `global.json`, `.gitattributes`](#t-n6-3-2)
  - [T-N6.3.3 Devcontainer (opcional)](#t-n6-3-3)
  - [T-N6.3.4 Etiqueta y digest (opcional)](#t-n6-3-4)
- [U-N6.4 Imagen de la aplicación](#u-n6-4)
  - [T-N6.4.1 Dockerfile multi-stage](#t-n6-4-1)
  - [T-N6.4.2 Configuración por variables](#t-n6-4-2)
- [U-N6.5 El sistema desde cero con Compose](#u-n6-5)
  - [T-N6.5.1 `compose.yaml`](#t-n6-5-1)
  - [T-N6.5.2 Arranque ordenado](#t-n6-5-2)
  - [T-N6.5.3 Respaldo y restauración](#t-n6-5-3)
  - [T-N6.5.4 Guía de instalación](#t-n6-5-4)
  - [H-2 El manual técnico: entregable de la tarea 9 (ficha de hueco)](#h-2)
- [U-N6.6 Integración continua](#u-n6-6)
  - [T-N6.6.1 Qué es CI](#t-n6-6-1)
  - [T-N6.6.2 Anatomía de un workflow](#t-n6-6-2)

<a id="lamina"></a>
## La lámina de la guía

![LG-ENT](LG-ENT-pantalla.png)

Una pizarra que reúne **todos los capítulos y todos los temas** del complemento de entorno en una sola hoja, con el lenguaje del mapa-simple. Responde, de arriba abajo, a la pregunta que abre el complemento: «¿Cómo levanta el sistema en una computadora que nunca lo tuvo?».

Archivos: [LG-ENT-pantalla.png](LG-ENT-pantalla.png) (pantalla), [LG-ENT.png](LG-ENT.png) (impresión), [LG-ENT.svg](LG-ENT.svg) y su definición, [LG-ENT.def.json](LG-ENT.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

<a id="u-n6-1"></a>
## U-N6.1 Git y ramas cortas

Marca PPS: esencial

**Qué es.** El caso de estudio lo construyen tres personas sobre el mismo código. Esta unidad responde cómo trabajan sin pisarse y sabiendo quién cambió qué: un repositorio con historia, ramas cortas que entran revisadas, la clave de la base fuera del repositorio y, desde el primer día, la licencia, los autores y los avisos de terceros.

**Para quién.** Los tres practicantes del caso, desde el inicio (E7, antes de escribir código; es el incremento I0 del caso, el que va del problema a la lista de tareas; [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), y en particular quien arma el repositorio que después se clona en otra computadora (E4, demostrar el sistema en una computadora que nunca lo tuvo). Sirve con los dos métodos, el desarrollo tradicional (línea B) y SDD (línea C) (contexto C1; [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Integrar un cambio propio a la rama principal con una rama corta y una revisión, sin versionar secretos, en un repositorio que declara su licencia, sus autores y sus avisos de terceros. Se comprueba reproduciendo EJ-N6.3 y con el punto 4 de la definición de terminado del Plan de Trabajo de la PPS: la funcionalidad «revisada», «integrada», «y el sistema levanta desde cero».

**Qué hay que saber antes.** Nada de otra guía: esta unidad va antes de la guía 1. Abrir una terminal, usar un editor e instalar git se dan por sabidos: ninguna unidad del temario los enseña. Crear una cuenta de GitHub, que hace falta para el pull request, tampoco tiene unidad: se da por sabido.

**Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; esta guía la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para esta guía, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan.

**Temas.** [T-N6.1.1 Repositorio, commit, historia](#t-n6-1-1) · [T-N6.1.2 GitHub flow](#t-n6-1-2) · [T-N6.1.3 Secretos y `.gitignore`](#t-n6-1-3) · [T-N6.1.4 Licencia, autoría, avisos](#t-n6-1-4)

<a id="t-n6-1-1"></a>
### T-N6.1.1 Repositorio, commit, historia

Marca PPS: esencial · Escenarios: E7, E4 · Ejemplos: EJ-N6.3 (AC, con `SALIDA.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A crear el repositorio del caso, a guardar un cambio con autor y a leer en la historia quién cambió cada línea.

**Qué se necesita.** Una terminal, git y el SDK de .NET que fija el repositorio de guías (10.0.403); o, después de [U-N6.2](#u-n6-2), un contenedor de esa imagen, que trae los dos.

Tres personas que se pasan archivos por correo o por una carpeta compartida pierden pronto la pista de cuál es la versión buena y de quién cambió qué. Git resuelve eso con un registro: cada cambio guardado lleva autor, fecha y mensaje, y se puede volver a cualquiera. Esta sección arma ese registro para el caso y muestra cómo se lee. Las tres secciones siguientes trabajan sobre el mismo repositorio.

#### 2. Definición

**¿Cómo trabajan tres personas sobre el mismo código, sabiendo quién cambió qué?**

**Respuesta: con un repositorio de git, la carpeta `.git` que acompaña al código y guarda cada cambio con su autor.**

Resuelve tener una sola historia del proyecto, que cada integrante copia entera a su computadora. A esa copia se le dice **clon**. La carpeta con los archivos que editás es el **árbol de trabajo**: «The tree of actual checked out files» ([git-scm.com, *gitglossary*](https://git-scm.com/docs/gitglossary), consultado el 2026-12-09). **Qué no es:** una carpeta compartida. En la carpeta compartida hay una sola versión de cada archivo, la última que alguien guardó; en el repositorio está cada versión, con su autor.

**¿Qué paso deja asentado un cambio, con nombre y fecha, para poder volver a él?**

**Respuesta: el commit, una foto de los archivos con autor, fecha y mensaje.**

Git lo define como «A single point in the Git history; the entire history of a project is represented as a set of interrelated commits» (*gitglossary*, 2026-12-09). El autor sale de la configuración de cada computadora: «every Git commit uses this information, and it's immutably baked into the commits you start creating» ([git-scm.com, *First-Time Git Setup*](https://git-scm.com/book/en/v2/Getting-Started-First-Time-Git-Setup), 2026-12-09). Antes de guardar, `git add` elige qué cambios entran al próximo commit: esa selección se llama **índice**. **Qué no es:** un respaldo de la base de datos. El repositorio guarda código y documentos, no los datos que el sistema carga; el respaldo de la base es otro procedimiento, de [U-N2.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6). Tampoco es el autor de un dato del sistema: quién dio de alta un tramo lo registra la aplicación ([T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)), no git.

**¿Cómo sé quién escribió esta línea y en qué cambio?**

**Respuesta: leyendo la historia, con `git log` (los commits en orden) y `git blame` (el último commit que tocó cada línea).**

Resuelve la pregunta del equipo, «¿quién cambió qué?», sin preguntarle a nadie. **Qué no es:** el comentario que alguien deja en el código («lo cambió Bruno»), que nadie mantiene; la historia la escribe git en cada commit.

```mermaid
flowchart LR
  T["Árbol de trabajo<br/>(lo que editás)"] -->|git add| I["Índice<br/>(lo que va a entrar)"]
  I -->|git commit| H["Historia<br/>(commits con autor)"]
  H -->|git log, git blame| L["Quién cambió qué"]
```

El artefacto que deja esta sección, un repositorio con historia, es el que usa la pregunta siguiente: ¿cómo entra a esa historia el cambio de otra persona sin romper lo que ya anda? ([T-N6.1.2](#t-n6-1-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | El repositorio existe desde el primer día, antes del código: ahí se guardan también los documentos del problema y la lista de tareas | C1: en la línea C, además, la especificación, el plan y las tareas ([T-N6.1.2](#t-n6-1-2), metodología) |
| E4 | La otra computadora empieza clonando el repositorio: lo que no está en la historia no llega | C3: en el compromiso, el repositorio y su historia; nada fuera de él |
| E1, E2 | No aplica como escenario propio: el código del alta del tramo y del bacheo entra a la misma historia, con el mismo mecanismo | — |
| E3, E5, E6 | No aplica: la edición desde QGIS, la captura sin conexión y la revisión en oficina trabajan sobre los datos, no sobre el repositorio | — |

#### 4. Ejemplos concretos

**EJ-N6.3 (AC, con `SALIDA.md`).** Es el repositorio del caso con su primera historia, y sirve a las cuatro secciones de este capítulo: aquí se describe entero, y cada sección muestra su tramo. Demuestra un commit inicial que ya declara licencia, autores, avisos de terceros, `.gitignore` y `.env.example`; un `.env` que git se niega a versionar ([T-N6.1.3](#t-n6-1-3)); una rama corta que agrega una dependencia con su aviso ([T-N6.1.2](#t-n6-1-2), [T-N6.1.4](#t-n6-1-4)); y su integración. Precondiciones: git y el SDK 10.0.403, o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, que trae `git version 2.43.0`; conexión a nuget.org. Las tres personas, Ana Gómez, Bruno Díaz y Carla Ruiz, y sus correos de `example.com` son ILUSTRATIVO: inventados para el ejemplo.

Cómo se corre, desde la raíz del repositorio de guías, con bash (en Windows, Git Bash):

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.3/demostrar.sh /tmp/caso-ej-n6-3
```

El guion copia `repo/` a la carpeta destino y hace los pasos con git. Para que cada commit quede a nombre de una persona distinta, usa `git -c user.name=… -c user.email=…`. En tu computadora, el nombre se configura una sola vez: `git config --global user.name "…"` y `git config --global user.email …` (*First-Time Git Setup*, 2026-12-09).

Paso 1, el commit inicial de Ana. `git init -b main` crea el repositorio con la rama principal llamada `main`; `git add .` pone todo en el índice, y `git status --short` lo confirma: diez archivos con `A` (agregado), de `.env.example` a `src/Viales.Consola/Viales.Consola.csproj`. Después, el commit:

```bash
git init -b main
git add .
git status --short
git commit -m "Repositorio del caso: licencia, autores, avisos de terceros, .gitignore y .env.example"
```

De esos diez, cinco declaran el repositorio y se ven en las secciones siguientes: `LICENSE`, `AUTHORS.md` y `THIRD-PARTY-NOTICES.md` ([T-N6.1.4](#t-n6-1-4)), y `.gitignore` y `.env.example` ([T-N6.1.3](#t-n6-1-3)). Dos son la consola, `Program.cs` y su `.csproj` ([T-N6.1.3](#t-n6-1-3)). Los otros tres no se muestran en la guía, pero el repositorio los necesita:
- `README.md` presenta el repositorio: qué es y cómo se corre.
- `global.json` fija la versión del SDK, 10.0.403. Cómo y por qué se fija se ve en [T-N6.3.2](#t-n6-3-2).
- `Directory.Packages.props` fija en un solo archivo la versión de cada paquete NuGet, la biblioteca que el proyecto descarga. Por eso el `.csproj` nombra el paquete sin versión ([T-N6.1.4](#t-n6-1-4)): sin este archivo, ese `.csproj` no compila.

El guion copia `global.json` y `Directory.Packages.props` desde la raíz del repositorio de guías. Ese `Directory.Packages.props` fija también los paquetes de otras guías. Al caso, en esta unidad, le alcanza con esto:

```xml
<Project>
  <PropertyGroup>
    <!-- Las versiones de los paquetes se fijan aquí, no en cada .csproj. -->
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.3" />
  </ItemGroup>
</Project>
```

Las dos líneas que importan son las mismas del archivo que usó la corrida: `ManagePackageVersionsCentrally` y la `PackageVersion` de Npgsql 10.0.3. Este archivo reducido no se corrió aparte: SIN VERIFICAR.

Resultado capturado, del paso 5 de la corrida: la historia con tres commits, de tres autores. El formato va entre comillas, como en el guion (`demostrar.sh`); sin ellas, git toma `%an` como otro argumento.

```text
$ git log --graph --format='%h %an  %s'
*   b1c99d7 Carla Ruiz  Integra feature/2-acceso-postgresql (revisó Carla Ruiz)
|\  
| * f33031e Bruno Díaz  Agrega el proveedor de PostgreSQL y su aviso de terceros
|/  
* 5f0bf7c Ana Gómez  Repositorio del caso: licencia, autores, avisos de terceros, .gitignore y .env.example
```

Cada línea es un commit: su identificador corto, el autor y el mensaje. Los identificadores cambian en cada corrida, porque incluyen la hora: los tuyos van a ser otros. Y quién escribió cada línea de un archivo:

```text
$ git blame --date=short THIRD-PARTY-NOTICES.md
^5f0bf7c (Ana Gómez  2026-12-09  1) # Avisos de terceros
...
^5f0bf7c (Ana Gómez  2026-12-09  7) | .NET (runtime `Microsoft.NETCore.App`) | 10.0.14, ...
f33031e1 (Bruno Díaz 2026-12-09  8) | Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.3 | ...
```

Las líneas 1 a 7 son de Ana y las 8 a 10, de Bruno; los `...` son recortes de esta guía, y la salida entera está en `SALIDA.md`, §4.

Dónde: `Ejemplos/Complementos/Entorno/EJ-N6.3/` del repositorio de guías (`README.md`, `repo/`, `cambios/`, `demostrar.sh` y `SALIDA.md`). Corrida del 2026-12-09, imagen `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb…e61e`), SDK 10.0.403. La corrida partió del repositorio de guías en la revisión `883da15`, que todavía no contiene el ejemplo; la revisión que lo contiene es `329bfb0`.

#### 5. Preguntas guía

- Abrís el repositorio y un archivo tiene una línea que no entendés: ¿con qué orden sabés quién la escribió y en qué commit, y qué leés después?
  *Pista:* parte 2, el tercer bloque; parte 4, la salida de `git blame` del paso 5.
- Te pasan un repositorio con un solo commit que dice «cambios» y 40 archivos: ¿qué no vas a poder responder dentro de un mes?
  *Pista:* parte 2, el segundo y el tercer bloque, y la primera fila de la parte 6.
- ¿Qué tendría que estar en la historia para que una persona que clona el repositorio en otra computadora no necesite preguntarte nada?
  *Pista:* parte 4, el paso 1, los diez archivos del commit inicial; parte 3, la fila E4.
- ¿Cuándo no aplica? Para guardar los datos de la base: eso es un respaldo ([U-N2.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6)), no un commit.
  *Pista:* parte 2, el «qué no es» del segundo bloque, y la última fila de la parte 6.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un commit por día, «avances», con todo lo que cambió | Un commit por cambio que se explica solo: «Agrega el proveedor de PostgreSQL y su aviso de terceros» |
| Los tres commitean como «usuario», el nombre por omisión de la computadora | Cada uno configuró su nombre y su correo antes del primer commit; `git log` distingue a las personas |
| El repositorio guarda el volcado de la base «por las dudas» | La base se respalda con su procedimiento; el repositorio guarda cómo crearla |

**Antipatrones.** Tratar el repositorio como un depósito de copias («versión final 2»); commitear sin leer `git status`; creer que la historia se puede corregir después sin costo.

**Puntos clave.**
- El repositorio es la historia completa; el clon es una copia entera de ella.
- Un commit guarda un cambio con autor, fecha y mensaje; el autor sale de la configuración de cada computadora.
- `git log` y `git blame` responden «quién cambió qué».
- No es un respaldo de la base.

#### 7. Anexo

Plantilla comentada del mensaje de un commit:

```text
<verbo y qué cambia, en una línea>           ¿Qué hace este cambio, dicho para quien lee la historia?

<por qué, si no es obvio; en otra línea>     ¿Qué no se entiende mirando sólo el cambio?
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Primera línea | ¿Qué hace este cambio, en una frase que empiece con un verbo? |
| Cuerpo (opcional) | ¿Por qué se hizo, y qué alternativa se descartó? |
| Autor (lo pone git) | ¿Está configurado mi nombre real en esta computadora? |

**Lista de verificación.**
- [ ] `git config user.name` y `git config user.email` devuelven tus datos antes del primer commit.
- [ ] `git status --short` muestra sólo lo que querés guardar.
- [ ] El mensaje dice qué hace el cambio, no «cambios».
- [ ] `git log` muestra a cada integrante con su nombre.

**Fuentes.**
- git-scm.com: [*gitglossary*](https://git-scm.com/docs/gitglossary) y [*First-Time Git Setup*](https://git-scm.com/book/en/v2/Getting-Started-First-Time-Git-Setup), consultadas el 2026-12-09.
- Repositorio de guías: `Ejemplos/Complementos/Entorno/EJ-N6.3/` (`demostrar.sh`, `SALIDA.md`).

<a id="t-n6-1-2"></a>
### T-N6.1.2 GitHub flow

Marca PPS: esencial · Escenarios: E7, E4 · Ejemplos: EJ-N6.1 (E: guía práctica, sin salida propia); EJ-N6.3 (AC: rama e integración capturadas; el pull request, con la publicación)

#### 1. Resumen ejecutivo

**Qué se aprende.** A llevar un cambio a la rama principal por una rama corta, con otra persona que lo revisa antes de integrarlo, y a borrar la rama al terminar.

**Qué se necesita.** El repositorio de [T-N6.1.1](#t-n6-1-1). Para el pull request, el repositorio publicado en GitHub y una cuenta por integrante.

Si los tres escriben directo sobre la rama principal, cualquier error de uno rompe el trabajo de los otros dos, y nadie mira el cambio antes de que entre. GitHub flow ordena eso con una regla simple: la rama principal siempre anda, y todo cambio llega por una rama corta que otra persona revisa. El Plan de Trabajo de la PPS pone el límite de tamaño: rama de «≤ 8 h de trabajo del autor y ≤ 7 días corridos», y la revisión de «un compañero». Pide «los dos (uno el referente)» si el cambio toca el esquema, la seguridad o las capas, y también en «todas las del 1.er incremento»: las revisiones del primer tramo del caso. El referente es el integrante a cargo de ese tema, porque en el Plan cada practicante es referente de uno.

#### 2. Definición

**¿Dónde hago mi cambio para que, mientras lo escribo, no afecte lo que ya anda en la línea común?**

**Respuesta: en una rama, una línea de desarrollo que sale de la principal y avanza aparte.**

Git la define así: «A "branch" is a line of development» (*gitglossary*, 2026-12-09). La rama principal del caso se llama `main`. Juntar una rama con otra es **integrar**, *merge* en git: «To bring the contents of another branch (possibly from an external repository) into the current branch» (*gitglossary*, 2026-12-09). **Qué no es:** una copia de la carpeta. La rama comparte la historia hasta el punto en que salió y sólo guarda lo nuevo.

**¿Cómo entra mi cambio a la línea común sin romperla y con otro que lo mire?**

**Respuesta: con GitHub flow, una rama corta por cambio que entra a `main` por un pull request revisado.**

«GitHub flow is a lightweight, branch-based workflow» ([docs.github.com, *GitHub flow*](https://docs.github.com/en/get-started/using-github/github-flow), consultado el 2026-12-09). Un **pull request** (PR) es un pedido de integración que otros revisan en GitHub: «Pull requests are proposals to merge code changes into a project» ([docs.github.com, *About pull requests*](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests), 2026-12-09). Los seis pasos de la documentación son «Create a branch», «Make changes», «Create a pull request», «Address review comments», «Merge your pull request» y «Delete your branch» (*GitHub flow*, 2026-12-09); la guía práctica de GitHub flow de Lab-Documentos los resume en castellano (`Guides/GitFlow/Git-Flow-Guides/GitHubFlow-Practice-Guide/Guia-Practica-GitHubFlow.md:L76-L80`, revisión `19fa5b9`). La rama `main` se puede proteger para que no entre nada sin aprobación: GitHub permite exigir «a specific number of approving reviews» antes del merge ([docs.github.com, *About protected branches*](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches), 2026-12-09). La plantilla del PR como archivo del repositorio, `CODEOWNERS` y el ruleset de la rama principal están en [U-N14.6](../08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-6) (guía 8).

**Qué no es:** GitFlow, el modelo con ramas de larga vida, como `develop` y `release/x.y`, para software que mantiene varias versiones a la vez. La guía de estándares de modelos de ramas de Lab-Documentos lo trabaja, y resume la nota de 2020 de su autor: para un equipo «que hace entrega continua» sugiere «un flujo mucho más simple, como GitHub Flow» (`Guides/GitFlow/Estandares-Modelo-Ramas-Guide/Estandares-Modelo-Ramas.md:L628-L629`, revisión `19fa5b9`). Esa nota no es el motivo de esta guía: el motivo es que el Plan de Trabajo pide «ramas cortas y revisión». GitFlow queda como lectura opcional.

```mermaid
gitGraph
   commit id: "Ana: commit inicial"
   branch feature-2
   checkout feature-2
   commit id: "Bruno: proveedor y aviso"
   checkout main
   merge feature-2 id: "Carla: revisa e integra"
```

La rama nace de `main`, recibe el cambio de Bruno y vuelve a `main` cuando Carla lo aprueba; después se borra. En el ejemplo la rama se llama `feature/2-acceso-postgresql`; el diagrama la acorta. El artefacto de esta sección, una rama corta integrada, es el que usa la pregunta siguiente: si la rama viaja a GitHub para el PR, ¿qué no puede viajar con ella? ([T-N6.1.3](#t-n6-1-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Cada tarea de la lista se vuelve una rama y un PR; el tamaño de la tarea respeta las 8 h | C1: en la línea B, la historia y sus criterios ([U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3), [U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4)); en la línea C, también la especificación, el plan y las tareas ([U-N8.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3)) |
| E4 | Lo que se demuestra en otra computadora es `main`: sólo lo integrado y revisado | C3: en el compromiso, ramas y PR sin integración continua (CI: GitHub compila y prueba solo cada PR); la CI que marca un PR en rojo cuando falla es opcional ([U-N6.6](#u-n6-6)) |
| E1, E2 | No aplica como escenario propio: el alta del tramo y la del bacheo llegan a `main` por este mismo camino | — |
| E3, E5, E6 | No aplica: no agregan una regla de ramas propia | — |

En C1, las líneas B y C difieren en qué viaja en la rama. En la línea B, la historia se vuelve una rama y un PR, y el revisor usa sus criterios de aceptación. En la línea C, la especificación, el plan y las tareas se versionan con el código, y cada tarea es una rama corta. Esta guía no enseña historias ni especificaciones: remite a la guía 3 y a la guía 5.

#### 4. Ejemplos concretos

**EJ-N6.1 (E: guía práctica, sin salida propia).** Demuestra los seis pasos con tres personas que rotan los roles de autor, revisor y verificador. Es el escenario 01, «Funcionalidad nueva», de la guía práctica de GitHub flow de Lab-Documentos (`Guia-Practica-GitHubFlow.md:L338-L418`; la rotación, `L130-L145`). Usa la aplicación de práctica de ese laboratorio, no el caso de estudio. Precondiciones: su escenario 00 terminado, con `main` protegida (`L347-L350`). De ese escenario 00, el caso toma el repositorio y la rama protegida; el pipeline, la secuencia automática de compilar y probar que ese escenario configura, queda para [U-N6.6](#u-n6-6). Resultado esperado: un PR aprobado e integrado y la rama borrada; la guía da los pasos y no trae una salida capturada. Dónde: `Guides/GitFlow/Git-Flow-Guides/GitHubFlow-Practice-Guide/Guia-Practica-GitHubFlow.md`, en el repositorio público Lab-Documentos, revisión `19fa5b9`.

**EJ-N6.3, la rama corta (ver [T-N6.1.1](#t-n6-1-1)).** Bruno agrega el proveedor de PostgreSQL en una rama, y Carla la integra. El nombre sigue la convención `feature/` con el número de la tarea adelante, que usa la guía práctica (`L376-L379`); la documentación de GitHub sólo pide un nombre corto y descriptivo.

```bash
git switch -c feature/2-acceso-postgresql      # crea la rama y se pasa a ella
# ... Bruno hace el cambio (en el ejemplo, aplica cambios/0001-acceso-postgresql.patch)
git add -A
git commit -m "Agrega el proveedor de PostgreSQL y su aviso de terceros"
git log --oneline main..feature/2-acceso-postgresql   # lo que la rama tiene y main no
git switch main
git merge --no-ff feature/2-acceso-postgresql -m "Integra feature/2-acceso-postgresql (revisó Carla Ruiz)"
git branch -d feature/2-acceso-postgresql
```

`--no-ff` deja un commit de integración aunque no haga falta: «create a merge commit in all cases, even when the merge could instead be resolved as a fast-forward» ([git-scm.com, *git-merge*](https://git-scm.com/docs/git-merge), 2026-12-09). El *fast-forward* es el caso en que `main` no avanzó desde que salió la rama: git sólo corre `main` hasta el último commit de la rama, sin commit nuevo, y en la historia no queda rastro de la rama. Con `--no-ff`, la historia muestra que hubo una rama y quién la integró. Resultado capturado: `main..feature/2-acceso-postgresql` lista un solo commit; el merge responde «Merge made by the 'ort' strategy.» con `2 files changed, 8 insertions(+)`; y `git branch -d` responde «Deleted branch feature/2-acceso-postgresql (was f33031e).». La historia en forma de grafo está en [T-N6.1.1](#t-n6-1-1).

**Lo que este ejemplo no muestra.** La integración se hizo en local. En GitHub, el paso 4 del ejemplo, la integración, se hace desde el PR, con la revisión de Carla registrada y el merge desde el PR: se captura cuando se publique el repositorio de guías, y hasta entonces esta guía no describe su salida. Dónde: `Ejemplos/Complementos/Entorno/EJ-N6.3/SALIDA.md`, §2 a §4.

#### 5. Preguntas guía

- Tu tarea va a llevar unas 20 horas: ¿cómo la partís para que cada rama respete las 8 h del Plan, y qué integra cada parte?
  *Pista:* parte 1, el límite de tamaño del Plan; parte 3, la fila E7, y la última fila de la parte 6.
- Te piden revisar un PR que toca el esquema de la base: ¿cuántos revisores necesita según el Plan, y qué mirás antes de aprobar?
  *Pista:* parte 1, la revisión que pide el Plan, y el campo «Revisores» de la plantilla del anexo.
- Una rama lleva diez días abierta: ¿qué riesgo corre, y qué hacés con ella?
  *Pista:* parte 1, los 7 días corridos; parte 2, el «qué no es» del segundo bloque, y la primera fila de la parte 6.
- ¿Cuándo no aplica? En la prueba exploratoria: el Plan de Trabajo la acota a «≤ 4 h en rama sin integrar». Esa rama no entra a `main`: lo que se aprende de ella entra después, como un cambio nuevo, con su propia rama corta.
  *Pista:* parte 6, los antipatrones: integrar la prueba exploratoria.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una rama `ana` que vive todo el cuatrimestre | Una rama por tarea, `feature/2-acceso-postgresql`, borrada al integrarse |
| El autor aprueba e integra su propio PR | Otra persona revisa; `main` protegida exige la aprobación si el plan lo hace cumplir ([T-N14.6.4](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-4)) |
| Un PR con 40 archivos «para no abrir tantos» | Un PR que se revisa en el día; si no, se parte |

**Antipatrones.** Escribir directo en `main`; dejar ramas integradas sin borrar; usar ramas de versión (`release/…`) sin necesitarlas; integrar la prueba exploratoria «porque ya anda».

**Puntos clave.**
- `main` siempre anda; todo cambio llega por una rama corta y un PR revisado.
- Rama de 8 h de trabajo y 7 días corridos como máximo; un revisor. Son dos, uno de ellos el referente, si el cambio toca esquema, seguridad o capas, o si es del primer incremento.
- Integrada la rama, se borra.
- No es GitFlow: el proyecto no mantiene varias versiones a la vez.

#### 7. Anexo

Plantilla comentada de la descripción de un PR:

```markdown
## Qué cambia            <!-- ¿Qué tarea cierra, en una frase? -->
## Cómo se prueba        <!-- ¿Qué tiene que hacer el revisor para verlo andar? -->
## Avisos de terceros    <!-- ¿Agrega un componente? ¿Está su fila en THIRD-PARTY-NOTICES.md? -->
## Revisores             <!-- ¿Toca esquema, seguridad o capas, o es del primer incremento? Entonces, dos (uno, el referente). -->
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Nombre de la rama | ¿Qué tarea es, y se entiende sin abrir el tablero? |
| Qué cambia | ¿Qué criterio de aceptación cumple? |
| Cómo se prueba | ¿Qué orden corre el revisor, y qué tiene que ver? |
| Revisores | ¿El cambio pide uno o dos? Si son dos, ¿está el referente? |

**Lista de verificación.**
- [ ] La rama salió de `main` actualizada y no supera las 8 h de trabajo ni los 7 días.
- [ ] `git log --oneline main..<rama>` muestra sólo los commits de esta tarea.
- [ ] Revisó otra persona; dos, uno de ellos el referente, si toca esquema, seguridad o capas, o si es del primer incremento.
- [ ] Integrada, la rama se borró.

**Fuentes.**
- docs.github.com: [*GitHub flow*](https://docs.github.com/en/get-started/using-github/github-flow), [*About pull requests*](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests) y [*About protected branches*](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches); git-scm.com: [*git-merge*](https://git-scm.com/docs/git-merge) y [*gitglossary*](https://git-scm.com/docs/gitglossary). Consultadas el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/GitFlow/Git-Flow-Guides/GitHubFlow-Practice-Guide/Guia-Practica-GitHubFlow.md` y `Guides/GitFlow/Estandares-Modelo-Ramas-Guide/Estandares-Modelo-Ramas.md`.
- Repositorio de guías: `Ejemplos/Complementos/Entorno/EJ-N6.3/` (`SALIDA.md`, pasos 3 a 5).

<a id="t-n6-1-3"></a>
### T-N6.1.3 Secretos y `.gitignore`

Marca PPS: esencial · Escenarios: E4, E7 · Ejemplos: EJ-N6.3 (AC, con `SALIDA.md`; ver [T-N6.1.1](#t-n6-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A dejar fuera del repositorio la contraseña de la base y lo que genera la compilación, y a ver cómo git se niega a versionarlos.

**Qué se necesita.** El repositorio de [T-N6.1.1](#t-n6-1-1).

Cuando la rama viaja a GitHub, viaja todo lo que está en sus commits. Si entre ellos hay un archivo con la contraseña de la base, la tiene cualquiera que clone, y queda en la historia aunque después se borre. El Plan de Trabajo de la PPS pide «secretos fuera del repositorio» y, aparte, propone que el repositorio sea privado: una cosa no reemplaza a la otra. Esta sección muestra dónde va la contraseña y cómo `.gitignore` impide subirla por error.

#### 2. Definición

**¿Dónde va la contraseña de la base si el repositorio no puede tenerla?**

**Respuesta: en un archivo `.env` local, que cada integrante crea en su computadora y que git ignora; el programa la lee como variable de entorno.**

Una **variable de entorno** es un valor con nombre que el sistema operativo le pasa al programa cuando lo arranca, por ejemplo `POSTGRES_PASSWORD`. Resuelve que la clave esté donde se usa y no viaje con el clon. Lo que sí viaja es `.env.example`: los mismos nombres, sin secretos, para que quien clona sepa qué completar. La clave va vacía; el usuario y el nombre de la base, que no son secretos, pueden llevar un valor de ejemplo. **Qué no es:** un archivo de configuración versionado con la clave «de prueba». Esa clave termina siendo la de todos, y queda en la historia. Tampoco alcanza con un repositorio privado: el Plan pide las dos cosas. Dónde vive el secreto cuando corre la API y cómo lo lee el código es de [T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2); esta sección dice qué no entra al repositorio.

**¿Cómo le digo a git qué archivos no tiene que guardar nunca, aunque estén en la carpeta?**

**Respuesta: con `.gitignore`, un archivo versionado que lista patrones de archivos y carpetas que git no agrega.**

«A `gitignore` file specifies intentionally untracked files that Git should ignore» ([git-scm.com, *gitignore*](https://git-scm.com/docs/gitignore), consultado el 2026-12-09). En el caso, ignora `.env` y lo que genera la compilación, `bin/` y `obj/`, que cada computadora vuelve a generar. **Qué no es:** un borrado. Si un archivo ya estaba en un commit, `.gitignore` no lo saca: «Files already tracked by Git are not affected» (*gitignore*, 2026-12-09). Para dejar de seguirlo hay que sacarlo del índice con `git rm --cached` (misma página). Y si era una clave, ya se filtró: GitHub indica «first revoke or rotate the secret», es decir, darla de baja o cambiarla ([docs.github.com, *Removing sensitive data from a repository*](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository), 2026-12-09).

Lo mismo vale para los datos: el Plan de Trabajo pide «datos reales fuera del repo o conjunto ficticio». El artefacto de esta sección, un `.gitignore` y un `.env.example`, lo usa la pregunta siguiente: con lo que sí entra, ¿cómo sabe quien lo recibe de quién es cada parte? ([T-N6.1.4](#t-n6-1-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | En la otra computadora, el primer paso después de clonar es copiar `.env.example` a `.env` y completar la clave: el clon no la trae | C3: en el compromiso, la contraseña de la base; la clave de firma de tokens es de la guía 1 ([U-N3.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-5)) |
| E7 | La regla se fija antes del primer commit: el `.gitignore` entra en el commit inicial | C1: igual en las líneas B y C; en la línea C, la especificación tampoco lleva claves ni datos reales |
| E1, E2 | No aplica como escenario propio: la API que da de alta tramos y bacheos lee la misma variable ([T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2)) | — |
| E3, E5, E6 | No aplica: no agregan secretos al repositorio | — |

#### 4. Ejemplos concretos

**EJ-N6.3, secretos fuera (ver [T-N6.1.1](#t-n6-1-1)).** Demuestra que `.env` queda fuera y que git rechaza agregarlo. La clave `clave-local-de-prueba` es ILUSTRATIVO. Los tres archivos que se escriben a mano:

```gitignore
# Lo que no entra al repositorio.

# Secretos locales: .env tiene las claves de tu equipo. La plantilla .env.example sí entra.
.env

# Lo que genera la compilación de .NET: se vuelve a generar en cada equipo.
bin/
obj/

# Configuración personal de los editores.
.vs/
.vscode/
*.user
```

```bash
# .env.example — Plantilla de las variables de entorno del caso. Copiala a .env y completá los valores.
# .env no se versiona (ver .gitignore); esta plantilla sí, y nunca lleva claves.
POSTGRES_USER=viales
POSTGRES_PASSWORD=
POSTGRES_DB=viales
```

```csharp
// src/Viales.Consola/Program.cs
// La clave de la base llega por una variable de entorno, nunca desde el repositorio.
var clave = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");

Console.WriteLine(string.IsNullOrEmpty(clave)
    ? "Falta POSTGRES_PASSWORD: copiá .env.example a .env y completalo."
    : "POSTGRES_PASSWORD está definida (el valor no se muestra).");
```

En `.env.example`, la primera línea del archivo real es el comentario, sin el nombre del archivo; aquí se agregó para ubicarlo. Los nombres de las variables son los mismos que lee la imagen de PostGIS de [U-N6.2](#u-n6-2). La consola se crea con `dotnet new console`; su `.csproj` lo genera la plantilla y no se copia aquí.

Pasos y resultado capturado:

```bash
cp .env.example .env          # y se completa POSTGRES_PASSWORD
dotnet build src/Viales.Consola -nologo -v q                                         # compila una vez
dotnet run --project src/Viales.Consola --no-build                                   # sin cargar .env
(set -a; . ./.env; set +a; dotnet run --project src/Viales.Consola --no-build)     # con .env cargado
git status --short --ignored
git check-ignore -v .env src/Viales.Consola/bin src/Viales.Consola/obj
```

`--no-build` hace que `dotnet run` use lo que ya compiló `dotnet build`, sin volver a compilar. Sin cargar `.env`, la consola escribe «Falta POSTGRES_PASSWORD: copiá .env.example a .env y completalo.»; con el archivo cargado, «POSTGRES_PASSWORD está definida (el valor no se muestra).». En bash, `set -a` hace que las variables que se leen de `.env` pasen al programa. `git status --short --ignored` marca con `!!` lo ignorado: `.env`, `src/Viales.Consola/bin/` y `src/Viales.Consola/obj/`. Y `git check-ignore -v` dice qué línea del `.gitignore` ignora cada uno:

```text
.gitignore:4:.env	.env
.gitignore:7:bin/	src/Viales.Consola/bin
.gitignore:8:obj/	src/Viales.Consola/obj
```

**La falla provocada.** Si alguien intenta versionar el `.env`, git lo rechaza y sale con código 1, el número que devuelve una orden al terminar: 0 dice que salió bien.

```text
$ git add .env
The following paths are ignored by one of your .gitignore files:
.env
hint: Use -f if you really want to add them.
hint: Turn this message off by running
hint: "git config advice.addIgnoredFile false"
[rc=1]
```

`git status --short`, después, no muestra nada: no queda nada preparado para el próximo commit. ⚠ **Trampa:** la pista ofrece `-f`, que fuerza el agregado. Con un `.env`, la respuesta correcta es no usarla. Cómo se carga el `.env` en PowerShell no se corrió en esta guía: SIN VERIFICAR. Dónde: `Ejemplos/Complementos/Entorno/EJ-N6.3/SALIDA.md`, §4, paso 2.

#### 5. Preguntas guía

- ¿Qué archivo de este cambio no debería estar en el repositorio? Mirá `git status --short` antes de cada commit y respondé por cada línea.
  *Pista:* parte 4, la salida de `git status --short --ignored` y de `git check-ignore`; el anexo, la pregunta de cada patrón.
- Encontrás `Password=…` en un `appsettings.json` que ya está en `main`: ¿qué hacés primero, y por qué agregar el archivo a `.gitignore` no alcanza?
  *Pista:* parte 2, el «qué no es» del segundo bloque, y la última fila de la parte 6.
- Un compañero nuevo clona y la aplicación dice que falta una variable: ¿dónde tendría que encontrar qué variables hacen falta?
  *Pista:* parte 2, el primer bloque, `.env.example`; parte 3, la fila E4.
- ¿Cuándo no aplica? A los valores que no son secretos ni dependen de cada computadora, como el nombre de la base del ejemplo: pueden ir en el repositorio. La regla es para lo que, filtrado, deja entrar a alguien.
  *Pista:* parte 2, el primer bloque: qué lleva `.env.example` además de la clave vacía.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `appsettings.json` versionado con la contraseña «de prueba» | `.env.example` versionado sin secretos, con la clave vacía; `.env` ignorado |
| «El repo es privado, no pasa nada» | Secretos fuera aun con repositorio privado, como pide el Plan |
| Se agregó `.env` al `.gitignore` después de commitearlo, y listo | Se cambió la clave, se sacó el archivo del índice con `git rm --cached` y recién entonces se ignoró |

**Antipatrones.** Usar `git add -f` para «arreglar» el rechazo; imprimir la clave en la consola para ver si llegó; versionar `bin/` y `obj/`; copiar datos reales del organismo «para probar».

**Puntos clave.**
- La clave vive en `.env`, local; el repositorio lleva `.env.example`, sin secretos.
- `.gitignore` evita que entre, pero no saca lo que ya entró.
- Una clave que llegó a un commit se da por filtrada: se cambia.
- Repositorio privado y secretos fuera son dos reglas distintas.

#### 7. Anexo

Plantilla comentada (la de `.gitignore` toma las preguntas del anexo A.18 de la guía de metodología de entorno de Lab-Documentos, `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md:L3096-L3108`, revisión `19fa5b9`):

```gitignore
# ¿Qué archivo tiene claves de esta computadora?        -> .env
.env
# ¿Qué genera la compilación dentro del árbol?          -> bin/, obj/
bin/
obj/
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Cada patrón de `.gitignore` | ¿Qué se genera, o qué es personal de esta computadora? |
| Cada variable de `.env.example` | ¿Qué nombre lee el programa, y qué valor tiene que poner cada uno? |
| El valor en `.env.example` | ¿Es un secreto? Entonces, vacío: no hay nada después del `=`. Si no lo es, ¿sirve de ejemplo? |

**Lista de verificación.**
- [ ] `.gitignore` entra en el commit inicial, con `.env`, `bin/` y `obj/`.
- [ ] `.env.example` lista todas las variables, y las claves van vacías.
- [ ] `git status --short --ignored` marca `!!` en `.env`.
- [ ] `git add .env` es rechazado.

**Fuentes.**
- git-scm.com: [*gitignore*](https://git-scm.com/docs/gitignore); docs.github.com: [*Removing sensitive data from a repository*](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository). Consultadas el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`), anexo A.18.
- Repositorio de guías: `Ejemplos/Complementos/Entorno/EJ-N6.3/` (`repo/.gitignore`, `repo/.env.example`, `SALIDA.md`, paso 2).

<a id="t-n6-1-4"></a>
### T-N6.1.4 Licencia, autoría, avisos

Marca PPS: esencial · Escenarios: E4, E7 · Ejemplos: EJ-N6.3 (AC, con `SALIDA.md`; ver [T-N6.1.1](#t-n6-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A declarar en el repositorio, desde el primer commit, bajo qué licencia se usa el código, quiénes lo escribieron y qué componentes de terceros trae, y a sumar el aviso en la misma rama que agrega un componente.

**Qué se necesita.** El repositorio de [T-N6.1.1](#t-n6-1-1) y la rama corta de [T-N6.1.2](#t-n6-1-2).

El sistema lo va a recibir el organismo, y va a seguir usándolo cuando los practicantes ya no estén. Para usarlo, modificarlo o instalarlo en otra computadora necesita saber dos cosas: con qué permiso puede usar el código propio y qué condiciones traen las piezas ajenas. El Plan de Trabajo de la PPS lo pide desde el inicio: «licencia, autores y atribución desde el primer aporte». Esta sección arma los tres archivos y muestra cómo crece el de avisos cuando entra una dependencia.

#### 2. Definición

**¿Cómo sabe quien recibe el sistema de quién es cada parte y bajo qué licencia?**

**Respuesta: por tres archivos en la raíz del repositorio, uno por cada parte de la pregunta: la licencia del código propio, los autores y los avisos de terceros.**

Los tres se leen sin git y sin preguntarle a nadie. Las tres preguntas que siguen arman uno cada una.

**¿Cómo sabe quien recibe el sistema con qué permiso puede usar, cambiar y redistribuir el código que escribimos?**

**Respuesta: por la licencia, el archivo `LICENSE` en la raíz del repositorio.**

Resuelve que el permiso esté escrito y no dependa de preguntarle a nadie. El Plan pide que todo lo que se entrega tenga una licencia aprobada por la OSI (Open Source Initiative, la organización que mantiene la lista de licencias de código abierto). El ejemplo usa MIT, que la OSI muestra como «Open Source Initiative Approved License» ([opensource.org, *The MIT License*](https://opensource.org/license/mit), consultado el 2026-12-09); el Plan no fija cuál, así que la elección es criterio de esta guía. **Qué no es:** la licencia de las herramientas de desarrollo, como git, que se usan para construir pero no se entregan.

**¿Cómo queda escrito quiénes hicieron el sistema, más allá de la historia de git?**

**Respuesta: en un archivo de autores, `AUTHORS.md`, con nombre, correo y rol de cada uno.**

Resuelve el «autores» del Plan en un lugar que se lee sin git. **Qué no es:** el autor de cada commit, que registra quién cambió cada línea ([T-N6.1.1](#t-n6-1-1)). El archivo dice quién es parte del equipo; la historia, quién hizo qué. El nombre `AUTHORS.md` es criterio de esta guía: el Plan pide los autores, no el nombre del archivo.

**¿Cómo sabe quien recibe el sistema qué piezas ajenas trae, y qué condiciones tiene cada una?**

**Respuesta: por el archivo de avisos de terceros, `THIRD-PARTY-NOTICES.md`: una fila por componente, con su versión y su licencia, verificada en su fuente.**

Resuelve la «atribución». El Plan lo dice con estas palabras: los componentes que fijen los practicantes quedan «Registrados en el archivo de avisos de terceros», con licencia «verificada en su fuente oficial». También pide conservar los avisos de lo que se entrega: .NET (MIT) y la imagen de la base, PostgreSQL y PostGIS («Conservar los avisos / ver GPL»). **Qué no es:** la lista de paquetes del `.csproj`. Esa lista trae sólo lo que pediste; un paquete trae otros, y esos también se entregan.

El artefacto de esta sección, un repositorio que declara licencia, autores y avisos, es el que se clona en [U-N6.2](#u-n6-2) y [U-N6.3](#u-n6-3) y el que recibe el organismo.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | Quien instala en otra computadora sabe qué está instalando y con qué condiciones; la imagen de la base, PostgreSQL con PostGIS, suma su fila cuando entra al repositorio del caso, con la misma regla | C3: en el compromiso, .NET, el proveedor de PostgreSQL y la imagen de la base; lo que sumen los Bloques 1 y 2, el alcance que sigue al compromiso de 60 h, en la rama que lo agrega |
| E7 | Los tres archivos van en el commit inicial, antes del primer código | C1: igual en las líneas B y C. En la línea C, si un asistente propone un paquete, el aviso lo verifica una persona |
| E1, E2 | No aplica como escenario propio: cada paquete que agreguen sus ramas suma su fila, con este mismo mecanismo | — |
| E3, E5, E6 | No aplica: QGIS es una herramienta del técnico y no se entrega con el sistema | — |

#### 4. Ejemplos concretos

**EJ-N6.3, licencia, autores y avisos (ver [T-N6.1.1](#t-n6-1-1)).** Demuestra los tres archivos en el commit inicial y el aviso que entra con la dependencia, en la misma rama. `LICENSE` es el texto MIT: el de la licencia de .NET, que la corrida leyó (`SALIDA.md`, §5), con la línea de copyright cambiada según el formato de opensource.org, «Copyright <YEAR> <COPYRIGHT HOLDER>». La línea del ejemplo:

```text
Copyright (c) 2026 Los autores del repositorio del caso (ver AUTHORS.md)
```

El resto del texto se copia sin cambios: está completo en `repo/LICENSE`. Los dos archivos que se escriben a mano, en su estado del commit inicial:

```markdown
# Autores

Quienes aportaron a este repositorio. Los nombres y los correos son ILUSTRATIVO: los del ejemplo son inventados.

| Nombre | Correo | Rol en el equipo |
| --- | --- | --- |
| Ana Gómez | ana.gomez@example.com | practicante |
| Bruno Díaz | bruno.diaz@example.com | practicante |
| Carla Ruiz | carla.ruiz@example.com | practicante |
```

```markdown
# Avisos de terceros

Los componentes de terceros que este repositorio usa y entrega, con su licencia. Cada componente nuevo entra en la misma rama que lo agrega.

| Componente | Versión | Licencia | Dónde se verificó | Se entrega |
| --- | --- | --- | --- | --- |
| .NET (runtime `Microsoft.NETCore.App`) | 10.0.14, el que trae el SDK 10.0.403 | MIT | `LICENSE.txt` de la instalación de .NET | sí, con la aplicación |
```

El *runtime* es la parte de .NET que ejecuta la aplicación y viaja con ella; el SDK, además, compila, y queda en la computadora de desarrollo. La versión 10.0.14 salió de `dotnet --list-runtimes` en la misma imagen (`SALIDA.md`, §5).

**La rama que agrega un componente.** Bruno suma el proveedor de PostgreSQL para Entity Framework Core en el `.csproj` de la consola. Entity Framework Core (EF Core) es la biblioteca de .NET que guarda y lee objetos en tablas de una base, y se ve en la guía 1; el proveedor es el paquete que le permite hablar con PostgreSQL en particular. Aquí sólo importa como dependencia nueva:

```xml
  <ItemGroup>
    <!-- Sin versión: la fija Directory.Packages.props, en la raíz. -->
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" />
  </ItemGroup>
```

La versión, 10.0.3, la fija `Directory.Packages.props`, en la raíz ([T-N6.1.1](#t-n6-1-1)). Qué versión elegir y cuándo cambiarla lo trabaja la guía 1 ([T-N1.7.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-3)); no hace falta para esta unidad. Para saber qué entra de verdad, se listan también los paquetes que trae ese paquete, los transitivos:

```bash
dotnet list src/Viales.Consola package --include-transitive
```

Resultado capturado: un paquete pedido, `Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3`, y catorce transitivos: `Npgsql 10.0.3` y trece `Microsoft.*` en la versión 10.0.4. La licencia de cada uno se leyó en el `.nuspec`, el archivo de descripción que trae cada paquete en la caché de NuGet, la carpeta donde NuGet guarda lo que descarga: `PostgreSQL` para los dos de Npgsql y `MIT` para los trece de Microsoft. Con eso, Bruno suma tres filas al archivo de avisos, en el mismo commit que la dependencia:

```markdown
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.3 | PostgreSQL | `<license>` del paquete NuGet | sí, con la aplicación |
| Npgsql (dependencia del anterior) | 10.0.3 | PostgreSQL | `<license>` del paquete NuGet | sí, con la aplicación |
| Microsoft.EntityFrameworkCore y Microsoft.Extensions.* (13 paquetes, dependencias del proveedor) | 10.0.4 | MIT | `<license>` de cada paquete NuGet | sí, con la aplicación |
```

Resultado capturado: `git diff --stat` muestra 3 líneas en `THIRD-PARTY-NOTICES.md` y 5 en el `.csproj`, en el mismo cambio; el build da 0 errores, y `git blame` atribuye las líneas 8 a 10 del archivo de avisos a Bruno ([T-N6.1.1](#t-n6-1-1)). Las versiones de la tabla son las que mostró `dotnet list`, no las que uno supone: por eso se listan. Dónde: `Ejemplos/Complementos/Entorno/EJ-N6.3/`: `repo/LICENSE`, `repo/AUTHORS.md`, `repo/THIRD-PARTY-NOTICES.md`, `cambios/0001-acceso-postgresql.patch` y `SALIDA.md`, §4 (paso 3) y §5.

#### 5. Preguntas guía

- ¿Qué componente nuevo de este cambio va al archivo de avisos de terceros? Respondé con la salida de `dotnet list … --include-transitive`, no de memoria.
  *Pista:* parte 4, la rama que agrega un componente y su lista con `--include-transitive`; la última fila de la parte 6.
- Te pasan un repositorio sin `LICENSE`: ¿qué puede hacer el organismo con ese código, y qué le falta saber?
  *Pista:* parte 2, el primer y el segundo bloque.
- Un compañero agrega una biblioteca de JavaScript al panel: ¿dónde verificás su licencia, y en qué rama entra su fila?
  *Pista:* parte 2, el cuarto bloque, y la primera fila de la parte 6.
- ¿Cuándo no aplica? A las herramientas que no se entregan, como git, el editor o QGIS: se usan para construir y no van en el archivo de avisos.
  *Pista:* parte 2, el «qué no es» del segundo bloque; parte 3, la fila E3, E5, E6.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Los avisos se juntan al final, «antes de entregar» | Cada componente entra con su fila, en la rama que lo agrega |
| La fila dice «Npgsql, licencia libre» | Versión exacta, licencia por su identificador (`PostgreSQL`, `MIT`) y dónde se verificó |
| Sólo los paquetes del `.csproj` | También los transitivos que trae cada uno |

**Antipatrones.** Copiar una licencia sin cambiar la línea de copyright; poner en el archivo de avisos herramientas que no se entregan; anotar la versión «que debería ser» en lugar de la que resolvió el build.

**Puntos clave.**
- Licencia, autores y avisos van desde el primer commit.
- La licencia de lo que se entrega es una aprobada por la OSI; cuál, no la fija el Plan.
- El aviso entra en la misma rama que el componente, con versión, licencia y fuente.
- Un paquete trae otros: se listan con `--include-transitive`.

#### 7. Anexo

Plantilla comentada de una fila del archivo de avisos:

```markdown
| Componente | Versión | Licencia | Dónde se verificó | Se entrega |
| --- | --- | --- | --- | --- |
| <nombre exacto> | <la que resolvió el build> | <identificador: MIT, PostgreSQL…> | <archivo o página de la fuente oficial> | <sí, con la aplicación / sí, imagen de la base> |
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Componente | ¿Cómo se llama el paquete o la imagen, tal como lo nombra su fuente? |
| Versión | ¿Qué versión resolvió el build (`dotnet list … --include-transitive`)? |
| Licencia | ¿Qué identificador declara la fuente oficial (el `<license>` del `.nuspec`, el `LICENSE` de la imagen)? ¿Qué condición pone al entregarlo: conservar el aviso, o algo más, como la GPL de PostGIS? |
| Dónde se verificó | ¿En qué archivo o página la leíste? Si es una página, ¿cuál es su URL? |
| Se entrega | ¿Viaja con lo que recibe el organismo, o es sólo de desarrollo? |

**Lista de verificación.**
- [ ] `LICENSE`, `AUTHORS.md` y `THIRD-PARTY-NOTICES.md` están en el commit inicial.
- [ ] La licencia es una aprobada por la OSI, con la línea de copyright propia.
- [ ] Cada componente que se entrega tiene su fila, transitivos incluidos.
- [ ] La fila entró en la misma rama que el componente (`git blame` lo muestra).

**Fuentes.**
- opensource.org: [*The MIT License*](https://opensource.org/license/mit), consultada el 2026-12-09.
- Repositorio de guías: `Ejemplos/Complementos/Entorno/EJ-N6.3/` (`repo/LICENSE`, `repo/AUTHORS.md`, `repo/THIRD-PARTY-NOTICES.md`, `cambios/0001-acceso-postgresql.patch`, `SALIDA.md`, §4 y §5).

<a id="u-n6-2"></a>
## U-N6.2 Contenedores, imágenes, volúmenes

Marca PPS: esencial

**Qué es.** El caso de estudio guarda sus tramos en PostgreSQL con PostGIS. Tres practicantes necesitan esa misma base en tres computadoras, y una cuarta la necesita el día de la demostración. Esta unidad enseña a tenerla en el equipo propio sin instalarla, igual que en los equipos de los compañeros: un contenedor creado desde una imagen con versión, y los datos en un volumen que sobrevive al contenedor. Levantar la base junto con la API y el panel con una sola orden no es de esta unidad: está en [U-N6.5](#u-n6-5).

**Para quién.** El practicante que arma la base del caso antes de la guía 1, y en primer lugar el referente de «contenedores y base» del equipo: el que levanta el sistema en otra computadora (escenario E4, demostrar el sistema en una computadora que nunca lo tuvo; [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)) y da de alta el primer tramo (E1). También quien llega desde otra guía: la guía 1 la pide para conectarse a la base ([U-N2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2)); la guía 4, para correr sus ejemplos (apertura de [U-N11.4](../04-Agentes/Agentes.md#u-n11-4)); la guía 6, para montar el servidor Ollama local ([T-N12.3.5](../06-Capa-IA/Capa-IA.md#t-n12-3-5)); la guía 7, sólo para sus ejercicios ([U-N13.5](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-5)); y el complemento de Mapas, para conectar QGIS ([U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3)).

**Qué deja.** Levantar PostGIS en un contenedor con un volumen nombrado, borrar ese contenedor, crear otro con el mismo volumen y mostrar que el tramo sigue ahí. Y mostrar también que, sin el volumen, el tramo no sigue. Se comprueba reproduciendo EJ-N6.6 contra su `SALIDA.md`, y con el punto 3 de la definición de terminado del Plan de Trabajo de la PPS: la «integración contra PostGIS» necesita una base que exista y que persista.

**Qué hay que saber antes.** [U-N6.1](#u-n6-1) (este complemento, «Git y ramas cortas»): repositorio y clon, para bajar los ejemplos. Además, dos cosas que ninguna unidad del temario enseña y que se dan por sabidas: abrir una terminal y correr una orden, e instalar el motor de contenedores siguiendo su documentación oficial. Cuál motor y con qué licencia lo dice [T-N6.2.4](#t-n6-2-4).

**Temas.** [T-N6.2.1 Contenedor frente a VM](#t-n6-2-1) · [T-N6.2.2 Imagen de PostGIS](#t-n6-2-2) · [T-N6.2.3 Volumen y bind mount](#t-n6-2-3) · [T-N6.2.4 El motor](#t-n6-2-4)

<a id="t-n6-2-1"></a>
### T-N6.2.1 Contenedor frente a VM

Marca PPS: esencial · Escenarios: E4, E1 · Ejemplos: EJ-N6.4 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir un contenedor de una máquina virtual, y a decir qué deja fijo una imagen y qué no.

**Qué se necesita.** Una terminal y un motor de contenedores instalado ([T-N6.2.4](#t-n6-2-4)).

Si cada practicante instala PostgreSQL con PostGIS en su computadora, quedan tres instalaciones que, con el tiempo, difieren en la versión y en la configuración. El contenedor evita instalar: corre un programa ya empaquetado, con sus bibliotecas, como un proceso aislado del resto de la computadora. Esta sección define el contenedor y la imagen y los separa de la máquina virtual. Después muestra, con una salida capturada, dónde está el límite: la imagen fija el sistema y las herramientas, pero no lo que se le pasa desde afuera. El contenedor que sale de aquí se vuelve durable en [T-N6.2.3](#t-n6-2-3).

#### 2. Definición

Tres términos de apoyo:
- el **kernel** es el núcleo del sistema operativo, la parte que reparte la memoria, los procesos y los archivos entre los programas;
- el **anfitrión** (*host*) es la computadora donde corre el motor de contenedores;
- una **VM** (*virtual machine*, máquina virtual) es una computadora simulada por software.

**¿Cómo hago que la base corra igual en mi equipo y en el de un compañero, sin instalarla en ninguno de los dos?**

**Respuesta: con un contenedor, un proceso que corre aislado y arranca desde un paquete ya armado.**

Resuelve que el programa no dependa de lo que tiene instalado cada computadora. La documentación de Docker lo define así: «A container is an ordinary process on your computer, such as a Node.js server, that runs in isolation». Ese proceso ve «its own processes, its own network interfaces, and its own hostname» ([docs.docker.com, *What is a container?*](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-a-container/), consultado el 2026-12-09). **Qué no es:** una máquina virtual. Cada VM «boots its own complete operating system, including its own kernel». El contenedor, en cambio, «It's still a process, so every container on a machine shares that machine's kernel», y no hay sistema operativo que arrancar (misma página).

**¿De dónde sale todo lo que ese proceso aislado necesita para arrancar, y por qué es lo mismo en las dos computadoras?**

**Respuesta: de una imagen, un paquete que no cambia una vez construido.**

«An image is a package of everything a container needs to start», e «Images are immutable. Once built, an image never changes»: diez contenedores creados desde la misma imagen «start from exactly the same files» ([docs.docker.com, *What is an image?*](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-an-image/), 2026-12-09). **Qué no es:**
- **El contenedor.** La imagen es el molde y no corre. El contenedor es el proceso que se crea desde ella, y se puede borrar sin tocar la imagen.
- **La etiqueta.** La etiqueta es el nombre que se escribe después de los dos puntos: `18-3.7` en `postgis/postgis:18-3.7`. La guía de entorno de Lab-Documentos la define como «Nombre legible que apunta a una imagen», y avisa que «Es mutable: el publicador la mueve». La imagen no cambia, pero la etiqueta puede pasar a apuntar a otra imagen. Qué se hace con eso está en [T-N6.3.4](#t-n6-3-4).

**¿Qué puede seguir distinto entre dos equipos aunque los dos usen la misma imagen?**

**Respuesta: lo que entra desde afuera del contenedor: los archivos que se le montan y la configuración del anfitrión.**

En el laboratorio, una imagen fijada fijó el sistema operativo, glibc (la biblioteca básica de C del sistema), el SDK y git. **No** fijó «los bytes del fuente montado (un `.cs` en cp1252 falla igual)» ni «la configuración global de git del host» (`N5X/README.md:L11`). Montar es hacer visible una carpeta del anfitrión dentro del contenedor ([T-N6.2.3](#t-n6-2-3)). **Qué no es:** «el entorno entero». El contenedor fija lo que trae la imagen. Lo que llega del repositorio llega tal como está en el disco, y eso se fija en [U-N6.3](#u-n6-3).

```mermaid
flowchart LR
  I["imagen postgis/postgis:18-3.7<br/>(no cambia)"] -->|crea| A["contenedor A<br/>(proceso aislado)"]
  I -->|crea| B["contenedor B<br/>(proceso aislado)"]
  A --> K["kernel del anfitrión<br/>(uno, compartido)"]
  B --> K
  V["máquina virtual"] --> SO["sistema operativo completo,<br/>con su propio kernel"]
```

El artefacto de esta sección es un contenedor que corre la base. Y abre dos preguntas: de qué imagen sale un PostgreSQL con PostGIS ([T-N6.2.2](#t-n6-2-2)), y qué pasa con sus datos cuando el contenedor se borra ([T-N6.2.3](#t-n6-2-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La base donde se registra el tramo corre en un contenedor. La API de la guía 1 se conecta a ella como a cualquier PostgreSQL | C3: en el compromiso, la base se usa sin datos espaciales; en el Bloque 1 del Plan, el de la geometría y el mapa, se suma la geometría, con la misma imagen |
| E2 | Igual que en E1: el bacheo se guarda en la misma base | Ninguno |
| E4 | Es la mitad de la demostración en otra computadora: la base no se instala, se baja la imagen | En cualquier alcance es igual. Si la estación usa Windows, el motor lo trata [T-N6.2.4](#t-n6-2-4) |
| E3, E5, E6 | No aplica. Conectar QGIS a esta base es del complemento de Mapas ([U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3)), que remite aquí para levantarla. La captura sin conexión y la revisión en oficina no tocan el entorno | — |
| E7 | No aplica: del problema a las tareas no se corre nada | — |

En C1 no hay diferencia: con el desarrollo tradicional (línea B) o con SDD (línea C), la base es la misma.

#### 4. Ejemplos concretos

**EJ-N6.4 (E).** Demuestra qué fija una imagen y qué no. Usa la imagen del SDK de .NET 8 (el *SDK*, *software development kit*, es el paquete que compila y corre programas .NET), fijada por digest ([T-N6.2.2](#t-n6-2-2)), que trae siempre el mismo sistema, glibc, SDK y git. Aun así, un `.cs` guardado en otra codificación falla igual adentro, y la configuración de git del anfitrión no entra. La **codificación** es la tabla que traduce cada letra a bytes en el disco: con UTF-8, la usual hoy, la «ñ» se guarda con otros bytes que con cp1252, la de Windows en español.

Precondiciones: un anfitrión Linux con Docker, `git`, `iconv` (convierte un archivo de una codificación a otra) y `file` (dice qué codificación cree que tiene un archivo) (`N5X/README.md:L5`), y el repositorio Lab-Documentos clonado. El lector no escribe nada a mano: el guion y el fuente vienen en la carpeta. Se corre desde `N5X/`:

```bash
./e1-que-fija-el-contenedor/experimento.sh
```

Resultado esperado, la salida capturada el 2026-10-07 (`N5X/README.md:L3`):

```text
## 1. Capas que trae la imagen (fijadas por el digest)
PRETTY_NAME="Debian GNU/Linux 12 (bookworm)"
ldd (Debian GLIBC 2.36-9+deb12u14) 2.36
SDK 8.0.425
git version 2.39.5

## 2. Capa que NO fija: los bytes del código montado
$W/Program.cs: ISO-8859 text
/w/Program.cs(3,7): error CS1056: Unexpected character '�' [/w/Senal.csproj]
/w/Program.cs(4,28): error CS1056: Unexpected character '�' [/w/Senal.csproj]
/w/Program.cs(4,29): error CS1003: Syntax error, ',' expected [/w/Senal.csproj]

## 3. Capa que NO fija: la configuración de git del host
host       -> core.autocrlf = true  (origen: $W/host.gitconfig)
contenedor -> core.autocrlf = (no definido)

## 4. Mismo contenedor, mismos bytes corregidos en el repo (UTF-8)
$W/Program.cs: Unicode text, UTF-8 text
Build succeeded.
Señal recibida: ñandú, acción, pingüino
```

Cómo se lee, bloque por bloque:
1. Lo que trae la imagen.
2. El mismo `Program.cs`, guardado en cp1252 (`N5X/README.md:L11`), no compila adentro: `CS1056` es «carácter inesperado». En la salida, `file` lo informa como «ISO-8859»: el archivo es cp1252, y `file` le da el nombre de otra codificación de la misma familia.
3. El anfitrión tiene `core.autocrlf = true` y el contenedor no lo ve.
4. Con el archivo en UTF-8, el mismo contenedor compila.

La imagen es la del SDK 8, la que usó el laboratorio. El ejemplo muestra el mecanismo, no fija el SDK de las guías: ése lo fija [T-N6.3.2](#t-n6-3-2).

Dónde: `N5X/e1-que-fija-el-contenedor/` (`experimento.sh` y `fuente/`) y `N5X/salidas/E5-1-que-fija-el-contenedor.txt`, en el repositorio público Lab-Documentos, revisión `19fa5b9`. Las salidas cambiaron por última vez en el commit `68902e4`.

#### 5. Preguntas guía

- Te dicen «usá Docker y queda todo igual»: ¿qué dos cosas pueden seguir distintas entre tu equipo y el de tu compañero, aunque los dos usen la misma imagen?
  *Pista:* parte 2, el tercer bloque; parte 4, los bloques 2 y 3 de la salida de EJ-N6.4.
- ¿Qué nombre exacto de imagen les pasás a tus compañeros para que bajen la misma base? (sigue en [T-N6.2.2](#t-n6-2-2))
  *Pista:* parte 2, el segundo bloque; el nombre con su etiqueta, en la parte 2 de T-N6.2.2.
- Un compañero dice que el contenedor es «una máquina virtual liviana»: ¿qué pregunta le hacés sobre el kernel para mostrarle la diferencia?
  *Pista:* parte 2, el primer bloque y su diagrama del kernel.
- ¿Cuándo no aplica? Cuando lo que hay que correr necesita un kernel distinto del que tiene el anfitrión: el contenedor comparte el del anfitrión, y ahí hace falta una VM (criterio de esta guía, que se deduce de la cita de la parte 2).
  *Pista:* parte 2, el primer bloque, la cita de Docker y el diagrama del kernel.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Instalé PostgreSQL 18 en mi máquina; instálenlo igual» | «La base es `postgis/postgis:18-3.7`; cada uno baja esa imagen» |
| «El contenedor es una VM liviana» | «Es un proceso aislado que comparte el kernel del anfitrión» |
| «Con la misma imagen, todo es igual» | «La imagen fija el sistema y las herramientas; lo que se monta y la configuración del anfitrión, no» |

**Antipatrones.** Instalar la base a mano en cada equipo. Entrar a un contenedor a instalar algo y contar con que quede: «When a container is destroyed, the writable layer is destroyed with it» ([docs.docker.com, *Volumes*](https://docs.docker.com/engine/storage/volumes/), 2026-12-09). Culpar al contenedor por un archivo con otra codificación.

**Puntos clave.**
- El contenedor es un proceso aislado que comparte el kernel del anfitrión; la VM trae su propio sistema operativo.
- La imagen no cambia; la etiqueta que la nombra sí puede moverse.
- La imagen no fija los archivos que se le montan ni la configuración del anfitrión.

#### 7. Anexo

Ficha de «qué fija la imagen», para completar antes de decir que dos equipos tienen el mismo entorno:

| Capa | ¿La fija la imagen? | Pregunta que la completa | Cómo se comprueba (las órdenes de EJ-N6.4) |
| --- | --- | --- | --- |
| Sistema operativo y glibc | Sí | ¿Qué distribución y qué glibc trae? | `grep PRETTY_NAME /etc/os-release`; `ldd --version` |
| Herramientas (SDK, git, `psql`) | Sí | ¿Qué versión corre adentro? | `dotnet --version`; `git --version` |
| Archivos montados | No | ¿Con qué codificación y fin de línea están en el disco? | `file <archivo>` en el anfitrión |
| Configuración del anfitrión | No | ¿Qué lee el contenedor de mi configuración? | `git config --global --get core.autocrlf`, adentro y afuera |

**Lista de verificación.**
- [ ] Puedo decir con qué imagen, y con qué etiqueta, corre cada contenedor.
- [ ] Sé qué capas fija esa imagen y cuáles llegan desde el anfitrión.
- [ ] No instalé nada a mano dentro de un contenedor del que dependa el equipo.

**Fuentes.**
- docs.docker.com: [*What is a container?*](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-a-container/), [*What is an image?*](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-an-image/) y [*Volumes*](https://docs.docker.com/engine/storage/volumes/), consultadas el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`) y `Guides/Metodologia-Entorno-Desarrollo/Examples/N5-entornos-en-contenedores/` (`N5X/`), con `e1-que-fija-el-contenedor/` y su salida en `salidas/`.

<a id="t-n6-2-2"></a>
### T-N6.2.2 Imagen de PostGIS

Marca PPS: esencial · Escenarios: E4, E1 · Ejemplos: EJ-N6.6 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A elegir la imagen que trae PostgreSQL con PostGIS, a nombrarla con una etiqueta con versión y a comprobar qué versiones trae en realidad.

**Qué se necesita.** Contenedor e imagen ([T-N6.2.1](#t-n6-2-1)), y saber qué es una tabla y una consulta `SELECT` (se da por sabido: SQL se trabaja en la guía 1, [U-N2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2)).

El Plan de Trabajo de la PPS fija PostgreSQL con PostGIS como base del proyecto. PostGIS es una extensión de PostgreSQL que agrega tipos y funciones geográficas, como la columna `geometry` y la función `ST_Length`, que mide una línea. No hace falta instalarla a mano: hay una imagen que la trae. Esta sección dice cuál es, qué etiqueta usan las guías y por qué, y cómo se comprueba la versión con dos consultas en vez de creerle al nombre. El nombre de imagen que sale de aquí es el que usan [T-N6.2.3](#t-n6-2-3), [U-N6.5](#u-n6-5) y la guía 1.

#### 2. Definición

**¿De dónde saco un PostgreSQL que ya traiga la extensión geográfica, sin instalarla a mano?**

**Respuesta: de la imagen `postgis/postgis`, que parte de la oficial de PostgreSQL y le suma PostGIS.**

La página de la imagen lo dice así: «This image is based on the official `postgres` image». Además, asegura que «the default database created by the parent `postgres` image will have the following extensions installed», y entre ellas está `postgis` ([hub.docker.com/r/postgis/postgis](https://hub.docker.com/r/postgis/postgis), 2026-12-09). En EJ-N6.6 se vio: en una base recién creada, `CREATE EXTENSION IF NOT EXISTS postgis` respondió `extension "postgis" already exists, skipping`. **Qué no es:** la imagen oficial `postgres` a secas. Ésa es la base de la que parte, y PostGIS es lo que le suma (misma página).

**¿Cómo la nombro para que los tres bajemos la misma versión de PostgreSQL y de PostGIS?**

**Respuesta: con una etiqueta con versión: `postgis/postgis:18-3.7`, es decir, PostgreSQL 18 y PostGIS 3.7.**

Lo que trae esa etiqueta no se supone, se mide. En EJ-N6.6, `SELECT version()` dio PostgreSQL 18.7 y `SELECT postgis_lib_version()` dio 3.7.0. **Qué no es:**
- **Una etiqueta sin versión, como `latest`.** La regla de las guías es versión fija, con su fuente y su fecha ([temario](../../00-Temario/), §3.1, «Versiones»).
- **El digest.** El digest es la huella `sha256:` del manifiesto de la imagen, la descripción de su contenido: «el mismo digest es siempre el mismo manifiesto». EJ-N6.6 corrió con `18-3.7` apuntando a `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, una imagen creada el 2026-12-07. Si la etiqueta se mueve, el digest cambia. Qué hacer con eso es de [T-N6.3.4](#t-n6-3-4), un tema opcional.

¿Por qué la 18 y no la 19? Docker Hub también publica `19-3.7` ([lista de etiquetas de `postgis/postgis`](https://hub.docker.com/r/postgis/postgis/tags): actualizada el 2026-12-07, consultada el 2026-12-09). Pero la guía 1 usa el proveedor de .NET para PostgreSQL `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 (`Directory.Packages.props:L21` del repositorio de guías), y que ese proveedor soporte PostgreSQL 19 está SIN VERIFICAR. Por eso las guías fijan la 18 (criterio de esta guía).

**¿Dónde guarda esta imagen los datos de la base?**

**Respuesta: dentro de la carpeta `/var/lib/postgresql`, que la imagen declara como volumen.**

En EJ-N6.6, `docker image inspect` mostró que la imagen declara un volumen en `/var/lib/postgresql` y que guarda los datos en `PGDATA=/var/lib/postgresql/18/docker`. `PGDATA` es la variable que le dice a PostgreSQL en qué carpeta están sus datos. **Qué no es:** `/var/lib/postgresql/data`, la carpeta de las versiones anteriores. La página de la imagen oficial lo dice: «The defined `VOLUME` was changed in 18 and above to `/var/lib/postgresql`. Mounts and volumes should be targeted at the updated location», y «(for PostgreSQL 17 and below) Mount the data volume at `/var/lib/postgresql/data`» ([hub.docker.com/_/postgres](https://hub.docker.com/_/postgres), 2026-12-09). La de `postgis/postgis` repite el aviso: «Please adjust your volume mounts for 18+ images» ([hub.docker.com/r/postgis/postgis](https://hub.docker.com/r/postgis/postgis), 2026-12-09). Con la 18, montar el volumen en `…/data` se probó en EJ-N6.6 (`SALIDA.md`, §7.2): la imagen no arranca y sale con 1. Su aviso dice «there appears to be PostgreSQL data in: /var/lib/postgresql/data (unused mount/volume)», y lo da aunque el volumen esté vacío. La carpeta `/var/lib/postgresql` es la que [T-N6.2.3](#t-n6-2-3) conecta a un volumen.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La base del alta del tramo, con la misma versión en todos los equipos | C3: en el compromiso no se usan datos espaciales, pero la imagen ya trae PostGIS; en el Bloque 1 del Plan, el de la geometría y el mapa, se usa la geometría sin cambiar de imagen |
| E2 | La misma base para el bacheo | Ninguno |
| E4 | La otra computadora baja la imagen por su nombre con versión; nadie instala PostgreSQL | En cualquier alcance es igual |
| E3, E5, E6 | No aplica: QGIS contra esta base es del complemento de Mapas ([U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3)); E5 y E6 no tocan la base del entorno | — |
| E7 | No aplica: no se elige ninguna imagen | — |

En C1 no hay diferencia entre las líneas B y C.

#### 4. Ejemplos concretos

**EJ-N6.6 (AC, corrido).** Demuestra dos cosas: que la imagen `postgis/postgis:18-3.7` trae PostgreSQL 18.7 con PostGIS 3.7.0 ya instalado, y que un volumen nombrado conserva la base entre dos contenedores. Esta sección usa la parte de la imagen, y [T-N6.2.3](#t-n6-2-3) la del volumen.

Precondiciones: Docker Engine (se corrió con la 29.10.1), acceso a Docker Hub y el repositorio de guías clonado. Se corre así:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.6/correr.sh
```

Además de `README.md` y `SALIDA.md`, la carpeta tiene cuatro archivos:
- `correr.sh`: las órdenes que se dan en el anfitrión;
- `paso.sh`: lo que corre dentro de cada contenedor. Arranca PostgreSQL con el arranque de la propia imagen, espera a que acepte conexiones, corre un archivo SQL y lo apaga;
- `crear.sql` y `leer.sql`: el SQL de cada paso.

El lector no los escribe: los corre y los lee.

El guion usa cuatro contenedores, A a D. Cada uno hace su parte y termina, porque se crea con `docker run --rm`, y `--rm` le pide a Docker que lo borre al terminar. `correr.sh` arma la orden en dos partes: una función que antepone `docker run --rm` (L17) y la llamada del contenedor A (L32-L36). Juntas equivalen a esto:

```bash
IMAGEN=postgis/postgis:18-3.7          # etiqueta fija, nunca latest
VOL=guias-ej-n6-6                       # el volumen nombrado del ejemplo
# ...
docker run --rm --name guias-ej-n6-6-a --network none \
  -v "$VOL":/var/lib/postgresql -v "$DIR":/ej:ro \
  -e POSTGRES_PASSWORD -e POSTGRES_DB=viales \
  "$IMAGEN" bash /ej/paso.sh crear
```

Qué hace cada parte:
- `--network none` deja al contenedor sin red;
- `-v` monta algo dentro del contenedor (se explica en [T-N6.2.3](#t-n6-2-3));
- `-e POSTGRES_DB=viales` le pide a la imagen que cree una base con ese nombre;
- `-e POSTGRES_PASSWORD`, sin valor, toma la contraseña del entorno de la terminal. `correr.sh` la genera al azar en cada corrida y la exporta antes (L23), así que no queda escrita en ningún archivo. Sin esa línea, la variable no llegaría al contenedor (lo explica el anexo de [T-N6.2.3](#t-n6-2-3)). Dónde va una contraseña de verdad se ve en [T-N6.1.3](#t-n6-1-3).

El SQL del paso «crear», completo:

```sql
-- EJ-N6.6 · paso «crear»: la extensión, la tabla y un tramo sintético.
-- Los datos son ILUSTRATIVO: el código y la línea no son de ninguna ruta real.
\echo '-- versiones'
SELECT version();
CREATE EXTENSION IF NOT EXISTS postgis;
SELECT postgis_lib_version() AS postgis;

\echo '-- la tabla y el tramo sintético'
CREATE TABLE tramo (
  id         integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  codigo     text NOT NULL UNIQUE,
  superficie text NOT NULL,
  geom       geometry(LineString, 4326) NOT NULL
);

INSERT INTO tramo (codigo, superficie, geom)
VALUES ('RN99990040', 'Pavimentada',
        ST_GeomFromText('LINESTRING(-58.4000 -34.6000, -58.3500 -34.6200)', 4326));

SELECT id, codigo, superficie, ST_AsText(geom) AS geom,
       round(ST_Length(geom::geography)) AS metros
FROM tramo;
```

La tabla `tramo` es la mínima para el ejemplo, no el esquema del caso: ése lo arma la guía 1. El tramo lleva un código y una superficie del caso, `RN99990040` y `Pavimentada`; el tramo y su línea son ILUSTRATIVO, inventados. `4326` es el sistema de referencia de coordenadas (SRC) de latitud y longitud; el SRC es de [T-N9.2.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-3).

Resultado del contenedor A, en extracto (la salida completa está en `SALIDA.md`, §8):

```text
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
-- versiones
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
(1 row)

CREATE EXTENSION
psql:/ej/crear.sql:5: NOTICE:  extension "postgis" already exists, skipping
 postgis 
---------
 3.7.0
(1 row)
```

Y lo que la imagen dice de sí misma, en la etapa 7 del guion (extracto):

```text
RepoDigests: ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
Creada: 2026-12-07T16:54:38.97088657Z
Volúmenes que declara: {"/var/lib/postgresql":{}}
PG_MAJOR=18
PGDATA=/var/lib/postgresql/18/docker
POSTGIS_VERSION=3.7.0+dfsg-2.pgdg13+1
```

La versión no se toma del nombre de la etiqueta: se lee de `version()` y de `postgis_lib_version()`. La primera vez que se corre en un equipo, el guion también baja la imagen, y Docker imprime la línea `Digest: sha256:…` con la que la bajó.

Dónde: `Ejemplos/Complementos/Entorno/EJ-N6.6/` del repositorio de guías (`correr.sh`, `paso.sh`, `crear.sql`, `leer.sql` y `SALIDA.md`). Se corrió el 2026-12-09 sobre la revisión `79d501f`, y está en la revisión `329bfb0` del repositorio de guías. Se corrió otra vez el 2026-12-10, con el tramo del caso (`SALIDA.md`, §8).

#### 5. Preguntas guía

- ¿Qué etiqueta escribís, y con qué dos consultas comprobás qué PostgreSQL y qué PostGIS trae?
  *Pista:* parte 2, el segundo bloque; parte 4, `version()` y `postgis_lib_version()` del contenedor A.
- Te pasan una configuración con `postgis/postgis:latest`: ¿qué le pedís que cambie, y por qué?
  *Pista:* parte 2, el «qué no es» del segundo bloque, y la primera fila de la parte 6.
- ¿Por qué las guías usan la 18 y no la 19, si las dos están publicadas?
  *Pista:* parte 2, el párrafo «¿Por qué la 18 y no la 19?».
- ¿Cuándo no aplica? Cuando la base ya existe y la administra otro, como el servidor del organismo. Ahí no se elige la imagen: se usa la versión que hay y se comprueba con las mismas dos consultas.
  *Pista:* parte 2, el segundo bloque, y la segunda fila de la parte 6.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `image: postgis/postgis:latest` | `postgis/postgis:18-3.7` |
| «Es la 18, lo dice la etiqueta» | «`SELECT version()` da 18.7 y `postgis_lib_version()` da 3.7.0» |
| Instalar PostGIS con el gestor de paquetes dentro del contenedor | Usar la imagen que ya lo trae |

**Antipatrones.** Usar `latest`. Elegir la versión mayor más nueva sin comprobar que la soporta el proveedor de .NET de la guía 1. Copiar la versión de memoria en vez de leerla de una corrida.

**Puntos clave.**
- `postgis/postgis` es la imagen oficial de `postgres` más PostGIS, ya instalado en la base por defecto.
- Las guías fijan `18-3.7` (criterio de esta guía): PostgreSQL 18.7 y PostGIS 3.7.0, medidos.
- La etiqueta nombra; la versión real se lee con dos consultas.

#### 7. Anexo

Plantilla comentada del nombre de imagen, tal como va en un guion o en un `compose.yaml` ([U-N6.5](#u-n6-5)):

```bash
# ¿Qué PostgreSQL (18) y qué PostGIS (3.7)? Nunca latest.
IMAGEN=postgis/postgis:18-3.7
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `postgis/postgis` | ¿Qué imagen trae PostgreSQL con PostGIS ya instalado? |
| `18` | ¿Qué versión mayor de PostgreSQL soporta el proveedor de .NET de la guía 1? |
| `3.7` | ¿Qué versión de PostGIS se usa, y la misma en todos los equipos? |
| El digest (opcional) | ¿Hace falta que el contenido no se mueva? Ver [T-N6.3.4](#t-n6-3-4) |

**Lista de verificación.**
- [ ] La etiqueta tiene versión de PostgreSQL y de PostGIS; no es `latest`.
- [ ] `SELECT version()` y `SELECT postgis_lib_version()` dan lo que dice la etiqueta.
- [ ] El digest con que se corrió quedó registrado en la salida.

**Fuentes.**
- Docker Hub: [`_/postgres`](https://hub.docker.com/_/postgres), [`postgis/postgis`](https://hub.docker.com/r/postgis/postgis) y su [lista de etiquetas](https://hub.docker.com/r/postgis/postgis/tags), consultadas el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`).
- Repositorio de guías: `Directory.Packages.props` y `Ejemplos/Complementos/Entorno/EJ-N6.6/` (`SALIDA.md`).

<a id="t-n6-2-3"></a>
### T-N6.2.3 Volumen y bind mount

Marca PPS: esencial · Escenarios: E4, E1 · Ejemplos: EJ-N6.6 (ver [T-N6.2.2](#t-n6-2-2)); EJ-N6.5 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A guardar la base en un volumen nombrado, que sobrevive cuando el contenedor se borra; a montar una carpeta del anfitrión con un bind mount; y a evitar que lo que escribe el contenedor quede de otro usuario.

**Qué se necesita.** La imagen de PostGIS y su carpeta de datos ([T-N6.2.2](#t-n6-2-2)).

Un contenedor se borra seguido: para cambiar de versión, para empezar de nuevo o porque se lo creó con `--rm`. Si la base vive dentro del contenedor, se va con él. Esta sección separa los datos del contenedor con un volumen nombrado, lo comprueba con una salida capturada y provoca la falla: sin el volumen, el tramo desaparece. Después muestra el otro tipo de montaje, el bind mount, que sirve para el código, y el problema que trae en Linux. El volumen que sale de aquí es el que declara el `compose.yaml` de [U-N6.5](#u-n6-5).

#### 2. Definición

**¿Qué pasa con los datos cuando borro el contenedor y creo otro?**

**Respuesta: siguen, si están en un volumen nombrado: un almacenamiento que maneja el motor y que vive aparte del contenedor.**

«A volume's contents exist outside the lifecycle of a given container», y con un volumen «the data is persisted even if the container using it is removed» ([docs.docker.com, *Volumes*](https://docs.docker.com/engine/storage/volumes/), 2026-12-09). «Nombrado» quiere decir que tiene un nombre elegido, `guias-ej-n6-6` en EJ-N6.6, para volver a conectarlo a otro contenedor. **Qué no es:**
- **La capa escribible del contenedor,** donde va lo que el contenedor escribe fuera de un volumen: «When a container is destroyed, the writable layer is destroyed with it» (misma página).
- **Un volumen anónimo, sin nombre.** Con esta imagen hay que saberlo. La imagen declara un volumen en `/var/lib/postgresql` ([T-N6.2.2](#t-n6-2-2)), y declararlo «creates a mount point with the specified name and marks it as holding externally mounted volumes» ([docs.docker.com, *Dockerfile reference*, `VOLUME`](https://docs.docker.com/reference/dockerfile/#volume), 2026-12-09). Por eso, sin `-v`, el motor le da al contenedor un volumen anónimo. Ese volumen no se va con el contenedor: «Just like named volumes, anonymous volumes persist even if you remove the container that uses them», salvo que se lo cree con `--rm`: «To automatically remove anonymous volumes, use the `--rm` option» (*Volumes*). Sin `--rm`, entonces, los datos quedan en un volumen huérfano: no tiene un nombre elegido con el que conectarlo al contenedor nuevo (se deduce de las citas; sin `--rm` no se midió). En EJ-N6.6, que usa `--rm`, lo medido es que el tramo no pasa del contenedor C al D.

**¿Cómo veo desde mi computadora, y edito con mi editor, los archivos que usa el contenedor?**

**Respuesta: con un bind mount, que monta una carpeta del anfitrión dentro del contenedor.**

Es el «Montaje de una carpeta del host en el contenedor; ambos ven y escriben los mismos archivos». En EJ-N6.6, `-v "$DIR":/ej:ro` monta la carpeta del ejemplo en `/ej`, sólo para lectura (`:ro`, *read only*): así el contenedor lee el SQL sin poder cambiarlo. **Qué no es:** un volumen. Los bind mounts «are dependent on the directory structure and OS of the host machine», mientras que el volumen «is completely managed by Docker» (docs.docker.com, *Volumes*, 2026-12-09). Por eso la base va en un volumen y el código en un bind mount (criterio de esta guía).

**¿De quién queda, en mi computadora, lo que el contenedor escribe en una carpeta montada?**

**Respuesta: del usuario con que corre el contenedor. Si corre como root, queda de root; con `--user` queda tuyo.**

En un anfitrión Linux, lo que el contenedor escribe como root en el bind mount queda de root, y el usuario no lo puede borrar. Con `--user` queda del usuario (`N5X/README.md:L14`, EJ-N6.5). `root` es el administrador del sistema. `--user "$(id -u):$(id -g)"` corre el contenedor con tu número de usuario y de grupo. **Qué no es:** algo que se arregle con los permisos del repositorio: el dueño de esos archivos es otro usuario. Quedan de root porque, como dice el guion del ejemplo, «En Linux el bind mount conserva UID/GID numéricos» (`N5X/e4-uid-en-bind-mount/experimento.sh:L3`); el UID y el GID son los números de usuario y de grupo. En EJ-N6.6 no aparece, por dos motivos: la carpeta se monta con `:ro`, y la imagen de PostGIS ya corre la base como `postgres` (uid 999), como muestra su salida.

```mermaid
flowchart LR
  subgraph H["anfitrión"]
    D["carpeta del ejemplo"]
    V[("volumen guias-ej-n6-6<br/>(lo maneja el motor)")]
  end
  subgraph A["contenedor A, después B"]
    E["/ej (sólo lectura)"]
    P["/var/lib/postgresql"]
  end
  D -->|bind mount :ro| E
  V -->|volumen nombrado| P
```

El artefacto es una base cuyos datos no dependen del contenedor. Y abre la pregunta siguiente: cómo se declara todo esto en un archivo para que otra persona lo levante con una orden ([U-N6.5](#u-n6-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Los tramos dados de alta siguen ahí al día siguiente, aunque el contenedor se haya recreado | C3: igual con o sin geometría (Bloque 1 del Plan) |
| E2 | Los bacheos van al mismo volumen | Ninguno |
| E4 | La demostración en otra computadora arranca con un volumen vacío: el sistema «desde cero» no trae datos copiados, los crea | C3: en el compromiso, la base vacía la llenan la estructura y los datos iniciales de la guía 1 |
| E3, E5, E6 | No aplica: QGIS lee la base por la red, sin montajes ([U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3)); E5 y E6 no tocan el entorno | — |
| E7 | No aplica: no hay datos que conservar | — |

En C1 no hay diferencia entre las líneas B y C.

#### 4. Ejemplos concretos

**EJ-N6.6 (ver [T-N6.2.2](#t-n6-2-2)): la parte del volumen.** Demuestra que la base sobrevive a borrar y recrear el contenedor si está en un volumen nombrado, y que sin él no sobrevive. El guion:
1. crea el volumen;
2. el contenedor A guarda el tramo y termina (`--rm` lo borra);
3. el contenedor B, nuevo, se conecta al mismo volumen y busca el tramo;
4. después, C y D repiten lo mismo sin el volumen. Es la falla provocada.

El SQL del paso «leer», completo:

```sql
-- EJ-N6.6 · paso «leer»: en un contenedor nuevo, ¿sigue el tramo?
SELECT extname, extversion FROM pg_extension WHERE extname = 'postgis';

SELECT id, codigo, superficie, ST_AsText(geom) AS geom,
       round(ST_Length(geom::geography)) AS metros
FROM tramo;
```

El contenedor B se crea igual que A, pero sin contraseña ni nombre de base, porque la base ya está en el volumen. Equivale a lo que corre `correr.sh` (L17 y L42-L45):

```bash
docker run --rm --name guias-ej-n6-6-b --network none \
  -v "$VOL":/var/lib/postgresql -v "$DIR":/ej:ro \
  "$IMAGEN" bash /ej/paso.sh leer
```

Resultado de las etapas 3 y 4, en extracto (`SALIDA.md`, §8):

```text
### 3 · el contenedor A ya no existe; el volumen sí
contenedores guias-ej-n6-6-*: 0
DRIVER    VOLUME NAME
local     guias-ej-n6-6

### 4 · contenedor B, nuevo, con el mismo volumen (sin contraseña ni base: ya existen)
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: sí (PG_VERSION 18)
 id |   codigo   | superficie  |                 geom                  | metros 
----+------------+-------------+---------------------------------------+--------
  1 | RN99990040 | Pavimentada | LINESTRING(-58.4 -34.6,-58.35 -34.62) |   5094
(1 row)

rc de psql: 0
```

**La falla provocada.** C y D se crean sin `-v guias-ej-n6-6:/var/lib/postgresql`. C guarda el tramo y termina. D arranca con la carpeta de datos vacía, la imagen crea una base nueva y la consulta falla (extracto de la etapa 6):

```text
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
psql:/ej/leer.sql:6: ERROR:  relation "tramo" does not exist
LINE 3: FROM tramo;
             ^
rc de psql: 3
```

`relation "tramo" does not exist` quiere decir que la tabla no existe en esa base. `rc` es el código de salida, el número que devuelve cada orden al terminar: 0 dice que terminó bien. El de `psql` fue 3. El contenedor D, en cambio, salió con 0, porque `paso.sh` informa el error y apaga la base en orden: la falla está en la consulta, no en el contenedor. Hay que leer el mensaje, no sólo el código del contenedor. Al final, el guion borra el volumen con `docker volume rm guias-ej-n6-6`. Esa orden sí borra los datos.

Lo que no muestra: las órdenes para una base que queda corriendo. Están en la parte 7, con su corrida.

Dónde: `Ejemplos/Complementos/Entorno/EJ-N6.6/SALIDA.md` del repositorio de guías, §2 y §3 (corrido el 2026-12-09; revisión `329bfb0`), y §8, la corrida con el tramo del caso (2026-12-10).

**EJ-N6.5 (E).** Demuestra de quién queda lo que el contenedor escribe en un bind mount. Precondiciones: un anfitrión Linux nativo con Docker. En Docker Desktop sobre Windows o macOS no se probó (`N5X/README.md:L55`). El guion monta una carpeta temporal y escribe en ella dos veces: primero como root, que es lo que hace la imagen si no se le dice otra cosa, y después con `--user`. Se corre desde `N5X/`:

```bash
./e4-uid-en-bind-mount/experimento.sh
```

Resultado esperado, la salida capturada:

```text
host: usuario dev uid=1000
## 1. Contenedor como root (default de la imagen) escribe obj/ en el repo montado
0
root(0) $W/obj
root(0) $W/obj/artefacto
rm: no se puede borrar '$W/obj/artefacto': Permiso denegado
## 2. Mismo contenedor con --user = UID/GID del host
1000
dev(1000) $W/obj2
dev(1000) $W/obj2/artefacto
limpieza OK
```

El `0` y el `1000` son el número de usuario dentro del contenedor. Lo que escribió root, el usuario no lo puede borrar desde su computadora. Lo que se escribió con `--user`, sí. Para limpiar lo de root, el guion vuelve a usar un contenedor que corre como root.

Dónde: `N5X/e4-uid-en-bind-mount/experimento.sh` y `N5X/salidas/E5-4-uid-en-bind-mount.txt`, en el repositorio público Lab-Documentos, revisión `19fa5b9`.

#### 5. Preguntas guía

- ¿Qué orden borra los datos de la base de verdad, y cuál borra sólo el contenedor?
  *Pista:* parte 2, el primer bloque; parte 6, la última fila y el primer punto clave.
- Un compañero dice «recreé el contenedor y perdí los datos»: ¿qué buscás primero en su orden `docker run`? (si hay `-v` y adónde apunta)
  *Pista:* parte 4, la falla provocada (C y D sin `-v`), y la primera fila de la parte 6.
- ¿Por qué montás el código con un bind mount y la base con un volumen nombrado?
  *Pista:* parte 2, el primer y el segundo bloque.
- Después de compilar en un contenedor no podés borrar la carpeta `obj/`: ¿qué faltó en la orden?
  *Pista:* parte 2, el tercer bloque, y la salida de EJ-N6.5 en la parte 4.
- ¿Cuándo no aplica? Cuando se quiere, a propósito, una base vacía: la prueba en un contenedor limpio de la guía 1 ([U-N2.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6)) arranca sin el volumen de trabajo.
  *Pista:* parte 3, la fila E4, y la falla provocada de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La base sin `-v`: «total, el contenedor no lo borro» | `-v viales-datos:/var/lib/postgresql`: la base no depende del contenedor |
| «El contenedor salió con 0, así que el tramo está» | «`psql` dio `relation "tramo" does not exist`: el contenedor salió bien, la consulta no» |
| Compilar como root sobre la carpeta del repositorio | `--user "$(id -u):$(id -g)"` |
| `docker volume rm` «para limpiar», sin saber qué tenía | Antes de borrar un volumen, saber que con él se van los datos |

**Antipatrones.** Montar el volumen en una carpeta que la imagen no usa para sus datos: con la 18, la imagen oficial pide montar en `/var/lib/postgresql` y deja `/var/lib/postgresql/data` para la 17 y anteriores ([T-N6.2.2](#t-n6-2-2)); montado ahí, la imagen no arranca (EJ-N6.6, `SALIDA.md`, §7.2). Usar un bind mount para la carpeta de datos de la base sin necesidad. Confiar en el código de salida del contenedor sin leer el de la consulta.

**Puntos clave.**
- El volumen nombrado vive aparte del contenedor: se borra sólo con `docker volume rm`.
- Sin volumen nombrado, un contenedor nuevo no ve los datos: quedaron en la capa del contenedor borrado o en un volumen anónimo que nadie vuelve a conectar (y que `--rm` borra).
- El bind mount comparte una carpeta del anfitrión; en Linux, lo que se escribe como root queda de root, y con `--user` queda tuyo.

#### 7. Anexo

Plantilla comentada de una base que queda corriendo con su volumen. Resultado capturado (EJ-N6.6, `SALIDA.md`, §7.1): con el `.env` de [T-N6.1.3](#t-n6-1-3), la base arrancó y publicó el 5432 sólo en `127.0.0.1` (`docker port` dio `5432/tcp -> 127.0.0.1:5432`); por la red aceptó la clave del `.env` y rechazó otra (`password authentication failed`); `docker rm -f` borró el contenedor y el volumen quedó en `docker volume ls`. La corrida fue en primer plano, sin `-d`, y con los nombres `guias-viales-base` y `guias-viales-datos`: lo propio de `-d` (que la orden vuelva enseguida y la base siga en segundo plano) no se corrió y va SIN VERIFICAR.

Por qué `--env-file .env` y no `-e POSTGRES_PASSWORD` a secas, como en EJ-N6.6: `-e` sin valor pasa la variable sólo si existe en la terminal, y si no, «the variable is unset in the container» ([docs.docker.com, *docker container run*](https://docs.docker.com/reference/cli/docker/container/run/), 2026-12-09). La imagen no lo admite: la contraseña «must not be empty or undefined» ([hub.docker.com/_/postgres](https://hub.docker.com/_/postgres), 2026-12-09). Corrido en EJ-N6.6 (`SALIDA.md`, §7.1, contraste): sin la variable en la terminal, la imagen no arranca y dice «Database is uninitialized and superuser password is not specified». EJ-N6.6 anda porque `correr.sh` la exporta antes (L23); copiada sola, aquella línea no daría contraseña. Un **puerto** es el número por el que un programa recibe conexiones en un equipo: PostgreSQL escucha en el 5432.

```bash
# ¿Qué nombre tiene el volumen? Ese nombre es lo que hay que volver a escribir para no perder datos.
docker volume create viales-datos
# -d: queda corriendo en segundo plano.
# -p: el puerto 5432 del anfitrión llega al de la base; 127.0.0.1 deja entrar sólo desde este equipo.
# --env-file: usuario, contraseña y base salen del .env de T-N6.1.3, que git no versiona.
# -v: el volumen, en la carpeta que la imagen declara (/var/lib/postgresql con la 18).
docker run -d --name viales-base -p 127.0.0.1:5432:5432 \
  --env-file .env \
  -v viales-datos:/var/lib/postgresql \
  postgis/postgis:18-3.7
# Borra el contenedor; el volumen y los datos quedan.
docker rm -f viales-base
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Nombre del volumen | ¿Con qué nombre lo vuelvo a conectar al recrear el contenedor? |
| Destino (`:/var/lib/postgresql`) | ¿En qué carpeta guarda sus datos esta imagen? (`docker image inspect`, «Volúmenes que declara») |
| `--env-file .env` | ¿De dónde sale la contraseña sin que quede escrita? ([T-N6.1.3](#t-n6-1-3)) |
| `-p 127.0.0.1:5432:5432` | ¿Por qué puerto se conecta la API de la guía 1, y desde qué equipos? |
| `--user` (en un bind mount donde se escribe) | ¿De quién tienen que quedar los archivos? |

**Lista de verificación.**
- [ ] La carpeta de datos de la base tiene un volumen nombrado, montado donde la imagen la declara.
- [ ] Recreé el contenedor y los datos siguen; sin el volumen, no siguen.
- [ ] Los bind mounts que sólo se leen van con `:ro`; los que se escriben, con `--user`.
- [ ] Sé qué orden borra el volumen, y no la uso para «limpiar».

**Fuentes.**
- docs.docker.com: [*Volumes*](https://docs.docker.com/engine/storage/volumes/), [*docker container run*](https://docs.docker.com/reference/cli/docker/container/run/) y [*Dockerfile reference*, `VOLUME`](https://docs.docker.com/reference/dockerfile/#volume); Docker Hub: [`_/postgres`](https://hub.docker.com/_/postgres). Consultadas el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`) y `Guides/Metodologia-Entorno-Desarrollo/Examples/N5-entornos-en-contenedores/` (`N5X/`), con `e4-uid-en-bind-mount/` y su salida en `salidas/`.
- Repositorio de guías: `Ejemplos/Complementos/Entorno/EJ-N6.6/` (`correr.sh`, `paso.sh`, `SALIDA.md`, §2, §3 y §7).

<a id="t-n6-2-4"></a>
### T-N6.2.4 El motor

Marca PPS: esencial · Escenarios: E4 · Ejemplos: ninguno propio (la versión del motor sale de EJ-N6.6, etapa 0)

#### 1. Resumen ejecutivo

**Qué se aprende.** A nombrar el programa que ejecuta los contenedores, a leer qué versión tiene y a saber con qué licencia se puede usar en el organismo.

**Qué se necesita.** Haber corrido un contenedor ([T-N6.2.1](#t-n6-2-1)).

La orden `docker` no crea el contenedor por sí misma: se lo pide a un servicio que corre en el anfitrión, el motor. Hay más de una forma de tener ese motor, y no todas tienen la misma licencia. El organismo tiene reglas sobre eso. Esta sección dice qué motor usan los ejemplos, con qué versión se corrieron y qué propone el Plan para una estación con Windows. La ficha del motor que sale de aquí acompaña la guía de instalación de [U-N6.5](#u-n6-5).

#### 2. Definición

**¿Qué programa recibe la orden `docker run` y crea el contenedor?**

**Respuesta: el motor, Docker Engine: un servicio que corre en el anfitrión y al que la orden `docker` le habla.**

«Docker Engine acts as a client-server application»: tiene «A server with a long-running daemon process», que es `dockerd`, y «A command line interface (CLI) client», que es `docker` ([docs.docker.com, *Docker Engine*](https://docs.docker.com/engine/), 2026-12-09). Un *daemon* es un programa que queda corriendo en segundo plano. Los ejemplos de este complemento se corrieron con Docker Engine 29.10.1 (EJ-N6.6, etapa 0). **Qué no es:**
- **Docker Desktop,** la aplicación de escritorio que trae el motor adentro. La misma página habla de «Docker Engine obtained via Docker Desktop».
- **Compose,** que levanta varios contenedores juntos a partir de un archivo ([U-N6.5](#u-n6-5)). Se usa como `docker compose`, y en los ejemplos es la v5.8.1 (EJ-N6.6, etapa 0).

**¿Con qué licencia puedo usar ese programa en una computadora del organismo?**

**Respuesta: Docker Engine se publica con la licencia Apache 2.0; Docker Desktop pide una suscripción paga a los organismos de gobierno.**

La página del motor nombra la «Apache License, Version 2.0» (docs.docker.com, *Docker Engine*, 2026-12-09). Apache 2.0 es una licencia de código abierto que permite usarlo sin pagar. Compose también la tiene: su repositorio declara la «Apache-2.0 license» ([github.com/docker/compose](https://github.com/docker/compose), 2026-12-09). Docker Desktop no: su página de licencia pone a los «Government entities» entre los que requieren una suscripción paga ([docs.docker.com, *Docker Desktop license agreement*](https://docs.docker.com/subscription/desktop-license/), 2026-12-09). El Plan de Trabajo de la PPS es explícito: Docker Engine y Compose, con licencia Apache 2.0, para «Desarrollo e instalación»; Docker Desktop, «No se usa en el organismo». **Qué no es:** «Docker» como un solo producto. El motor y la aplicación de escritorio tienen licencias distintas.

**¿Qué motor usa una estación con Windows?**

**Respuesta: el Plan propone Docker Engine dentro del subsistema de Linux de Windows. No se probó, y lo confirma el organismo.**

El Plan de Trabajo de la PPS anota que en Windows Docker Engine sólo se ofrece dentro de Docker Desktop, y para el entorno pide un «motor de contenedores de licencia permitida». Para las herramientas propone «Docker Engine en Linux o en el subsistema de Linux de Windows». El **subsistema de Linux de Windows** (WSL) es una función de Windows que corre un Linux dentro del equipo; ahí se instalaría Docker Engine, sin Docker Desktop. Este complemento no lo probó: SIN VERIFICAR. Otro motor, como Podman, tiene su licencia SIN VERIFICAR. **Qué no es:** una decisión del practicante. La guía no elige el motor por el organismo: el organismo confirma la propuesta del Plan.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | La otra computadora necesita un motor con licencia permitida antes de bajar ninguna imagen | Variación de E4: con Linux, Docker Engine; con Windows, Docker Engine en el subsistema de Linux, como propone el Plan, sin probar y a confirmar por el organismo |
| E1, E2 | No aplica como escenario propio: el alta del tramo y la del bacheo corren encima del motor, sin decidir nada sobre él | — |
| E3, E5, E6 | No aplica: no tocan el motor | — |
| E7 | No aplica | — |

En C1 no hay diferencia entre las líneas B y C.

#### 4. Ejemplos concretos

**Ejemplos: ninguno propio.** El tema no tiene un ejemplo que demostrar: es una decisión de licencia. Los ejemplos de este complemento usan sólo las órdenes `docker` y `docker compose` y no dependen de Docker Desktop. Si corren igual con otro motor no se midió: SIN VERIFICAR.

Lo que sí se comprueba es la versión del motor. Son las dos primeras órdenes de `correr.sh` de EJ-N6.6:

```bash
docker version --format 'Docker Engine {{.Server.Version}} (cliente {{.Client.Version}})'
docker compose version
```

Resultado, etapa 0 de EJ-N6.6:

```text
Docker Engine 29.10.1 (cliente 29.10.1)
Docker Compose version v5.8.1
```

`Server` es el motor y `Client` es la orden `docker`. Pueden tener versiones distintas, y conviene anotar las dos.

Dónde: `Ejemplos/Complementos/Entorno/EJ-N6.6/SALIDA.md`, §8, etapa 0, en el repositorio de guías (2026-12-10; la etapa 0 de §5 da lo mismo).

#### 5. Preguntas guía

- En tu equipo, ¿qué motor corre, con qué versión, y con qué orden lo mostrás?
  *Pista:* parte 2, el primer bloque, y las dos órdenes de la parte 4.
- Un compañero con Windows va a instalar «Docker»: ¿qué le preguntás antes de que instale nada?
  *Pista:* parte 2, el tercer bloque, y la fila E4 de la parte 3.
- ¿Por qué no alcanza con decir «uso Docker» para saber si la licencia está permitida?
  *Pista:* parte 2, la lista que sigue al primer bloque y el segundo bloque.
- ¿Cuándo no aplica? Cuando el organismo ya fija el motor de sus equipos. Ahí el practicante usa ése y comprueba la versión con las mismas dos órdenes.
  *Pista:* parte 4, las dos órdenes y su resultado; parte 6, la segunda fila.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Instalé Docker Desktop, es lo más fácil» | «Docker Engine 29.10.1 en Linux, Apache 2.0; Desktop no se usa en el organismo» |
| «Uso Docker» | «Motor: Docker Engine 29.10.1; Compose v5.8.1; leídos con `docker version` el 2026-12-09» |
| Elegir un motor para Windows por cuenta propia | «Windows: Docker Engine en el subsistema de Linux, como propone el Plan; sin probar, lo confirma el organismo» |

**Antipatrones.** Tratar «Docker» como un solo producto. No anotar la versión del motor junto a las salidas. Resolver la pregunta de Windows sin el organismo.

**Puntos clave.**
- La orden `docker` le habla al motor, un servicio del anfitrión.
- Docker Engine y Compose tienen licencia Apache 2.0; Docker Desktop pide una suscripción a los organismos de gobierno y no se usa en el organismo.
- Para una estación con Windows, el Plan propone Docker Engine en el subsistema de Linux; no se probó y lo confirma el organismo.

#### 7. Anexo

Ficha del motor, para la guía de instalación ([T-N6.5.4](#t-n6-5-4)):

| Campo | Pregunta que lo completa | Valor en los ejemplos |
| --- | --- | --- |
| Motor | ¿Qué programa crea los contenedores? | Docker Engine |
| Versión del motor y del cliente | ¿Qué dice `docker version`? | 29.10.1 y 29.10.1 |
| Compose | ¿Qué dice `docker compose version`? | v5.8.1 |
| Licencia | ¿Qué licencia tiene, y dónde está escrita? | Apache 2.0 (docs.docker.com, *Docker Engine*) |
| Sistema del anfitrión | ¿Linux o Windows? Si es Windows, ¿confirmó el organismo Docker Engine en el subsistema de Linux? | Linux |
| Fecha | ¿Cuándo se leyó? | 2026-12-09 |

**Lista de verificación.**
- [ ] La ficha tiene motor, versión, licencia y fecha.
- [ ] No se usa Docker Desktop en equipos del organismo.
- [ ] Si la estación es Windows, el organismo confirmó el motor y está anotado.

**Fuentes.**
- docs.docker.com: [*Docker Engine*](https://docs.docker.com/engine/) y [*Docker Desktop license agreement*](https://docs.docker.com/subscription/desktop-license/); [github.com/docker/compose](https://github.com/docker/compose) (licencia). Consultadas el 2026-12-09.
- Repositorio de guías: `Ejemplos/Complementos/Entorno/EJ-N6.6/SALIDA.md`, §1 (versiones del motor y de Compose).

<a id="u-n6-3"></a>
## U-N6.3 Entorno fijado

Marca PPS: esencial ([T-N6.3.1](#t-n6-3-1) y [T-N6.3.2](#t-n6-3-2)); opcional ([T-N6.3.3](#t-n6-3-3), [T-N6.3.4](#t-n6-3-4) y `.editorconfig`)

**Qué es.** El caso de estudio lo construyen tres personas en tres computadoras, y al final otra persona lo levanta en una cuarta. Esta unidad responde qué tiene que declarar el repositorio para que un clon ajeno compile igual: la versión del SDK, la etiqueta con versión de cada imagen y el fin de línea de los archivos. La promesa es «mismo SDK», no «misma imagen byte a byte».

**Para quién.** El practicante que va a armar el repositorio del caso antes de la guía 1, y en primer lugar el referente de «contenedores y base» del equipo (E4, demostrar el sistema en una computadora que nunca lo tuvo; [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios); alcance C3, el del compromiso; [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). Sirve igual si su computadora tiene Windows o Linux: el sistema operativo es una variación dentro de E4, no un contexto aparte.

**Qué deja.** Un repositorio con `global.json` y `.gitattributes` en la raíz, y las imágenes nombradas con etiqueta con versión; y la capacidad de explicar, con una salida registrada, qué falla cuando falta cada uno. Se comprueba con el punto 4 de la definición de terminado del Plan de Trabajo de la PPS, «el sistema levanta desde cero», hecho en una máquina distinta de la del autor.

**Qué hay que saber antes.** [U-N6.1](#u-n6-1) (este complemento, «Git y ramas cortas»): repositorio, commit y clon. [U-N6.2](#u-n6-2) (este complemento, «Contenedores, imágenes, volúmenes»): imagen, etiqueta, contenedor y bind mount. Abrir una terminal y correr una orden se da por sabido: ninguna unidad del temario lo enseña.

**Temas.** [T-N6.3.1 Capas del entorno](#t-n6-3-1) · [T-N6.3.2 `global.json`, `.gitattributes`](#t-n6-3-2) · [T-N6.3.3 Devcontainer (opcional)](#t-n6-3-3) · [T-N6.3.4 Etiqueta y digest (opcional)](#t-n6-3-4)

<a id="t-n6-3-1"></a>
### T-N6.3.1 Capas del entorno

Marca PPS: esencial · Escenarios: E4 · Ejemplos: ninguno (remite a EJ-N6.4, de [T-N6.2.1](#t-n6-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A separar «el entorno» en capas, y a decir cuál de ellas tiene que coincidir entre dos computadoras para que el mismo código dé lo mismo.

**Qué se necesita.** Haber corrido un contenedor ([U-N6.2](#u-n6-2)) y saber qué es un clon ([U-N6.1](#u-n6-1)).

«En mi máquina anda» casi nunca es un misterio: es una capa del entorno que en tu máquina tiene un valor y en la de tu compañero otro. Esta sección da el mapa de esas capas y dice qué archivo del repositorio declara cada una. Para el caso de estudio alcanzan las cuatro primeras. Las secciones siguientes fijan cada una con su archivo.

#### 2. Definición

**¿Qué partes de una computadora, además del código, deciden lo que sale al compilar y correr?**

**Respuesta: las capas del entorno, seis, apiladas desde los bytes del archivo fuente hasta el registro de cómo se construyó.**

Resuelve dónde buscar cuando el mismo commit da resultados distintos. La guía de entorno del laboratorio las ordena así: 1, bytes del fuente (codificación y fin de línea); 2, herramientas de compilación, el *toolchain* (el SDK, el compilador y el runtime, el programa que ejecuta la aplicación ya compilada); 3, el grafo de dependencias (los paquetes, con sus versiones exactas); 4, el sistema operativo y la imagen base; 5, el proceso de build (órdenes, opciones, rutas, fecha); 6, metadatos y procedencia (qué se registró de las otras cinco) (`GEN` §3.2, L288-L300). **Qué no es:** una lista de programas instalados. Cada capa «consume a la anterior, y la falla de una capa inferior no se arregla en una superior»: un SDK nuevo no arregla un archivo guardado en una codificación que el compilador no lee.

**¿Qué capa deja de valer cuando todo corre dentro de un contenedor?**

**Respuesta: ninguna por completo; el contenedor fija la 4 y, si la imagen lo trae, el SDK de la 2, pero no los bytes del código que se le monta.**

Resuelve la creencia de que «con Docker ya está». En el laboratorio, una imagen fijada fijó sistema operativo, glibc (la biblioteca básica de C de Linux), SDK y git, y **no** fijó los bytes del fuente montado: un `.cs` en cp1252 «falla igual» adentro (`N5X/README.md:L11`, E5-1; es EJ-N6.4, que se estudia en [T-N6.2.1](#t-n6-2-1)). **Qué no es:** una máquina virtual con todo adentro; lo que el contenedor ve del repositorio llega tal como está en el disco.

```mermaid
flowchart BT
  C1["1 · Bytes del fuente<br/>.gitattributes (.editorconfig, opcional)"]
  C2["2 · SDK y compilador<br/>global.json"]
  C3["3 · Paquetes<br/>Directory.Packages.props (guía 1, T-N1.7.3)"]
  C4["4 · Sistema operativo e imagen<br/>etiqueta con versión (digest, opcional)"]
  C1 --> C2 --> C3 --> C4
```

El diagrama muestra sólo las capas 1 a 4, que son las que este complemento fija, con el archivo que las declara en el repositorio. Las capas 5 y 6 importan para que dos builds den archivos idénticos bit a bit, y eso no es lo que el caso promete. Un dato del laboratorio lo ubica: con el mismo SDK, tres bases Linux distintas dieron la misma DLL (el archivo que deja la compilación de un proyecto .NET), y con otro SDK salió otra (`N5X/README.md:L18`, E5-8): en el código .NET, la capa 2 pesa más que la 4. El artefacto que deja esta sección, el mapa de capas con su archivo, es el que usa la siguiente: ¿cómo se escribe cada archivo? ([T-N6.3.2](#t-n6-3-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | Explica por qué el sistema levanta en otra computadora: las capas 1 a 4 están declaradas en el repositorio | C3: en el compromiso, las capas 1 a 4; las 5 y 6 quedan fuera. Variación de E4: con Windows en la estación, la capa 1 (fin de línea) es la primera que se rompe |
| E1, E2 | No aplica como escenario propio: el alta del tramo y la del bacheo se demuestran encima del entorno fijado, sin agregarle nada | — |
| E3, E5, E6 | No aplica: QGIS, la captura sin conexión y la revisión en oficina no tocan el entorno de compilación del repositorio | — |
| E7 | No aplica: del problema a las tareas no se compila nada | — |

En C1 no hay diferencia de contenido entre el desarrollo tradicional (línea B) y SDD (línea C): las capas son las mismas. La diferencia de la línea C está en [T-N6.3.2](#t-n6-3-2).

#### 4. Ejemplos concretos

**Ejemplos: ninguno propio.** El ejemplo que muestra qué fija un contenedor y qué no es EJ-N6.4 (E, `N5X/e1-que-fija-el-contenedor/`, con su salida en `N5X/salidas/E5-1-que-fija-el-contenedor.txt`, en Lab-Documentos, revisión `19fa5b9`), y su dueño es [T-N6.2.1](#t-n6-2-1). Aquí se usa su conclusión, no se repite. Cada capa tiene después su ejemplo: la 1 y la 2 en [T-N6.3.2](#t-n6-3-2) (EJ-N6.7 y EJ-N6.17), la 4 en [T-N6.3.4](#t-n6-3-4) (EJ-N6.16).

#### 5. Preguntas guía

- Tu compañero clona el repositorio y el build le falla; a vos no. ¿Qué capa revisás primero, y qué archivo del repositorio la declara?
  *Pista:* parte 2, el primer bloque y su diagrama, con el archivo de cada capa; parte 3, la fila E4.
- Alguien propone «pasemos todo a contenedores y listo». ¿Qué capa sigue abierta aunque lo hagan?
  *Pista:* parte 2, el segundo bloque.
- ¿Cuándo no aplica? Cuando una sola persona trabaja en una sola computadora y nadie más va a compilar el código: no hay un segundo entorno con el cual coincidir. En el caso de estudio eso nunca pasa, porque E4 exige otra computadora.
  *Pista:* parte 1, el «en mi máquina anda»; parte 3, la fila E4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «En mi máquina anda; será algo de Windows» | «Falla en la capa 1: el script llegó con CRLF, el fin de línea de Windows (se ve en [T-N6.3.2](#t-n6-3-2)); falta la regla en `.gitattributes`» |
| «Lo metemos en un contenedor y queda igual para todos» | «El contenedor fija la capa 4; el SDK lo fija `global.json`, y los bytes, `.gitattributes`» |

**Antipatrones.** Arreglar una capa baja desde una alta (actualizar el SDK para «arreglar» un archivo mal codificado); dar por fijada una capa que ningún archivo del repositorio declara; perseguir binarios idénticos (capas 5 y 6) cuando la promesa del caso es «mismo SDK».

**Puntos clave.**
- El entorno son capas; cada una se declara en un archivo del repositorio, o la decide cada computadora.
- La falla de una capa baja no se arregla en una alta.
- Un contenedor fija la capa 4, no los bytes del código montado.
- Para el caso de estudio alcanzan las capas 1 a 4.

#### 7. Anexo

Tabla para revisar un repositorio, capa por capa:

| Capa | Pregunta que la completa | Archivo en el repositorio del caso |
| --- | --- | --- |
| 1 · Bytes | ¿Con qué fin de línea y qué codificación llega cada archivo a cada computadora? | `.gitattributes`; `.editorconfig`, opcional |
| 2 · SDK | ¿Qué SDK exacto compila, y qué pasa si no está? | `global.json` |
| 3 · Paquetes | ¿Qué versión de cada paquete se usa? | `Directory.Packages.props`: lo enseña la guía 1, [T-N1.7.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-3) |
| 4 · Sistema e imagen | ¿Qué imagen, con qué etiqueta, corre cada servicio? | La etiqueta con versión en `compose.yaml` o `Dockerfile` ([U-N6.4](#u-n6-4), [U-N6.5](#u-n6-5)) |

**Lista de verificación.**
- [ ] Cada una de las capas 1 a 4 tiene su archivo en el repositorio.
- [ ] Ninguna capa depende de «lo que tenga instalado» cada uno.
- [ ] Quien revisa sabe decir qué capa no cubre el contenedor.

**Fuentes.**
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`) y `Guides/Metodologia-Entorno-Desarrollo/Examples/N5-entornos-en-contenedores/` (`N5X/`), con `e1-que-fija-el-contenedor/` y su salida en `salidas/`.

<a id="t-n6-3-2"></a>
### T-N6.3.2 `global.json`, `.gitattributes`

Marca PPS: esencial (`global.json`, etiquetas con versión, `.gitattributes`); `.editorconfig`, opcional · Escenarios: E4 · Ejemplos: EJ-N6.17 (E), EJ-N6.7 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir los dos archivos que fijan las capas 1 y 2 del entorno, y a leer las dos fallas que aparecen cuando faltan.

**Qué se necesita.** El mapa de capas de [T-N6.3.1](#t-n6-3-1) y un repositorio clonado ([U-N6.1](#u-n6-1)).

El Plan de Trabajo de la PPS pide, en la tarea 5 del entorno, «versiones fijadas». En el repositorio eso son tres decisiones escritas: qué SDK compila (`global.json`), con qué etiqueta se baja cada imagen y con qué fin de línea llega cada archivo (`.gitattributes`). Las tres viajan con el clon, así que la computadora nueva las cumple sin que nadie se acuerde. Aquí se fijan el SDK, las imágenes y el fin de línea; los paquetes, en la guía 1, [T-N1.7.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-3).

#### 2. Definición

**¿Cómo sabe la orden `dotnet` de cada computadora con qué versión de las herramientas tiene que compilar este repositorio?**

**Respuesta: por el `global.json`, un archivo en la raíz que fija la versión del SDK y qué hacer si no está.**

Resuelve que tres personas compilen con el mismo SDK. Microsoft: «The *global.json* file allows you to define which .NET SDK version is used when you run .NET CLI commands» ([Microsoft Learn, *global.json overview*](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json), consultado el 2026-12-09). El campo `rollForward` dice cuánto se tolera: con `latestPatch`, usa «the latest installed patch level that matches the requested major, minor, and feature band with a patch level that's greater than or equal to the specified value. If not found, fails»; con `disable`, «an exact match is required» (misma página). **Qué no es:** la versión del runtime con que corre la aplicación; eso lo dice `TargetFramework` en cada proyecto, y «Selecting the .NET SDK version is independent from specifying the runtime version a project targets» (misma página). Tampoco es «misma imagen»: con `global.json` el repositorio promete «mismo SDK», que para desarrollar alcanza.

**¿Qué nombre de imagen tiene que escribir el repositorio para que todos bajen la misma versión del programa?**

**Respuesta: la etiqueta con la versión más específica que el publicador ofrece, elegida a propósito, como `mcr.microsoft.com/dotnet/sdk:10.0.403` o `postgis/postgis:18-3.7`; nunca `latest`.**

Resuelve la capa 4 en lo que el caso promete. El grano lo pone el publicador: el SDK de .NET publica una etiqueta por parche, y PostGIS no publica nada más fino que `18-3.7` (en Docker Hub, consultado el 2026-12-09, sólo `18-3.7`, `18-3.7-alpine` y candidatas `3.7.0rcN`); esa etiqueta trajo PostgreSQL 18.7 y PostGIS 3.7.0 (`EJ-N6.6/SALIDA.md:L20`). La etiqueta es un nombre legible que apunta a una imagen, y «es mutable: el publicador la mueve». **Qué no es:** el digest. Una etiqueta «fija» como `8.0.425` «garantiza la versión de .NET, pero se rehace ante cambios de la base»; para «misma imagen» hace falta el digest, que es opcional y se ve en [T-N6.3.4](#t-n6-3-4).

**¿Qué archivo decide con qué fin de línea llega cada archivo de texto a cada computadora, sin depender de cómo esté configurado git en ella?**

**Respuesta: el `.gitattributes`, con una regla por extensión.**

Resuelve la capa 1. En Windows el fin de línea habitual es CRLF (dos caracteres, `\r\n`); en Linux, LF (`\n`). Si el archivo no lo dice, git usa la configuración de cada máquina: «If the `eol` attribute is unspecified for a file, its line endings in the working directory are determined by the `core.autocrlf` or `core.eol` configuration variable» ([git-scm.com, *gitattributes*](https://git-scm.com/docs/gitattributes), consultado el 2026-12-09). Con la regla escrita, el repositorio decide en dos niveles. A los archivos con `eol` les fija el fin de línea en todas las computadoras. A los que sólo cubre `* text=auto` les garantiza que se guardan con LF, pero la copia de trabajo sigue a cada máquina: «If `text` is set but neither of those variables is, the default is `eol=crlf` on Windows and `eol=lf` on all other platforms» (misma página). Por eso los archivos que tienen que llegar iguales a todas partes, como los guiones de Linux, llevan su `eol`. **Qué no es:** el `.editorconfig`, que leen los editores al guardar y que git no lee (`GEN` A.1, L2536-L2537); es opcional, porque el Plan no lo nombra.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | La computadora nueva compila con el SDK que dice el repositorio, o falla con un mensaje claro; los guiones llegan con LF | C3: en el compromiso, `global.json`, etiquetas y `.gitattributes`; `.editorconfig`, opcional. Variación de E4: con Windows en la estación, sin `.gitattributes` el guion llega con CRLF (EJ-N6.7) |
| E1, E2 | No aplica como escenario propio: su código compila con el SDK que fija este tema | — |
| E3, E5, E6 | No aplica: no compilan ni corren guiones del repositorio | — |
| E7 | No aplica: un cambio de SDK entra como cualquier cambio, por rama y PR ([U-N6.1](#u-n6-1)) | — |

En C1 hay diferencia: con la línea B, quien programa usa el SDK de `global.json`; con la línea C, además, el asistente de código corre dentro del entorno fijado y no instala versiones por su cuenta (criterio de esta guía). La versión no se cambia «porque el asistente la tenía».

#### 4. Ejemplos concretos

**El repositorio de guías como modelo.** Su raíz trae los dos archivos, y valen para todos sus ejemplos. El `global.json`, completo:

```json
{
  "sdk": {
    "version": "10.0.403",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
```

Con `latestPatch`, según la fila citada de Microsoft Learn, acepta 10.0.403 o un parche más alto de la misma banda (10.0.4xx) y, si no encuentra ninguno, falla: un SDK 10.0.400 o 10.0.500 no le sirve. Esto lo dice la documentación; aquí no se corrió. `disable` es la opción para repositorios con archivos de bloqueo de paquetes (*lock files*: «set `rollForward` to `disable` so the SDK version and dependency graph stay in lockstep», Microsoft Learn, misma página); el repositorio de guías no los usa. Que `dotnet --version` da 10.0.403 con este archivo está capturado en EJ-N6.3, que corre con él (`EJ-N6.3/SALIDA.md`, §4, «Herramientas»); el SDK se usa en la guía 1, [T-N1.1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-1-2).

Un `.gitattributes` corto para el repositorio del caso, con las líneas de la raíz del repositorio de guías que lo componen (L4, L7, L25 a L28, L31, L34 y L35):

```gitattributes
# Regla general: git decide si es texto, lo guarda con LF y lo entrega
# con el fin de línea nativo de cada sistema (CRLF en Windows, LF en Linux).
* text=auto

# Visual Studio: la solución va con CRLF.
*.sln       text eol=crlf

# Guiones de Windows con CRLF; guiones de Linux con LF, aunque se clonen en Windows.
*.cmd       text eol=crlf
*.bat       text eol=crlf
*.ps1       text eol=crlf
*.sh        text eol=lf

# Lo que se copia a un contenedor Linux: LF siempre.
Dockerfile  text eol=lf

*.png       binary
*.jpg       binary
```

La línea de `*.sln` vale para los archivos de solución clásicos, como `Ejemplos/Ejemplos.sln` del repositorio de guías. Con el SDK 10, `dotnet new sln` crea un `.slnx` (salida de EJ-N1.1, paso 1.3), que este `.gitattributes` deja en `* text=auto`; el repositorio de guías no le suma una regla propia.

Una regla por extensión: git no expande llaves, y `*.{cmd,bat} text eol=crlf` deja esos archivos en LF sin avisar (`N5X/README.md:L17`, E5-7).

**EJ-N6.17 (E).** Demuestra que dos imágenes «de .NET 10» traen SDK distintos y compilan DLL distintas, y que un `global.json` versionado rechaza la que no corresponde. Precondiciones: Docker y la carpeta `N5X/e6-imagen-dev-vs-ci/` (`experimento.sh`, `fuente/` con `Hola.csproj` y `Program.cs`, `global.json.ci`). Resultado registrado (`N5X/salidas/E5-6-imagen-dev-vs-ci.txt`, completo):

```text
## 1. Sin global.json: cada imagen usa el SDK que trae
ci-1 → SDK 10.0.400 | sha256 7d4068f0767ac59e… | Hola desde .NET 10.0.11
ci-2 → SDK 10.0.400 | sha256 7d4068f0767ac59e… | Hola desde .NET 10.0.11
dev-1 → SDK 10.0.100-rc.2.25502.107 | sha256 facbe3a469f83790… | Hola desde .NET 10.0.0

## 2. Con global.json versionado en el repo (10.0.400, latestPatch, sin prerelease)
ci-3 → SDK 10.0.400 | sha256 7d4068f0767ac59e… | Hola desde .NET 10.0.11
dev-2 → SDK The command could not be loaded, possibly because: | FALLA: Requested SDK version: 10.0.400
```

Cómo se lee: sin `global.json`, la imagen de desarrollo compiló con una versión preliminar (`rc.2`) y salió otra DLL (otro `sha256`: el *hash*, una huella de 64 caracteres hexadecimales que cambia si cambia un solo byte del archivo); con el archivo, esa imagen no compila y el error nombra la versión pedida. La falla es lo bueno: avisa antes de que dos personas compilen distinto. Las versiones (10.0.400, `rc.2`) son las de aquella corrida, no las del repositorio de guías (10.0.403).

**EJ-N6.7 (E).** Demuestra qué le pasa a un repositorio sin `.gitattributes` clonado con la configuración típica de Windows (`core.autocrlf=true`) y montado en un contenedor Linux, y que la regla en el repositorio lo arregla. Precondiciones: Docker, `git` y `N5X/e3-clon-windows-en-linux/experimento.sh`; el guion simula la estación Windows con opciones de git de una sola orden (`experimento.sh:L2-L3`). Resultado registrado (`N5X/salidas/E5-3-clon-windows-en-linux.txt`, completo):

```text
## A. Sin .gitattributes: clon en 'Windows' (autocrlf=true), montado en Linux
$W/clon-a/build.sh: Bourne-Again shell script, ASCII text executable, with CRLF line terminators
-- git como root sobre archivos de otro UID:
fatal: detected dubious ownership in repository at '/w'
To add an exception for this directory, call:

-- con safe.directory declarado para /w:
 M build.sh
 M notas.txt
-- ejecutar el script:
bash: line 1: ./build.sh: Permission denied
exit=126
build.sh: line 2: set: pipefail^M: invalid option name
exit=2
/usr/bin/env: 'bash\r': No such file or directory
/usr/bin/env: use -[v]S to pass options in shebang lines
exit=127

## B. Con política en el repo: .gitattributes (eol=lf) + bit de ejecución registrado en git
100755 869db7b7bed87a278624fc00bddaa7c6f077ec77 0	build.sh
$W/clon-b/build.sh:  Bourne-Again shell script, ASCII text executable
$W/clon-b/notas.txt: ASCII text
status: []
build OK en Linux
```

Cómo se lee la parte A: el guion llegó con CRLF; git ve dos archivos «modificados» que nadie tocó (` M`); el guion no corre por falta de permiso de ejecución (código 126), y cuando se lo fuerza, el `\r` final rompe cada línea (`pipefail^M`, `'bash\r'`). El «dubious ownership» es otra falla: git, corriendo como root en el contenedor, no acepta un repositorio de otro usuario; se evita con `--user`, como en [T-N6.2.3](#t-n6-2-3). Parte B: con `.gitattributes` (`* text=auto eol=lf` y `*.sh text eol=lf`, `experimento.sh:L27-L33`) y el bit de ejecución registrado (`git update-index --chmod=+x build.sh`, L35), el mismo clon queda limpio. El `.gitattributes` de arriba usa `* text=auto` sin `eol=lf` general; lo que E5-3 prueba de él es la regla de `*.sh`. La combinación completa no se corrió: SIN VERIFICAR.

Dónde: `N5X/` = `Guides/Metodologia-Entorno-Desarrollo/Examples/N5-entornos-en-contenedores/` del repositorio público Lab-Documentos, revisión `19fa5b9`; las dos salidas están en `N5X/salidas/`. El `global.json` y el `.gitattributes` de la raíz del repositorio de guías, en su revisión de la etapa 0 (`79d501f`).

#### 5. Preguntas guía

- ¿Qué archivo del repositorio dice con qué SDK se compila, y qué tiene que ver tu compañero si no tiene ese SDK?
  *Pista:* parte 2, el primer bloque; parte 4, el `global.json` con `latestPatch` y el error de EJ-N6.17.
- ¿Qué cambia si tu compañero usa Windows? ¿Qué archivo lo resuelve sin que él toque su configuración?
  *Pista:* parte 2, el tercer bloque, y la parte A de EJ-N6.7 en la parte 4.
- Te pasan un `global.json` con `"rollForward": "latestMajor"`. ¿Fija el SDK? ¿Qué le preguntarías al autor?
  *Pista:* parte 4, el párrafo que sigue al `global.json`, y el campo `rollForward` del anexo.
- ¿Cuándo no aplica? Un `global.json` no hace falta en un experimento suelto que sólo vos vas a compilar; en el repositorio del caso, que compilan otros, siempre aplica.
  *Pista:* parte 1, las tres decisiones que viajan con el clon, y la primera fila de la parte 6.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Sin `global.json`: «cada uno con el SDK que tenga» | `global.json` con versión completa, `rollForward` elegido a propósito y `allowPrerelease: false` |
| `image: postgis/postgis:latest` | `image: postgis/postgis:18-3.7` |
| «Configurá `core.autocrlf` en tu máquina» | La regla está en `.gitattributes` y viaja con el clon; lo que tiene que llegar igual a todas partes lleva su `eol` |
| `*.{cmd,bat} text eol=crlf` | Una línea por extensión |

**Antipatrones.** Pedirle a cada persona que configure git a mano; desactivar el error del SDK borrando el `global.json`; escribir `10.0` en `version` («Doesn't support version numbers like 10, 10.0, or 10.0.x», Microsoft Learn); creer que `global.json` fija la imagen o el runtime.

**Puntos clave.**
- `global.json` fija el SDK; si falta, falla en vez de compilar distinto.
- La etiqueta con versión fija qué programa trae la imagen; `latest`, no.
- `.gitattributes` fija el fin de línea de los archivos con `eol` en todas las computadoras; al resto lo guarda con LF y lo entrega según cada máquina.
- La promesa es «mismo SDK», no «misma imagen».

#### 7. Anexo

Preguntas para completar el `global.json` de la parte 4 (son de `GEN` A.3, L2607):

| Campo | Pregunta que lo completa |
| --- | --- |
| `version` | ¿Qué SDK exacto usa el equipo y trae la imagen de compilación? |
| `rollForward` | ¿Hay archivos de bloqueo de paquetes? Si hay, `disable`; si no, ¿qué parches se aceptan? |
| `allowPrerelease` | ¿Alguien puede compilar con una versión preliminar? En el caso, no |

Plantilla comentada de `.gitattributes` (preguntas de `GEN` A.2, L2580):

| Campo | Pregunta que lo completa |
| --- | --- |
| `* text=auto` | ¿Git decide solo qué es texto? |
| `*.sh text eol=lf` | ¿Qué archivos corre Linux, aunque se clonen en Windows? |
| `*.cmd text eol=crlf` | ¿Qué archivos exige Windows con CRLF? |
| `*.png binary` | ¿Qué binarios podría confundir git con texto? |

**Lista de verificación.**
- [ ] `global.json` en la raíz, con versión completa y `rollForward` elegido.
- [ ] Toda imagen nombrada con la etiqueta con versión más específica que publica su publicador; ninguna `latest`.
- [ ] `.gitattributes` en la raíz, una regla por extensión, con `*.sh` en LF.
- [ ] Al agregar `.gitattributes` a un repositorio que ya existe, un commit aparte con `git add --renormalize .` (`GEN` A.2, L2603).

**Fuentes.**
- Microsoft Learn: [*global.json overview*](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json); git-scm.com: [*gitattributes*](https://git-scm.com/docs/gitattributes). Consultadas el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`) y `Guides/Metodologia-Entorno-Desarrollo/Examples/N5-entornos-en-contenedores/` (`N5X/`), con `e3-clon-windows-en-linux/`, `e6-imagen-dev-vs-ci/` y sus salidas en `salidas/`.
- Repositorio de guías: `global.json` y `.gitattributes` de la raíz, revisión `79d501f`.

<a id="t-n6-3-3"></a>
### T-N6.3.3 Devcontainer (opcional)

Marca PPS: opcional · Escenarios: E4 · Ejemplos: EJ-N6.8 (E, contraejemplo; configuración sin corrida)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es un contenedor de desarrollo, qué capas fija y cuáles no, y cómo reconocer uno que no conviene copiar.

**Qué se necesita.** [T-N6.3.1](#t-n6-3-1) y [T-N6.3.2](#t-n6-3-2).

Un editor puede trabajar «dentro» de un contenedor: el código se edita en la computadora, pero se compila y depura con las herramientas de la imagen. Suena a solución total, y no lo es. El Plan de Trabajo de la PPS nombra para el entorno Visual Studio Code, Git y un «motor de contenedores de licencia permitida», no un contenedor de desarrollo; por eso el tema es opcional. Sirve para saber evaluarlo cuando alguien lo propone.

#### 2. Definición

**¿Cómo uso el SDK y el depurador de una imagen sin instalarlos en mi computadora, con la receta guardada en el repositorio?**

**Respuesta: con un devcontainer, un contenedor de desarrollo definido por un archivo `devcontainer.json` del repositorio.**

Resuelve no instalar el SDK en la computadora: el editor o una CLI se conectan al contenedor «para editar, compilar y depurar». La especificación es abierta: «An open specification for enriching containers with development specific content and settings» ([containers.dev](https://containers.dev/), consultado el 2026-12-09). **Qué no es:** la imagen de la aplicación ([U-N6.4](#u-n6-4)), que corre el sistema sin SDK; el devcontainer es para quien programa.

**¿Qué sigue sin fijar aunque todo el equipo trabaje dentro del mismo contenedor de desarrollo?**

**Respuesta: los bytes del código, los paquetes, el proceso de build de quien no lo usa y la procedencia. Lo que fija depende de cómo nombra la imagen: con digest, la capa 4 y el SDK que trae; con etiqueta con versión, el SDK; con etiqueta flotante (`sdk:10.0`), nada estable.**

Lo dice la guía de entorno: «La 4 y la parte de la 2 que trae la imagen, **sólo** por digest […]. Quedan abiertas la 1, la 3, la 5 para las estaciones que no lo usan, y la 6»; un `.cs` en cp1252 «falla igual adentro». **Qué no es:** la solución a todo. La señal de alarma es «una regla que sólo se cumple "si usás el devcontainer"»: lo que tiene que ser idéntico lo declara el repositorio (`global.json`, `.gitattributes`), con o sin contenedor.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | Una forma opcional de compilar en la computadora nueva sin instalar el SDK; la demostración de E4 no lo necesita | C3: fuera del compromiso. Variación de E4: en una estación Windows, el devcontainer no reemplaza a `.gitattributes` |
| E1, E2 | No aplica como escenario propio: el código de E1 y E2 compila igual con o sin devcontainer | — |
| E3, E5, E6, E7 | No aplica: no compilan el repositorio | — |

En C1, con la línea C, el asistente de código corre dentro del entorno fijado (criterio de esta guía): si el equipo usa devcontainer, el asistente trabaja en él y no instala versiones por su cuenta.

#### 4. Ejemplos concretos

**EJ-N6.8 (E, contraejemplo de alcance).** Demuestra cómo un devcontainer real puede fijar menos de lo que parece y pedir más de lo que el caso necesita. Es configuración: se lee, no se corre, y nada de esta sección se presenta como su salida. Precondiciones para leerlo: la carpeta `.devcontainer/` del repositorio público Lab-E2E.WebBlazor (`devcontainer.json`, `Dockerfile`, `dev.sh`), revisión `1f02f40`. Lo que se observa, línea por línea:

- **Otro alcance.** Es un entorno para compilar una aplicación MAUI de Android e instalarla en un teléfono conectado por USB (`devcontainer.json:L2`, `dev.sh:L3`). El caso de estudio no usa MAUI en este complemento.
- **Más privilegios.** Corre con `--privileged` (`devcontainer.json:L6`) y monta los dispositivos USB del anfitrión (`L11`): el contenedor ve el hardware de la computadora.
- **Etiqueta flotante.** La imagen base es `mcr.microsoft.com/dotnet/sdk:10.0` (`Dockerfile:L9`): cualquier SDK 10.0.x que esa etiqueta tenga el día de la construcción.
- **Paquetes sin versión.** El JDK y las herramientas se instalan con `apt-get install` sin número (`Dockerfile:L17-L22`).
- **Sin archivos de capa 1 y 2.** El repositorio no tiene `global.json` ni `.gitattributes` en la raíz (`git ls-tree origin/main`, 2026-12-09): ninguna regla de [T-N6.3.2](#t-n6-3-2) se cumple fuera del contenedor, y adentro el SDK lo decide la etiqueta.

Resultado esperado de la lectura: poder decir que, con una etiqueta flotante y sin digest, no fija nada estable (la capa 4 y el SDK los decide el día de la construcción), y que tampoco cubre las capas 1 y 3. No se corre: pide modo privilegiado, un teléfono por USB y una imagen fuera de las fijadas por estas guías.

#### 5. Preguntas guía

- Te proponen un devcontainer para el caso. ¿Qué capas fija, y qué archivo tiene que seguir en el repositorio aunque lo adopten?
  *Pista:* parte 2, el segundo bloque, y la primera fila de la parte 6.
- Leé un `devcontainer.json`: ¿con qué etiqueta baja la imagen, y la acompaña un `global.json`?
  *Pista:* parte 4, la etiqueta flotante y los archivos de capa 1 y 2 de EJ-N6.8.
- ¿Cuándo no aplica? Cuando la regla del equipo sólo se cumpliría «si usás el devcontainer», o cuando pide privilegios o hardware que el caso no necesita.
  *Pista:* parte 2, el «qué no es» del segundo bloque, y los privilegios de EJ-N6.8 en la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `"image": "mcr.microsoft.com/dotnet/sdk:10.0"` y nada más | Etiqueta con versión completa (`sdk:10.0.403`) y `global.json` en el repositorio |
| `--privileged` «por si acaso» | Sin privilegios, salvo una necesidad escrita (criterio de esta guía) |
| «Si no usás el devcontainer, no compila» | Compila igual con o sin él: lo idéntico lo declara el repositorio |

**Antipatrones.** Usar el devcontainer como única fuente de verdad del SDK; copiar uno pensado para otro proyecto; correrlo como root sobre el repositorio montado (git lo rechaza: «dubious ownership», EJ-N6.7 en [T-N6.3.2](#t-n6-3-2)).

**Puntos clave.**
- Un devcontainer es un contenedor de desarrollo definido por `devcontainer.json`.
- Con digest fija la capa 4 y el SDK que trae la imagen; con etiqueta con versión, el SDK; con etiqueta flotante, nada estable. Nunca los bytes ni los paquetes.
- En el caso es opcional: el Plan no lo pide.
- Lo que tiene que ser idéntico vive en el repositorio, no en el contenedor.

#### 7. Anexo

Plantilla comentada de un `devcontainer.json` mínimo para el caso. Es ILUSTRATIVO: no se corrió en estas guías y no hay salida que la respalde.

```jsonc
{
  // ¿Qué nombre ve el editor?
  "name": "caso-de-estudio",
  // ¿Qué imagen, con etiqueta con versión? Coincide con global.json.
  "image": "mcr.microsoft.com/dotnet/sdk:10.0.403",
  // ¿Qué se corre una vez creado? Comprueba el SDK que manda global.json.
  "postCreateCommand": "dotnet --version"
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `image` | ¿Qué etiqueta con versión, y coincide con la de `global.json`? |
| `postCreateCommand` | ¿Qué orden muestra que el entorno es el declarado? |
| `runArgs` | ¿Hace falta algún privilegio? En el caso, no |

**Lista de verificación.**
- [ ] La imagen va con etiqueta con versión (o digest, [T-N6.3.4](#t-n6-3-4)).
- [ ] `global.json` y `.gitattributes` siguen en el repositorio.
- [ ] Sin `--privileged` ni dispositivos del anfitrión.
- [ ] El repositorio compila también sin el devcontainer.

**Fuentes.**
- [containers.dev](https://containers.dev/), consultada el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`).
- Lab-E2E.WebBlazor (repositorio público), revisión `1f02f40`: `.devcontainer/` (`devcontainer.json`, `Dockerfile`, `dev.sh`).

<a id="t-n6-3-4"></a>
### T-N6.3.4 Etiqueta y digest (opcional)

Marca PPS: opcional · Escenarios: E4 · Ejemplos: EJ-N6.16 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** Por qué una etiqueta con versión no garantiza que la imagen no cambió, cómo se nombra una imagen por su contenido y cuándo vale la pena hacerlo.

**Qué se necesita.** La etiqueta con versión de [T-N6.3.2](#t-n6-3-2) e imagen y contenedor de [U-N6.2](#u-n6-2).

Una etiqueta es un nombre, y el publicador puede hacer que ese nombre apunte a otra imagen. Casi siempre lo hace para aplicar parches de seguridad al sistema operativo de la imagen, sin cambiar el SDK. Para desarrollar eso alcanza; para afirmar «es exactamente la misma imagen» no. Esta sección muestra la diferencia con una salida real y deja la decisión para cuando el sistema se publique.

#### 2. Definición

**¿Qué identificador de una imagen no cambia nunca, aunque el publicador vuelva a usar el mismo nombre?**

**Respuesta: el digest, el resumen criptográfico (`sha256:…`) del contenido de la imagen.**

Resuelve «misma imagen». Docker: «A Docker image digest is a unique, cryptographic identifier (SHA-256 hash) representing the content of a Docker image», y «Unlike tags, which can be reused or changed, a digest is immutable» ([docs.docker.com, *Image digests*](https://docs.docker.com/dhi/core-concepts/digests/), consultado el 2026-12-09). **Qué no es:** una etiqueta con versión: `sdk:8.0.425` «garantiza la versión de .NET, pero se rehace ante cambios de la base».

**¿Qué se pierde al nombrar la imagen por su contenido?**

**Respuesta: los parches automáticos: el digest no se mueve, y por eso tampoco recibe las correcciones que el publicador suma a la etiqueta.**

Resuelve cuándo usarlo. El laboratorio lo resume: «El digest no se mueve y por eso tampoco recibe esos parches» (`N5X/README.md:L12`). La guía de entorno lo pide en «toda imagen que el repo nombra para construir lo publicado», con un bot que proponga el digest nuevo, y para desarrollar dice que «alcanza "mismo SDK"». **Qué no es:** lo que el practicante necesita para desarrollar el caso. Si la instalación en el organismo cuenta como «lo publicado» depende del entorno de destino, que el Plan de Trabajo de la PPS deja «a confirmar»: hasta entonces, opcional.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | Si el organismo pide «la misma imagen» que se probó, el digest la identifica | C3: el compromiso usa etiqueta con versión; el digest va en lo opcional (`X`). Sin diferencia por sistema operativo |
| E1, E2 | No aplica: su código no cambia con la forma de nombrar la imagen | — |
| E3, E5, E6, E7 | No aplica: no nombran imágenes | — |

En C1 no hay diferencia entre las líneas B y C.

#### 4. Ejemplos concretos

**EJ-N6.16 (E).** Demuestra que una etiqueta, aun la «fija», apunta hoy a otro contenido que la copia bajada antes: mismo SDK, otro sistema operativo. Precondiciones: Docker con `buildx` (el complemento de construcción de Docker; aquí se usa su orden `imagetools inspect`, que lee el registro sin bajar la imagen) y `N5X/e2-etiqueta-vs-digest/experimento.sh`. Las dos órdenes que leen el digest (`experimento.sh:L8-L9`):

```bash
# El digest de la imagen que bajaste
docker image inspect "$REPO:$TAG" --format '{{index .RepoDigests 0}}' | cut -d@ -f2
# El digest al que apunta hoy la etiqueta en el registro
docker buildx imagetools inspect "$REPO:$TAG" --format '{{.Manifest.Digest}}'
```

Resultado registrado (`N5X/salidas/E5-2-etiqueta-vs-digest.txt`, secciones 1, 2 y 4 completas; de la 3, las dos líneas de OpenSSL):

```text
## 1. ¿A qué contenido apunta la etiqueta?
mcr.microsoft.com/dotnet/sdk:8.0 en esta máquina (bajada antes) -> sha256:78235e09001f52b6592c458ac010775ebac6725422e80cd0c1650590f67b2743
mcr.microsoft.com/dotnet/sdk:8.0 hoy en el registro            -> sha256:ec9c0a0dc5f60adc2065762050638dd5ed5facfc53716d4580a42d86027c8e80
mcr.microsoft.com/dotnet/sdk:8.0.425 (etiqueta 'fija') hoy       -> sha256:ec9c0a0dc5f60adc2065762050638dd5ed5facfc53716d4580a42d86027c8e80
=> la etiqueta se MOVIÓ: mismo nombre, otro contenido

## 2. ¿Qué cambió? Versión de .NET declarada en la configuración de cada imagen
local : creada 2026-09-19T00:59:02.8596403Z DOTNET_RUNNING_IN_CONTAINER=true DOTNET_VERSION=8.0.31 ASPNET_VERSION=8.0.31 DOTNET_GENERATE_ASPNET_CERTIFICATE=false DOTNET_NOLOGO=true DOTNET_SDK_VERSION=8.0.425 DOTNET_USE_POLLING_FILE_WATCHER=true 
remota: creada 2026-10-06T05:00:22.051560164Z DOTNET_VERSION=8.0.31 ASPNET_VERSION=8.0.31 DOTNET_SDK_VERSION=8.0.425
...
local : openssl 3.0.20-1~deb12u2
remota: openssl 3.0.22-1~deb12u1
...
## 4. Uso en Dockerfile / devcontainer.json (la etiqueta queda como comentario legible; manda el digest)
FROM mcr.microsoft.com/dotnet/sdk:8.0@sha256:78235e09001f52b6592c458ac010775ebac6725422e80cd0c1650590f67b2743
```

Cómo se lee: la etiqueta `8.0` y la «fija» `8.0.425` apuntan hoy al mismo digest, distinto del que se había bajado; el SDK es el mismo (8.0.425), pero cambiaron OpenSSL, Perl, PCRE2, expat y tzdata (la sección 3 entera lista nueve paquetes). La forma `repo:etiqueta@sha256:…` deja la etiqueta como «referencia humana» y «manda el digest». Las versiones (`sdk:8.0`, 8.0.425) son las de aquella corrida, de octubre de 2026; .NET 8 ya salió de soporte y el repositorio del caso usa el SDK 10.0.403 (`GEN` A.3, L2619).

Para el caso, la prueba propia la deja EJ-N6.6 ([T-N6.2.2](#t-n6-2-2)): su `SALIDA.md` registra que `postgis/postgis:18-3.7` se corrió con el digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, de una imagen creada el 2026-12-07T16:54:38Z (`EJ-N6.6/SALIDA.md:L20`, `L131` y `L251`). Docker Hub da para esa etiqueta una última actualización el 2026-12-07T16:55:41Z (consultado el 2026-12-09), un minuto después de creada la imagen que bajó el ejemplo. Lo que sigue SIN VERIFICAR es si antes apuntaba a otro digest; eso lo dirá una corrida posterior que compare con este.

Dónde: `N5X/e2-etiqueta-vs-digest/` y `N5X/salidas/E5-2-etiqueta-vs-digest.txt`, en el repositorio público Lab-Documentos, revisión `19fa5b9`.

#### 5. Preguntas guía

- Tu compose dice `postgis/postgis:18-3.7` y el de tu compañero también. ¿Están usando la misma imagen? ¿Cómo lo comprobás?
  *Pista:* parte 2, el primer bloque; parte 4, la sección 1 de EJ-N6.16 y el digest que registra EJ-N6.6.
- Alguien fija todas las imágenes por digest y no las toca en cinco meses. ¿Qué gana y qué pierde?
  *Pista:* parte 2, el segundo bloque, y la última fila de la parte 6.
- ¿Cuándo no aplica? Para desarrollar el caso: con etiqueta con versión y `global.json` alcanza «mismo SDK». Aplica cuando hay que entregar exactamente la imagen que se probó.
  *Pista:* parte 1, para qué alcanza la etiqueta con versión; parte 3, la fila E4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Usamos `8.0.425`, así que es la misma imagen» | «Es el mismo SDK; para la misma imagen, el digest» |
| Digest pegado sin etiqueta: `sdk@sha256:…` | `sdk:10.0.403@sha256:…`: se lee la versión y manda el digest |
| Digest fijado y olvidado | Digest con alguien o un bot que lo actualiza |

**Antipatrones.** Llamar «fija» a una etiqueta con versión; fijar por digest sin plan de actualización; exigir digest en el desarrollo, donde alcanza «mismo SDK».

**Puntos clave.**
- La etiqueta es un nombre que se mueve; el digest es el contenido y no se mueve.
- Una etiqueta con versión da «mismo SDK»; el digest, «misma imagen».
- El digest no recibe parches solo.
- En el caso es opcional hasta que el organismo confirme qué es «lo publicado».

#### 7. Anexo

Plantilla comentada de una línea de imagen por digest:

```dockerfile
# ¿Qué versión lee una persona? La etiqueta. ¿Qué contenido baja Docker? El digest.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:<digest leído con docker image inspect>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| La etiqueta | ¿Qué versión tiene que reconocer quien lee? |
| `@sha256:…` | ¿De qué corrida registrada sale este digest? |
| Quién lo actualiza | ¿Qué persona o qué bot propone el digest nuevo cuando hay parches? |

**Lista de verificación.**
- [ ] Cada digest sale de una corrida registrada, no de memoria.
- [ ] La etiqueta queda escrita junto al digest.
- [ ] Hay un responsable de actualizarlo.
- [ ] Está decidido, por escrito, si la imagen es «lo publicado».

**Fuentes.**
- docs.docker.com: [*Image digests*](https://docs.docker.com/dhi/core-concepts/digests/), consultada el 2026-12-09.
- Lab-Documentos (repositorio público), revisión `19fa5b9`: `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`) y `Guides/Metodologia-Entorno-Desarrollo/Examples/N5-entornos-en-contenedores/` (`N5X/`), con `e2-etiqueta-vs-digest/` y su salida en `salidas/`.
- Repositorio de guías: `Ejemplos/Complementos/Entorno/EJ-N6.6/SALIDA.md`, §1 (el digest de `postgis/postgis:18-3.7`).

<a id="u-n6-4"></a>
## U-N6.4 Imagen de la aplicación

Marca PPS: esencial, los dos temas

**Qué es.** Al terminar la guía 1, la API y el panel del caso compilan y corren en la computadora de quien los escribió, con el SDK de .NET instalado o con la imagen del SDK. El organismo, la demostración y la computadora de un compañero no tienen por qué tener ese SDK. Esta unidad empaqueta cada aplicación en una imagen que trae sólo lo necesario para correr, y deja la cadena de conexión afuera, para que llegue al correr. El Plan de Trabajo de la PPS lo pide así: «base, API y panel en contenedores levantados juntos, igual en cada equipo, en la demostración y en el organismo». Levantarlos juntos, con la base, es de [U-N6.5](#u-n6-5).

**Para quién.** El practicante que cierra la porción del tramo (E1) y la del bacheo (E2) y prepara la demostración en otra computadora (E4; [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), en el compromiso de la PPS (C3; [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); en primer lugar, el referente de «contenedores y base» del equipo. Es lo mismo con el desarrollo tradicional que con SDD: la imagen no cambia con el método.

**Qué deja.** Escribir el Dockerfile de dos etapas de la API y el del panel, construir las dos imágenes con etiqueta fija y probar, con una orden cada cosa, que la imagen final no tiene SDK, que la cadena de conexión no está en la imagen y que llega al correr. Se comprueba reproduciendo los pasos 1, 5, 6 y 7 de la salida de EJ-N6.10 y explicando cada resultado. Es la parte de la imagen del punto 4 de la definición de terminado del Plan de Trabajo, «revisada (…), integrada, y el sistema levanta desde cero»; el «desde cero» completo se comprueba en [U-N6.5](#u-n6-5). La prueba de humo de la imagen, que la imagen arranca y responde, la escribe la guía 2.

**Qué hay que saber antes.**
- [U-N6.2](#u-n6-2) (este complemento, «Contenedores, imágenes, volúmenes»): imagen, etiqueta, contenedor y `docker run`.
- [U-N6.3](#u-n6-3) (este complemento, «Entorno fijado»): `global.json` y por qué la etiqueta lleva versión de parche.
- [U-N1.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) (guía 1, «Estructura física»): un proyecto por capa y quién referencia a quién; la imagen de la API copia los cinco proyectos que alcanza.
- [U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) (guía 1, «La API como adaptador de entrada»): la API que se empaqueta, la de EJ-N3.16 ([T-N3.1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-5)).
- [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) (guía 1, «Página Interactive Server»): qué es el panel Blazor. Lo que se empaqueta aquí es el proyecto Panel de EJ-N3.16, que sólo referencia `Contracts` y todavía es la página de la plantilla, no la página de U-N4.1.
- [T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2) (guía 1, «Variables de entorno y Secret Manager»): cómo lee la API la variable `ConnectionStrings__Tramos`. Aquí sólo se ve cómo le llega al contenedor.

**Ejemplo base.** **EJ-N6.10 (AC, construido).** Las dos secciones usan el mismo ejemplo; cada una muestra su parte.
- **Qué demuestra:** las imágenes `tramos-api:0.1.0` y `tramos-panel:0.1.0`, cada una con un Dockerfile de dos etapas; que en la imagen final no hay SDK; que la cadena de conexión no está en la imagen y llega al correr, con un archivo de variables que vive fuera del repositorio.
- **Precondiciones:** Docker Engine con BuildKit, el constructor que Docker usa por omisión; las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403` y `mcr.microsoft.com/dotnet/aspnet:10.0.14`; acceso a nuget.org para bajar los paquetes; `curl`. El código que se empaqueta es el de EJ-N3.16, `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/`, el último paso de la cadena de la guía 1. No se copia: el Dockerfile lo toma por su ruta en el repositorio.
- **Resultado esperado:** dos imágenes de unos 350 MB, contra 1,29 GB del SDK; `dotnet build` dentro de la imagen final responde «No .NET SDKs were found»; sin la variable, la API responde 500 en el primer pedido que usa la base; con la variable, la misma imagen la recibe y busca el servidor `db`.
- **Dónde:** `Ejemplos/Complementos/Entorno/EJ-N6.10/`, con su `README.md`, `correr.sh` y `SALIDA.md` (corrida del 2026-12-09). Los dos Dockerfiles y sus `.dockerignore` se transcriben como están en la revisión `95c5fdd`; después ID-1 les sumó el argumento `PREFIJO` y líneas a la lista de permitidos (revisión `73400dc`). Los pasos llevan los números de `SALIDA.md`: 1 a 5 y 8 en T-N6.4.1, 6 y 7 en T-N6.4.2.
- **Entorno de las salidas de este capítulo** (el digest, la huella que identifica el contenido exacto de una imagen, es de [T-N6.3.4](#t-n6-3-4)): Docker Engine 29.10.1 (Compose v5.8.1 está, pero no se usa aquí); `sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`, el SDK del `global.json` de la raíz; `aspnet:10.0.14`, digest `sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c`, el runtime que trae ese SDK; los paquetes, con las versiones de `Directory.Packages.props` (EF Core 10.0.12, Npgsql 10.0.3). Desde aquí se dice «las de EJ-N6.10».

**Temas.** [T-N6.4.1 Dockerfile multi-stage](#t-n6-4-1) · [T-N6.4.2 Configuración por variables](#t-n6-4-2)

<a id="t-n6-4-1"></a>
### T-N6.4.1 Dockerfile multi-stage

Marca PPS: esencial · Escenarios: E1, E2, E4 · Ejemplos: EJ-N6.10 (AC, construido; ver la apertura); EJ-N6.9 (E\*, sin salida registrada)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir un Dockerfile en dos etapas: la primera compila y publica con el SDK, y la segunda arma la imagen que corre la API con el runtime y lo publicado, nada más. También, a decidir qué archivos del repositorio ve la construcción y a ordenar las instrucciones para que el caché ahorre tiempo.

**Qué se necesita.** Haber corrido un contenedor desde una imagen con etiqueta fija ([U-N6.2](#u-n6-2), [U-N6.3](#u-n6-3)); saber compilar la API de la guía 1 con la imagen del SDK.

Una imagen es una plantilla de sólo lectura con todo lo que el contenedor necesita ([T-N6.2.1](#t-n6-2-1)). Para la API hay dos maneras de armarla: con el SDK adentro, que compila pero pesa 1,29 GB y trae el compilador a producción, o en dos etapas, donde el SDK sólo compila y la imagen final recibe el resultado. Esta sección arma la segunda con EJ-N6.10, mide qué queda en la imagen final y qué no, y la compara con el Dockerfile del laboratorio que la inspira, EJ-N6.9. El mismo Dockerfile, con otra ruta, sirve para el panel.

#### 2. Definición

**¿Cómo armo, desde el repositorio, una imagen que corre la API ya compilada, sin llevar a la imagen final el compilador ni el código fuente?**

**Respuesta: con un Dockerfile de varias etapas (*multi-stage build*): una etapa con el SDK compila y publica, y la etapa final, sobre una imagen que sólo tiene el runtime, copia lo publicado.**

Un Dockerfile es el archivo de texto con las instrucciones para construir una imagen: de qué imagen parte (`FROM`), qué archivos copia (`COPY`), qué órdenes corre (`RUN`) y qué programa arranca (`ENTRYPOINT`). Resuelve que la imagen que corre en el organismo no tenga nada que no use. La documentación de Docker lo dice así: «With multi-stage builds, you use multiple `FROM` statements in your Dockerfile», y «You can selectively copy artifacts from one stage to another, leaving behind everything you don't want in the final image» (*Multi-stage builds*). Cada `FROM` empieza una etapa; la etapa se nombra con `AS`, y `COPY --from=<nombre>` toma archivos de ella. Lo que no se copia, el SDK y los archivos intermedios, no llega a la imagen final. Medido en EJ-N6.10: en la imagen de la API, `docker history` muestra una sola capa con la aplicación, `COPY /app .`, de 7,53 MB, y ninguna capa del SDK. **Qué no es:** copiar a la imagen la carpeta `bin` o la salida de `dotnet publish` que quedó en la computadora del autor. Esa carpeta depende del SDK, de los paquetes y del sistema de esa computadora; la etapa de compilación, en cambio, compila desde el repositorio con el SDK de la etiqueta, en cualquier computadora. Tampoco es una imagen de una sola etapa sobre el SDK: corre, pero la imagen final lleva el compilador.

**¿Qué necesita tener instalado la computadora que sólo ejecuta la API, si no la compila?**

**Respuesta: el runtime de ASP.NET Core, que ejecuta una aplicación ya compilada; el SDK, que además compila, sólo hace falta en la etapa de compilación.**

El SDK es el kit de desarrollo de .NET: compilador, `dotnet build`, `dotnet publish` y también el runtime. El runtime es sólo la parte que ejecuta lo compilado. Microsoft publica las dos cosas como imágenes separadas: `mcr.microsoft.com/dotnet/sdk` y `mcr.microsoft.com/dotnet/aspnet`, que trae el runtime de .NET y el de ASP.NET Core. Resuelve el tamaño y lo que se expone: medido en EJ-N6.10, `aspnet:10.0.14` pesa 342 MB y `sdk:10.0.403`, 1,29 GB, y la imagen de la API queda en 352 MB. La guía de entorno del laboratorio distingue tres papeles de imagen: la de desarrollo (SDK y herramientas), la de la integración continua (la que compila) y la de ejecución, «runtime sin SDK», y rotula esa partición como criterio propio (`GEN` §8.1, L1359). Esta sección escribe la de ejecución; la de compilación vive dentro de ella, como primera etapa. **Qué no es:** la imagen de desarrollo. Dentro de la imagen final no se puede compilar: `dotnet build` responde «No .NET SDKs were found» (paso 5 de la salida, abajo). Si venís de Spring, es la misma separación que compilar con Maven y el JDK y correr el `.jar` con sólo el JRE; si venís de React, compilar con Node y servir los archivos que salen del *build* (equivalencias ILUSTRATIVAS: no se corrieron).

**¿Qué archivos de tu carpeta puede ver `COPY` mientras se arma la imagen, y cómo se deja afuera lo que no tiene que entrar?**

**Respuesta: los del contexto de construcción, la carpeta que se le pasa a `docker build`; se limitan con un archivo de exclusiones, `.dockerignore`.**

El contexto es la carpeta del último argumento de `docker build` (el `.` de las órdenes de abajo); `COPY` sólo ve lo que está en él. Resuelve dos problemas: que la construcción no mande al motor cientos de megabytes que no usa, y que no entre a la imagen un archivo que no debe, como un `.env` con una clave. «You can use a `.dockerignore` file to exclude files or directories from the build context», y el cliente lo busca «in the root directory of the context» (*Build context*). Con varios Dockerfiles, cada uno puede tener el suyo: se llama como el Dockerfile más `.dockerignore`, y «A Dockerfile-specific ignore-file takes precedence over the `.dockerignore` file at the root of the build context» (*Build context*). Una línea que empieza con `!` hace una excepción, y «the last line of the `.dockerignore` that matches a particular file determines whether it's included or excluded» (*Build context*). Así se arma una lista de permitidos: `*` excluye todo, y cada `!` deja entrar una ruta. Medido en EJ-N6.10: con la lista, la construcción de la API transfirió 100,63 kB; la carpeta del repositorio sin `.git` pesa 299.820.436 bytes, que es lo que entraría sin ella. **Qué no es:** `.gitignore`. El `.gitignore` decide qué no entra al repositorio ([T-N6.1.3](#t-n6-1-3)); el `.dockerignore`, qué no entra al contexto. Un archivo ignorado por git que está en tu carpeta, como el `.env`, entra al contexto si el `.dockerignore` no lo saca.

```mermaid
flowchart LR
  R["Repositorio<br/>(contexto: la raíz)"] -->|"Dockerfile.dockerignore<br/>deja pasar ~100 kB"| B["Etapa build<br/>sdk:10.0.403<br/>restore + publish"]
  B -->|"COPY --from=build /app"| F["Imagen final<br/>aspnet:10.0.14<br/>usuario app, puerto 8080"]
  B -.->|"no pasa"| X["SDK, código fuente,<br/>obj/, caché de NuGet"]
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La imagen de la API que atiende el alta y la consulta del tramo, y la del panel donde se cargan | C3: en el compromiso, una imagen por aplicación; las mismas sirven a los Bloques 1 y 2 |
| E2 | Las mismas dos imágenes: el bacheo es otra ruta de la misma API, no otra imagen | Igual que E1 |
| E3, E5, E6 | No aplica: QGIS se conecta a la base, no a la API ni al panel (E3), y la captura sin conexión y la revisión en oficina son de la extensión opcional, con su propia guía | — |
| E4 | La pieza que viaja a la otra computadora: la imagen se construye desde el clon, sin el SDK instalado en esa computadora | C3: en el compromiso, la demostración; en el organismo, la instalación con la guía de [T-N6.5.4](#t-n6-5-4) |
| E7 | No aplica: la rutina de ramas y revisión no cambia; el Dockerfile se revisa en un PR como cualquier archivo ([T-N6.1.2](#t-n6-1-2)) | — |

#### 4. Ejemplos concretos

**EJ-N6.10 (AC, construido; ver la apertura).** Aquí, la parte de la imagen: los dos Dockerfiles, sus listas de permitidos, la construcción, el tamaño y la falla provocada.

**Por qué el contexto es la raíz del repositorio.** El ejemplo empaqueta el código de EJ-N3.16 sin copiarlo a su carpeta. La compilación necesita, además del código, dos archivos de la raíz: `global.json`, que fija el SDK 10.0.403 ([T-N6.3.2](#t-n6-3-2)), y `Directory.Packages.props`, que fija las versiones de los paquetes ([T-N1.7.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-3)). Por eso el contexto es la raíz (el `.` del final de la orden) y el Dockerfile se indica con `-f`. En tu repositorio, donde la API está en su propia carpeta, el contexto puede ser otro; lo que no cambia es que el contexto tiene que contener todo lo que el Dockerfile copia.

`Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile`, completo:

```dockerfile
# La imagen de la API del tramo (EJ-N3.16), en dos etapas.
# Se construye desde la raíz del repositorio, que es el contexto:
#   docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile -t tramos-api:0.1.0 .
# El código no se copia a esta carpeta: la etapa de compilación lo toma por su ruta en el repositorio.

# Etapa 1, «build»: tiene el SDK, compila y publica. No llega a la imagen final.
# Etiqueta de parche fija: la del global.json de la raíz (10.0.403). Nunca «latest» ni «10.0», que se mueven.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG EJ=Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src
WORKDIR /src

# Primero lo que decide las versiones y los proyectos: si sólo cambia el código, esta capa
# y la del restore se reusan del caché y no se vuelven a bajar los paquetes.
COPY global.json Directory.Packages.props ./
COPY ${EJ}/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj                 ${EJ}/EJ-N3.16.Tramos.Domain/
COPY ${EJ}/EJ-N3.16.Tramos.Application/EJ-N3.16.Tramos.Application.csproj       ${EJ}/EJ-N3.16.Tramos.Application/
COPY ${EJ}/EJ-N3.16.Tramos.Infrastructure/EJ-N3.16.Tramos.Infrastructure.csproj ${EJ}/EJ-N3.16.Tramos.Infrastructure/
COPY ${EJ}/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj           ${EJ}/EJ-N3.16.Tramos.Contracts/
COPY ${EJ}/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj                 ${EJ}/EJ-N3.16.Tramos.WebAPI/
RUN dotnet restore ${EJ}/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj

# Después, el código.
COPY ${EJ}/ ${EJ}/
RUN dotnet publish ${EJ}/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: sólo el runtime de ASP.NET Core y lo publicado. Sin SDK y sin código fuente.
# aspnet:10.0.14 es el runtime que trae el SDK 10.0.403.
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
# El usuario sin privilegios «app» (uid 1654) que traen las imágenes de .NET.
USER $APP_UID
# La imagen escucha en el 8080 (ASPNETCORE_HTTP_PORTS=8080 viene de la imagen base).
EXPOSE 8080
# Ninguna clave ni cadena de conexión aquí: ConnectionStrings__Tramos llega por variable al correr.
ENTRYPOINT ["dotnet", "Tramos.WebAPI.dll"]
```

`api/Dockerfile.dockerignore`, completo. Está al lado del Dockerfile y se llama como él, así que vale sólo para esta imagen:

```text
# El contexto es la raíz del repositorio. Docker lee este archivo porque se llama como el Dockerfile
# más «.dockerignore» y está a su lado.
# Lista de permitidos: primero se excluye todo, y después se deja entrar sólo lo que la compilación usa.
# Así no entran el .env, las claves, .git ni los otros ejemplos, aunque alguien los agregue al repo.
*
!global.json
!Directory.Packages.props
!Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/
# Lo compilado en la máquina de quien construye no entra: se compila adentro.
**/bin/
**/obj/
```

`panel/Dockerfile`, completo. Es el mismo molde; el panel sólo referencia `Contracts` ([T-N1.6.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3)), así que copia dos proyectos:

```dockerfile
# La imagen del panel del tramo (EJ-N3.16, Blazor), en dos etapas.
# Se construye desde la raíz del repositorio, que es el contexto:
#   docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/panel/Dockerfile -t tramos-panel:0.1.0 .
# El código no se copia a esta carpeta: la etapa de compilación lo toma por su ruta en el repositorio.

# Etapa 1, «build»: el mismo SDK que la API, con etiqueta de parche fija.
FROM mcr.microsoft.com/dotnet/sdk:10.0.403 AS build
ARG EJ=Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src
WORKDIR /src

# El panel sólo referencia Contracts: son los dos únicos proyectos que necesita.
COPY global.json Directory.Packages.props ./
COPY ${EJ}/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj ${EJ}/EJ-N3.16.Tramos.Contracts/
COPY ${EJ}/EJ-N3.16.Tramos.Panel/EJ-N3.16.Tramos.Panel.csproj         ${EJ}/EJ-N3.16.Tramos.Panel/
RUN dotnet restore ${EJ}/EJ-N3.16.Tramos.Panel/EJ-N3.16.Tramos.Panel.csproj

COPY ${EJ}/EJ-N3.16.Tramos.Contracts/ ${EJ}/EJ-N3.16.Tramos.Contracts/
COPY ${EJ}/EJ-N3.16.Tramos.Panel/     ${EJ}/EJ-N3.16.Tramos.Panel/
RUN dotnet publish ${EJ}/EJ-N3.16.Tramos.Panel/EJ-N3.16.Tramos.Panel.csproj -c Release -o /app --no-restore

# Etapa 2, la imagen final: el runtime de ASP.NET Core y lo publicado (con wwwroot).
FROM mcr.microsoft.com/dotnet/aspnet:10.0.14
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Tramos.Panel.dll"]
```

`panel/Dockerfile.dockerignore`, completo:

```text
# Igual que el de la API: el contexto es la raíz del repositorio y sólo entra lo que el panel usa.
*
!global.json
!Directory.Packages.props
!Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/
!Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/
**/bin/
**/obj/
```

**Paso 1 y 2, construir.** Desde la raíz del repositorio:

```bash
docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile   -t tramos-api:0.1.0   .
docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/panel/Dockerfile -t tramos-panel:0.1.0 .
```

De la primera construcción de la API (de la primera corrida: sólo `WORKDIR /src` salió del caché), el tramo que muestra el contexto, la etapa de compilación y la final (la salida entera, en `SALIDA.md`, §5, paso 1):

```text
#7 [internal] load build context
#7 transferring context: 100.63kB 0.1s done
...
#15 [build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj
#15 DONE 19.8s
...
#17 [build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#17 9.716   EJ-N3.16.Tramos.WebAPI -> /app/
#17 DONE 11.4s

#18 [stage-1 3/3] COPY --from=build /app .
#18 DONE 2.6s
```

Los pasos `[build …]` son la primera etapa y `[stage-1 …]`, la final: la imagen final tiene tres pasos (`FROM`, `WORKDIR`, `COPY --from=build`). La restauración de paquetes tardó 19,8 s. Docker guarda cada paso como una capa y la reusa mientras no cambie, pero «If a layer changes, all other layers that come after it are also affected» (*Docker build cache*). Por eso el orden: primero `global.json`, `Directory.Packages.props` y los `.csproj`, después `restore`, y recién después el código. Si cambia sólo un `.cs`, cambia la capa del `COPY` del código y las que le siguen; las de antes, hasta el `restore`, no cambian y los paquetes no se vuelven a bajar. Una corrida aparte lo muestra (`SALIDA.md`, §7): la misma construcción repetida sin cambios sale entera del caché, y con una línea agregada a `Program.cs` de la API el `restore` sigue en caché y se rehacen el `COPY` del código y el `publish`:

```text
#14 [build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj
#14 CACHED
#15 [build 10/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/ Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/
#15 DONE 18.0s
#16 [build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj -c Release -o /app --no-restore
...
#16 DONE 67.5s
```

**Paso 3, el tamaño.**

```bash
docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' tramos-api:0.1.0
```

```text
tramos-api:0.1.0  352MB
tramos-panel:0.1.0  342MB
mcr.microsoft.com/dotnet/aspnet:10.0.14  342MB
mcr.microsoft.com/dotnet/sdk:10.0.403  1.29GB
```

(Una orden por imagen, cambiando el nombre; arriba, las cuatro respuestas juntas.) La API suma a `aspnet:10.0.14` lo publicado; el SDK no entra.

**Paso 4, qué trae la imagen.** Usuario, puerto y programa que arranca:

```bash
docker image inspect --format 'User={{.Config.User}} Puertos={{json .Config.ExposedPorts}} Entrypoint={{json .Config.Entrypoint}}' tramos-api:0.1.0
docker history --format '{{.Size}}\t{{.CreatedBy}}' --no-trunc tramos-api:0.1.0
```

```text
User=1654 Puertos={"8080/tcp":{}} Entrypoint=["dotnet","Tramos.WebAPI.dll"]
```

De `docker history`, las cinco capas de arriba, las que agrega este Dockerfile (las de abajo son de la imagen `aspnet`):

```text
0B	ENTRYPOINT ["dotnet" "Tramos.WebAPI.dll"]
0B	EXPOSE 8080/tcp
0B	USER 1654
7.53MB	COPY /app . # buildkit
8.19kB	WORKDIR /app
```

El usuario 1654 es `app`, una cuenta sin privilegios que traen las imágenes de .NET y que `$APP_UID` nombra; el proceso no corre como `root`. El puerto es el 8080: desde .NET 8, «The default ASP.NET Core port configured in .NET container images has been updated from port 80 to 8080», porque el 80 es un puerto privilegiado y, en algunos entornos, un usuario que no es `root` necesita uno que no lo sea (*Default ASP.NET Core port changed from 80 to 8080*). La imagen base trae `ASPNETCORE_HTTP_PORTS=8080`, y `EXPOSE` lo declara en la imagen (`Puertos={"8080/tcp":{}}`, arriba). Para llegar a él desde tu computadora, el puerto se publica al correr, con `-p` (paso 8 y [T-N6.4.2](#t-n6-4-2)).

**Paso 5, la falla provocada: en la imagen final no hay SDK.**

```bash
docker run --rm --entrypoint dotnet tramos-api:0.1.0 --list-sdks
docker run --rm --entrypoint dotnet tramos-api:0.1.0 --list-runtimes
docker run --rm --entrypoint dotnet tramos-api:0.1.0 build
```

```text
$ docker run --rm --entrypoint dotnet tramos-api:0.1.0 --list-sdks
[rc 0]
$ docker run --rm --entrypoint dotnet tramos-api:0.1.0 --list-runtimes
Microsoft.AspNetCore.App 10.0.14 [/usr/share/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/usr/share/dotnet/shared/Microsoft.NETCore.App]
[rc 0]
$ docker run --rm --entrypoint dotnet tramos-api:0.1.0 build
The command could not be loaded, possibly because:
  * You intended to execute a .NET application:
      The application 'build' does not exist or is not a managed .dll or .exe.
  * You intended to execute a .NET SDK command:
      No .NET SDKs were found.
…
[rc 155]
```

`--list-sdks` no lista nada; hay dos runtimes, 10.0.14, y `dotnet build` termina con código de salida 155. `--entrypoint` reemplaza, sólo para esa corrida, el programa que la imagen arranca. `[rc n]` es el código de salida.

**Paso 8, el panel.** El panel corre igual, sin SDK, y responde:

```bash
docker run -d --name guias-ej-n6-10-panel -p 127.0.0.1:18081:8080 tramos-panel:0.1.0
for i in $(seq 60); do docker logs guias-ej-n6-10-panel 2>&1 | grep -q 'Now listening' && break; sleep 1; done
curl -sS -o /tmp/ej-n6-10-panel.html -w 'HTTP %{http_code}\n' http://127.0.0.1:18081/
grep -o '<title>[^<]*</title>\|<h1>[^<]*</h1>' /tmp/ej-n6-10-panel.html
docker rm -f guias-ej-n6-10-panel
```

La segunda línea espera, hasta 60 s, a que el registro diga «Now listening»; si llamás antes, `curl` falla con `(56) Recv failure`. Salida:

```text
HTTP 200
<title>Home</title>
<h1>Hello, world!</h1>
```

El panel de EJ-N3.16 es la página inicial de la plantilla. En su registro aparecen dos advertencias: las claves de protección de datos quedan en una carpeta del contenedor que «may not be persisted outside of the container», y «Failed to determine the https port for redirect», porque el contenedor sólo escucha HTTP en el 8080 (`SALIDA.md`, paso 8). No impiden que responda, y esta sección no las trata.

La corrida entera, con las dos fallas provocadas, es `bash Ejemplos/Complementos/Entorno/EJ-N6.10/correr.sh ../tramos-api.env` (el archivo de variables es de [T-N6.4.2](#t-n6-4-2)).

**EJ-N6.9 (E\*, sin salida registrada).** Demuestra el mismo molde en el laboratorio de donde sale: un servicio .NET 10 de una sola aplicación, con su Dockerfile de dos etapas y su `compose.yaml`. Precondiciones: el clon del repositorio público Lab-Documentos y las imágenes `sdk:10.0.404` y `aspnet:10.0.15`. Resultado esperado: el que declara su `README.md`; en esta guía no se corrió, y su construcción queda SIN VERIFICAR. Dónde: Lab-Documentos, `Guides/Media-File/Tus-Service/Demos/`, en la revisión `19fa5b9`; `Dockerfile` y `compose.yaml` cambiaron por última vez en `95a96df` (2026-11-27). Se lee, sin copiarlo, para ver tres diferencias:
- **Las versiones.** Usa `sdk:10.0.404` y `aspnet:10.0.15` (`Dockerfile:L2` y `L9`); EJ-N6.10, `sdk:10.0.403` y `aspnet:10.0.14`, porque el SDK lo fija el `global.json` del repositorio de guías y el runtime es el que trae ese SDK. Las dos parejas siguen la misma regla: etiqueta de parche fija, y el runtime con el que se compiló y probó (criterio de esta guía).
- **El contexto.** Su contexto es su propia carpeta, con el código adentro (`COPY src/TusDemo.Web/…`, `L4` y `L6`); EJ-N6.10 usa la raíz, porque empaqueta un código que vive en otra carpeta.
- **El `.dockerignore`.** El suyo es una lista de exclusión: `bin/`, `obj/` y `datos/`. Entra todo lo demás de la carpeta. EJ-N6.10 usa una lista de permitidos: no entra nada que no se nombre. Con una carpeta chica las dos andan; con la raíz de un repositorio, sólo la segunda deja afuera lo que alguien agregue mañana.

Su `compose.yaml` es el contraejemplo de [T-N6.4.2](#t-n6-4-2).

#### 5. Preguntas guía

- Tu compañero propone `FROM mcr.microsoft.com/dotnet/sdk:10.0.403` como única etapa, «porque igual anda». ¿Qué tres cosas medibles le mostrás para convencerlo de usar dos etapas?
  *Pista:* parte 4, pasos 3, 4 y 5.
- En el Dockerfile de la API, ¿qué pasa con el tiempo de construcción si movés `COPY ${EJ}/ ${EJ}/` antes del `restore`, y por qué?
  *Pista:* parte 4, el párrafo que sigue a la salida de los pasos 1 y 2.
- Agregás un proyecto `Tramos.Reportes` que la API referencia. ¿Qué tenés que tocar en el Dockerfile y en el `Dockerfile.dockerignore` para que la imagen siga compilando?
  *Pista:* parte 2, el tercer bloque (la última línea que coincide), y los `COPY` de los `.csproj` en la parte 4.
- Un `.env` con la clave real quedó en la raíz de tu carpeta, ignorado por git. ¿Puede terminar dentro de la imagen? ¿Con cuál de los dos `.dockerignore` (el de EJ-N6.9 o el de EJ-N6.10) no?
  *Pista:* parte 2, el «qué no es» del tercer bloque, y parte 4, la tercera diferencia de EJ-N6.9.
- Le pasás la imagen a alguien y corre `docker run -p 8000:80 tramos-api:0.1.0`. No responde. ¿Qué le decís?
  *Pista:* parte 4, paso 4, la cita sobre el puerto.
- Un compañero clona el repositorio en otra computadora, sin el SDK de .NET, para ensayar la demostración (E4). ¿Qué tiene que tener esa computadora, y con qué órdenes comprueba que su imagen se comporta como la tuya?
  *Pista:* la apertura, las precondiciones del ejemplo base; parte 4, pasos 1, 3 y 5.
- ¿Cuándo no aplica? Al depurar en tu computadora: ahí corrés con el SDK, con `dotnet run` o con la imagen del SDK, y la imagen de dos etapas es para lo que corre en otra computadora.
  *Pista:* parte 2, el segundo bloque, los tres papeles de imagen.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `FROM mcr.microsoft.com/dotnet/sdk:latest` y `dotnet run` en la imagen final | Dos etapas: `sdk:10.0.403 AS build` para compilar, `aspnet:10.0.14` para correr, las dos con etiqueta de parche |
| `COPY bin/Release/net10.0/publish/ /app` desde la computadora del autor | `RUN dotnet publish` dentro de la etapa `build` y `COPY --from=build /app .` |
| `COPY . .` y después `dotnet restore` | Los `.csproj` y los archivos de versiones primero, `restore`, y el código después |
| Sin `.dockerignore`, con el contexto en la raíz del repositorio | Lista de permitidos al lado del Dockerfile: `*` y un `!` por ruta que la compilación usa |
| La imagen corre como `root` y escucha en el 80 | `USER $APP_UID` y el 8080 de la imagen base |

**Antipatrones.**
- **Compilar afuera y copiar.** La imagen depende de lo que tenía instalado quien construyó; dos personas pueden sacar dos imágenes distintas del mismo commit.
- **Etiqueta flotante.** `sdk:10.0` o `latest` cambian de contenido sin que cambie el Dockerfile ([T-N6.3.4](#t-n6-3-4)).
- **El contexto entero sin filtro.** Lento, y con riesgo de meter en la imagen un archivo que nadie quería publicar.
- **El SDK en la imagen final.** Pesa casi cuatro veces más y lleva el compilador a producción.

**Puntos clave.**
- La etapa de compilación tiene el SDK; la final, sólo el runtime y lo publicado.
- La imagen final se comprueba: `--list-sdks` vacío y `dotnet build` que falla.
- El contexto es lo que `COPY` puede ver; la lista de permitidos lo acota.
- Primero lo que cambia poco (versiones, proyectos, `restore`), después el código.

#### 7. Anexo

**El Dockerfile de dos etapas, comentado.** Cada instrucción, con la pregunta que la decide:

| Instrucción | Pregunta que la completa | En EJ-N6.10 |
| --- | --- | --- |
| `FROM … AS build` | ¿Con qué SDK, de qué versión exacta, se compila? | `sdk:10.0.403`, el del `global.json` |
| `ARG` | ¿Qué valor se repite y conviene nombrar una vez? | `EJ`, la ruta del código |
| `WORKDIR` | ¿En qué carpeta de la etapa se trabaja? | `/src` |
| `COPY` de versiones y `.csproj` | ¿Qué decide los paquetes, para que el `restore` quede en caché? | `global.json`, `Directory.Packages.props` y un `.csproj` por proyecto que la aplicación alcanza |
| `RUN dotnet restore` | ¿Qué proyecto arranca la aplicación? | el de WebAPI (o el de Panel) |
| `COPY` del código | ¿Qué carpetas de código necesita la compilación, y nada más? | el `src/` de EJ-N3.16 (o Contracts y Panel) |
| `RUN dotnet publish … -o /app --no-restore` | ¿Dónde queda lo que la etapa final va a copiar? | `/app`, en `Release` |
| `FROM` final | ¿Qué runtime ejecuta lo publicado? | `aspnet:10.0.14` |
| `COPY --from=build` | ¿Qué pasa de una etapa a la otra? | sólo `/app` |
| `USER` | ¿Con qué cuenta corre el proceso? | `$APP_UID` (1654, `app`) |
| `EXPOSE` | ¿En qué puerto escucha la aplicación? | 8080 |
| `ENTRYPOINT` | ¿Qué programa arranca el contenedor? | `dotnet Tramos.WebAPI.dll` (o `Tramos.Panel.dll`) |

**Lista de verificación.**
- [ ] Hay dos `FROM`, y la etapa de compilación tiene nombre (`AS build`).
- [ ] Las dos imágenes base llevan etiqueta de parche; ninguna es `latest` ni de versión menor.
- [ ] El SDK coincide con el del `global.json`.
- [ ] La imagen final recibe sólo `COPY --from=build`.
- [ ] El `.dockerignore` del Dockerfile deja pasar sólo lo que se compila, sin `bin/` ni `obj/`.
- [ ] `docker run --rm --entrypoint dotnet <imagen> --list-sdks` no lista nada.
- [ ] El proceso no corre como `root`, y el puerto es el 8080.
- [ ] Ninguna clave ni cadena de conexión en el Dockerfile ([T-N6.4.2](#t-n6-4-2)).

**Fuentes.** EJ-N6.10, `Ejemplos/Complementos/Entorno/EJ-N6.10/` (`README.md` y `SALIDA.md`, corrida del 2026-12-09); EJ-N3.16, `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/`. Lab-Documentos, repositorio público ([github.com/hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos)), revisión `19fa5b9`: `Guides/Media-File/Tus-Service/Demos/` (`Dockerfile`, `.dockerignore`) y la guía de metodología del entorno de desarrollo, `Guides/Metodologia-Entorno-Desarrollo/Metodologia-Entorno-Desarrollo-Guide.md` (`GEN`), §8.1. Consultadas el 2026-12-09: [Docker, *Multi-stage builds*](https://docs.docker.com/build/building/multi-stage/); [Docker, *Build context*](https://docs.docker.com/build/concepts/context/); [Docker, *Docker build cache*](https://docs.docker.com/build/cache/); [Microsoft, *Default ASP.NET Core port changed from 80 to 8080*](https://learn.microsoft.com/en-us/dotnet/core/compatibility/containers/8.0/aspnet-port).

<a id="t-n6-4-2"></a>
### T-N6.4.2 Configuración por variables

Marca PPS: esencial · Escenarios: E1, E2, E4 · Ejemplos: EJ-N6.10 (AC, construido; ver la apertura); EJ-N6.9 (E\*, contraejemplo; ver [T-N6.4.1](#t-n6-4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A pasarle a la API, cuando corre en un contenedor, la cadena de conexión a la base sin ponerla en el Dockerfile, en la imagen ni en el repositorio, y a comprobar dónde quedó.

**Qué se necesita.** La imagen de la API de [T-N6.4.1](#t-n6-4-1); qué es un secreto y por qué no entra al repositorio ([T-N6.1.3](#t-n6-1-3)); cómo lee la API la variable `ConnectionStrings__Tramos` ([T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2)).

La misma imagen tiene que servir en tu computadora, en la de tu compañero y en el organismo, y en cada lugar la base tiene otra dirección y otra contraseña. Si la cadena estuviera adentro, habría una imagen por lugar, y la contraseña viajaría con cada copia. Esta sección deja la imagen sin la cadena y se la pasa al contenedor al correr, desde un archivo que no está en el repositorio. Mide qué pasa cuando no llega, cuando llega, y quién puede verla. Esta sección dice cómo le llega el valor al contenedor; dónde vive y cómo lo lee la API está en [T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2).

#### 2. Definición

**¿Cómo le llega a la API la dirección y la contraseña de la base cuando corre en un contenedor, si la imagen es la misma en todas las computadoras?**

**Respuesta: como una variable de entorno del contenedor, `ConnectionStrings__Tramos`, que se le da al crearlo (con `docker run -e` o `--env-file`, o en el `compose.yaml` de [U-N6.5](#u-n6-5)), no al construir la imagen.**

Una variable de entorno es un par nombre=valor que el sistema le da a un proceso al arrancarlo. Un contenedor es un proceso ([T-N6.2.1](#t-n6-2-1)), y Docker le agrega las variables que se le pasan al crearlo. La API las lee con su configuración: los dos guiones bajos de `ConnectionStrings__Tramos` equivalen a los dos puntos de `ConnectionStrings:Tramos`, y la variable de entorno gana a los `appsettings*.json` ([T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2)). Resuelve que una sola imagen sirva en todos lados: lo que cambia de lugar en lugar entra al correr. Medido en EJ-N6.10: la misma imagen `tramos-api:0.1.0`, sin variable, responde 500 con «Falta la cadena de conexión «Tramos»», y con la variable busca el servidor `db` (pasos 6 y 7, abajo). **Qué no es:** una instrucción `ENV` del Dockerfile con la clave. `ENV` queda grabada en la imagen: cualquiera que tenga la imagen la lee con `docker image inspect`, y la imagen viaja a cada computadora. `ENV` sirve para valores que no son secretos y valen igual en todos lados: EJ-N6.9 fija así las rutas de su carpeta de datos (`Dockerfile:L15-L16`). Tampoco es un `appsettings.json` con la cadena, copiado a la imagen con lo publicado.

**¿Dónde queda escrito el valor para no tipearlo en cada corrida, sin que entre al repositorio ni a la imagen?**

**Respuesta: en un archivo de variables que vive fuera del repositorio, que se pasa con `--env-file`; el repositorio guarda sólo una plantilla sin el valor real, `.env.example`.**

Resuelve dos cosas a la vez: que la orden no lleve la contraseña escrita (queda en el historial de la terminal) y que la contraseña no se versione. La plantilla dice qué variable hace falta y con qué forma; cada persona la copia afuera y pone su valor. Es lo que enseñó [T-N6.1.3](#t-n6-1-3) para el repositorio, ahora aplicado al contenedor. **Qué no es:** la variable escrita en claro en un archivo versionado. Ése es el contraejemplo de EJ-N6.9: su `compose.yaml` pasa `Archivos__ClaveDemo: "clave-de-demo-cambiar"` en `environment:` (`compose.yaml:L10`). Es una demo y la clave dice que hay que cambiarla, pero el archivo está en el repositorio: quien la cambie ahí la publica. El mismo archivo fija `ASPNETCORE_ENVIRONMENT: "Development"` (`L13`) y sus comentarios avisan que muestra «la página de errores con la traza: sólo para aprender, nunca en producción» (`L12`). Los dos valores que cambian de lugar en lugar, la clave y el entorno, están fijos en un archivo versionado.

**Una vez que el contenedor corre, ¿hasta dónde llega la variable: en qué queda guardado el valor y en qué no?**

**Respuesta: el valor queda en el contenedor y no en la imagen: `docker container inspect` lo muestra a quien pueda usar el motor de contenedores en esa computadora, y la imagen no lo tiene.**

Resuelve saber qué protege este mecanismo y qué no. Medido en EJ-N6.10: con el contenedor corriendo, `docker container inspect` encuentra la variable (1) y `docker image inspect` no (0) (paso 7). La variable protege la imagen y el repositorio: se pueden copiar, publicar o revisar en un PR sin la contraseña. No la protege de quien administra el motor en esa computadora. **Qué no es:** un almacén de secretos. `docker container inspect` lista la variable con su valor, tal como llegó; por eso el archivo de variables queda fuera del repositorio y fuera de la imagen, y la cuenta de la aplicación, la de la base con que escribe la API, tiene sólo los permisos que necesita (las cuentas son de [U-N6.5](#u-n6-5)).

```mermaid
flowchart LR
  EX[".env.example<br/>(en el repo, sin valor real)"] -->|"cada uno lo copia<br/>fuera del repo"| EF["tramos-api.env<br/>(fuera del repo)"]
  EF -->|"docker run --env-file"| C["Contenedor<br/>ConnectionStrings__Tramos"]
  I["Imagen tramos-api:0.1.0<br/>(sin la variable)"] --> C
  C --> API["API: GetConnectionString(&quot;Tramos&quot;)"]
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La API del alta y la consulta del tramo encuentra la base sin que la imagen sepa dónde está | C3: la misma variable en el compromiso y en los Bloques 1 y 2 |
| E2 | Igual: el bacheo usa la misma cadena | Igual que E1 |
| E3, E5, E6 | No aplica: QGIS se conecta a la base con su propia cuenta, no por la API (E3), y la captura y la revisión son de la extensión opcional | — |
| E4 | En la otra computadora, la persona que instala sólo pone sus valores en el archivo de variables; la imagen no cambia | C3: en la demostración, una contraseña inventada; en el organismo, la que fije quien administra la base |
| E7 | No aplica: no cambia la rutina de ramas; sí suma una regla de revisión: un PR no trae claves ([T-N6.1.3](#t-n6-1-3)) | — |

#### 4. Ejemplos concretos

**EJ-N6.10 (AC, construido; ver la apertura).** Aquí, la parte de la variable: la plantilla, la falla sin la variable, la corrida con la variable y dónde queda el valor.

`Ejemplos/Complementos/Entorno/EJ-N6.10/.env.example`, completo:

```text
# Plantilla de las variables de la API. Copiala FUERA del repositorio (o a un .env, que .gitignore excluye)
# y cambiá la contraseña. El archivo con la clave real nunca se versiona ni entra en la imagen.
# «db» es el nombre del servicio de la base en Compose (U-N6.5).
ConnectionStrings__Tramos=Host=db;Port=5432;Database=tramos;Username=tramos_app;Password=cambiar-en-tu-env
```

La contraseña de la plantilla no es real y la cuenta es ILUSTRATIVA. El servidor se llama `db` porque así se llama el servicio de la base en el `compose.yaml` de [U-N6.5](#u-n6-5); en este ejemplo no hay base.

**Antes del paso 6, la copia fuera del repositorio.** Desde la raíz del repositorio:

```bash
cp Ejemplos/Complementos/Entorno/EJ-N6.10/.env.example ../tramos-api.env   # fuera del repo; cambiá la contraseña
```

**Paso 6, la falla provocada: la API sin la variable.**

```bash
docker run -d --name guias-ej-n6-10-api -p 127.0.0.1:18080:8080 tramos-api:0.1.0
for i in $(seq 60); do docker logs guias-ej-n6-10-api 2>&1 | grep -q 'Now listening' && break; sleep 1; done
curl -sS -w '\nHTTP %{http_code}\n' http://127.0.0.1:18080/capas
curl -sS -w '\nHTTP %{http_code}\n' 'http://127.0.0.1:18080/api/tramos?ruta=RN9999'
docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -A1 "InvalidOperationException"
docker rm -f guias-ej-n6-10-api
```

`-p 127.0.0.1:18080:8080` publica el 8080 del contenedor en el 18080 de tu computadora, sólo para ella. La línea del `for` espera, hasta 60 s, a que el registro diga «Now listening»; si llamás antes, `curl` falla con `(56) Recv failure`. Salida:

```text
["Domain","Application","Infrastructure","Contracts"]
HTTP 200
{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-32eb3344ef7f86676cd7d9c97f4ab4bc-14716f8cad016bb6-00"}
HTTP 500
      System.InvalidOperationException: Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos).
         at Tramos.Infrastructure.DependencyInjection.<>c__DisplayClass0_0.<AddInfrastructure>b__0(DbContextOptionsBuilder opciones) in /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/DependencyInjection.cs:line 23
```

La API arrancó sin la variable. `/capas` no usa la base y responde 200; la lista de tramos sí, y da 500 con un ProblemDetails ([T-N3.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-3)) que no dice la causa: la causa está en el registro. Es así porque EJ-N3.16 pide la cadena la primera vez que alguien usa el contexto de la base (`DependencyInjection.cs`, línea 23), no al arrancar. Criterio de esta guía: en la otra computadora conviene que la falta de la cadena se vea al arrancar y no en el primer pedido; la API de [T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2) (EJ-N3.14) la valida al arrancar y no arranca sin ella.

**Paso 7, la misma imagen con la variable.**

```bash
docker run -d --name guias-ej-n6-10-api --env-file ../tramos-api.env -p 127.0.0.1:18080:8080 tramos-api:0.1.0
for i in $(seq 60); do docker logs guias-ej-n6-10-api 2>&1 | grep -q 'Now listening' && break; sleep 1; done
curl -sS -w '\nHTTP %{http_code}\n' 'http://127.0.0.1:18080/api/tramos?ruta=RN9999'
docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -E "SocketException|NpgsqlException|Name or service"
docker container inspect --format '{{range .Config.Env}}{{println .}}{{end}}' guias-ej-n6-10-api | grep -c '^ConnectionStrings__Tramos='
docker image inspect tramos-api:0.1.0 | grep -c ConnectionStrings
docker rm -f guias-ej-n6-10-api
```

```text
HTTP 500
       ---> Npgsql.NpgsqlException (0x80004005): Name or service not known
1
0
```

Sigue el 500, pero la causa cambió: la cadena llegó, y la API buscó el servidor `db`, que aquí no existe. Es la falla que se espera sin base, y la arregla [U-N6.5](#u-n6-5), que levanta `db` junto a la API. Las dos últimas órdenes cuentan: la variable está en el contenedor (1) y no en la imagen (0). La orden de `docker container inspect` muestra el valor entero si le sacás el `grep -c`: no lo hagas en una pantalla compartida.

**Por qué el panel no recibe variables.** El panel de EJ-N3.16 todavía no llama a la API ni a la base, así que no necesita ninguna cadena; se corre sin `--env-file` ([T-N6.4.1](#t-n6-4-1), paso 8). Cuando el panel llame a la API, la dirección de la API le llegará igual, por variable.

**EJ-N6.9 (E\*, contraejemplo; ver [T-N6.4.1](#t-n6-4-1)).** Lo que usa esta sección es su `compose.yaml`: la clave en claro en `environment:` (`L10`) y el entorno `Development` fijo (`L13`), en un archivo versionado. La versión correcta del mismo archivo es la de [U-N6.5](#u-n6-5): la clave sale de un archivo de variables fuera del repositorio.

#### 5. Preguntas guía

- Tu compañero agrega `ENV ConnectionStrings__Tramos=…` al Dockerfile «para no olvidarse». ¿Qué orden le mostrás para que vea dónde quedó, y qué le proponés?
  *Pista:* parte 2, el «qué no es» del primer bloque, y parte 4, la última orden del paso 7.
- La API arranca, `/capas` responde 200 y la lista de tramos da 500. ¿Dónde mirás para saber si falta la variable o falta la base, y qué texto distingue un caso del otro?
  *Pista:* parte 4, los registros de los pasos 6 y 7.
- ¿Qué valor del `compose.yaml` de EJ-N6.9 movés a un archivo de variables, y cuál puede quedar en el `compose.yaml` o en el Dockerfile?
  *Pista:* parte 2, el segundo bloque, y en el primero, el uso de `ENV` de EJ-N6.9.
- Una persona del organismo va a instalar el sistema. ¿Qué archivo le das, qué tiene que cambiar ella, y qué no tiene que tocar?
  *Pista:* parte 4, el `.env.example` y la copia de antes del paso 6; la fila E4 de la parte 3.
- ¿Por qué el `.env.example` sí va al repositorio, si trae una contraseña?
  *Pista:* parte 4, el párrafo que sigue al `.env.example`.
- ¿Cuándo no aplica? Al depurar en tu computadora con `dotnet run`: ahí el valor sale de Secret Manager ([T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2)), no de un archivo de variables.
  *Pista:* parte 1, el último párrafo, y la remisión a [T-N3.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-5-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `ENV ConnectionStrings__Tramos=Host=db;…;Password=…` en el Dockerfile | Ninguna cadena en el Dockerfile; la variable llega con `--env-file` |
| `docker run -e "ConnectionStrings__Tramos=…Password=miclave"`, tipeado en la terminal | `--env-file ../tramos-api.env`, un archivo fuera del repositorio |
| `environment:` con la clave en claro en un `compose.yaml` versionado | La clave en un archivo de variables fuera del repositorio; en el repositorio, `.env.example` sin valor real |
| Una imagen por computadora, cada una con su cadena | Una sola imagen; lo que cambia de lugar entra al correr |

**Antipatrones.**
- **La clave «de prueba» versionada.** Alguien la cambia por la real en el mismo archivo y queda en la historia de git ([T-N6.1.3](#t-n6-1-3)).
- **Creer que la variable es secreta.** `docker container inspect` la muestra; protege la imagen y el repositorio, no la computadora.
- **`Development` en el contenedor que va a otra computadora.** El laboratorio avisa que muestra «la página de errores con la traza» (EJ-N6.9, `compose.yaml:L12`).
- **Diagnosticar por el 500.** El ProblemDetails no dice la causa; el registro sí.

**Puntos clave.**
- La imagen no lleva la cadena; el contenedor la recibe al crearse.
- `__` en el nombre de la variable equivale a `:` en la configuración.
- El valor vive en un archivo fuera del repositorio; el repositorio guarda la plantilla.
- Se comprueba con dos órdenes: la variable está en el contenedor y no en la imagen.

#### 7. Anexo

**El `.env.example` comentado.** La plantilla tiene una línea por variable que la aplicación necesita:

| Campo | Pregunta que lo completa | En EJ-N6.10 |
| --- | --- | --- |
| El comentario de arriba | ¿Dónde se copia, qué hay que cambiar y qué no se hace nunca con la copia? | «Copiala FUERA del repositorio … y cambiá la contraseña» |
| El nombre de la variable | ¿Con qué clave la lee la aplicación, con `__` en lugar de `:`? | `ConnectionStrings__Tramos` |
| `Host` y `Port` | ¿Con qué nombre ve el contenedor a la base? | `db` y 5432, el servicio de [U-N6.5](#u-n6-5) |
| `Database` y `Username` | ¿Qué base y qué cuenta, con sólo los permisos que la API necesita? | `tramos` y `tramos_app`, ILUSTRATIVOS |
| `Password` | ¿Qué valor deja claro que hay que reemplazarlo? | `cambiar-en-tu-env` |

**Dónde va cada valor.** Cuatro lugares posibles, con la pregunta que los decide:

| Lugar | Para qué valores | Lo ve quien tiene |
| --- | --- | --- |
| `ENV` en el Dockerfile | Valores que no son secretos y son iguales en todos lados (una ruta, un puerto) | la imagen |
| `docker run -e` | Una prueba de una sola vez, sin secretos | la terminal (la orden lleva el valor) y el motor |
| `docker run --env-file` (en Compose, ver [U-N6.5](#u-n6-5)) | Lo que cambia de lugar en lugar, incluidas las claves | el archivo (fuera del repositorio) y el motor |
| `environment:` en un `compose.yaml` versionado | Valores que no son secretos | el repositorio |

**Lista de verificación.**
- [ ] El Dockerfile no tiene ninguna clave ni cadena de conexión.
- [ ] `docker image inspect <imagen> | grep -c ConnectionStrings` da 0.
- [ ] El repositorio tiene `.env.example`, sin valores reales, y `.gitignore` excluye los `.env`.
- [ ] El archivo de variables con el valor real está fuera del repositorio.
- [ ] La orden de arranque usa `--env-file`, no la clave escrita.
- [ ] Sin la variable, el registro dice cuál falta.
- [ ] El contenedor que va a otra computadora no corre en `Development`.

**Fuentes.** EJ-N6.10, `Ejemplos/Complementos/Entorno/EJ-N6.10/` (`.env.example`, `README.md` y `SALIDA.md`, pasos 6 y 7, corrida del 2026-12-09); EJ-N3.16, `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/DependencyInjection.cs`. Lab-Documentos (ver [T-N6.4.1](#t-n6-4-1)), `19fa5b9`: `Tus-Service/Demos/compose.yaml` y `Dockerfile`. *Build context* (ver [T-N6.4.1](#t-n6-4-1)), por el `.dockerignore` que deja el `.env` afuera de la imagen.

<a id="u-n6-5"></a>
## U-N6.5 El sistema desde cero con Compose

Marca PPS: esencial ([T-N6.5.1](#t-n6-5-1), [T-N6.5.2](#t-n6-5-2), [T-N6.5.4](#t-n6-5-4) y la ficha [H-2](#h-2)) · complementario ([T-N6.5.3](#t-n6-5-3), el respaldo y la restauración)

**Qué es.** Hasta aquí, la base corre en un contenedor ([U-N6.2](#u-n6-2)) y la API y el panel tienen cada uno su imagen ([U-N6.4](#u-n6-4)), pero levantarlos es una serie de órdenes `docker run` que alguien tiene que saber, en el orden justo y con las claves a mano. El cierre del compromiso de la PPS pide otra cosa: «Desde otra computadora, sistema levantado con contenedores desde cero: consulta de zona y ruta; alta, modificación y consulta de un tramo con superficie». Este capítulo escribe en un archivo del repositorio los tres servicios del sistema, hace que la API espere a que la base esté lista, prueba que un respaldo sirve antes de necesitarlo y deja la guía con la que otra persona instala el sistema sin los practicantes al lado.

**Para quién.** El practicante que prepara la demostración en otra computadora (E4, el escenario de este complemento: demostrar el sistema en una computadora que nunca lo tuvo; [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)); en primer lugar, el perfil A del Plan de Trabajo de la PPS, a quien la tarea 9 le asigna «instalación, contenedores, respaldo y avisos de terceros». Sobre el sistema levantado se demuestran el alta del tramo (E1) y la del bacheo (E2). El alcance es el del compromiso, las 60 horas mínimas de la práctica (contexto C3; [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). Con el desarrollo tradicional (línea B) y con SDD (línea C) el capítulo es el mismo: Compose no cambia con el método.

**Qué deja.** Escribir el `compose.yaml` del sistema, con la base, la API y el panel; levantarlo con un solo comando desde un clon y un archivo de claves que no está en el repositorio; mostrar, con una falla provocada, por qué la API espera a la base; probar un respaldo y restaurarlo sobre el servicio de Compose; y escribir la guía de instalación. Se comprueba reproduciendo los pasos 1, 3, 4 y 5 de la salida de EJ-N6.11 y los pasos 1 a 8 de EJ-N6.12, y con dos cláusulas del Plan: la de E4, citada arriba, y el punto 4 de la definición de terminado, «revisada (…), integrada, y el sistema levanta desde cero». La prueba definitiva, en otra computadora, es la de la etapa I5 del caso ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) y la prueba de concepto PdC-1 ([integraciones](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones)).

**Qué hay que saber antes.**
- [U-N6.2](#u-n6-2) (este complemento, «Contenedores, imágenes, volúmenes»): la imagen de PostGIS, el volumen nombrado y por qué va en `/var/lib/postgresql` (EJ-N6.6).
- [U-N6.3](#u-n6-3) (este complemento, «Entorno fijado»): por qué cada imagen lleva una etiqueta con versión.
- [U-N6.4](#u-n6-4) (este complemento, «Imagen de la aplicación»): las imágenes `tramos-api:0.1.0` y `tramos-panel:0.1.0` de EJ-N6.10, y cómo le llega la cadena de conexión a la API por variable.
- [T-N6.1.3](#t-n6-1-3) y [T-N6.1.4](#t-n6-1-4) (este complemento): `.env.example` fuera de las claves reales, y el archivo de avisos de terceros.
- [U-N2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2) a [U-N2.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4) (guía 1, «PostgreSQL con PostGIS desde .NET», «Evolución versionada del esquema», «Catálogo y semilla repetible»): las cuentas de la base por vía ([T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)), el guion idempotente de las migraciones ([T-N2.3.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-3-2)) y los datos iniciales de la red ([T-N2.4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-4-3)). Aquí corren solos al crear la base.
- [U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) (guía 1, «La API como adaptador de entrada»): las rutas `POST /api/tramos` y `GET /api/tramos?ruta=…` de la API que se prueba.
- Sólo para [T-N6.5.3](#t-n6-5-3): [U-N2.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6) (guía 1, «Respaldo y restauración»): el volcado, la restauración y su prueba en un contenedor limpio.
- Leer un guion corto de `bash` (variables, `&&`, redirección con `>` y `<`): se da por sabido; ninguna unidad del temario lo enseña.

**Ejemplo base: EJ-N6.11, el sistema del caso con Compose (la primera parte de la integración ID-1).** Atraviesa el capítulo: [T-N6.5.1](#t-n6-5-1) usa su `compose.yaml`, [T-N6.5.2](#t-n6-5-2) su falla provocada, [T-N6.5.3](#t-n6-5-3) su servicio y su volumen (con EJ-N6.12) y [T-N6.5.4](#t-n6-5-4) su guía de instalación. ID-1 es la integración que junta los ejemplos del caso en una sola aplicación y crece de etapa en etapa ([integraciones](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones)).
- **Estado:** AC, integración. Primera parte construida y corrida el 2026-12-09. Las etapas siguientes se suman a la misma carpeta sin reescribirla: la identidad (etapa I4) ya está construida, con la etiqueta `id1-i4`; «desde cero en otra computadora» (etapa I5) está construida y se corrió desde cero el 2026-12-10, con un clon limpio en el mismo equipo (PdC-1): `probar.sh` da 96 de 96, y en la aceptación las 309 pruebas quedan en verde; el informe no da el compromiso por cumplido por cuatro criterios que la matriz no cubre entera: HC-7.3 no tiene caso, y HC-8.3, HC-9.1 y RNF-M.1 son parciales (`SALIDA-I5.md` de ID-1).
- **Qué demuestra:** que con el repositorio y un archivo de claves, `docker compose up` levanta tres servicios, `db`, `api` y `panel`; que la base nace con sus cuentas, su esquema y las zonas y rutas de ejemplo; que la API no arranca hasta que la base está lista; que las claves no están en el repositorio ni en las imágenes.
- **Precondiciones:** Docker Engine con el complemento Compose; la imagen `postgis/postgis:18-3.7` y las dos imágenes de .NET de EJ-N6.10, que `build` baja la primera vez; salida a internet para los paquetes de NuGet; `curl`; los puertos 8080 y 8081 libres (o los que fije el archivo de variables). El código de la API y del panel es el de EJ-N3.16, el último paso de la cadena de la guía 1, y las zonas y rutas son las de EJ-N2.12: los dos se toman por su ruta en el repositorio, sin copiarlos.
- **Resultado esperado:** `up -d --wait` termina con código 0; la base figura `healthy`; `POST /api/tramos` responde 201 y la consulta de la ruta trae el tramo; el panel responde 200. Con la falla provocada, la API responde 500 hasta que la base acepta conexiones.
- **Dónde:** `Integracion/ID-1-Compromiso-Desde-Cero/` del repositorio de guías, con `README.md`, `compose.yaml`, `.env.example`, `db/`, `pruebas/`, `INSTALACION.md`, `THIRD-PARTY-NOTICES.md` y `SALIDA.md` (corridas del 2026-12-09), en la revisión `95c5fdd`. Después la carpeta siguió creciendo con ID-1: lo que este capítulo transcribe es lo de esa revisión, y el `README.md` de la carpeta explica cómo leerla.
- **Entorno de las salidas de este capítulo:** Docker Engine 29.10.1 y Docker Compose v5.8.1; `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (el digest es la huella del contenido exacto de la imagen, [T-N6.3.4](#t-n6-3-4)), con PostgreSQL 18.7 y PostGIS 3.7.0; las imágenes de la API y del panel, construidas con `sdk:10.0.403` y `aspnet:10.0.14` (las de EJ-N6.10). Es la misma imagen de PostGIS, con el mismo digest, que midió EJ-N6.6: la etiqueta no cambió de contenido entre las dos corridas. Desde aquí se dice «las de EJ-N6.11».

```mermaid
flowchart LR
  ENV["viales.env<br/>(fuera del repo)"] -->|"--env-file"| C["docker compose up -d --wait"]
  Y["compose.yaml<br/>(en el repo)"] --> C
  C --> DB[("db<br/>postgis:18-3.7<br/>volumen guias-id1_datos")]
  C --> API["api<br/>tramos-api:0.1.0<br/>127.0.0.1:8080"]
  C --> P["panel<br/>tramos-panel:0.1.0<br/>127.0.0.1:8081"]
  DB -->|"healthy: espera<br/>(service_healthy)"| API
  API -->|"Host=db, por la red del proyecto"| DB
```

**Temas.** [T-N6.5.1 `compose.yaml`](#t-n6-5-1) · [T-N6.5.2 Arranque ordenado](#t-n6-5-2) · [T-N6.5.3 Respaldo y restauración](#t-n6-5-3) · [T-N6.5.4 Guía de instalación](#t-n6-5-4) · [H-2 El manual técnico: entregable de la tarea 9](#h-2)

<a id="t-n6-5-1"></a>
### T-N6.5.1 `compose.yaml`

Marca PPS: esencial · Escenarios: E4, E1, E2 · Ejemplos: EJ-N6.11 (AC, integración: primera parte construida; ver la apertura); EJ-N6.9 (E\*, sin salida registrada; ver [T-N6.4.1](#t-n6-4-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir el archivo que declara los tres servicios del sistema (la base, la API y el panel), con sus imágenes, su volumen, sus puertos y sus variables, y a levantarlo con un solo comando. También, a hacer que la base nazca con sus cuentas, su esquema y sus datos iniciales la primera vez que se levanta, sin pasos a mano.

**Qué se necesita.** Las imágenes de [U-N6.4](#u-n6-4) y el volumen de [T-N6.2.3](#t-n6-2-3); las cuentas por vía de [T-N2.2.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2) y el guion idempotente de [T-N2.3.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-3-2).

Docker Compose es la herramienta que levanta varios contenedores juntos a partir de un archivo; en los ejemplos se usa como `docker compose` ([T-N6.2.4](#t-n6-2-4)). Ese archivo, `compose.yaml`, está en el repositorio y dice todo lo que antes había que recordar: qué imagen, con qué etiqueta, qué volumen, qué puerto, qué variable. Lo que cambia de computadora en computadora, las claves y los puertos, queda afuera, en un archivo de variables. Esta sección arma el de ID-1 con EJ-N6.11, lo levanta y mira qué creó; la espera ordenada entre servicios es de [T-N6.5.2](#t-n6-5-2).

#### 2. Definición

**¿Dónde queda escrito, dentro del repositorio, qué programas forman el sistema, de qué imagen sale cada uno y cómo se conectan, para que otra persona los levante con una sola orden?**

**Respuesta: en un archivo de Compose, `compose.yaml`, que declara cada programa como un servicio, y que `docker compose up` convierte en contenedores, una red y volúmenes.**

La documentación de Docker lo dice así: «Computing components of an application are defined as services», «Services communicate with each other through networks» y «Services store and share persistent data into volumes» (*How Compose works*). En el `compose.yaml` de EJ-N6.11 hay tres servicios: `db`, de la imagen `postgis/postgis:18-3.7`; `api` y `panel`, que se construyen con los Dockerfile de EJ-N6.10 (`build:`) y se etiquetan `tramos-api:0.1.0` y `tramos-panel:0.1.0` (`image:`). Resuelve que levantar el sistema no dependa de la memoria de nadie: medido en EJ-N6.11, `docker compose config --services` lista los tres servicios y `config --volumes`, el volumen `datos`. El nombre del proyecto (`name: guias-id1`) es el prefijo de todo lo que Compose crea: «A project's name, set with the top-level name attribute, is used to group resources together and isolate them» (*How Compose works*); por eso los contenedores se llaman `guias-id1-db-1` y el volumen, `guias-id1_datos`. **Qué no es:** un orquestador como Kubernetes, «a portable, extensible, open source platform for managing containerized workloads and services» que trabaja sobre «a cluster of nodes», un grupo de computadoras (*Overview*, kubernetes.io). Compose levanta los servicios en el motor de una computadora, la del compromiso; repartirlos entre varias excede al proyecto y no tiene unidad en el temario. Tampoco es un guion con varios `docker run`: Compose compara lo que el archivo pide con lo que ya corre, y si la configuración o la imagen de un servicio cambiaron, «picks up the changes by stopping and recreating the containers (preserving mounted volumes)» (*docker compose up*). Si venís de Spring, es el mismo archivo que usa el soporte de Docker Compose de Spring Boot: «A compose.yml file is typically created next to your application which defines and configures service containers», y «By default Spring Boot calls docker compose up when your application starts» (*Development-time Services*, Spring Boot). Aquí no lo levanta la aplicación: lo levantás vos, con `docker compose up`.

**¿Cómo encuentra la API a la base dentro de ese sistema, si la base no publica ningún puerto en la computadora?**

**Respuesta: por el nombre del servicio, `db`, en la red que Compose crea para el proyecto.**

«By default, Compose sets up a single network for your app», y cada contenedor de un servicio queda en esa red, «discoverable by its service name» (*Networking in Compose*). Por eso la cadena de conexión de EJ-N6.10 decía `Host=db` ([T-N6.4.2](#t-n6-4-2)), y aquí, por fin, `db` existe. Resuelve dos cosas: la API no necesita saber la dirección de la base, y la base no queda expuesta. Medido en EJ-N6.11: en `docker compose ps`, la base muestra `5432/tcp` sin flecha, porque no se publica en la computadora; la API y el panel muestran `127.0.0.1:18180->8080/tcp` y `127.0.0.1:18181->8080/tcp`, publicados sólo para la propia computadora (en la corrida, el archivo de variables cambió los puertos 8080 y 8081 de la plantilla por 18180 y 18181). **Qué no es:** `localhost`. Cada contenedor tiene su propia dirección en la red del proyecto, y el nombre del servicio es el que la resuelve. Tampoco es publicar el 5432 «para conectarse más fácil»: con `ports` la base queda abierta en la computadora, y en el compromiso nadie fuera de la red del proyecto la necesita (QGIS, que sí se conecta a la base, es de los Bloques 1 y 2; criterio de esta guía).

**¿Cómo nace la base, la primera vez, con sus cuentas, sus tablas y sus datos iniciales, sin que nadie corra nada a mano?**

**Respuesta: con guiones de inicio que la imagen de PostgreSQL corre una sola vez, cuando el volumen de datos está vacío, desde la carpeta `/docker-entrypoint-initdb.d`.**

La documentación de la imagen oficial de PostgreSQL, de la que deriva la de PostGIS, lo dice: los guiones de `/docker-entrypoint-initdb.d` «are only run if you start the container with a data directory that is empty», y «any pre-existing database will be left untouched on container startup»; se corren «in sorted name order as defined by the current locale, which defaults to `en_US.utf8`» (*postgres*, docker-library/docs). La imagen de PostGIS ya trae uno, `10_postgis.sh`, que crea las extensiones. EJ-N6.11 suma tres, numerados para correr después: `20-cuentas.sh` crea las cuentas `tramos_duenio` (dueña de las tablas) y `tramos_app` (la de la API); `30-esquema.sh` aplica el esquema como la dueña y le da a la API sólo los permisos que usa; `50-datos.sql` carga las zonas y las rutas. Se montan de a uno porque montar la carpeta entera taparía el `10_postgis.sh` de la imagen: «If you bind mount file or directory into a directory in the container in which files or directories exist, the pre-existing files are obscured by the mount» (*Bind mounts*), y el registro de EJ-N6.11 muestra que `10_postgis.sh` está en esa carpeta de la imagen y corre primero (`SALIDA.md` §4). Resuelve el criterio de la historia HC-9 del caso, «la base se crea, se migra y se siembra (…) sin pasos a mano» ([caso de estudio](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)). Medido en EJ-N6.11: el registro de la base muestra los cuatro guiones en orden (`10_postgis.sh`, `20-cuentas.sh`, `30-esquema.sh`, `50-datos.sql`) y, la segunda vez que se levanta con el mismo volumen, `Skipping initialization`. **Qué no es:** la API que aplica las migraciones al arrancar. Aquí la API usa la cuenta `tramos_app`, que no puede crear tablas, y el esquema lo aplica la dueña, una sola vez. Tampoco es un paso que corra en cada arranque: si el volumen ya tiene una base, los guiones no corren, y un esquema nuevo no llega solo (eso lo resuelven las migraciones de [U-N2.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3)).

**¿Cómo recibe el archivo las claves de la base, si el repositorio no puede tenerlas y sin ellas el sistema no tiene que arrancar?**

**Respuesta: por interpolación: el archivo escribe `${NOMBRE:?mensaje}` y Compose pone el valor del archivo de variables que se le pasa con `--env-file`, o se detiene con el mensaje si falta.**

Interpolar es reemplazar, al leer el archivo, cada `${…}` por un valor. La referencia de Compose da dos formas: `${VAR:-default}` es el «value of `VAR` if set and non-empty, otherwise `default`», y `${VAR:?error}`, el «value of `VAR` if set and non-empty, otherwise exit with error» (*Interpolation*). EJ-N6.11 usa la primera para los puertos, que tienen un valor razonable, y la segunda para las tres claves, que no lo tienen. Resuelve que el sistema no arranque a medias: medido en EJ-N6.11, con la plantilla sin completar, `config --quiet` nombra las variables que faltan y termina con código 1. **Qué no es:** la clave en claro en `environment:` de un `compose.yaml` versionado, que es el contraejemplo de EJ-N6.9 (`compose.yaml:L10`; [T-N6.4.2](#t-n6-4-2)). Tampoco es un `.env` dentro de la carpeta del clon: Compose lo leería solo, pero basta un `git add .` para versionarlo; por eso la copia va fuera del clon y se nombra con `--env-file` en cada orden (criterio de esta guía; el `.gitignore` de ID-1 igual excluye `.env` y `*.env`).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El sistema donde se demuestra el alta y la consulta del tramo, con la base ya preparada | C3: en el compromiso, la base, la API y el panel; en los Bloques 1 y 2 se suman servicios al mismo archivo |
| E2 | Igual: el bacheo usa la misma base y la misma API | Igual que E1 |
| E3, E5, E6 | No aplica: QGIS se conecta a la base y es de los Bloques 1 y 2, cuando la base deberá aceptar conexiones de fuera del proyecto (E3); la captura sin conexión y la revisión en oficina son de la extensión opcional, con su propia guía | — |
| E4 | El archivo que viaja con el clon: con él y el archivo de variables, la otra computadora levanta el sistema | C3: en la demostración, claves inventadas; en el organismo, cuyo entorno de destino el Plan deja «a confirmar», las que fije quien administra |
| E7 | No aplica: la rutina de ramas no cambia; el `compose.yaml` se revisa en un PR como cualquier archivo, y un PR no trae claves ([T-N6.1.3](#t-n6-1-3)) | — |

#### 4. Ejemplos concretos

**EJ-N6.11 (AC, integración; ver la apertura).** Aquí, el archivo y lo que crea: los pasos 1, 2, 4 y 7 de su `SALIDA.md`. Todas las órdenes se corren desde la carpeta `Integracion/ID-1-Compromiso-Desde-Cero/`, con la copia del archivo de variables en `../../../viales.env`, al lado de la carpeta del clon.

`compose.yaml`, completo:

```yaml
# ID-1 · El sistema del caso desde cero: la base, la API y el panel con un solo comando.
# Se levanta desde esta carpeta, con las claves en un archivo FUERA del repositorio (copia de .env.example):
#   docker compose --env-file ../../../viales.env build
#   docker compose --env-file ../../../viales.env up -d --wait
# La guía de instalación está en INSTALACION.md.

# El nombre del proyecto: prefijo de los contenedores (guias-id1-db-1…), de la red y del volumen (guias-id1_datos).
name: guias-id1

services:
  db:
    image: postgis/postgis:18-3.7          # etiqueta fija, nunca latest (U-N6.2, U-N6.3)
    environment:
      POSTGRES_DB: tramos
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:?falta POSTGRES_PASSWORD en el archivo de variables}
      TRAMOS_DUENIO_CLAVE: ${TRAMOS_DUENIO_CLAVE:?falta TRAMOS_DUENIO_CLAVE en el archivo de variables}
      TRAMOS_APP_CLAVE: ${TRAMOS_APP_CLAVE:?falta TRAMOS_APP_CLAVE en el archivo de variables}
    volumes:
      # Con PostgreSQL 18 el volumen va en /var/lib/postgresql, nunca en /var/lib/postgresql/data (EJ-N6.6).
      - datos:/var/lib/postgresql
      # Lo que la imagen corre una sola vez, cuando el volumen está vacío, en orden alfabético.
      # Se montan de a uno: montar la carpeta entera taparía el 10_postgis.sh que trae la imagen.
      - ./db/20-cuentas.sh:/docker-entrypoint-initdb.d/20-cuentas.sh:ro
      - ./db/30-esquema.sh:/docker-entrypoint-initdb.d/30-esquema.sh:ro
      - ./db/esquema.sql:/esquema/esquema.sql:ro
      # Las zonas y las rutas del conjunto de datos de ejemplo, por su ruta en el repositorio, sin copiarlas.
      - ../../Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/datos.sql:/docker-entrypoint-initdb.d/50-datos.sql:ro
    healthcheck:
      # «Lista», no «corriendo»: por TCP (-h 127.0.0.1) sólo contesta el servidor definitivo. Mientras corren los
      # guiones de inicio, la imagen usa un servidor temporal que escucha sólo por el socket.
      test: ["CMD", "pg_isready", "-h", "127.0.0.1", "-U", "tramos_app", "-d", "tramos"]
      interval: 10s
      timeout: 3s
      retries: 5
      start_period: 60s
      start_interval: 1s
    restart: unless-stopped
    # Sin «ports»: la base no se publica en el equipo; la API la alcanza por la red del proyecto, con el nombre «db».

  api:
    build:
      context: ../..                        # la raíz del repositorio (EJ-N6.10)
      dockerfile: Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile
    image: tramos-api:0.1.0
    environment:
      # La clave llega por variable al correr; no está en la imagen ni en el repositorio (T-N6.4.2).
      ConnectionStrings__Tramos: Host=db;Port=5432;Database=tramos;Username=tramos_app;Password=${TRAMOS_APP_CLAVE:?falta TRAMOS_APP_CLAVE en el archivo de variables}
    depends_on:
      db:
        condition: service_healthy          # espera a que la base esté lista, no sólo corriendo (T-N6.5.2)
    ports:
      - "127.0.0.1:${API_PUERTO:-8080}:8080"
    restart: unless-stopped

  panel:
    build:
      context: ../..
      dockerfile: Ejemplos/Complementos/Entorno/EJ-N6.10/panel/Dockerfile
    image: tramos-panel:0.1.0
    # Sin depends_on: en este paso de la cadena (EJ-N3.16) el panel todavía no llama a la API ni a la base.
    ports:
      - "127.0.0.1:${PANEL_PUERTO:-8081}:8080"
    restart: unless-stopped

volumes:
  datos:
```

El `healthcheck` y el `depends_on` de la API son de [T-N6.5.2](#t-n6-5-2). `restart: unless-stopped` es la política de reinicio: «restarts the container irrespective of the exit code but stops restarting when the service is stopped or removed» (*Services*, referencia de Compose). Una sola línea de `environment:` de la API lleva una clave, y la lleva interpolada.

`.env.example`, completo. Es la plantilla, en el repositorio y sin valores; la copia con las claves va fuera del clon:

```text
# Plantilla de las variables del sistema. Copiala FUERA del repositorio (por ejemplo, a ../../../viales.env,
# al lado de la carpeta del clon) y completá las claves. La copia con las claves nunca se versiona.
# Compose la lee con --env-file. Si una clave queda vacía, Compose se detiene y dice cuál falta.

# La cuenta de administración de PostgreSQL (postgres). Sólo la usan la imagen y quien administra.
POSTGRES_PASSWORD=
# La dueña de las tablas (tramos_duenio): con ella se aplica el esquema.
TRAMOS_DUENIO_CLAVE=
# La cuenta de la API (tramos_app): lee, da de alta y modifica tramos.
TRAMOS_APP_CLAVE=

# Los puertos del equipo donde se publican la API y el panel (sólo en 127.0.0.1).
API_PUERTO=8080
PANEL_PUERTO=8081
```

`db/20-cuentas.sh`, completo. Las claves llegan del entorno del servicio y se le pasan a `psql` como variables, sin quedar escritas en ningún archivo:

```bash
#!/bin/bash
# 20-cuentas.sh · lo corre la imagen de PostGIS una sola vez: cuando el volumen está vacío y crea la base.
# Las cuentas del sistema: la dueña de las tablas y la de la aplicación. Las claves llegan del entorno del servicio
# (compose.yaml las toma del archivo .env, que no está en el repositorio) y no quedan escritas en ningún archivo.
# Se pasan a psql como variables (-v) y se escriben con :'variable', que las pone entre comillas.
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  -v clave_duenio="$TRAMOS_DUENIO_CLAVE" -v clave_app="$TRAMOS_APP_CLAVE" <<'SQL'
CREATE ROLE tramos_duenio LOGIN PASSWORD :'clave_duenio';  -- dueña de las tablas: aplica el esquema
CREATE ROLE tramos_app    LOGIN PASSWORD :'clave_app';     -- la API: lee, da de alta y modifica tramos; no borra
-- La base pasa a ser de la dueña; con PostgreSQL 15 o más, el esquema public es de quien es dueño de la base.
ALTER DATABASE tramos OWNER TO tramos_duenio;
SQL
```

`db/30-esquema.sh`, completo:

```bash
#!/bin/bash
# 30-esquema.sh · lo corre la imagen de PostGIS una sola vez, después de 20-cuentas.sh.
# Aplica el esquema como la dueña (SET ROLE) y da a la API sólo los permisos que usa.
# esquema.sql es el script idempotente de las migraciones de EJ-N3.16, generado con dotnet ef (ver README.md).
psql -v ON_ERROR_STOP=1 --no-psqlrc --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<'SQL'
SET ROLE tramos_duenio;
\i /esquema/esquema.sql
GRANT SELECT ON ALL TABLES IN SCHEMA public TO tramos_app;
GRANT INSERT, UPDATE ON "Tramos" TO tramos_app;
SQL
```

**El esquema no se escribe a mano.** `db/esquema.sql` es el guion idempotente de las migraciones `Inicial` y `Bacheos` de EJ-N3.16 ([T-N2.3.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-3-2)), generado con `dotnet ef` sin editarlo, y por eso no se copia aquí (119 líneas). Se vuelve a generar desde la raíz del repositorio, con el SDK del `global.json`:

```bash
docker run --rm -v "$PWD":/repo:ro -v "$PWD/Integracion/ID-1-Compromiso-Desde-Cero/db":/salida \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Database=tramos;Username=tramos_duenio" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/db/generar-esquema.sh
```

`db/generar-esquema.sh`, completo (la salida de la que depende, `esquema.sql`, se generó dos veces y salió igual, sin diferencias en `diff`):

```bash
#!/bin/bash
# generar-esquema.sh · vuelve a generar db/esquema.sql desde las migraciones de EJ-N3.16.
# Corre dentro del contenedor del SDK, con el repositorio en /repo (sólo lectura) y esta carpeta en /salida
# (la orden está en el README.md de ID-1). Copia lo que necesita a /tmp, sin bin/ ni obj/, y compila ahí:
# el repositorio no se toca.
set -euo pipefail
EJ=Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo
mkdir -p /tmp/repo
cd /repo
cp -r global.json Directory.Packages.props .config /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$EJ" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$EJ"
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet tool restore"; dotnet tool restore
echo "\$ dotnet build src/EJ-N3.16.Tramos.WebAPI"; dotnet build src/EJ-N3.16.Tramos.WebAPI -v q -nologo
echo "\$ dotnet ef migrations script --idempotent ..."
dotnet ef migrations script --idempotent --project src/EJ-N3.16.Tramos.Infrastructure \
  --startup-project src/EJ-N3.16.Tramos.WebAPI --no-build -o /salida/esquema.sql
wc -l /salida/esquema.sql
```

`dotnet ef` escribe el guion sin conectarse a la base; la cadena de conexión va igual, sin clave, porque la API de EJ-N3.16 la exige al armar el contexto. El archivo sale con la marca BOM de UTF-8 al principio (tres bytes que algunos editores agregan para decir «esto es UTF-8»), y `psql` lo aplicó tal cual.

**Paso 1, el archivo de variables.**

```bash
cp .env.example ../../../viales.env      # fuera del clon; completar las tres claves
docker compose --env-file ../../../viales.env config --quiet
```

Con la plantilla todavía sin completar, Compose se detiene y nombra cada clave que falta:

```text
error while interpolating services.api.environment.ConnectionStrings__Tramos: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
error while interpolating services.db.environment.POSTGRES_PASSWORD: required variable POSTGRES_PASSWORD is missing a value: falta POSTGRES_PASSWORD en el archivo de variables
error while interpolating services.db.environment.TRAMOS_APP_CLAVE: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
error while interpolating services.db.environment.TRAMOS_DUENIO_CLAVE: required variable TRAMOS_DUENIO_CLAVE is missing a value: falta TRAMOS_DUENIO_CLAVE en el archivo de variables
[rc=1]
```

Con las claves completas, `config --quiet` no escribe nada y termina con 0. `[rc=n]` es el código de salida.

**Paso 2, las imágenes de la API y del panel.**

```bash
docker compose --env-file ../../../viales.env build
```

```text
 Image tramos-api:0.1.0 Built 
 Image tramos-panel:0.1.0 Built 
```

Son las de [U-N6.4](#u-n6-4): `build:` toma la raíz del repositorio como contexto y los Dockerfile de EJ-N6.10. Pesan 352 MB y 342 MB.

**Paso 4, el sistema desde cero.**

```bash
docker compose --env-file ../../../viales.env up -d --wait
docker compose --env-file ../../../viales.env ps
docker compose --env-file ../../../viales.env logs db | grep -E 'initdb.d|ready to accept|CREATE ROLE|ALTER DATABASE|GRANT|INSERT'
```

`-d` deja los servicios corriendo de fondo y devuelve la terminal; `--wait` es de [T-N6.5.2](#t-n6-5-2). Terminó con código 0 en 18 s. De `ps` y del registro de la base:

```text
SERVICE   IMAGE                    STATUS                   PORTS
api       tramos-api:0.1.0         Up Less than a second    127.0.0.1:18180->8080/tcp
db        postgis/postgis:18-3.7   Up 8 seconds (healthy)   5432/tcp
panel     tramos-panel:0.1.0       Up 8 seconds             127.0.0.1:18181->8080/tcp

2026-12-09 13:36:52.616 UTC [65] LOG:  database system is ready to accept connections
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/20-cuentas.sh
CREATE ROLE
CREATE ROLE
ALTER DATABASE
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/30-esquema.sh
GRANT
GRANT
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
INSERT 0 2
INSERT 0 3
2026-12-09 13:36:56.306 UTC [1] LOG:  database system is ready to accept connections
```

Las dos cuentas, el esquema, los dos permisos, dos zonas y tres rutas. Hay dos «ready to accept connections»: el primero es de un servidor temporal que la imagen usa para correr los guiones; el segundo, del definitivo ([T-N6.5.2](#t-n6-5-2)). Lo que quedó en la base:

```bash
docker compose --env-file ../../../viales.env exec db psql -U postgres -d tramos -c '\dt' -c '\du tramos_*'
```

```text
  Schema  |         Name          | Type  |     Owner     
----------+-----------------------+-------+---------------
 public   | Bacheos               | table | tramos_duenio
 public   | Rutas                 | table | tramos_duenio
 public   | Tramos                | table | tramos_duenio
 public   | Zonas                 | table | tramos_duenio
 public   | __EFMigrationsHistory | table | tramos_duenio
 public   | spatial_ref_sys       | table | postgres
 topology | layer                 | table | postgres
 topology | topology              | table | postgres
(8 rows)

   Role name   | Attributes 
---------------+------------
 tramos_app    | 
 tramos_duenio | 
```

`exec` corre una orden dentro de un servicio que ya corre. Las tablas del caso son de `tramos_duenio`; `spatial_ref_sys` y el esquema `topology` son de PostGIS, que los creó `10_postgis.sh`. El historial de migraciones trae `20261209052518_Inicial` y `20261209054648_Bacheos`. Las pruebas del sistema levantado (paso 5) son de [T-N6.5.2](#t-n6-5-2).

**Paso 7, las imágenes que se usaron.** `docker image inspect` da la etiqueta y el digest de cada una; la de la base es `postgis/postgis:18-3.7` con el digest de la apertura. Con esa línea se sabe, mañana, si la etiqueta cambió de contenido ([T-N6.3.4](#t-n6-3-4)).

**Lo que entra al repositorio con este archivo: el aviso de la imagen de la base.** El archivo de avisos de terceros de [T-N6.1.4](#t-n6-1-4) suma una fila por cada componente nuevo, en la misma rama que lo agrega. Con `compose.yaml` entran la imagen de PostGIS y lo que trae. `THIRD-PARTY-NOTICES.md` de ID-1, completo:

```markdown
# Avisos de terceros

Los componentes de terceros que el sistema de esta carpeta usa al correr, con su licencia. Es la continuación de la tabla del repositorio del caso (EJ-N6.3): cada componente nuevo entra en la misma rama que lo agrega, y aquí entra con `compose.yaml` la imagen de la base.

| Componente | Versión | Licencia | Dónde se verificó | Se entrega |
| --- | --- | --- | --- | --- |
| .NET (runtimes `Microsoft.NETCore.App` y `Microsoft.AspNetCore.App`) | 10.0.14, de la imagen `mcr.microsoft.com/dotnet/aspnet:10.0.14` | MIT | `/usr/share/dotnet/LICENSE.txt` dentro de la imagen de la API («The MIT License (MIT)») | dentro de las imágenes de la API y del panel, que se construyen en cada instalación |
| Imagen `postgis/postgis` (sus Dockerfile y guiones de inicio) | etiqueta `18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` | MIT | etiqueta `org.opencontainers.image.source` de la imagen: `https://github.com/postgis/docker-postgis`; su `LICENSE`, con la API de GitHub (`spdx_id: MIT`), el 2026-12-09 | no: cada instalación la baja de Docker Hub |
| PostgreSQL | 18.7 (`PG_VERSION=18.7-1.pgdg13+5`) | PostgreSQL (más BSD-3-Clause y otras para partes) | `/usr/share/doc/postgresql-18/copyright` dentro de la imagen de la base | no, como la imagen |
| PostGIS | 3.7.0 (`POSTGIS_VERSION=3.7.0+dfsg-2.pgdg13+1`) | GPL-2+ (más Apache-2.0, Expat y BSL-1.0 para partes) | `/usr/share/doc/postgresql-18-postgis-3/copyright` dentro de la imagen de la base | no, como la imagen |

La imagen de la base trae además el sistema Debian y sus paquetes, cada uno con su archivo en `/usr/share/doc/<paquete>/copyright`. No se listan uno por uno porque el sistema no los entrega: los baja quien instala, con la imagen.
```

De dónde sale cada fila: las licencias de .NET, PostgreSQL y PostGIS se leyeron dentro de las imágenes, en el paso 5b de la salida (por ejemplo, `License: GPL-2+` en el archivo `copyright` de PostGIS), y la versión de PostgreSQL está en el registro de la base (`18.7-1.pgdg13+5`). La licencia MIT de la imagen `postgis/postgis`, su etiqueta `org.opencontainers.image.source` y la versión del paquete de PostGIS (`3.7.0+dfsg-2.pgdg13+1`) no tienen salida registrada: quedan SIN VERIFICAR hasta que el paso 5b las capture. La tabla tampoco trae los paquetes NuGet que la imagen de la API lleva adentro (Entity Framework Core y `Npgsql.EntityFrameworkCore.PostgreSQL`, con las versiones de `Directory.Packages.props`, y los que ellos traen); sus licencias quedan SIN VERIFICAR, y su fila falta en el archivo. La columna «Se entrega» responde la pregunta que importa para la licencia: si el sistema le pasa ese componente a alguien o si cada instalación lo baja por su cuenta.

**Lo que esta primera parte no muestra.** La historia HC-9 del caso pide más que esto ([caso de estudio](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)):
- **La siembra completa.** Se cargan las zonas y las rutas; los tramos `RN99990020` y `RN99990030` del conjunto de ejemplo no, y las pruebas dan de alta `RN99990040`.
- **La consulta de zona y la modificación del tramo** que pide la cláusula de E4. La API de EJ-N3.16 tiene el alta (`POST /api/tramos`), la consulta por id y por ruta y `/capas`, y ninguna ruta de modificación ni de zonas (`TramosController.cs`).
- **La identidad y la otra computadora:** el ensayo corrió en la misma computadora donde se construyeron las imágenes. Las dos son de etapas siguientes de ID-1, I4 e I5 (ver el estado en la apertura).
- **El panel leyendo de la API:** en este paso de la cadena no la llama, y por eso no tiene `depends_on`.

**EJ-N6.9 (E\*, sin salida registrada; ver [T-N6.4.1](#t-n6-4-1)).** El `compose.yaml` del laboratorio de donde sale el molde, Lab-Documentos, `Guides/Media-File/Tus-Service/Demos/compose.yaml` en la revisión `19fa5b9` (líneas 1 a 15; cambió por última vez en `95a96df`, 2026-11-27). Se lee, sin copiarlo, frente al de EJ-N6.11:

| Qué | EJ-N6.9 | EJ-N6.11 |
| --- | --- | --- |
| Servicios | uno, `tus-demo` (`L2`) | tres: `db`, `api`, `panel` |
| Etiqueta de la imagen | `tus-demo:local` (`L4`): no dice versión | `tramos-api:0.1.0`, `postgis/postgis:18-3.7` |
| Puerto | `"8090:8080"` (`L6`): publicado en todas las interfaces de la computadora | `127.0.0.1:…:8080`: sólo para la propia computadora |
| Volumen | nombrado, `tus-datos` (`L8`, con el comentario «sobrevive a borrar el contenedor») | nombrado, `datos` |
| Clave | en claro en `environment:` (`L10`) | interpolada desde un archivo fuera del repositorio |
| Entorno | `ASPNETCORE_ENVIRONMENT: "Development"` (`L13`) | el de la imagen (`Production`, según el registro de la API) |

Para una demo de una sola aplicación en la computadora de quien aprende, el de EJ-N6.9 alcanza, y sus comentarios lo dicen (`L11-L12`). Para un sistema que viaja a otra computadora, cada fila de la derecha cierra una puerta. Como no se corrió en esta guía, lo que hace al levantarse queda SIN VERIFICAR.

#### 5. Preguntas guía

- Un compañero agrega un servicio `geoserver` que lee de la base. ¿Qué escribe en su `environment:` para llegar a la base, y qué no tiene que agregarle a `db`?
  *Pista:* parte 2, el segundo bloque, y la salida de `ps` del paso 4.
- Cambiaste `30-esquema.sh` para dar un permiso más a la API y volviste a correr `up -d --wait` sobre el mismo volumen. El permiso no aparece. ¿Por qué, y qué dos caminos tenés?
  *Pista:* parte 2, el tercer bloque (cuándo corren los guiones) y su «qué no es».
- ¿Por qué `20-cuentas.sh` y `30-esquema.sh` se montan de a uno y no la carpeta `db/` entera en `/docker-entrypoint-initdb.d`?
  *Pista:* parte 2, el tercer bloque, y el comentario del `compose.yaml` sobre `10_postgis.sh`.
- Alguien te pasa el `compose.yaml` y la orden `up`, sin el archivo de variables. ¿Qué ve, y por qué es mejor eso que un sistema que arranca?
  *Pista:* parte 2, el cuarto bloque, y la salida del paso 1.
- Comparás EJ-N6.9 con EJ-N6.11. ¿Qué dos filas de la tabla cambiarías primero si EJ-N6.9 fuera a la otra computadora de la demostración, y por qué?
  *Pista:* parte 4, la tabla de EJ-N6.9, y [T-N6.4.2](#t-n6-4-2), el segundo bloque.
- La cláusula de E4 pide «consulta de zona y ruta; alta, modificación y consulta de un tramo». ¿Qué cumple hoy este `compose.yaml` y qué falta, y de quién es lo que falta: del archivo o de la API?
  *Pista:* parte 4, «Lo que esta primera parte no muestra».
- ¿Cuándo no aplica? Cuando depurás la API en tu computadora con `dotnet run`: ahí alcanza con la base sola, en su contenedor de [U-N6.2](#u-n6-2); el sistema entero en Compose es para lo que corre en otra computadora o en la demostración.
  *Pista:* parte 1, el último párrafo, y [T-N6.4.1](#t-n6-4-1), «Preguntas guía», la de cierre.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `image: postgis/postgis:latest` | `image: postgis/postgis:18-3.7`, etiqueta con versión |
| `POSTGRES_PASSWORD: "postgres"` en el archivo | `${POSTGRES_PASSWORD:?falta …}` y la copia del archivo de variables fuera del clon |
| `ports: ["5432:5432"]` en la base «por las dudas» | La base sin `ports`; la API la alcanza como `db` |
| `ports: ["8080:8080"]` en la API | `"127.0.0.1:${API_PUERTO:-8080}:8080"`: sólo la propia computadora, y el puerto se cambia sin tocar el archivo |
| Un `README` con «crear las cuentas a mano con `psql`» | `20-cuentas.sh` y `30-esquema.sh` en `/docker-entrypoint-initdb.d`, una vez |
| El volumen en `/var/lib/postgresql/data` | En `/var/lib/postgresql`, como pide la imagen 18 (EJ-N6.6) |

**Antipatrones.**
- **El archivo que sólo anda en la computadora del autor:** una ruta absoluta (`/home/ana/…`) en un volumen o en `build:`. Las de EJ-N6.11 son relativas a la carpeta del `compose.yaml`.
- **Copiar el código o los datos a la carpeta de la integración.** EJ-N6.11 los toma por su ruta (`context: ../..`, `../../Ejemplos/…/datos.sql`): cuando cambia el original, cambia el sistema.
- **Confiar en que los guiones de inicio corren siempre.** Corren con el volumen vacío; después, nunca.
- **Un `.env` dentro del clon con las claves reales.** Un `git add .` lo versiona.

**Puntos clave.**
- Un servicio por programa; la red y el volumen los crea Compose con el nombre del proyecto.
- La base no se publica: la API la encuentra por el nombre del servicio.
- La base nace con sus cuentas, su esquema y sus datos por los guiones de inicio, una sola vez.
- Las claves se interpolan desde un archivo fuera del repositorio; sin ellas, Compose no arranca.

#### 7. Anexo

**El `compose.yaml`, comentado.** Cada clave, con la pregunta que la decide:

| Clave | Pregunta que la completa | En EJ-N6.11 |
| --- | --- | --- |
| `name` | ¿Con qué prefijo se reconocen los contenedores, la red y el volumen de este sistema? | `guias-id1` |
| `services.<nombre>` | ¿Qué programas forman el sistema, y con qué nombre se buscan entre sí? | `db`, `api`, `panel` |
| `image` | ¿De qué imagen, con qué etiqueta fija? (con `build`, cómo se llama la que se construye) | `postgis/postgis:18-3.7`; `tramos-api:0.1.0` |
| `build.context` y `build.dockerfile` | ¿Desde qué carpeta se construye, y con qué Dockerfile? | la raíz del repositorio; los de EJ-N6.10 |
| `environment` | ¿Qué valores necesita el programa, y cuáles son claves que se interpolan? | las tres claves con `:?`; la cadena de la API |
| `volumes` (del servicio) | ¿Dónde guarda sus datos, y qué archivos lee al iniciar? | `datos:/var/lib/postgresql`; los guiones de `db/` |
| `healthcheck` y `depends_on` | ¿Cuándo está listo, y quién lo espera? | ver [T-N6.5.2](#t-n6-5-2) |
| `ports` | ¿Quién de fuera de la red del proyecto necesita llegar, y desde dónde? | la API y el panel, en `127.0.0.1` |
| `restart` | ¿Qué hace el motor si el programa termina? | `unless-stopped` |
| `volumes` (de arriba) | ¿Qué volúmenes nombrados son del sistema? | `datos` |

**Lista de verificación.**
- [ ] Toda imagen lleva una etiqueta con versión; ninguna es `latest`.
- [ ] Ninguna clave aparece escrita en el `compose.yaml`; cada una se interpola con `:?`.
- [ ] `docker compose config --quiet` con la plantilla sin completar falla y nombra las claves.
- [ ] La base no tiene `ports`; la API y el panel se publican en `127.0.0.1`.
- [ ] El volumen de PostgreSQL 18 va en `/var/lib/postgresql`.
- [ ] Los guiones de inicio se montan de a uno, numerados después de `10_postgis.sh`.
- [ ] Las rutas son relativas; nada se copia de otros ejemplos.
- [ ] El archivo de avisos de terceros tiene la fila de cada imagen nueva.

**Fuentes.** EJ-N6.11, `Integracion/ID-1-Compromiso-Desde-Cero/` del repositorio de guías (`compose.yaml`, `.env.example`, `db/`, `README.md`, `THIRD-PARTY-NOTICES.md` y `SALIDA.md`, pasos 1, 2, 4, 5b y 7); EJ-N6.10, `Ejemplos/Complementos/Entorno/EJ-N6.10/`; EJ-N3.16, `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/` (`TramosController.cs`); EJ-N2.12, `sql/datos.sql`. Lab-Documentos, repositorio público ([github.com/hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos)), revisión `19fa5b9`: `Guides/Media-File/Tus-Service/Demos/compose.yaml`. Consultadas el 2026-12-09: [Docker, *How Compose works*](https://docs.docker.com/compose/intro/compose-application-model/); [Docker, *Networking in Compose*](https://docs.docker.com/compose/how-tos/networking/); [Docker, *Interpolation*](https://docs.docker.com/reference/compose-file/interpolation/); [Docker, *Services* (referencia de Compose)](https://docs.docker.com/reference/compose-file/services/); [Docker, *docker compose up*](https://docs.docker.com/reference/cli/docker/compose/up/); [docker-library/docs, *postgres*](https://github.com/docker-library/docs/blob/master/postgres/content.md), «Initialization scripts»; [Docker, *Bind mounts*](https://docs.docker.com/engine/storage/bind-mounts/), «Bind-mounting over existing data»; [Spring Boot, *Development-time Services*](https://docs.spring.io/spring-boot/reference/features/dev-services.html), «Docker Compose Support»; [Kubernetes, *Overview*](https://kubernetes.io/docs/concepts/overview/).

<a id="t-n6-5-2"></a>
### T-N6.5.2 Arranque ordenado

Marca PPS: esencial · Escenarios: E4, E1 · Ejemplos: EJ-N6.11 (AC, integración; ver la apertura): su `healthcheck` y su falla provocada

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir una base que está corriendo de una que está lista para atender, a escribirle a la base un chequeo que lo diga y a hacer que la API arranque recién cuando el chequeo da bien. También, qué espera `up --wait` y qué no.

**Qué se necesita.** El `compose.yaml` de [T-N6.5.1](#t-n6-5-1); saber leer el registro de un contenedor (`docker compose logs`).

Un contenedor puede estar corriendo y su programa todavía no atender: PostgreSQL, la primera vez, crea la base, corre los guiones de inicio, se apaga y vuelve a arrancar. Si la API llega antes, sus primeros pedidos fallan. Esta sección provoca esa falla con EJ-N6.11, la mide con la hora de cada cosa y la corrige con dos claves del `compose.yaml`. Es la pregunta de la metodología de este complemento: ¿cómo sé que la base está lista y no sólo corriendo?

#### 2. Definición

**¿Cómo se entera Compose de que la base, además de estar corriendo, ya acepta conexiones?**

**Respuesta: con un chequeo de salud (*healthcheck*): una orden que el motor corre dentro del contenedor cada tanto, y cuyo código de salida dice si el servicio está sano (`healthy`) o no.**

El código de salida de la orden decide: «0: success - the container is healthy and ready for use»; «1: unhealthy - the container isn't working correctly» (*Dockerfile reference*, `HEALTHCHECK`). Para PostgreSQL, la orden es `pg_isready`, que «is a utility for checking the connection status of a PostgreSQL database server», y devuelve «`0` to the shell if the server is accepting connections normally, `1` if the server is rejecting connections (for example during startup), `2` if there was no response to the connection attempt» (*pg_isready*, PostgreSQL 18). Resuelve que «corriendo» y «lista» sean dos estados distintos que se pueden ver: en `docker compose ps` la base figura `Up 8 seconds (healthy)`; la API y el panel, que no tienen chequeo, sólo `Up`. Los tiempos se ajustan con cuatro claves: `interval`, cada cuánto se chequea (10 s); `timeout`, cuánto espera cada chequeo (3 s); `retries`, cuántos fallos seguidos lo vuelven `unhealthy` (5: «It takes retries consecutive failures of the health check for the container to be considered unhealthy»); y `start_period` con `start_interval`: el período de arranque «provides initialization time for containers that need time to bootstrap. Probe failure during that period will not be counted towards the maximum number of retries», y el intervalo de arranque «is the time between health checks during the start period» (*Dockerfile reference*). EJ-N6.11 le da 60 s de arranque y chequea cada segundo mientras tanto: en el paso 4, los cuatro chequeos fallidos están separados por un segundo. Los fallos de esos 60 s no cuentan; después, cinco seguidos marcan la base `unhealthy`. Qué hace Compose con la API cuando la base queda `unhealthy` no se provocó: SIN VERIFICAR. **Qué no es:** el estado «corriendo» (`Up`) del contenedor, que sólo dice que el proceso existe. Tampoco es el puerto abierto: la base sin `ports` está sana igual, porque el chequeo corre adentro.

**¿Cómo hago que la API no arranque hasta que ese chequeo dé bien?**

**Respuesta: con `depends_on` en la API y la condición `service_healthy` sobre la base.**

La documentación de Compose es explícita: «On startup, Compose does not wait until a container is "ready", only until it's running» (*Control startup and shutdown order in Compose*). La condición cambia eso: `service_healthy` «Specifies that a dependency is expected to be "healthy"» antes de arrancar el servicio que depende de ella (referencia de Compose, `depends_on`). Resuelve el orden: medido en EJ-N6.11, Compose muestra `db-1 Waiting` y `db-1 Healthy` antes de `api-1 Starting`, y la API arrancó después del último chequeo fallido de la base. **Qué no es:** `depends_on` solo, sin condición. Esa forma corta equivale a `service_started` («An equivalent of the short syntax described previously», referencia de Compose, `depends_on`): espera a que el contenedor de la base arranque, no a que atienda. Es la falla provocada de abajo. Tampoco es la política de reinicio: `restart` vuelve a arrancar un contenedor que terminó, y la API de EJ-N6.11 no termina cuando no encuentra la base: sigue corriendo y responde 500.

**¿Por qué el chequeo no pregunta por el camino que usan `psql` y `pg_isready` por omisión?**

**Respuesta: porque mientras corren los guiones de inicio la imagen levanta un servidor temporal que escucha sólo por el socket; por eso el chequeo pregunta por la red (`-h 127.0.0.1`), donde sólo contesta el servidor definitivo.**

Un socket de Unix es un archivo especial por el que dos programas de la misma computadora se hablan sin pasar por la red; es el camino que usan `psql` y `pg_isready` cuando no se les da `-h`. La documentación de la imagen lo dice: «the temporary daemon started for these initialization scripts listens only on the Unix socket» (*postgres*, docker-library/docs). Medido en EJ-N6.11 (cuarta corrida, abajo): el servidor temporal escribe `listening on Unix socket` y nada más; el definitivo, tres segundos y medio después, `listening on IPv4 address "0.0.0.0", port 5432`. Con `-h 127.0.0.1`, el chequeo da `no response` hasta que arranca el definitivo. **Qué no es:** el ejemplo de la página de Compose, que chequea con `pg_isready -U $${POSTGRES_USER} -d $${POSTGRES_DB}`, sin `-h` (*Control startup and shutdown order*). Por lo que dice la documentación de la imagen, un chequeo por el socket podría contestar durante la inicialización, antes del servidor definitivo; con esta imagen no se probó, y queda SIN VERIFICAR.

**¿Qué garantiza la orden de instalación cuando devuelve la terminal, y qué no?**

**Respuesta: `up --wait` garantiza que la base está sana y que la API y el panel están corriendo; no que la API ya atienda, porque no tiene chequeo propio.**

`--wait` es «Wait for services to be running|healthy» (*docker compose up*): sano el que tiene chequeo, corriendo el que no. Compose igual imprime `Healthy` para la API y el panel, aunque no tienen chequeo (paso 4 de la salida). Resuelve que la orden de instalación termine cuando la base está lista. Medido en EJ-N6.11: en una corrida, un `curl` hecho apenas terminó `up --wait` falló con `curl: (56) Recv failure: Conexión reinicializada por la máquina remota` y `HTTP 000`; por eso `probar.sh` espera hasta 30 s a que `/capas` conteste, y en las corridas siguientes contestó al primer intento. **Qué no es:** una prueba de que el sistema funciona; ésa es `probar.sh`. Un chequeo propio de la API no se escribió aquí: la prueba de humo de la imagen, que arranca y responde, la escribe la guía 2.

```mermaid
sequenceDiagram
  participant C as Compose
  participant DB as db (PostGIS)
  participant API as api
  C->>DB: arranca el contenedor
  Note over DB: servidor temporal, sólo socket<br/>corren 10_, 20-, 30-, 50-
  C->>DB: pg_isready -h 127.0.0.1 (cada 1 s)
  DB-->>C: no response (rc 2)
  Note over DB: servidor definitivo, puerto 5432
  C->>DB: pg_isready -h 127.0.0.1
  DB-->>C: accepting connections (rc 0): healthy
  C->>API: recién ahora arranca (service_healthy)
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El primer alta del tramo en un sistema recién levantado no da 500 | C3: igual en el compromiso y en los Bloques |
| E2 | Igual para el bacheo | Igual que E1 |
| E3, E5, E6 | No aplica: QGIS se conecta cuando el sistema ya está arriba (E3), y la extensión opcional tiene su propia guía | — |
| E4 | En la otra computadora, más lenta o más cargada, el orden no depende de la suerte: la API espera lo que la base tarde | C3: en la demostración se ve en vivo; en el organismo, un reinicio de la computadora repite el arranque |
| E7 | No aplica: no cambia la rutina de ramas | — |

#### 4. Ejemplos concretos

**EJ-N6.11 (AC, integración; ver la apertura).** Aquí, el arranque: la falla provocada (paso 3) y las pruebas del sistema levantado bien (paso 5). Las órdenes, desde la carpeta de ID-1.

**Paso 3, la falla provocada: la API espera sólo a que la base esté corriendo.** No se toca `compose.yaml`: se le suma un segundo archivo que cambia una sola cosa. `pruebas/sin-espera.yaml`, completo:

```yaml
# Falla provocada de T-N6.5.2: la API sólo espera a que el contenedor de la base esté corriendo, no listo.
# Se suma al compose.yaml, que queda igual:
#   docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/sin-espera.yaml up -d
services:
  api:
    depends_on:
      db:
        condition: service_started
```

Con dos `-f`, Compose lee los dos archivos y el segundo pisa lo que repite del primero. Las órdenes:

```bash
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/sin-espera.yaml up -d

# la consulta, cada medio segundo hasta el primer 200; escribe una línea cada vez que cambia el código (usa bc)
export LC_NUMERIC=C   # decimales con punto
ini=$(date +%s.%N); ult=""
for i in $(seq 1 240); do
  c=$(curl -s -o /tmp/r.txt -w '%{http_code}' "http://127.0.0.1:8080/api/tramos?ruta=RN9999")
  t=$(printf '%.1f' "$(echo "$(date +%s.%N) - $ini" | bc)")
  if [ "$c" != "$ult" ]; then echo "t=${t}s ($(date +%T.%3N))  HTTP $c  $(head -c 160 /tmp/r.txt)"; ult=$c; fi
  [ "$c" = 200 ] && break; sleep 0.5
done

# cuándo arrancó cada contenedor, y los últimos chequeos de la base
echo "db  StartedAt: $(docker inspect -f '{{.State.StartedAt}}' guias-id1-db-1)"
echo "api StartedAt: $(docker inspect -f '{{.State.StartedAt}}' guias-id1-api-1)"
docker inspect -f '{{range .State.Health.Log}}{{.Start}} rc={{.ExitCode}} {{.Output}}{{end}}' guias-id1-db-1 | tr -s '\n'

# el registro de la API, y el de la base con la hora de cada línea (la tabla de horas de abajo)
docker compose --env-file ../../../viales.env logs api | grep -m3 -E 'Exception|refused|starting up'
docker compose --env-file ../../../viales.env logs --no-log-prefix --timestamps db \
  | grep -E 'initdb.d|ready to accept|ERROR|FATAL|PANIC|shut|starting PostgreSQL|listening|init process|exited' | head -n 25

docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/sin-espera.yaml down -v
```

En la corrida, el puerto fue 18180. Lo que dijo la API, y su registro (segunda corrida):

```text
t=2.2s (10:24:50.604)  HTTP 500  {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-5751efc9fff20
t=16.6s (10:25:05.009)  HTTP 200  []
api-1  |       System.InvalidOperationException: An exception has been raised that is likely due to a transient failure.
api-1  |        ---> Npgsql.NpgsqlException (0x80004005): Failed to connect to 192.168.32.3:5432
api-1  |        ---> System.Net.Sockets.SocketException (111): Connection refused
```

La API respondió 500 durante 14 s: buscaba la base en el puerto 5432 y nadie atendía (`Connection refused`). Para ver por qué, la cuarta corrida repitió el paso con el registro de la base. Las horas, en UTC (las del registro de la base):

| Hora | Qué pasa |
| --- | --- |
| 13:39:38,33 | arranca el contenedor de la base |
| 13:39:38,87 | arranca la API, medio segundo después |
| 13:39:42 | primera respuesta de la API: `HTTP 500` |
| 13:39:43,43 | el servidor temporal ya acepta conexiones, pero sólo por el socket (`listening on Unix socket`) |
| 13:39:43,65 a 13:39:44,86 | corren `10_postgis.sh`, `20-cuentas.sh`, `30-esquema.sh` y `50-datos.sql` |
| 13:39:46,40 | `PostgreSQL init process complete; ready for start up.` |
| 13:39:46,88 | el servidor definitivo escucha en el puerto 5432 (`listening on IPv4 address "0.0.0.0", port 5432`) |
| 13:39:47 | primera respuesta `HTTP 200` |

En esa vuelta la API dio 500 durante 5 s, y en la siguiente, 3 s: la ventana cambia con lo que tarda la base, y en la segunda corrida fueron 14 s. En otra vuelta, con la computadora muy cargada, la API siguió en 500 los dos minutos de la espera; el registro de la base no se guardó y la causa queda SIN VERIFICAR (`SALIDA.md` §3). La falla no siempre se ve igual, y por eso la espera no puede depender de la suerte.

**Paso 4, con el `compose.yaml` tal cual.** La orden es la de [T-N6.5.1](#t-n6-5-1), `up -d --wait`. Lo que muestra Compose, sin las líneas «Creating» y «Created»:

```text
 Container guias-id1-panel-1 Starting 
 Container guias-id1-db-1 Starting 
 Container guias-id1-panel-1 Started 
 Container guias-id1-db-1 Started 
 Container guias-id1-db-1 Waiting 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Starting 
 Container guias-id1-api-1 Started 
 Container guias-id1-db-1 Waiting 
 Container guias-id1-api-1 Waiting 
 Container guias-id1-panel-1 Waiting 
 Container guias-id1-api-1 Healthy 
 Container guias-id1-panel-1 Healthy 
 Container guias-id1-db-1 Healthy 
[rc=0] (18 s)
```

El panel arranca enseguida, porque no depende de nadie; la API, recién después de `db-1 Healthy`. Los chequeos de la base, leídos con el tercer `docker inspect` del paso 3, muestran cuatro `no response` y después `accepting connections`. En el registro de la API, `docker compose --env-file ../../../viales.env logs api | grep -c Exception` dio 0 en esa corrida (`SALIDA.md` §4 junta las repeticiones).

**Paso 5, las pruebas del sistema levantado.**

```bash
bash pruebas/probar.sh 8080 8081
```

Con los puertos de la plantilla; en la corrida, `18180 18181`. `pruebas/probar.sh`, completo (es un ayudante de prueba):

```bash
#!/bin/bash
# probar.sh · las pruebas del sistema levantado: la API contra la base, y el panel.
# Uso (desde esta carpeta, con el sistema arriba):  bash pruebas/probar.sh [puerto-api] [puerto-panel]
# Da de alta el tramo RN99990040 (ILUSTRATIVO). Si ya existe, el alta responde 422, como en EJ-N3.3, y las consultas siguen.
API=http://127.0.0.1:${1:-8080}
PANEL=http://127.0.0.1:${2:-8081}
pedir() { echo; echo "\$ curl $*"; curl -sS -w '\nHTTP %{http_code}\n' "$@"; }

# «up --wait» espera a que la base esté sana y a que la API y el panel corran, pero la API no tiene healthcheck:
# puede tardar unos segundos más en atender. Se la espera hasta 30 s.
echo "\$ curl $API/capas   (hasta que conteste, como máximo 30 s)"
for i in $(seq 1 30); do curl -s -o /dev/null "$API/capas" && break; sleep 1; done
echo "la API contestó al intento $i"

pedir "$API/capas"
pedir "$API/api/tramos?ruta=RN9999"
pedir -i -X POST "$API/api/tramos" -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
pedir "$API/api/tramos?ruta=RN9999"
pedir "$API/api/tramos?ruta=RN9998"
echo; echo "\$ curl -s $PANEL/ | grep -o '<title>[^<]*</title>'"
curl -sS -o /tmp/panel.html -w 'HTTP %{http_code}\n' "$PANEL/"; grep -o '<title>[^<]*</title>' /tmp/panel.html
```

Salida (tercera corrida; del alta quedan el código y la ubicación):

```text
la API contestó al intento 1

$ curl http://127.0.0.1:18180/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200

$ curl http://127.0.0.1:18180/api/tramos?ruta=RN9999
[]
HTTP 200

$ curl -i -X POST http://127.0.0.1:18180/api/tramos ...
HTTP/1.1 201 Created
Location: http://127.0.0.1:18180/api/tramos/e761c764-7d60-4634-9aac-5f9cc82d574a
HTTP 201

$ curl http://127.0.0.1:18180/api/tramos?ruta=RN9999
[{"id":"e761c764-7d60-4634-9aac-5f9cc82d574a","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200

$ curl http://127.0.0.1:18180/api/tramos?ruta=RN9998
[]
HTTP 200

$ curl -s http://127.0.0.1:18181/ | grep -o '<title>[^<]*</title>'
HTTP 200
<title>Home</title>
```

La API escribió en la base con su cuenta y la volvió a leer: el sistema levantado de cero hace el alta y la consulta del tramo (E1). Después de `probar.sh`, el paso 5 prueba los permisos de la cuenta: intenta borrar en `Tramos` con la cuenta de la aplicación, `tramos_app`. La clave se lee de la variable del servicio dentro del contenedor (las comillas simples evitan que la terminal la reemplace), y nunca se escribe:

```bash
docker compose --env-file ../../../viales.env exec -T db bash -c 'PGPASSWORD=$TRAMOS_APP_CLAVE psql -X -h 127.0.0.1 -U tramos_app -d tramos -c "DELETE FROM \"Tramos\""'
```

```text
ERROR:  permission denied for table Tramos
[rc=1]
```

Da `permission denied`, porque `30-esquema.sh` le dio sólo `SELECT`, `INSERT` y `UPDATE`.

#### 5. Preguntas guía

- Tu compañero dice: «Le puse `depends_on: [db]` a la API y igual a veces da 500 al principio». ¿Qué le falta, y con qué dos líneas de la salida se lo mostrás?
  *Pista:* parte 2, el segundo bloque, y la tabla de horas del paso 3.
- ¿Cómo sabés que la base está lista y no sólo corriendo? Nombrá la orden, el código de salida que esperás y dónde se ve el resultado sin entrar al contenedor.
  *Pista:* parte 2, el primer bloque; en el paso 4, la salida de `ps` de [T-N6.5.1](#t-n6-5-1).
- Copiás el chequeo del ejemplo de la página de Compose, sin `-h`. ¿Qué riesgo corrés con esta imagen, y cómo lo comprobarías antes de confiar en él?
  *Pista:* parte 2, el tercer bloque, su «qué no es», y la tabla de horas del paso 3.
- En la computadora del organismo, la base tarda 90 s en su primer arranque. ¿Qué clave del `healthcheck` mirás primero, y qué pasa con la API si se agota?
  *Pista:* parte 2, el primer bloque (`retries`, `start_period`).
- `up --wait` terminó con código 0 y el primer `curl` falló con `(56)`. ¿Está roto el sistema? ¿Qué hace `probar.sh` para no confundirse?
  *Pista:* parte 2, el cuarto bloque, y las líneas de espera de `probar.sh`.
- La falla provocada dio 500 durante 14 s, 5 s y 3 s en tres vueltas, y en otra no terminó. ¿Qué te dice eso sobre arreglarlo con un `sleep 20` antes de arrancar la API?
  *Pista:* parte 4, el párrafo que sigue a la tabla de horas.
- ¿Cuándo no aplica? Con la base ya inicializada y un servicio que no depende de ella, como el panel de este paso de la cadena: el panel no tiene `depends_on` porque no la usa.
  *Pista:* el comentario del panel en el `compose.yaml` de [T-N6.5.1](#t-n6-5-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `depends_on: [db]` | `depends_on: { db: { condition: service_healthy } }` |
| La base sin `healthcheck` | `pg_isready -h 127.0.0.1 -U tramos_app -d tramos` con `start_period` y `start_interval` |
| `sleep 20` en el arranque de la API | El chequeo decide cuándo; espera lo que tarde la base, ni más ni menos |
| `up -d` y, enseguida, la demostración | `up -d --wait` y una prueba que espera a que la API conteste |
| «Si da 500, reiniciá la API» | Leer el registro: `Connection refused` dice que la base no atendía |

**Antipatrones.**
- **Probar sólo en la propia computadora, ya caliente.** Con el volumen inicializado, la base arranca rápido y la falla no aparece; aparece la primera vez, en la otra computadora.
- **Un chequeo que pregunta por el lugar equivocado.** Un chequeo que contesta antes de que el servidor definitivo atienda da `healthy` demasiado temprano.
- **Confundir `Healthy` de Compose con «la API atiende».** Sin chequeo propio, ese `Healthy` sólo dice que el contenedor corre.

**Puntos clave.**
- Corriendo no es listo: Compose espera lo segundo sólo con `service_healthy`.
- El chequeo de PostgreSQL es `pg_isready`, por la red, porque el servidor temporal escucha sólo por el socket.
- `up --wait` espera la base sana; la API puede tardar unos segundos más.
- La falla provocada se ve en la primera inicialización, con un volumen vacío.

#### 7. Anexo

**El `healthcheck` y el `depends_on`, comentados.**

| Clave | Pregunta que la completa | En EJ-N6.11 |
| --- | --- | --- |
| `healthcheck.test` | ¿Qué orden, corrida adentro, da 0 sólo cuando el servicio atiende como lo va a usar el que depende? | `["CMD", "pg_isready", "-h", "127.0.0.1", "-U", "tramos_app", "-d", "tramos"]` |
| `interval` | ¿Cada cuánto se chequea, una vez arrancado? | 10 s |
| `timeout` | ¿Cuánto se espera cada chequeo antes de darlo por fallido? | 3 s |
| `retries` | ¿Cuántos fallos seguidos lo vuelven `unhealthy`? | 5 |
| `start_period` | ¿Cuánto puede tardar el primer arranque, con la inicialización? | 60 s |
| `start_interval` | ¿Cada cuánto se chequea durante ese arranque? | 1 s |
| `depends_on.<servicio>.condition` | ¿Qué espera el que depende: que arranque, que esté sano o que termine bien? | `service_healthy` |

`CMD` corre la orden sin intérprete de órdenes; `CMD-SHELL` la corre «using the container's default shell» (referencia de Compose, `healthcheck`), y hace falta si la orden usa variables o tuberías.

**Lista de verificación.**
- [ ] Todo servicio del que otro depende tiene `healthcheck`.
- [ ] El chequeo de la base pregunta por la red (`-h 127.0.0.1`).
- [ ] La dependencia usa `condition: service_healthy`, no la forma corta.
- [ ] `start_period` alcanza para la primera inicialización, medida con el volumen vacío.
- [ ] La falla provocada (`service_started`) se corrió y su registro dice `Connection refused`.
- [ ] Las pruebas después de `up --wait` esperan a que la API conteste.

**Fuentes.** EJ-N6.11, `Integracion/ID-1-Compromiso-Desde-Cero/` (`compose.yaml`, `pruebas/sin-espera.yaml`, `pruebas/probar.sh` y `SALIDA.md`, pasos 3 a 5 y §3). Consultadas el 2026-12-09: [Docker, *Control startup and shutdown order in Compose*](https://docs.docker.com/compose/how-tos/startup-order/); [Docker, referencia de Compose, `depends_on` y `healthcheck`](https://docs.docker.com/reference/compose-file/workload-spec/); [Docker, *Dockerfile reference*, `HEALTHCHECK`](https://docs.docker.com/reference/dockerfile/#healthcheck); [Docker, *docker compose up*](https://docs.docker.com/reference/cli/docker/compose/up/); [PostgreSQL 18, *pg_isready*](https://www.postgresql.org/docs/18/app-pg-isready.html); [docker-library/docs, *postgres*](https://github.com/docker-library/docs/blob/master/postgres/content.md).

<a id="t-n6-5-3"></a>
### T-N6.5.3 Respaldo y restauración

Marca PPS: complementario · Escenarios: E4 · Ejemplos: EJ-N6.12 (AC, construido); EJ-N6.11 (ver la apertura): su servicio `db` y su volumen; EJ-N2.12 (AC, guía 1: ver [T-N2.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-6-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A sacar el volcado de la base desde el servicio de Compose, a comprobar que sirve antes de necesitarlo, a saber qué orden borra los datos y cuál no, y a restaurar sobre el servicio sin pelearse con lo que sus guiones de inicio ya crearon.

**Qué se necesita.** El sistema de [T-N6.5.1](#t-n6-5-1), levantado y con un tramo dado de alta; el volcado y la restauración de [U-N2.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6).

Aquí sólo se suma lo que pone Compose: restaurar sobre el servicio y el volumen de EJ-N6.11; el procedimiento y la prueba en contenedor limpio son de [T-N2.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-6-1), [T-N2.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-6-2) y EJ-N2.12. Lo que suma es concreto: el archivo sale del servicio, una opción de `down` borra el volumen, y la base que vuelve a nacer ya trae las cuentas, porque las crea el servicio. El Plan de Trabajo de la PPS lo pide en dos lugares: «Respaldo y restauración probados en instalación limpia», en el Bloque 1, y, como cierre de la etapa base, «Restauración en contenedor limpio con permisos intactos», cuya evidencia es de EJ-N2.12.

#### 2. Definición

**¿Cómo sé que un respaldo de la base sirve antes de necesitarlo?**

**Respuesta: restaurándolo en una base de prueba y buscando en ella un dato que sé que estaba: un respaldo probado.**

Resuelve el peor momento posible para descubrir que el archivo no sirve: el día que hace falta. En el mismo servicio `db` caben dos bases; la de prueba se crea, se restaura, se mira y se borra, y la de verdad no se toca. Medido en EJ-N6.12: el volcado, en el formato personalizado de `pg_dump` (`-Fc`, el que lee `pg_restore`; [T-N2.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-6-1)), pesa 12.065 bytes, se restaura en `tramos_prueba` con código 0, y la consulta trae `RN99990040`. **Qué no es:** el código 0 de `pg_dump`, que sólo dice que el archivo se escribió. Tampoco es la prueba en un contenedor limpio, sin las cuentas, que es de EJ-N2.12 y muestra lo que el código 0 esconde: sin las cuentas, la restauración con `psql` termina con 0 y deja la base sin un permiso ([T-N2.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-6-2)).

**¿Qué orden de Compose se lleva la base, y cuál la deja?**

**Respuesta: `docker compose down -v` borra el volumen nombrado y con él la base; `down` sin `-v` borra los contenedores y la red, y el volumen queda.**

La referencia lo dice así: por omisión, `down` borra los «Containers for services defined in the Compose file» y las redes del archivo, y `-v` agrega «Remove named volumes declared in the "volumes" section of the Compose file and anonymous volumes attached to containers» (*docker compose down*). Resuelve no perder datos por una letra: medido en EJ-N6.12, `down -v` escribe `Volume guias-id1_datos Removed` y deja 0 volúmenes `guias-id1*`; en EJ-N6.11 (corrida de la guía de instalación), `down` sin `-v` deja `guias-id1_datos`, y el siguiente `up` encuentra el tramo de antes. **Qué no es:** `docker compose stop`, que detiene sin borrar nada. Tampoco es un respaldo: el volumen vive en la misma computadora, y si se borra o se rompe el disco, se va con él.

**Después de un `down -v`, ¿por qué no puedo restaurar el volcado sobre la base que el servicio vuelve a crear, y qué hago en cambio?**

**Respuesta: porque la base nueva no está vacía: la imagen y los guiones de inicio ya crearon las extensiones, las tablas y las zonas; se la recrea vacía, con su dueña, y se restaura en ella.**

Al volver a levantar con el volumen vacío, corren otra vez `10_postgis.sh`, `20-cuentas.sh`, `30-esquema.sh` y `50-datos.sql` ([T-N6.5.1](#t-n6-5-1)). El volcado trae todo eso de nuevo, y `pg_restore --exit-on-error` hace lo que su opción dice: «Exit if an error is encountered while sending SQL commands to the database. The default is to continue and to display a count of errors at the end of the restoration» (*pg_restore*, PostgreSQL 18). Medido en EJ-N6.12: se detiene en el primer objeto repetido, `schema "topology" already exists`, con código 1. La restauración que sirve: se detiene la API, se borra la base (`dropdb`), se crea vacía con su dueña (`createdb -O tramos_duenio`) y se restaura. Aquí está lo que suma Compose a EJ-N2.12: **las cuentas no vienen en el volcado, y no hubo que crearlas a mano**, porque las creó `20-cuentas.sh` al iniciar el servicio; los dueños y los permisos quedaron iguales a los de antes (`diff` sin diferencias). **Qué no es:** restaurar con `--exit-on-error` quitado, que seguiría y contaría errores al final, sin decir si la base quedó entera. `pg_restore` tiene otra vía, `--clean`, que antes de restaurar borra los objetos que va a crear y es «useful for overwriting an existing database» (*pg_restore*); con esta base no se probó, y queda SIN VERIFICAR.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Los tramos y bacheos cargados sobreviven a un error de operación: se vuelven a poner desde el volcado | C3: complementario en el compromiso; en el Bloque 1 el Plan pide el respaldo probado |
| E3, E5, E6 | No aplica: la geometría editada desde QGIS se respalda con la misma base, en los Bloques (E3); la extensión opcional tiene su propia guía | — |
| E4 | En la otra computadora, el procedimiento de la guía de instalación para empezar de cero sin perder lo cargado | C3: en el organismo, cada cuánto y dónde se guarda el volcado es una política que el Plan deja como «procedimiento sin política» |
| E7 | No aplica: no cambia la rutina de ramas | — |

#### 4. Ejemplos concretos

**EJ-N6.12 (AC, construido).**
- **Qué demuestra:** el volcado desde el servicio `db`, con el archivo fuera del contenedor y del repositorio; el respaldo probado en una base de prueba; que `down -v` se lleva la base; la falla de restaurar sobre la base que vuelve a crear el servicio; y la restauración que deja dueños y permisos iguales, con la API consultando y dando de alta con su cuenta.
- **Precondiciones:** el sistema de EJ-N6.11 levantado, con `RN99990040` dado de alta (`bash pruebas/probar.sh 8080 8081`); el archivo de variables de ID-1 y una carpeta para el respaldo, los dos fuera del repositorio.
- **Resultado esperado:** el paso 5 termina con 1 y `schema "topology" already exists`; el paso 7 dice «dueños y permisos: iguales»; el paso 8 trae `RN99990040` y da 201 al alta de `RN99990050`.
- **Dónde:** `Ejemplos/Complementos/Entorno/EJ-N6.12/` del repositorio de guías, con `README.md`, `restaurar.sh` (los pasos, con la orden de cada uno) y `SALIDA.md` (dos corridas del 2026-12-09; se muestra la segunda). Entorno: las de EJ-N6.11.

**Cuidado.** El paso 3 corre `down -v`, que borra la base. Se corre sólo sobre una base de prueba, o después de comprobar el respaldo (paso 2).

La corrida entera, desde la raíz del repositorio, es `bash Ejemplos/Complementos/Entorno/EJ-N6.12/restaurar.sh ../viales.env ../respaldo`. A mano, paso por paso, desde la carpeta de ID-1, con dos nombres cortos para el archivo de variables y la carpeta del respaldo:

```bash
ENVF=../../../viales.env
RESP=../../../respaldo
mkdir -p "$RESP"
```

`pg_dump`, `pg_restore`, `createdb` y `dropdb` son los de la imagen de la base: corren dentro del servicio con `exec -T` (`-T`: sin terminal interactiva, para que el archivo entre y salga por la entrada y la salida estándar).

**Paso 1, el respaldo.** El archivo sale del servicio y queda en la carpeta del respaldo; también se guardan los dueños y los permisos de antes, para compararlos después:

```bash
docker compose --env-file "$ENVF" exec -T db pg_dump -U postgres -Fc tramos > "$RESP/tramos.dump"
ls -l "$RESP/tramos.dump" | awk '{print $5, "bytes"}'
docker compose --env-file "$ENVF" exec -T db psql -X -U postgres -d tramos -c "\dt" -c "\dp" > "$RESP/permisos-antes.txt"
wc -l < "$RESP/permisos-antes.txt"
```

```text
12065 bytes
40
```

(El tamaño del volcado y las líneas de la lista de dueños y permisos; el volcado de esta base, con un tramo, pesa 12 KB.) En esa lista, `tramos_app` tiene `arw` sobre `Tramos` (leer, dar de alta, modificar) y `r` sobre las demás tablas. Dos filas de `permisos-antes.txt`, tal como salieron (el archivo entero está en `SALIDA.md`, §5, paso 1):

```text
 public   | Rutas                 | table    | tramos_duenio=arwdDxtm/tramos_duenio+|                   | 
          |                       |          | tramos_app=r/tramos_duenio           |                   | 
 public   | Tramos                | table    | tramos_duenio=arwdDxtm/tramos_duenio+|                   | 
          |                       |          | tramos_app=arw/tramos_duenio         |                   | 
```

**Paso 2, ¿sirve? Se prueba en una base de prueba del mismo servicio.**

```bash
docker compose --env-file "$ENVF" exec -T db createdb -U postgres -O tramos_duenio tramos_prueba
docker compose --env-file "$ENVF" exec -T db pg_restore -U postgres --exit-on-error -d tramos_prueba < "$RESP/tramos.dump"
docker compose --env-file "$ENVF" exec -T db psql -X -U postgres -d tramos_prueba -c 'SELECT "Codigo", "RutaCodigo" FROM "Tramos" ORDER BY "Codigo"'
docker compose --env-file "$ENVF" exec -T db dropdb -U postgres tramos_prueba
```

```text
   Codigo   | RutaCodigo 
------------+------------
 RN99990040 | RN9999
(1 row)
```

Las cuatro órdenes terminaron con 0. El respaldo sirve; recién ahora se puede arriesgar la base.

**Paso 3, se pierde el volumen.**

```bash
docker compose --env-file "$ENVF" down -v
echo "volúmenes guias-id1*: $(docker volume ls -q --filter name=guias-id1 | wc -l)"
```

```text
 Container guias-id1-panel-1 Removed 
 Container guias-id1-api-1 Removed 
 Container guias-id1-db-1 Removed 
 Volume guias-id1_datos Removed 
 Network guias-id1_default Removed 
volúmenes guias-id1*: 0
```

(Sin las líneas «Stopping» y «Removing» de cada contenedor.)

**Paso 4, el sistema otra vez desde cero.** `up -d --wait`, como en [T-N6.5.1](#t-n6-5-1), y la consulta de la ruta, después de esperar a que la API conteste ([T-N6.5.2](#t-n6-5-2)):

```bash
docker compose --env-file "$ENVF" up -d --wait
for i in $(seq 1 30); do curl -s -o /dev/null http://127.0.0.1:8080/capas && break; sleep 1; done   # esperar a la API, hasta 30 s
curl -s 'http://127.0.0.1:8080/api/tramos?ruta=RN9999'
```

```text
[]
```

La base nueva tiene sus cuentas, su esquema, sus zonas y sus rutas, y no tiene el tramo. Es lo que encuentra quien hace `down -v` sin respaldo. Sin la línea de espera, la consulta puede fallar con `curl: (56)` ([T-N6.5.2](#t-n6-5-2), el cuarto bloque).

**Paso 5, la falla provocada: restaurar encima de la base que crearon los guiones de inicio.**

```bash
docker compose --env-file "$ENVF" exec -T db pg_restore -U postgres --exit-on-error -d tramos < "$RESP/tramos.dump"
```

```text
pg_restore: error: could not execute query: ERROR:  schema "topology" already exists
Command was: CREATE SCHEMA topology;
[rc=1]
```

`[rc=1]` es el código de salida. El esquema `topology` no lo crean los guiones de `db/`: es de PostGIS, del `10_postgis.sh` de la imagen, que corre primero (la lista de tablas de [T-N6.5.1](#t-n6-5-1), paso 4, lo muestra con dueño `postgres`).

**Paso 6, la restauración.**

```bash
docker compose --env-file "$ENVF" stop api
docker compose --env-file "$ENVF" exec -T db dropdb -U postgres tramos
docker compose --env-file "$ENVF" exec -T db createdb -U postgres -O tramos_duenio tramos
docker compose --env-file "$ENVF" exec -T db pg_restore -U postgres --exit-on-error -d tramos < "$RESP/tramos.dump"
docker compose --env-file "$ENVF" start api
```

Las cinco terminaron con 0. La API se detiene antes para que nadie use la base mientras se recrea; qué pasa con `dropdb` y la API encendida no se probó.

**Paso 7, los dueños y los permisos: los de antes.**

```bash
docker compose --env-file "$ENVF" exec -T db psql -X -U postgres -d tramos -c "\dt" -c "\dp" > "$RESP/permisos-despues.txt"
diff "$RESP/permisos-antes.txt" "$RESP/permisos-despues.txt" && echo "dueños y permisos: iguales"
docker compose --env-file "$ENVF" exec -T db psql -X -U postgres -d tramos -c "\du tramos_*"
```

```text
dueños y permisos: iguales
   Role name   | Attributes 
---------------+------------
 tramos_app    | 
 tramos_duenio | 
```

La comparación, no el código de salida, es lo que prueba la restauración (como en EJ-N2.12).

**Paso 8, la API con su cuenta sobre la base restaurada.**

```bash
for i in $(seq 1 30); do curl -s -o /dev/null http://127.0.0.1:8080/capas && break; sleep 1; done   # la API acaba de volver (paso 6)
curl -s 'http://127.0.0.1:8080/api/tramos?ruta=RN9999'
curl -s -o /dev/null -w 'HTTP %{http_code}\n' -X POST http://127.0.0.1:8080/api/tramos -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}'
curl -s 'http://127.0.0.1:8080/api/tramos?ruta=RN9999'
```

```text
[{"id":"e761c764-7d60-4634-9aac-5f9cc82d574a","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 201
[{"id":"e761c764-…","codigo":"RN99990040",…},{"id":"34fe3330-949a-4997-babc-0308dc2196dc","codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":31.500,"progresivaDestinoKm":40.000}]
```

(La última respuesta va recortada con «…».) El tramo de antes volvió con su mismo id, y la cuenta de la aplicación sigue pudiendo dar de alta. En la corrida, el puerto fue 18180. Al terminar la prueba, `docker compose --env-file "$ENVF" down -v` desde la carpeta de ID-1.

**Lo que no muestra.** El respaldo programado y cuánto tiempo se guarda; la copia fuera de la computadora; la restauración en otra computadora; las cuentas de técnico y de consulta, que son de EJ-N2.12.

**EJ-N2.12 (AC, guía 1: ver [T-N2.6.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-6-2)).** Lo que esta sección usa de él: su `sql/datos.sql`, que es el `50-datos.sql` del servicio, y su evidencia de la restauración en un contenedor limpio, que no se repite aquí.

#### 5. Preguntas guía

- ¿Cómo sabés que tu respaldo sirve antes de necesitarlo? Escribí las órdenes y decí qué línea de la salida te convence.
  *Pista:* parte 2, el primer bloque, y el paso 2.
- Un compañero quiere «limpiar» el sistema antes de la demostración y escribe `docker compose down -v`. ¿Qué le preguntás antes de que apriete Enter?
  *Pista:* parte 2, el segundo bloque, y el «Cuidado» de la parte 4.
- Restaurás y `pg_restore` dice `schema "topology" already exists`. ¿Qué pasó antes, y cuál de los dos caminos de la parte 2 está probado?
  *Pista:* parte 2, el tercer bloque, y los pasos 4 y 5.
- En EJ-N2.12 había que crear las cuentas antes de restaurar; en EJ-N6.12 no. ¿Por qué? ¿Qué pasaría si `20-cuentas.sh` cambiara la clave de `tramos_app`?
  *Pista:* parte 2, el tercer bloque, la frase en negrita; para la clave, [T-N6.5.1](#t-n6-5-1), el `20-cuentas.sh` y el `.env.example`.
- ¿Por qué el paso 6 detiene la API antes del `dropdb`?
  *Pista:* el párrafo que sigue a las órdenes del paso 6.
- ¿Cuándo no aplica? Cuando la base sólo tiene lo que crean los guiones de inicio, sin nada cargado: ahí `down -v` y `up` la devuelven igual, y no hay nada que respaldar.
  *Pista:* el paso 4 y su párrafo.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `pg_dump` terminó con 0: «el respaldo está» | Restaurado en `tramos_prueba` y el tramo encontrado |
| El volcado dentro del contenedor o en la carpeta del clon | Fuera del contenedor y del repositorio, por la salida estándar |
| `down -v` para «reiniciar» | `down` para apagar; `-v` sólo con el respaldo probado |
| Restaurar encima de la base recién creada y seguir ante los errores | Recrear la base vacía con su dueña y restaurar con `--exit-on-error` |
| «Restauró sin error» | `diff` de dueños y permisos, y la API consultando con su cuenta |

**Antipatrones.**
- **El respaldo en el mismo volumen.** Se va con el `down -v` que se quería prevenir.
- **Probar la restauración en la base de verdad.** Si el volcado no sirve, ya no hay base.
- **Confiar en el código de salida de la restauración.** Lo que la prueba es la comparación.

**Puntos clave.**
- Un respaldo sirve si se restauró y se encontró lo que tenía que estar.
- `down -v` borra la base; `down` la deja.
- La base que vuelve a nacer no está vacía: se recrea vacía y se restaura en ella.
- Con Compose, las cuentas las crea el servicio; el volcado trae dueños y permisos.

#### 7. Anexo

**El procedimiento de respaldo, comentado.** Es una sección de la guía de instalación ([T-N6.5.4](#t-n6-5-4)) y del manual técnico ([H-2](#h-2)); cada paso, con su pregunta:

| Paso | Pregunta que lo completa | En EJ-N6.12 |
| --- | --- | --- |
| Volcar | ¿Desde qué servicio, con qué formato, y a qué carpeta fuera del repositorio? | `exec -T db pg_dump -Fc` a `$RESP/tramos.dump` |
| Guardar lo de antes | ¿Con qué voy a comparar? | `\dt` y `\dp` a `permisos-antes.txt` |
| Probar | ¿En qué base de prueba, y qué dato busco? | `tramos_prueba`, el tramo `RN99990040` |
| Detener lo que usa la base | ¿Quién escribe en la base mientras la recreo? | la API: `stop api` |
| Recrear | ¿Quién es la dueña de la base vacía? | `createdb -O tramos_duenio` |
| Restaurar | ¿Con qué opción se detiene ante el primer error? | `pg_restore --exit-on-error` |
| Comprobar | ¿Qué comparación prueba que quedó igual? | `diff` de dueños y permisos; la API consulta y da de alta |

La política (cada cuánto, cuántas copias, dónde fuera de la computadora) no es parte del ejemplo: es una decisión del organismo.

**Lista de verificación.**
- [ ] El volcado queda fuera del contenedor y del repositorio.
- [ ] El respaldo se restauró en una base de prueba y se encontró un dato conocido.
- [ ] Nadie corre `down -v` sin el respaldo probado.
- [ ] La API se detiene antes de recrear la base.
- [ ] La base se recrea vacía, con su dueña, antes de restaurar.
- [ ] Dueños y permisos se comparan con los de antes.

**Fuentes.** EJ-N6.12, `Ejemplos/Complementos/Entorno/EJ-N6.12/` (`README.md`, `restaurar.sh` y `SALIDA.md`, pasos 0 a 8); EJ-N6.11, `Integracion/ID-1-Compromiso-Desde-Cero/` (`SALIDA.md`, §7); EJ-N2.12, `Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/`. Consultadas el 2026-12-09: [Docker, *docker compose down*](https://docs.docker.com/reference/cli/docker/compose/down/); [PostgreSQL 18, *pg_restore*](https://www.postgresql.org/docs/18/app-pgrestore.html).

<a id="t-n6-5-4"></a>
### T-N6.5.4 Guía de instalación

Marca PPS: esencial · Escenarios: E4 · Ejemplos: EJ-N6.11 (AC, integración; ver la apertura): su `INSTALACION.md`

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir el documento con el que una persona que no estuvo en el proyecto instala el sistema desde el repositorio, lo comprueba, lo apaga, lo enciende y lo actualiza, y sabe qué no tocar. También, a probar ese documento con otra persona antes de entregarlo.

**Qué se necesita.** El sistema de [T-N6.5.1](#t-n6-5-1) y [T-N6.5.2](#t-n6-5-2), y el procedimiento de respaldo de [T-N6.5.3](#t-n6-5-3).

Todo lo de este capítulo vive en archivos que los practicantes entienden porque los escribieron. Quien instala en el organismo no los escribió, y los practicantes no van a estar al lado. La tarea 9 del Plan de Trabajo de la PPS le asigna al perfil A «instalación, contenedores, respaldo y avisos de terceros», y el compromiso incluye la «documentación». Esta sección muestra la guía de instalación de EJ-N6.11, entera, y cómo se ensaya entre pares, que es la forma de saber que sirve.

#### 2. Definición

**¿Qué necesita leer alguien del organismo para instalar sin los practicantes?**

**Respuesta: una guía de instalación: lo que tiene que haber antes en la computadora, los pasos con su orden exacta, cómo se comprueba que funciona, cómo se apaga, se enciende y se actualiza, qué no hay que hacer y qué hacer si algo falla.**

Resuelve que E4 no dependa de que el autor esté al lado. Cada paso trae la orden tal como se escribe, y cada comprobación, lo que se tiene que ver: en EJ-N6.11, «la base tiene que figurar `healthy`», «el alta del tramo `RN99990040` responde `HTTP 201` la primera vez». La guía le habla a quien instala, no a quien programa: no explica Compose ni el esquema, dice qué escribir y qué mirar. **Qué no es:** la guía de usuario, que en la misma tarea es del perfil B y le habla a quien usa el panel ([H-1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#h-1)). Tampoco es el manual técnico ([H-2](#h-2)), que el Plan describe más amplio: «arquitectura, instalación con contenedores, configuración, preparación y actualización de la base, respaldo y restauración, y conexión de QGIS, en la medida de lo construido»; la guía de instalación es la parte de ese manual que se lee de pie, frente a la computadora. Ni es el `README.md` de la carpeta, que le explica al desarrollador qué hay y cómo se regenera el esquema.

**¿Cómo sé que esa guía funciona sin mí al lado?**

**Respuesta: con un ensayo entre pares: otra persona la sigue, en otra computadora, desde un clon limpio y sin preguntar; quien la escribió sólo mira y anota dónde se trabó.**

Es la metodología que el temario fija para este capítulo, el «Ensayo de E4 entre pares»: «uno clona en una máquina ajena y el otro observa». Resuelve lo que el autor no ve: lo que da por sabido, la orden que corrió una vez y no anotó, la imagen que ya tenía bajada. La prueba de concepto PdC-1 del caso pone la vara: «no se cumple con una imagen o un volumen ya cargados, sino desde un clon limpio» ([integraciones](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones)). **Qué no es:** que el autor siga su propia guía en su propia computadora. Eso es lo que hizo la corrida de EJ-N6.11 (abajo): sirve para comprobar que cada orden existe y hace lo que dice, pero corrió en la computadora donde se construyeron las imágenes, con la imagen de PostGIS ya bajada. El ensayo entre pares, en otra computadora, es el cierre de ID-1 (la etapa I5; ver el estado en la apertura).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Quien instala deja el sistema listo para el alta del tramo y del bacheo, y la sección «Comprobar» prueba el alta del tramo | C3: en el compromiso, la guía cubre la base, la API y el panel; en los Bloques suma QGIS |
| E3, E5, E6 | No aplica: la conexión de QGIS entra en la guía cuando se construya, en los Bloques (E3); la extensión opcional tiene su propia guía | — |
| E4 | Es el documento del escenario: con él, la otra computadora levanta el sistema sin los practicantes | C3: en la demostración, la sigue un compañero; en el organismo, quien administre la computadora, con un entorno de destino que el Plan deja «a confirmar» |
| E7 | No aplica: la guía se revisa en un PR como cualquier archivo; la rutina no cambia | — |

#### 4. Ejemplos concretos

**EJ-N6.11 (AC, integración; ver la apertura).** Aquí, su guía de instalación y la corrida que siguió sus órdenes para instalar, apagar, encender y actualizar (`SALIDA.md` §7).

`Integracion/ID-1-Compromiso-Desde-Cero/INSTALACION.md`, completo:

~~~markdown
# Guía de instalación del sistema de tramos

Para quien instala el sistema desde el repositorio, sin los practicantes al lado. Al terminar quedan corriendo, en un equipo con Linux, tres servicios: la base de datos (PostgreSQL con PostGIS), la API y el panel.

Esta guía no es la guía de usuario (cómo se usa el panel) ni el manual técnico (cómo está hecho el sistema).

## Índice

1. Lo que tiene que haber antes
2. Instalar
3. Comprobar que funciona
4. Apagar, encender y actualizar
5. Lo que no hay que hacer
6. Si algo falla

## 1. Lo que tiene que haber antes

| Qué | Para qué | Cómo se comprueba |
| --- | --- | --- |
| Docker Engine con el complemento Compose. Probado con Engine 29.10.1 y Compose v5.8.1 | correr los tres servicios | `docker version` y `docker compose version` |
| Git | traer el repositorio | `git --version` |
| Salida a internet hacia Docker Hub, `mcr.microsoft.com` y `api.nuget.org` | bajar las imágenes y los paquetes la primera vez | la primera vez, `build` y `up` los bajan; si no hay salida, fallan |
| Los puertos 8080 y 8081 del equipo libres | la API y el panel | `ss -ltn` no los muestra; si están ocupados, se cambian en el archivo de variables (§2, paso 3) |
| Un usuario que pueda usar Docker | correr las órdenes de esta guía | `docker ps` responde sin error |

No hace falta instalar .NET ni PostgreSQL: las imágenes los traen.

## 2. Instalar

Todas las órdenes se escriben en una terminal. Desde el paso 2, en la carpeta `Integracion/ID-1-Compromiso-Desde-Cero` del repositorio, donde deja el paso 1.

**Paso 1. Traer el repositorio.**

```bash
git clone <dirección-del-repositorio> guias
cd guias/Integracion/ID-1-Compromiso-Desde-Cero
```

**Paso 2. Copiar la plantilla de las variables fuera del repositorio.** Las claves no se guardan nunca dentro del clon. La copia va tres carpetas más arriba, al lado de la carpeta `guias`:

```bash
cp .env.example ../../../viales.env
chmod 600 ../../../viales.env
```

**Paso 3. Completar las claves.** El archivo tiene tres claves vacías: `POSTGRES_PASSWORD`, `TRAMOS_DUENIO_CLAVE` y `TRAMOS_APP_CLAVE`. Cada una lleva un valor distinto. Esta orden genera uno al azar:

```bash
head -c 18 /dev/urandom | od -An -tx1 | tr -d ' \n'; echo
```

Se pega cada valor después del `=` de su línea, con un editor de texto. Si los puertos 8080 u 8081 están ocupados, se cambian `API_PUERTO` y `PANEL_PUERTO` en el mismo archivo.

**Paso 4. Comprobar el archivo.** Esta orden no muestra las claves; si falta alguna, dice cuál:

```bash
docker compose --env-file ../../../viales.env config --quiet
```

Si no escribe nada, el archivo está completo.

**Paso 5. Levantar el sistema.**

```bash
docker compose --env-file ../../../viales.env build
docker compose --env-file ../../../viales.env up -d --wait
```

La primera vez, `build` tarda varios minutos: baja las imágenes y compila la API y el panel. Después, `up` crea la base con sus cuentas, sus tablas y las zonas y rutas de ejemplo. `up` termina cuando la base está lista y la API y el panel corren; la API puede tardar unos segundos más en atender. Las siguientes veces la base ya existe y no se vuelve a crear.

## 3. Comprobar que funciona

```bash
docker compose --env-file ../../../viales.env ps
bash pruebas/probar.sh 8080 8081
```

En `ps`, la base tiene que figurar `healthy`, y la API y el panel, `Up`. `probar.sh` consulta la API, da de alta un tramo de ejemplo, lo vuelve a consultar y abre el panel. Lo esperado:

- `/capas` responde `HTTP 200`;
- el alta del tramo `RN99990040` responde `HTTP 201` la primera vez;
- la consulta de la ruta `RN9999` lo trae;
- el panel responde `HTTP 200`.

El panel se abre en un navegador del mismo equipo en `http://127.0.0.1:8081`, y la API, en `http://127.0.0.1:8080`. Los dos se publican sólo en `127.0.0.1`: desde otro equipo no se ven.

## 4. Apagar, encender y actualizar

| Para | Orden | Qué pasa con los datos |
| --- | --- | --- |
| apagar | `docker compose --env-file ../../../viales.env down` | quedan en el volumen `guias-id1_datos`; los contenedores y la red se borran |
| encender | `docker compose --env-file ../../../viales.env up -d --wait` | se usan los del volumen: el registro de la base dice `Skipping initialization` |
| actualizar después de `git pull` | `docker compose --env-file ../../../viales.env build` y después `docker compose --env-file ../../../viales.env up -d --wait` | se usan los del volumen. `build` reconstruye las imágenes de la API y del panel; que `up` recree sus contenedores cuando el código cambió no se probó (SIN VERIFICAR) |

## 5. Lo que no hay que hacer

- **`down -v` borra la base.** La opción `-v` borra el volumen con los datos. Sólo se usa para empezar de cero, y antes se hace un respaldo (el procedimiento está en `Ejemplos/Complementos/Entorno/EJ-N6.12/`).
- **No guardar el archivo de variables dentro del repositorio** ni mandarlo por correo o por chat. Se guarda en un lugar seguro: las cuentas de la base se crean con esas claves la primera vez, y la API usa la suya cada vez que arranca.
- **No cambiar la etiqueta de la imagen de la base** (`postgis/postgis:18-3.7`) sin probar antes la migración de los datos.

## 6. Si algo falla

| Lo que se ve | Qué significa | Qué hacer |
| --- | --- | --- |
| `required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables` (o el nombre de otra clave) | una clave quedó vacía | completarla en `../../../viales.env` (§2, paso 3) |
| un error que nombra el puerto 8080 u 8081 | el puerto está ocupado por otro programa | cambiar `API_PUERTO` o `PANEL_PUERTO` en el archivo de variables y repetir el paso 5 |
| la base no figura `healthy` en `ps` | la base no llegó a estar lista | ver su registro: `docker compose --env-file ../../../viales.env logs db` |
| la API responde `HTTP 500` | la API no llega a la base | ver su registro: `docker compose --env-file ../../../viales.env logs api` |
~~~

Cinco decisiones de esta guía, cada una con su motivo:
- **La copia de las variables va tres carpetas arriba, al lado del clon** (`../../../viales.env`): fuera del repositorio, para que ningún `git add` la alcance, y en un lugar fijo, para que todas las órdenes digan lo mismo. `chmod 600` la deja legible sólo para su dueño.
- **La orden para generar las claves está en la guía.** Quien instala no tiene por qué saber inventar una clave al azar; `head -c 18 /dev/urandom | od -An -tx1 | tr -d ' \n'` escribe 36 caracteres hexadecimales.
- **El paso 4 comprueba el archivo sin mostrar las claves.** `config --quiet` sólo habla si falta algo ([T-N6.5.1](#t-n6-5-1), paso 1).
- **«Si algo falla» copia el texto que se ve sólo donde salió de una corrida:** el mensaje de la clave que falta (paso 1 de la salida) y el `HTTP 500` de la falla provocada (paso 3). El puerto ocupado no se provocó: la fila describe el error sin inventar su texto. Cada fila trae la orden que muestra el registro o el arreglo.
- **La fila de «actualizar» dice lo que no se probó.** Que `up` recree la API y el panel cuando cambió el código queda SIN VERIFICAR en la propia guía, como corresponde.

**La corrida de la guía.** Se siguieron las órdenes de los §2 a §4, en la computadora donde se construyeron las imágenes, con los puertos 18180 y 18181. Las líneas de Compose que repiten «Creating», «Stopping», «Removing» y «Waiting» se omiten; de `probar.sh` quedan los códigos.

```text
### A. instalar: build y up --wait; las pruebas
$ docker compose --env-file ../../../viales.env build
 Image tramos-api:0.1.0 Built 
 Image tramos-panel:0.1.0 Built 
$ docker compose --env-file ../../../viales.env up -d --wait
[rc=0]
$ docker compose --env-file ../../../viales.env ps
SERVICE   STATUS
api       Up Less than a second
db        Up 5 seconds (healthy)
panel     Up 5 seconds
$ bash pruebas/probar.sh 18180 18181
la API contestó al intento 1
HTTP 200
HTTP 200
HTTP/1.1 201 Created
HTTP 201
HTTP 200
HTTP 200
HTTP 200

### B. apagar: down, sin -v
$ docker compose --env-file ../../../viales.env down
 Container guias-id1-panel-1 Removed 
 Container guias-id1-api-1 Removed 
 Container guias-id1-db-1 Removed 
 Network guias-id1_default Removed 
$ docker volume ls --filter name=guias-id1
guias-id1_datos

### C. encender: up --wait, con el volumen de antes
$ docker compose --env-file ../../../viales.env up -d --wait
[rc=0]
$ docker compose --env-file ../../../viales.env logs db | grep -E 'initdb.d|Skipping initialization'
PostgreSQL Database directory appears to contain a database; Skipping initialization
$ curl -s 'http://127.0.0.1:18180/api/tramos?ruta=RN9999'
[{"id":"2ffe002c-a902-47dc-b380-893dae1286f7","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]

### D. actualizar: build y up --wait otra vez
$ docker compose --env-file ../../../viales.env build
 Image tramos-api:0.1.0 Built 
 Image tramos-panel:0.1.0 Built 
$ docker compose --env-file ../../../viales.env up -d --wait
 Container guias-id1-panel-1 Running 
 Container guias-id1-db-1 Running 
 Container guias-id1-api-1 Running 
[rc=0]
$ curl -s 'http://127.0.0.1:18180/api/tramos?ruta=RN9999'
[{"id":"2ffe002c-a902-47dc-b380-893dae1286f7","codigo":"RN99990040",…}]
```

(La última respuesta, recortada con «…», es igual a la de C.)

Lo que prueba: `down` sin `-v` deja el volumen; al encender, la base no se vuelve a crear (`Skipping initialization`) y el tramo sigue; sin cambios en el código, `up` deja los tres contenedores como estaban (`Running`). Lo que no prueba: la otra computadora, ni que `up` recree los contenedores cuando el código cambió; la referencia de Compose dice que, si la configuración o la imagen de un servicio cambiaron, `up` «picks up the changes by stopping and recreating the containers» (*docker compose up*), pero con este sistema no se corrió.

**El ensayo entre pares, paso por paso** (criterio de esta guía, sobre la metodología del temario):
1. Quien ensaya usa una computadora donde nunca se levantó el sistema, con Docker Engine y Compose, y sin las imágenes `tramos-*` ni `postgis/postgis:18-3.7` bajadas (`docker image ls` no las muestra).
2. Recibe sólo la dirección del repositorio y la guía. Quien la escribió no habla: anota.
3. Cada vez que quien ensaya duda, pregunta o escribe algo que la guía no dice, se anota con el número del paso.
4. Al terminar, la sección «Comprobar que funciona» tiene que dar lo esperado sin ayuda; después, apagar y encender, y el tramo sigue.
5. Cada anotación se vuelve un cambio de la guía, en un PR, y el ensayo se repite si el cambio fue grande.

#### 5. Preguntas guía

- ¿Qué necesita leer alguien del organismo para instalar sin vos al lado? Recorré `INSTALACION.md` y señalá, para cada sección, la pregunta de quien instala que responde.
  *Pista:* parte 2, la respuesta del primer bloque, y la tabla de la parte 7.
- Organizá el ensayo de E4 con un compañero: ¿qué tiene que tener y qué no tiene que tener su computadora, qué hacés vos mientras él sigue la guía, y qué hacés con lo que anotaste?
  *Pista:* parte 2, el segundo bloque, y parte 4, «El ensayo entre pares, paso por paso».
- La corrida de esta guía dio todo bien. ¿Por qué todavía no alcanza para decir que la guía sirve en el organismo?
  *Pista:* parte 2, el «qué no es» del segundo bloque, y lo que no prueba la corrida de la parte 4.
- ¿Qué separa la guía de instalación del manual técnico y de la guía de usuario, y quién de los tres perfiles escribe cada una?
  *Pista:* parte 2, el «qué no es» del primer bloque, y la ficha [H-2](#h-2).
- La persona que instala ve `HTTP 500` en las pruebas. ¿Qué dice la guía que haga, y qué texto del registro le dice si la base no estaba lista?
  *Pista:* `INSTALACION.md` §6, y el registro de la API en el paso 3 de [T-N6.5.2](#t-n6-5-2).
- ¿Por qué la guía dice «Sólo se usa para empezar de cero, y antes se hace un respaldo» junto a `down -v`?
  *Pista:* `INSTALACION.md` §5, y [T-N6.5.3](#t-n6-5-3), el segundo bloque.
- ¿Cuándo no aplica? Para quien desarrolla el sistema en su computadora: a esa persona le sirve el `README.md` de la carpeta, con el esquema y las pruebas.
  *Pista:* parte 2, el «qué no es» del primer bloque.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Levantar los contenedores» | `docker compose --env-file ../../../viales.env up -d --wait`, tal cual |
| «Configurar las claves» | Qué archivo, dónde va, qué tres claves, con qué orden se generan y cómo se comprueba sin mostrarlas |
| «Comprobar que funcione» | Qué orden, qué código se espera y qué tiene que decir `ps` |
| Sin sección de errores | «Lo que se ve», «qué significa» y «qué hacer», con el texto real |
| Probada sólo por su autor, en su computadora | Ensayada por otra persona en otra computadora, desde un clon limpio |

**Antipatrones.**
- **El paso implícito.** «Ya tenés Docker», «ya bajaste la imagen»: lo que el autor tiene y el lector no.
- **Las claves en la guía.** Ni siquiera de ejemplo: la guía dice cómo generarlas.
- **Lo no probado contado como probado.** Si una fila no se corrió, la guía lo dice.
- **Una guía que explica.** Quien instala necesita qué escribir y qué ver; el porqué va en el manual técnico.

**Puntos clave.**
- La guía de instalación le habla a quien instala, con órdenes exactas y resultados esperados.
- Trae qué tiene que haber antes, cómo se comprueba, cómo se apaga, enciende y actualiza, qué no hacer y qué hacer si falla.
- Se prueba con un ensayo entre pares en otra computadora, desde un clon limpio.
- Es una parte del manual técnico, no todo el manual.

#### 7. Anexo

**La guía de instalación, comentada.** No hay plantilla aparte en el repositorio: el archivo de EJ-N6.11 es el modelo. Cada sección, con la pregunta que la completa:

| Sección | Pregunta que la completa | En `INSTALACION.md` |
| --- | --- | --- |
| Para quién y qué queda | ¿Quién la lee, y qué tiene funcionando al terminar? | la introducción: tres servicios en un equipo con Linux |
| Lo que tiene que haber antes | ¿Qué programas, versiones, accesos y puertos, y cómo se comprueba cada uno? | §1: Docker Engine y Compose con versión, Git, salida a internet, puertos, usuario |
| Instalar | ¿Qué órdenes, en qué carpeta y en qué orden, y dónde van las claves? | §2: pasos 1 a 5 |
| Comprobar que funciona | ¿Qué orden prueba E4, y qué tiene que verse? | §3: `ps` y `probar.sh`, con lo esperado |
| Apagar, encender, actualizar | ¿Qué pasa con los datos en cada caso? | §4: la tabla |
| Lo que no hay que hacer | ¿Qué orden destruye datos o expone claves? | §5: `down -v`, el archivo de variables, la etiqueta de la base |
| Si algo falla | ¿Qué se ve, qué significa y qué se hace? | §6: la tabla con los mensajes reales |
| Respaldo | ¿Cómo se guarda y se prueba un respaldo antes de empezar de cero? | §5 remite a EJ-N6.12; en el manual técnico, el procedimiento de [T-N6.5.3](#t-n6-5-3) |
| Avisos de terceros | ¿Qué componentes de terceros se instalan, y con qué licencia? | `THIRD-PARTY-NOTICES.md`, al lado ([T-N6.5.1](#t-n6-5-1)) |

**Lista de verificación.**
- [ ] Cada paso trae su orden exacta y la carpeta donde se escribe.
- [ ] Cada requisito previo dice cómo se comprueba.
- [ ] Ninguna clave está escrita en la guía; la guía dice cómo generarlas.
- [ ] La comprobación dice qué se tiene que ver, no sólo qué correr.
- [ ] Apagar, encender y actualizar dicen qué pasa con los datos.
- [ ] `down -v` está en «lo que no hay que hacer», con el respaldo antes.
- [ ] Los mensajes de «Si algo falla» están copiados de corridas; el error que no se provocó se describe, sin inventar su texto.
- [ ] Lo que no se probó dice SIN VERIFICAR.
- [ ] Otra persona la siguió en otra computadora, desde un clon limpio.

**Fuentes.** EJ-N6.11, `Integracion/ID-1-Compromiso-Desde-Cero/` (`INSTALACION.md`, `README.md` y `SALIDA.md`, §7). Consultada el 2026-12-09: [Docker, *docker compose up*](https://docs.docker.com/reference/cli/docker/compose/up/).

<a id="h-2"></a>
### H-2 El manual técnico: entregable de la tarea 9 (ficha de hueco)

Marca PPS: esencial · Escenarios: E4 · Incremento: I5

Esta ficha cierra el capítulo. No es un tema ni una unidad, y no se estudia como los demás: marca un entregable que la práctica profesional supervisada pide y que estas guías todavía no enseñan a producir. I5 es la etapa del caso que cierra el compromiso con la demostración en otra computadora ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Qué falta.** El manual técnico del sistema del caso. El Plan de Trabajo de la PPS lo pide en la tarea 9, «Documentación técnica y de usuario»: «Redactar el manual técnico: arquitectura, instalación con contenedores, configuración, preparación y actualización de la base, respaldo y restauración, y conexión de QGIS, en la medida de lo construido», y lo lista entre los entregables, revisados por los dos tutores. A CONSTRUIR.

**Qué no es.** No es la guía de instalación ([T-N6.5.4](#t-n6-5-4)), que es una de sus partes, ni la guía de usuario por nivel ([H-1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#h-1)), que le habla a quien usa el panel.

**Qué hay que saber antes.**
- [U-N6.5](#u-n6-5), con [T-N6.5.4](#t-n6-5-4): la guía de instalación, que el manual incorpora.
- [T-N6.5.3](#t-n6-5-3): el procedimiento de respaldo y restauración.
- [T-N6.4.2](#t-n6-4-2) y [T-N6.5.1](#t-n6-5-1): la configuración por variables y el archivo de variables.
- [U-N1.7](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7) (guía 1, «Escalera, ADR y dependencias»), sobre todo [T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2): los registros de decisión de arquitectura (ADR), de donde sale la sección de arquitectura.

**Qué deja cuando se construya.** Un documento para quien instala y mantiene el sistema: la arquitectura en una página, con remisión a los registros de decisión; la instalación, que es la guía de [T-N6.5.4](#t-n6-5-4); la configuración (cada variable del `.env.example` y qué cambia); la preparación y la actualización de la base (los guiones de inicio y las migraciones); el respaldo y la restauración (el procedimiento de EJ-N6.12); y, cuando entre el Bloque 1, la conexión de QGIS. Por criterio de esta guía, su lugar es `Integracion/ID-1-Compromiso-Desde-Cero/`, junto a `INSTALACION.md`; el nombre del archivo lo fija esa integración. En la PPS, la parte de instalación, contenedores y respaldo es del perfil A ([actores](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), y quien sigue después de las horas del compromiso lo actualiza con lo que sume la ampliación.

<a id="u-n6-6"></a>
## U-N6.6 Integración continua

Marca PPS: opcional (condicionado: CI si se provee); sube a complementario si el organismo la provee

**Qué es.** Hasta aquí, las pruebas de la guía 2 corren cuando alguien se acuerda de correrlas: con la base en su contenedor, las órdenes justas y el tiempo de mirar el resultado. Un cambio que parece inocente puede entrar a `main` sin que nadie lo haya probado. Este capítulo pone esas pruebas en un guion con pasos fijos (restaurar, compilar, probar contra una base nueva), cuyo código de salida dice verde o rojo, y en un archivo que le pide a una máquina de GitHub que corra ese guion en cada PR (pull request, el pedido de integrar una rama, [T-N6.1.2](#t-n6-1-2)). El Plan de Trabajo de la PPS (la práctica profesional supervisada) lo pone entre los resultados del esqueleto «CI si se provee», y deja el entorno de CI «a confirmar», con «pruebas locales» mientras tanto: por eso el mismo guion corre en tu equipo y en GitHub.

**Para quién.** El practicante que integra cambios a la rama común con la rutina de ramas y revisión (E7, del problema a las tareas del equipo; [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), y en primer lugar el perfil A del Plan, el referente de contenedores y base, que es quien arma el guion y el workflow. También el lector de la guía 7 que llega por la compuerta de la app ([U-N13.7](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7)). El alcance es el del compromiso, las 60 horas mínimas de la práctica (contexto C3), donde la CI es opcional. El método (contexto C1: desarrollo tradicional, línea B, o SDD, línea C) no cambia el capítulo; en C se puede sumar al mismo workflow la verificación del contrato de la API ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Leer y modificar un workflow que compila y prueba en cada PR, y el guion que lo hace correr igual en tu equipo; provocar un rojo con un cambio que compila y ver qué prueba lo detecta. Se comprueba reproduciendo las dos corridas de EJ-N6.15, la verde y la roja, y con la evaluación que pide el temario para esta unidad, «PR en rojo antes del merge», que se hace en GitHub cuando el repositorio de guías se publique. Ejercita el punto 4 de la definición de terminado del Plan: «revisada (…), integrada, y el sistema levanta desde cero».

**Qué hay que saber antes.**
- [U-N6.1](#u-n6-1) (este complemento, «Git y ramas cortas»), con [T-N6.1.2](#t-n6-1-2): la rama corta y el PR revisado.
- [U-N6.5](#u-n6-5) (este complemento, «El sistema desde cero con Compose»): `up -d --wait`, `run --rm`, `down -v` y el archivo de variables fuera del repositorio.
- [U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4) (guía 2, «Integración contra PostGIS real»): las pruebas de EJ-N5.8, que son las que corre la CI de este capítulo. Qué suites corren en cada integración y cómo se separan es de [U-N5.8](../02-Pruebas/Pruebas.md#u-n5-8), que se lee después: «la guía 2 decide qué corre; esta guía, dónde está escrito y cuándo corre».
- Leer un guion corto de `bash` (variables, funciones, `$?`, `trap`): se da por sabido; ninguna unidad del temario lo enseña.

**Ejemplo base: EJ-N6.15, la integración continua de las pruebas con base.** Atraviesa el capítulo: [T-N6.6.1](#t-n6-6-1) usa su guion `ci.sh` y sus dos corridas, la verde y la roja; [T-N6.6.2](#t-n6-6-2), su workflow `ci.yml`.
- **Estado:** AC, construido y corrido en el equipo el 2026-12-09: un verde y un rojo provocado. La corrida en GitHub (la pestaña Actions y el PR en rojo y en verde) se captura con la publicación del repositorio de guías.
- **Qué demuestra:** que la CI es un guion de pasos fijos que una máquina corre sola, y cuyo código de salida decide verde o rojo; que esos pasos son los mismos en tu equipo y en GitHub (`ci.yml` llama a `ci.sh`); y que un cambio que compila sin avisos queda en rojo cuando rompe lo que la base exige.
- **Precondiciones:** Docker con Compose; no hace falta .NET en el equipo, porque compila y prueba el contenedor del SDK. Acceso a Docker Hub, a mcr.microsoft.com y a nuget.org la primera vez; unos 4 GB de memoria libres. Las pruebas son las de EJ-N5.8 sobre el código de EJ-N3.15, tomadas por su ruta en el repositorio, sin copiarlas.
- **Resultado esperado:** sin cambios, `CI: VERDE` y código 0; con la falla provocada, `CI: ROJO en el paso 4 (pruebas)` y código 4. Al final no queda ningún contenedor ni volumen del proyecto `guias-ci`.
- **Dónde:** `Ejemplos/Complementos/Entorno/EJ-N6.15/` del repositorio de guías, con `README.md`, `ci.sh`, `ci.yml` y `SALIDA.md`; lo que se prueba está en la revisión `00047e9`.
- **Entorno de las salidas de este capítulo:** Docker Engine 29.10.1 y Docker Compose v5.8.1; `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (el mismo de EJ-N6.11), con PostgreSQL 18.7 y PostGIS 3.7.0; `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`. Desde aquí se dice «las de EJ-N6.15».

```mermaid
flowchart LR
  PR["PR o push a main<br/>que toca lo que se prueba"] --> W["ci.yml<br/>(.github/workflows/)"]
  W --> R["runner ubuntu-latest<br/>máquina nueva"]
  R --> S["ci.sh"]
  YO["tu equipo:<br/>bash …/ci.sh"] --> S
  S --> P0["0 versiones"] --> P1["1 base nueva<br/>up -d --wait db"] --> P2["2 restore"] --> P3["3 build"] --> P4["4 test"]
  P4 --> X{"código de salida"}
  X -->|"0"| V["verde"]
  X -->|"otro"| RO["rojo"]
  S -. "siempre, al salir" .-> P5["5 down -v"]
```

**Temas.** [T-N6.6.1 Qué es CI](#t-n6-6-1) · [T-N6.6.2 Anatomía de un workflow](#t-n6-6-2)

<a id="t-n6-6-1"></a>
### T-N6.6.1 Qué es CI

Marca PPS: opcional (condicionado: CI si se provee) · Escenarios: E7, E4 · Ejemplos: EJ-N6.15 (AC, construido: verde y rojo en el equipo; la corrida en GitHub, con la publicación; ver la apertura); `docs-guard.yml` de Lab-Documentos (E, contraste: la compuerta de un repositorio de documentos, no la CI del sistema)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es la integración continua, qué la distingue de «tener pruebas» o de «tener un servidor que compila», y cómo decide una máquina, sin que nadie mire, si un cambio queda en verde o en rojo. También, a correr en tu equipo, antes de abrir el PR, exactamente lo que va a correr la máquina.

**Qué se necesita.** Las pruebas de EJ-N5.8 ([U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4)) y el sistema desde cero de [U-N6.5](#u-n6-5).

La integración continua (CI, por *continuous integration*) es una práctica de equipo, no una herramienta: integrar seguido a la línea común y que cada integración la verifique una construcción automática con pruebas. Lo automático, en el fondo, es un guion: una lista de pasos que termina con un número, 0 si todo salió bien y otro si algo falló. Esta sección arma ese guion para las pruebas con base de la guía 2, `ci.sh`, lo corre en verde y lo pone en rojo con un cambio que compila. Dónde se escribe que una máquina de GitHub lo corra en cada PR es de [T-N6.6.2](#t-n6-6-2).

#### 2. Definición

**¿Quién comprueba cada cambio sin depender de que alguien corra las pruebas?**

**Respuesta: la integración continua: cada integrante integra su trabajo a la línea principal seguido, al menos a diario, y cada integración se verifica con una construcción automatizada que incluye pruebas.**

Martin Fowler, en su artículo de referencia, lo dice así: «Continuous Integration is a software development practice where each member of a team merges their changes into a codebase together with their colleagues changes at least daily», y «Each of these integrations is verified by an automated build (including test) to detect integration errors» (*Continuous Integration*). La guía de GitHub Actions de Lab-Documentos la parte en tres, «y las tres son necesarias»: integrar seguido, construir automáticamente «desde cero, en un entorno reproducible, con un solo comando», y probar en esa construcción, porque «una compilación exitosa no dice nada sobre el comportamiento» (`GitHub-Action-Guide.md:L105-L116`). Resuelve que verificar no dependa de la memoria ni de la computadora de nadie. **Qué no es:** entrega ni despliegue continuo (CD), que es lo que sigue después: «Continuous Delivery is the rest of the deployment pipeline heading to a production release» (*Continuous Integration*). En el compromiso nada se despliega solo. Tampoco es «tener un servidor de builds» ni «tener pruebas»: «un repositorio con mil pruebas que nadie corre automáticamente no tiene CI» (`GitHub-Action-Guide.md:L118-L121`). Y no es cualquier control automático en un PR: `docs-guard.yml` de Lab-Documentos corre en cada PR del propio repositorio, pero verifica enlaces, esquemas y diagramas de documentos; no construye ni prueba ningún sistema (parte 4).

**¿Qué decide, sin que nadie lea el registro, si el cambio queda en verde o en rojo?**

**Respuesta: el código de salida del guion: 0 es verde; cualquier otro número es rojo.**

El código de salida es el número que deja un programa al terminar; en `bash` se lee con `$?`. `ci.sh` corre sus pasos en orden y sale con el código del primero que falla. Los pasos 2 a 4 dicen el suyo (2, restaurar; 3, compilar; 4, probar); los pasos 0 y 1 salen con el código que devolvió Docker; y si el guion no encuentra la carpeta de las pruebas sale con 66, un número propio que no se confunde con el de ningún paso (en `sysexits.h`, el de la entrada que falta). El número dice verde o rojo; qué paso falló lo dice el último encabezado `==>` de la salida y, desde el paso 1, la línea `CI: ROJO en el paso …`. Resuelve que el veredicto no dependa de que alguien interprete cientos de líneas: medido en EJ-N6.15, la corrida sin cambios termina con `CI: VERDE` y `0`, y la que tiene la falla provocada, con `CI: ROJO en el paso 4 (pruebas)` y `4`. **Qué no es:** «compiló». En la corrida roja el paso 3 dice `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`, y el cambio igual rompe el alta del tramo: lo detecta el paso 4, contra la base. Tampoco es un guion que sigue de largo cuando un paso falla: si el paso 3 fallara y el 4 no corriera, el último número sería el de otra cosa. Por eso `ci.sh` sale en cuanto un paso falla (`|| { …; exit 3; }`), y dentro del contenedor corre con `sh -e`, que corta ante el primer error.

**¿Cómo sé, antes de abrir el PR, lo que va a decir la máquina de mi cambio?**

**Respuesta: corriendo en tu equipo el mismo guion que corre la máquina; el workflow no repite los pasos, llama al guion.**

`ci.yml` tiene un solo paso propio, que es `bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh` ([T-N6.6.2](#t-n6-6-2)). El contraste de esta sección hace lo mismo con otra herramienta: su encabezado dice «Su equivalente local, con los mismos pasos en el mismo orden: scripts/ci-local.sh» (`docs-guard.yml:L16`), y cada paso de verificación del workflow es una llamada a ese guion. Resuelve dos cosas: el practicante ve el rojo antes que el revisor, y lo que el Plan pide mientras el organismo no provea CI, las «pruebas locales», es el mismo guion, sin una segunda versión. **Qué no es:** copiar los pasos al YAML del workflow y tener, además, un `README` con «para probar en tu equipo, corré…». Son dos listas que se separan con el primer cambio, y entonces el verde de tu equipo deja de predecir el de GitHub (criterio de esta guía). Tampoco es correr `dotnet test` contra la base que tenés levantada desde hace una semana: la máquina empieza de cero, y `ci.sh` también (paso 1, base nueva; paso 5, `down -v`).

**¿Qué impide integrar un cambio que dejó la verificación en rojo?**

**Respuesta: la protección de la rama `main`, con la verificación de la CI como requisito obligatorio para integrar.**

La CI sola informa; la protección es la que bloquea. La guía práctica de GitHub flow de Lab-Documentos la configura antes de empezar, en *Settings → Branches*: «Require a pull request before merging», «Require status checks to pass» con un check obligatorio, y «Do not allow bypassing», «incluidos administradores» (`Guia-Practica-GitHubFlow.md:L298-L301`); y señala que la diferencia «entre "el pipeline informa" y "el pipeline bloquea"» es la de su escenario 03 (`L313-L314`), el de un PR que rompe una prueba de otra pantalla: «Que el rojo aparece antes del merge, no después» (`L622`). Un check es el resultado que la corrida deja pegado al PR. Resuelve la evaluación de esta unidad, el «PR en rojo antes del merge». **Qué no es:** la revisión humana. El revisor lee el cambio; la CI lo construye y lo prueba contra la base. En EJ-N6.15, el cambio provocado es una línea comentada con una explicación razonable; un revisor puede aprobarlo, y siete pruebas no. El check que se exige tiene que correr en todo PR: con un filtro de rutas, ver [T-N6.6.2](#t-n6-6-2), parte 2. En el repositorio de guías, la protección y el check se configuran con la publicación: hasta entonces, su efecto sobre un PR real queda SIN VERIFICAR. La comprobación que exige un ruleset de la rama, y cómo se configura, está en [T-N14.6.4](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-4) (guía 8).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Cada PR de la rutina de ramas trae su verificación: el revisor recibe el cambio ya construido y probado | C1: en la línea C, el mismo guion puede sumar la verificación del contrato de la API ([T-N8.4.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1), opcional); el resto es igual. C3: en el compromiso, la CI es opcional y condicionada; sin ella, rige `ci.sh` en el equipo antes de cada PR |
| E4 | Cada corrida es una pequeña demostración desde cero: base nueva, compilación y pruebas sin pasos a mano, y todo abajo al terminar | C3: la demostración en otra computadora sigue siendo la de [U-N6.5](#u-n6-5); la CI no la reemplaza |
| E1, E2 | Lo que la CI protege: el alta del tramo y la del bacheo, con su fecha y su autor, probados contra la base | — |
| E3, E5, E6 | No aplica: la edición desde QGIS es de los Bloques 1 y 2, y la captura sin conexión y la revisión en oficina, de la extensión opcional; sus pruebas, si las hay, se suman al mismo guion cuando existan | — |

#### 4. Ejemplos concretos

**EJ-N6.15 (ver la apertura).** Aquí, el guion y sus dos corridas: las secciones 1 y 2 de su `SALIDA.md`. Las órdenes se corren desde la raíz del repositorio de guías.

`ci.sh`, completo:

```bash
#!/usr/bin/env bash
# EJ-N6.15 · ci.sh — los pasos de la integración continua, los mismos en tu equipo y en GitHub Actions (ci.yml).
#
# Qué hace, en orden:
#   0. muestra las versiones de Docker y de Compose;
#   1. levanta una base nueva: PostgreSQL con PostGIS, con cuentas, esquema y datos (el Compose de EJ-N5.8);
#   2. restaura los paquetes  (dotnet restore);
#   3. compila                (dotnet build --no-restore);
#   4. corre las pruebas      (dotnet test --no-build), con la cuenta de la aplicación, contra esa base;
#   5. baja todo, también el volumen (down -v), salga bien o mal.
# Los pasos 2 a 4 corren en el contenedor del SDK (mcr.microsoft.com/dotnet/sdk:10.0.403): no hace falta .NET en el equipo,
# sólo Docker con Compose.
#
# Termina con 0 si todo salió en verde y con otro número si algún paso falló: eso es lo que la CI mira para poner el
# cambio en verde o en rojo.
#
# Uso, desde cualquier carpeta:   bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
#
# Las claves de la base son de un solo uso: se generan al empezar, en un archivo temporal FUERA del repositorio, y se
# borran al terminar. No se imprimen. La base no se publica en el equipo (sin «ports»).
#
# Variables opcionales:
#   COMPOSE_PROJECT_NAME  nombre del proyecto de Compose (por defecto, guias-ci).
#   COMPOSE_FILE          archivos de Compose separados por «:», relativos a la carpeta de EJ-N5.8 (por defecto,
#                         compose.yaml). Sirve para sumar un archivo propio, por ejemplo con límites de CPU y memoria.
set -uo pipefail

AQUI=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
RAIZ=$(cd "$AQUI/../../../.." && pwd)
PRUEBAS="$RAIZ/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App"
SOLUCION=EJ-N5.8-PostGIS-Cuenta-App.slnx
ARTEFACTOS=/tmp/artefactos   # dentro del contenedor: bin/ y obj/ no tocan el repositorio, que se monta en sólo lectura

export COMPOSE_PROJECT_NAME=${COMPOSE_PROJECT_NAME:-guias-ci}
export COMPOSE_FILE=${COMPOSE_FILE:-compose.yaml}

paso() { printf '\n==> %s\n' "$*"; }

# Claves de un solo uso, en un archivo que sólo puede leer quien corre el guion.
clave() { head -c 16 /dev/urandom | od -An -tx1 | tr -d ' \n'; }
VARIABLES=$(umask 077; mktemp "${RUNNER_TEMP:-${TMPDIR:-/tmp}}/ci-variables.XXXXXX")
{
  echo "POSTGRES_PASSWORD=$(clave)"
  echo "TRAMOS_DUENIO_CLAVE=$(clave)"
  echo "TRAMOS_APP_CLAVE=$(clave)"
  echo "PRUEBAS_USUARIO=$(id -u):$(id -g)"
} > "$VARIABLES"

dc() { docker compose --env-file "$VARIABLES" "$@"; }

abajo() {
  paso "5. Bajar todo, también el volumen"
  dc down -v --remove-orphans
  rm -f "$VARIABLES"
}

cd "$PRUEBAS" || { echo "ci.sh: no encuentro $PRUEBAS" >&2; rm -f "$VARIABLES"; exit 66; }   # 66: falta la entrada (sysexits.h)
trap abajo EXIT

paso "0. Versiones"
docker version --format 'Docker Engine {{.Server.Version}}' || exit $?
docker compose version || exit $?

paso "1. Base nueva: PostgreSQL con PostGIS, cuentas, esquema y datos"
dc up -d --wait db
rc=$?
if [ $rc -ne 0 ]; then
  dc logs --no-color --tail 40 db
  echo "CI: ROJO en el paso 1 (la base no quedó lista), código $rc"
  exit $rc
fi

# Los pasos 2 a 4 van en un solo contenedor del SDK, para que la compilación del paso 3 llegue al paso 4.
# El contenedor sale con el código del primer paso que falle (set -e) y dice cuál fue.
dc run --rm -T pruebas sh -ec "
  echo; echo '==> 2. Restaurar los paquetes'
  dotnet restore $SOLUCION -p:ArtifactsPath=$ARTEFACTOS || { echo 'CI: ROJO en el paso 2 (restaurar)'; exit 2; }
  echo; echo '==> 3. Compilar'
  dotnet build $SOLUCION --no-restore -p:ArtifactsPath=$ARTEFACTOS || { echo 'CI: ROJO en el paso 3 (compilar)'; exit 3; }
  echo; echo '==> 4. Correr las pruebas contra la base'
  dotnet test $SOLUCION --no-build -p:ArtifactsPath=$ARTEFACTOS --logger 'console;verbosity=normal' \
    || { echo 'CI: ROJO en el paso 4 (pruebas)'; exit 4; }
"
rc=$?
[ $rc -eq 0 ] && echo "CI: VERDE"
exit $rc
```

El guion no trae su propia base: usa el `compose.yaml` de EJ-N5.8 por su ruta (`Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/`), con su servicio `db` y su servicio `pruebas`, el contenedor del SDK con el repositorio montado en sólo lectura ([T-N5.4.3](../02-Pruebas/Pruebas.md#t-n5-4-3)). Lo que suma es el orden, el número de cada paso, las claves de un solo uso y el `trap abajo EXIT`, que baja todo salga como salga.

**La corrida verde.** Sin cambios:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
echo $?
```

El final de la salida (la completa, en `SALIDA.md` §1):

```text
Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 2.4533 Seconds
CI: VERDE

==> 5. Bajar todo, también el volumen
 …
 Volume guias-ci_datos Removed 
 Network guias-ci_default Removed 
0
```

Las 10 pruebas en verde son las de EJ-N5.8; la variante opcional con Testcontainers queda `Skipped`, como en EJ-N5.8. Restaurar, compilar y probar tardaron menos de un minuto con la imagen del SDK ya bajada; cuánto tarda depende de la carga del equipo.

**La falla provocada.** En una rama, alguien convencido de que «el alta ya la firma la base» comenta la línea 42 del interceptor del autor de EJ-N3.15 ([T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1)). Para reproducirlo, desde la raíz del repositorio de guías, en una rama de prueba:

```bash
git switch -c prueba/rojo
```

y en el editor se cambia la línea 42 de `AutorInterceptor.cs` como muestra el `diff`:

```diff
--- Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs
+++ Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs
@@ -39,7 +39,8 @@
         {
             if (entrada.State == EntityState.Added)
             {
-                entrada.Property(ColumnasDeTrazabilidad.AutorDelAlta).CurrentValue = _autor.NombreDeCuenta;
+                // el alta ya la firma la base: no hace falta anotarla
+                // entrada.Property(ColumnasDeTrazabilidad.AutorDelAlta).CurrentValue = _autor.NombreDeCuenta;
                 entrada.Property(ColumnasDeTrazabilidad.AutorDeLaModificacion).CurrentValue = _autor.NombreDeCuenta;
             }
             else if (entrada.State == EntityState.Modified)
```

Las mismas dos órdenes. Del paso 3, del primer fallo y del final de la salida (la completa, en `SALIDA.md` §2):

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
…
  Failed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [1 s]
  Error Message:
   Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
…
Total tests: 10
     Passed: 3
     Failed: 7
Test Run Failed.
 Total time: 2.7459 Seconds
CI: ROJO en el paso 4 (pruebas)
…
4
```

Compila sin errores ni avisos, y fallan 7 de 10 pruebas, todas por la misma causa: la columna `AutorDelAlta` en nulo, que la base no acepta (`23502`). Fallan las tres que empiezan con un alta por el caso de uso (el tramo, la modificación y el bacheo) y las cuatro de lo que la cuenta de la aplicación no puede, en su preparación, que también da de alta un tramo por el caso de uso. Pasan la que sólo lee la cuenta y las dos que escriben con SQL directo, sin pasar por el interceptor. Para volver al verde y dejar la rama de prueba:

```bash
git restore Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs
git switch main
git branch -d prueba/rojo
```

Al terminar las dos corridas, `docker ps -a --filter name=guias-ci` y `docker volume ls --filter name=guias-ci` no devuelven nada (`SALIDA.md` §3).

**Contraste: `docs-guard.yml` de Lab-Documentos (E).** Demuestra cómo se ve una compuerta automática de PR que no es la CI de un sistema: verifica la documentación del repositorio (enlaces, esquema del encabezado de cada documento, estructura, diagramas mermaid que se puedan leer, trazas) en un solo trabajo, con un paso por grupo que corre aunque otro haya fallado y un «agregador estricto» al final, que da rojo si cualquier grupo dio rojo (`L4-L5`, `L130-L148`). Lo que se toma de él para este tema es la idea de `ci.sh`: «Su equivalente local, con los mismos pasos en el mismo orden: scripts/ci-local.sh» (`L16`), y cada paso de verificación del workflow es `run: bash "$GUARD/scripts/ci-local.sh" <grupo> "$RUTA"` (`L84-L128`); los otros son dos `actions/checkout` y el agregador. Corre en los PR del propio repositorio: su `if` deja afuera los que llegan desde un fork (`L59`). También declara `permissions: contents: read` (`L50-L51`), como EJ-N6.15. Precondiciones: ninguna; se lee, no se corre. Resultado esperado: esta guía no lo corrió y no trae salida suya. Su línea `runs-on` apunta a una máquina propia del laboratorio y no se copia aquí ([T-N6.6.2](#t-n6-6-2) explica `runs-on` con `ubuntu-latest`). Dónde: `.github/workflows/docs-guard.yml` del repositorio público Lab-Documentos, revisión `19fa5b9` (último cambio del archivo, `9865b23`).

#### 5. Preguntas guía

- Comentaste la línea 42 del interceptor y el paso 3 dijo `Build succeeded.` ¿Por qué igual el guion terminó en rojo, y qué paso lo detectó?
  *Pista:* parte 2, el segundo bloque, y la salida roja de la parte 4.
- De las 10 pruebas, pasaron 3 con la falla provocada. ¿Qué tienen en común esas tres, y qué te dice eso de dónde hay que probar el autor del alta?
  *Pista:* parte 4, el párrafo después de la salida roja, y [T-N5.4.2](../02-Pruebas/Pruebas.md#t-n5-4-2).
- Un compañero cambia el final de `ci.sh` por `echo "CI: listo"` sin el `exit $rc`. ¿Con qué código sale ahora el guion cuando las pruebas fallan, y qué ve la máquina?
  *Pista:* parte 2, el segundo bloque, y las tres últimas líneas de `ci.sh`.
- ¿Para qué sirve `trap abajo EXIT`, y qué quedaría encendido en tu equipo, después de una corrida roja, si no estuviera?
  *Pista:* parte 4, el comentario del paso 5 en `ci.sh`, y `SALIDA.md` §3.
- ¿Qué verifica la CI que el revisor humano del PR no ve, y qué ve el revisor que la CI no puede ver?
  *Pista:* parte 2, el cuarto bloque, su «qué no es».
- Alguien propone sumar `docs-guard` «para tener CI». ¿Qué te daría y qué no?
  *Pista:* parte 2, el primer bloque, su «qué no es», y el contraste de la parte 4.
- ¿Cuándo no aplica? Cuando el organismo no provee CI: entonces rige la verificación local, `ci.sh` en tu equipo antes de abrir cada PR. Y no reemplaza la demostración en otra computadora de [U-N6.5](#u-n6-5).
  *Pista:* la marca de la apertura y la parte 3, fila E7.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Para probar, levantá la base y corré `dotnet test`» en el `README` | Un guion, `ci.sh`, que levanta su base, compila, prueba y baja todo, con un número por paso |
| El guion termina con `echo "listo"` | Termina con el código del paso que falló, o 0 |
| Las pruebas contra una base levantada a mano hace días | Una base nueva en cada corrida (`up -d --wait db`) y `down -v` al salir |
| Claves de prueba escritas en el guion o en el repositorio | Claves de un solo uso, generadas en un temporal fuera del repositorio y borradas al salir |
| Los pasos copiados en el workflow y otros en el `README` | El workflow llama al mismo guion que se corre en el equipo |
| «La CI está en verde» sin haberla visto en rojo nunca | Una falla provocada que compila y queda en rojo, con la prueba que la detecta |

**Antipatrones.**
- **La CI que sólo compila.** El rojo de EJ-N6.15 compila sin avisos: sin el paso 4, habría quedado en verde.
- **El guion que sigue de largo.** Si un paso falla y el guion igual termina con 0, la máquina pone verde un cambio roto.
- **El verde que nadie exige.** Sin la protección de la rama, el rojo es un aviso que se puede ignorar.
- **Dejar la base encendida.** Un guion que no baja lo que levanta ensucia la siguiente corrida; la máquina de GitHub se tira, tu equipo no.

**Puntos clave.**
- La CI es integrar seguido y que cada integración la verifique una construcción automática con pruebas; no es desplegar.
- El veredicto es el código de salida: 0 es verde.
- El mismo guion corre en tu equipo y en la máquina; el rojo se ve antes del PR.
- La protección de la rama convierte el rojo en un bloqueo.

#### 7. Anexo

**El guion de la CI, comentado.** `ci.sh` es la plantilla; cada parte, con la pregunta que la decide:

| Parte | Pregunta que la completa | En EJ-N6.15 |
| --- | --- | --- |
| Encabezado | ¿Qué pasos hace, en qué orden, y cómo se corre? | pasos 0 a 5; `bash Ejemplos/…/ci.sh` |
| `set -uo pipefail` | ¿Qué hace el guion ante una variable sin definir o una tubería que falla? | `-u` corta ante una variable sin definir; `pipefail` hace que una tubería falle si falla cualquier tramo, pero sin `-e` no corta: por eso cada paso se mira a mano (`exit $?`, `rc=$?`) |
| Rutas | ¿Dónde están las pruebas, sin copiarlas? | `RAIZ` y `PRUEBAS`, relativas a la carpeta del guion |
| Claves | ¿De dónde salen las claves de la base, y dónde quedan? | de `/dev/urandom`, en un temporal con `umask 077`, fuera del repositorio |
| Paso 0 | ¿Con qué versiones corrió, para poder compararlas después? | Docker Engine y Compose |
| Paso 1 | ¿La base está lista, y no sólo corriendo? | `up -d --wait db`, con el `healthcheck` de EJ-N5.8 |
| Pasos 2 a 4 | ¿Qué se restaura, se compila y se prueba, y con qué número sale cada uno? | `restore`, `build --no-restore`, `test --no-build`; 2, 3 y 4 |
| Paso 5 | ¿Qué se baja al terminar, salga bien o mal? | `down -v --remove-orphans` y el temporal, con `trap … EXIT` |
| Final | ¿Qué número deja el guion? | el del paso que falló, o 0 con `CI: VERDE` |

**Lista de verificación.**
- [ ] El guion corre desde cualquier carpeta y no copia código de otros ejemplos.
- [ ] Cada paso que falla corta el guion con un código distinto de 0; los de restaurar, compilar y probar, con su propio número.
- [ ] La base es nueva en cada corrida y se baja con el volumen al salir, también en rojo.
- [ ] Ninguna clave queda en el repositorio ni en la salida.
- [ ] Hay una falla provocada que compila y deja el guion en rojo en el paso de pruebas.
- [ ] El workflow llama a este guion y no repite sus pasos ([T-N6.6.2](#t-n6-6-2)).

**Fuentes.** EJ-N6.15, `Ejemplos/Complementos/Entorno/EJ-N6.15/` del repositorio de guías (`ci.sh`, `README.md` y `SALIDA.md` §1 a §3); EJ-N5.8, `Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/compose.yaml`; EJ-N3.15, `AutorInterceptor.cs`. Lab-Documentos, repositorio público ([github.com/hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos)), revisión `19fa5b9`: `Guides/Despliegue/GitHub-Action-Guide/GitHub-Action-Guide.md`, `Guides/GitFlow/Git-Flow-Guides/GitHubFlow-Practice-Guide/Guia-Practica-GitHubFlow.md` y `.github/workflows/docs-guard.yml`. Consultada el 2026-12-09: [Martin Fowler, *Continuous Integration*](https://martinfowler.com/articles/continuousIntegration.html).

<a id="t-n6-6-2"></a>
### T-N6.6.2 Anatomía de un workflow

Marca PPS: opcional (condicionado: CI si se provee) · Escenarios: E7 · Ejemplos: EJ-N6.15 (ver [T-N6.6.1](#t-n6-6-1); aquí, su `ci.yml`); EJ-N6.13 (E, `ci.yml` de Lab-E2E.WebBlazor, revisión `1f02f40`); EJ-N6.14 (E, `ci.yml` del anexo de modelo de ramas de Lab-Documentos, revisión `19fa5b9`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer y modificar el archivo que le dice a GitHub cuándo correr la CI, en qué máquina y con qué pasos: sus claves `on`, `permissions`, `jobs`, `runs-on` y `steps`. También, a reconocer en dos workflows reales lo que conviene copiar y lo que no.

**Qué se necesita.** El guion `ci.sh` de [T-N6.6.1](#t-n6-6-1) y el YAML que ya leíste en el `compose.yaml` de [T-N6.5.1](#t-n6-5-1).

GitHub Actions es el servicio de GitHub que corre workflows: archivos que describen una automatización, qué hecho del repositorio la dispara y qué pasos hace. Es la plataforma que usan los laboratorios públicos que cita esta guía; el Plan de Trabajo no nombra ninguna, y la del organismo, si la provee, está «a confirmar»: elegir GitHub Actions es criterio de esta guía. Esta sección lee el `ci.yml` de EJ-N6.15 clave por clave y lo compara con los de EJ-N6.13 y EJ-N6.14.

#### 2. Definición

**¿Dónde está escrito qué corre la CI y cuándo?**

**Respuesta: en un archivo YAML del repositorio, en la carpeta `.github/workflows/`: un workflow.**

La documentación de GitHub es tajante: «You must store workflow files in the `.github/workflows` directory of your repository» (*Workflow syntax for GitHub Actions*). La guía de Lab-Documentos describe la ejecución con cinco piezas: el evento que lo dispara (`on`), el workflow mismo (el archivo), los trabajos (`jobs`), los pasos (`steps`) y las acciones, piezas ya hechas que un paso usa (`uses`); y, «transversal a todo», el runner, la máquina que corre cada trabajo (`runs-on`) (`GitHub-Action-Guide.md:L255-L268`). Resuelve que la verificación sea un archivo más del repositorio: se revisa en un PR, tiene historia y viaja con el clon. **Qué no es:** un `ci.yml` en otra carpeta. El de EJ-N6.15 está en la carpeta del ejemplo para leerlo y no corre: para activarlo se copia a `.github/workflows/ci.yml` en la raíz del repositorio (parte 4). Tampoco es la configuración de la protección de la rama, que está en los ajustes del repositorio y no en un archivo ([T-N6.6.1](#t-n6-6-1)).

**¿Qué hechos del repositorio disparan la corrida, y cómo se evita correrla por un cambio que no toca lo que se prueba?**

**Respuesta: la clave `on`, con sus eventos (`pull_request`, `push`) y, en cada uno, un filtro de ramas o de rutas.**

`pull_request` corre en cada PR y en cada push a la rama del PR; `push` con `branches: [main]` corre al integrar en `main`. El filtro de rutas, `paths`, acota qué archivos cuentan: «If at least one path matches a pattern in the `paths` filter, the workflow runs» (*Workflow syntax for GitHub Actions*). EJ-N6.15 lista las carpetas de las que dependen sus pruebas: EJ-N5.8, EJ-N3.15, los datos de EJ-N2.12, su propia carpeta, `Directory.Packages.props`, `global.json` y el propio `ci.yml`. Resuelve no gastar una corrida de varios minutos por un cambio en una guía. **Qué no es:** `branches`, que filtra ramas y no archivos; en `pull_request`, filtra la rama de destino (`GitHub-Action-Guide.md:L521`). Y el filtro de rutas tiene un riesgo propio: «Un filtro de rutas incompleto no produce una corrida en rojo: produce una corrida que no existe» (`GitHub-Action-Guide.md:L530-L531`). Si mañana las pruebas leen otra carpeta y nadie la suma a `paths`, un cambio en esa carpeta entra sin verificar. Y el filtro choca con la protección de la rama ([T-N6.6.1](#t-n6-6-1), parte 2): «If a workflow is skipped due to path filtering, branch filtering, or a commit message, then checks associated with that workflow will remain in a "Pending" state. A pull request that requires those checks to be successful will be blocked from merging» (*Workflow syntax for GitHub Actions*, «Example: Including paths»). Qué es un check obligatorio y cómo lo exige un ruleset es de [T-N14.6.4](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-4) (guía 8). Hay dos salidas: el filtro sólo en `push`, o un trabajo de resumen sin filtro, que es el único check obligatorio. EJ-N6.13 hace las dos: `paths-ignore` sólo en `push` y un trabajo `ci-ok` con `if: always()` (parte 4). EJ-N6.15 toma la primera: su `ci.yml` no lleva `paths` en `pull_request`, así que corre en todo PR, y un PR que sólo cambia una guía también da el check; el filtro queda en `push`, al integrar en `main`. Que GitHub se comporte así con este archivo está SIN VERIFICAR hasta la publicación del repositorio de guías: `ci.sh` no lee `ci.yml`, y correrlo en el equipo no prueba el filtro.

**¿En qué máquina corren los pasos, y qué hay en ella cuando empiezan?**

**Respuesta: en el runner que nombra `runs-on`; con `ubuntu-latest`, una máquina virtual nueva de GitHub, sin el repositorio hasta que un paso lo trae.**

Un trabajo (`job`) es un conjunto de pasos que corren en la misma máquina. La documentación de GitHub dice que, salvo los de una sola CPU, «each GitHub-hosted runner is a new virtual machine (VM) hosted by GitHub» (*GitHub-hosted runners*). La guía de Lab-Documentos saca dos consecuencias: «Cada job arranca en una máquina limpia», y «El repositorio no está descargado hasta que un step lo descarga. Por eso casi todos los workflows empiezan con `actions/checkout`» (`GitHub-Action-Guide.md:L284`, `L288-L289`). El 2026-12-09, la lista de imágenes pone `ubuntu-latest` en Ubuntu 26.04 («`ubuntu-latest` or `ubuntu-26.04`»), con la imagen 20261129.15.1, que trae Docker Server 29.4.2 y Docker Compose 5.1.3; pero el cambio de etiqueta «is gradual and happens over 1-2 months», y el aviso lo fijó en noviembre de 2026, así que un trabajo todavía puede caer en Ubuntu 24.04 (imagen 20261129.29.1: Docker Server 28.0.4, Docker Compose 2.38.2) (*actions/runner-images*). El registro de la corrida dice cuál fue. Resuelve que `ci.sh` encuentre Docker y Compose sin instalarlos. **Qué no es:** el Compose de tu equipo. Las salidas de este capítulo son con Docker Engine 29.10.1 y Compose v5.8.1; que `ci.sh` dé lo mismo con Compose 5.1.3 o con 2.38.2 queda SIN VERIFICAR hasta la corrida en GitHub. Tampoco es un runner propio, una máquina de alguien registrada en el repositorio, que se nombra con `runs-on: [self-hosted, <etiqueta>]`: en un PR, GitHub corre el workflow de la rama del PR, todavía sin revisar, y por eso la guía práctica pide para el suyo un repositorio «privado y sin colaboradores externos» (`Guia-Practica-GitHubFlow.md:L223-L225`). El repositorio de guías es público: sus workflows van en `ubuntu-latest` (criterio de esta guía).

**¿Qué hace la máquina, en orden, y qué pasa cuando algo falla?**

**Respuesta: los `steps`, en orden: cada uno usa una acción (`uses`) o corre órdenes (`run`); el primero que falla hace fallar el trabajo.**

`uses: actions/checkout@v7` trae el commit que se está probando; `run:` corre órdenes de la terminal de la máquina. El shell de un `run` «corre con `-e`, así que un comando suelto del medio que devuelve distinto de cero sí corta el paso» (`GitHub-Action-Guide.md:L725-L726`), y un paso que falla hace fallar el trabajo, salvo que se marque `continue-on-error`, que «Prevents a job from failing when a step fails» (*Workflow syntax for GitHub Actions*). Por eso EJ-N6.15 no necesita más que un paso propio: el código de salida de `ci.sh` es el del paso, el del trabajo y el check del PR. `permissions: contents: read` limita lo que puede hacer el token del trabajo (la credencial que GitHub le da para tocar el repositorio) a leer el código (`GitHub-Action-Guide.md:L597-L604`), y `timeout-minutes: 20` corta un trabajo colgado. **Qué no es:** un paso con `continue-on-error: true` en las pruebas, que deja el trabajo en verde con las pruebas en rojo; `docs-guard.yml` lo usa a propósito y lo compensa con su agregador final ([T-N6.6.1](#t-n6-6-1), parte 4). Tampoco es `@v7` una versión inmutable: fija la versión mayor, y quien publica la acción puede moverla; fijarla por el SHA del commit (su identificador completo, de 40 caracteres) es más estricto, como hace `docs-guard.yml`: `actions/checkout@11bd71901bbe5b1630ceea73d27597364c9af683 # v4.2.2` (`docs-guard.yml:L68`, `L73`).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | El archivo que pone la verificación en cada PR de la rutina de ramas; se revisa en un PR como cualquier otro | C1: en la línea C, un paso más para el contrato de la API ([T-N8.4.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1), opcional); el resto es igual. C3: sólo si el organismo provee CI; si la provee con otra plataforma, cambia el archivo y no `ci.sh` |
| E1 a E6 | No aplica: el workflow no cambia ninguna de esas operaciones; las protege a través de las pruebas que corre `ci.sh` ([T-N6.6.1](#t-n6-6-1), parte 3) | — |

#### 4. Ejemplos concretos

**EJ-N6.15 (ver la apertura).** Aquí, su workflow. `ci.yml`, completo:

```yaml
# EJ-N6.15 · El workflow de integración continua de las pruebas con base (las de EJ-N5.8).
#
# Este archivo está aquí para leerlo: GitHub Actions sólo corre los workflows que están en .github/workflows/ de la raíz
# del repositorio. Para que corra, se copia a .github/workflows/ci.yml.
#
# No repite los pasos: llama a ci.sh, el mismo guion que corrés en tu equipo. Lo que la CI comprueba es exactamente lo
# que podés comprobar vos antes de abrir el PR.

name: CI · pruebas con base                   # el nombre que se ve en la pestaña Actions y en el PR

on:                                           # cuándo corre
  pull_request:                               # en cada PR (y en cada push a la rama del PR), sin filtro de rutas:
                                              # si la protección de main exige este check, todo PR tiene que darlo
  push:                                       # y al integrar en main...
    branches: [main]
    paths:                                    # ...sólo si el cambio toca algo de lo que se prueba
      - "Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/**"
      - "Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/**"
      - "Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/**"
      - "Ejemplos/Complementos/Entorno/EJ-N6.15/**"
      - "Directory.Packages.props"
      - "global.json"
      - ".github/workflows/ci.yml"

permissions:
  contents: read                              # sólo lee el código: no escribe en el repositorio

jobs:
  pruebas:                                    # un trabajo, con un nombre propio
    runs-on: ubuntu-latest                    # una máquina nueva de GitHub, con Docker y Compose; se borra al terminar
    timeout-minutes: 20
    steps:                                    # los pasos, en orden; si uno falla, los siguientes no corren
      - name: Traer el código del cambio
        uses: actions/checkout@v7             # una acción ya hecha: baja el commit que se está probando

      - name: Restaurar, compilar y probar contra PostGIS (ci.sh)
        run: bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh   # su código de salida decide verde o rojo
```

Para activarlo, desde la raíz del repositorio, en una rama:

```bash
mkdir -p .github/workflows
cp Ejemplos/Complementos/Entorno/EJ-N6.15/ci.yml .github/workflows/ci.yml
```

y se integra por PR. Ese PR es el primero que corre el workflow. La corrida en GitHub (la pestaña Actions, el check del PR en verde y, con la falla provocada de [T-N6.6.1](#t-n6-6-1), en rojo) se captura con la publicación del repositorio de guías; hasta entonces, el resultado en GitHub queda SIN VERIFICAR, y lo corrido es `ci.sh` en el equipo. `actions/checkout@v7` es la misma versión mayor que usan EJ-N6.13 y EJ-N6.14.

**EJ-N6.13 (E).** Demuestra un workflow de CI completo de un laboratorio .NET: compila con los avisos como error y corre tres proyectos de pruebas en un trabajo barato, y las pruebas de punta a punta en otro que depende del primero (`needs`). Precondiciones: ninguna; se lee. Resultado esperado: no se corrió en esta guía. Dónde: `.github/workflows/ci.yml` del repositorio público Lab-E2E.WebBlazor, revisión `1f02f40` (último cambio del archivo, `cda969d`). Los disparadores (`L12-L22`):

```yaml
on:
  push:
    branches: [main]
    paths-ignore:
      - '**/*.md'
      - 'docs/**'
      - '.gitignore'
  pull_request:
    branches: [main, develop]
    types: [opened, synchronize, reopened, ready_for_review]
  merge_group:
```

El primer trabajo, sin las tres líneas de comentario que muestran cómo apuntarlo a un runner propio del laboratorio (`L35-L37`, `L41-L59`):

```yaml
  compilacion:
    name: Compilación y unitarias
    if: ${{ github.event.pull_request.draft != true }}
    runs-on: ubuntu-latest
    timeout-minutes: 15
    steps:
      - uses: actions/checkout@v7

      - name: Preparar el SDK de .NET
        # En el runner autoalojado el SDK ya estaba instalado; en los runners de GitHub hay que
        # pedirlo, porque la imagen no garantiza la versión que necesita el proyecto.
        uses: actions/setup-dotnet@v6
        with:
          dotnet-version: '10.0.x'

      - name: Restaurar
        # El filtro deja afuera la aplicación Android: compilarla pide el workload de MAUI, y de eso
        # se ocupa android.yml. Las pruebas de sus ViewModels sí están en el filtro.
        run: dotnet restore Lab-E2E.WebBlazor.SinMaui.slnf

      - name: Compilar con los avisos tratados como error
        run: dotnet build Lab-E2E.WebBlazor.SinMaui.slnf --configuration Release --no-restore -warnaserror
```

Qué mirar: usa `paths-ignore` (excluye la documentación) donde EJ-N6.15 usa `paths` (incluye lo que se prueba); prepara el SDK con `actions/setup-dotnet` y escribe los pasos en el YAML, mientras que EJ-N6.15 corre todo dentro del contenedor del SDK de `ci.sh`; y cierra con un trabajo `ci-ok`, «CI aprobada», que resume a los demás y es el único que la protección de la rama exige (`L160-L181`).

**EJ-N6.14 (E).** Demuestra el mismo esqueleto para un modelo de ramas con ramas de versión (`release/**`), que es GitFlow y no el GitHub flow del proyecto ([T-N6.1.2](#t-n6-1-2)): `branches: [main, 'release/**']` en `push` y en `pull_request` (`L11-L21`). Se lee por su trabajo de resumen, que decide distinto que el de EJ-N6.13. Precondiciones: ninguna; se lee. Resultado esperado: no se corrió en esta guía. Dónde: `Guides/GitFlow/Estandares-Modelo-Ramas-Guide/Anexos/workflows/ci.yml` del repositorio público Lab-Documentos, revisión `19fa5b9` (último cambio del archivo, `82b2fe1`). Sus dos trabajos con máquina apuntan a un runner propio del laboratorio (`L39`, `L77`), y esas líneas no se copian. El cuerpo del resumen (`L79-L92`):

```yaml
      - name: Comprobar que todos los jobs previos terminaron en éxito
        shell: bash
        run: |
          set -euo pipefail
          echo "verificacion-rapida: ${{ needs.verificacion-rapida.result }}"
          echo "e2e: ${{ needs.e2e.result }}"
          for resultado in "${{ needs.verificacion-rapida.result }}" "${{ needs.e2e.result }}"; do
            case "$resultado" in
              success) ;;
              # `skipped` NO es aprobación: significa que la verificación no corrió sobre este
              # commit. El check obligatorio solo da verde con evidencia positiva de ejecución.
              *) echo "::error::La CI no está en verde (resultado: $resultado)."; exit 1 ;;
            esac
          done
```

EJ-N6.13 acepta `success|skipped` (`L178`); EJ-N6.14 sólo `success`. En EJ-N6.13 un trabajo salteado cuenta como verde; en EJ-N6.14, como rojo.

#### 5. Preguntas guía

- Activaste el `ci.yml` de EJ-N6.15 y abriste un PR que sólo cambia una guía en `Guias/`. ¿Corre el workflow? ¿Y si el PR cambia `Directory.Packages.props`? Si la protección de `main` exige su check, ¿qué pasa con el primer PR?
  *Pista:* parte 2, el segundo bloque y su «qué no es», y la lista `paths` de la parte 4.
- Las pruebas de EJ-N5.8 empiezan a leer un archivo de `Ejemplos/01-Clean/EJ-N2.11-…/`. ¿Qué tenés que cambiar en `ci.yml`, y qué pasa si nadie lo cambia?
  *Pista:* parte 2, el segundo bloque, su «qué no es».
- ¿Por qué el `ci.yml` de EJ-N6.15 no tiene un paso `actions/setup-dotnet`, y el de EJ-N6.13 sí?
  *Pista:* parte 4, el «Qué mirar» de EJ-N6.13, y el comentario de los pasos 2 a 4 de `ci.sh` ([T-N6.6.1](#t-n6-6-1)).
- Un compañero cambia `runs-on: ubuntu-latest` por la etiqueta de una máquina propia «porque es más rápida». ¿Qué riesgo trae en un repositorio público?
  *Pista:* parte 2, el tercer bloque, su «qué no es».
- Para «no frenar a nadie», alguien agrega `continue-on-error: true` al paso que llama a `ci.sh`. ¿Qué muestra el PR cuando las pruebas fallan?
  *Pista:* parte 2, el cuarto bloque, y su «qué no es».
- La protección de la rama exige el check «CI aprobada». El trabajo de pruebas se salteó por una condición mal escrita. ¿Qué ve el PR con el resumen de EJ-N6.13 y qué con el de EJ-N6.14? ¿Cuál preferís, y por qué?
  *Pista:* parte 4, el resumen de EJ-N6.14 y la última línea de la parte.
- ¿Cuándo no aplica? Cuando el organismo no provee CI o provee otra plataforma: entonces este archivo no corre o se reescribe para esa plataforma, y `ci.sh` sigue igual.
  *Pista:* parte 1, el último párrafo, y la parte 3, fila E7.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `ci.yml` en la carpeta del ejemplo «y ya corre» | En `.github/workflows/`, en la raíz del repositorio |
| `on: [push]`, en todas las ramas y por cualquier archivo | `pull_request` y `push` a `main`, con un filtro `paths` que nombra lo que se prueba; si el check es obligatorio, el filtro sólo en `push` o un resumen sin filtro |
| `runs-on: [self-hosted, …]` en un repositorio público | `runs-on: ubuntu-latest` |
| Sin `permissions` | `permissions: contents: read` |
| Los pasos de compilar y probar copiados en el YAML y en el `README` | Un paso que llama a `ci.sh` |
| `continue-on-error: true` en el paso de pruebas | Sin `continue-on-error`; si se usa, con un agregador que da rojo |
| Un resumen que acepta `skipped` como verde | Un resumen que exige `success` |
| Sin `timeout-minutes` | `timeout-minutes` con un valor holgado para lo que se corre |

**Antipatrones.**
- **El filtro de rutas que se queda atrás.** Las pruebas leen una carpeta nueva y `paths` no la nombra: el cambio entra sin corrida y sin rojo.
- **El workflow que sólo funciona en una máquina.** Pasos que suponen un SDK o una herramienta instalada en un runner propio; en `ubuntu-latest`, fallan.
- **La acción sin versión** (`actions/checkout@main`): cambia sin aviso.
- **El verde por omisión.** Un trabajo salteado, o un paso que no corrió, contado como aprobación.

**Puntos clave.**
- El workflow es un archivo de `.github/workflows/`: `on` dice cuándo, `jobs` y `runs-on` dónde, `steps` qué.
- `paths` ahorra corridas, y un filtro incompleto deja cambios sin verificar.
- `ubuntu-latest` es una máquina nueva, sin el repositorio hasta `actions/checkout`; un runner propio no va en un repositorio público.
- Un paso que falla hace fallar el trabajo; el check del PR es ese resultado.

#### 7. Anexo

**El workflow, comentado.** El `ci.yml` de EJ-N6.15 es la plantilla (el modelo de la guía de Lab-Documentos es su §5, `GitHub-Action-Guide.md:L463` en adelante). Lleva `paths` sólo en `push`: en `pull_request` corre en todo PR, para que un PR que sólo cambia una guía no quede bloqueado si la protección de `main` exige su check ([T-N6.6.2](#t-n6-6-2), parte 2; el check obligatorio, en [T-N14.6.4](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-4)). En GitHub, SIN VERIFICAR hasta la publicación. Cada clave, con la pregunta que la decide:

| Clave | Pregunta que la completa | En EJ-N6.15 |
| --- | --- | --- |
| `name` | ¿Cómo se reconoce la corrida en la pestaña Actions y en el PR? | `CI · pruebas con base` |
| `on.pull_request` | ¿Se verifica cada PR? | sí, todos, sin filtro de rutas |
| `on.push.branches` | ¿Se verifica también lo integrado, y en qué ramas? | `main` |
| `on.push.paths` | ¿Qué archivos, si cambian, piden una corrida al integrar en `main`? | EJ-N5.8, EJ-N3.15, los datos de EJ-N2.12, EJ-N6.15, `Directory.Packages.props`, `global.json`, el propio workflow |
| `permissions` | ¿Qué puede hacer el token del trabajo en el repositorio? | `contents: read` |
| `jobs.<id>` | ¿Cuántos trabajos, y con qué nombre? | uno, `pruebas` |
| `runs-on` | ¿En qué máquina? | `ubuntu-latest` |
| `timeout-minutes` | ¿Cuándo se corta un trabajo colgado? | 20 |
| `steps[].uses` | ¿Qué acción ya hecha se usa, y con qué versión? | `actions/checkout@v7` |
| `steps[].run` | ¿Qué órdenes corre, y qué código de salida decide? | `bash …/ci.sh` |

**Lista de verificación.**
- [ ] El archivo está en `.github/workflows/` de la raíz.
- [ ] Corre en `pull_request` y en `push` a `main`.
- [ ] `paths` nombra todo lo que leen las pruebas, y el propio workflow.
- [ ] `permissions` es `contents: read`, salvo que un trabajo necesite más.
- [ ] `runs-on` es un runner de GitHub; ningún runner propio.
- [ ] Toda acción lleva versión; ninguna `@main`.
- [ ] Ningún paso de pruebas lleva `continue-on-error` sin un agregador que dé rojo.
- [ ] El paso que prueba llama a `ci.sh` y no repite sus órdenes.
- [ ] La protección de `main` exige un check que corre en todo PR: el de un trabajo de resumen sin filtro, o el de un workflow sin `paths` en `pull_request` ([T-N6.6.1](#t-n6-6-1)).

**Fuentes.** EJ-N6.15, `Ejemplos/Complementos/Entorno/EJ-N6.15/` del repositorio de guías (`ci.yml`, `README.md`, `SALIDA.md`). Lab-E2E.WebBlazor, repositorio público ([github.com/hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor)), revisión `1f02f40`: `.github/workflows/ci.yml`. Lab-Documentos, repositorio público ([github.com/hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos)), revisión `19fa5b9`: `Guides/GitFlow/Estandares-Modelo-Ramas-Guide/Anexos/workflows/ci.yml`, `Guides/Despliegue/GitHub-Action-Guide/GitHub-Action-Guide.md`, `Guides/GitFlow/Git-Flow-Guides/GitHubFlow-Practice-Guide/Guia-Practica-GitHubFlow.md` y `.github/workflows/docs-guard.yml`. Consultadas el 2026-12-09: [GitHub Docs, *Workflow syntax for GitHub Actions*](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax); [GitHub Docs, *GitHub-hosted runners*](https://docs.github.com/en/actions/concepts/runners/github-hosted-runners); [actions/runner-images](https://github.com/actions/runner-images), su [`Ubuntu2604-Readme.md`](https://github.com/actions/runner-images/blob/main/images/ubuntu/Ubuntu2604-Readme.md) y su [`Ubuntu2404-Readme.md`](https://github.com/actions/runner-images/blob/main/images/ubuntu/Ubuntu2404-Readme.md); [actions/checkout, *Releases*](https://github.com/actions/checkout/releases) (v7.0.0, 18 de junio; la última, v7.0.1, 20 de julio).
