# EJ-N3.3 · La API del tramo con un controlador

**Qué demuestra.** Cómo otro programa usa el caso de uso del alta (EJ-N1.13) sin pasar por la pantalla: un controlador (`TramosController`, que deriva de `ControllerBase`) recibe el pedido HTTP, lo traduce al Command, llama al caso de uso y traduce el resultado a un código. No tiene ninguna regla: los rechazos del tramo salen del dominio sin cambios y se devuelven como 422 en formato ProblemDetails; los pedidos mal formados los rechaza el contrato de entrada con 400, antes de entrar a la acción. Dos fallas provocadas: una ruta que no existe (la base la rechaza al guardar y la API responde 500) y un `Program.cs` sin `app.MapControllers()` (todo da 404).

**Temas.** T-N3.1.2 (endpoint con controladores) y T-N3.1.3 (validación, códigos y ProblemDetails), del capítulo de U-N3.1. La consulta por Id devuelve **la entidad tal cual**, a propósito: es el punto de partida de T-N3.1.5, que lo corrige en EJ-N3.16.

**Lo que hay.**
- `src/EJ-N3.3.Tramos.Contracts/`: `AltaDeTramoRequest`, el contrato de entrada (cuatro datos; `[Required]` y `[AllowedValues]` controlan la forma, no las reglas). Sin referencias.
- `src/EJ-N3.3.Tramos.Application.Confirmacion/`: `IUnidadDeTrabajo`, el puerto que confirma los cambios del pedido. Espacio de nombres `Tramos.Application`. Sin paquetes.
- `src/EJ-N3.3.Tramos.Infrastructure.Confirmacion/`: `UnidadDeTrabajo`, el adaptador sobre `TramosDbContext` (una llamada a `SaveChangesAsync`).
- `src/EJ-N3.3.Tramos.WebAPI/`: `Program.cs` (`AddControllers`, `AddProblemDetails`, `AddInfrastructure`, los registros, `UseExceptionHandler`, `UseStatusCodePages`, `MapControllers`), `Controllers/TramosController.cs` (`POST /api/tramos` y `GET /api/tramos/{id}`) y `appsettings.json` (sólo el registro: muestra el SQL; ninguna cadena de conexión).

**Parte de EJ-N1.12, EJ-N1.13 y EJ-N2.7.** Referencias de proyecto, sin copia: `Tramo`, `CodigoDeTramo`, `Superficie`, `DomainException` e `ITramoRepository` (EJ-N1.12); `AltaDeTramoCommand` y `AltaDeTramoHandler` (EJ-N1.13); `AddInfrastructure`, `TramosDbContext`, `TramoRepository` y la migración `Inicial` (EJ-N2.7).

**Códigos (medidos en `SALIDA.md`).** 201 con `Location` (alta); 200 (consulta); 400 (falta un dato, superficie fuera del contrato, JSON roto); 422 (código repetido, código mal formado, progresivas al revés); 404 (Id inexistente); 405 (verbo que no existe); 500 (ruta inexistente: falla provocada).

**Datos.** ILUSTRATIVOS, hasta el caso de estudio: los de la siembra de EJ-N2.7 (zonas 1 y 2; rutas RN9999, RN9998 y RH0001; tramos RN99990020 y RN99990030) y el tramo RN99990040 que da de alta la corrida.

**Precondiciones.** El SDK de `global.json` (10.0.403); las carpetas de EJ-N1.12, EJ-N1.13 y EJ-N2.7 al lado; red para el primer restore; un PostgreSQL (la corrida usó `postgis/postgis:18-3.7`) con la base migrada y sembrada como dice el README de EJ-N2.7; la cadena de conexión en la variable `ConnectionStrings__Tramos`.

**Cómo se corre** (desde esta carpeta):

```bash
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n3_3;Username=<usuario>;Password=<clave>"
# la base, con el programa y la herramienta de EJ-N2.7 (ver su README): crear-base-vacia, dotnet ef database update, recorrido
dotnet build EJ-N3.3-Endpoints-Tramo.slnx
# la API, desde su carpeta de salida (así lee su appsettings.json), como en la corrida:
( cd src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5080 )
# en otra consola:
curl -i -X POST http://127.0.0.1:5080/api/tramos -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
curl -i http://127.0.0.1:5080/api/tramos/<id de la cabecera Location>
```

**Resultado esperado.** Los códigos de arriba, uno por pedido, con el SQL de cada uno en el registro de la API. Todo, con la salida completa, en `SALIDA.md`.

**Decisiones de este ejemplo (se avisan).**
1. **Quién confirma.** El repositorio de EJ-N2.7 prepara y no confirma, y el caso de uso de EJ-N1.13 tampoco. Confirma el controlador, después del caso de uso, con el puerto `IUnidadDeTrabajo` (el `IUnitOfWork` del laboratorio de referencia, con nombre en castellano). En el laboratorio confirma el handler; aquí no, porque eso cambiaría EJ-N1.13.
2. **422 para todas las reglas, también para el código repetido.** El caso de uso lanza la misma `DomainException` para todas; un 409 para la colisión pide distinguirla en EJ-N1.13.
3. **Sin modificación.** El tramo de EJ-N1.12 no tiene ninguna operación de cambio; un `PUT` necesitaría primero esa operación en el dominio.
4. **La consulta devuelve la entidad**, a propósito (ver «Temas»). Los ejemplos que consuman la API deberían partir de EJ-N3.16.
5. Proyectos nuevos (`Contracts`, `Application.Confirmacion`, `Infrastructure.Confirmacion`) en esta carpeta, porque la cadena no copia los de antes: el mismo criterio que `Domain.Red` en EJ-N2.7.
