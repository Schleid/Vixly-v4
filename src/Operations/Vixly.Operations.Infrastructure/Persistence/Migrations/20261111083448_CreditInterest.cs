using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreditInterest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ChargeInterest",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestMinimum",
                schema: "ops",
                table: "TenantSettings",
                type: "decimal(14,2)",
                precision: 14,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestMonthlyRate",
                schema: "ops",
                table: "TenantSettings",
                type: "decimal(6,3)",
                precision: 6,
                scale: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InterestMonth",
                schema: "ops",
                table: "CreditAccounts",
                type: "varchar(7)",
                unicode: false,
                maxLength: 7,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChargeInterest",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "InterestMinimum",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "InterestMonthlyRate",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "InterestMonth",
                schema: "ops",
                table: "CreditAccounts");
        }
    }
}
