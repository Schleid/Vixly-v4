using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CustomerTerms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerTermsDocuments",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<byte>(type: "tinyint", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AcceptanceRequired = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PublishedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PublishedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BodyEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BodyFr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BodyEs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SummaryEn = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SummaryFr = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SummaryEs = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerTermsDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomerTermsAcceptances",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Language = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Sha256 = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    Source = table.Column<byte>(type: "tinyint", nullable: false),
                    AcceptedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ClientIp = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    RecordedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EvidenceKey = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerTermsAcceptances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerTermsAcceptances_CustomerTermsDocuments_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "ops",
                        principalTable: "CustomerTermsDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerTermsAcceptances_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "ops",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTermsAcceptances_CustomerId",
                schema: "ops",
                table: "CustomerTermsAcceptances",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTermsAcceptances_DocumentId",
                schema: "ops",
                table: "CustomerTermsAcceptances",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTermsAcceptances_TenantId",
                schema: "ops",
                table: "CustomerTermsAcceptances",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTermsAcceptances_TenantId_CustomerId_DocumentId",
                schema: "ops",
                table: "CustomerTermsAcceptances",
                columns: new[] { "TenantId", "CustomerId", "DocumentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTermsAcceptances_TenantId_DocumentId",
                schema: "ops",
                table: "CustomerTermsAcceptances",
                columns: new[] { "TenantId", "DocumentId" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTermsDocuments_TenantId",
                schema: "ops",
                table: "CustomerTermsDocuments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTermsDocuments_TenantId_Kind_Status_EffectiveUtc",
                schema: "ops",
                table: "CustomerTermsDocuments",
                columns: new[] { "TenantId", "Kind", "Status", "EffectiveUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTermsDocuments_TenantId_Kind_Version",
                schema: "ops",
                table: "CustomerTermsDocuments",
                columns: new[] { "TenantId", "Kind", "Version" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerTermsAcceptances",
                schema: "ops");

            migrationBuilder.DropTable(
                name: "CustomerTermsDocuments",
                schema: "ops");
        }
    }
}
