using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tramos.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "rutas",
                columns: table => new
                {
                    codigo = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rutas", x => x.codigo);
                });

            migrationBuilder.CreateTable(
                name: "tramos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ruta_codigo = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    superficie = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    progresiva_inicial = table.Column<decimal>(type: "numeric(9,3)", precision: 9, scale: 3, nullable: false),
                    progresiva_final = table.Column<decimal>(type: "numeric(9,3)", precision: 9, scale: 3, nullable: false),
                    autor_alta = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    fecha_alta = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tramos", x => x.id);
                    table.ForeignKey(
                        name: "fk_tramos_rutas",
                        column: x => x.ruta_codigo,
                        principalTable: "rutas",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_tramos_ruta_progresiva",
                table: "tramos",
                columns: new[] { "ruta_codigo", "progresiva_inicial" });

            migrationBuilder.CreateIndex(
                name: "ux_tramos_codigo",
                table: "tramos",
                column: "codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tramos");

            migrationBuilder.DropTable(
                name: "rutas");
        }
    }
}
