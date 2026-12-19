using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LineaBase.Migrations
{
    /// <inheritdoc />
    public partial class SumaFechaDeRelevamiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "fecha_relevamiento",
                table: "tramos",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fecha_relevamiento",
                table: "tramos");
        }
    }
}
