# Plantilla de traspaso (guía 3)

**Para qué sirve.** Para dejar un sistema en condiciones de que otro grupo lo continúe sin preguntarle nada a sus autores. Se copia como `TRASPASO.md` en la raíz del repositorio, **dentro de la etiqueta que se entrega**, y se adapta al proyecto. La enseña [T-N7.8.1](Desarrollo-Tradicional.md#t-n7-8-1); el modelo lleno, sobre la etiqueta `id1-i5` del caso, es EJ-N7.14, en [`Ejemplos/03-Tradicional/EJ-N7.14-Traspaso-Desde-I5/`](../../Ejemplos/03-Tradicional/EJ-N7.14-Traspaso-Desde-I5/).

**Quién la llena, quién la revisa y quién la firma.**
- **La llena** el grupo que se va, con lo que dio la última corrida, no con lo que debería dar.
- **La revisa** el tutor del organismo, que sigue estando cuando el grupo se fue.
- **La firma de recibido** el que llega, **después de levantar el sistema** desde la etiqueta y verificar lo que dice ([T-N7.8.2](Desarrollo-Tradicional.md#t-n7-8-2)). La firma dice «lo levanté y lo que dice es verdad», no «lo leí».

**Cómo se usa.** Siete partes, siempre en este orden. Cada una trae qué va, la pregunta que la completa y un renglón de ejemplo del caso. Los renglones de ejemplo se borran al llenarla. Lo que no funciona se declara como defecto, con la corrida que lo muestra, y pasa a la parte 3 o a un issue de la parte 5. Las claves **nunca** se escriben: se dice dónde están.

## Encabezado

```markdown
# Traspaso de <sistema>

- Etiqueta que se entrega: `<etiqueta>` (commit `<hash corto>`)
- Fecha del traspaso: <aaaa-mm-dd>
- Entrega: <grupo que se va>
- Revisó: <tutor del organismo>, el <aaaa-mm-dd>
- Recibió: <grupo que llega>, el <aaaa-mm-dd>, después de levantar el sistema desde la etiqueta
```

## 1. El estado de cada incremento

**Qué va.** Un renglón por incremento: su etiqueta, las pruebas que se corrieron, cuándo y qué dieron, y el defecto que se conoce. **Pregunta:** ¿qué dio la última corrida de cada etiqueta, y qué falla?

```markdown
| Incremento | Etiqueta | Pruebas y resultado | Corrida | Defecto conocido |
| --- | --- | --- | --- | --- |
| I5 · el cierre desde cero | `id1-i5` | `probar.sh` 96 de 96; aceptación con todas sus pruebas en verde e informe en 1 (HC-7.3 sin caso; HC-8.3, HC-9.1 y RNF-M.1 parciales) | 2026-12-10, `SALIDA-I5.md` | La primera corrida dejó en rojo la prueba del recorrido de HC-9 (leía el id del cuerpo; la API lo manda en `Location`); corregida después. En `id1-i3` e `id1-i4` el `README.md` describe I2; en `id1-i5` quedan dos frases viejas |
```

## 2. Las decisiones con su ADR

**Qué va.** Cada decisión de arquitectura que el que llega tiene que respetar o reemplazar, con el ADR que explica su porqué ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)). Un ADR aceptado no se edita: se reemplaza con otro ([T-N1.7.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-4)). **Pregunta:** ¿qué decisión, en qué ADR, y en qué estado?

```markdown
| Decisión | ADR | Estado |
| --- | --- | --- |
| <la decisión, en una frase> | `<ruta del ADR>` | aceptado · reemplazado por `<ADR nuevo>` |
```

## 3. Lo que queda por construir

**Qué va.** Los incrementos siguientes, los criterios sin caso o cubiertos en parte, y los entregables que faltan, por su id. **Pregunta:** ¿qué falta, y de dónde sale que falta?

```markdown
| Pendiente | Qué es | De dónde sale |
| --- | --- | --- |
| HC-7.3 | El panel con el nivel 1: sin caso que lo pruebe | Informe de aceptación de `id1-i5` |
```

## 4. Cómo se levanta desde cero

**Qué va.** Las órdenes para levantar el sistema en un equipo que nunca lo tuvo, desde la etiqueta, y qué se ve cuando levantó; remite a la guía de instalación en lugar de copiarla. **Pregunta:** ¿con qué órdenes, desde dónde, y cómo sé que funcionó?

```markdown
1. `git switch --detach id1-i5` desde un clon limpio. Las órdenes de I5 se leen en la rama (`INSTALACION.md`, sección 8): en la etiqueta, el `README.md` conserva dos frases viejas (en `id1-i3` e `id1-i4` describe I2).
2. <build sin caché, levantar, correr las pruebas: las órdenes de la sección de I5 del `README.md` de la rama>
3. Se ve que levantó cuando: `probar.sh` da 96 de 96 sobre una base nueva.
```

## 5. Los issues abiertos

**Qué va.** Cada issue que sigue abierto, con su dueño saliente (el que sabe del tema) y su dueño entrante (el que lo toma) ([T-N14.2.2](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-2-2)). **Pregunta:** ¿qué queda abierto, quién sabía de él y quién lo toma?

```markdown
| Issue | Tema | Dueño saliente | Dueño entrante |
| --- | --- | --- | --- |
| #<n> | Caso de prueba para HC-7.3 | <quien lo trabajó> | <quien lo toma> |
```

## 6. Quién toma cada perfil y los dueños del repositorio

**Qué va.** Quién del grupo nuevo toma el perfil A (red, mapa y respaldo), el B (inventario) y el C (acceso y trazabilidad) del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores), y quién revisa cada carpeta según `CODEOWNERS` ([T-N14.6.4](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-4)). **Pregunta:** ¿quién toma cada perfil, y quién aprueba los cambios de cada carpeta desde hoy?

```markdown
| Perfil o carpeta | Antes | Desde el traspaso |
| --- | --- | --- |
| Perfil B · inventario | <practicante que se va> | <practicante que llega> |
| `Integracion/ID-1-Compromiso-Desde-Cero/` (`CODEOWNERS`) | <dueño saliente> | <dueño entrante> |
```

## 7. Dónde están las claves, sin escribirlas

**Qué va.** Qué archivo de claves hace falta, dónde vive (siempre fuera del repositorio), quién lo entrega y qué variables lleva, **sin sus valores**. **Pregunta:** ¿qué necesita el que llega para levantar el sistema, y a quién se lo pide?

```markdown
| Archivo | Dónde vive | Quién lo entrega | Variables (sin valores) |
| --- | --- | --- | --- |
| `viales.env` | Fuera del repositorio; las órdenes lo leen con `--env-file` | El tutor del organismo | Las que lista `.env.example` de la integración |
```

## Lista de verificación

- [ ] El `TRASPASO.md` está en la raíz y dentro de la etiqueta que se entrega.
- [ ] Cada incremento tiene etiqueta y una corrida con fecha; cada defecto conocido está declarado.
- [ ] Cada pendiente dice de dónde sale; cada issue abierto tiene dueño saliente y entrante.
- [ ] `grep -niE 'password|contraseña|secret|token' TRASPASO.md` sólo muestra nombres de variables.
- [ ] Lo revisó el tutor del organismo, y el que llega firmó después de levantar el sistema.
