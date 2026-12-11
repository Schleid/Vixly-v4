using System.Globalization;
using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Resources;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Infrastructure.Documents;

// =========================================================
// FILE: OperationsAccountReceiptLayout.cs
//
// PURPOSE:
// Lays out the receipt of a payment on a credit account on a Letter page (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - The company, the customer, the number and date; each way paid with the cash given and the change; the total
// - What it paid: each invoice (interest first), what was put on it and what is left; the balance before and after, and what is available
//
// IMPORTANT NOTES:
// - Words from OperationsText in the current language (the customer's, set by the caller)
// - A Zelle or transfer line says it waits for confirmation
// =========================================================
internal static class OperationsAccountReceiptLayout
{
    public static byte[] Render(OperationsAccountReceipt receipt, IStringLocalizer<OperationsText> text, Func<string, string> barcode, byte[]? logo = null)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(barcode);
        OperationsAccountPayment payment = receipt.Payment;
        string Word(string key) => text["ui.account_receipt." + key].Value;
        string Money(decimal amount) => amount.ToString("N2", CultureInfo.CurrentUICulture) + " " + payment.CurrencyCode;
        string Method(OperationsPaymentMethod method) => receipt.OtherNames.TryGetValue(method, out string? name) ? name : text["ui.payments.method." + method].Value;

        return Document.Create(pdf => pdf.Page(page =>
        {
            page.Size(PageSizes.Letter);
            page.Margin(36);
            page.DefaultTextStyle(style => style.FontSize(10).FontColor("#1F2933"));
            page.Header().Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    OperationsDocumentBrand.Head(column, logo, receipt.CompanyName, 15);
                    column.Item().Text(receipt.WarehouseName);
                    column.Item().PaddingTop(6).Text(receipt.Customer.FullName + (receipt.Customer.Code is { } code ? " · " + code : string.Empty)).SemiBold();
                    column.Item().Text(receipt.Customer.CompanyName ?? string.Empty);
                });
                row.ConstantItem(200).Column(column =>
                {
                    column.Item().AlignRight().Text(Word("title")).FontSize(15).SemiBold();
                    column.Item().AlignRight().Text(payment.Number).SemiBold();
                    column.Item().AlignRight().Text(receipt.Day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    column.Item().AlignRight().Height(28).Svg(barcode(payment.Number)).FitArea();
                });
            });
            page.Content().PaddingVertical(14).Column(column =>
            {
                column.Spacing(8);
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.ConstantColumn(110);
                    });

                    foreach (OperationsAccountPaymentTender tender in payment.Tenders)
                    {
                        string detail = tender.Method == OperationsPaymentMethod.Cash && tender.CashGiven is { } given
                            ? " · " + VixlyText.Format(text, "ui.payments.receipt.cash", new Dictionary<string, object> { ["given"] = Money(given), ["change"] = Money(tender.Change ?? 0m) })
                            : tender.Reference is { } reference ? " · " + reference : string.Empty;
                        table.Cell().PaddingVertical(2).Text(Method(tender.Method) + detail);
                        table.Cell().PaddingVertical(2).AlignRight().Text(Money(tender.Amount));
                    }

                    table.Cell().BorderTop(1).PaddingVertical(3).Text(Word("total")).SemiBold();
                    table.Cell().BorderTop(1).PaddingVertical(3).AlignRight().Text(Money(payment.Total)).SemiBold().FontSize(12);
                });

                if (receipt.Waiting)
                {
                    column.Item().Text(Word("awaiting")).Italic();
                }

                column.Item().PaddingTop(8).Text(Word("paid_title")).SemiBold().FontSize(11);
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(100);
                        columns.RelativeColumn();
                        columns.ConstantColumn(100);
                        columns.ConstantColumn(100);
                    });
                    table.Header(header =>
                    {
                        foreach (string key in new[] { "invoice", "reference", "paid", "left" })
                        {
                            header.Cell().BorderBottom(1).PaddingBottom(3).Text(Word(key)).SemiBold();
                        }
                    });

                    foreach (OperationsAccountReceiptLine line in receipt.Lines)
                    {
                        table.Cell().PaddingVertical(2).Text(line.InvoiceNumber);
                        table.Cell().PaddingVertical(2).Text(line.Interest ? Word("interest") : line.Reference);
                        table.Cell().PaddingVertical(2).AlignRight().Text(Money(line.Paid));
                        table.Cell().PaddingVertical(2).AlignRight().Text(Money(line.Left));
                    }
                });
                column.Item().PaddingTop(10).AlignRight().Text(VixlyText.Format(text, "ui.account_receipt.balance_before", "amount", Money(payment.BalanceBefore)));
                column.Item().AlignRight().Text(VixlyText.Format(text, "ui.account_receipt.balance_after", "amount", Money(receipt.BalanceAfter))).FontSize(13).SemiBold();

                if (receipt.Available is { } available)
                {
                    column.Item().AlignRight().Text(VixlyText.Format(text, "ui.account_receipt.available", "amount", Money(available)));
                }
            });
            page.Footer().AlignCenter().Text(Word("thanks")).FontSize(8);
        })).GeneratePdf();
    }
}
