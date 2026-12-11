using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DataRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DataRequestDays",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.AddColumn<bool>(
                name: "PrivacyBeforeSignUp",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "AnonymisedUtc",
                schema: "ops",
                table: "Customers",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DataRequests",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    ReceivedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Details = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataRequests_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "ops",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataRequestEntries",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Step = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataRequestEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataRequestEntries_DataRequests_DataRequestId",
                        column: x => x.DataRequestId,
                        principalSchema: "ops",
                        principalTable: "DataRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataRequestEntries_DataRequestId",
                schema: "ops",
                table: "DataRequestEntries",
                column: "DataRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequestEntries_TenantId",
                schema: "ops",
                table: "DataRequestEntries",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequestEntries_TenantId_DataRequestId_CreatedUtc",
                schema: "ops",
                table: "DataRequestEntries",
                columns: new[] { "TenantId", "DataRequestId", "CreatedUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_CustomerId",
                schema: "ops",
                table: "DataRequests",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_TenantId",
                schema: "ops",
                table: "DataRequests",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_TenantId_CustomerId",
                schema: "ops",
                table: "DataRequests",
                columns: new[] { "TenantId", "CustomerId" });

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_TenantId_Status_DueOn",
                schema: "ops",
                table: "DataRequests",
                columns: new[] { "TenantId", "Status", "DueOn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataRequestEntries",
                schema: "ops");

            migrationBuilder.DropTable(
                name: "DataRequests",
                schema: "ops");

            migrationBuilder.DropColumn(
                name: "DataRequestDays",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "PrivacyBeforeSignUp",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.DropColumn(
                name: "AnonymisedUtc",
                schema: "ops",
                table: "Customers");
        }
    }
}
