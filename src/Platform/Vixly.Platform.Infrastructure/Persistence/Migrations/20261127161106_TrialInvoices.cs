using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vixly.Platform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TrialInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PaidAheadUtc",
                schema: "platform",
                table: "Subscriptions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PaymentDueUtc",
                schema: "platform",
                table: "Subscriptions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "TrialReminderUtc",
                schema: "platform",
                table: "Subscriptions",
                type: "datetimeoffset",
                nullable: true);

            // Owner, 2026-11-27: a trial that already ended keeps full access until its first invoice is due.
            // In EXEC so the script compiles before the new column exists.
            migrationBuilder.Sql(@"
EXEC(N'UPDATE s SET s.PaymentDueUtc = i.DueUtc
FROM platform.Subscriptions s
JOIN platform.Invoices i ON i.PlatformSubscriptionId = s.Id AND i.Kind = 1 AND i.Status = 1
    AND (i.SourceKey LIKE ''%:trial_expired:%'' OR i.SourceKey LIKE ''%:trial_ended:%'')
WHERE s.Status = 1 AND s.PaymentDueUtc IS NULL;');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaidAheadUtc",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "PaymentDueUtc",
                schema: "platform",
                table: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "TrialReminderUtc",
                schema: "platform",
                table: "Subscriptions");
        }
    }
}
