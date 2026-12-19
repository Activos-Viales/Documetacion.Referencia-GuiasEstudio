using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LineaBase.Migrations
{
    /// <inheritdoc />
    public partial class LineaBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rutas",
                columns: table => new
                {
                    codigo = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("rutas_pkey", x => x.codigo);
                });

            migrationBuilder.CreateTable(
                name: "tramos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ruta_codigo = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    km_inicio = table.Column<decimal>(type: "numeric(7,3)", precision: 7, scale: 3, nullable: false),
                    km_fin = table.Column<decimal>(type: "numeric(7,3)", precision: 7, scale: 3, nullable: false),
                    superficie = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    ancho_m = table.Column<decimal>(type: "numeric(4,1)", precision: 4, scale: 1, nullable: true),
                    observaciones = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tramos_pkey", x => x.id);
                    table.ForeignKey(
                        name: "tramos_ruta_codigo_fkey",
                        column: x => x.ruta_codigo,
                        principalTable: "rutas",
                        principalColumn: "codigo");
                });

            migrationBuilder.CreateIndex(
                name: "ix_tramos_codigo",
                table: "tramos",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tramos_ruta_codigo",
                table: "tramos",
                column: "ruta_codigo");

            // Lo que el scaffold no leyó (paso 8): sin esto, una base creada desde cero sale distinta de la heredada.
            migrationBuilder.Sql("""
                ALTER TABLE tramos ADD CONSTRAINT ck_tramos_superficie CHECK (superficie IN ('asfalto', 'ripio', 'tierra'));
                """);

            migrationBuilder.Sql("""
                CREATE VIEW tramos_por_ruta AS
                    SELECT r.codigo, r.nombre, count(t.id) AS tramos
                    FROM rutas r LEFT JOIN tramos t ON t.ruta_codigo = r.codigo
                    GROUP BY r.codigo, r.nombre;
                """);

            migrationBuilder.Sql("""
                CREATE FUNCTION km_de_ruta(p_ruta varchar) RETURNS numeric
                    LANGUAGE sql STABLE
                    AS $$ SELECT coalesce(sum(km_fin - km_inicio), 0) FROM tramos WHERE ruta_codigo = p_ruta $$;
                """);

            migrationBuilder.Sql("""
                CREATE PROCEDURE registrar_tramo(p_codigo varchar, p_ruta varchar, p_km_inicio numeric, p_km_fin numeric, p_superficie varchar)
                    LANGUAGE sql
                    AS $$ INSERT INTO tramos (codigo, ruta_codigo, km_inicio, km_fin, superficie) VALUES (p_codigo, p_ruta, p_km_inicio, p_km_fin, p_superficie) $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE registrar_tramo(varchar, varchar, numeric, numeric, varchar);");
            migrationBuilder.Sql("DROP FUNCTION km_de_ruta(varchar);");
            migrationBuilder.Sql("DROP VIEW tramos_por_ruta;");

            migrationBuilder.DropTable(
                name: "tramos");

            migrationBuilder.DropTable(
                name: "rutas");
        }
    }
}
