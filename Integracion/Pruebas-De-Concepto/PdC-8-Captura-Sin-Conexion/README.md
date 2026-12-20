# PdC-8 · Captura sin conexión: un toque, un envío y el autor del token

**Qué prueba.** Que un toque crea el hallazgo sin señal, que se envía una vez y que el autor sale del token. Junta dos ejemplos de la guía 7 en una sola corrida:

- EJ-N13.12: el contenido de la app en Chromium, con el puente simulado de UICascaron `v0.5.3`;
- EJ-N13.14: el receptor en ASP.NET Core, con la clave de idempotencia de cada envío.

Sin señal, el hallazgo queda en el outbox del teléfono con su clave. Con señal, el outbox se vacía. El cuerpo que salió del outbox llega dos veces al receptor y deja un solo registro, a nombre del `sub` del token.

**Estado:** corrida el 2026-12-20, de 10:36 a 10:37 (hora de Argentina), con su salida en [`SALIDA.md`](SALIDA.md). Los datos son ILUSTRATIVOS.

**El criterio.** Pasa si, en una misma corrida, se cumplen las cuatro cosas:

1. sin señal, pasada la ventana de deshacer, el outbox tiene una fila, y la lista del día dice «guardado en el teléfono»;
2. con señal, el outbox queda en 0;
3. el cuerpo armado con el sobre del contenido y la clave de la fila del outbox, mandado dos veces, da `201 Created` «nuevo» y después `200 OK` «repetido», con la misma `recibidoEl`;
4. `GET /envios` lista un solo registro, con autor `agente.norte`, el `sub` del token, y el cuerpo no trae autor.

**Qué la pasaría sin validar, y qué hace esta PdC.**

| Lo que la pasaría | Por qué engaña | Qué hace esta PdC |
| --- | --- | --- |
| Un cuerpo escrito a mano a la medida del receptor | Prueba el receptor, no lo que manda la app | Toma el sobre que mandó el contenido al puente y la clave de la fila del outbox (`cuerpo.json`) |
| Un receptor que siempre responde 201 | El reenvío pasaría como alta nueva | La segunda vez tiene que dar 200 «repetido», y `GET /envios`, un registro |
| Un receptor que toma el autor del cuerpo | Cualquiera firmaría por otro | El cuerpo no trae autor; EJ-N13.14 suma la prueba `El_autor_sale_del_token_aunque_el_cuerpo_traiga_otro` |
| Un contenido que manda directo, sin outbox | Sin señal se perdería el hallazgo | Sin señal la fila tiene que estar en el outbox y la lista tiene que decir «guardado en el teléfono» |

**Lo que no prueba.**

- **El salto del outbox al receptor.** El puente simulado vacía el outbox al volver la señal, pero no manda nada al servidor: el cuerpo va por `curl`, con la clave del outbox. En un teléfono, queda SIN VERIFICAR.
- **La ubicación** es A CONSTRUIR: la `v0.5.3` no trae esa capacidad, y el sobre llega sin `ubicacion`.
- **La foto.** La ruta de fotos del receptor se prueba aparte, en EJ-N13.14 («La ruta de fotos»).
- **El receptor dentro de la API de la guía 1** es A CONSTRUIR: esta PdC usa el receptor aparte de EJ-N13.14.

**Cómo se corre** (desde la raíz de este repositorio; sólo hace falta Docker):

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git ../UICascaron && git -C ../UICascaron checkout -q v0.5.3
mkdir -p ../lector && cd ../lector
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.3
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd -
Ejemplos/07-Movil/EJ-N13.12-Un-Toque/tests/correr.sh ../UICascaron ../lector/GuiaMovil
```

`dotnet new install` baja la plantilla de GitHub Packages, que pide un token también para paquetes públicos (`wiki/Instalar-los-paquetes.md` de UICascaron en `v0.5.3`, §1; la guía 7, T-N13.1.2, parte 4). Ese camino queda SIN VERIFICAR: la corrida usó un feed local, armado con `Demo/scripts/paquetes.sh salida/feed` y pasado con `--add-source` (`SALIDA.md`, §3).

`correr.sh` publica el contenido, corre el recorrido en Chromium (pasos 1 y 2 del criterio) y levanta el receptor de EJ-N13.14 con un token de `agente.norte` para mandar el cuerpo dos veces (pasos 3 y 4). Las órdenes de la corrida y sus diferencias están en `SALIDA.md`.
