using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceCenter.DAL.Migrations
{
    /// <inheritdoc />
    public partial class CorrectRmaTypesSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 3,
                column: "name",
                value: "Повторный (Гарантия СЦ)");

            migrationBuilder.UpdateData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 5,
                column: "name",
                value: "Диагностика");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 3,
                column: "name",
                value: "Повторный (Гарантия СЦ на прошлый ремонт)");

            migrationBuilder.UpdateData(
                table: "rma_types",
                keyColumn: "id",
                keyValue: 5,
                column: "name",
                value: "Предпродажная подготовка / Диагностика");
        }
    }
}
