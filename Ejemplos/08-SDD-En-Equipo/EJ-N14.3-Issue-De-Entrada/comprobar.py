#!/usr/bin/env python3
"""Comprueba un formulario de issue y un pedido escrito con sus campos.

Uso:  python3 comprobar.py requerimiento.yml pedido.md

Parte A: el formulario, contra las reglas que GitHub Docs da para los formularios de issue
         («Syntax for issue forms» y «Syntax for GitHub's form schema», consultadas el 2026-12-09).
Parte B: el pedido, contra el formulario: que cada campo obligatorio tenga su apartado, con texto.

No habla con GitHub: no dice si GitHub acepta el formulario ni cómo muestra el issue.
Sale con 0 si no falta nada y con 1 si falta algo.
"""
import re
import sys

import yaml  # PyYAML

CLAVES_OBLIGATORIAS = ["name", "description", "body"]
CLAVES_OPCIONALES = ["assignees", "labels", "title", "type", "projects"]
TIPOS = ["markdown", "textarea", "input", "dropdown", "checkboxes", "upload"]

faltas = 0


def ok(texto):
    print(f"  OK     {texto}")


def falta(texto):
    global faltas
    faltas += 1
    print(f"  FALTA  {texto}")


def aviso(texto):
    print(f"  AVISO  {texto}")


def comprobar_formulario(form):
    """Parte A. Devuelve la lista de campos (los elementos que no son markdown)."""
    print("A. El formulario")
    for clave in CLAVES_OBLIGATORIAS:
        if form.get(clave):
            ok(f"tiene la clave obligatoria «{clave}»")
        else:
            falta(f"no tiene la clave obligatoria «{clave}»")
    desconocidas = [c for c in form if c not in CLAVES_OBLIGATORIAS + CLAVES_OPCIONALES]
    if desconocidas:
        falta(f"claves que la página no nombra: {', '.join(desconocidas)}")
    else:
        ok("todas sus claves son las ocho que nombra la página")

    cuerpo = form.get("body") or []
    campos, ids = [], []
    for n, elemento in enumerate(cuerpo, start=1):
        tipo = elemento.get("type")
        atributos = elemento.get("attributes") or {}
        if tipo not in TIPOS:
            falta(f"elemento {n}: el tipo «{tipo}» no es uno de los seis")
            continue
        if tipo == "markdown":
            if not atributos.get("value"):
                falta(f"elemento {n} (markdown): no tiene «value»")
            continue
        rotulo = atributos.get("label")
        if not rotulo:
            falta(f"elemento {n} ({tipo}): no tiene «label»")
            continue
        ident = elemento.get("id")
        if ident is not None:
            if not re.fullmatch(r"[A-Za-z0-9_-]+", str(ident)):
                falta(f"«{rotulo}»: el id «{ident}» usa caracteres que la página no admite")
            ids.append(ident)
        if tipo == "dropdown":
            opciones = atributos.get("options") or []
            if not opciones:
                falta(f"«{rotulo}»: el desplegable no tiene opciones")
            elif len(set(opciones)) != len(opciones):
                falta(f"«{rotulo}»: el desplegable repite una opción")
            elif "default" in atributos and any(str(o).lower() in ("none", "n/a") for o in opciones):
                falta(f"«{rotulo}»: con «default» no puede haber una opción None ni n/a")
        obligatorio = bool((elemento.get("validations") or {}).get("required"))
        campos.append({"rotulo": rotulo, "tipo": tipo, "obligatorio": obligatorio,
                       "opciones": atributos.get("options") or []})
    if len(set(ids)) != len(ids):
        falta("hay un id repetido")
    else:
        ok(f"{len(cuerpo)} elementos, {len(campos)} campos, {len(ids)} id distintos")
    obligatorios = [c["rotulo"] for c in campos if c["obligatorio"]]
    ok(f"campos obligatorios ({len(obligatorios)}): {' · '.join(obligatorios)}")
    etiquetas = form.get("labels") or []
    if etiquetas:
        aviso(f"etiquetas que nombra: {', '.join(etiquetas)}. Que existan en el repositorio se mira a mano.")
    if obligatorios:
        aviso("«required» sólo se hace cumplir en repositorios públicos (GitHub Docs).")
    return campos


def leer_apartados(texto):
    """Devuelve {rótulo: contenido} con los apartados «### Rótulo» del pedido."""
    texto = re.sub(r"<!--.*?-->", "", texto, flags=re.S)
    apartados, actual = {}, None
    for linea in texto.splitlines():
        m = re.match(r"###\s+(.*\S)\s*$", linea)
        if m:
            actual = m.group(1)
            apartados[actual] = []
        elif actual is not None:
            apartados[actual].append(linea)
    return {r: "\n".join(lineas).strip() for r, lineas in apartados.items()}


def comprobar_pedido(campos, texto):
    """Parte B."""
    print("B. El pedido, contra el formulario")
    lineas = [linea for linea in texto.splitlines() if linea.strip()]
    titulo = lineas[0].lstrip("# ").strip() if lineas and lineas[0].startswith("# ") else ""
    if titulo:
        ok(f"título: «{titulo}» ({len(titulo.split())} palabras)")
    else:
        falta("no tiene título (una primera línea «# …»)")
    apartados = leer_apartados(texto)
    rotulos = [c["rotulo"] for c in campos]
    for campo in campos:
        contenido = apartados.get(campo["rotulo"], "")
        marca = "obligatorio" if campo["obligatorio"] else "opcional"
        if not contenido:
            if campo["obligatorio"]:
                falta(f"«{campo['rotulo']}» ({marca}): sin apartado o vacío")
            else:
                aviso(f"«{campo['rotulo']}» ({marca}): sin completar")
            continue
        if campo["tipo"] == "dropdown" and contenido not in campo["opciones"]:
            falta(f"«{campo['rotulo']}»: «{contenido}» no es una opción del desplegable")
            continue
        ok(f"«{campo['rotulo']}» ({marca}): {len(contenido.split())} palabras")
    for rotulo in apartados:
        if rotulo not in rotulos:
            aviso(f"apartado que el formulario no tiene: «{rotulo}»")


def main():
    if len(sys.argv) != 3:
        print(__doc__)
        return 2
    with open(sys.argv[1], encoding="utf-8") as f:
        form = yaml.safe_load(f)
    with open(sys.argv[2], encoding="utf-8") as f:
        texto = f.read()
    print(f"formulario: {sys.argv[1]}   pedido: {sys.argv[2]}")
    campos = comprobar_formulario(form)
    comprobar_pedido(campos, texto)
    print(f"faltas: {faltas}")
    return 1 if faltas else 0


if __name__ == "__main__":
    sys.exit(main())
