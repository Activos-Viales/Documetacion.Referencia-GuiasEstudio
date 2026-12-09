# EJ-N6.12 · Respaldo y restauración sobre el servicio y el volumen del sistema en Compose

Ejemplo puntual del complemento de Entorno, capítulo U-N6.5 (T-N6.5.3). Estado: construido y corrido el 2026-12-09.

## Qué demuestra

Lo que Compose suma al volcado y la restauración de la guía 1 (EJ-N2.12), sobre el sistema de ID-1 (`Integracion/ID-1-Compromiso-Desde-Cero/`, EJ-N6.11):

- El volcado sale del servicio `db` con `docker compose exec`, y el archivo queda fuera del contenedor y del repositorio.
- **El respaldo se prueba antes de necesitarlo:** se restaura en una base de prueba del mismo servicio y se mira que el tramo esté.
- `docker compose down -v` borra el volumen: la base se pierde. El siguiente `up` crea una base nueva, que ya trae las cuentas, el esquema y las zonas y rutas, porque los guiones de inicio del servicio corren otra vez. El tramo dado de alta no está.
- **Falla provocada:** restaurar el volcado encima de esa base nueva falla, porque los objetos ya existen.
- La restauración que sirve: la API se detiene, la base se recrea vacía con su dueña y se restaura el volcado. Los dueños y los permisos quedan iguales a los de antes, y la API vuelve a consultar y a dar de alta con su cuenta.

La evidencia de la restauración en un contenedor limpio con los permisos intactos, y la falla de restaurar sin las cuentas, son de EJ-N2.12 (`Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/`). Este ejemplo no las repite: aquí las cuentas existen porque las crea el servicio.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `restaurar.sh` | Los pasos, con la orden de cada uno y su salida |
| `SALIDA.md` | La salida de la corrida |

## Precondiciones

- El sistema de ID-1 levantado, con el tramo `RN99990040` dado de alta (`pruebas/probar.sh` de ID-1).
- El archivo de variables de ID-1, fuera del repositorio.
- Una carpeta para el respaldo, también fuera del repositorio.

## Cómo se corre

Desde la raíz del repositorio:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.12/restaurar.sh ../viales.env ../respaldo
```

El guion muestra cada orden antes de correrla, con `docker compose --env-file "$ENVF"`, donde `$ENVF` es el archivo de variables. Al terminar, el sistema queda levantado con la base restaurada; se apaga con `docker compose --env-file ../viales.env down` desde la carpeta de ID-1.

**Cuidado:** el paso 3 corre `down -v`, que borra el volumen con la base. Se corre sólo sobre una base de prueba, o después de comprobar el respaldo (paso 2).

## Datos

Los tramos `RN99990040` y `RN99990050` y las zonas y rutas del conjunto de ejemplo del caso de estudio. ILUSTRATIVOS.

## Lo que no muestra

- El respaldo programado, su retención y su copia fuera del equipo.
- La restauración en otra computadora.
