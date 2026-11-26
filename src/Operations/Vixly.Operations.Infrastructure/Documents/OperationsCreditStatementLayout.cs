using System.Globalization;
using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Resources;
using Vixly.Shared.Localization;
using OperationsInvoice = Vixly.Operations.Domain.Billing.OperationsInvoice;

namespace Vixly.Operations.Infrastructure.Documents;

// =========================================================
// FILE: OperationsCreditStatementLayout.cs
//
// PURPOSE:
// Lays out a credit account's statement on Letter paper (Slice 5F step 2b, K-7).
//
// RESPONSIBILITIES:
// - The company, the customer, the date and terms; each open item with its due date; the totals by age; the total due
//
// IMPORTANT NOTES:
// - Words from OperationsText in the current language (the customer's, set by the caller)
// =========================================================
internal static class OperationsCreditStatementLayout
{
    public static byte[] Render(OperationsCreditStatement statement, IStringLocalizer<OperationsText> text, byte[]? logo = null)
    {
        ArgumentNullException.ThrowIfNull(statement);
        ArgumentNullException.ThrowIfNull(text);
        string Word(string key) => text["ui.statement." + key].Value;
        string Money(decimal amount) => amount.ToString("N2", CultureInfo.CurrentUICulture) + " " + statement.CurrencyCode;
        string Day(DateOnly? day) => day?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

        return Document.Create(pdf => pdf.Page(page =>
        {
            page.Size(PageSizes.Letter);
            page.Margin(36);
            page.DefaultTextStyle(style => style.FontSize(10).FontColor("#1F2933"));
            page.Header().Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    OperationsDocumentBrand.Head(column, logo, statement.CompanyName, 15);
                    column.Item().PaddingTop(6).Text(statement.Customer.FullName + (statement.Customer.Code is { } code ? " · " + code : string.Empty)).SemiBold();
                    column.Item().Text(statement.Customer.CompanyName ?? string.Empty);
                });
                row.ConstantItem(200).Column(column =>
                {
                    column.Item().AlignRight().Text(Word("title")).FontSize(15).SemiBold();
                    column.Item().AlignRight().Text(Day(statement.Day));
                    column.Item().AlignRight().Text(VixlyText.Format(text, "ui.statement.terms", "days", statement.TermsDays));
                });
            });
            page.Content().PaddingVertical(14).Column(column =>
            {
                column.Spacing(8);
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(90);
                        columns.RelativeColumn();
                        columns.ConstantColumn(70);
                        columns.ConstantColumn(70);
                        columns.ConstantColumn(80);
                        columns.ConstantColumn(80);
                    });
                    table.Header(header =>
                    {
                        foreach (string key in new[] { "invoice", "reference", "date", "due", "amount", "owed" })
                        {
                            header.Cell().BorderBottom(1).PaddingBottom(3).Text(Word(key)).SemiBold();
                        }
                    });

                    foreach (OperationsInvoice item in statement.Items)
                    {
                        table.Cell().PaddingVertical(2).Text(item.Number);
                        table.Cell().PaddingVertical(2).Text(item.Reference);
                        table.Cell().PaddingVertical(2).Text(Day(item.IssuedOn));
                        table.Cell().PaddingVertical(2).Text(Day(item.DueOn));
                        table.Cell().PaddingVertical(2).AlignRight().Text(Money(item.Total));
                        table.Cell().PaddingVertical(2).AlignRight().Text(Money(item.Owed));
                    }
                });

                if (statement.Items.Count == 0)
                {
                    column.Item().Text(Word("nothing_owed"));
                }

                column.Item().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        for (int age = 0; age < 5; age++)
                        {
                            columns.RelativeColumn();
                        }
                    });

                    for (int age = 0; age < 5; age++)
                    {
                        table.Cell().BorderBottom(1).PaddingBottom(3).AlignRight().Text(Word("age." + age)).SemiBold();
                    }

                    foreach (decimal amount in statement.Position.Ages)
                    {
                        table.Cell().PaddingTop(3).AlignRight().Text(Money(amount));
                    }
                });
                // Credit accounts (owner, 2026-11-11, section 7): the payments received this month.
                if (statement.Payments.Count > 0)
                {
                    column.Item().PaddingTop(10).Text(Word("payments")).SemiBold();
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(110);
                            columns.RelativeColumn();
                            columns.ConstantColumn(100);
                        });

                        foreach (Vixly.Operations.Domain.Billing.OperationsAccountPayment payment in statement.Payments)
                        {
                            table.Cell().PaddingVertical(2).Text(payment.Number);
                            table.Cell().PaddingVertical(2).Text(payment.TakenUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                            table.Cell().PaddingVertical(2).AlignRight().Text(Money(payment.Total));
                        }
                    });
                }

                column.Item().PaddingTop(10).AlignRight().Text(VixlyText.Format(text, "ui.statement.total_due", "amount", Money(statement.Position.Owed))).FontSize(13).SemiBold();
                if (statement.InterestRate is { } rate)
                {
                    column.Item().AlignRight().Text(VixlyText.Format(text, "ui.statement.interest", new Dictionary<string, object>
                    {
                        ["rate"] = rate.ToString("0.###", CultureInfo.CurrentUICulture),
                        ["minimum"] = statement.InterestMinimum is { } minimum ? Money(minimum) : "-"
                    }));
                }

                column.Item().AlignRight().Text(VixlyText.Format(text, "ui.statement.limit_available", new Dictionary<string, object> { ["limit"] = Money(statement.Account.Limit), ["available"] = Money(statement.Position.Available) }));
                column.Item().AlignRight().Text(VixlyText.Format(text, "ui.statement.overdue", "amount", Money(statement.Position.Overdue)));
            });
            page.Footer().AlignCenter().Text(Word("footer")).FontSize(8);
        })).GeneratePdf();
    }
}
