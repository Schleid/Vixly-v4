using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TenantDeletions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CloseAfterSubscriptionEndedDays",
                schema: "platform",
                table: "CompanyDataSettings",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.AddColumn<int>(
                name: "DeleteAfterDays",
                schema: "platform",
                table: "CompanyDataSettings",
                type: "int",
                nullable: false,
                defaultValue: 90);

            migrationBuilder.AddColumn<bool>(
                name: "DeletionOn",
                schema: "platform",
                table: "CompanyDataSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReminderDays",
                schema: "platform",
                table: "CompanyDataSettings",
                type: "int",
                nullable: false,
                defaultValue: 7);

            migrationBuilder.AddColumn<int>(
                name: "UnpaidKeepDays",
                schema: "platform",
                table: "CompanyDataSettings",
                type: "int",
                nullable: false,
                defaultValue: 365);

            migrationBuilder.CreateTable(
                name: "TenantDeletions",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClosedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DueUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LimitUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StatusChangedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    HoldReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HeldByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NoticeSentUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReminderSentUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantDeletions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TenantDeletions_Tenants_PlatformTenantId",
                        column: x => x.PlatformTenantId,
                        principalSchema: "platform",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TenantDeletions_Users_HeldByUserId",
                        column: x => x.HeldByUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TenantDeletions_HeldByUserId",
                schema: "platform",
                table: "TenantDeletions",
                column: "HeldByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantDeletions_PlatformTenantId_Status",
                schema: "platform",
                table: "TenantDeletions",
                columns: new[] { "PlatformTenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_TenantDeletions_Status_DueUtc",
                schema: "platform",
                table: "TenantDeletions",
                columns: new[] { "Status", "DueUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TenantDeletions",
                schema: "platform");

            migrationBuilder.DropColumn(
                name: "CloseAfterSubscriptionEndedDays",
                schema: "platform",
                table: "CompanyDataSettings");

            migrationBuilder.DropColumn(
                name: "DeleteAfterDays",
                schema: "platform",
                table: "CompanyDataSettings");

            migrationBuilder.DropColumn(
                name: "DeletionOn",
                schema: "platform",
                table: "CompanyDataSettings");

            migrationBuilder.DropColumn(
                name: "ReminderDays",
                schema: "platform",
                table: "CompanyDataSettings");

            migrationBuilder.DropColumn(
                name: "UnpaidKeepDays",
                schema: "platform",
                table: "CompanyDataSettings");
        }
    }
}
