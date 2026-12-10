#!/bin/bash
# correr.sh · PdC-6 entera: las mismas pruebas de caja negra contra B (id1-i2) y contra C (id2c-i2), y los cotejos.
# Uso, desde la raíz del clon (hace falta git, docker compose, curl, jq y python3):
#   bash Integracion/Pruebas-De-Concepto/PdC-6-Dos-Metodos/pruebas/correr.sh
# Variables (todas opcionales):
#   TRABAJO            la carpeta de trabajo, FUERA del clon (por omisión, una nueva con mktemp -d)
#   B_EXTRA, C_EXTRA   un archivo compose más para B o para C (por ejemplo, límites de CPU o etiquetas del equipo)
# Ninguno de los dos se levanta desde el clon: cada uno sale de su etiqueta con git archive a la carpeta de trabajo.
# B: ID-1 en id1-i2, proyecto guias-id2-b, API 8382 y panel 8383, imágenes tramos-api:pdc6 y tramos-panel:pdc6.
# C: C-Con-SDD en id2c-i2, proyecto guias-id2c, API 8380 y panel 8381 (compose.c.yaml), imágenes guias-id2c-*.
# Uno después del otro: se levanta, se prueba y se baja con «down -v» antes de levantar el siguiente.
# Las claves de B son de prueba (ILUSTRATIVAS) y se escriben en la carpeta de trabajo, nunca en el clon.
# No sale con error si una prueba da MAL: las cuentas son el resultado. Sale con 1 si algo no se pudo levantar.
set -u
RAIZ=$(git rev-parse --show-toplevel) || exit 2
PDC=$RAIZ/Integracion/Pruebas-De-Concepto/PdC-6-Dos-Metodos
PRUEBAS=$PDC/pruebas
TRABAJO=${TRABAJO:-$(mktemp -d)}
case "$TRABAJO" in "$RAIZ"*) echo "TRABAJO tiene que quedar fuera del clon"; exit 2;; esac
ID1=Integracion/ID-1-Compromiso-Desde-Cero
C_EN_REPO=Integracion/ID-2-Misma-Porcion-B-Y-C/C-Con-SDD
CONTRATO=$RAIZ/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/contrato/tramos-v1.openapi.json
MAPA="POST /api/tramos=POST /tramos;GET /api/tramos/{}=GET /tramos/{};GET /api/tramos=GET /rutas/{}/tramos"
paso() { echo; echo "######## $* · $(date +%T)"; }

paso "0. las dos copias, con git archive, en $TRABAJO"
mkdir -p "$TRABAJO/b" "$TRABAJO/c" "$TRABAJO/i1"
git -C "$RAIZ" archive id1-i2 | tar -x -C "$TRABAJO/b"
git -C "$RAIZ" archive id2c-i2 "$C_EN_REPO" | tar -x -C "$TRABAJO/c" --strip-components=3
git -C "$RAIZ" archive id2c-i1 "$C_EN_REPO" Ejemplos/01-Clean/EJ-N1.11-Esqueleto | tar -x -C "$TRABAJO/i1"
for e in id1-i2 id2c-i1 id2c-i2; do echo "$e: $(git -C "$RAIZ" rev-parse --short "$e^{commit}")"; done
cat > "$TRABAJO/viales.env" <<'VAR'
# Claves de prueba de PdC-6, ILUSTRATIVAS: sólo para esta corrida.
POSTGRES_PASSWORD=pdc6-postgres-solo-prueba
TRAMOS_DUENIO_CLAVE=pdc6-duenio-solo-prueba
TRAMOS_APP_CLAVE=pdc6-app-solo-prueba
API_PUERTO=8382
PANEL_PUERTO=8383
ETIQUETA_ID1=pdc6
VAR
# probar.sh de ID-1 escribe su respuesta en /tmp/respuesta.txt: la copia sólo cambia ese archivo por uno propio, para
# que dos corridas a la vez no se pisen. Lo demás queda igual (el diff lo muestra).
for lado in b c; do
  sed "s|/tmp/respuesta.txt|$TRABAJO/respuesta-$lado.txt|g" "$TRABAJO/b/$ID1/pruebas/probar.sh" > "$TRABAJO/probar-$lado.sh"
done
echo "\$ diff probar.sh probar-b.sh | grep -c '^>'   (líneas cambiadas, todas por /tmp/respuesta.txt)"
diff "$TRABAJO/b/$ID1/pruebas/probar.sh" "$TRABAJO/probar-b.sh" | grep -c '^>'

paso "1. el esqueleto: C en id2c-i1 contra EJ-N1.11 (sin contenedores)"
bash "$PRUEBAS/cotejar-esqueleto.sh" "$TRABAJO/i1/Ejemplos/01-Clean/EJ-N1.11-Esqueleto" "$TRABAJO/i1/$C_EN_REPO"
echo "salió con $?"

paso "2. el cotejo del contrato, en verde y en rojo (sin contenedores)"
bash "$PRUEBAS/calibrar-cotejo.sh"; echo "salió con $?"

paso "3. el contrato escrito de C (specs/001-alta-tramo/contracts/openapi.yaml) contra el de EJ-N3.6"
python3 "$PRUEBAS/cotejar-contrato.py" "$CONTRATO" "$TRABAJO/c/specs/001-alta-tramo/contracts/openapi.yaml" \
  --excluir bacheo --mapa "$MAPA"; echo "salió con $?"

paso "4. ¿la C leyó a B? Las sesiones con el agente que están en el clon (sin contenedores)"
SESIONES=()
for d in "$RAIZ"/Ejemplos/05-SDD/*/sesiones "$RAIZ/$C_EN_REPO"/sesiones/*/; do [ -d "$d" ] && SESIONES+=("${d%/}"); done
(cd "$RAIZ" && bash "$PRUEBAS/leyo-a-b.sh" "${SESIONES[@]#$RAIZ/}"); echo "salió con $?"

FALLO=0
# ---------------------------------------------------------------- B
paso "5. B: levantar ID-1 en id1-i2"
cd "$TRABAJO/b/$ID1" || exit 1
export COMPOSE_PROJECT_NAME=guias-id2-b
COMPOSE_FILE=compose.yaml; [ -n "${B_EXTRA:-}" ] && COMPOSE_FILE=$COMPOSE_FILE:$B_EXTRA; export COMPOSE_FILE
DCB=(docker compose --env-file "$TRABAJO/viales.env")
bajar_b() { "${DCB[@]}" down -v 2>&1 | tail -n 3; }
"${DCB[@]}" build 2>&1 | tail -n 5
"${DCB[@]}" up -d --wait 2>&1 | tail -n 8 || FALLO=1
"${DCB[@]}" ps --format '{{.Name}} {{.Image}} {{.Status}}'
if [ $FALLO -eq 0 ]; then
  paso "6. B: probar.sh de ID-1"
  bash "$TRABAJO/probar-b.sh" 8382 8383 "$TRABAJO/viales.env"; echo "salió con $?"
  paso "7. B: caja-negra.sh, el contrato de EJ-N3.6 (B no emite credencial: va un token cualquiera, que no mira)"
  bash "$PRUEBAS/caja-negra.sh" http://127.0.0.1:8382 token-sin-firma-pdc6; echo "salió con $?"
  paso "8. B: el documento OpenAPI que publica"
  echo "\$ curl -s -o b-servido.json -w '%{http_code}' http://127.0.0.1:8382/openapi/v1.json"
  curl -s -o "$TRABAJO/b-servido.json" -w 'HTTP %{http_code}\n' http://127.0.0.1:8382/openapi/v1.json
fi
paso "9. B: bajar"
bajar_b
[ $FALLO -eq 0 ] || { echo "B no se pudo levantar"; exit 1; }

# ---------------------------------------------------------------- C
paso "10. C: levantar C-Con-SDD en id2c-i2"
cd "$TRABAJO/c" || exit 1
export COMPOSE_PROJECT_NAME=guias-id2c
COMPOSE_FILE=compose.yaml:$PDC/compose.c.yaml; [ -n "${C_EXTRA:-}" ] && COMPOSE_FILE=$COMPOSE_FILE:$C_EXTRA
export COMPOSE_FILE
DCC=(docker compose)
bajar_c() { "${DCC[@]}" down -v 2>&1 | tail -n 3; }
"${DCC[@]}" build 2>&1 | tail -n 5
"${DCC[@]}" up -d --wait 2>&1 | tail -n 8 || FALLO=1
"${DCC[@]}" ps --format '{{.Name}} {{.Image}} {{.Status}}'
if [ $FALLO -eq 0 ]; then
  echo "\$ curl http://127.0.0.1:8380/openapi/v1.json   (hasta que conteste, como máximo 300 s: la API migra al arrancar)"
  INICIO=$SECONDS; CONTESTO=no
  for i in $(seq 1 300); do
    curl -sf -o "$TRABAJO/c-servido.json" http://127.0.0.1:8380/openapi/v1.json && { CONTESTO=si; break; }; sleep 1
  done
  echo "contestó: $CONTESTO, a los $((SECONDS - INICIO)) s"
  echo "\$ docker compose logs -t api | grep -iE 'migra|retry|reintent|fail|error|exception|listening' | head -n 20"
  "${DCC[@]}" logs -t --no-log-prefix api 2>&1 | grep -iE 'migra|retry|reintent|fail|error|exception|listening' | cut -c1-220 | head -n 20
  [ $CONTESTO = si ] || FALLO=1
fi
if [ $FALLO -eq 0 ]; then
  paso "11. C: las rutas de partida (C no da de alta rutas: su quickstart las carga con psql)"
  echo "\$ psql -U tramos -d tramos -c \"INSERT INTO rutas (codigo) VALUES ('RN9998'), ('RN9999');\""
  "${DCC[@]}" exec -T db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9998'), ('RN9999');"
  echo "\$ curl -X POST http://127.0.0.1:8380/desarrollo/tokens -d '{\"usuario\":\"pdc6.carga\",\"rol\":\"carga\"}'"
  TOKEN=$(curl -s -X POST http://127.0.0.1:8380/desarrollo/tokens -H 'Content-Type: application/json' \
    -d '{"usuario":"pdc6.carga","rol":"carga"}' | jq -r '.token // empty')
  if [ -n "$TOKEN" ]; then echo "token: recibido, ${#TOKEN} caracteres (no se muestra)"; else echo "token: NO RECIBIDO"; fi
  paso "12. C: probar.sh de ID-1, sin credencial, tal cual"
  bash "$TRABAJO/probar-c.sh" 8380 8381 "$TRABAJO/viales.env"; echo "salió con $?"
  paso "13. C: probar.sh de ID-1, con la credencial en cada pedido (con-token/curl antes en el PATH)"
  TOKEN_PDC6=$TOKEN PATH=$PRUEBAS/con-token:$PATH bash "$TRABAJO/probar-c.sh" 8380 8381 "$TRABAJO/viales.env"
  echo "salió con $?"
  paso "14. C: caja-negra.sh, el contrato de EJ-N3.6, con el token de C"
  bash "$PRUEBAS/caja-negra.sh" http://127.0.0.1:8380 "$TOKEN"; echo "salió con $?"
  paso "15. C: el documento OpenAPI que publica, contra el contrato de EJ-N3.6"
  python3 "$PRUEBAS/cotejar-contrato.py" "$CONTRATO" "$TRABAJO/c-servido.json" --excluir bacheo --mapa "$MAPA"
  echo "salió con $?"
fi
paso "16. C: bajar"
bajar_c
[ $FALLO -eq 0 ] || { echo "C no se pudo levantar"; exit 1; }
exit 0
