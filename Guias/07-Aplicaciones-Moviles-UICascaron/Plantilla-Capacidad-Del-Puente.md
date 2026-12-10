# Capacidad del puente — <pantalla u operación>

<!--
  Plantilla de la guía 7 (Aplicaciones móviles con UICascaron). Se usa cada vez que una pantalla del contenido
  le pide algo nuevo al teléfono, o que el contenedor nativo suma una operación al puente.
  Se comenta en T-N13.4.2, parte 7 (secciones 1 a 3) y en T-N13.4.3, parte 7 (sección 4). La sección 5,
  «Clase de acción», se comenta en T-N13.6.4, que la enseña.
  Campos tomados de la plantilla de método nuevo del framework UICascaron (repositorio público
  UICascaron-Framework/UICascaron, 02-Cascaron-Puente-Y-Capacidades.md §7, L258-L270, y
  MAUI-Framework-Developer-Guide.md §4.9, L1076-L1085, en e63fe48). «Qué hace la pantalla si falta» y el piso de
  compatibleConPuente son criterio de esta guía.
  Los nombres de UICascaron valen «en e63fe48»: el framework está en borrador. Los datos del caso van inventados
  (ILUSTRATIVO).
-->

## 1. El pedido

<!-- ¿Qué operación de la tabla de métodos usa la pantalla? Nombre «área.verbo» (network.status, documents.put…).
     ¿Es una operación que ya existe o una nueva? Si es nueva, completá también la sección 4. -->

| Operación | Parámetros (obligatorio u opcional) | Respuesta | ¿Existe ya en la tabla? |
| --- | --- | --- | --- |
| | | | |

## 2. La capacidad

<!-- ¿La operación necesita una función del teléfono (una capacidad del catálogo) o es un servicio del contenedor,
     que está siempre (documents.*, outbox.*, bridge.*)? Si es un servicio, escribí «servicio, sin capacidad» y
     pasá a la sección 4.
     ¿Con qué versión de la entrada empieza a servir? Esa es el piso del rango.
     ¿Qué permiso de Android (o clave de iOS) declara la entrada? ¿Es «normal», que se concede al instalar, o se
     pide en el uso? Todo cambio del catálogo o de sus permisos viaja por tienda. -->

| Capacidad (id) | Versión mínima que usa | ¿Está en el catálogo del contenedor de destino? ¿Con qué versión? | Permiso o clave que declara | ¿Viaja por tienda? |
| --- | --- | --- | --- | --- |
| | | | | |

## 3. La declaración del contenido

<!-- ¿La versión del contenido sirve sin esa capacidad? Si sirve, va en «optional»; si no sirve para nada sin ella,
     en «requires» (sin ella, el contenedor no activa esa versión).
     ¿Qué hace la pantalla si falta? ¿Qué esconde, y qué texto le explica a la persona por qué?
     ¿El rango tiene piso y techo, con la forma >=A.B.C <(A+1).0.0? -->

```json
{
  "compatibleConPuente": "<piso de la sección 4> <<mayor siguiente>.0.0",
  "capabilities": {
    "requires": [],
    "optional": [
      { "id": "<capacidad>", "rango": ">=<versión mínima> <<mayor siguiente>.0.0" }
    ]
  }
}
```

| Capacidad | `requires` u `optional` | Por qué | Qué hace la pantalla si falta |
| --- | --- | --- | --- |
| | | | |

## 4. El contrato

<!-- Si la operación o la capacidad es nueva en el contenedor: ¿el cambio suma sin quitar (MENOR: método nuevo,
     entrada nueva del catálogo, campo opcional nuevo) o quita o cambia algo (MAYOR: método quitado, parámetro
     obligatorio nuevo, cambio de tipo o del transporte)?
     ¿A qué versión pasa versionado/puente.json? ¿Coincide con la versión del código y con contrato.json?
     ¿Cuál es el puente mínimo que de verdad usa el contenido? Ese es el piso de compatibleConPuente.
     ¿La instantánea del contrato quedó en rojo antes de regenerar contrato.json, y en verde después? -->

| Clase del cambio | Puente antes → después | Piso de `compatibleConPuente` | Prueba del contrato (rojo visto → verde) |
| --- | --- | --- | --- |
| | | | |

## 5. Clase de acción

<!-- Se comenta en T-N13.6.4. ¿Qué pasa con esta operación sin red? -->

## 6. Revisión

<!-- ¿Quién revisó la declaración contra el catálogo del contenedor de destino, y cuándo? Es el punto 4 de la
     definición de terminado del Plan de Trabajo de la PPS: «revisada». -->

- [ ] Cada capacidad que la pantalla usa está declarada, y cada capacidad declarada tiene una pantalla que la usa.
- [ ] Cada `requires` está en el catálogo de destino, con una versión dentro del rango.
- [ ] Cada `optional` tiene escrito qué hace la pantalla si falta.
- [ ] Todo rango tiene piso y techo.
- [ ] Ninguna capacidad se usa con una API del navegador (`navigator.geolocation`, `getUserMedia`, `navigator.mediaDevices`, `<input capture>`).
- [ ] Si hubo cambio de contrato: clasificado, versión subida, `contrato.json` regenerado y la instantánea vista en rojo.

Revisó: <nombre> · Fecha: <AAAA-MM-DD>
