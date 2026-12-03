using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Claims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ClaimApprovalLimit",
                schema: "ops",
                table: "TenantSettings",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimDamageDays",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimDelayDays",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimLossDays",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimShortageDays",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Claims",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Number = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    FoundOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CurrencyCode = table.Column<string>(type: "varchar(3)", unicode: false, maxLength: 3, nullable: false),
                    AmountClaimed = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OpenedByCustomer = table.Column<bool>(type: "bit", nullable: false),
                    OpenedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeadlineOn = table.Column<DateOnly>(type: "date", nullable: true),
                    Late = table.Column<bool>(type: "bit", nullable: false),
                    Responsibility = table.Column<int>(type: "int", nullable: false),
                    ResponsibilityNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Reserve = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    CoverNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    InsurerReference = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Adjuster = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Outcome = table.Column<int>(type: "int", nullable: true),
                    DecisionReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Deductible = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Reduction = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    Offered = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    DecidedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DecidedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ApprovedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ApprovedAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    SettlementMethod = table.Column<int>(type: "int", nullable: true),
                    SettledAmount = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    SettlementReference = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    SettledByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SettledUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ClosedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastCommandKey = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    ParcelIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Entries = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Files = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Recoveries = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Claims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Claims_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "ops",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Claims_Shipments_ShipmentId",
                        column: x => x.ShipmentId,
                        principalSchema: "ops",
                        principalTable: "Shipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Claims_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalSchema: "ops",
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Claims_CustomerId",
                schema: "ops",
                table: "Claims",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_ShipmentId",
                schema: "ops",
                table: "Claims",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_TenantId",
                schema: "ops",
                table: "Claims",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_TenantId_CustomerId_CreatedUtc",
                schema: "ops",
                table: "Claims",
                columns: new[] { "TenantId", "CustomerId", "CreatedUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Claims_TenantId_Number",
                schema: "ops",
                table: "Claims",
                columns: new[] { "TenantId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Claims_TenantId_ShipmentId_Kind_Status",
                schema: "ops",
                table: "Claims",
                columns: new[] { "TenantId", "ShipmentId", "Kind", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Claims_TenantId_WarehouseId_Status_CreatedUtc",
                schema: "ops",
                table: "Claims",
                columns: new[] { "TenantId", "WarehouseId", "Status", "CreatedUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Claims_WarehouseId",
                schema: "ops",
                table: "Claims",
                column: "WarehouseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Claims",
                schema: "ops");

            migrationBuilder.DropColumn(
                name: "ClaimApprovalLimit",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "ClaimDamageDays",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "ClaimDelayDays",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "ClaimLossDays",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "ClaimShortageDays",
                schema: "ops",
                table: "TenantSettings");
        }
    }
}
