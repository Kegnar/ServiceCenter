using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServiceCenter.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "accounts",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    parent_id = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accounts", x => x.id);
                    table.ForeignKey(
                        name: "FK_accounts_accounts_parent_id",
                        column: x => x.parent_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "counterparties",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    is_company = table.Column<bool>(type: "boolean", nullable: false),
                    notice = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_counterparties", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "device_manufacturers",
                columns: table => new
                {
                    manufacturer_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_device_manufacturers", x => x.manufacturer_id);
                });

            migrationBuilder.CreateTable(
                name: "device_types",
                columns: table => new
                {
                    type_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_device_types", x => x.type_id);
                });

            migrationBuilder.CreateTable(
                name: "item_statuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_item_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "items",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    sku = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    is_serialized = table.Column<bool>(type: "boolean", nullable: false),
                    is_service = table.Column<bool>(type: "boolean", nullable: false),
                    price = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    warranty_time = table.Column<short>(type: "smallint", nullable: false),
                    is_hidden = table.Column<bool>(type: "boolean", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    notice = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_methods",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_methods", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "payment_points",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_points", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "positions",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_positions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rma_statuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rma_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rma_types",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rma_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "supply_order_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    supply_order_id = table.Column<int>(type: "integer", nullable: true),
                    item_id = table.Column<int>(type: "integer", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    purchase_price = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    SupplyOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supply_order_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "persons",
                columns: table => new
                {
                    counterparty_id = table.Column<int>(type: "integer", nullable: false),
                    first_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    middle_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    last_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    address = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    phone = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    email = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    notice = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persons", x => x.counterparty_id);
                    table.ForeignKey(
                        name: "FK_persons_counterparties_counterparty_id",
                        column: x => x.counterparty_id,
                        principalTable: "counterparties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "devices",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    serial_number = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    imei1 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    date_sold = table.Column<DateOnly>(type: "date", nullable: true),
                    type_id = table.Column<int>(type: "integer", nullable: true),
                    manufacturer_id = table.Column<int>(type: "integer", nullable: true),
                    device_model = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_devices", x => x.id);
                    table.ForeignKey(
                        name: "FK_devices_device_manufacturers_manufacturer_id",
                        column: x => x.manufacturer_id,
                        principalTable: "device_manufacturers",
                        principalColumn: "manufacturer_id");
                    table.ForeignKey(
                        name: "FK_devices_device_types_type_id",
                        column: x => x.type_id,
                        principalTable: "device_types",
                        principalColumn: "type_id");
                });

            migrationBuilder.CreateTable(
                name: "warranty_time",
                columns: table => new
                {
                    type_id = table.Column<int>(type: "integer", nullable: false),
                    manufacturer_id = table.Column<int>(type: "integer", nullable: false),
                    warranty_month = table.Column<short>(type: "smallint", nullable: false),
                    extended_warranty_month = table.Column<short>(type: "smallint", nullable: true),
                    extended_warranty_parts = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_warranty_time", x => new { x.type_id, x.manufacturer_id });
                    table.ForeignKey(
                        name: "FK_warranty_time_device_manufacturers_manufacturer_id",
                        column: x => x.manufacturer_id,
                        principalTable: "device_manufacturers",
                        principalColumn: "manufacturer_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_warranty_time_device_types_type_id",
                        column: x => x.type_id,
                        principalTable: "device_types",
                        principalColumn: "type_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "serialized_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    item_id = table.Column<int>(type: "integer", nullable: false),
                    serial_number = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    supply_item_id = table.Column<int>(type: "integer", nullable: true),
                    rma_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_serialized_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_serialized_items_item_statuses_status",
                        column: x => x.status,
                        principalTable: "item_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_serialized_items_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "stock_opt",
                columns: table => new
                {
                    item_id = table.Column<int>(type: "integer", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    purchase_price = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stock_opt", x => x.item_id);
                    table.ForeignKey(
                        name: "FK_stock_opt_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    position_id = table.Column<short>(type: "smallint", nullable: false),
                    first_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    middle_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    last_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    phone = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    email = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    login = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    notice = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employees", x => x.id);
                    table.ForeignKey(
                        name: "FK_employees_positions_position_id",
                        column: x => x.position_id,
                        principalTable: "positions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "companies",
                columns: table => new
                {
                    counterparty_id = table.Column<int>(type: "integer", nullable: false),
                    small_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    legal_name = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    legal_address = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    address = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    phone = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    email = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    tax_number = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    ogrn_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    kpp_number = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    chairman_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_companies", x => x.counterparty_id);
                    table.ForeignKey(
                        name: "FK_companies_counterparties_counterparty_id",
                        column: x => x.counterparty_id,
                        principalTable: "counterparties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_companies_persons_chairman_id",
                        column: x => x.chairman_id,
                        principalTable: "persons",
                        principalColumn: "counterparty_id");
                });

            migrationBuilder.CreateTable(
                name: "rma",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    device_id = table.Column<int>(type: "integer", nullable: true),
                    counterparty_id = table.Column<int>(type: "integer", nullable: false),
                    brought_by_person_id = table.Column<int>(type: "integer", nullable: true),
                    accepted_by_employee_id = table.Column<int>(type: "integer", nullable: false),
                    master_employee_id = table.Column<int>(type: "integer", nullable: true),
                    rma_type_id = table.Column<int>(type: "integer", nullable: true),
                    warranty_state = table.Column<bool>(type: "boolean", nullable: false),
                    external_rma_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    defect_description = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    accessories = table.Column<string>(type: "character varying(252)", maxLength: 252, nullable: true),
                    notice = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    status_id = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    closed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rma", x => x.id);
                    table.ForeignKey(
                        name: "FK_rma_counterparties_counterparty_id",
                        column: x => x.counterparty_id,
                        principalTable: "counterparties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rma_devices_device_id",
                        column: x => x.device_id,
                        principalTable: "devices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rma_employees_accepted_by_employee_id",
                        column: x => x.accepted_by_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rma_employees_master_employee_id",
                        column: x => x.master_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rma_persons_brought_by_person_id",
                        column: x => x.brought_by_person_id,
                        principalTable: "persons",
                        principalColumn: "counterparty_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rma_rma_statuses_status_id",
                        column: x => x.status_id,
                        principalTable: "rma_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_rma_rma_types_rma_type_id",
                        column: x => x.rma_type_id,
                        principalTable: "rma_types",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "supply_orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    supplier_id = table.Column<int>(type: "integer", nullable: false),
                    employee_id = table.Column<int>(type: "integer", nullable: false),
                    is_applied = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supply_orders", x => x.id);
                    table.ForeignKey(
                        name: "FK_supply_orders_counterparties_supplier_id",
                        column: x => x.supplier_id,
                        principalTable: "counterparties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_supply_orders_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "company_representatives",
                columns: table => new
                {
                    company_id = table.Column<int>(type: "integer", nullable: false),
                    person_id = table.Column<int>(type: "integer", nullable: false),
                    role = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    is_main_contact = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_representatives", x => new { x.company_id, x.person_id });
                    table.ForeignKey(
                        name: "FK_company_representatives_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "counterparty_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_company_representatives_persons_person_id",
                        column: x => x.person_id,
                        principalTable: "persons",
                        principalColumn: "counterparty_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "general_ledger",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    debit_account_id = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    credit_account_id = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    payment_point_id = table.Column<int>(type: "integer", nullable: true),
                    payment_method_id = table.Column<int>(type: "integer", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    employee_id = table.Column<int>(type: "integer", nullable: false),
                    counterparty_id = table.Column<int>(type: "integer", nullable: true),
                    rma_id = table.Column<int>(type: "integer", nullable: true),
                    notice = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_general_ledger", x => x.id);
                    table.ForeignKey(
                        name: "FK_general_ledger_accounts_credit_account_id",
                        column: x => x.credit_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_general_ledger_accounts_debit_account_id",
                        column: x => x.debit_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_general_ledger_counterparties_counterparty_id",
                        column: x => x.counterparty_id,
                        principalTable: "counterparties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_general_ledger_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_general_ledger_payment_methods_payment_method_id",
                        column: x => x.payment_method_id,
                        principalTable: "payment_methods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_general_ledger_payment_points_payment_point_id",
                        column: x => x.payment_point_id,
                        principalTable: "payment_points",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_general_ledger_rma_rma_id",
                        column: x => x.rma_id,
                        principalTable: "rma",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "rma_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    rma_id = table.Column<int>(type: "integer", nullable: false),
                    item_id = table.Column<int>(type: "integer", nullable: false),
                    quantity_ordered = table.Column<short>(type: "smallint", nullable: false),
                    quantity_consumed = table.Column<short>(type: "smallint", nullable: false),
                    price_sold = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: false),
                    purchase_price_fact = table.Column<decimal>(type: "numeric(19,2)", precision: 19, scale: 2, nullable: true),
                    added_by_employee_id = table.Column<int>(type: "integer", nullable: false),
                    serialized_item_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rma_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_rma_items_employees_added_by_employee_id",
                        column: x => x.added_by_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rma_items_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rma_items_rma_rma_id",
                        column: x => x.rma_id,
                        principalTable: "rma",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rma_items_serialized_items_serialized_item_id",
                        column: x => x.serialized_item_id,
                        principalTable: "serialized_items",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "rma_status_history",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    rma_id = table.Column<int>(type: "integer", nullable: false),
                    status_id = table.Column<int>(type: "integer", nullable: true),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    changed_by_employee_id = table.Column<int>(type: "integer", nullable: false),
                    comment = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rma_status_history", x => x.id);
                    table.ForeignKey(
                        name: "FK_rma_status_history_employees_changed_by_employee_id",
                        column: x => x.changed_by_employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rma_status_history_rma_rma_id",
                        column: x => x.rma_id,
                        principalTable: "rma",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rma_status_history_rma_statuses_status_id",
                        column: x => x.status_id,
                        principalTable: "rma_statuses",
                        principalColumn: "id");
                });

            migrationBuilder.InsertData(
                table: "accounts",
                columns: new[] { "id", "name", "parent_id" },
                values: new object[,]
                {
                    { "01", "Основные средства", null },
                    { "02", "Амортизация основных средств", null },
                    { "10", "Материалы и запчасти для ремонтов", null },
                    { "26", "Общехозяйственные расходы", null },
                    { "40", "Выпуск продукции (работ, услуг)", null },
                    { "41", "Товары", null },
                    { "50", "Касса", null },
                    { "51", "Расчетные счета", null },
                    { "57", "Переводы в пути", null },
                    { "60", "Расчеты с поставщиками и подрядчиками", null },
                    { "62", "Расчеты с покупателями и заказчиками", null },
                    { "68", "Расчеты по налогам и сборам", null },
                    { "69", "Расчеты по социальному страхованию и обеспечению", null },
                    { "70", "Расчеты с персоналом по оплате труда", null },
                    { "71", "Расчеты с подотчетными лицами", null },
                    { "73", "Расчеты с персоналом по прочим операциям", null },
                    { "80", "Уставный капитал", null },
                    { "90", "Продажи", null },
                    { "91", "Прочие доходы и расходы", null },
                    { "94", "Недостачи и потери от порчи ценностей", null },
                    { "96", "Резервы предстоящих расходов", null },
                    { "99", "Прибыли и убытки", null }
                });

            migrationBuilder.InsertData(
                table: "item_statuses",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "На складе" },
                    { 2, "В резерве" },
                    { 3, "Продано/Установлено" },
                    { 4, "В ремонте у поставщика" },
                    { 5, "Утеряно/Списано" }
                });

            migrationBuilder.InsertData(
                table: "payment_methods",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Наличные" },
                    { 2, "Банковский терминал (карта)" },
                    { 3, "Система быстрых платежей" },
                    { 4, "Оплата по реквизитам" }
                });

            migrationBuilder.InsertData(
                table: "rma_statuses",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Прием" },
                    { 2, "Диагностика" },
                    { 3, "Ремонт" },
                    { 4, "Готов" },
                    { 5, "Выдан" },
                    { 6, "Закрыт" }
                });

            migrationBuilder.InsertData(
                table: "accounts",
                columns: new[] { "id", "name", "parent_id" },
                values: new object[,]
                {
                    { "10.1", "Запчасти на основном складе", "10" },
                    { "10.2", "Запчасти, выданные под отчет", "10" },
                    { "41.1", "Товары на складах", "41" },
                    { "41.2", "Товары в движении", "41" },
                    { "69.1", "Расчеты по социальному страхованию", "69" },
                    { "69.2", "Расчеты по пенсионному страхованию", "69" },
                    { "69.3", "Расчеты по обязательному медицинскому страхованию", "69" },
                    { "73.1", "Расчеты по предоставленным займам", "73" },
                    { "73.2", "Расчеты по возмещению материального ущерба", "73" },
                    { "90.1", "Выручка", "90" },
                    { "90.2", "Себестоимость продаж", "90" },
                    { "90.3", "НДС", "90" },
                    { "90.4", "Акцизы", "90" },
                    { "90.9", "Прибыль/убыток от продаж", "90" },
                    { "91.1", "Прочие доходы", "91" },
                    { "91.2", "Прочие расходы", "91" },
                    { "91.9", "Сальдо прочих доходов и расходов", "91" },
                    { "41.1.1", "Основной склад", "41.1" },
                    { "41.1.2", "Витрина", "41.1" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_accounts_name",
                table: "accounts",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_accounts_parent_id",
                table: "accounts",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_companies_chairman_id",
                table: "companies",
                column: "chairman_id");

            migrationBuilder.CreateIndex(
                name: "IX_company_representatives_person_id",
                table: "company_representatives",
                column: "person_id");

            migrationBuilder.CreateIndex(
                name: "IX_devices_manufacturer_id",
                table: "devices",
                column: "manufacturer_id");

            migrationBuilder.CreateIndex(
                name: "IX_devices_type_id",
                table: "devices",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_employees_login",
                table: "employees",
                column: "login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employees_phone",
                table: "employees",
                column: "phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employees_position_id",
                table: "employees",
                column: "position_id");

            migrationBuilder.CreateIndex(
                name: "IX_general_ledger_counterparty_id",
                table: "general_ledger",
                column: "counterparty_id");

            migrationBuilder.CreateIndex(
                name: "IX_general_ledger_credit_account_id",
                table: "general_ledger",
                column: "credit_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_general_ledger_debit_account_id",
                table: "general_ledger",
                column: "debit_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_general_ledger_employee_id",
                table: "general_ledger",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_general_ledger_payment_method_id",
                table: "general_ledger",
                column: "payment_method_id");

            migrationBuilder.CreateIndex(
                name: "IX_general_ledger_payment_point_id",
                table: "general_ledger",
                column: "payment_point_id");

            migrationBuilder.CreateIndex(
                name: "IX_general_ledger_rma_id",
                table: "general_ledger",
                column: "rma_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_accepted_by_employee_id",
                table: "rma",
                column: "accepted_by_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_brought_by_person_id",
                table: "rma",
                column: "brought_by_person_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_counterparty_id",
                table: "rma",
                column: "counterparty_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_device_id",
                table: "rma",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_master_employee_id",
                table: "rma",
                column: "master_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_rma_type_id",
                table: "rma",
                column: "rma_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_status_id",
                table: "rma",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_items_added_by_employee_id",
                table: "rma_items",
                column: "added_by_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_items_item_id",
                table: "rma_items",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_items_rma_id",
                table: "rma_items",
                column: "rma_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_items_serialized_item_id",
                table: "rma_items",
                column: "serialized_item_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_status_history_changed_by_employee_id",
                table: "rma_status_history",
                column: "changed_by_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_status_history_rma_id",
                table: "rma_status_history",
                column: "rma_id");

            migrationBuilder.CreateIndex(
                name: "IX_rma_status_history_status_id",
                table: "rma_status_history",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_serialized_items_item_id",
                table: "serialized_items",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_serialized_items_status",
                table: "serialized_items",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_supply_orders_employee_id",
                table: "supply_orders",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_supply_orders_supplier_id",
                table: "supply_orders",
                column: "supplier_id");

            migrationBuilder.CreateIndex(
                name: "IX_warranty_time_manufacturer_id",
                table: "warranty_time",
                column: "manufacturer_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "company_representatives");

            migrationBuilder.DropTable(
                name: "general_ledger");

            migrationBuilder.DropTable(
                name: "rma_items");

            migrationBuilder.DropTable(
                name: "rma_status_history");

            migrationBuilder.DropTable(
                name: "stock_opt");

            migrationBuilder.DropTable(
                name: "supply_order_items");

            migrationBuilder.DropTable(
                name: "supply_orders");

            migrationBuilder.DropTable(
                name: "warranty_time");

            migrationBuilder.DropTable(
                name: "companies");

            migrationBuilder.DropTable(
                name: "accounts");

            migrationBuilder.DropTable(
                name: "payment_methods");

            migrationBuilder.DropTable(
                name: "payment_points");

            migrationBuilder.DropTable(
                name: "serialized_items");

            migrationBuilder.DropTable(
                name: "rma");

            migrationBuilder.DropTable(
                name: "item_statuses");

            migrationBuilder.DropTable(
                name: "items");

            migrationBuilder.DropTable(
                name: "devices");

            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "persons");

            migrationBuilder.DropTable(
                name: "rma_statuses");

            migrationBuilder.DropTable(
                name: "rma_types");

            migrationBuilder.DropTable(
                name: "device_manufacturers");

            migrationBuilder.DropTable(
                name: "device_types");

            migrationBuilder.DropTable(
                name: "positions");

            migrationBuilder.DropTable(
                name: "counterparties");
        }
    }
}
