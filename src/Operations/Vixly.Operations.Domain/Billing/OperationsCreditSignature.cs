using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Billing;

// =========================================================
// FILE: OperationsCreditSignature.cs
//
// PURPOSE:
// A customer's signature of its credit contract and account terms (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - Keep the contract version, the language, the account terms as signed, the typed name, when, the device's address and browser, and the signed copy
//
// IMPORTANT NOTES:
// - Stored once; never edited
// - The interest rate and minimum are those of package 4 (none until then)
// =========================================================
public sealed class OperationsCreditSignature : OperationsEntity
{
    public const int MaxNameLength = 160;

    private OperationsCreditSignature()
    {
        Language = string.Empty;
        TypedName = string.Empty;
    }

    private OperationsCreditSignature(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Language = string.Empty;
        TypedName = string.Empty;
    }

    public Guid AccountId { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid ContractId { get; private set; }

    public int ContractVersion { get; private set; }

    public string Language { get; private set; }

    public decimal Limit { get; private set; }

    public int TermsDays { get; private set; }

    // Monthly percent and minimum charge (package 4); none: no interest.
    public decimal? InterestRate { get; private set; }

    public decimal? InterestMinimum { get; private set; }

    public string TypedName { get; private set; }

    public DateTimeOffset SignedUtc { get; private set; }

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public string? SignedFileKey { get; private set; }

    public static OperationsCreditSignature Sign(Guid tenantId, OperationsCreditAccount account, OperationsCreditContract contract, string language, decimal limit, int termsDays,
        decimal? interestRate, decimal? interestMinimum, string? typedName, bool agreed, string? ipAddress, string? userAgent, DateTimeOffset utcNow)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(contract);
        string name = (typedName ?? string.Empty).Trim();

        if (!agreed || name.Length is < 2 or > MaxNameLength || name.Any(char.IsControl))
        {
            throw new DomainException(OperationsCreditErrors.SignatureInvalid);
        }

        return new OperationsCreditSignature(tenantId, utcNow)
        {
            AccountId = account.Id,
            CustomerId = account.CustomerId,
            ContractId = contract.Id,
            ContractVersion = contract.Version,
            Language = language,
            Limit = limit,
            TermsDays = termsDays,
            InterestRate = interestRate,
            InterestMinimum = interestMinimum,
            TypedName = name,
            SignedUtc = utcNow,
            IpAddress = ipAddress is { Length: > 0 } ip ? ip[..Math.Min(ip.Length, 64)] : null,
            UserAgent = userAgent is { Length: > 0 } agent ? agent[..Math.Min(agent.Length, 400)] : null
        };
    }

    // The signed copy, stored once after the signature itself.
    public void Stored(string fileKey, DateTimeOffset utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileKey);

        if (SignedFileKey is null)
        {
            SignedFileKey = fileKey;
            MarkAsModified(utcNow);
        }
    }
}
