using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tramos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Trazabilidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AutorDeLaModificacion",
                table: "Tramos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AutorDelAlta",
                table: "Tramos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "DadoDeBaja",
                table: "Tramos",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FechaDeAlta",
                table: "Tramos",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FechaDeModificacion",
                table: "Tramos",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            // Escrito a mano: EF Core no genera roles, permisos ni disparadores. Va en la migración para que toda base
            // que se actualice los tenga, y en el mismo orden que el resto del esquema.
            // 1. Los dos roles de las vías que escriben, sin login: las cuentas de cada persona o programa se suman a
            //    uno de ellos (las crea quien administra la base). Los roles son del servidor, no de esta base: si ya
            //    existen, no se crean otra vez.
            // 2. Los permisos: las dos vías leen, dan de alta y modifican tramos; ninguna borra: la baja es lógica.
            // 3. El disparador de la trazabilidad: la fecha la pone la base, siempre; el alta no se reescribe; el autor
            //    lo trae la aplicación (de la identidad), y cualquier otra cuenta firma con su propio nombre.
            // 4. Sin el valor por defecto '' que EF Core les dio a los autores (arriba): sirve para que las filas que ya
            //    existían reciban la columna obligatoria, y después dejaría entrar una fila sin autor.
            migrationBuilder.Sql("""
                ALTER TABLE "Tramos" ALTER COLUMN "AutorDelAlta" DROP DEFAULT,
                                     ALTER COLUMN "AutorDeLaModificacion" DROP DEFAULT;

                DO $$
                BEGIN
                  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_aplicacion') THEN
                    CREATE ROLE tramos_aplicacion NOLOGIN;
                  END IF;
                  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
                    CREATE ROLE tramos_qgis NOLOGIN;
                  END IF;
                END $$;

                GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
                GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;

                CREATE FUNCTION tramos_trazabilidad() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                  IF TG_OP = 'INSERT' THEN
                    NEW."FechaDeAlta" := now();
                  ELSE
                    NEW."FechaDeAlta" := OLD."FechaDeAlta";
                    NEW."AutorDelAlta" := OLD."AutorDelAlta";
                  END IF;
                  NEW."FechaDeModificacion" := now();
                  IF NOT pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER') THEN
                    IF TG_OP = 'INSERT' THEN
                      NEW."AutorDelAlta" := session_user;
                    END IF;
                    NEW."AutorDeLaModificacion" := session_user;
                  END IF;
                  RETURN NEW;
                END $$;

                CREATE TRIGGER "TR_Tramos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Tramos"
                  FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Escrito a mano: deshace el disparador y los permisos. Los roles quedan: son del servidor y pueden
            // tener permisos en otras bases.
            migrationBuilder.Sql("""
                DROP TRIGGER "TR_Tramos_Trazabilidad" ON "Tramos";
                DROP FUNCTION tramos_trazabilidad();
                REVOKE ALL ON "Zonas", "Rutas", "Tramos" FROM tramos_aplicacion, tramos_qgis;
                """);

            migrationBuilder.DropColumn(
                name: "AutorDeLaModificacion",
                table: "Tramos");

            migrationBuilder.DropColumn(
                name: "AutorDelAlta",
                table: "Tramos");

            migrationBuilder.DropColumn(
                name: "DadoDeBaja",
                table: "Tramos");

            migrationBuilder.DropColumn(
                name: "FechaDeAlta",
                table: "Tramos");

            migrationBuilder.DropColumn(
                name: "FechaDeModificacion",
                table: "Tramos");
        }
    }
}
