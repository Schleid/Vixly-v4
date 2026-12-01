using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TenantDeletionResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CleanedUtc",
                schema: "platform",
                table: "TenantDeletions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedFiles",
                schema: "platform",
                table: "TenantDeletions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "DeletedRows",
                schema: "platform",
                table: "TenantDeletions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeletedUtc",
                schema: "platform",
                table: "TenantDeletions",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CleanedUtc",
                schema: "platform",
                table: "TenantDeletions");

            migrationBuilder.DropColumn(
                name: "DeletedFiles",
                schema: "platform",
                table: "TenantDeletions");

            migrationBuilder.DropColumn(
                name: "DeletedRows",
                schema: "platform",
                table: "TenantDeletions");

            migrationBuilder.DropColumn(
                name: "DeletedUtc",
                schema: "platform",
                table: "TenantDeletions");
        }
    }
}
