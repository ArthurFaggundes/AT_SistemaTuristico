using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AT_SistemaTuristico.Migrations
{
    /// <inheritdoc />
    public partial class AddConfigToModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Destinos_Pacotes Turisticos_PacoteTuristicoId",
                table: "Destinos");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Clientes_ClienteId",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Pacotes Turisticos_PacoteTuristicoId",
                table: "Reservas");

            migrationBuilder.DropIndex(
                name: "IX_Destinos_PacoteTuristicoId",
                table: "Destinos");

            migrationBuilder.DropColumn(
                name: "PacoteTuristicoId",
                table: "Destinos");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataReserva",
                table: "Reservas",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<decimal>(
                name: "Preco",
                table: "Pacotes Turisticos",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "PacoteDestino",
                columns: table => new
                {
                    DestinosId = table.Column<int>(type: "int", nullable: false),
                    PacoteTuristicoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PacoteDestino", x => new { x.DestinosId, x.PacoteTuristicoId });
                    table.ForeignKey(
                        name: "FK_PacoteDestino_Destinos_DestinosId",
                        column: x => x.DestinosId,
                        principalTable: "Destinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PacoteDestino_Pacotes Turisticos_PacoteTuristicoId",
                        column: x => x.PacoteTuristicoId,
                        principalTable: "Pacotes Turisticos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Destinos",
                columns: new[] { "Id", "Nome" },
                values: new object[,]
                {
                    { 1, "Praia do Forte" },
                    { 2, "Cidade do Rio de Janeiro" },
                    { 3, "Serra do Cipó" }
                });

            migrationBuilder.InsertData(
                table: "Pacotes Turisticos",
                columns: new[] { "Id", "CapacidadeMaxima", "DataInicio", "Preco", "Titulo" },
                values: new object[,]
                {
                    { 1, 10, new DateTime(2026, 12, 7, 19, 6, 53, 113, DateTimeKind.Local).AddTicks(4791), 500.00m, "Praia do Forte para os Amigos" },
                    { 2, 15, new DateTime(2026, 12, 7, 19, 6, 53, 117, DateTimeKind.Local).AddTicks(5750), 750.00m, "Cidade do Rio de Janeiro para a Família" },
                    { 3, 20, new DateTime(2026, 12, 7, 19, 6, 53, 117, DateTimeKind.Local).AddTicks(5777), 1000.00m, "Serra do Cipó para o Condomínio" }
                });

            migrationBuilder.InsertData(
                table: "Reservas",
                columns: new[] { "Id", "ClienteId", "DataReserva", "PacoteTuristicoId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 7, 19, 6, 53, 123, DateTimeKind.Local).AddTicks(5589), 1 },
                    { 2, 2, new DateTime(2026, 12, 7, 19, 6, 53, 123, DateTimeKind.Local).AddTicks(7275), 2 },
                    { 3, 3, new DateTime(2026, 12, 7, 19, 6, 53, 123, DateTimeKind.Local).AddTicks(7281), 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PacoteDestino_PacoteTuristicoId",
                table: "PacoteDestino",
                column: "PacoteTuristicoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Clientes_ClienteId",
                table: "Reservas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Pacotes Turisticos_PacoteTuristicoId",
                table: "Reservas",
                column: "PacoteTuristicoId",
                principalTable: "Pacotes Turisticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Clientes_ClienteId",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Pacotes Turisticos_PacoteTuristicoId",
                table: "Reservas");

            migrationBuilder.DropTable(
                name: "PacoteDestino");

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Destinos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pacotes Turisticos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataReserva",
                table: "Reservas",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "date");

            migrationBuilder.AlterColumn<decimal>(
                name: "Preco",
                table: "Pacotes Turisticos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AddColumn<int>(
                name: "PacoteTuristicoId",
                table: "Destinos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Destinos_PacoteTuristicoId",
                table: "Destinos",
                column: "PacoteTuristicoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Destinos_Pacotes Turisticos_PacoteTuristicoId",
                table: "Destinos",
                column: "PacoteTuristicoId",
                principalTable: "Pacotes Turisticos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Clientes_ClienteId",
                table: "Reservas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Pacotes Turisticos_PacoteTuristicoId",
                table: "Reservas",
                column: "PacoteTuristicoId",
                principalTable: "Pacotes Turisticos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
