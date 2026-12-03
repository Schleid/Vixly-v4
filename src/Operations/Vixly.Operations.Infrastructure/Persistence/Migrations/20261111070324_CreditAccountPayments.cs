using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreditAccountPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AccountPaymentId",
                schema: "ops",
                table: "Payments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ChargedAmount",
                schema: "ops",
                table: "Invoices",
                type: "decimal(14,2)",
                precision: 14,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ChargedOn",
                schema: "ops",
                table: "Invoices",
                type: "date",
                nullable: true);

            // Credit accounts (owner, 2026-11-11, section 11): each invoice already charged keeps the day it was charged and what was charged.
            // In EXEC: the script runs as one batch, where the new columns do not exist yet when it is compiled.
            migrationBuilder.Sql(@"EXEC(N'
UPDATE i SET
    i.[ChargedOn] = CAST(i.[AccountRequestedUtc] AS date),
    i.[ChargedAmount] = i.[Total] - i.[CreditedTotal] + i.[RefundedTotal]
        - ISNULL((SELECT SUM(p.[Total]) FROM [ops].[Payments] p WHERE p.[InvoiceId] = i.[Id] AND p.[TakenUtc] < i.[AccountRequestedUtc]), 0)
FROM [ops].[Invoices] i
WHERE i.[OnAccount] = 2 AND i.[ChargedOn] IS NULL AND i.[AccountRequestedUtc] IS NOT NULL;')");

            migrationBuilder.CreateTable(
                name: "AccountPayments",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Number = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    TakenByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TakenUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CurrencyCode = table.Column<string>(type: "char(3)", unicode: false, fixedLength: true, maxLength: 3, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    BalanceBefore = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    RequestKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tenders = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountPayments_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "ops",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountPayments_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalSchema: "ops",
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_AccountPaymentId",
                schema: "ops",
                table: "Payments",
                column: "AccountPaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TenantId_AccountPaymentId",
                schema: "ops",
                table: "Payments",
                columns: new[] { "TenantId", "AccountPaymentId" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountPayments_CustomerId",
                schema: "ops",
                table: "AccountPayments",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountPayments_TenantId",
                schema: "ops",
                table: "AccountPayments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountPayments_TenantId_CustomerId_TakenUtc",
                schema: "ops",
                table: "AccountPayments",
                columns: new[] { "TenantId", "CustomerId", "TakenUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountPayments_TenantId_Number",
                schema: "ops",
                table: "AccountPayments",
                columns: new[] { "TenantId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountPayments_TenantId_RequestKey",
                schema: "ops",
                table: "AccountPayments",
                columns: new[] { "TenantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountPayments_WarehouseId",
                schema: "ops",
                table: "AccountPayments",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_AccountPayments_AccountPaymentId",
                schema: "ops",
                table: "Payments",
                column: "AccountPaymentId",
                principalSchema: "ops",
                principalTable: "AccountPayments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_AccountPayments_AccountPaymentId",
                schema: "ops",
                table: "Payments");

            migrationBuilder.DropTable(
                name: "AccountPayments",
                schema: "ops");

            migrationBuilder.DropIndex(
                name: "IX_Payments_AccountPaymentId",
                schema: "ops",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_TenantId_AccountPaymentId",
                schema: "ops",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "AccountPaymentId",
                schema: "ops",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "ChargedAmount",
                schema: "ops",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ChargedOn",
                schema: "ops",
                table: "Invoices");
        }
    }
}
