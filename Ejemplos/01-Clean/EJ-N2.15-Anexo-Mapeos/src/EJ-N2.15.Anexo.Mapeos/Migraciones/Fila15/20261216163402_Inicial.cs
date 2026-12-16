using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anexo.Mapeos.Migraciones.Fila15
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

            // Agregado a mano: la función escalar que el modelo mapea con HasDbFunction.
            migrationBuilder.Sql("""
                CREATE FUNCTION area_bacheada_m2(p_tramo uuid)
                RETURNS numeric
                LANGUAGE sql STABLE
                AS $$
                    SELECT coalesce(sum(b."AreaM2"), 0) FROM "Bacheos" b WHERE b."TramoId" = p_tramo
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION area_bacheada_m2(uuid);");

            migrationBuilder.DropTable(
                name: "Bacheos");

            migrationBuilder.DropTable(
                name: "Tramos");
        }
    }
}
