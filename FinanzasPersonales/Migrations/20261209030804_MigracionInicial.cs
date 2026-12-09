using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinanzasPersonales.Migrations
{
    /// <inheritdoc />
    public partial class MigracionInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gastos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gastos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gastos_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Supermercado, delivery, restaurantes", "Comida" },
                    { 2, "Colectivo, nafta, Uber", "Transporte" },
                    { 3, "Luz, agua, gas, internet", "Servicios" },
                    { 4, "Salidas, streaming, juegos", "Entretenimiento" }
                });

            migrationBuilder.InsertData(
                table: "Gastos",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Fecha", "Monto" },
                values: new object[,]
                {
                    { 1, 1, "Compra en el supermercado", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 25000m },
                    { 2, 2, "Carga SUBE", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 5000m },
                    { 3, 3, "Factura de luz", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 18500.50m },
                    { 4, 4, "Suscripción a Netflix", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 8999.99m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Nombre",
                table: "Categorias",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gastos_CategoriaId",
                table: "Gastos",
                column: "CategoriaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Gastos");

            migrationBuilder.DropTable(
                name: "Categorias");
        }
    }
}
