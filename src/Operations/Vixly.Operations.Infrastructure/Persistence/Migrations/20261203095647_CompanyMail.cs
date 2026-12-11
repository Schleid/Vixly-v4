using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CompanyMail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompanyMails",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromAddress = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    FromName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ReplyTo = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    Host = table.Column<string>(type: "varchar(253)", unicode: false, maxLength: 253, nullable: false),
                    Port = table.Column<int>(type: "int", nullable: false),
                    UseTls = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    PasswordProtected = table.Column<string>(type: "varchar(2000)", unicode: false, maxLength: 2000, nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    StateUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TestedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ProblemReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NextTryUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AlertedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyMails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HeldEmails",
                schema: "ops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    ToAddress = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    ToName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FromName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Language = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Button = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Footer = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ReplyTo = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    AttachmentName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    AttachmentType = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    AttachmentContent = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ExpiresUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DoneUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeldEmails", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyMails_State_NextTryUtc",
                schema: "ops",
                table: "CompanyMails",
                columns: new[] { "State", "NextTryUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyMails_TenantId",
                schema: "ops",
                table: "CompanyMails",
                column: "TenantId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HeldEmails_TenantId",
                schema: "ops",
                table: "HeldEmails",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_HeldEmails_TenantId_Status_CreatedUtc",
                schema: "ops",
                table: "HeldEmails",
                columns: new[] { "TenantId", "Status", "CreatedUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyMails",
                schema: "ops");

            migrationBuilder.DropTable(
                name: "HeldEmails",
                schema: "ops");
        }
    }
}
