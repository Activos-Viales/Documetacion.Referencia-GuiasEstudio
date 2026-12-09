# EJ-N9.2 · El largo del tramo, en grados y en metros

Ejemplo puntual del complemento de Mapas y GIS, capítulo U-N9.2 (T-N9.2.1 a T-N9.2.3). Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- **Un tipo de geometría por capa** (T-N9.2.1): el tramo es una línea y el bacheo, un punto, cada uno en su tabla. Sumar un tipo de elemento es sumar una capa. La columna rechaza el tipo equivocado.
- **Progresiva frente a geometría** (T-N9.2.2): el largo por progresivas y el largo del dibujo son datos distintos y pueden no coincidir; ubicar un kilómetro sobre el dibujo depende de la regla que se elija. El ejemplo muestra la diferencia; la regla se escribe en el diccionario.
- **El sistema de referencia** (T-N9.2.3): en EPSG:4326 el largo sale en grados (0,05); en metros, con EPSG:5348 o con `geography`. La columna rechaza otro sistema.

Los datos y los sistemas de referencia son ILUSTRATIVOS (ver `SALIDA.md` §1).

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `correr.sh` | Lo del anfitrión: un contenedor de PostGIS sin red, y el digest de la imagen |
| `paso.sh` | Lo que corre dentro: arranca PostgreSQL, corre los cuatro SQL y lo apaga |
| `src/capas.sql` | Las capas `tramo` y `bacheo` y los datos del caso |
| `src/medir.sql` | Las medidas: sistemas, largos, progresivas, el km 3,25, distancias, cruce y la capa nueva |
| `src/fallas.sql` | Las fallas provocadas: tipo y sistema equivocados, y la línea sin sistema |
| `tests/comprobar.sql` | Las comprobaciones: si una no se cumple, `psql` termina con error |
| `SALIDA.md` | La salida capturada, con la imagen, su digest y la fecha |

## Precondiciones

- Docker Engine y la imagen `postgis/postgis:18-3.7` (etiqueta fija, nunca `latest`).
- No hace falta .NET.

## Cómo se corre

Desde la raíz del repo de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/correr.sh
```

## Resultado

Ver `SALIDA.md`: 5.095,457 m en 5348 y 5.094,459 m con `geography`, contra 0,0539 «de largo» en 4326.
