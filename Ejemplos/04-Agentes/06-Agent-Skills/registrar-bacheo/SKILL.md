---
name: registrar-bacheo
description: Registra un bacheo nuevo en el inventario de activos viales (datos/inventario.json), con su tramo, progresiva, área, estado Detectado, fecha de alta y autor, después de validar las reglas del caso y de que la persona confirme. Usala cuando pidan anotar, cargar o registrar un bache o un bacheo sobre un tramo, por ejemplo «anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020».
metadata:
  ejemplo: "EJ-N11.15"
  datos: "ILUSTRATIVO"
---

# Registrar un bacheo

Agregás un bacheo a `datos/inventario.json`, en la raíz del proyecto. Es la única skill del asistente que escribe: por eso valida antes y pide confirmación. El formato del registro y las reglas están en [references/formato-del-registro.md](references/formato-del-registro.md); leelo antes del paso 2.

## Pasos

1. **Los datos del pedido.** Hacen falta tres: el código del tramo, la progresiva en km y el área en m². Si falta alguno, preguntalo; no lo inventes. «El mismo tramo» se refiere al último tramo nombrado en la conversación.
2. **Las reglas.** Leé `datos/inventario.json` y comprobá las reglas de `references/formato-del-registro.md`: el tramo existe, la progresiva está dentro del tramo y el área es mayor que cero. Si una falla, no escribas nada: decí cuál falló y por qué.
3. **La confirmación.** Mostrá el bacheo que vas a agregar, en una línea, y esperá que la persona diga que sí.
4. **El registro.** Agregá un objeto al final de `bacheos`, con la forma del archivo de referencia: un `id` nuevo, `estado` `Detectado`, `fechaAlta` con la fecha y la hora de ahora y `autorAlta` con el nombre de la cuenta de quien pidió. Si no sabés quién pidió, preguntalo.
5. **Lo demás no se toca.** No cambies ni reordenes los otros bacheos ni los tramos, y dejá el archivo como JSON válido.
6. **El aviso.** Decí qué quedó registrado: tramo, progresiva, área e `id`.

## Ejemplo

Pedido: «Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.»

```text
Voy a registrar: tramo RN99990020, km 3,2, 0,60 m², Detectado. ¿Confirmás?
```

Con el sí, el objeto que se agrega es como el del ejemplo de `references/formato-del-registro.md`.

## Casos borde

- **La progresiva con punto o con coma** («3.2» o «3,2»): es la misma; en el JSON va con punto.
- **Una progresiva fuera del tramo** (km 13 en `RN99990020`, que va de 0 a 12,5): no se registra; decí entre qué progresivas tiene que estar.
- **Un área de cero o negativa**: no se registra.
- **Un bacheo que parece repetido** (mismo tramo y misma progresiva que uno detectado): avisalo y preguntá si es otro.
- **Un pedido de marcar un bacheo como reparado**: no es esta skill, que sólo da de alta.
