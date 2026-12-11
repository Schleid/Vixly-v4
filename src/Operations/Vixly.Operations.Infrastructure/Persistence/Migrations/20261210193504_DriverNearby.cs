using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DriverNearby : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DriverNearby",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "DriverNearbyAlsoEmail",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "DriverNearbyMinutes",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: false,
                defaultValue: 5);

            migrationBuilder.AddColumn<string>(
                name: "NearTokenHash",
                schema: "ops",
                table: "DeliveryStops",
                type: "char(64)",
                unicode: false,
                fixedLength: true,
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NearbyMinutes",
                schema: "ops",
                table: "DeliveryStops",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "NearbyUtc",
                schema: "ops",
                table: "DeliveryStops",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RoadCheckedUtc",
                schema: "ops",
                table: "DeliveryStops",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RoadChecks",
                schema: "ops",
                table: "DeliveryStops",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RoadMinutes",
                schema: "ops",
                table: "DeliveryStops",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryStops_NearTokenHash",
                schema: "ops",
                table: "DeliveryStops",
                column: "NearTokenHash",
                unique: true,
                filter: "[NearTokenHash] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DeliveryStops_NearTokenHash",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "DriverNearby",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "DriverNearbyAlsoEmail",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "DriverNearbyMinutes",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "NearTokenHash",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "NearbyMinutes",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "NearbyUtc",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "RoadCheckedUtc",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "RoadChecks",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "RoadMinutes",
                schema: "ops",
                table: "DeliveryStops");
        }
    }
}
