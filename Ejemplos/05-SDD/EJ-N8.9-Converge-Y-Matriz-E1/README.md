# EJ-N8.9 · Implement, converge y la matriz del alta de tramo (E1)

**Temas:** T-N8.3.3 (implementar, SK-8); T-N8.4.4, T-N8.4.1, T-N8.4.3 y T-N8.4.2 (converge, la matriz, la revisión y el cambio por la spec). Guía 5, «SDD (Spec Kit)».

**Estado:** corrido entero el 2026-12-09: implement, converge hasta «Converged», el cambio de E2 por la spec y la matriz criterio → prueba.

**Qué muestra.**
- `/speckit-implement` sobre las 80 tareas de EJ-N8.8: el agente escribe el dominio, el caso de uso, la persistencia, la API, el panel y las pruebas. Las pruebas se pidieron en la spec (FR-013 a FR-016), y cada una nombra el criterio que cubre.
- `/speckit-converge`, tres vueltas. La 1.ª agrega una tarea (T081: el panel repetía una regla del dominio), implement la hace y la 2.ª informa «Converged». La 3.ª es después del cambio de E2, y también da «Converged».
- El cambio de E2 por la spec: la consulta de un tramo por su código entra por `spec.md`, y baja por el plan, las tareas, analyze, implement y converge.
- La matriz criterio → prueba: 28 criterios, ninguna fila vacía. Para 21 de ellos, la prueba se vio en rojo con el criterio roto a propósito (18 mutantes).

**Qué hay en la carpeta.**
- El repositorio después del cambio de E2 y de la 3.ª vuelta de converge, sin `.git`.
- `sesiones/`: cada sesión con el agente, pasada a texto (implement, converge 1 a 3, implement 2 y las tres del cambio de E2).
- `matriz/`: los 18 mutantes (`mutantes.tsv`), el guion que los corre (`mutar.sh`), el que pasa los `.trx` a una lista (`trx-a-tsv.py`) y el que arma la matriz (`matriz.py`).
- `SALIDA.md`: las consignas, los informes del agente, lo que pasó dentro de cada sesión, la corrida de comprobación, la matriz y lo que queda.

**Para correr las pruebas** (con el SDK de .NET 10 y Docker):

```bash
docker compose up -d db
export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
dotnet test EJ-N1.11-Esqueleto.slnx
docker compose down -v
```

Son las órdenes de `quickstart.md`. Las corridas de `SALIDA.md` usaron un contenedor suelto de la misma imagen de la base, no `compose.yaml`. El sistema entero (base, API y panel) se levanta con `compose.yaml` en EJ-N8.17. Los valores de la base y de la clave de firma son de desarrollo e ILUSTRATIVOS.
