using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SubscriptionModulesVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ModulesVersionId",
                schema: "platform",
                table: "Subscriptions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_ModulesVersionId",
                schema: "platform",
                table: "Subscriptions",
                column: "ModulesVersionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscriptions_PlanVersions_ModulesVersionId",
                schema: "platform",
                table: "Subscriptions",
                column: "ModulesVersionId",
                principalSchema: "platform",
                principalTable: "PlanVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Subscriptions_PlanVersions_ModulesVersionId",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Subscriptions_ModulesVersionId",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "ModulesVersionId",
                schema: "platform",
                table: "Subscriptions");
        }
    }
}
