# EJ-N1.20 · El `Program.cs` del alta, comentado línea por línea

**Qué demuestra.** Qué hace cada línea del `Program.cs` de la API del tramo, en qué mitad va (registrar en el contenedor o armar el recorrido de cada pedido) y si su lugar importa. Lo que el comentario dice que pasa al borrar o mover una línea no es una predicción: cada caso se provocó y su salida está en `SALIDA.md`.

**Temas.** Es el ejemplo de cierre de U-N1.10, el arranque: el `Program.cs` de la API completa, que se escribe al cerrar U-N3.1, cuando ya están la base (N2) y los controladores (N3).

**Es EJ-N3.16 con su `Program.cs` comentado.** Esta carpeta es la solución completa: una copia de EJ-N3.16, el último paso de la cadena del tramo, que no tiene identidad. No sale de la subcadena de identidad (EJ-N3.8 en adelante). Los proyectos cambian de prefijo (`EJ-N1.20.Tramos.*`); los ensamblados y los espacios de nombres son los mismos (`Tramos.*`).

| Cambia | Dónde |
| --- | --- |
| sólo los comentarios: las 21 líneas de código son las de EJ-N3.16, en el mismo orden (`SALIDA.md`, paso 2) | `src/EJ-N1.20.Tramos.WebAPI/Program.cs` |

Lo demás no cambia: el dominio, el alta, la lectura, el contrato, las migraciones, el panel y las pruebas son los de EJ-N3.16.

**Lo que se provocó** (cada caso cambia una línea, se corre y se deshace):

| Paso | Cambio | Qué pasa |
| --- | --- | --- |
| 7 | sin la variable `ConnectionStrings__Tramos` | arranca; `GET /capas` responde 200; el alta, 500, y el registro dice «Falta la cadena de conexión «Tramos»» |
| 8 | sin `AddScoped<AltaDeTramoHandler>()` | compila y arranca; toda acción de `TramosController` responde 500, también la consulta, y un verbo que no existe sigue en 405; 20 de 23 pruebas de la API en rojo |
| 9 | ese registro, después de `builder.Build()` | no arranca: «The service collection cannot be modified because it is read-only» |
| 10 | sin `AddProblemDetails()` | no arranca: `UseExceptionHandler()` no tiene con qué responder |
| 11 | sin `UseStatusCodePages()` | el 404 de una dirección que no existe y el 405 salen sin cuerpo; el 404 de un tramo que no existe, no cambia |
| 12 | sin `MapControllers()` | compila y arranca; `/capas` responde, todo `/api/tramos` da 404; 20 de 23 en rojo |
| 13 | `MapControllers()` antes de los `Use…` | nada cambia: 23 de 23 en verde, y los errores salen igual |

**Datos.** Los del conjunto de ejemplo del caso de estudio, que cada prueba con base siembra en su base, y el tramo `RN99990040` del alta. ILUSTRATIVOS. La base de la aplicación (`tramos`) queda migrada y vacía: el alta a mano responde 422 porque la ruta no existe (paso 6).

**Precondiciones.** Las de EJ-N3.3: Docker, la imagen del SDK de .NET 10.0.403 y la de PostGIS `18-3.7`.

**Cómo se corre** (desde esta carpeta, dentro del contenedor del SDK; cómo se abren los contenedores está en `SALIDA.md`):

```bash
dotnet tool restore
dotnet build EJ-N1.20-Program-Comentado.slnx
dotnet test EJ-N1.20-Program-Comentado.slnx --no-build --filter "Category!=Base"   # sin base

dotnet test EJ-N1.20-Program-Comentado.slnx --no-build                              # todo, con base
dotnet ef database update --project src/EJ-N1.20.Tramos.Infrastructure \
  --startup-project src/EJ-N1.20.Tramos.WebAPI --no-build                          # la base de la aplicación
dotnet run --project src/EJ-N1.20.Tramos.WebAPI                                     # la API, en http://localhost:5071
```

Con la API levantada, desde otra terminal del mismo contenedor: `curl -i http://localhost:5071/capas`.

**Resultado esperado.** Lo mismo que EJ-N3.16: 74 pruebas en verde sin base y 112 con base (45, 10, 34 y 23). Las fallas provocadas, con su salida, en `SALIDA.md`.

**Decisiones de este ejemplo.**
1. **El código no se toca.** Comentar no cambia el programa: una orden compara los dos `Program.cs` sin comentarios y no encuentra diferencias (paso 2). Así, lo que se aprende aquí vale para EJ-N3.16.
2. **Un comentario por línea, arriba de la línea.** Dice qué hace, en qué mitad va y, cuando se midió, qué pasa si se borra o se mueve, con el paso de `SALIDA.md`.
3. **La API se levanta desde su salida compilada** (`dotnet Tramos.WebAPI.dll --environment Development`), para poder detenerla entre caso y caso. Es el entorno y la dirección que fija el perfil `http` de `launchSettings.json`, el que usa `dotnet run`; `dotnet run` no se corrió en `SALIDA.md`.
