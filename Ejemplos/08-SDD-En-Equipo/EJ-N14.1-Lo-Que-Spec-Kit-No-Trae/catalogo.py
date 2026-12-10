# EJ-N14.1 · Lee un catálogo de extensiones de Spec Kit por la entrada estándar y lista las entradas
# que nombran alguno de los términos en su nombre, su descripción o sus etiquetas.
# Uso: git show v1.4.9:extensions/catalog.community.json | python3 catalogo.py extensions/catalog.community.json
import json
import sys

TERMINOS = ["sprint", "scrum", "product owner", "backlog", "assign", "elicit", "interview"]
nombre = sys.argv[1]
ext = json.load(sys.stdin)["extensions"]
con_clave = sum(1 for v in ext.values() if "verified" in v)
verificadas = sum(1 for v in ext.values() if v.get("verified") is True)
print("--- %s: %d extensiones; traen la clave verified: %d; con verified=True: %d" % (nombre, len(ext), con_clave, verificadas))
for clave, v in sorted(ext.items()):
    texto = " ".join([v.get("name", ""), v.get("description", ""), " ".join(v.get("tags", []))]).lower()
    hay = [t for t in TERMINOS if t in texto]
    if hay:
        print("%s | %s | verified=%s | términos: %s | %s" % (clave, v.get("name"), v.get("verified"), ", ".join(hay), v.get("description")))
