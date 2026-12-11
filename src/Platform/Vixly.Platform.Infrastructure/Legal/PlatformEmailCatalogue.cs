using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Infrastructure.Legal;

// =========================================================
// FILE: PlatformEmailCatalogue.cs
//
// PURPOSE:
// Every email and text message Vixly sends, read from the released text files of both apps (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Read the email.* and text.* texts of Control and Operations in English, French and Spanish
// - Group them into emails (an email is the keys under one name that has a subject), shared pieces and text messages
// - Name who receives each one and which server sends it; fingerprint the whole wording
//
// IMPORTANT NOTES:
// - The text files are copied into this assembly at build as plain data (no project reference across apps)
// - Read once; the wording changes only with a release
// - Who receives it and which server sends it follow the company email design (2026-12-03, part 3.3)
// =========================================================
public sealed class PlatformEmailCatalogue : IPlatformEmailCatalogue
{
    private const string Prefix = "Vixly.Platform.Catalogue.";

    private static readonly string[] Languages = { "en", "fr", "es" };

    private static readonly string[] ControlStaff = { "email.invitation", "email.reset", "email.notice", "email.approval_request", "email.lead", "email.sales_feed", "email.usage_weekly", "email.usage_going_cold",
        "email.usage_ending_soon", "email.usage_first_shipment", "email.usage_customers", "email.usage_line" };

    private static readonly string[] VixlyNoticesInOperations = { "email.shipment_cap_", "email.data_export_", "email.mail_problem" };

    private static readonly string[] StaffSignIn = { "email.owner_invitation", "email.password_reset", "email.device_blocked" };

    private readonly Lazy<IReadOnlyList<PlatformEmailEntry>> _entries;

    public PlatformEmailCatalogue()
        : this(typeof(PlatformEmailCatalogue).Assembly)
    {
    }

    internal PlatformEmailCatalogue(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        _entries = new Lazy<IReadOnlyList<PlatformEmailEntry>>(() => Build(assembly));
    }

    public IReadOnlyList<PlatformEmailEntry> List() => _entries.Value;

    public PlatformEmailEntry? Find(string? app, string? key)
    {
        return _entries.Value.FirstOrDefault(entry => entry.App == app?.Trim() && entry.Key == key?.Trim());
    }

    private static IReadOnlyList<PlatformEmailEntry> Build(Assembly assembly)
    {
        List<PlatformEmailEntry> entries = new();

        foreach (string app in PlatformLegalLimits.CatalogueApps)
        {
            Dictionary<string, string>[] texts = Languages.Select(language => Read(assembly, app, language)).ToArray();
            List<string> keys = texts[0].Keys.Where(key => key.StartsWith("email.", StringComparison.Ordinal) || key.StartsWith("text.", StringComparison.Ordinal)).ToList();
            HashSet<string> emails = keys.Where(key => key.StartsWith("email.", StringComparison.Ordinal))
                .Select(key => key.EndsWith(".subject", StringComparison.Ordinal) ? key[..^".subject".Length]
                    : key.EndsWith("_subject", StringComparison.Ordinal) ? key[..^"_subject".Length] : null)
                .OfType<string>()
                .ToHashSet(StringComparer.Ordinal);
            Dictionary<string, List<string>> groups = new(StringComparer.Ordinal);

            foreach (string key in keys)
            {
                string group = key.StartsWith("text.", StringComparison.Ordinal)
                    ? key
                    : emails.Where(email => key.StartsWith(email + ".", StringComparison.Ordinal) || key.StartsWith(email + "_", StringComparison.Ordinal))
                        .OrderByDescending(email => email.Length).FirstOrDefault()
                      ?? string.Join('.', key.Split('.').Take(2));

                if (!groups.TryGetValue(group, out List<string>? parts))
                {
                    groups[group] = parts = new List<string>();
                }

                parts.Add(key);
            }

            foreach ((string group, List<string> parts) in groups.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                List<PlatformEmailPart> wording = parts.Order(StringComparer.Ordinal)
                    .Select(part => new PlatformEmailPart(part, texts[0].GetValueOrDefault(part) ?? string.Empty, texts[1].GetValueOrDefault(part) ?? string.Empty,
                        texts[2].GetValueOrDefault(part) ?? string.Empty))
                    .ToList();
                bool text = group.StartsWith("text.", StringComparison.Ordinal);
                bool shared = !text && !emails.Contains(group);
                (string audience, string server) = Route(app, group, text, shared);
                entries.Add(new PlatformEmailEntry(app, group, text ? "text" : "email", audience, server, wording, Fingerprint(wording)));
            }
        }

        return entries;
    }

    // Who receives it and which server sends it (codes; texts ui.email_catalogue.audience.* and .server.*).
    internal static (string Audience, string Server) Route(string app, string key, bool text, bool shared)
    {
        if (text)
        {
            return ("customers", "text");
        }

        if (shared)
        {
            return ("shared", app == PlatformLegalLimits.OperationsApp ? "company" : "vixly");
        }

        if (app == PlatformLegalLimits.ControlApp)
        {
            return (ControlStaff.Any(name => key == name || key.StartsWith(name + ".", StringComparison.Ordinal)) ? "control_staff" : "company", "vixly");
        }

        if (key.StartsWith("email.customer.", StringComparison.Ordinal))
        {
            return ("customers", "company");
        }

        if (StaffSignIn.Contains(key, StringComparer.Ordinal))
        {
            return ("company_staff", "vixly");
        }

        if (VixlyNoticesInOperations.Any(name => key.StartsWith(name, StringComparison.Ordinal)))
        {
            return ("company_admins", "vixly");
        }

        return key == "email.company_mail_test" ? ("company_admins", "company") : ("company_staff", "company");
    }

    internal static string Fingerprint(IEnumerable<PlatformEmailPart> parts)
    {
        StringBuilder all = new();

        foreach (PlatformEmailPart part in parts)
        {
            all.Append(part.Key).Append('\n').Append(part.English).Append('\n').Append(part.French).Append('\n').Append(part.Spanish).Append('\n');
        }

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(all.ToString()))).ToLowerInvariant();
    }

    private static Dictionary<string, string> Read(Assembly assembly, string app, string language)
    {
        using Stream stream = assembly.GetManifestResourceStream(Prefix + app + "." + language + ".resx")
            ?? throw new InvalidOperationException("The email catalogue text file is missing: " + app + "." + language);
        XDocument document = XDocument.Load(stream);
        Dictionary<string, string> texts = new(StringComparer.Ordinal);

        foreach (XElement data in document.Root!.Elements("data"))
        {
            if (data.Attribute("name")?.Value is { } name && data.Attribute("type") is null)
            {
                texts[name] = data.Element("value")?.Value ?? string.Empty;
            }
        }

        return texts;
    }
}
