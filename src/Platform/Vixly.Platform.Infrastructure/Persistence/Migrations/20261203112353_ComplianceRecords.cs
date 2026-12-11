using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ComplianceRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ComplianceEntries",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Record = table.Column<int>(type: "int", nullable: false),
                    RecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FileContentType = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    FileContent = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplianceEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComplianceEntries_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComplianceSettings",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    ProviderNoticeDays = table.Column<int>(type: "int", nullable: false),
                    DataRequestDays = table.Column<int>(type: "int", nullable: false),
                    IncidentCompanyHours = table.Column<int>(type: "int", nullable: false),
                    IncidentAuthorityDays = table.Column<int>(type: "int", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplianceSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataRequests",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceivedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    RequesterName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    RequesterContact = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Channel = table.Column<int>(type: "int", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    PlatformTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Details = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataRequests_Tenants_PlatformTenantId",
                        column: x => x.PlatformTenantId,
                        principalSchema: "platform",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataRequests_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Incidents",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FoundUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    WhatHappened = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    DataAffected = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CompanyHours = table.Column<int>(type: "int", nullable: false),
                    AuthorityDays = table.Column<int>(type: "int", nullable: false),
                    ClosedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Incidents_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceProviders",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    DataReceived = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Country = table.Column<string>(type: "char(2)", unicode: false, fixedLength: true, maxLength: 2, nullable: false),
                    Account = table.Column<int>(type: "int", nullable: false),
                    ContractLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProcessesCompanyData = table.Column<bool>(type: "bit", nullable: false),
                    StartsOn = table.Column<DateOnly>(type: "date", nullable: false),
                    EndsOn = table.Column<DateOnly>(type: "date", nullable: true),
                    NoticeSentUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceProviders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceProviders_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IncidentCompanies",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformIncidentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NotifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    NoticeText = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentCompanies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentCompanies_Incidents_PlatformIncidentId",
                        column: x => x.PlatformIncidentId,
                        principalSchema: "platform",
                        principalTable: "Incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IncidentCompanies_Tenants_PlatformTenantId",
                        column: x => x.PlatformTenantId,
                        principalSchema: "platform",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProviderObjections",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformServiceProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlatformTenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    RecordedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProviderObjections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProviderObjections_ServiceProviders_PlatformServiceProviderId",
                        column: x => x.PlatformServiceProviderId,
                        principalSchema: "platform",
                        principalTable: "ServiceProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProviderObjections_Tenants_PlatformTenantId",
                        column: x => x.PlatformTenantId,
                        principalSchema: "platform",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProviderObjections_Users_RecordedByUserId",
                        column: x => x.RecordedByUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceEntries_CreatedByUserId",
                schema: "platform",
                table: "ComplianceEntries",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceEntries_Record_RecordId_CreatedUtc",
                schema: "platform",
                table: "ComplianceEntries",
                columns: new[] { "Record", "RecordId", "CreatedUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceSettings_Key",
                schema: "platform",
                table: "ComplianceSettings",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_CreatedByUserId",
                schema: "platform",
                table: "DataRequests",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_PlatformTenantId",
                schema: "platform",
                table: "DataRequests",
                column: "PlatformTenantId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_Status_DueOn",
                schema: "platform",
                table: "DataRequests",
                columns: new[] { "Status", "DueOn" });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentCompanies_PlatformIncidentId_PlatformTenantId",
                schema: "platform",
                table: "IncidentCompanies",
                columns: new[] { "PlatformIncidentId", "PlatformTenantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IncidentCompanies_PlatformTenantId",
                schema: "platform",
                table: "IncidentCompanies",
                column: "PlatformTenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_CreatedByUserId",
                schema: "platform",
                table: "Incidents",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_FoundUtc",
                schema: "platform",
                table: "Incidents",
                column: "FoundUtc");

            migrationBuilder.CreateIndex(
                name: "IX_ProviderObjections_PlatformServiceProviderId",
                schema: "platform",
                table: "ProviderObjections",
                column: "PlatformServiceProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProviderObjections_PlatformTenantId",
                schema: "platform",
                table: "ProviderObjections",
                column: "PlatformTenantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProviderObjections_RecordedByUserId",
                schema: "platform",
                table: "ProviderObjections",
                column: "RecordedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviders_CreatedByUserId",
                schema: "platform",
                table: "ServiceProviders",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviders_StartsOn",
                schema: "platform",
                table: "ServiceProviders",
                column: "StartsOn");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComplianceEntries",
                schema: "platform");

            migrationBuilder.DropTable(
                name: "ComplianceSettings",
                schema: "platform");

            migrationBuilder.DropTable(
                name: "DataRequests",
                schema: "platform");

            migrationBuilder.DropTable(
                name: "IncidentCompanies",
                schema: "platform");

            migrationBuilder.DropTable(
                name: "ProviderObjections",
                schema: "platform");

            migrationBuilder.DropTable(
                name: "Incidents",
                schema: "platform");

            migrationBuilder.DropTable(
                name: "ServiceProviders",
                schema: "platform");
        }
    }
}
