using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class StaffDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StaffDocumentAcceptances",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<byte>(type: "tinyint", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Language = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Sha256 = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    AcceptedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ClientIp = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffDocumentAcceptances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffDocumentAcceptances_CustomerTermsDocuments_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "ops",
                        principalTable: "CustomerTermsDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StaffDocumentAcceptances_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "ops",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StaffDocumentAcceptances_DocumentId",
                schema: "ops",
                table: "StaffDocumentAcceptances",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffDocumentAcceptances_TenantId",
                schema: "ops",
                table: "StaffDocumentAcceptances",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffDocumentAcceptances_TenantId_DocumentId",
                schema: "ops",
                table: "StaffDocumentAcceptances",
                columns: new[] { "TenantId", "DocumentId" });

            migrationBuilder.CreateIndex(
                name: "IX_StaffDocumentAcceptances_TenantId_UserId_DocumentId",
                schema: "ops",
                table: "StaffDocumentAcceptances",
                columns: new[] { "TenantId", "UserId", "DocumentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StaffDocumentAcceptances_UserId",
                schema: "ops",
                table: "StaffDocumentAcceptances",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StaffDocumentAcceptances",
                schema: "ops");
        }
    }
}
