#!/usr/bin/env python3
"""cotejar-contrato.py · compara un documento OpenAPI con el contrato escrito (EJ-N3.6), operación por operación.

Uso:  python3 cotejar-contrato.py <contrato> <documento> [--excluir REGEX] [--mapa "OP=OP;OP=OP"]
  <contrato>   el documento de referencia: contrato/tramos-v1.openapi.json de EJ-N3.6.
  <documento>  el que se coteja: el que publica la API en /openapi/v1.json, o un .yaml de una spec.
  --excluir    las rutas del contrato que quedan fuera del cotejo (la porción E1 no tiene el bacheo: «bacheo»).
  --mapa       una correspondencia declarada entre una operación del contrato y otra del documento, con otra ruta
               (p. ej. "POST /api/tramos=POST /tramos"), para ver además qué cambia adentro. Una operación mapeada
               sigue contando como diferencia de ruta: el mapa no la vuelve igual.

Mira lo que necesita saber quien llama, como la comparación de EJ-N3.6: cada operación (método y ruta), su seguridad,
sus parámetros, el cuerpo que pide con sus campos y tipos JSON, sus códigos de respuesta y los campos y tipos del cuerpo
de cada respuesta 2xx. No compara descripciones, ejemplos ni los cuerpos de error.
Cada operación del contrato que falta o dice otra cosa es una diferencia. Las operaciones que el documento tiene y el
contrato no se listan aparte («fuera del contrato») y no cuentan.
Sale con 0 si no hay diferencias, con 1 si las hay y con 2 si no puede leer un documento.
"""
import json
import re
import sys

METODOS = ("get", "post", "put", "patch", "delete")


def leer(ruta):
    with open(ruta, encoding="utf-8") as f:
        texto = f.read()
    if ruta.endswith((".yaml", ".yml")):
        import yaml  # sólo para las specs en YAML
        return yaml.safe_load(texto)
    return json.loads(texto)


def resolver(doc, esquema, profundidad=0):
    while isinstance(esquema, dict) and "$ref" in esquema and profundidad < 20:
        partes = esquema["$ref"].lstrip("#/").split("/")
        esquema = doc
        for p in partes:
            esquema = esquema[p]
        profundidad += 1
    return esquema or {}


def tipo(doc, esquema):
    esquema = resolver(doc, esquema)
    t = esquema.get("type")
    if t is None and "oneOf" in esquema:
        t = [tipo(doc, s) for s in esquema["oneOf"]]
    if t is None and "anyOf" in esquema:
        t = [tipo(doc, s) for s in esquema["anyOf"]]
    if isinstance(t, list):
        t = "|".join(sorted(str(x) for x in t))
    if esquema.get("nullable") and t and "null" not in t:  # OpenAPI 3.0
        t = "|".join(sorted([t, "null"]))
    if t == "array":
        t = "array<" + tipo(doc, esquema.get("items", {})) + ">"
    enum = esquema.get("enum")
    return f"{t}{' enum=' + ','.join(sorted(str(e) for e in enum if e is not None)) if enum else ''}"


def campos(doc, esquema, donde):
    esquema = resolver(doc, esquema)
    if esquema.get("type") == "array":
        esquema = resolver(doc, esquema.get("items", {}))
        donde += "[]"
    hechos = set()
    requeridos = set(esquema.get("required", []))
    for nombre, prop in (esquema.get("properties") or {}).items():
        hechos.add(f"{donde} campo {nombre}: {tipo(doc, prop)}{' (obligatorio)' if nombre in requeridos else ''}")
    if not hechos:
        hechos.add(f"{donde}: {tipo(doc, esquema)}")
    return hechos


def ruta_normal(ruta):
    return re.sub(r"\{[^}]+\}", "{}", ruta)


def operaciones(doc):
    ops = {}
    seguridad_global = doc.get("security")
    for ruta, item in (doc.get("paths") or {}).items():
        comunes = item.get("parameters", [])
        for metodo in METODOS:
            op = item.get(metodo)
            if not op:
                continue
            clave = f"{metodo.upper()} {ruta_normal(ruta)}"
            h = set()
            seg = op.get("security", seguridad_global) or []
            esquemas = sorted({n for req in seg for n in req})
            h.add("seguridad: " + (",".join(esquemas) if esquemas else "ninguna"))
            for p in comunes + op.get("parameters", []):
                p = resolver(doc, p)
                h.add(f"parámetro {p.get('in')} {p.get('name')}: {tipo(doc, p.get('schema', {}))}"
                      f"{' (obligatorio)' if p.get('required') else ''}")
            cuerpo = (op.get("requestBody") or {})
            cuerpo = resolver(doc, cuerpo)
            json_cuerpo = (cuerpo.get("content") or {}).get("application/json")
            if json_cuerpo:
                h |= campos(doc, json_cuerpo.get("schema", {}), "pide")
            for codigo, resp in (op.get("responses") or {}).items():
                h.add(f"responde {codigo}")
                resp = resolver(doc, resp)
                if str(codigo).startswith("2"):
                    json_resp = (resp.get("content") or {}).get("application/json")
                    if json_resp:
                        h |= campos(doc, json_resp.get("schema", {}), f"responde {codigo}")
            ops[clave] = h
    return ops


def main():
    args = sys.argv[1:]
    excluir = None
    mapa = {}
    if "--mapa" in args:
        i = args.index("--mapa")
        for par in args[i + 1].split(";"):
            a, b = (x.strip() for x in par.split("="))
            mapa[a] = b
        del args[i:i + 2]
    if "--excluir" in args:
        i = args.index("--excluir")
        excluir = re.compile(args[i + 1])
        del args[i:i + 2]
    if len(args) != 2:
        print(__doc__)
        return 2
    try:
        contrato, documento = leer(args[0]), leer(args[1])
    except Exception as e:  # noqa: BLE001
        print(f"no se pudo leer un documento: {e}")
        return 2
    ref, otro = operaciones(contrato), operaciones(documento)
    diferencias, adentro = 0, [0]
    print(f"contrato: {args[0]}")
    print(f"documento: {args[1]}")
    if excluir:
        print(f"fuera del cotejo (--excluir {excluir.pattern}): "
              + ", ".join(sorted(k for k in ref if excluir.search(k))))
    for clave in sorted(ref):
        if excluir and excluir.search(clave):
            continue
        destino, sangria = clave, ""
        if clave not in otro:
            print(f"DIFERENCIA {clave}: el documento no tiene la operación")
            diferencias += 1
            if mapa.get(clave) not in otro:
                continue
            destino, sangria = mapa[clave], "  adentro: "
            print(f"  por el mapa declarado, {clave} se mira contra {destino} (lo de adentro no se cuenta aparte):")
        faltan, sobran = sorted(ref[clave] - otro[destino]), sorted(otro[destino] - ref[clave])
        if not faltan and not sobran:
            print(f"{sangria or 'igual      '}{clave}{' igual' if sangria else ''}")
            continue
        for f in faltan:
            print(f"{sangria or 'DIFERENCIA '}{clave}: el contrato dice «{f}» y el documento no")
            diferencias += 0 if sangria else 1
            adentro[0] += 1 if sangria else 0
        for x in sobran:
            print(f"{sangria or 'DIFERENCIA '}{clave}: el documento dice «{x}» y el contrato no")
            diferencias += 0 if sangria else 1
            adentro[0] += 1 if sangria else 0
    extra = sorted(k for k in otro if k not in ref and k not in mapa.values())
    if extra:
        print("fuera del contrato (no cuentan): " + ", ".join(extra))
    print(f"diferencias: {diferencias}" + (f" (y {adentro[0]} adentro, por el mapa declarado)" if mapa else ""))
    return 1 if diferencias else 0


if __name__ == "__main__":
    sys.exit(main())
