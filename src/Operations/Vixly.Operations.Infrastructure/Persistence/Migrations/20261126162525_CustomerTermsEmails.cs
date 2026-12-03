using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CustomerTermsEmails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmailCursor",
                schema: "ops",
                table: "CustomerTermsDocuments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EmailCustomers",
                schema: "ops",
                table: "CustomerTermsDocuments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EmailedUtc",
                schema: "ops",
                table: "CustomerTermsDocuments",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailCursor",
                schema: "ops",
                table: "CustomerTermsDocuments");

            migrationBuilder.DropColumn(
                name: "EmailCustomers",
                schema: "ops",
                table: "CustomerTermsDocuments");

            migrationBuilder.DropColumn(
                name: "EmailedUtc",
                schema: "ops",
                table: "CustomerTermsDocuments");
        }
    }
}
