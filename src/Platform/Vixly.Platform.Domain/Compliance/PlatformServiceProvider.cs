using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformServiceProvider.cs
//
// PURPOSE:
// One outside service Vixly relies on, in the register of service providers (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Record what it does, what data it receives, where, through whose account, its contract and its dates
// - A new provider of company data starts at least the notice period ahead, so companies are told first
// - End a provider on a date; never delete it (history is kept)
//
// IMPORTANT NOTES:
// - "Already in use" records a provider that was in use before the register existed: no notice, any start date
// - Changes need platform.compliance.manage and the second factor (use cases)
// =========================================================
public sealed class PlatformServiceProvider : AuditableEntity
{
    private PlatformServiceProvider()
    {
        Name = string.Empty;
        Purpose = string.Empty;
        Country = string.Empty;
    }

    private PlatformServiceProvider(DateTimeOffset utcNow)
        : base(utcNow)
    {
        Name = string.Empty;
        Purpose = string.Empty;
        Country = string.Empty;
    }

    public string Name { get; private set; }

    public string Purpose { get; private set; }

    public string? DataReceived { get; private set; }

    // ISO 3166 alpha-2 country where the data is held or processed.
    public string Country { get; private set; }

    public PlatformProviderAccount Account { get; private set; }

    public string? ContractLink { get; private set; }

    public bool ProcessesCompanyData { get; private set; }

    public DateOnly StartsOn { get; private set; }

    public DateOnly? EndsOn { get; private set; }

    // When the companies were told of this new provider; null for one already in use or not handling company data.
    public DateTimeOffset? NoticeSentUtc { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public bool InEffect(DateOnly today) => StartsOn <= today && (EndsOn is null || EndsOn > today);

    public static PlatformServiceProvider Add(string? name, string? purpose, string? dataReceived, string? country, PlatformProviderAccount account, string? contractLink,
        bool processesCompanyData, DateOnly startsOn, bool alreadyInUse, int noticeDays, Guid userId, DateTimeOffset utcNow)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException(Vixly.Platform.Domain.Legal.PlatformLegalErrors.ActorRequired);
        }

        DateOnly today = DateOnly.FromDateTime(utcNow.UtcDateTime);

        // DPA §6: companies get the notice period before a new provider of their data starts.
        if (processesCompanyData && !alreadyInUse && startsOn < today.AddDays(Math.Max(noticeDays, PlatformComplianceLimits.MinNoticeDays)))
        {
            throw new DomainException(PlatformComplianceErrors.NoticeTooShort);
        }

        PlatformServiceProvider provider = new(utcNow)
        {
            ProcessesCompanyData = processesCompanyData,
            StartsOn = startsOn,
            CreatedByUserId = userId
        };
        provider.Describe(name, purpose, dataReceived, country, account, contractLink, utcNow);
        return provider;
    }

    // Wording only: name, purpose, data, country, account and contract. The dates and the company-data flag never change.
    public void Describe(string? name, string? purpose, string? dataReceived, string? country, PlatformProviderAccount account, string? contractLink, DateTimeOffset utcNow)
    {
        string code = country?.Trim().ToUpperInvariant() ?? string.Empty;

        if (code.Length != 2 || !code.All(char.IsAsciiLetterUpper))
        {
            throw new DomainException(PlatformComplianceErrors.CountryInvalid);
        }

        if (!Enum.IsDefined(account))
        {
            throw new DomainException(PlatformComplianceErrors.StepInvalid);
        }

        Name = PlatformComplianceText.Required(name, PlatformComplianceLimits.NameMaxLength, PlatformComplianceErrors.NameRequired);
        Purpose = PlatformComplianceText.Required(purpose, PlatformComplianceLimits.ShortTextMaxLength, PlatformComplianceErrors.NameRequired);
        DataReceived = PlatformComplianceText.Optional(dataReceived, PlatformComplianceLimits.ShortTextMaxLength);
        Country = code;
        Account = account;
        ContractLink = PlatformComplianceText.Link(contractLink);
        MarkAsModified(utcNow);
    }

    public void NoticeSent(DateTimeOffset utcNow)
    {
        NoticeSentUtc ??= utcNow;
        MarkAsModified(utcNow);
    }

    public void End(DateOnly endsOn, DateTimeOffset utcNow)
    {
        if (EndsOn is not null)
        {
            throw new DomainException(PlatformComplianceErrors.AlreadyEnded);
        }

        if (endsOn < StartsOn || endsOn < DateOnly.FromDateTime(utcNow.UtcDateTime))
        {
            throw new DomainException(PlatformComplianceErrors.EndDateInvalid);
        }

        EndsOn = endsOn;
        MarkAsModified(utcNow);
    }
}
