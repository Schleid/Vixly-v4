using System.Globalization;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsCreditContracts.cs
//
// PURPOSE:
// The company's credit contract and the customers' signatures (credit accounts, owner, 2026-11-11, section 8).
//
// RESPONSIBILITIES:
// - The newest contract and its file in a language
// - The account terms sheet, and the signed copy: the contract, the terms and the signature page in one PDF
// - Record a signature: the waiting figures take effect; a new account becomes active
// - Ask a customer to sign (email and portal)
//
// IMPORTANT NOTES:
// - No permission check here: the callers check
// - The signed copy is stored once and never changed
// =========================================================
public sealed class OperationsCreditContracts
{
    public const string ContractArea = "creditcontracts";

    public const string SignedArea = "creditsigned";

    private readonly IOperationsCreditRepository _credit;

    private readonly IOperationsFileStore _files;

    private readonly IOperationsPdfTools _pdf;

    private readonly IOperationsLabelRenderer _renderer;

    private readonly IOperationsBrandRepository _brands;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsOutboxWriter _outbox;

    public OperationsCreditContracts(IOperationsCreditRepository credit, IOperationsFileStore files, IOperationsPdfTools pdf, IOperationsLabelRenderer renderer, IOperationsBrandRepository brands,
        IOperationsSettingsRepository settings, OperationsOutboxWriter outbox)
    {
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _pdf = pdf ?? throw new ArgumentNullException(nameof(pdf));
        _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
    }

    public IOperationsPdfTools Pdf => _pdf;

    public IOperationsFileStore Files => _files;

    public Task<OperationsCreditContract?> LatestAsync(CancellationToken cancellationToken) => _credit.FindLatestContractAsync(cancellationToken);

    public async Task<byte[]?> ReadAsync(Guid tenantId, OperationsCreditContract contract, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return await _files.ReadAsync(tenantId, contract.FileFor(language).FileKey, cancellationToken);
    }

    // The terms the customer signs now, in its language; the figures waiting for its signature, else those in force.
    public async Task<OperationsCreditTermsSheet> SheetAsync(Guid tenantId, OperationsCreditAccount account, OperationsCustomer customer, OperationsCreditContract contract, DateTimeOffset utcNow,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(contract);
        OperationsTenantSettings settings = await _settings.FindAsync(cancellationToken) ?? OperationsTenantSettings.CreateDefault(tenantId, utcNow);
        (decimal limit, int? terms) = account.FiguresToSign;
        (decimal? rate, decimal? minimum) = InterestTerms(settings);
        return new OperationsCreditTermsSheet((await _brands.FindDisplayNameAsync(cancellationToken)) ?? string.Empty, customer.FullName, customer.Code, limit,
            terms ?? settings.CreditTermsDays, settings.CurrencyCode, rate, minimum, contract.Version, OperationsTimeZones.Today(utcNow, settings.TimeZone));
    }

    // Interest (owner, 2026-11-11, A-9): the company's rate and minimum when it charges interest; the customer signs them with its account terms.
    public static (decimal? Rate, decimal? Minimum) InterestTerms(OperationsTenantSettings settings) =>
        settings is { ChargeInterest: true, InterestMonthlyRate: { } rate } ? (rate, settings.InterestMinimum) : (null, null);

    public byte[] Render(OperationsCreditTermsSheet sheet, string language)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        CultureInfo before = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
            return _renderer.RenderCreditTerms(sheet);
        }
        finally
        {
            CultureInfo.CurrentUICulture = before;
        }
    }

    // The customer signs: the signature, the signed copy stored, the account's figures in force. Added to the unit of work; the caller saves.
    public async Task<(OperationsCreditSignature Signature, byte[] Pdf)> SignAsync(Guid tenantId, OperationsCreditAccount account, OperationsCustomer customer, OperationsCreditContract contract,
        bool agreed, string? typedName, string? ipAddress, string? userAgent, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(customer);
        OperationsCreditTermsSheet sheet = await SheetAsync(tenantId, account, customer, contract, utcNow, cancellationToken);
        (string language, string _) = contract.FileFor(customer.PreferredLanguage.Value);
        OperationsCreditSignature signature = OperationsCreditSignature.Sign(tenantId, account, contract, language, sheet.Limit, sheet.TermsDays, sheet.InterestRate, sheet.InterestMinimum,
            typedName, agreed, ipAddress, userAgent, utcNow);
        byte[] file = await ReadAsync(tenantId, contract, language, cancellationToken) ?? throw new InvalidOperationException("The contract file is missing.");
        byte[] terms = Render(sheet with { SignedName = signature.TypedName, SignedUtc = utcNow, IpAddress = signature.IpAddress, UserAgent = signature.UserAgent }, language);
        byte[] signed = _pdf.Merge(new[] { file, terms });
        signature.Stored(await _files.SaveAsync(tenantId, SignedArea, signed, "application/pdf", cancellationToken), utcNow);
        _credit.Add(signature);
        account.Signed(signature.Id, utcNow);
        return (signature, signed);
    }

    // Please sign (or the signed copy): by email, with the portal address.
    public void Tell(Guid tenantId, OperationsCreditAccount account, string kind, Guid? signatureId, string portalSlug)
    {
        ArgumentNullException.ThrowIfNull(account);
        _outbox.Write(OperationsCreditSignatureNotice.MessageType, tenantId, account.Id, new OperationsCreditSignatureNotice(account.CustomerId, kind, signatureId, portalSlug ?? string.Empty));
    }
}
