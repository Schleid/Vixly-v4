using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CompanyShipments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompanyUseByUserId",
                schema: "ops",
                table: "Shipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompanyUse",
                schema: "ops",
                table: "Shipments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompanyAccount",
                schema: "ops",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CompanyAccount",
                schema: "ops",
                table: "Customers",
                columns: new[] { "TenantId", "IsCompanyAccount" },
                unique: true,
                filter: "[IsCompanyAccount] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Customers_CompanyAccount",
                schema: "ops",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CompanyUseByUserId",
                schema: "ops",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "IsCompanyUse",
                schema: "ops",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "IsCompanyAccount",
                schema: "ops",
                table: "Customers");
        }
    }
}
