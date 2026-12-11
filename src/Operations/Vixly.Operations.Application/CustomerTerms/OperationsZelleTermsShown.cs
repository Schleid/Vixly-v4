using System.Security.Cryptography;
using System.Text;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsZelleTermsShown.cs
//
// PURPOSE:
// Records, on a Zelle payment, the version of the Zelle terms in effect and the fingerprint of the text the customer was shown (owner, 2026-12-03, legal package 7b).
//
// RESPONSIBILITIES:
// - Read the text shown in the customer's language (the payment panels, the screen and the portal read the same text)
// - Name its published version when the text is the version in effect
//
// IMPORTANT NOTES:
// - A text kept from before the Zelle terms were versioned has a fingerprint and no version
// - Records nothing on a payment without Zelle
// =========================================================
public sealed class OperationsZelleTermsShown
{
    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly TimeProvider _timeProvider;

    public OperationsZelleTermsShown(IOperationsSettingsRepository settings, IOperationsCustomerTermsRepository terms, TimeProvider timeProvider)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public static string Fingerprint(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text ?? string.Empty))).ToLowerInvariant();

    public async Task<(string? Version, string? Sha256)> ShownAsync(string? language, CancellationToken cancellationToken)
    {
        if ((await _settings.FindAsync(cancellationToken))?.ZelleTerms(language) is not { } text)
        {
            return (null, null);
        }

        OperationsCustomerTermsDocument? current = await _terms.CurrentAsync(OperationsCustomerTermsKind.ZelleTerms, _timeProvider.GetUtcNow(), cancellationToken);
        string sha256 = Fingerprint(text);
        return (current is not null && Fingerprint(current.Body(language)) == sha256 ? current.Version : null, sha256);
    }

    public async Task RecordAsync(OperationsPayment payment, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payment);

        if (payment.ZelleTermsAccepted)
        {
            (string? version, string? sha256) = await ShownAsync(language, cancellationToken);
            payment.RecordZelleTerms(version, sha256);
        }
    }

    public async Task RecordAsync(OperationsCardCharge charge, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(charge);

        if (charge.ZelleTermsAccepted)
        {
            (string? version, string? sha256) = await ShownAsync(language, cancellationToken);
            charge.RecordZelleTerms(version, sha256);
        }
    }
}
