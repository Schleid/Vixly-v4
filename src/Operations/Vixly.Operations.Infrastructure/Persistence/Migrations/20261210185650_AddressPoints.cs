using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddressPoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AddressPoints",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressKey = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Source = table.Column<byte>(type: "tinyint", nullable: false),
                    Accuracy = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    NotFound = table.Column<bool>(type: "bit", nullable: false),
                    LocatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PlacedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressPoints", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AddressPoints_TenantId",
                schema: "ops",
                table: "AddressPoints",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AddressPoints_TenantId_AddressKey",
                schema: "ops",
                table: "AddressPoints",
                columns: new[] { "TenantId", "AddressKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AddressPoints",
                schema: "ops");
        }
    }
}
