using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DoorPickupAreas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DoorPickupOffered",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CollectionAreas",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PostalCodes = table.Column<string>(type: "varchar(4000)", unicode: false, maxLength: 4000, nullable: false),
                    Cities = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Weekdays = table.Column<int>(type: "int", nullable: false),
                    WindowFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                    WindowTo = table.Column<TimeOnly>(type: "time", nullable: false),
                    CutoffDays = table.Column<int>(type: "int", nullable: false),
                    CutoffTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: true),
                    Fee = table.Column<int>(type: "int", nullable: false),
                    FeeAmount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    FreeFromPieces = table.Column<int>(type: "int", nullable: true),
                    MissedFee = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Dates = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CollectionAreas_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalSchema: "ops",
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CollectionAreas_TenantId",
                schema: "ops",
                table: "CollectionAreas",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CollectionAreas_TenantId_Name",
                schema: "ops",
                table: "CollectionAreas",
                columns: new[] { "TenantId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CollectionAreas_WarehouseId",
                schema: "ops",
                table: "CollectionAreas",
                column: "WarehouseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CollectionAreas",
                schema: "ops");

            migrationBuilder.DropColumn(
                name: "DoorPickupOffered",
                schema: "ops",
                table: "TenantSettings");
        }
    }
}
