using System.Globalization;
using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Vixly.Operations.Application.Insurance;
using Vixly.Operations.Resources;

namespace Vixly.Operations.Infrastructure.Documents;

// =========================================================
// FILE: OperationsDeclarationLayout.cs
//
// PURPOSE:
// Lays out a declaration to the insurer on Letter paper, landscape (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - The company, the insurer and policy, the period, when it was prepared and sent
// - One row per insured shipment, then the totals by currency
//
// IMPORTANT NOTES:
// - Words from OperationsText in the current language; amounts with two decimals
// - Never the customer: the insurer needs the shipment, not who sent it
// =========================================================
internal static class OperationsDeclarationLayout
{
    public static byte[] Render(OperationsDeclarationDocument document, IStringLocalizer<OperationsText> text, byte[]? logo = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(text);
        string Word(string key) => text["ui.declarations." + key].Value;

        return Document.Create(pdf => pdf.Page(page =>
        {
            page.Size(PageSizes.Letter.Landscape());
            page.Margin(30);
            page.DefaultTextStyle(style => style.FontSize(9).FontColor("#1F2933"));
            page.Header().Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    OperationsDocumentBrand.Head(column, logo, document.CompanyName, 14);
                    column.Item().Text(string.Join(" · ", new[] { document.InsurerName, document.PolicyNumber }.Where(part => !string.IsNullOrWhiteSpace(part))));
                });
                row.ConstantItem(300).Column(column =>
                {
                    column.Item().AlignRight().Text(Word("document_title")).FontSize(14).SemiBold();
                    column.Item().AlignRight().Text(Day(document.PeriodFrom) + " – " + Day(document.PeriodTo)).FontSize(12);
                    column.Item().AlignRight().Text(Word("prepared") + ": " + document.PreparedUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                    if (document.SentUtc is { } sent)
                    {
                        column.Item().AlignRight().Text(Word("sent_on") + ": " + sent.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    }
                });
            });
            page.Content().PaddingVertical(10).Column(column =>
            {
                column.Spacing(8);

                if (document.Rows.Count == 0)
                {
                    column.Item().Text(Word("nothing")).SemiBold();
                    return;
                }

                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1.4f);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(0.8f);
                    });
                    table.Header(header =>
                    {
                        foreach (string key in OperationsDeclarations.Columns)
                        {
                            header.Cell().BorderBottom(1).PaddingBottom(2).Text(Word("column." + key)).SemiBold();
                        }
                    });

                    foreach (OperationsDeclarationRow row in document.Rows)
                    {
                        table.Cell().Text(row.Certificate);
                        table.Cell().Text(row.Shipment);
                        table.Cell().Text(row.BookedOn is { } booked ? Day(booked) : string.Empty);
                        table.Cell().Text(row.From);
                        table.Cell().Text(row.To);
                        table.Cell().Text(row.Mode);
                        table.Cell().AlignRight().Text(Money(row.DeclaredValue));
                        table.Cell().AlignRight().Text(Money(row.Premium));
                        table.Cell().PaddingLeft(4).Text(row.CurrencyCode);
                    }
                });

                foreach ((string currency, decimal value, decimal premium) in document.Totals)
                {
                    column.Item().AlignRight().Text(Word("total") + " " + currency + ": " + Money(value) + " · " + Word("column.premium") + " " + Money(premium)).SemiBold();
                }

                column.Item().AlignRight().Text(Word("count") + ": " + document.Rows.Count.ToString(CultureInfo.InvariantCulture));
            });
            page.Footer().AlignCenter().Text(line =>
            {
                line.Span(text["ui.manifest.page"].Value + " ").FontSize(8);
                line.CurrentPageNumber().FontSize(8);
                line.Span(" / ").FontSize(8);
                line.TotalPages().FontSize(8);
            });
        })).GeneratePdf();
    }

    private static string Day(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Money(decimal amount) => amount.ToString("#,##0.00", CultureInfo.InvariantCulture);
}
