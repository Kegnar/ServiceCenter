using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServiceCenter.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddRmaTypesSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "rma_types",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Платный" },
                    { 2, "Гарантийный" },
                    { 3, "Повторный (Гарантия СЦ)" },
                    { 4, "Страховой / Корпоративный" },
                    { 5, "Диагностика" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 5);
        }
    }
}
