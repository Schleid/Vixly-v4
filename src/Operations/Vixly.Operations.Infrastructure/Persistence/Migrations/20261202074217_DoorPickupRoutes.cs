using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    // Door pickup step 3: stops before it are deliveries (Kind 1); the progress emails are on for every company.
    public partial class DoorPickupRoutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DeliveryStops_TenantId_RouteId_ShipmentId",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.AddColumn<bool>(
                name: "DoorPickupEmails",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CollectionRequestId",
                schema: "ops",
                table: "DeliveryStops",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Kind",
                schema: "ops",
                table: "DeliveryStops",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "PiecesTaken",
                schema: "ops",
                table: "DeliveryStops",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InvoiceId",
                schema: "ops",
                table: "CollectionRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MissNote",
                schema: "ops",
                table: "CollectionRequests",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MissReason",
                schema: "ops",
                table: "CollectionRequests",
                type: "varchar(40)",
                unicode: false,
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PickedUpUtc",
                schema: "ops",
                table: "CollectionRequests",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PiecesTaken",
                schema: "ops",
                table: "CollectionRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReceivedByUserId",
                schema: "ops",
                table: "CollectionRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReceivedUtc",
                schema: "ops",
                table: "CollectionRequests",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RouteId",
                schema: "ops",
                table: "CollectionRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Withdrawn",
                schema: "ops",
                table: "CollectionRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryStops_TenantId_RouteId_CollectionRequestId",
                schema: "ops",
                table: "DeliveryStops",
                columns: new[] { "TenantId", "RouteId", "CollectionRequestId" },
                unique: true,
                filter: "[CollectionRequestId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryStops_TenantId_RouteId_ShipmentId",
                schema: "ops",
                table: "DeliveryStops",
                columns: new[] { "TenantId", "RouteId", "ShipmentId" },
                unique: true,
                filter: "[Kind] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_CollectionRequests_TenantId_ShipmentId",
                schema: "ops",
                table: "CollectionRequests",
                columns: new[] { "TenantId", "ShipmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_CollectionRequests_TenantId_WarehouseId_Status_PickupDate",
                schema: "ops",
                table: "CollectionRequests",
                columns: new[] { "TenantId", "WarehouseId", "Status", "PickupDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DeliveryStops_TenantId_RouteId_CollectionRequestId",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropIndex(
                name: "IX_DeliveryStops_TenantId_RouteId_ShipmentId",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropIndex(
                name: "IX_CollectionRequests_TenantId_ShipmentId",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropIndex(
                name: "IX_CollectionRequests_TenantId_WarehouseId_Status_PickupDate",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "DoorPickupEmails",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "CollectionRequestId",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "Kind",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "PiecesTaken",
                schema: "ops",
                table: "DeliveryStops");

            migrationBuilder.DropColumn(
                name: "InvoiceId",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "MissNote",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "MissReason",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "PickedUpUtc",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "PiecesTaken",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "ReceivedByUserId",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "ReceivedUtc",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "RouteId",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "Withdrawn",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryStops_TenantId_RouteId_ShipmentId",
                schema: "ops",
                table: "DeliveryStops",
                columns: new[] { "TenantId", "RouteId", "ShipmentId" },
                unique: true);
        }
    }
}
