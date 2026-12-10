# EJ-N5.7 · La unitaria del tramo incompleto, vista en rojo

**Qué demuestra.** Una prueba unitaria pura de una sola regla del tramo: «un tramo sin código está incompleto» (diccionario de datos v1, campo «Código», en el caso de estudio). Cada prueba le da una entrada a `Tramo.Crear` y mira una salida, `EstaIncompleto`: una prueba por cada lado del límite, sin código y con código. No hay base, ni pantalla, ni dobles: si la regla pidiera un colaborador, ya no sería este tema (T-N5.2.2). La prueba se ve fallar una vez, con la regla rota a propósito, y después pasa.

**Temas.** T-N5.2.1 (capítulo de U-N5.2); T-N5.1.1 lo anuncia.

**Sobre el Domain de la cadena, sin copiarlo.** El proyecto de pruebas referencia por ruta relativa el `Domain` del último paso de la cadena del tramo de la guía 1, `01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/`. Esta carpeta no trae código de producción: sólo las pruebas.

| Archivo | Qué es |
| --- | --- |
| `tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs` | las dos pruebas: sin código, incompleto; con código, completo |
| `tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj` | NUnit, con las versiones de `Directory.Packages.props`, y la referencia al `Domain` de EJ-N3.16 |
| `EJ-N5.7-Tramo-Incompleto.slnx` | la solución de este ejemplo |

**Datos.** `RN99990020`, del km 0 al 12,5, y un tramo sin código del km 0 al 3. ILUSTRATIVOS, del conjunto de ejemplo del caso.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo (NUnit 4.3.2, NUnit3TestAdapter 5.0.0 y Microsoft.NET.Test.Sdk 17.14.0).

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N5.7-Tramo-Incompleto.slnx
```

**Cómo se ve el rojo** (desde esta carpeta; la última orden deja `Tramo.cs` como estaba):

```bash
D=../../01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain
cp $D/Tramo.cs /tmp/Tramo.cs.orig
sed -i 's/public bool EstaIncompleto => Codigo is null;/public bool EstaIncompleto => false;/' $D/Tramo.cs
dotnet test EJ-N5.7-Tramo-Incompleto.slnx
cp /tmp/Tramo.cs.orig $D/Tramo.cs
```

**Resultado esperado.** Las dos pruebas en verde. Con la regla rota, falla sólo `Un_tramo_sin_codigo_esta_incompleto` («Expected: True But was: False») y la otra sigue en verde. La salida capturada está en `SALIDA.md`.
