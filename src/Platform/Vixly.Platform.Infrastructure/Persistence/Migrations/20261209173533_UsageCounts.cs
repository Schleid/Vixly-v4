using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UsageCounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TenantUsageCounts",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Day = table.Column<DateOnly>(type: "date", nullable: false),
                    Staff = table.Column<int>(type: "int", nullable: false),
                    Invited = table.Column<int>(type: "int", nullable: false),
                    ActiveStaff30 = table.Column<int>(type: "int", nullable: false),
                    Agents = table.Column<int>(type: "int", nullable: false),
                    Customers = table.Column<int>(type: "int", nullable: true),
                    PortalCustomers = table.Column<int>(type: "int", nullable: true),
                    NewCustomers = table.Column<int>(type: "int", nullable: true),
                    Shipments = table.Column<int>(type: "int", nullable: false),
                    ReportedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantUsageCounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TenantUsageCounts_Tenants_PlatformTenantId",
                        column: x => x.PlatformTenantId,
                        principalSchema: "platform",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsageSettings",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    CountCustomers = table.Column<bool>(type: "bit", nullable: false),
                    CountCustomersSinceUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsageSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsageSettings_Users_UpdatedByUserId",
                        column: x => x.UpdatedByUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TenantUsageCounts_Day",
                schema: "platform",
                table: "TenantUsageCounts",
                column: "Day");

            migrationBuilder.CreateIndex(
                name: "IX_TenantUsageCounts_OnePerDay",
                schema: "platform",
                table: "TenantUsageCounts",
                columns: new[] { "PlatformTenantId", "Day" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsageSettings_Key",
                schema: "platform",
                table: "UsageSettings",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsageSettings_UpdatedByUserId",
                schema: "platform",
                table: "UsageSettings",
                column: "UpdatedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TenantUsageCounts",
                schema: "platform");

            migrationBuilder.DropTable(
                name: "UsageSettings",
                schema: "platform");
        }
    }
}
