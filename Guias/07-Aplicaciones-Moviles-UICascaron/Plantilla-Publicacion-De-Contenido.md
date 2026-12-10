# Publicación de contenido — <versión>

<!--
  Plantilla de la guía 7 (Aplicaciones móviles con UICascaron). Se completa cada vez que se publica una versión
  del contenido por el canal, y la revisa un compañero antes de firmar para prod.
  Se presenta entera en T-N13.5.3, parte 7. Algunos campos se comentan en el tema que los enseña: propósito y AOT
  en T-N13.1.3; versión, AOT y prueba en navegador en T-N13.3.4; puente y capacidades en T-N13.4.2 y T-N13.4.3;
  índice firmado y verificación en T-N13.5.2; «Listo» en T-N13.5.1 y T-N13.5.3.
  Campos tomados de la plantilla de publicación de UICascaron (repositorio público
  UICascaron-Framework/UICascaron, 01-Actualizacion-Sin-Tienda.md §7, L226-L240) y de su lista de verificación de
  publicación (MAUI-Framework-Developer-Guide.md §3.10, L815-L823), en e63fe48. «Probado en navegador» y
  «Corrección hacia adelante o retirada», con esos nombres, son criterio de esta guía.
  Los nombres de UICascaron valen «en e63fe48»: el framework está en borrador. Los datos del caso van inventados
  (ILUSTRATIVO).
-->

## 1. La versión

<!-- ¿Es SemVer estrictamente mayor que la vigente en el canal, con +commit y sin pre-release («-beta», «-rc»)?
     ¿Ese número no se usó nunca? Un número que ya salió no se reutiliza aunque el paquete se haya apartado.
     ¿Se promueve el MISMO paquete de dev a beta y a prod, o se reconstruyó? Reconstruir es otro paquete. -->

| Versión | Canal | Commit de origen | ¿Mismo paquete que el probado? |
| --- | --- | --- | --- |
| | dev · beta · prod | | |

## 2. Compatibilidad

<!-- ¿compatibleConPuente tiene piso y techo (>=A.B.C <(A+1).0.0), y el contenedor nativo en producción lo cumple?
     ¿Cada «requires» está en el catálogo del contenedor nativo publicado? (Plantilla-Capacidad-Del-Puente.md)
     ¿El cambio altera el propósito declarado en la ficha de la tienda? Si es Sí, también sale por tienda. -->

| `compatibleConPuente` | `requires` / `optional` revisados contra el catálogo | ¿Cambia el propósito de la ficha? |
| --- | --- | --- |
| | | No |

## 3. Compilación y prueba

<!-- ¿El contenido se compiló sin AOT (RunAOTCompilation en false) y los archivos del zip son planos?
     ¿El recorrido en el navegador, con el puente simulado, dio verde sobre esta versión?
     ¿Se abrió en frío en un emulador y el registro dijo «puente Listo(<versión>)»? ¿«Diagnóstico» dice
     «Marca «pendiente»: no»? ¿Se esperó lo suficiente antes de cerrar la app? -->

| Compilado sin AOT | Probado en navegador | «Listo» probado en emulador |
| --- | --- | --- |
| Sí | <N comprobaciones OK, 0 fallas · fecha> | <API, WebView · Diagnóstico: current <versión> · pendiente: no> |

## 4. Firma y canal

<!-- ¿Se firmó con la clave activa, la que conoce la app en producción? ¿expires quedó a 30 días, y hay fecha
     para volver a firmar antes? ¿«verificar» dio OK sobre los archivos que se publican, sin tocarlos después?
     ¿El servidor retiene al menos 3 paquetes firmados por canal y mayor del puente?
     ¿Hay alguna versión mala para listar en «retiradas» con esta misma firma? -->

| Índice firmado y su vencimiento | Verificación como la haría el teléfono | Paquetes retenidos | Retiradas en este índice |
| --- | --- | --- | --- |
| <keyId> · emitido <fecha> · expires <fecha> | <la línea de «verificar»> | | |

## 5. Si sale mal

<!-- ¿Cuál es el plan hacia adelante: una versión mayor con el arreglo, o retirar ésta en el índice firmado?
     Nunca «volver a publicar la anterior»: el teléfono sólo acepta versiones mayores que la instalada. -->

Corrección hacia adelante o retirada: <…>

## 6. Revisión

- [ ] La versión es mayor que la vigente, sin pre-release, y nunca se usó.
- [ ] El puente tiene piso y techo, y cada `requires` está en el catálogo publicado.
- [ ] Compilado sin AOT; verde en el navegador.
- [ ] «Listo» visto en un emulador, con «Marca pendiente: no».
- [ ] Índice firmado con la clave activa, `expires` a 30 días y `verificar` en OK.
- [ ] Se vio alguna vez el rojo de la firma con este par de claves.
- [ ] El canal retiene al menos tres paquetes firmados.
- [ ] Hay un plan hacia adelante escrito.

Publicó: <nombre> · Revisó: <nombre> · Fecha: <AAAA-MM-DD>
