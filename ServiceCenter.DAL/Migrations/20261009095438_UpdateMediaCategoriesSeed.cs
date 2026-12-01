using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServiceCenter.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMediaCategoriesSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_field_service",
                table: "rma",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "media_categories",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_media_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "visit_statuses",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_visit_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rma_media",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    rma_id = table.Column<int>(type: "integer", nullable: false),
                    added_by_employee_id = table.Column<int>(type: "integer", nullable: false),
                    media_category_id = table.Column<short>(type: "smallint", nullable: false),
                    file_path = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    file_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    file_size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    comment = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rma_media", x => x.id);
                    table.CheckConstraint("CK_RmaMedia_FileSizeBytes", "file_size_bytes > 0");
                    table.ForeignKey(
                        name: "FK_rma_media_employees_added_by_employee_id",
                        column: x => x.added_by_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rma_media_media_categories_media_category_id",
                        column: x => x.media_category_id,
                        principalTable: "media_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rma_media_rma_rma_id",
                        column: x => x.rma_id,
                        principalTable: "rma",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rma_visits",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    rma_id = table.Column<int>(type: "integer", nullable: false),
                    employee_id = table.Column<int>(type: "integer", nullable: false),
                    scheduled_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actual_arrival_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    visit_address = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    report = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    status = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rma_visits", x => x.id);
                    table.ForeignKey(
                        name: "FK_rma_visits_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rma_visits_rma_rma_id",
                        column: x => x.rma_id,
                        principalTable: "rma",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rma_visits_visit_statuses_status",
                        column: x => x.status,
                        principalTable: "visit_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "media_categories",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { (short)1, "Дефект" },
                    { (short)2, "Неисправный компонент" },
                    { (short)3, "Документы о покупке" },
                    { (short)4, "Серийный номер" },
                    { (short)5, "Акт" },
                    { (short)6, "Прочее" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_rma_media_added_by_employee_id",
                table: "rma_media",
                column: "added_by_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_media_media_category_id",
                table: "rma_media",
                column: "media_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_media_rma_id",
                table: "rma_media",
                column: "rma_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_visits_employee_id",
                table: "rma_visits",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_visits_rma_id",
                table: "rma_visits",
                column: "rma_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_visits_status",
                table: "rma_visits",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rma_media");

            migrationBuilder.DropTable(
                name: "rma_visits");

            migrationBuilder.DropTable(
                name: "media_categories");

            migrationBuilder.DropTable(
                name: "visit_statuses");

            migrationBuilder.DropColumn(
                name: "is_field_service",
                table: "rma");
        }
    }
}
