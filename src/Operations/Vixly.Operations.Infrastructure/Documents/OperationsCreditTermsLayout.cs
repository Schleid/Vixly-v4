using System.Globalization;
using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Resources;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Infrastructure.Documents;

// =========================================================
// FILE: OperationsCreditTermsLayout.cs
//
// PURPOSE:
// Lays out the account terms sheet and, once signed, the signature page (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - The company, the customer, the credit limit, the payment terms, the interest rate and minimum (or no interest), the contract version and the day
// - Signed: the typed name, the date and time, the device's address and browser
//
// IMPORTANT NOTES:
// - Words from OperationsText in the current language (the customer's, set by the caller)
// - Joined after the company's own contract to make the signed copy
// =========================================================
internal static class OperationsCreditTermsLayout
{
    public static byte[] Render(OperationsCreditTermsSheet sheet, IStringLocalizer<OperationsText> text, byte[]? logo = null)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentNullException.ThrowIfNull(text);
        string Word(string key) => text["ui.credit_terms." + key].Value;
        string Money(decimal amount) => amount.ToString("N2", CultureInfo.CurrentUICulture) + " " + sheet.CurrencyCode;

        return Document.Create(pdf =>
        {
            pdf.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.Margin(48);
                page.DefaultTextStyle(style => style.FontSize(11).FontColor("#1F2933"));
                page.Header().Column(column =>
                {
                    OperationsDocumentBrand.Head(column, logo, sheet.CompanyName, 15);
                    column.Item().PaddingTop(10).Text(Word("title")).FontSize(18).SemiBold();
                    column.Item().Text(VixlyText.Format(text, "ui.credit_terms.attached", "version", sheet.ContractVersion)).FontSize(9);
                });
                page.Content().PaddingVertical(16).Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(200);
                            columns.RelativeColumn();
                        });

                        void Row(string label, string value)
                        {
                            table.Cell().BorderBottom(0.5f).PaddingVertical(6).Text(label).SemiBold();
                            table.Cell().BorderBottom(0.5f).PaddingVertical(6).Text(value);
                        }

                        Row(Word("customer"), sheet.CustomerName + (sheet.CustomerCode is { } code ? " · " + code : string.Empty));
                        Row(Word("limit"), Money(sheet.Limit));
                        Row(Word("terms"), VixlyText.Format(text, "ui.credit_terms.days", "days", sheet.TermsDays));
                        Row(Word("interest"), sheet.InterestRate is { } rate
                            ? VixlyText.Format(text, "ui.credit_terms.rate", "rate", rate.ToString("0.###", CultureInfo.CurrentUICulture))
                            : Word("no_interest"));
                        Row(Word("minimum"), sheet.InterestRate is null ? Word("no_interest") : sheet.InterestMinimum is { } minimum ? Money(minimum) : Word("no_minimum"));
                        Row(Word("version"), sheet.ContractVersion.ToString(CultureInfo.InvariantCulture));
                        Row(Word("date"), sheet.Day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    });
                    column.Item().PaddingTop(10).Text(Word("applied")).FontSize(10);
                });
                page.Footer().AlignCenter().Text(Word("footer")).FontSize(8);
            });

            if (sheet.SignedName is { } name && sheet.SignedUtc is { } signedUtc)
            {
                pdf.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(48);
                    page.DefaultTextStyle(style => style.FontSize(11).FontColor("#1F2933"));
                    page.Header().Text(Word("signature_title")).FontSize(18).SemiBold();
                    page.Content().PaddingVertical(16).Column(column =>
                    {
                        column.Spacing(10);
                        column.Item().Text(VixlyText.Format(text, "ui.credit_terms.signed_by", new Dictionary<string, object>
                        {
                            ["name"] = name,
                            ["date"] = signedUtc.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " UTC"
                        }));
                        column.Item().Text(name).FontSize(20).Italic();
                        column.Item().Text(VixlyText.Format(text, "ui.credit_terms.device", "address", sheet.IpAddress ?? "-")).FontSize(9);
                        column.Item().Text(VixlyText.Format(text, "ui.credit_terms.browser", "browser", sheet.UserAgent ?? "-")).FontSize(9);
                        column.Item().PaddingTop(10).Text(Word("electronic")).FontSize(10);
                    });
                });
            }
        }).GeneratePdf();
    }
}
