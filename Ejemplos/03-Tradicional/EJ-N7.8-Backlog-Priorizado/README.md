# EJ-N7.8 · Backlog priorizado: compromiso, Bloques y horizonte

**Qué demuestra.** Cómo queda el Product Backlog del caso cuando se ordena como pide el Plan de Trabajo de la PPS: el compromiso, los Bloques 1, 2 y 3 del alcance de ampliación y las etapas del horizonte, con los tres incrementos. Se ve lo que dice la Scrum Guide: «The Product Backlog is an emergent, ordered list of what is needed to improve the product.» Arriba están las historias con criterios; abajo, ítems cada vez menos detallados. La lista dice también qué demuestra cada incremento y dónde una dependencia le gana al valor.

**Tema que lo usa:** T-N7.5.1 (Product Backlog). La columna «Refinamiento» se lee con T-N7.5.2 y la tabla de incrementos, con T-N7.5.3.

**Es un documento, no código.** La carpeta trae este `README.md`, el documento `Backlog-Priorizado.md` y `SALIDA.md`, sin `src/` ni `tests/`. No se ejecuta nada: `SALIDA.md` registra la verificación del documento contra la lista de abajo.

## Precondiciones

- Las historias HC-1 a HC-9 del caso de estudio (`01-Marco-De-Referencia/Caso-De-Estudio.md`, sección 3.2). Escribirlas se aprende en U-N7.3.
- Para leer «Depende de»: las tareas por capa de una historia (U-N7.4).

## Cómo se verifica

Desde esta carpeta, con `grep` y `awk` (Linux, macOS o Git Bash en Windows):

```bash
# 1. Cada fila de la lista tiene uno de los cinco lugares
awk -F'|' '$2 ~ /^ [0-9]+ $/ {print $4}' Backlog-Priorizado.md | sort | uniq -c
# 2. Los lugares van en orden: ningún ítem queda arriba de uno de un lugar anterior
awk -F'|' '$2 ~ /^ [0-9]+ $/ {gsub(/^ | $/,"",$4); r["Compromiso"]=1; r["Bloque 1"]=2; r["Bloque 2"]=3; r["Bloque 3"]=4; r["Horizonte"]=5; if (!($4 in r)) {print "lugar desconocido en", $2; m=1} else if (r[$4]<u) {print "fuera de orden:", $2, $4; m=1}; u=r[$4]} END {exit m}' Backlog-Priorizado.md && echo "orden: bien"
# 3. Las nueve historias del caso están en la lista, cada una una sola vez
awk -F'|' '$2 ~ /^ [0-9]+ $/' Backlog-Priorizado.md | grep -o 'HC-[0-9]' | sort | uniq -c
# 4. Ninguna dependencia apunta a un ítem de más abajo
awk -F'|' '$2 ~ /^ [0-9]+ $/ {n=$2+0; s=$7; while (match(s, /[0-9]+/)) {d=substr(s,RSTART,RLENGTH)+0; if (d>=n) {print "depende de uno posterior:", n, "->", d; m=1}; s=substr(s,RSTART+RLENGTH)}} END {exit m}' Backlog-Priorizado.md && echo "dependencias: bien"
```

## Resultado esperado

- Orden 1: 9 Compromiso, 8 Bloque 1, 8 Bloque 2, 7 Bloque 3 y 5 Horizonte.
- Orden 2: «orden: bien».
- Orden 3: HC-1 a HC-9, una vez cada una.
- Orden 4: «dependencias: bien».

Si movés un ítem del Bloque 3 arriba del Bloque 1, la orden 2 lo señala y termina con código 1. `SALIDA.md` muestra esa falla.

## Lista de verificación

1. Cada ítem tiene orden, lugar, incremento, refinamiento y dependencias.
2. Los lugares son sólo cinco y van en orden: Compromiso, Bloque 1, Bloque 2, Bloque 3 y Horizonte.
3. El compromiso es el 1.º incremento; los Bloques 1 y 2, el 2.º y el 3.º; el Bloque 3 y el horizonte no tienen incremento.
4. Las historias del compromiso son HC-1 a HC-9, con criterios en el caso; las de los Bloques 1 y 2 sólo están listadas, con su título. La tarea 2 del Plan pide además su criterio principal: aquí falta, y escribirlo es el ejercicio de T-N7.5.2.
5. «Depende de» lleva sólo números de fila, y ninguna dependencia apunta hacia abajo.
6. Los tipos de elemento siguen el orden del organismo, y el recorte se lee de abajo hacia arriba.
7. Las citas del Plan de Trabajo y de la Scrum Guide son textuales.

## Fuentes

- Plan de Trabajo de la PPS: tareas 2 y 4, §2.3 (alcance), §7 (cronograma), Anexo A.5 (etapas del horizonte) y Anexo D.2 (reparto y orden de integración).
- Scrum Guide, November 2020: https://scrumguides.org/scrum-guide.html (consultada el 2026-12-09), CC BY-SA 4.0.
- El caso de estudio, sección 3.2 (las historias HC-1 a HC-9, con datos ILUSTRATIVOS).
