using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SiteContact : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Draft_ContactEmail",
                schema: "ops",
                table: "TenantBrands",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Draft_ContactHours",
                schema: "ops",
                table: "TenantBrands",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Published_ContactEmail",
                schema: "ops",
                table: "TenantBrands",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Published_ContactHours",
                schema: "ops",
                table: "TenantBrands",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Draft_ContactEmail",
                schema: "ops",
                table: "TenantBrands");

            migrationBuilder.DropColumn(
                name: "Draft_ContactHours",
                schema: "ops",
                table: "TenantBrands");

            migrationBuilder.DropColumn(
                name: "Published_ContactEmail",
                schema: "ops",
                table: "TenantBrands");

            migrationBuilder.DropColumn(
                name: "Published_ContactHours",
                schema: "ops",
                table: "TenantBrands");
        }
    }
}
