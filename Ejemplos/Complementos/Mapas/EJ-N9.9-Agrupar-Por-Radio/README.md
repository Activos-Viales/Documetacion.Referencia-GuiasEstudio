# EJ-N9.9 · Agrupar observaciones por radio

Ejemplo puntual del complemento de Mapas y GIS, capítulo U-N9.5 (T-N9.5.3). Opcional. Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- **Qué dos observaciones son el mismo bache:** las cercanas *y* de la misma clasificación. Con GPS, a menos de un radio; ubicadas por mojón, si coinciden en ruta, progresiva y clasificación.
- **El radio es un parámetro** (50 m por defecto, un supuesto a calibrar): la misma consulta con 20 m da otros grupos.
- **El agrupamiento encadena:** tres observaciones a 40 m una de otra quedan juntas aunque las de los extremos estén a 80 m.
- **El aviso por cercanía:** a 299 m de una zona de interés con aviso a 300 m, avisa; a 301 m, no.
- **Fallas provocadas:** el radio en grados (4326), sin separar por clasificación, y las observaciones por mojón, que no tienen geometría y quedan sin grupo.

Los datos y los sistemas de referencia son ILUSTRATIVOS (ver `SALIDA.md` §1). Ningún valor (50 m, 300 m) es una norma.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `correr.sh` | Lo del anfitrión: un contenedor de PostGIS sin red, y el digest de la imagen |
| `paso.sh` | Lo que corre dentro: arranca PostgreSQL, corre los cuatro SQL y lo apaga |
| `src/capas.sql` | El tramo, las observaciones, la zona de interés y las posiciones del agente |
| `src/agrupar.sql` | La función `grupos(radio_m)`, las distancias, los grupos con 50, 20 y 100 m, y el aviso |
| `src/fallas.sql` | Las fallas provocadas |
| `tests/comprobar.sql` | Las comprobaciones: si una no se cumple, `psql` termina con error |
| `SALIDA.md` | La salida capturada, con la imagen, su digest y la fecha |

## Precondiciones

- Docker Engine y la imagen `postgis/postgis:18-3.7` (etiqueta fija, nunca `latest`).
- No hace falta .NET.

## Cómo se corre

Desde la raíz del repo de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.9-Agrupar-Por-Radio/correr.sh
```

## Resultado

Ver `SALIDA.md`: con 50 m, `{1,2}`, `{3}`, `{4,5,6}`, `{7}` y, por mojón, `{8,9}`, `{10}`, `{11}`; con 20 m, ninguna observación con GPS queda con otra.
