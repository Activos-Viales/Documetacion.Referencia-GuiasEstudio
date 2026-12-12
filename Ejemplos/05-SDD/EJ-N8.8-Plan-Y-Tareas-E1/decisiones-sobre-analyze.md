# Decisiones del practicante sobre el informe de analyze (ILUSTRATIVO)

Escritas después de leer el informe de `/speckit-analyze` y antes de implementar. Si un cambio toca un requisito, primero cambia la spec, y después el plan y las tareas.

1. **C1 (CI en GitHub Actions frente al principio I).** La integración continua queda fuera de esta funcionalidad: se quitan la tarea de CI y lo que el plan dice de ella. Una prueba roja bloquea la integración por la revisión de la definición de terminado («un cambio que no cumple alguna no se integra»), y `dotnet test` sale con error. Ajustá FR-016 para que diga eso.
2. **C2 (pantalla antes de la API completa).** La pantalla del alta se construye al final de la historia 2, después de que el alta responda y pruebe 400 y 422.
3. **I1 e I2.** Aplicá las dos recomendaciones del informe: las fijaciones de integración en un espacio de nombres hijo, y la migración al arrancar sólo desde las variables de `compose.yaml`.
4. **U2 (tope de las progresivas).** El diccionario del caso fija las progresivas en decimal 9,3: el máximo es 999999,999 km. Un valor mayor es una regla del alta que no se cumple (422). Va a la spec (FR-006 y un caso en la historia 2) y a la columna del modelo de datos.
5. **I3.** El usuario del token de desarrollo, de 200 caracteres como máximo.
6. **I4, I5 e I7.** Corregilos como dice el informe.
7. **Lo demás** (U1, A1, U3, C3, U4, U5, U6, I6, T1, D1, A2, U7, C4, F1) queda como está en esta vuelta.
