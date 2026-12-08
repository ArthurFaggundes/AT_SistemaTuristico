using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AT_SistemaTuristico.Migrations
{
    /// <inheritdoc />
    public partial class UpdEx04 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CapacidadeMaxima", "Titulo" },
                values: new object[] { 1, "Praia do Forte só para você" });

            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 2,
                column: "CapacidadeMaxima",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 3,
                column: "CapacidadeMaxima",
                value: 50);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CapacidadeMaxima", "Titulo" },
                values: new object[] { 10, "Praia do Forte para os Amigos" });

            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 2,
                column: "CapacidadeMaxima",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 3,
                column: "CapacidadeMaxima",
                value: 20);
        }
    }
}
