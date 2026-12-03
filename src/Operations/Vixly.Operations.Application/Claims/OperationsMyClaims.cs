using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;

namespace Vixly.Operations.Application.Claims;

// =========================================================
// FILE: OperationsMyClaims.cs
//
// PURPOSE:
// What the customer portal's claim calls share: the signed-in customer, its own claims, and whether it may open one (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Find the signed-in customer from the session
// - Find one of its own claims (another customer's answers "not found", S-3)
// - Say whether the company lets customers open claims on the portal
//
// IMPORTANT NOTES:
// - Opening needs the company setting (off by default) and the insurance module in the plan; reading and answering the claims staff opened for the customer always work
// - Staff are never named to the customer
// =========================================================
public sealed class OperationsMyClaims
{
    // The most claims listed on the portal, the newest first.
    public const int MaxListed = 100;

    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsPlanFeatures _features;

    public OperationsMyClaims(OperationsCustomerAccounts accounts, IOperationsClaimRepository claims, IOperationsSettingsRepository settings, IOperationsPlanFeatures features)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _features = features ?? throw new ArgumentNullException(nameof(features));
    }

    public DateTimeOffset UtcNow => _accounts.UtcNow;

    public async Task<OperationsCustomer?> CustomerAsync(string? sessionToken, CancellationToken cancellationToken) =>
        await _accounts.SignedInAsync(sessionToken, cancellationToken) is { } signedIn ? signedIn.Customer : null;

    public async Task<OperationsClaim?> OwnAsync(OperationsCustomer customer, Guid claimId, CancellationToken cancellationToken) =>
        await _claims.GetAsync(claimId, cancellationToken) is { } claim && claim.CustomerId == customer.Id ? claim : null;

    // The company setting, and claims in the company's plan (the insurance module).
    public async Task<bool> MayOpenAsync(Guid tenantId, CancellationToken cancellationToken) =>
        (await _settings.FindAsync(cancellationToken))?.ClaimsOnPortal == true
        && (await _features.GetAsync(tenantId, cancellationToken)).Includes(Vixly.Operations.Application.Plans.OperationsPlanModules.Insurance);
}
