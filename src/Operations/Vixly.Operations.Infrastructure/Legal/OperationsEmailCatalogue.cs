using System.Collections;
using System.Globalization;
using System.Resources;
using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Resources;

namespace Vixly.Operations.Infrastructure.Legal;

// =========================================================
// FILE: OperationsEmailCatalogue.cs
//
// PURPOSE:
// The emails and text messages a company sends in its name, with their wording in the three languages (owner, 2026-12-03, design 2.6).
//
// RESPONSIBILITIES:
// - Read the email.* and text.* texts of the released resource files
// - Group them by email; say which server sends each one
//
// IMPORTANT NOTES:
// - Leaves out the notices that come from the provider (plan, data export, mail problem)
// - Read once; the wording changes only with a release
// =========================================================
public sealed class OperationsEmailCatalogue : IOperationsEmailCatalogue
{
    private static readonly string[] ProviderNotices = { "email.shipment_cap_", "email.data_export_", "email.mail_problem" };

    private static readonly string[] StaffSignIn = { "email.owner_invitation", "email.password_reset", "email.device_blocked" };

    private readonly Lazy<IReadOnlyList<OperationsEmailCatalogueEntry>> _entries = new(Build);

    public IReadOnlyList<OperationsEmailCatalogueEntry> List() => _entries.Value;

    private static IReadOnlyList<OperationsEmailCatalogueEntry> Build()
    {
        ResourceManager manager = new(typeof(OperationsText).FullName!, typeof(OperationsText).Assembly);
        Dictionary<string, string>[] texts = new[] { CultureInfo.InvariantCulture, CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("es") }
            .Select(culture => Read(manager, culture)).ToArray();
        List<string> keys = texts[0].Keys.Where(key => (key.StartsWith("email.", StringComparison.Ordinal) || key.StartsWith("text.", StringComparison.Ordinal))
            && !ProviderNotices.Any(prefix => key.StartsWith(prefix, StringComparison.Ordinal))).Order(StringComparer.Ordinal).ToList();
        HashSet<string> emails = keys.Where(key => key.EndsWith(".subject", StringComparison.Ordinal)).Select(key => key[..^".subject".Length]).ToHashSet(StringComparer.Ordinal);

        return keys.GroupBy(key => key.StartsWith("text.", StringComparison.Ordinal) ? key
                : emails.Where(email => key.StartsWith(email + ".", StringComparison.Ordinal)).OrderByDescending(email => email.Length).FirstOrDefault()
                    ?? string.Join('.', key.Split('.').Take(2)))
            .Select(group => new OperationsEmailCatalogueEntry(group.Key,
                group.Key.StartsWith("text.", StringComparison.Ordinal) ? "text" : "email",
                group.Key.StartsWith("text.", StringComparison.Ordinal) ? "text" : StaffSignIn.Contains(group.Key, StringComparer.Ordinal) ? "default" : "company",
                group.Select(key => new OperationsEmailCataloguePart(key, texts[0].GetValueOrDefault(key) ?? string.Empty,
                    texts[1].GetValueOrDefault(key) ?? texts[0].GetValueOrDefault(key) ?? string.Empty, texts[2].GetValueOrDefault(key) ?? texts[0].GetValueOrDefault(key) ?? string.Empty)).ToArray()))
            .ToArray();
    }

    private static Dictionary<string, string> Read(ResourceManager manager, CultureInfo culture)
    {
        Dictionary<string, string> texts = new(StringComparer.Ordinal);

        if (manager.GetResourceSet(culture, true, false) is { } set)
        {
            foreach (DictionaryEntry entry in set)
            {
                if (entry.Key is string key && entry.Value is string value)
                {
                    texts[key] = value;
                }
            }
        }

        return texts;
    }
}
