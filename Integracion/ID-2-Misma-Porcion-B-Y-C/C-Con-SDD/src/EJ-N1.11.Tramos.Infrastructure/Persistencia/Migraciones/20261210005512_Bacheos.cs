using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tramos.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Bacheos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_tramos_codigo",
                table: "tramos");

            migrationBuilder.AddUniqueConstraint(
                name: "ux_tramos_codigo",
                table: "tramos",
                column: "codigo");

            migrationBuilder.CreateTable(
                name: "bacheos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tramo_codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    progresiva = table.Column<decimal>(type: "numeric(9,3)", precision: 9, scale: 3, nullable: false),
                    area = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    autor_alta = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    autor_modificacion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    fecha_alta = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    fecha_modificacion = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bacheos", x => x.id);
                    table.ForeignKey(
                        name: "fk_bacheos_tramos",
                        column: x => x.tramo_codigo,
                        principalTable: "tramos",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bacheos_tramo_progresiva",
                table: "bacheos",
                columns: new[] { "tramo_codigo", "progresiva" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bacheos");

            migrationBuilder.DropUniqueConstraint(
                name: "ux_tramos_codigo",
                table: "tramos");

            migrationBuilder.CreateIndex(
                name: "ux_tramos_codigo",
                table: "tramos",
                column: "codigo",
                unique: true);
        }
    }
}
