#!/bin/bash
# calibrar-cotejo.sh · el cotejo del contrato, visto en verde y en rojo una vez (una prueba que no se vio fallar no cierra).
# Uso: bash calibrar-cotejo.sh
#   1. el contrato contra sí mismo: tiene que dar 0 diferencias y salir con 0;
#   2. una copia del contrato en una carpeta temporal, con una ruta cambiada (/api/tramos/{id} pasa a /api/tramo/{id}):
#      tiene que dar la diferencia y salir con 1.
# Sale con 0 sólo si los dos pasos dieron lo esperado.
set -u
AQUI=$(cd "$(dirname "$0")" && pwd)
CONTRATO=$AQUI/../../../../Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/contrato/tramos-v1.openapi.json
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT
NO_ESPERADOS=0
echo "\$ python3 cotejar-contrato.py contrato contrato --excluir bacheo"
python3 "$AQUI/cotejar-contrato.py" "$CONTRATO" "$CONTRATO" --excluir bacheo; rc=$?
echo "salió con $rc (se espera 0)"; [ $rc -eq 0 ] || NO_ESPERADOS=$((NO_ESPERADOS + 1))
echo; echo "\$ jq '.paths |= with_entries(.key |= sub(\"^/api/tramos/[{]id[}]\$\"; \"/api/tramo/{id}\"))' contrato > copia"
jq '.paths |= with_entries(.key |= sub("^/api/tramos/[{]id[}]$"; "/api/tramo/{id}"))' "$CONTRATO" > "$T/copia.json"
diff <(jq -r '.paths | keys[]' "$CONTRATO") <(jq -r '.paths | keys[]' "$T/copia.json")
echo; echo "\$ python3 cotejar-contrato.py contrato copia --excluir bacheo"
python3 "$AQUI/cotejar-contrato.py" "$CONTRATO" "$T/copia.json" --excluir bacheo; rc=$?
echo "salió con $rc (se espera 1)"; [ $rc -eq 1 ] || NO_ESPERADOS=$((NO_ESPERADOS + 1))
echo; echo "resultados no esperados: $NO_ESPERADOS"
[ $NO_ESPERADOS -eq 0 ]
