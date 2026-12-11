using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class VersionedTerms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ZelleTermsSha256",
                schema: "ops",
                table: "Payments",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZelleTermsVersion",
                schema: "ops",
                table: "Payments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TermsInferred",
                schema: "ops",
                table: "InsuranceCertificates",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TermsLanguage",
                schema: "ops",
                table: "InsuranceCertificates",
                type: "varchar(8)",
                unicode: false,
                maxLength: 8,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TermsSha256",
                schema: "ops",
                table: "InsuranceCertificates",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TermsVersionId",
                schema: "ops",
                table: "InsuranceCertificates",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZelleTermsSha256",
                schema: "ops",
                table: "CardCharges",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZelleTermsVersion",
                schema: "ops",
                table: "CardCharges",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            // Owner, 2026-12-03 (legal package 7b): each company with Zelle terms gets version 1 of them under Terms and privacy, dated today,
            // published by its Owner; nothing else changes for its Zelle payments.
            migrationBuilder.Sql(@"EXEC(N'
INSERT INTO ops.CustomerTermsDocuments (Id, TenantId, Kind, Version, Status, AcceptanceRequired, EffectiveUtc, PublishedUtc, PublishedByUserId, CreatedByUserId,
    BodyEn, BodyFr, BodyEs, EmailCustomers, CreatedUtc)
SELECT NEWID(), s.TenantId, 5, N''1'', 2, 0, SYSUTCDATETIME(), SYSUTCDATETIME(), o.Id, o.Id, s.ZelleTermsEn, s.ZelleTermsFr, s.ZelleTermsEs, 0, SYSUTCDATETIME()
FROM ops.TenantSettings s
CROSS APPLY (SELECT TOP 1 u.Id FROM ops.Users u WHERE u.TenantId = s.TenantId AND u.IsOwner = 1) o
WHERE s.ZelleTermsEn IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM ops.CustomerTermsDocuments d WHERE d.TenantId = s.TenantId AND d.Kind = 5);');");

            // Owner, 2026-12-03 (legal package 7b): a certificate issued before carries the insurance version in effect on its acceptance date, marked inferred
            // (no language or fingerprint: what the customer read cannot be known now).
            migrationBuilder.Sql(@"EXEC(N'
UPDATE c SET c.TermsVersionId = v.Id, c.TermsInferred = 1
FROM ops.InsuranceCertificates c
CROSS APPLY (
    SELECT TOP 1 CAST(JSON_VALUE(j.value, ''$.Id'') AS uniqueidentifier) AS Id
    FROM ops.InsurancePlans p
    CROSS APPLY OPENJSON(p.Versions) j
    WHERE p.Id = c.PlanId AND CAST(JSON_VALUE(j.value, ''$.EffectiveFromUtc'') AS datetimeoffset) <= c.AcceptedUtc
    ORDER BY CAST(JSON_VALUE(j.value, ''$.EffectiveFromUtc'') AS datetimeoffset) DESC) v
WHERE c.TermsVersionId IS NULL;');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ZelleTermsSha256",
                schema: "ops",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "ZelleTermsVersion",
                schema: "ops",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "TermsInferred",
                schema: "ops",
                table: "InsuranceCertificates");

            migrationBuilder.DropColumn(
                name: "TermsLanguage",
                schema: "ops",
                table: "InsuranceCertificates");

            migrationBuilder.DropColumn(
                name: "TermsSha256",
                schema: "ops",
                table: "InsuranceCertificates");

            migrationBuilder.DropColumn(
                name: "TermsVersionId",
                schema: "ops",
                table: "InsuranceCertificates");

            migrationBuilder.DropColumn(
                name: "ZelleTermsSha256",
                schema: "ops",
                table: "CardCharges");

            migrationBuilder.DropColumn(
                name: "ZelleTermsVersion",
                schema: "ops",
                table: "CardCharges");
        }
    }
}
