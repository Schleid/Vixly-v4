using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CountryContactPhonesOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                schema: "ops",
                table: "CountryContacts");

            migrationBuilder.DropColumn(
                name: "Hours",
                schema: "ops",
                table: "CountryContacts");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                schema: "ops",
                table: "CountryContacts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "ops",
                table: "CountryContacts",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Hours",
                schema: "ops",
                table: "CountryContacts",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                schema: "ops",
                table: "CountryContacts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
