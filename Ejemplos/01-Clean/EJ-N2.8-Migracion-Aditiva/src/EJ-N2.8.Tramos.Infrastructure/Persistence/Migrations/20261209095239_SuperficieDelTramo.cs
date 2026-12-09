using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tramos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SuperficieDelTramo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Superficie",
                table: "Tramos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Editado a mano, después de generarla. La columna nueva es obligatoria y la tabla ya tiene tramos:
            // la herramienta les pone 0 (defaultValue), y la restricción de catálogo, que sólo admite 1 y 2,
            // rechaza la migración entera. La superficie de cada tramo que ya estaba la da el dueño del dato;
            // aquí, el conjunto de ejemplo del caso de estudio (ILUSTRATIVO). Un tramo que no esté en la lista
            // sigue en 0, y la migración falla: la base no acepta un tramo sin superficie.
            migrationBuilder.Sql("""
                UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
                UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Tramos_Superficie",
                table: "Tramos",
                sql: "\"Superficie\" IN (1, 2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Tramos_Superficie",
                table: "Tramos");

            migrationBuilder.DropColumn(
                name: "Superficie",
                table: "Tramos");
        }
    }
}
