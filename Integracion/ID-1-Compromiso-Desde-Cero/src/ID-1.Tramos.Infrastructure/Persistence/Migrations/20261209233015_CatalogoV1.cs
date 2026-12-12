using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tramos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CatalogoV1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosDeBacheo",
                columns: table => new
                {
                    Codigo = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosDeBacheo", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "Superficies",
                columns: table => new
                {
                    Codigo = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Superficies", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "TiposDeActivo",
                columns: table => new
                {
                    Codigo = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Naturaleza = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDeActivo", x => x.Codigo);
                });

            migrationBuilder.InsertData(
                table: "EstadosDeBacheo",
                columns: new[] { "Codigo", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Registrado, sin reparar", "Detectado" },
                    { 2, "Registrado como reparado", "Reparado" }
                });

            migrationBuilder.InsertData(
                table: "Superficies",
                columns: new[] { "Codigo", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Tramo con calzada pavimentada", "Pavimentada" },
                    { 2, "Tramo sin pavimentar", "NoPavimentada" }
                });

            migrationBuilder.InsertData(
                table: "TiposDeActivo",
                columns: new[] { "Codigo", "Naturaleza", "Nombre" },
                values: new object[,]
                {
                    { 1, "Puntual", "Bacheo o daño de pavimento" },
                    { 2, "Lineal", "Señal horizontal" },
                    { 3, "Puntual", "Señal vertical" },
                    { 4, "Lineal", "Banquina" },
                    { 5, null, "Alcantarilla" },
                    { 6, null, "Defensa" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tramos_Superficie",
                table: "Tramos",
                column: "Superficie");

            migrationBuilder.CreateIndex(
                name: "IX_Bacheos_Estado",
                table: "Bacheos",
                column: "Estado");

            migrationBuilder.AddForeignKey(
                name: "FK_Bacheos_EstadosDeBacheo_Estado",
                table: "Bacheos",
                column: "Estado",
                principalTable: "EstadosDeBacheo",
                principalColumn: "Codigo",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tramos_Superficies_Superficie",
                table: "Tramos",
                column: "Superficie",
                principalTable: "Superficies",
                principalColumn: "Codigo",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bacheos_EstadosDeBacheo_Estado",
                table: "Bacheos");

            migrationBuilder.DropForeignKey(
                name: "FK_Tramos_Superficies_Superficie",
                table: "Tramos");

            migrationBuilder.DropTable(
                name: "EstadosDeBacheo");

            migrationBuilder.DropTable(
                name: "Superficies");

            migrationBuilder.DropTable(
                name: "TiposDeActivo");

            migrationBuilder.DropIndex(
                name: "IX_Tramos_Superficie",
                table: "Tramos");

            migrationBuilder.DropIndex(
                name: "IX_Bacheos_Estado",
                table: "Bacheos");
        }
    }
}
