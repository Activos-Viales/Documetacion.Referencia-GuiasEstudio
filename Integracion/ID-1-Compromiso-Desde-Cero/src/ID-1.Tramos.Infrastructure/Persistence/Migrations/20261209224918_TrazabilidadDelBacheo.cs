using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tramos.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Propia de ID-1 (I4, HC-8): la fecha y el autor del bacheo. Las columnas, generadas con dotnet ef
    /// (migrations add TrazabilidadDelBacheo); el disparador, escrito a mano.
    /// </summary>
    public partial class TrazabilidadDelBacheo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AutorDeLaModificacion",
                table: "Bacheos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AutorDelAlta",
                table: "Bacheos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FechaDeAlta",
                table: "Bacheos",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FechaDeModificacion",
                table: "Bacheos",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            // Escrito a mano (propio de ID-1, I4): lo mismo que la migración Trazabilidad de EJ-N3.15 hace con el tramo,
            // ahora con el bacheo. EF Core no genera disparadores.
            // 1. Sin el valor por defecto '' que EF Core les dio a los autores: sirve para que los bacheos que ya
            //    existían reciban la columna obligatoria, y después dejaría entrar un bacheo sin autor.
            // 2. El disparador del bacheo usa la misma función que el del tramo, tramos_trazabilidad() (de la migración
            //    Trazabilidad): la fecha la pone la base, el alta no se reescribe, y el autor lo trae la aplicación;
            //    cualquier otra cuenta firma con su propio nombre. Los permisos del bacheo ya los dio Trazabilidad.
            migrationBuilder.Sql("""
                ALTER TABLE "Bacheos" ALTER COLUMN "AutorDelAlta" DROP DEFAULT,
                                      ALTER COLUMN "AutorDeLaModificacion" DROP DEFAULT;
                CREATE TRIGGER "TR_Bacheos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Bacheos"
                  FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Escrito a mano: primero el disparador, después las columnas.
            migrationBuilder.Sql("""DROP TRIGGER "TR_Bacheos_Trazabilidad" ON "Bacheos";""");

            migrationBuilder.DropColumn(
                name: "AutorDeLaModificacion",
                table: "Bacheos");

            migrationBuilder.DropColumn(
                name: "AutorDelAlta",
                table: "Bacheos");

            migrationBuilder.DropColumn(
                name: "FechaDeAlta",
                table: "Bacheos");

            migrationBuilder.DropColumn(
                name: "FechaDeModificacion",
                table: "Bacheos");
        }
    }
}
