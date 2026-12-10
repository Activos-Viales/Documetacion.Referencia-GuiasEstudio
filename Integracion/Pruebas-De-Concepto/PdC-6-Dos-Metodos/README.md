# PdC-6 · Dos métodos: qué se puede comparar con la misma vara

**Qué demuestra.** Que una comparación entre el método tradicional (línea B) y el desarrollo guiado por especificaciones (línea C) sólo vale si se miran sus ejes antes de contar. Pasa las mismas pruebas de caja negra por las dos API del alta de tramos, B en la etiqueta `id1-i2` y C en `id2c-i2`, y coteja corriendo dos ejes que la comparación supone fijos: el esqueleto y el contrato. El resultado: **el esqueleto quedó fijo y el contrato no.** Por eso las mismas pruebas no cuentan defectos de comportamiento de C: chocan antes con su forma. La comparación que usa estos resultados está en [`../../ID-2-Misma-Porcion-B-Y-C/Comparacion.md`](../../ID-2-Misma-Porcion-B-Y-C/Comparacion.md).

**Estado:** corrida el 2026-12-09, de 22:48 a 22:49 (hora de Argentina), con su salida en [`SALIDA.md`](SALIDA.md).

Los datos son ILUSTRATIVO: el conjunto de ejemplo del caso. Las claves de B son de prueba y se escriben fuera del clon.

**Qué comparaciones malas la pasarían, y con qué se combina cada una.**

| Una comparación mala | Por qué engaña | Qué hace esta PdC |
| --- | --- | --- |
| La que sólo mide tiempo | Quien hace B primero llega a C conociendo el dominio | No mide tiempos. La comparación los lee junto con los defectos y declara el orden |
| La que cuenta defectos con una vara distinta para cada lado | Cada línea se aprueba con sus propias pruebas | Las mismas pruebas contra las dos API: el contrato de EJ-N3.6 por HTTP (`caja-negra.sh`) y `pruebas/probar.sh` de ID-1 |
| La que da los ejes por fijos sin mirarlos | Si un eje cambió, la diferencia no es sólo del método | Coteja el esqueleto (los proyectos y referencias de C en `id2c-i1` contra EJ-N1.11) y el contrato (el OpenAPI de C contra el de EJ-N3.6). El cotejo del contrato se ve fallar una vez a propósito, con una ruta cambiada en una copia temporal |
| La C que leyó a B | Si el agente de C vio el código de B, C no es independiente | Busca términos de B y de la guía 1 en las sesiones del agente copiadas al clon (`leyo-a-b.sh`) |

**Qué junta.**

| Pieza | Qué aporta | Cómo entra |
| --- | --- | --- |
| ID-1 en `id1-i2` | La línea B: E1 integrado, con su `compose.yaml` y `pruebas/probar.sh` | Con `git archive`, a una carpeta fuera del clon |
| `C-Con-SDD/` en `id2c-i2` | La línea C: E1 con la spec 001 convergida | Igual, más `compose.c.yaml` de esta carpeta, que sólo cambia los puertos |
| `C-Con-SDD/` en `id2c-i1` y EJ-N1.11 | El eje del esqueleto | Igual, sin contenedores |
| EJ-N3.6 | El contrato OpenAPI del tramo, `contrato/tramos-v1.openapi.json` | Por su ruta en el clon |

**Temas.** T-N8.1.1 (tradicional frente a SDD, en la guía 5) <!-- etapa 6: enlace a T-N8.1.1 --> y U-N3.2 (el contrato OpenAPI, en la guía 1) <!-- etapa 6: enlace a U-N3.2 -->. La teoría está en esos temas; acá sólo va la prueba.

**Qué hay en esta carpeta.**

| Archivo | Qué es |
| --- | --- |
| `pruebas/correr.sh` | Todo: saca B y C de sus etiquetas, los levanta uno después del otro, corre las pruebas y los baja con `down -v` |
| `pruebas/caja-negra.sh` | El contrato de EJ-N3.6 pedido por HTTP: códigos de respuesta, credencial y tipos |
| `pruebas/cotejar-contrato.py` | Compara un contrato con otro, o con el documento que publica la API; `--mapa` declara rutas equivalentes |
| `pruebas/calibrar-cotejo.sh` | El rojo: el contrato contra sí mismo (0 diferencias) y contra una copia con una ruta cambiada (1) |
| `pruebas/cotejar-esqueleto.sh` | Proyectos, referencias, marco y paquetes de dos soluciones |
| `pruebas/leyo-a-b.sh` | La búsqueda en las sesiones del agente |
| `pruebas/con-token/curl` | Un envoltorio de `curl` que agrega la credencial de C a cada pedido, para pasar `probar.sh` con ella |
| `compose.c.yaml` | Los puertos de C por variable (8380 y 8381), sólo en `127.0.0.1`, y la base sin publicar |
| `SALIDA.md` | La salida completa de la corrida |

**Precondiciones.** `git`, Docker con Compose, `curl`, `jq` y `python3`; las imágenes `postgis/postgis:18-3.7`, `mcr.microsoft.com/dotnet/sdk:10.0.403` y `mcr.microsoft.com/dotnet/aspnet:10.0.14`; los puertos 8380 a 8383 libres; un clon con las etiquetas `id1-i2`, `id2c-i1` e `id2c-i2`.

**Cómo se corre.** Desde la raíz del clon:

```bash
bash Integracion/Pruebas-De-Concepto/PdC-6-Dos-Metodos/pruebas/correr.sh
```

`TRABAJO` elige la carpeta de trabajo, que tiene que quedar fuera del clon (si no se da, se crea una con `mktemp -d`). El guion no sale con error cuando una prueba da MAL, porque las cuentas son el resultado; sale con 1 si algo no se pudo levantar. Las imágenes quedan: se borran con `docker image rm tramos-api:pdc6 tramos-panel:pdc6 guias-id2c-api guias-id2c-panel`. Los pasos sin contenedores se corren sueltos, como dice `SALIDA.md`, sección 6.

**Resultado esperado** (`SALIDA.md`, sección 2):

| Qué se mira | B (`id1-i2`) | C (`id2c-i2`) |
| --- | --- | --- |
| El esqueleto | — | Igual a EJ-N1.11: 10 proyectos y 10 referencias |
| El cotejo del contrato, calibrado | 0 diferencias contra sí mismo; 1 con la ruta cambiada: **se ve en rojo** | |
| El contrato de C contra el de EJ-N3.6 | — | Las tres operaciones del tramo en otra ruta; con el mapa, 34 diferencias más |
| `probar.sh` de ID-1 | 34 bien, 0 MAL | 4 bien, 30 MAL |
| `caja-negra.sh` | 16 bien, 6 MAL | 3 bien, 19 MAL |
| El documento OpenAPI que publica | Ninguno: 404 | Las mismas tres rutas distintas |
| Términos de B en las sesiones de C | — | 0 en 46 archivos |

**Cómo se leen las cuentas.**
- Las 6 MAL de B son del contrato: cinco porque en I2 la API todavía no pide credencial (llega en I4) y una porque acepta `"50"` (texto) donde el contrato pide un número.
- Las MAL de C son un 404 o una cuenta de base que C no tiene: C publica el tramo en `/tramos` y sus tablas tienen otros nombres. **No son defectos de C.**
- Algunas «bien» de C pasan con un 404 («un Id que no existe: 404»): una API que responde 404 a todo las pasaría. La salida las marca para que no cuenten.

**Lo que no es.**
- No compara el comportamiento de C con su propia forma. Haría falta pasar las mismas comprobaciones por un mapa declarado de rutas y campos, y eso no se corrió.
- No mide tiempos, ni el bacheo: ninguna de las dos etiquetas lo tiene.
- Los datos de partida no son iguales: B arranca con el conjunto de ejemplo y C con dos rutas.
- «La C que leyó a B» es una búsqueda por texto en lo que se copió de las sesiones: lo que el agente leyó y no quedó en la transcripción no se ve. La copia cambió las rutas locales por un marcador, así que una lectura de B por su ruta tampoco se vería; en los registros crudos de las sesiones, que no se publican, la misma búsqueda no encontró nada. El control positivo corrió: una lectura de B por su ruta relativa, plantada en una copia de las sesiones, da positivo, y sin ella, 0 (`SALIDA.md`, sección 4).
