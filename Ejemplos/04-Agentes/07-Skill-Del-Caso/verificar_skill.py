"""Verifica la forma de una skill contra la especificación de Agent Skills.

Uso: python verificar_skill.py <carpeta-de-la-skill> [<otra-carpeta> ...]

Comprueba las reglas del encabezado de https://agentskills.io/specification
(consultada el 2026-12-09): los campos permitidos, `name` y `description`
obligatorios, sus largos, la forma de `name` y que `name` sea igual al nombre
de la carpeta. Además, que los archivos que el cuerpo enlaza existan.

No juzga si la skill sirve: eso sólo se ve cuando un agente la usa.
Lee sólo el YAML simple que usan estas skills (`clave: valor` y un mapa de un
nivel). La herramienta de referencia de la especificación es `skills-ref`.
Sale con 0 si todas las skills pasan, y con 1 si alguna falla.
"""

import re
import sys
import unicodedata
from pathlib import Path

CAMPOS_PERMITIDOS = {"name", "description", "license", "compatibility", "metadata", "allowed-tools"}
LARGO_MAXIMO = {"name": 64, "description": 1024, "compatibility": 500}
LINEAS_RECOMENDADAS = 500


def quitar_comillas(valor):
    if len(valor) >= 2 and valor[0] == valor[-1] and valor[0] in "\"'":
        return valor[1:-1]
    return valor


def leer_encabezado(texto):
    """Devuelve (campos, cuerpo, errores). Los campos son un dict de texto o de dict."""
    lineas = texto.split("\n")
    if not lineas or lineas[0].strip() != "---":
        return {}, texto, ["SKILL.md no empieza con un encabezado YAML entre líneas '---'"]
    try:
        fin = next(i for i in range(1, len(lineas)) if lineas[i].strip() == "---")
    except StopIteration:
        return {}, texto, ["el encabezado YAML no se cierra con una línea '---'"]

    campos, errores, mapa_abierto = {}, [], None
    for numero, linea in enumerate(lineas[1:fin], start=2):
        if not linea.strip() or linea.lstrip().startswith("#"):
            continue
        if linea.startswith("  ") and mapa_abierto is not None:
            clave, separador, valor = linea.strip().partition(":")
            if not separador:
                errores.append(f"línea {numero}: se esperaba 'clave: valor' dentro de '{mapa_abierto}'")
                continue
            campos[mapa_abierto][clave.strip()] = quitar_comillas(valor.strip())
            continue
        clave, separador, valor = linea.partition(":")
        if not separador or linea[0].isspace():
            errores.append(f"línea {numero}: este verificador no lee '{linea.strip()}' (sólo 'clave: valor')")
            continue
        clave, valor = clave.strip(), valor.strip()
        if valor in ("|", ">", "|-", ">-"):
            errores.append(f"línea {numero}: '{clave}' usa un bloque de varias líneas, que este verificador no lee")
            continue
        if valor == "" and clave == "metadata":
            campos[clave], mapa_abierto = {}, clave
        else:
            campos[clave], mapa_abierto = quitar_comillas(valor), None
    return campos, "\n".join(lineas[fin + 1:]), errores


def verificar_nombre(nombre, carpeta):
    errores = []
    nombre = unicodedata.normalize("NFKC", nombre)
    if not 1 <= len(nombre) <= LARGO_MAXIMO["name"]:
        errores.append(f"'name' tiene {len(nombre)} caracteres; la especificación pide de 1 a 64")
    if nombre != nombre.lower():
        errores.append(f"'name' ({nombre}) tiene mayúsculas; sólo se admiten minúsculas")
    if nombre.startswith("-") or nombre.endswith("-"):
        errores.append(f"'name' ({nombre}) empieza o termina con un guion")
    if "--" in nombre:
        errores.append(f"'name' ({nombre}) tiene dos guiones seguidos")
    raros = sorted({c for c in nombre if not (c.isalnum() or c == "-")})
    if raros:
        errores.append(f"'name' ({nombre}) tiene caracteres no admitidos: {' '.join(raros)}")
    if nombre != unicodedata.normalize("NFKC", carpeta.name):
        errores.append(f"'name' ({nombre}) no es igual al nombre de la carpeta ({carpeta.name})")
    return errores


def verificar(carpeta):
    carpeta = Path(carpeta)
    archivo = carpeta / "SKILL.md"
    if not archivo.is_file():
        return [f"no hay SKILL.md en {carpeta}"], {}
    campos, cuerpo, errores = leer_encabezado(archivo.read_text(encoding="utf-8"))

    for clave in sorted(set(campos) - CAMPOS_PERMITIDOS):
        errores.append(f"'{clave}' no es un campo de la especificación (lo propio va dentro de 'metadata')")
    for clave in ("name", "description"):
        if clave not in campos:
            errores.append(f"falta '{clave}', que es obligatorio")
    if isinstance(campos.get("name"), str):
        errores += verificar_nombre(campos["name"], carpeta)
    descripcion = campos.get("description")
    if isinstance(descripcion, str):
        if not descripcion:
            errores.append("'description' está vacía; la especificación pide de 1 a 1024 caracteres")
        elif len(descripcion) > LARGO_MAXIMO["description"]:
            errores.append(f"'description' tiene {len(descripcion)} caracteres; el máximo es 1024")
    compatibilidad = campos.get("compatibility")
    if isinstance(compatibilidad, str) and not 1 <= len(compatibilidad) <= LARGO_MAXIMO["compatibility"]:
        errores.append(f"'compatibility' tiene {len(compatibilidad)} caracteres; la especificación pide de 1 a 500")
    if "metadata" in campos and not isinstance(campos["metadata"], dict):
        errores.append("'metadata' tiene que ser un mapa de 'clave: valor'")

    for enlace in re.findall(r"\]\(([^)#:]+)\)", cuerpo):
        if not (carpeta / enlace).is_file():
            errores.append(f"el cuerpo enlaza '{enlace}', que no está en la carpeta de la skill")

    datos = {
        "name": campos.get("name"),
        "description": len(descripcion) if isinstance(descripcion, str) else None,
        "lineas": len(cuerpo.strip().split("\n")),
        "archivos": sorted(str(p.relative_to(carpeta)) for p in carpeta.rglob("*") if p.is_file()),
    }
    return errores, datos


def main(carpetas):
    if not carpetas:
        print(__doc__.strip().split("\n")[2])
        return 2
    fallo = False
    for carpeta in carpetas:
        errores, datos = verificar(carpeta)
        print(f"== {carpeta}")
        if datos:
            print(f"   name: {datos['name']}")
            print(f"   description: {datos['description']} caracteres (máximo 1024)")
            aviso = "" if datos["lineas"] <= LINEAS_RECOMENDADAS else "  <- la especificación recomienda menos de 500"
            print(f"   cuerpo: {datos['lineas']} líneas{aviso}")
            print(f"   archivos: {', '.join(datos['archivos'])}")
        for error in errores:
            print(f"   ERROR: {error}")
        print(f"   {'NO PASA' if errores else 'PASA'} ({len(errores)} errores)")
        fallo = fallo or bool(errores)
    return 1 if fallo else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
