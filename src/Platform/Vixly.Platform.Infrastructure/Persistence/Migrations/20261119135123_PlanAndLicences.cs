using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PlanAndLicences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LicenceNoticeForUtc",
                schema: "platform",
                table: "Subscriptions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LicenceNoticeStage",
                schema: "platform",
                table: "Subscriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "PendingByUserId",
                schema: "platform",
                table: "Subscriptions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PendingEffectiveUtc",
                schema: "platform",
                table: "Subscriptions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PendingLicences",
                schema: "platform",
                table: "Subscriptions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PendingPlanId",
                schema: "platform",
                table: "Subscriptions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PendingTerm",
                schema: "platform",
                table: "Subscriptions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PendingUtc",
                schema: "platform",
                table: "Subscriptions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PendingVersionId",
                schema: "platform",
                table: "Subscriptions",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LicenceNoticeForUtc",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "LicenceNoticeStage",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "PendingByUserId",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "PendingEffectiveUtc",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "PendingLicences",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "PendingPlanId",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "PendingTerm",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "PendingUtc",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "PendingVersionId",
                schema: "platform",
                table: "Subscriptions");
        }
    }
}
