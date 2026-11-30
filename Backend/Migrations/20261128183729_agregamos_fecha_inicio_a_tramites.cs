using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class agregamos_fecha_inicio_a_tramites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaInicio",
                table: "Tramites",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.UpdateData(
                table: "Tramites",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaInicio",
                value: new DateOnly(2026, 11, 10));

            migrationBuilder.UpdateData(
                table: "Tramites",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaInicio",
                value: new DateOnly(2026, 11, 10));

            //los tramites que ya estaban cargados quedan con la fecha de hoy (en vez de 01/01/0001)
            migrationBuilder.Sql("UPDATE \"Tramites\" SET \"FechaInicio\" = CURRENT_DATE WHERE \"FechaInicio\" = '0001-01-01';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaInicio",
                table: "Tramites");
        }
    }
}
