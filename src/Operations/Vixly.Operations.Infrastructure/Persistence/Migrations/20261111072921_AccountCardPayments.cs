using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AccountCardPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CardCharges_InvoiceId_Started",
                schema: "ops",
                table: "CardCharges");

            migrationBuilder.AlterColumn<Guid>(
                name: "InvoiceId",
                schema: "ops",
                table: "CardCharges",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_CardCharges_Account_Started",
                schema: "ops",
                table: "CardCharges",
                column: "CustomerId",
                unique: true,
                filter: "[Status] = 1 AND [InvoiceId] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CardCharges_InvoiceId_Started",
                schema: "ops",
                table: "CardCharges",
                column: "InvoiceId",
                unique: true,
                filter: "[Status] = 1 AND [InvoiceId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CardCharges_Account_Started",
                schema: "ops",
                table: "CardCharges");

            migrationBuilder.DropIndex(
                name: "IX_CardCharges_InvoiceId_Started",
                schema: "ops",
                table: "CardCharges");

            migrationBuilder.AlterColumn<Guid>(
                name: "InvoiceId",
                schema: "ops",
                table: "CardCharges",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CardCharges_InvoiceId_Started",
                schema: "ops",
                table: "CardCharges",
                column: "InvoiceId",
                unique: true,
                filter: "[Status] = 1");
        }
    }
}
