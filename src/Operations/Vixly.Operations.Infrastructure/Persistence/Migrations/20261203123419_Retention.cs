using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Retention : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "TextsRemovedUtc",
                schema: "ops",
                table: "Tickets",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KeepClosedAccountsMonths",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KeepConversationsMonths",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KeepPhotosMonths",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KeepTextLogMonths",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "TextsRemovedUtc",
                schema: "ops",
                table: "Claims",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RetentionRuns",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Accounts = table.Column<int>(type: "int", nullable: false),
                    Waiting = table.Column<int>(type: "int", nullable: false),
                    Photos = table.Column<int>(type: "int", nullable: false),
                    Conversations = table.Column<int>(type: "int", nullable: false),
                    TextLog = table.Column<int>(type: "int", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RetentionRuns", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RetentionRuns_TenantId",
                schema: "ops",
                table: "RetentionRuns",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RetentionRuns_TenantId_CreatedUtc",
                schema: "ops",
                table: "RetentionRuns",
                columns: new[] { "TenantId", "CreatedUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RetentionRuns",
                schema: "ops");

            migrationBuilder.DropColumn(
                name: "TextsRemovedUtc",
                schema: "ops",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "KeepClosedAccountsMonths",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "KeepConversationsMonths",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "KeepPhotosMonths",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "KeepTextLogMonths",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "TextsRemovedUtc",
                schema: "ops",
                table: "Claims");
        }
    }
}
