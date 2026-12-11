using System.Collections.Concurrent;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Infrastructure.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsTemplates.cs
//
// PURPOSE:
// Reads the starting terms and privacy notice shipped with the application (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Load CustomerTerms/{kind}-{language}.md once, keep it in memory
//
// IMPORTANT NOTES:
// - A starting point, not legal advice; a missing file gives no template
// =========================================================
internal sealed class OperationsCustomerTermsTemplates : IOperationsCustomerTermsTemplates
{
    private readonly ConcurrentDictionary<string, string?> _texts = new(StringComparer.Ordinal);

    public string? Template(OperationsCustomerTermsKind kind, string language)
    {
        string name = "Vixly.Operations.Infrastructure.CustomerTerms." + kind.ToString().ToLowerInvariant() + "-" + language + ".md";
        return _texts.GetOrAdd(name, Load);
    }

    private static string? Load(string name)
    {
        using Stream? stream = typeof(OperationsCustomerTermsTemplates).Assembly.GetManifestResourceStream(name);

        if (stream is null)
        {
            return null;
        }

        using StreamReader reader = new(stream);
        return reader.ReadToEnd().Replace("\r\n", "\n", StringComparison.Ordinal);
    }
}
