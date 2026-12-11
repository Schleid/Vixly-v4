using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LegalWorkspace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConsentUserAgent",
                schema: "platform",
                table: "TenantRegistrations",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmailReviews",
                schema: "platform",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    App = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EmailKey = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    Fingerprint = table.Column<string>(type: "char(64)", unicode: false, fixedLength: true, maxLength: 64, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReviewedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailReviews_Users_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalSchema: "platform",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmailReviews_App_EmailKey_CreatedUtc",
                schema: "platform",
                table: "EmailReviews",
                columns: new[] { "App", "EmailKey", "CreatedUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailReviews_ReviewedByUserId",
                schema: "platform",
                table: "EmailReviews",
                column: "ReviewedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailReviews",
                schema: "platform");

            migrationBuilder.DropColumn(
                name: "ConsentUserAgent",
                schema: "platform",
                table: "TenantRegistrations");
        }
    }
}
