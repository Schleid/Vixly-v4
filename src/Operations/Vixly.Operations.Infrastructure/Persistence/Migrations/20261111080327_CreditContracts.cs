using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreditContracts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasPendingTerms",
                schema: "ops",
                table: "CreditAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "PendingLimit",
                schema: "ops",
                table: "CreditAccounts",
                type: "decimal(14,2)",
                precision: 14,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PendingTermsDays",
                schema: "ops",
                table: "CreditAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SignatureId",
                schema: "ops",
                table: "CreditAccounts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SignatureReminders",
                schema: "ops",
                table: "CreditAccounts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SignatureRequestedUtc",
                schema: "ops",
                table: "CreditAccounts",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SignedUtc",
                schema: "ops",
                table: "CreditAccounts",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CreditContracts",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileKeyEn = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: true),
                    FileKeyFr = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: true),
                    FileKeyEs = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: true),
                    AskedEveryone = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditContracts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CreditSignatures",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractVersion = table.Column<int>(type: "int", nullable: false),
                    Language = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Limit = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    TermsDays = table.Column<int>(type: "int", nullable: false),
                    InterestRate = table.Column<decimal>(type: "decimal(6,3)", precision: 6, scale: 3, nullable: true),
                    InterestMinimum = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    TypedName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    SignedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IpAddress = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    SignedFileKey = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditSignatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreditSignatures_CreditAccounts_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "ops",
                        principalTable: "CreditAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CreditSignatures_CreditContracts_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "ops",
                        principalTable: "CreditContracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CreditSignatures_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "ops",
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreditAccounts_TenantId_SignatureRequestedUtc",
                schema: "ops",
                table: "CreditAccounts",
                columns: new[] { "TenantId", "SignatureRequestedUtc" },
                filter: "[SignatureRequestedUtc] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CreditContracts_TenantId",
                schema: "ops",
                table: "CreditContracts",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditContracts_TenantId_Version",
                schema: "ops",
                table: "CreditContracts",
                columns: new[] { "TenantId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CreditSignatures_AccountId",
                schema: "ops",
                table: "CreditSignatures",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditSignatures_ContractId",
                schema: "ops",
                table: "CreditSignatures",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditSignatures_CustomerId",
                schema: "ops",
                table: "CreditSignatures",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditSignatures_TenantId",
                schema: "ops",
                table: "CreditSignatures",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditSignatures_TenantId_AccountId_SignedUtc",
                schema: "ops",
                table: "CreditSignatures",
                columns: new[] { "TenantId", "AccountId", "SignedUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CreditSignatures",
                schema: "ops");

            migrationBuilder.DropTable(
                name: "CreditContracts",
                schema: "ops");

            migrationBuilder.DropIndex(
                name: "IX_CreditAccounts_TenantId_SignatureRequestedUtc",
                schema: "ops",
                table: "CreditAccounts");

            migrationBuilder.DropColumn(
                name: "HasPendingTerms",
                schema: "ops",
                table: "CreditAccounts");

            migrationBuilder.DropColumn(
                name: "PendingLimit",
                schema: "ops",
                table: "CreditAccounts");

            migrationBuilder.DropColumn(
                name: "PendingTermsDays",
                schema: "ops",
                table: "CreditAccounts");

            migrationBuilder.DropColumn(
                name: "SignatureId",
                schema: "ops",
                table: "CreditAccounts");

            migrationBuilder.DropColumn(
                name: "SignatureReminders",
                schema: "ops",
                table: "CreditAccounts");

            migrationBuilder.DropColumn(
                name: "SignatureRequestedUtc",
                schema: "ops",
                table: "CreditAccounts");

            migrationBuilder.DropColumn(
                name: "SignedUtc",
                schema: "ops",
                table: "CreditAccounts");
        }
    }
}
