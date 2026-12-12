# EJ-N1.13 · Salida de los ejercicios de C# (T-N1.0.2)

Los dos ejercicios del material de C# de la guía 1 (T-N1.0.2, parte 4) se escriben a mano sobre una copia de este ejemplo. Esta salida los corre tal como los da el texto, con la falla provocada, y suma dos sondas que el mismo tema afirma: que un valor del `enum` mal escrito no compila, y a qué método enlaza el compilador `Prefijos.Contains(limpio[..2])` (`src/EJ-N1.13.Tramos.Domain/CodigoDeTramo.cs:L28`). El código del ejemplo no cambia: los archivos nuevos se escriben en la copia, dentro del contenedor, y se borran con él.

## Qué se corrió

- **Fecha:** 2026-12-09, de 10:01:41 a 10:02:21 (hora de Argentina; 13:01:41 a 13:02:21 UTC, como la muestra el contenedor en la primera y la última línea).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Paquetes:** los de `Directory.Packages.props`, en la raíz del repo: NUnit 4.3.2, `Microsoft.NET.Test.Sdk` y `NUnit3TestAdapter`.
- **Cómo se corre** (desde la raíz del repo, con el guion de abajo guardado como `material.sh` y el lector de IL como `Llamadas.cs`, los dos en una carpeta `<herramientas>` fuera del repo; el repo se monta sólo para leer):

```bash
docker run --rm -v "$PWD":/src:ro -v "<herramientas>":/herr:ro -w /tmp \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash -c "$(cat <herramientas>/material.sh)"
```

- **Red:** sólo para el restore de NuGet. Sin base y sin volúmenes.
- **Cómo se lee el enlace de `Contains`:** el compilador deja escrito en el `.dll` a qué método llama cada línea. `Llamadas.cs` es un programa de un solo archivo (`dotnet run Llamadas.cs`, desde el SDK 10) que lee el IL de cada método de una clase con `System.Reflection.Metadata`, de la biblioteca base, y lista sus llamadas. No baja paquetes.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 0 | `dotnet test` del proyecto de pruebas del dominio, antes de escribir nada | 0 | 21 en verde |
| 1 y 2 | Se escriben `ExcepcionTests.cs` y `IncompletosTests.cs`, tal como están en T-N1.0.2 | 0 | — |
| 3 | `dotnet test` del mismo proyecto | 0 | 23 en verde: las 21 de antes, `La_excepcion_trae_el_motivo` y `Se_cuentan_los_tramos_sin_codigo` |
| 4 | **Falla provocada:** `Is.EqualTo(1)` pasa a `Is.EqualTo(2)` | **1** | `Expected: 2`, `But was:  1`, con la línea de la prueba (`IncompletosTests.cs:line 14`); al reponer el `1`, vuelve a verde |
| 5 | **Falla provocada:** `Superficie.Pavimentda` en un archivo nuevo | build **1** | `error CS0117: 'Superficie' does not contain a definition for 'Pavimentda'`; al borrar el archivo, compila |
| 6 | El IL de `CodigoDeTramo.Crear` | 0 | `Prefijos.Contains(limpio[..2])` llama a `System.MemoryExtensions::Contains<…>`, después de convertir el arreglo (`op_Implicit` de un tipo genérico: el arreglo pasa a *span*). `limpio[2..].All(...)` sí llama a `System.Linq.Enumerable::All<…>` |

## Lo que sirve a quien lee

- **Los dos ejercicios pasan tal como están escritos,** junto con las 21 pruebas que ya tenía el proyecto.
- **El rojo de NUnit dice qué esperaba y qué obtuvo:** `Expected: 2` y `But was:  1`, más la expresión de la aserción y la línea.
- **Un valor del `enum` mal escrito no compila:** CS0117 dice que el tipo no tiene ese miembro. Qué pasa con un número fuera del `enum` no se corrió aquí.
- **`Contains` sobre un arreglo, con el SDK 10 y C# 14, no es el de LINQ:** el compilador eligió `MemoryExtensions.Contains`, el método de los *span*. Con ese enlace, las pruebas del formato del código (`CodigoDeTramoTests`) pasan (paso 3). `All` sobre un `string` sí es LINQ.

## Salida completa

Sin cortes. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. Las órdenes que van con `| tail` muestran sólo sus últimas líneas, y en ellas no se ve la línea `$`. En las líneas `$` las comillas no se ven: las de `--logger` y `--filter` van como en el guion.

```text
2026-12-09T13:01:41+00:00

### 0. Entorno y copia de EJ-N1.13

$ dotnet --version
10.0.403
[rc=0]
[rc=0]

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 21 ms - Tramos.Domain.Tests.dll (net10.0)
[rc=0]

### 1. Ejercicio 1: la excepción trae el motivo

$ cat tests/EJ-N1.13.Tramos.Domain.Tests/ExcepcionTests.cs
namespace Tramos.Domain.Tests;

public class ExcepcionTests
{
    [Test]
    public void La_excepcion_trae_el_motivo()
    {
        var error = Assert.Throws<DomainException>(
            () => Tramo.Crear(null, Superficie.Pavimentada, 5m, 5m));

        Assert.That(error!.Message, Does.Contain("mayor que la de origen"));
    }
}
[rc=0]

### 2. Ejercicio 2: lambda, LINQ y null

$ cat tests/EJ-N1.13.Tramos.Domain.Tests/IncompletosTests.cs
namespace Tramos.Domain.Tests;

public class IncompletosTests
{
    [Test]
    public void Se_cuentan_los_tramos_sin_codigo()
    {
        var tramos = new List<Tramo>
        {
            Tramo.Crear(null, Superficie.Pavimentada, 0m, 3m),
            Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.NoPavimentada, 3m, 7.5m),
        };

        Assert.That(tramos.Count(t => t.EstaIncompleto), Is.EqualTo(1));
    }
}
[rc=0]

### 3. Las dos pruebas, con el resto de las del dominio

$ dotnet test tests/EJ-N1.13.Tramos.Domain.Tests --logger console;verbosity=normal
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.13.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Domain.Tests -> /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
   NUnit3TestExecutor discovered 23 of 23 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Dos_codigos_con_el_mismo_texto_son_el_mismo_codigo [5 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002") [1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002A") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX12") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RP99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN999A0020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("") [< 1 ms]
  Passed La_excepcion_trae_el_motivo [1 ms]
  Passed Se_cuentan_los_tramos_sin_codigo [6 ms]
  Passed El_dominio_solo_usa_la_biblioteca_base_de_NET [2 ms]
  Passed Crear_con_ceros_de_mas_a_la_derecha_se_acepta [< 1 ms]
  Passed Crear_con_datos_validos_da_un_tramo_completo_con_su_longitud [< 1 ms]
  Passed Crear_con_el_destino_antes_del_origen_se_rechaza(20.0d,12.5d) [< 1 ms]
  Passed Crear_con_el_destino_antes_del_origen_se_rechaza(10.0d,10.0d) [< 1 ms]
  Passed Crear_con_la_progresiva_mas_grande_y_tres_decimales_se_acepta [< 1 ms]
  Passed Crear_con_mas_de_tres_decimales_se_rechaza("0","12.3456") [12 ms]
  Passed Crear_con_mas_de_tres_decimales_se_rechaza("0.0005","12.5") [< 1 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Crear_con_progresiva_de_origen_negativa_se_rechaza [< 1 ms]
  Passed Crear_con_una_progresiva_fuera_de_rango_se_rechaza("0","1000000") [< 1 ms]
  Passed Crear_con_una_progresiva_fuera_de_rango_se_rechaza("1000000","1000001") [< 1 ms]
  Passed Crear_sin_codigo_da_un_tramo_incompleto [< 1 ms]
  Passed Crear_sin_elegir_la_superficie_se_rechaza [< 1 ms]

Test Run Successful.
Total tests: 23
     Passed: 23
 Total time: 0.6259 Seconds
[rc=0]

### 4. Falla provocada: Is.EqualTo(1) pasa a Is.EqualTo(2)

$ grep -n Is.EqualTo tests/EJ-N1.13.Tramos.Domain.Tests/IncompletosTests.cs
14:        Assert.That(tramos.Count(t => t.EstaIncompleto), Is.EqualTo(2));
[rc=0]
$ dotnet test tests/EJ-N1.13.Tramos.Domain.Tests --filter FullyQualifiedName~IncompletosTests
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.13.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Domain.Tests -> /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Se_cuentan_los_tramos_sin_codigo [28 ms]
  Error Message:
     Assert.That(tramos.Count(t => t.EstaIncompleto), Is.EqualTo(2))
  Expected: 2
  But was:  1

  Stack Trace:
     at Tramos.Domain.Tests.IncompletosTests.Se_cuentan_los_tramos_sin_codigo() in /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/IncompletosTests.cs:line 14

1)    at Tramos.Domain.Tests.IncompletosTests.Se_cuentan_los_tramos_sin_codigo() in /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/IncompletosTests.cs:line 14



Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 28 ms - Tramos.Domain.Tests.dll (net10.0)
[rc=1]
[rc=0]

### 5. Falla provocada: un valor del enum mal escrito

$ cat tests/EJ-N1.13.Tramos.Domain.Tests/EnumMalEscrito.cs
namespace Tramos.Domain.Tests;

public static class EnumMalEscrito
{
    public static Superficie Valor => Superficie.Pavimentda;
}
[rc=0]
$ dotnet build tests/EJ-N1.13.Tramos.Domain.Tests
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.13.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
/tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/EnumMalEscrito.cs(5,50): error CS0117: 'Superficie' does not contain a definition for 'Pavimentda' [/tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/EJ-N1.13.Tramos.Domain.Tests.csproj]

Build FAILED.

/tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/EnumMalEscrito.cs(5,50): error CS0117: 'Superficie' does not contain a definition for 'Pavimentda' [/tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/EJ-N1.13.Tramos.Domain.Tests.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:01.17
[rc=1]
    0 Error(s)

Time Elapsed 00:00:01.84
[rc=0]

### 6. A qué método enlaza el compilador Prefijos.Contains (CodigoDeTramo.cs:L28)

$ sed -n 26,29p src/EJ-N1.13.Tramos.Domain/CodigoDeTramo.cs
        var limpio = valor.Trim().ToUpperInvariant();
        var formatoValido = limpio.Length == 10
            && Prefijos.Contains(limpio[..2])
            && limpio[2..].All(char.IsAsciiDigit);
[rc=0]

Time Elapsed 00:00:00.84
[rc=0]
$ dotnet run /tmp/herr/Llamadas.cs -- src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll CodigoDeTramo
CodigoDeTramo.get_EqualityContract:
  call System.Type::GetTypeFromHandle
CodigoDeTramo.get_Valor:
CodigoDeTramo.get_Ruta:
  call Tramos.Domain.CodigoDeTramo::get_Valor
  callvirt System.String::Substring
CodigoDeTramo..ctor:
  call System.Object::.ctor
CodigoDeTramo.Crear:
  call System.String::IsNullOrWhiteSpace
  newobj Tramos.Domain.DomainException::.ctor
  callvirt System.String::Trim
  callvirt System.String::ToUpperInvariant
  callvirt System.String::get_Length
  call (tipo genérico instanciado)::op_Implicit
  callvirt System.String::Substring
  call System.MemoryExtensions::Contains<…>
  callvirt System.String::Substring
  ldftn System.Char::IsAsciiDigit
  newobj (tipo genérico instanciado)::.ctor
  call System.Linq.Enumerable::All<…>
  call System.String::Concat
  newobj Tramos.Domain.DomainException::.ctor
  newobj Tramos.Domain.CodigoDeTramo::.ctor
CodigoDeTramo.ToString:
  call Tramos.Domain.CodigoDeTramo::get_Valor
CodigoDeTramo.PrintMembers:
  call System.Runtime.CompilerServices.RuntimeHelpers::EnsureSufficientExecutionStack
  callvirt System.Text.StringBuilder::Append
  call Tramos.Domain.CodigoDeTramo::get_Valor
  callvirt System.Text.StringBuilder::Append
  callvirt System.Text.StringBuilder::Append
  call Tramos.Domain.CodigoDeTramo::get_Ruta
  callvirt System.Text.StringBuilder::Append
CodigoDeTramo.op_Inequality:
  call Tramos.Domain.CodigoDeTramo::op_Equality
CodigoDeTramo.op_Equality:
  callvirt Tramos.Domain.CodigoDeTramo::Equals
CodigoDeTramo.GetHashCode:
  call (tipo genérico instanciado)::get_Default
  call Tramos.Domain.CodigoDeTramo::get_EqualityContract
  callvirt (tipo genérico instanciado)::GetHashCode
  call (tipo genérico instanciado)::get_Default
  callvirt (tipo genérico instanciado)::GetHashCode
CodigoDeTramo.Equals:
  call Tramos.Domain.CodigoDeTramo::Equals
CodigoDeTramo.Equals:
  call Tramos.Domain.CodigoDeTramo::get_EqualityContract
  callvirt Tramos.Domain.CodigoDeTramo::get_EqualityContract
  call System.Type::op_Equality
  call (tipo genérico instanciado)::get_Default
  callvirt (tipo genérico instanciado)::Equals
CodigoDeTramo.<Clone>$:
  newobj Tramos.Domain.CodigoDeTramo::.ctor
CodigoDeTramo..ctor:
  call System.Object::.ctor
CodigoDeTramo..cctor:
[rc=0]

2026-12-09T13:02:21+00:00
```

### El guion (`material.sh`)

```bash
set -u
paso(){ echo; echo "### $1"; echo; }
fin(){ echo "[rc=$1]"; }
corre(){ echo "\$ $*"; "$@"; r=$?; fin $r; return $r; }
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
date -Is

paso "0. Entorno y copia de EJ-N1.13"
corre dotnet --version
mkdir -p /tmp/w/Ejemplos/01-Clean && cp /src/global.json /src/Directory.Packages.props /tmp/w/ \
  && cp -r /src/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo /tmp/w/Ejemplos/01-Clean/ \
  && rm -rf /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/*/*/bin /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/*/*/obj; fin $?
cd /tmp/w/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo
T=tests/EJ-N1.13.Tramos.Domain.Tests
corre dotnet test $T 2>&1 | tail -n 3

paso "1. Ejercicio 1: la excepción trae el motivo"
cat > $T/ExcepcionTests.cs <<'EOF'
namespace Tramos.Domain.Tests;

public class ExcepcionTests
{
    [Test]
    public void La_excepcion_trae_el_motivo()
    {
        var error = Assert.Throws<DomainException>(
            () => Tramo.Crear(null, Superficie.Pavimentada, 5m, 5m));

        Assert.That(error!.Message, Does.Contain("mayor que la de origen"));
    }
}
EOF
corre cat $T/ExcepcionTests.cs

paso "2. Ejercicio 2: lambda, LINQ y null"
cat > $T/IncompletosTests.cs <<'EOF'
namespace Tramos.Domain.Tests;

public class IncompletosTests
{
    [Test]
    public void Se_cuentan_los_tramos_sin_codigo()
    {
        var tramos = new List<Tramo>
        {
            Tramo.Crear(null, Superficie.Pavimentada, 0m, 3m),
            Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.NoPavimentada, 3m, 7.5m),
        };

        Assert.That(tramos.Count(t => t.EstaIncompleto), Is.EqualTo(1));
    }
}
EOF
corre cat $T/IncompletosTests.cs

paso "3. Las dos pruebas, con el resto de las del dominio"
corre dotnet test $T --logger "console;verbosity=normal"

paso "4. Falla provocada: Is.EqualTo(1) pasa a Is.EqualTo(2)"
sed -i 's/Is.EqualTo(1)/Is.EqualTo(2)/' $T/IncompletosTests.cs
corre grep -n 'Is.EqualTo' $T/IncompletosTests.cs
corre dotnet test $T --filter "FullyQualifiedName~IncompletosTests"
sed -i 's/Is.EqualTo(2)/Is.EqualTo(1)/' $T/IncompletosTests.cs
corre dotnet test $T --filter "FullyQualifiedName~IncompletosTests" 2>&1 | tail -n 1

paso "5. Falla provocada: un valor del enum mal escrito"
cat > $T/EnumMalEscrito.cs <<'EOF'
namespace Tramos.Domain.Tests;

public static class EnumMalEscrito
{
    public static Superficie Valor => Superficie.Pavimentda;
}
EOF
corre cat $T/EnumMalEscrito.cs
corre dotnet build $T
rm $T/EnumMalEscrito.cs
corre dotnet build $T 2>&1 | tail -n 4

paso "6. A qué método enlaza el compilador Prefijos.Contains (CodigoDeTramo.cs:L28)"
corre sed -n '26,29p' src/EJ-N1.13.Tramos.Domain/CodigoDeTramo.cs
corre dotnet build src/EJ-N1.13.Tramos.Domain 2>&1 | tail -n 3
mkdir -p /tmp/herr && cp /herr/Llamadas.cs /tmp/herr/
corre dotnet run /tmp/herr/Llamadas.cs -- src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll CodigoDeTramo

echo; date -Is
```

### El lector de IL (`Llamadas.cs`)

```csharp
// Lista las llamadas de cada método de una clase, leyendo el IL del .dll compilado.
// Uso: dotnet run Llamadas.cs -- <ruta del .dll> <nombre de la clase>
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

var codigos = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
    .Select(f => (OpCode)f.GetValue(null)!).ToDictionary(o => (ushort)o.Value);
using var pe = new PEReader(File.OpenRead(args[0]));
var md = pe.GetMetadataReader();

string Tipo(EntityHandle h) => h.Kind switch
{
    HandleKind.TypeReference => md.GetString(md.GetTypeReference((TypeReferenceHandle)h).Namespace) + "." + md.GetString(md.GetTypeReference((TypeReferenceHandle)h).Name),
    HandleKind.TypeDefinition => md.GetString(md.GetTypeDefinition((TypeDefinitionHandle)h).Namespace) + "." + md.GetString(md.GetTypeDefinition((TypeDefinitionHandle)h).Name),
    HandleKind.TypeSpecification => "(tipo genérico instanciado)",
    _ => h.Kind.ToString(),
};
string Metodo(EntityHandle h) => h.Kind switch
{
    HandleKind.MemberReference => Tipo(md.GetMemberReference((MemberReferenceHandle)h).Parent) + "::" + md.GetString(md.GetMemberReference((MemberReferenceHandle)h).Name),
    HandleKind.MethodDefinition => Tipo(md.GetMethodDefinition((MethodDefinitionHandle)h).GetDeclaringType()) + "::" + md.GetString(md.GetMethodDefinition((MethodDefinitionHandle)h).Name),
    HandleKind.MethodSpecification => Metodo(md.GetMethodSpecification((MethodSpecificationHandle)h).Method) + "<…>",
    _ => h.Kind.ToString(),
};

foreach (var th in md.TypeDefinitions)
{
    var t = md.GetTypeDefinition(th);
    if (md.GetString(t.Name) != args[1]) continue;
    foreach (var mh in t.GetMethods())
    {
        var m = md.GetMethodDefinition(mh);
        if (m.RelativeVirtualAddress == 0) continue;
        var il = pe.GetMethodBody(m.RelativeVirtualAddress).GetILReader();
        Console.WriteLine($"{args[1]}.{md.GetString(m.Name)}:");
        while (il.RemainingBytes > 0)
        {
            ushort v = il.ReadByte();
            if (v == 0xFE) v = (ushort)(0xFE00 | il.ReadByte());
            var op = codigos[v];
            switch (op.OperandType)
            {
                case OperandType.InlineNone: break;
                case OperandType.ShortInlineBrTarget: case OperandType.ShortInlineI: case OperandType.ShortInlineVar: il.ReadByte(); break;
                case OperandType.InlineVar: il.ReadUInt16(); break;
                case OperandType.InlineI8: case OperandType.InlineR: il.ReadInt64(); break;
                case OperandType.InlineSwitch: var n = il.ReadInt32(); for (var i = 0; i < n; i++) il.ReadInt32(); break;
                case OperandType.InlineMethod:
                    var h = MetadataTokens.EntityHandle(il.ReadInt32());
                    Console.WriteLine($"  {op.Name} {Metodo(h)}");
                    break;
                default: il.ReadInt32(); break;
            }
        }
    }
}
```
