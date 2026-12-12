# EJ-N6.3 · El repositorio del caso: licencia, autores, avisos, secretos fuera y una rama corta

Ejemplo puntual del complemento de Entorno, capítulo U-N6.1 (T-N6.1.1, T-N6.1.3 y T-N6.1.4; la rama corta sirve a T-N6.1.2). Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- Un repositorio que declara desde el primer commit su licencia (`LICENSE`, MIT), sus autores (`AUTHORS.md`) y sus avisos de terceros (`THIRD-PARTY-NOTICES.md`).
- Que la clave de la base no entra: `.env` queda ignorado por `.gitignore`, y lo que sí entra es la plantilla `.env.example`, sin valores. Falla provocada: `git add .env` se rechaza.
- Una rama corta que agrega una dependencia y, en el mismo cambio, su aviso de terceros; después, su integración con un commit de merge.
- Quién cambió qué: `git log` y `git blame` muestran el autor de cada línea.

Los nombres de las personas y sus correos son ILUSTRATIVO (inventados).

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `repo/` | El repositorio del caso en su commit inicial: `LICENSE`, `AUTHORS.md`, `THIRD-PARTY-NOTICES.md`, `.gitignore`, `.env.example`, `README.md` y una consola mínima en `src/Viales.Consola/` |
| `cambios/0001-acceso-postgresql.patch` | El cambio de la rama corta: la referencia al proveedor de PostgreSQL y sus avisos |
| `demostrar.sh` | Arma el repositorio en una carpeta nueva y le da la historia: commit inicial, rama, integración |
| `SALIDA.md` | La salida capturada, con el SDK y la fecha |

`global.json` y `Directory.Packages.props` no se repiten acá: el guion los copia de la raíz del repo de guías.

## Precondiciones

- `git` y el SDK de .NET que fija `global.json` (10.0.403), o un contenedor `mcr.microsoft.com/dotnet/sdk:10.0.403`, que trae los dos.
- Conexión a nuget.org (el paso 3 baja el proveedor de PostgreSQL).

## Cómo se corre

Desde la raíz del repo de guías, con bash (en Windows, Git Bash):

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.3/demostrar.sh /tmp/caso-ej-n6-3
```

O en un contenedor, sin instalar nada:

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD:/rg:ro" -w /rg \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash Ejemplos/Complementos/Entorno/EJ-N6.3/demostrar.sh
```

La carpeta destino se borra y se vuelve a crear en cada corrida.

## El pull request

En GitHub flow la integración es un pull request revisado y su merge. Acá se capturan las ramas, los commits y la integración en local; el PR real se captura cuando se publique el repo de guías.

## Resultado

En `SALIDA.md`.
