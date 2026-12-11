using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeDiscounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EmployeeDiscounts",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "EmployeeDiscountAmount",
                schema: "ops",
                table: "Invoices",
                type: "decimal(14,2)",
                precision: 14,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EmployeeDiscountCapped",
                schema: "ops",
                table: "Invoices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeDiscountLevel",
                schema: "ops",
                table: "Invoices",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmployeeDiscountPercent",
                schema: "ops",
                table: "Invoices",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeDiscountUserId",
                schema: "ops",
                table: "Invoices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmployeeDiscountLevels",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Percent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    MonthlyCap = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    IsRetired = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeDiscountLevels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeDiscounts",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GivenByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    MonthUsed = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeDiscounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeDiscounts_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "ops",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeDiscounts_EmployeeDiscountLevels_LevelId",
                        column: x => x.LevelId,
                        principalSchema: "ops",
                        principalTable: "EmployeeDiscountLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_TenantId_EmployeeDiscountUserId_IssuedOn",
                schema: "ops",
                table: "Invoices",
                columns: new[] { "TenantId", "EmployeeDiscountUserId", "IssuedOn" },
                filter: "[EmployeeDiscountUserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDiscountLevels_TenantId",
                schema: "ops",
                table: "EmployeeDiscountLevels",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDiscountLevels_TenantId_IsRetired",
                schema: "ops",
                table: "EmployeeDiscountLevels",
                columns: new[] { "TenantId", "IsRetired" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDiscounts_CustomerId",
                schema: "ops",
                table: "EmployeeDiscounts",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDiscounts_LevelId",
                schema: "ops",
                table: "EmployeeDiscounts",
                column: "LevelId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDiscounts_TenantId",
                schema: "ops",
                table: "EmployeeDiscounts",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDiscounts_TenantId_CustomerId",
                schema: "ops",
                table: "EmployeeDiscounts",
                columns: new[] { "TenantId", "CustomerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDiscounts_TenantId_UserId",
                schema: "ops",
                table: "EmployeeDiscounts",
                columns: new[] { "TenantId", "UserId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeDiscounts",
                schema: "ops");

            migrationBuilder.DropTable(
                name: "EmployeeDiscountLevels",
                schema: "ops");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_TenantId_EmployeeDiscountUserId_IssuedOn",
                schema: "ops",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "EmployeeDiscounts",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "EmployeeDiscountAmount",
                schema: "ops",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "EmployeeDiscountCapped",
                schema: "ops",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "EmployeeDiscountLevel",
                schema: "ops",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "EmployeeDiscountPercent",
                schema: "ops",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "EmployeeDiscountUserId",
                schema: "ops",
                table: "Invoices");
        }
    }
}
