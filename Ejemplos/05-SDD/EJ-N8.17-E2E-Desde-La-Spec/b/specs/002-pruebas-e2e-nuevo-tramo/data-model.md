# Data Model: Pruebas de punta a punta de la pantalla «Nuevo tramo»

**Feature**: `002-pruebas-e2e-nuevo-tramo` | **Plan**: [plan.md](plan.md) | **Research**: [research.md](research.md)

Esta funcionalidad no agrega datos al sistema: no hay tablas, migraciones ni DTO nuevos. Lo que
sigue son las piezas de la **batería** (todas en `tests/EJ-N1.11.Tramos.E2E`, espacio de nombres
`Tramos.E2E`) y los datos que deja en la base del sistema por usar el panel. Los datos son
ILUSTRATIVOS.

## Configuración de la corrida

Se lee de variables de entorno una sola vez (E-04).

| Campo | Variable | Obligatoria | Valor por defecto |
|-------|----------|-------------|-------------------|
| `Panel` (`Uri`) | `E2E__Panel` | sí; sin ella cada caso queda ignorado | — |
| `Navegador` (`Uri`, `ws://` o `wss://`) | `E2E__Navegador` | sí; sin ella cada caso queda ignorado | — |
| `Api` (`Uri`) | `E2E__Api` | no | `http://localhost:8080/` |

Reglas: una URL que no se puede interpretar es un error de configuración y hace **fallar** el caso
con el nombre de la variable (no se ignora: está, pero mal). Se agrega `/` al final si falta, para
componer rutas relativas.

## Estado del entorno

Resultado de las comprobaciones de E-05, calculado una vez por corrida y compartido.

```text
            ┌─ faltan variables ─────────────────────────────► Ignorar(motivo)
            ├─ API no responde (5 s) ───────────────────────► Ignorar(motivo)
Comprobar ──┼─ API responde pero no emite token ────────────► Fallar(motivo)
            ├─ navegador no responde (10 s) ────────────────► Fallar(motivo)
            ├─ el navegador no abre el panel ───────────────► Ignorar(motivo)
            └─ todo responde ───────────────────────────────► Listo(navegador, tokens)
```

| Estado | Lleva | Efecto en cada caso (`[SetUp]`) |
|--------|-------|----------------------------------|
| `Ignorar` | motivo que dice qué falta o qué no respondió | `Assert.Ignore(motivo)` |
| `Fallar` | motivo | `Assert.Fail(motivo)` |
| `Listo` | la conexión `IBrowser` y las dos personas simuladas | el caso sigue |

## Persona simulada

| Campo | Carga | Consulta |
|-------|-------|----------|
| `Usuario` | `e2e.carga` | `e2e.consulta` |
| `Rol` | `carga` | `consulta` |
| `Token` | de `POST /desarrollo/tokens` | ídem |

Se emiten una vez por corrida (E-11). La persona **pega** su token en «Ingresar»; la batería no
manda el token por ningún otro camino al panel.

## Códigos de la corrida

| Campo | Descripción |
|-------|-------------|
| `Ruta` | `RN9999` (constante; la carga quien levanta el sistema, E-13) |
| `Ocupados` | códigos de tramo de `RN9999` leídos una vez de `GET /rutas/RN9999/tramos` |
| `Entregados` | códigos ya dados a algún caso en esta corrida |

Operación: `Siguiente()` → un código `RN9999dddd` que no está en `Ocupados` ni en `Entregados`,
recorriendo `0000`…`9999` desde un punto al azar. Seguro para varios hilos (un `lock`), aunque los
casos corren en serie. Sin códigos libres: `Assert.Fail` con la indicación de levantar desde cero.

## Caso de la batería

| Campo | Ejemplo |
|-------|---------|
| Criterio (prefijo del método) | `E2E_3_1_…` |
| Criterios de la 001 (`[Description]`) | `CA-2.4, CA-2.5, CA-2.6, CA-2.7, CA-2.11` |
| Categoría | `E2E` |
| Persona | carga o consulta |
| Códigos | los que pide a `CodigosDeLaCorrida` |
| Resultado | aprobado, fallido (con captura) o ignorado (con motivo) |

Ciclo de vida de un caso:

```text
[SetUp]     estado del entorno → Ignore | Fail | contexto y página nuevos
Llegar      Goto(raíz) → esperar primer dibujo → menú «Ingresar» → pegar token → «Ingresar»
            → esperar «Ingresaste» → menú «Nuevo tramo» (→ alta previa en E2E-4.x)
Actuar      completar campos → «Guardar»
Verificar   leer confirmación / motivos / aviso → (menú «Tramos de una ruta» → «Buscar» → lista)
[TearDown]  si falló: captura adjunta → cerrar contexto
```

## Datos que la batería deja en el sistema

Por corrida, en la base de `compose.yaml` (el sistema no tiene baja, FR-008):

| Caso | Tramos que quedan | Ejemplo |
|------|-------------------|---------|
| E2E-1.1 | 1 (`Pavimentada`, 12,350 a 18,900) | `RN99990417` |
| E2E-1.2 | 1 (`Pavimentada`, 12,350 a 18,900) | `RN99990418` |
| E2E-4.1 | 1 (`Pavimentada`, 12,350 a 18,900) | `RN99990419` |
| E2E-4.2 | 1 (`Pavimentada`, 12,350 a 18,900) | `RN99990420` |
| Los demás | ninguno (rechazados; FR-018 de la 001) | — |

Autor registrado: `e2e.carga`. Todos son datos de prueba ILUSTRATIVOS.
