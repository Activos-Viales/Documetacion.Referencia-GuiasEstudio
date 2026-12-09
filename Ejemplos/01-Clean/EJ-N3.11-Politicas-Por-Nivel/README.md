# EJ-N3.11 · Los niveles 1 y 2 como políticas, con la política de respaldo y el 403

**Qué demuestra.** Cómo se convierte la matriz nivel × operación del caso de estudio en algo que el servidor comprueba. Cada cuenta tiene un nivel, guardado como rol de ASP.NET Core Identity, y el rol viaja en la cookie de sesión. La API define dos políticas, una por columna de la matriz: `Lectura` (niveles 1, 2 y 4) y `AltaYModificacion` (niveles 2 y 4). Cada operación dice cuál pide. Una cuenta de nivel 1 lee los tramos (200) y, si intenta un alta, recibe 403 aunque la pantalla le muestre el botón; una de nivel 2 da de alta (201); sin cookie, 401. La política de respaldo hace que un endpoint que nadie marcó pida sesión igual.

**Temas.** T-N3.4.1 (`[Authorize]`, roles y políticas), T-N3.4.2 (seguro por defecto) y T-N3.4.3 (los niveles como políticas), del capítulo de U-N3.4. La falla del paso 8 (la autorización antes que la autenticación) es el tercer caso de EJ-N1.22, con identidad de verdad.

**Es EJ-N3.9 más los niveles.** Esta carpeta es la solución completa en este paso. Es una copia de EJ-N3.9 (el ingreso con la cookie) a la que se suma:

| Se suma | Dónde |
| --- | --- |
| los niveles como roles (`Consulta`, `Carga`, `Administrador`) y las dos políticas, con los roles que cumplen cada una | `src/EJ-N3.11.Tramos.Contracts/Cuentas/Niveles.cs` |
| los roles en Identity (`AddRoles<IdentityRole>()`), la política de respaldo y las dos políticas (`AddAuthorizationBuilder`) | `src/EJ-N3.11.Tramos.WebAPI/Program.cs` |
| `[Authorize(Policy = Politicas.Lectura)]` en el controlador y `[Authorize(Policy = Politicas.AltaYModificacion)]` en el alta | `src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs` |
| crear los roles que falten y una cuenta con su nivel | `src/EJ-N3.11.Tramos.WebAPI/Cuentas/RolesDeLosNiveles.cs` |
| el primer arranque crea la cuenta inicial con el nivel 4 | `src/EJ-N3.11.Tramos.WebAPI/Cuentas/PrimerAdministrador.cs` |
| sólo en desarrollo: una cuenta de nivel 1 («consulta») y una de nivel 2 («carga»), si la configuración trae su clave | `src/EJ-N3.11.Tramos.WebAPI/Cuentas/CuentasDeEjemplo.cs` |
| el 403 en el documento OpenAPI, en cada operación con política de nivel | `src/EJ-N3.11.Tramos.WebAPI/OpenApi/SeguridadDeCadaOperacion.cs` |
| las pruebas de la matriz, celda por celda, y de la autorización antes que la validación | `tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs` |
| las pruebas del seguro por defecto: la política de respaldo, un endpoint sin marcar y la lista de los públicos | `tests/EJ-N3.11.Tramos.WebAPI.Tests/SeguroPorDefectoTests.cs` |
| en las pruebas con base, dos cuentas: «operador», de nivel 2, y «consulta», de nivel 1 | `tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/ApiConBase.cs` |

Lo demás no cambia: el dominio, el alta, la lectura, las migraciones (las tablas de roles ya venían en la migración `Cuentas`) y el panel son los de EJ-N3.9. El panel recibe el rol dentro de la cookie, pero todavía no lo usa: la vista por nivel es de EJ-N4.12.

**La matriz, en este paso.** La API publica tres operaciones del caso; las demás filas de la matriz no tienen endpoint todavía (zonas y rutas, modificar un tramo, el bacheo), y no hay política que probar.

| Operación | Nivel 1 · Consulta | Nivel 2 · Carga | Sin identificar |
| --- | --- | --- | --- |
| Consultar un tramo (`GET /api/tramos/{id}`) | 200 | 200 | 401 |
| Consultar los tramos de una ruta (`GET /api/tramos?ruta=…`) | 200 | 200 | 401 |
| Dar de alta un tramo (`POST /api/tramos`) | 403 | 201 | 401 |

El nivel 4, el administrador que crea el primer arranque, no tiene fila en la matriz; como los niveles son acumulativos, cumple las dos políticas. El nivel 3 está previsto sin funciones propias y no tiene rol en este paso.

**La autorización no es validación.** Corre antes: a una cuenta de nivel 1 se le responde 403 sin mirar el cuerpo del pedido, aunque la ruta no exista o falte un dato. Con el mismo cuerpo, una de nivel 2 recibe el 422 o el 400 de siempre.

**Las claves no están en el repositorio.** Además de las variables de EJ-N3.9 (`ConnectionStrings__Tramos`, `Sesion__DirectorioDeClaves`, `AdministradorInicial__Usuario`, `AdministradorInicial__Clave`, `Api__Direccion`), la API lee:

| Variable | Qué es | Quién |
| --- | --- | --- |
| `CuentasDeEjemplo__Clave` | la clave de «consulta» y de «carga»; sólo en desarrollo y sólo si no existen | la API |

**Endpoints.** Los de EJ-N3.9. `POST /api/tramos` pide `Lectura` y `AltaYModificacion`; las dos consultas del tramo, `Lectura`; `GET /api/cuentas/sesion` y `POST /api/cuentas/salida` no llevan marca y los cubre la política de respaldo. Públicos a propósito: `POST /api/cuentas/ingreso`, `GET /capas` y, en desarrollo, `GET /openapi/v1.json`.

**Datos.** Los del conjunto de ejemplo del caso de estudio. Las cuentas de las pruebas y sus claves se inventan en cada corrida. ILUSTRATIVOS.

**Precondiciones.** Las de EJ-N3.9.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N3.11-Politicas-Por-Nivel.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N3.11-Politicas-Por-Nivel.slnx                             # todo, con base
```

**De punta a punta**, con la base de la aplicación migrada (los dos contextos, como en EJ-N3.9):

```bash
Sesion__DirectorioDeClaves=~/claves-tramos AdministradorInicial__Usuario=admin AdministradorInicial__Clave='…' \
  CuentasDeEjemplo__Clave='…' dotnet run --project src/EJ-N3.11.Tramos.WebAPI --launch-profile http
```

Con `curl`, ingresás como `consulta` o como `carga` (`POST /api/cuentas/ingreso`, con `-c` para guardar la cookie) y probás la consulta y el alta con `-b`.

**Resultado esperado.** Todo en verde. Tres fallas provocadas: sin la política del alta, el nivel 1 da de alta (201); sin la política de respaldo, `GET /api/cuentas/sesion` responde 200 a quien no se identificó; con la autorización antes que la autenticación, todo lo que pide política responde 401, aun a las cuentas con nivel. Todo, con la salida, en `SALIDA.md`.

**Lo que sigue.** La autorización por recurso, en EJ-N3.12 (opcional, ILUSTRATIVO). El autor del alta tomado de la identidad, en EJ-N3.15. La vista por nivel en el panel, en EJ-N4.12.
