# EJ-N3.16 · DTO y su mapeo: qué publica la API del tramo

**Qué demuestra.** Qué campos publica la API del tramo y quién decidió cada uno. `TramosController` recibe un Request (`AltaDeTramoRequest`, de EJ-N3.3) y devuelve un Response (`TramoResponse`), y la entidad no cruza el borde. Las dos formas de mapeo que recomienda la fuente, en el mismo ejemplo: **a mano** (`TramoDto.From` en Application y `AResponse` en el controlador) y **proyectando** en la consulta (`ConsultaDeTramos`, un `Select` que arma el modelo de lectura sin cargar la entidad). Una prueba falla si un campo que nadie decidió llega a la respuesta: en rojo cuando la consulta devuelve la entidad, en rojo otra vez cuando la entidad gana un campo (un costo interno), y en verde con el DTO aunque el campo nuevo siga en la entidad.

**Temas.** T-N3.1.5 (DTO y su mapeo), del capítulo de U-N3.1. Usa lo de T-N3.1.2 y T-N3.1.3 (EJ-N3.3) y la proyección de T-N2.7.5.

**Lo que hay.**
- `src/EJ-N3.16.Tramos.Contracts.Respuestas/`: `TramoResponse` (Id, Codigo, Superficie como palabra, ProgresivaOrigenKm, ProgresivaDestinoKm), con la razón de cada campo en el comentario. Espacio de nombres `Tramos.Contracts`, el mismo que el Request. Sin referencias.
- `src/EJ-N3.16.Tramos.Application.Lectura/`: `TramoDto` (el modelo de lectura, con `From`), `ObtenerTramoPorIdQuery` y `ObtenerTramoPorIdHandler` (por el repositorio, con el mapeo a mano), e `IConsultaDeTramos` (el puerto de la lista por ruta). Sin paquetes.
- `src/EJ-N3.16.Tramos.Infrastructure.Lectura/`: `ConsultaDeTramos`, la lista de una ruta con proyección.
- `src/EJ-N3.16.Tramos.WebAPI/`: `Program.cs` (el de EJ-N3.3 con dos registros más), `Controllers/TramosController.cs` (`POST /api/tramos`, `GET /api/tramos/{id}`, `GET /api/tramos?ruta=…`) y `appsettings.json`.
- `tests/EJ-N3.16.Tramos.WebAPI.Tests/ContratoDelTramoTests.cs`: dos pruebas NUnit que levantan la API en el proceso (`WebApplicationFactory`) contra una base de prueba y comparan los nombres de los campos de la respuesta con la lista decidida, en la consulta por Id y en la lista. `tests/Directory.Packages.props`: el mismo de EJ-N1.12, EJ-N1.13 y EJ-N2.7.

**Parte de EJ-N1.12, EJ-N1.13, EJ-N2.7 y EJ-N3.3.** Referencias de proyecto, sin copia. De EJ-N3.3: el Request y la unidad de trabajo. El `Program.cs` y la acción del alta se repiten porque una API es un programa propio y la de EJ-N3.3 no se toca.

**Datos.** ILUSTRATIVOS: los de la siembra de EJ-N2.7 para la API; para las pruebas, la zona 9 y la ruta RI0009, que siembra la prueba misma.

**Precondiciones.** Las de EJ-N3.3. Para las pruebas, la variable `ConnectionStrings__Tramos` apuntando a una base **que la prueba borra**: usar una propia (la corrida usó `ej_n3_16_pruebas`).

**Cómo se corre** (desde esta carpeta):

```bash
# La API, con la base de EJ-N2.7 migrada y sembrada
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n3_16;Username=<usuario>;Password=<clave>"
dotnet build EJ-N3.16-DTO-Y-Mapeo.slnx
( cd src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5082 )
curl -i "http://127.0.0.1:5082/api/tramos?ruta=RN9999"

# La prueba del contrato (borra, migra y siembra su base)
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n3_16_pruebas;Username=<usuario>;Password=<clave>"
dotnet test EJ-N3.16-DTO-Y-Mapeo.slnx --logger "console;verbosity=detailed"
```

**Resultado esperado.** La API publica cinco campos por tramo; 2 de 2 pruebas en verde. La falla provocada (la consulta devuelve la entidad, con y sin el campo nuevo) y la vuelta al verde, con la salida completa, en `SALIDA.md`.

**Decisiones de este ejemplo (se avisan).**
1. **La prueba compara nombres, no formas.** Detecta un campo de más o de menos; no detecta que un campo cambie de tipo (con la entidad, `codigo` es un objeto y `superficie` un número). Lo dice `SALIDA.md`.
2. **Sin generador.** La variante opcional con un mapeador por generación de código no se construyó.
3. **Las pruebas necesitan PostgreSQL.** Usan la base real porque la proyección es SQL; sin base, la prueba de la lista no tendría qué medir.
