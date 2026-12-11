using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    // Existing settings rows get the agreed starting values (owner, 2026-12-09): every trial email on, 5, 3 and 10, Monday 8:00 Eastern.
    public partial class TrialEmails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EndingSoonDays",
                schema: "platform",
                table: "UsageSettings",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "EndingSoonOn",
                schema: "platform",
                table: "UsageSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "GoingColdDays",
                schema: "platform",
                table: "UsageSettings",
                type: "int",
                nullable: false,
                defaultValue: 5);

            migrationBuilder.AddColumn<bool>(
                name: "GoingColdOn",
                schema: "platform",
                table: "UsageSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "SummaryHour",
                schema: "platform",
                table: "UsageSettings",
                type: "int",
                nullable: false,
                defaultValue: 8);

            migrationBuilder.AddColumn<string>(
                name: "SummaryTimeZone",
                schema: "platform",
                table: "UsageSettings",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                defaultValue: "America/New_York");

            migrationBuilder.AddColumn<int>(
                name: "TakingOffCustomers",
                schema: "platform",
                table: "UsageSettings",
                type: "int",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<bool>(
                name: "TakingOffOn",
                schema: "platform",
                table: "UsageSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "WeeklySummaryOn",
                schema: "platform",
                table: "UsageSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "WeeklySummarySentFor",
                schema: "platform",
                table: "UsageSettings",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastStaffSignInUtc",
                schema: "platform",
                table: "TenantUsageCounts",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UsageAlertRecipients",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsageAlertRecipients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsageAlertRecipients_Users_PlatformUserId",
                        column: x => x.PlatformUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsageAlerts",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    AlertKey = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    Recipients = table.Column<int>(type: "int", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsageAlerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsageAlerts_Tenants_PlatformTenantId",
                        column: x => x.PlatformTenantId,
                        principalSchema: "platform",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UsageAlertRecipients_OnePerUser",
                schema: "platform",
                table: "UsageAlertRecipients",
                column: "PlatformUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsageAlerts_CreatedUtc",
                schema: "platform",
                table: "UsageAlerts",
                column: "CreatedUtc");

            migrationBuilder.CreateIndex(
                name: "IX_UsageAlerts_OncePerKey",
                schema: "platform",
                table: "UsageAlerts",
                columns: new[] { "PlatformTenantId", "Kind", "AlertKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UsageAlertRecipients",
                schema: "platform");

            migrationBuilder.DropTable(
                name: "UsageAlerts",
                schema: "platform");

            migrationBuilder.DropColumn(
                name: "EndingSoonDays",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "EndingSoonOn",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "GoingColdDays",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "GoingColdOn",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "SummaryHour",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "SummaryTimeZone",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "TakingOffCustomers",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "TakingOffOn",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "WeeklySummaryOn",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "WeeklySummarySentFor",
                schema: "platform",
                table: "UsageSettings");

            migrationBuilder.DropColumn(
                name: "LastStaffSignInUtc",
                schema: "platform",
                table: "TenantUsageCounts");
        }
    }
}
