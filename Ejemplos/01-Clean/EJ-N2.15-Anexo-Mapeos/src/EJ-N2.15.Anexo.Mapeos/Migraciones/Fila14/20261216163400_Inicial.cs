using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anexo.Mapeos.Migraciones.Fila14
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tramos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tramos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bacheos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InicioKm = table.Column<decimal>(type: "numeric(9,3)", precision: 9, scale: 3, nullable: false),
                    AreaM2 = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false),
                    TramoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bacheos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bacheos_Tramos_TramoId",
                        column: x => x.TramoId,
                        principalTable: "Tramos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bacheos_TramoId",
                table: "Bacheos",
                column: "TramoId");

            // Agregado a mano: la función que la entidad sin clave lee. La migración la crea; no crea una tabla para BacheoDeTramo.
            migrationBuilder.Sql("""
                CREATE FUNCTION bacheos_de_tramo(p_tramo uuid)
                RETURNS TABLE ("BacheoId" uuid, "InicioKm" numeric(9,3), "AreaM2" numeric(7,2))
                LANGUAGE sql STABLE
                AS $$
                    SELECT b."Id", b."InicioKm", b."AreaM2" FROM "Bacheos" b WHERE b."TramoId" = p_tramo ORDER BY b."InicioKm"
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION bacheos_de_tramo(uuid);");

            migrationBuilder.DropTable(
                name: "Bacheos");

            migrationBuilder.DropTable(
                name: "Tramos");
        }
    }
}
