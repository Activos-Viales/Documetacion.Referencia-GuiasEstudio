# EJ-N3.2 · Una API con controladores y sin identidad: el ABM de localidades

**Qué muestra.** Una API REST existente, escrita con controladores (`ControllerBase`, `AddControllers()` y `MapControllers()`), que publica el alta, la consulta, la modificación y la baja de localidades con sus códigos HTTP y con `ValidationProblemDetails` cuando los datos no sirven. No tiene autenticación ni autorización: cualquiera que llegue al puerto la usa. Es el contraste de la API del tramo (EJ-N3.3), que la guía protege después. Es un ejemplo E\*: el código ya existía sin salida registrada; esta carpeta no lo copia, lo corre y registra su salida.

**De dónde sale el código.** Repositorio público `hdcm-dev/Lab-E2E.WebBlazor`, carpeta `src/MovilidadUrbana.ApiWeb/`:
- `Controllers/LocalidadesController.cs`: el controlador;
- `Controllers/ValidationProblems.cs`: traduce los errores por campo de la aplicación a `ValidationProblemDetails`;
- `Contracts/Localidades.cs`: el contrato de entrada (`LocalidadRequest`) y el de salida (`LocalidadDto`);
- `Program.cs`: el arranque.

Se corrió la revisión `59399ba6678c56c3219988a5f9666fc4e0047160`. La carpeta `src/MovilidadUrbana.ApiWeb/` es idéntica en `1f02f40`, la punta de `main` al 2026-12-09 (`git diff` sin diferencias).

**Qué hay en esta carpeta.**
- `corrida.sh`: los pedidos, en orden. Corre dentro del contenedor del SDK.
- `SALIDA.md`: la orden, la salida completa (compilación, cada pedido con su respuesta, las fallas provocadas y el registro de la API) y las versiones.

No hay `src/` ni `tests/`: el código es el del repositorio de origen, que se monta en sólo lectura y se compila en una copia dentro del contenedor.

**Cómo se corre.** `SALIDA.md`, «Qué se corrió». Hace falta Docker y conexión para bajar los paquetes de NuGet. El proyecto trae sus propias versiones de paquetes (las de su `.csproj`), no las del `Directory.Packages.props` de este repositorio.
