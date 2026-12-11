using System.Globalization;
using System.Text.RegularExpressions;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsStarter.cs
//
// PURPOSE:
// Fills the starting texts with the company's own details (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Replace {{company}}, {{email}}, {{phone}}, {{website}}, {{storage_days}}, {{claim_days}} with the company's values
// - Owner, 2026-12-03 (legal package 7c): {{keep_accounts}}, {{keep_photos}}, {{keep_conversations}}, {{keep_texts}} from Keeping data, {{driver_days}}, and
//   {{request_days}} from the legal settings
//
// IMPORTANT NOTES:
// - A value the company has not set becomes a [[ … ]] point it must fill before publishing
// - Nothing is hard-coded: names, addresses and numbers come from settings and data
// =========================================================
public sealed partial class OperationsCustomerTermsStarter
{
    private readonly IOperationsCustomerTermsTemplates _templates;

    private readonly IOperationsSiteRepository _site;

    private readonly IOperationsLocationRepository _locations;

    private readonly IOperationsSettingsRepository _settings;

    public OperationsCustomerTermsStarter(IOperationsCustomerTermsTemplates templates, IOperationsSiteRepository site, IOperationsLocationRepository locations, IOperationsSettingsRepository settings)
    {
        _templates = templates ?? throw new ArgumentNullException(nameof(templates));
        _site = site ?? throw new ArgumentNullException(nameof(site));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<IReadOnlyDictionary<string, string>> FillAsync(OperationsCustomerTermsKind kind, string? website, CancellationToken cancellationToken)
    {
        Vixly.Operations.Domain.Branding.OperationsTenantBrand? brand = await _site.FindBrandAsync(cancellationToken);
        Vixly.Operations.Domain.Settings.OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);
        string? phone = (await _locations.ListContactsAsync(cancellationToken)).SelectMany(contact => contact.Phones).FirstOrDefault();
        int? claimDays = settings is null ? null : new[] { settings.ClaimLossDays, settings.ClaimDamageDays }.Where(days => days is > 0).Min();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["company"] = brand?.Published.DisplayName,
            ["email"] = brand?.Published.ContactEmail,
            ["phone"] = phone,
            ["website"] = website,
            ["storage_days"] = settings?.StorageFreeDays.ToString(CultureInfo.InvariantCulture),
            ["claim_days"] = claimDays?.ToString(CultureInfo.InvariantCulture),
            ["keep_accounts"] = settings?.KeepClosedAccountsMonths?.ToString(CultureInfo.InvariantCulture),
            ["keep_photos"] = settings?.KeepPhotosMonths?.ToString(CultureInfo.InvariantCulture),
            ["keep_conversations"] = settings?.KeepConversationsMonths?.ToString(CultureInfo.InvariantCulture),
            ["keep_texts"] = settings?.KeepTextLogMonths?.ToString(CultureInfo.InvariantCulture),
            ["driver_days"] = ((int)Vixly.Operations.Domain.Delivery.OperationsDriverPosition.KeptFor.TotalDays).ToString(CultureInfo.InvariantCulture),
            ["request_days"] = settings?.DataRequestDays.ToString(CultureInfo.InvariantCulture)
        };
        Dictionary<string, string> texts = new(StringComparer.Ordinal);

        foreach (string language in new[] { "en", "fr", "es" })
        {
            if (_templates.Template(kind, language) is { Length: > 0 } template)
            {
                texts[language] = Fill(template, values);
            }
        }

        return texts;
    }

    // Every token a starting text may use (owner, 2026-12-03: checked against the shipped texts by a test).
    public static IReadOnlyList<string> Tokens { get; } = new[]
    {
        "company", "email", "phone", "website", "storage_days", "claim_days", "keep_accounts", "keep_photos", "keep_conversations", "keep_texts", "driver_days", "request_days"
    };

    public static string Fill(string template, IReadOnlyDictionary<string, string?> values)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(values);

        // One pass, so a company name that looks like a token is never expanded again.
        return Token().Replace(template, match =>
            values.TryGetValue(match.Groups[1].Value, out string? value) && !string.IsNullOrWhiteSpace(value)
                ? value.Trim()
                : OperationsCustomerTermsLimits.OpenMarker + " " + match.Groups[1].Value + " ]]");
    }

    [GeneratedRegex(@"\{([a-z_]+)\}", RegexOptions.CultureInvariant)]
    private static partial Regex Token();
}
