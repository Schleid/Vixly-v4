using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Operations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    // Door pickup policy (4.0.310): four email switches replace the single one (a company that had it off gets all
    // four off), the driver may collect the fee at the door (off), and a pickup may list its pieces by kind.
    public partial class DoorPickupPolicy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DoorPickupNotices",
                schema: "ops",
                table: "TenantSettings",
                type: "int",
                nullable: false,
                defaultValue: 15);

            // EXEC keeps the idempotent script compiling once the old column is gone.
            migrationBuilder.Sql("EXEC(N'UPDATE [ops].[TenantSettings] SET [DoorPickupNotices] = 0 WHERE [DoorPickupEmails] = 0');");

            migrationBuilder.DropColumn(
                name: "DoorPickupEmails",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.AddColumn<bool>(
                name: "DoorPickupCashAtDoor",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Kinds",
                schema: "ops",
                table: "CollectionRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PaidAtDoor",
                schema: "ops",
                table: "CollectionRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Kinds",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "PaidAtDoor",
                schema: "ops",
                table: "CollectionRequests");

            migrationBuilder.DropColumn(
                name: "DoorPickupCashAtDoor",
                schema: "ops",
                table: "TenantSettings");

            migrationBuilder.AddColumn<bool>(
                name: "DoorPickupEmails",
                schema: "ops",
                table: "TenantSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.Sql("EXEC(N'UPDATE [ops].[TenantSettings] SET [DoorPickupEmails] = 0 WHERE [DoorPickupNotices] = 0');");

            migrationBuilder.DropColumn(
                name: "DoorPickupNotices",
                schema: "ops",
                table: "TenantSettings");
        }
    }
}
