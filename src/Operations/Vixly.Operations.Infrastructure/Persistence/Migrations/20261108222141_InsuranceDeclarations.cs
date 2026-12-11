using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InsuranceDeclarations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DeclarationId",
                schema: "ops",
                table: "InsuranceCertificates",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InsuranceDeclarations",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PeriodFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    PeriodTo = table.Column<DateOnly>(type: "date", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    PreparedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SentUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SentByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsuranceDeclarations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InsuranceDeclarations_InsurancePolicies_PolicyId",
                        column: x => x.PolicyId,
                        principalSchema: "ops",
                        principalTable: "InsurancePolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCertificates_DeclarationId",
                schema: "ops",
                table: "InsuranceCertificates",
                column: "DeclarationId");

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceCertificates_TenantId_PolicyId_Status_DeclarationId",
                schema: "ops",
                table: "InsuranceCertificates",
                columns: new[] { "TenantId", "PolicyId", "Status", "DeclarationId" });

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceDeclarations_PolicyId",
                schema: "ops",
                table: "InsuranceDeclarations",
                column: "PolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceDeclarations_TenantId",
                schema: "ops",
                table: "InsuranceDeclarations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InsuranceDeclarations_TenantId_PolicyId_PeriodFrom",
                schema: "ops",
                table: "InsuranceDeclarations",
                columns: new[] { "TenantId", "PolicyId", "PeriodFrom" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceCertificates_InsuranceDeclarations_DeclarationId",
                schema: "ops",
                table: "InsuranceCertificates",
                column: "DeclarationId",
                principalSchema: "ops",
                principalTable: "InsuranceDeclarations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceCertificates_InsuranceDeclarations_DeclarationId",
                schema: "ops",
                table: "InsuranceCertificates");

            migrationBuilder.DropTable(
                name: "InsuranceDeclarations",
                schema: "ops");

            migrationBuilder.DropIndex(
                name: "IX_InsuranceCertificates_DeclarationId",
                schema: "ops",
                table: "InsuranceCertificates");

            migrationBuilder.DropIndex(
                name: "IX_InsuranceCertificates_TenantId_PolicyId_Status_DeclarationId",
                schema: "ops",
                table: "InsuranceCertificates");

            migrationBuilder.DropColumn(
                name: "DeclarationId",
                schema: "ops",
                table: "InsuranceCertificates");
        }
    }
}
