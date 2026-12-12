#!/usr/bin/env python3
"""Comprueba una tabla de reparto contra la convención de la guía 8 (T-N14.5.1).

Uso: python3 comprobar.py reparto.md

Lee dos tablas de un archivo Markdown: «Las specs» y «Los issues de tarea».
No consulta GitHub ni el repositorio: sólo mira que la tabla sea coherente.
Termina con 0 si no hay faltas y con 1 si hay alguna. Sólo usa la biblioteca estándar.
"""
import re
import sys

COLUMNAS_SPECS = ["Spec", "Carpeta", "Dueño", "Issue padre", "Rama", "PR", "Revisa", "Espera a"]
COLUMNAS_TAREAS = ["Issue", "Tareas", "Issue padre", "Lo toma", "Se cierra"]
VACIO = {"", "—", "-", "sin asignar"}
NO_ES_UNA_PERSONA = {"el equipo", "todos", "nadie", "a definir"}
NUMERO = re.compile(r"^#[0-9]+$")
TAREA = re.compile(r"^T[0-9]{3,}$")


def limpiar(celda):
    return celda.strip().strip("`").strip()


def leer_tablas(texto):
    """Devuelve {título de la sección: [filas]}; cada fila es {columna: valor}."""
    tablas, seccion, encabezado = {}, None, None
    for linea in texto.splitlines():
        if linea.startswith("## "):
            seccion, encabezado = linea[3:].strip(), None
            continue
        if not linea.startswith("|"):
            encabezado = None
            continue
        celdas = [limpiar(c) for c in linea.strip().strip("|").split("|")]
        if encabezado is None:
            encabezado = celdas
            tablas[seccion] = []
        elif all(set(c) <= set("-: ") for c in celdas):
            continue
        else:
            tablas[seccion].append(dict(zip(encabezado, celdas)))
    return tablas


def una_persona(valor):
    """Una sola persona: no vacío, no un grupo, no dos nombres."""
    if valor.lower() in VACIO or valor.lower() in NO_ES_UNA_PERSONA:
        return False
    return not re.search(r",|/| y | e ", valor)


def personas(valor):
    """Los nombres de una celda, por si alguien escribió dos."""
    return [x.strip() for x in re.split(r",|/| y | e ", valor) if x.strip()]


def repetidos(valores):
    vistos, dobles = set(), []
    for v in valores:
        if v in vistos and v not in dobles:
            dobles.append(v)
        vistos.add(v)
    return dobles


def comprobar(ruta):
    tablas = leer_tablas(open(ruta, encoding="utf-8").read())
    faltas, avisos = [], []

    def falta(texto):
        faltas.append(texto)
        print(f"  FALTA  {texto}")

    def aviso(texto):
        avisos.append(texto)
        print(f"  AVISO  {texto}")

    specs = tablas.get("Las specs")
    tareas = tablas.get("Los issues de tarea", [])
    print(f"reparto: {ruta}")

    if not specs:
        print("  FALTA  no hay una tabla «Las specs» con filas")
        return 1
    for nombre, filas, columnas in (("Las specs", specs, COLUMNAS_SPECS),
                                    ("Los issues de tarea", tareas, COLUMNAS_TAREAS)):
        if filas and list(filas[0].keys()) != columnas:
            print(f"  FALTA  la tabla «{nombre}» no tiene las columnas: {' · '.join(columnas)}")
            return 1
    print(f"  specs: {len(specs)}   issues de tarea: {len(tareas)}")

    print("A. Una spec, un dueño")
    for f in specs:
        if una_persona(f["Dueño"]):
            print(f"  OK     {f['Carpeta']}: la lleva {f['Dueño']}")
        else:
            falta(f"{f['Carpeta']}: el dueño es «{f['Dueño']}», y tiene que ser una sola persona")

    print("B. Una spec, un issue padre")
    padres = [f["Issue padre"] for f in specs]
    for f in specs:
        if NUMERO.match(f["Issue padre"]):
            print(f"  OK     {f['Carpeta']}: issue padre {f['Issue padre']}")
        else:
            falta(f"{f['Carpeta']}: no tiene issue padre («{f['Issue padre']}»)")
    for n in repetidos([p for p in padres if NUMERO.match(p)]):
        falta(f"el issue padre {n} está en más de una spec")

    print("C. Una spec, una rama")
    for f in specs:
        carpeta = f["Carpeta"].rstrip("/").split("/")[-1]
        if f["Rama"] == carpeta:
            print(f"  OK     {f['Carpeta']}: rama {f['Rama']}, con el nombre de su carpeta")
        elif f["Rama"].lower() in VACIO:
            falta(f"{f['Carpeta']}: no tiene rama")
        else:
            aviso(f"{f['Carpeta']}: la rama «{f['Rama']}» no se llama como la carpeta «{carpeta}»")
    for n in repetidos([f["Rama"] for f in specs if f["Rama"].lower() not in VACIO]):
        falta(f"la rama «{n}» está en más de una spec")

    print("D. Una spec, un PR, que revisa otra persona")
    for f in specs:
        if NUMERO.match(f["PR"]):
            print(f"  OK     {f['Carpeta']}: PR {f['PR']}")
        elif f["PR"].lower() in VACIO:
            aviso(f"{f['Carpeta']}: todavía no tiene PR")
        else:
            falta(f"{f['Carpeta']}: el PR «{f['PR']}» no es un número")
        # «Revisa» puede nombrar dos personas: un cambio de esquema lleva dos (T-N14.6.3). Se mira cada una.
        revisan = personas(f["Revisa"])
        if f["Revisa"].lower() in VACIO:
            aviso(f"{f['Carpeta']}: no dice quién revisa")
        elif len(revisan) == 1 and revisan[0] in personas(f["Dueño"]):
            falta(f"{f['Carpeta']}: revisa {f['Revisa']}, que figura como quien la lleva")
        elif any(r in personas(f["Dueño"]) for r in revisan):
            dueno = next(r for r in revisan if r in personas(f["Dueño"]))
            falta(f"{f['Carpeta']}: revisan {f['Revisa']}, y {dueno} figura como quien la lleva")
        elif len(revisan) > 1:
            print(f"  OK     {f['Carpeta']}: revisan {f['Revisa']}, que no son quien la lleva")
        else:
            print(f"  OK     {f['Carpeta']}: revisa {f['Revisa']}, que no es quien la lleva")
    for n in repetidos([f["PR"] for f in specs if NUMERO.match(f["PR"])]):
        falta(f"el PR {n} está en más de una spec")

    print("E. Lo que espera a otra spec")
    for f in specs:
        espera = f["Espera a"]
        if espera.lower() in VACIO:
            print(f"  OK     {f['Carpeta']}: no espera a ninguna")
        elif espera == f["Issue padre"]:
            falta(f"{f['Carpeta']}: se espera a sí misma ({espera})")
        elif espera in padres:
            print(f"  OK     {f['Carpeta']}: espera a {espera}, que está en la tabla")
        else:
            falta(f"{f['Carpeta']}: espera a {espera}, que no es el issue padre de ninguna spec de la tabla")

    print("F. Los issues de tarea")
    if not tareas:
        print("  OK     no hay: cada dueño lleva todas sus tareas en su tasks.md")
    duenos_de = {f["Issue padre"]: personas(f["Dueño"]) for f in specs}
    for t in tareas:
        if t["Issue padre"] not in duenos_de:
            falta(f"{t['Issue']}: cuelga de {t['Issue padre']}, que no es el issue padre de ninguna spec de la tabla")
            continue
        ids = [x.strip() for x in t["Tareas"].split(",") if x.strip()]
        if t["Tareas"].lower() in VACIO:
            aviso(f"{t['Issue']}: no dice qué tarea de tasks.md es")
        elif not all(TAREA.match(x) for x in ids):
            falta(f"{t['Issue']}: «{t['Tareas']}» no son identificadores de tarea (T001, T002…)")
        if t["Lo toma"].lower() in VACIO:
            aviso(f"{t['Issue']}: no lo tomó nadie")
        elif t["Lo toma"] in duenos_de[t["Issue padre"]]:
            aviso(f"{t['Issue']}: lo toma {t['Lo toma']}, que ya lleva la spec: esa tarea no necesita un issue")
        else:
            print(f"  OK     {t['Issue']}: {t['Tareas']}, de {t['Issue padre']}; lo toma {t['Lo toma']}")

    print("G. Los números")
    clases = (("issue padre", {p for p in padres if NUMERO.match(p)}),
              ("PR", {f["PR"] for f in specs if NUMERO.match(f["PR"])}),
              ("issue de tarea", {t["Issue"] for t in tareas if NUMERO.match(t["Issue"])}))
    cruzados = False
    for i, (clase_a, numeros_a) in enumerate(clases):
        for clase_b, numeros_b in clases[i + 1:]:
            for n in sorted(numeros_a & numeros_b):
                cruzados = True
                falta(f"{n} es a la vez {clase_a} e {clase_b}: en GitHub, issues y PR comparten la numeración")
    if not cruzados:
        total = len(set().union(*(numeros for _, numeros in clases)))
        print(f"  OK     {total} números, y ninguno nombra dos cosas distintas")

    print(f"resultado: {len(faltas)} faltas, {len(avisos)} avisos")
    return 1 if faltas else 0


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print(__doc__)
        sys.exit(2)
    sys.exit(comprobar(sys.argv[1]))
