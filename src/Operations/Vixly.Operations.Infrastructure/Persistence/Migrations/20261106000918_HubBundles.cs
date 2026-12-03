using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class HubBundles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ForwardUtc",
                schema: "ops",
                table: "Parcels",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "HubBundleId",
                schema: "ops",
                table: "Parcels",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Kind",
                schema: "ops",
                table: "Bundles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentBundleId",
                schema: "ops",
                table: "Bundles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parcels_HubBundleId",
                schema: "ops",
                table: "Parcels",
                column: "HubBundleId");

            migrationBuilder.CreateIndex(
                name: "IX_Parcels_TenantId_HubBundleId",
                schema: "ops",
                table: "Parcels",
                columns: new[] { "TenantId", "HubBundleId" },
                filter: "[HubBundleId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Parcels_TenantId_WarehouseId_ForwardUtc",
                schema: "ops",
                table: "Parcels",
                columns: new[] { "TenantId", "WarehouseId", "ForwardUtc" },
                filter: "[ForwardUtc] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Bundles_ParentBundleId",
                schema: "ops",
                table: "Bundles",
                column: "ParentBundleId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundles_TenantId_ParentBundleId",
                schema: "ops",
                table: "Bundles",
                columns: new[] { "TenantId", "ParentBundleId" },
                filter: "[ParentBundleId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Bundles_Bundles_ParentBundleId",
                schema: "ops",
                table: "Bundles",
                column: "ParentBundleId",
                principalSchema: "ops",
                principalTable: "Bundles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Parcels_Bundles_HubBundleId",
                schema: "ops",
                table: "Parcels",
                column: "HubBundleId",
                principalSchema: "ops",
                principalTable: "Bundles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bundles_Bundles_ParentBundleId",
                schema: "ops",
                table: "Bundles");

            migrationBuilder.DropForeignKey(
                name: "FK_Parcels_Bundles_HubBundleId",
                schema: "ops",
                table: "Parcels");

            migrationBuilder.DropIndex(
                name: "IX_Parcels_HubBundleId",
                schema: "ops",
                table: "Parcels");

            migrationBuilder.DropIndex(
                name: "IX_Parcels_TenantId_HubBundleId",
                schema: "ops",
                table: "Parcels");

            migrationBuilder.DropIndex(
                name: "IX_Parcels_TenantId_WarehouseId_ForwardUtc",
                schema: "ops",
                table: "Parcels");

            migrationBuilder.DropIndex(
                name: "IX_Bundles_ParentBundleId",
                schema: "ops",
                table: "Bundles");

            migrationBuilder.DropIndex(
                name: "IX_Bundles_TenantId_ParentBundleId",
                schema: "ops",
                table: "Bundles");

            migrationBuilder.DropColumn(
                name: "ForwardUtc",
                schema: "ops",
                table: "Parcels");

            migrationBuilder.DropColumn(
                name: "HubBundleId",
                schema: "ops",
                table: "Parcels");

            migrationBuilder.DropColumn(
                name: "Kind",
                schema: "ops",
                table: "Bundles");

            migrationBuilder.DropColumn(
                name: "ParentBundleId",
                schema: "ops",
                table: "Bundles");
        }
    }
}
