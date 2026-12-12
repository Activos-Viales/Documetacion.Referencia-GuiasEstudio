using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tramos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CatalogoYSemilla : Migration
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

            migrationBuilder.InsertData(
                table: "Zonas",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Zona Norte" },
                    { 2, "Zona Sur" }
                });

            migrationBuilder.InsertData(
                table: "Rutas",
                columns: new[] { "Codigo", "Nombre", "ZonaId" },
                values: new object[,]
                {
                    { "RH0001", "Ruta del sur", 2 },
                    { "RN9998", "Ruta del puerto", 1 },
                    { "RN9999", "Ruta de ejemplo", 1 }
                });

            migrationBuilder.InsertData(
                table: "Tramos",
                columns: new[] { "Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-999900200000"), "RN99990020", 12.5m, 0m, "RN9999", 1 },
                    { new Guid("00000000-0000-0000-0000-999900300000"), "RN99990030", 20m, 12.5m, "RN9999", 2 }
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

            migrationBuilder.DeleteData(
                table: "Rutas",
                keyColumn: "Codigo",
                keyValue: "RH0001");

            migrationBuilder.DeleteData(
                table: "Rutas",
                keyColumn: "Codigo",
                keyValue: "RN9998");

            migrationBuilder.DeleteData(
                table: "Tramos",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-999900200000"));

            migrationBuilder.DeleteData(
                table: "Tramos",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-999900300000"));

            migrationBuilder.DeleteData(
                table: "Rutas",
                keyColumn: "Codigo",
                keyValue: "RN9999");

            migrationBuilder.DeleteData(
                table: "Zonas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Zonas",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
