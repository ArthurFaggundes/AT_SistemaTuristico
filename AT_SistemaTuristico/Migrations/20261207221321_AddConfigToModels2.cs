using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AT_SistemaTuristico.Migrations
{
    /// <inheritdoc />
    public partial class AddConfigToModels2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 1,
                column: "DataInicio",
                value: new DateTime(2027, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 2,
                column: "DataInicio",
                value: new DateTime(2027, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 3,
                column: "DataInicio",
                value: new DateTime(2027, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 1,
                column: "DataReserva",
                value: new DateTime(2027, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 2,
                column: "DataReserva",
                value: new DateTime(2027, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 3,
                column: "DataReserva",
                value: new DateTime(2027, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 1,
                column: "DataInicio",
                value: new DateTime(2026, 12, 7, 19, 6, 53, 113, DateTimeKind.Local).AddTicks(4791));

            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 2,
                column: "DataInicio",
                value: new DateTime(2026, 12, 7, 19, 6, 53, 117, DateTimeKind.Local).AddTicks(5750));

            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 3,
                column: "DataInicio",
                value: new DateTime(2026, 12, 7, 19, 6, 53, 117, DateTimeKind.Local).AddTicks(5777));

            migrationBuilder.UpdateData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 1,
                column: "DataReserva",
                value: new DateTime(2026, 12, 7, 19, 6, 53, 123, DateTimeKind.Local).AddTicks(5589));

            migrationBuilder.UpdateData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 2,
                column: "DataReserva",
                value: new DateTime(2026, 12, 7, 19, 6, 53, 123, DateTimeKind.Local).AddTicks(7275));

            migrationBuilder.UpdateData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 3,
                column: "DataReserva",
                value: new DateTime(2026, 12, 7, 19, 6, 53, 123, DateTimeKind.Local).AddTicks(7281));
        }
    }
}
