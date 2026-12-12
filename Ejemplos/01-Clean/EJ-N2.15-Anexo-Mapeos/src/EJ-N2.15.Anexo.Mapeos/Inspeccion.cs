using Microsoft.EntityFrameworkCore;

namespace Anexo.Mapeos;

/// <summary>
/// «Qué queda en la base»: lo que PostgreSQL tiene después de aplicar la migración, leído de su
/// catálogo (tablas, columnas con su tipo, restricciones e índices), sin pasar por EF.
/// </summary>
public static class InspeccionDeLaBase
{
    public static async Task ImprimirAsync(DbContext db)
    {
        var c = db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync();
        try
        {
            var extensiones = await Ayuda.FilasAsync(c,
                "select extname || ' ' || extversion from pg_extension where extname <> 'plpgsql' order by 1");
            if (extensiones.Count > 0)
                Console.WriteLine($"   extensiones: {string.Join(", ", extensiones.Select(e => e[0]))}");

            var tablas = await Ayuda.FilasAsync(c, """
                select c.relname from pg_class c join pg_namespace n on n.oid = c.relnamespace
                where n.nspname = 'public' and c.relkind = 'r'
                  and c.relname not like '\_\_EF%' and c.relname <> 'spatial_ref_sys'
                order by 1
                """);
            foreach (var tabla in tablas.Select(t => t[0]))
            {
                Console.WriteLine($"   tabla \"{tabla}\"");
                foreach (var col in await Ayuda.FilasAsync(c, """
                    select a.attname, format_type(a.atttypid, a.atttypmod), case when a.attnotnull then 'not null' else 'null' end
                    from pg_attribute a
                    where a.attrelid = to_regclass(quote_ident(@t)) and a.attnum > 0 and not a.attisdropped
                    order by a.attnum
                    """, ("t", tabla)))
                    Console.WriteLine($"     columna {col[0]}: {col[1]}, {col[2]}");
                foreach (var res in await Ayuda.FilasAsync(c, """
                    select conname, pg_get_constraintdef(oid) from pg_constraint
                    where conrelid = to_regclass(quote_ident(@t)) order by contype, conname
                    """, ("t", tabla)))
                    Console.WriteLine($"     restricción {res[0]}: {res[1]}");
                foreach (var ix in await Ayuda.FilasAsync(c, """
                    select indexname, indexdef from pg_indexes
                    where schemaname = 'public' and tablename = @t order by 1
                    """, ("t", tabla)))
                    Console.WriteLine($"     índice {ix[0]}: {ix[1]}");
            }
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }
}
