using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Identity;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.OpenOperationsClaim;

// =========================================================
// FILE: OpenOperationsClaimUseCase.cs
//
// PURPOSE:
// Staff open a claim for a customer, or the company's own claim, on a shipment or one of its parcels (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The shipment is found by Vixly's tracking number, its number or a parcel's number, at a warehouse where the person handles claims
// - One open claim per shipment, parcel and kind: a second one is refused (the first case holds every claim of the incident)
// - The company's deadline flags a late claim; it is still accepted (owner, I-5)
// =========================================================
public sealed class OpenOperationsClaimUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsSettingsRepository _settings;

    private readonly Vixly.Operations.Application.Settings.OperationsNumbering _numbering;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public OpenOperationsClaimUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, IOperationsSettingsRepository settings, Vixly.Operations.Application.Settings.OperationsNumbering numbering, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _numbering = numbering ?? throw new ArgumentNullException(nameof(numbering));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<OpenOperationsClaimResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        OpenOperationsClaimRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return OpenOperationsClaimResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        IReadOnlyList<Vixly.Operations.Domain.Locations.OperationsWarehouse> covered = await _desk.WarehousesAsync(access, cancellationToken);

        if (covered.Count == 0)
        {
            return OpenOperationsClaimResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        // Found only where the person handles claims: elsewhere it is not found (as everywhere).
        if (await _desk.FindAsync(request.Number, cancellationToken) is not { } found || covered.All(warehouse => warehouse.Id != OperationsClaimDesk.WarehouseOf(found.Shipment)))
        {
            return OpenOperationsClaimResponse.Failure(OperationsClaimErrors.ShipmentNotFound);
        }

        IReadOnlyList<OperationsClaim> open = await _claims.ListOpenAsync(found.Shipment.Id, request.Kind, cancellationToken);

        if (request.CommandKey is not null && open.FirstOrDefault(item => item.Repeats(request.CommandKey)) is { } sent)
        {
            return OpenOperationsClaimResponse.Success(sent.Id, sent.Number);
        }

        // The incident has its case already: every claim of it goes there.
        if (open.Any(item => item.ParcelIds.Count == 0 || found.Parcel is null || item.ParcelIds.Contains(found.Parcel.Id)))
        {
            return OpenOperationsClaimResponse.Failure(OperationsClaimErrors.AnotherOpen);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        Vixly.Operations.Domain.Settings.OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);
        OperationsClaim claim;

        try
        {
            string number = await _numbering.NextAsync(Vixly.Operations.Domain.Settings.OperationsNumberKind.Claim, cancellationToken);
            string currency = found.Shipment.BookedCurrencyCode ?? settings?.CurrencyCode ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.DefaultCurrency;
            claim = OperationsClaim.Open(context.RequiredTenantId, number, request.CompanyOwn ? null : found.Shipment.CustomerId, found.Shipment.Id,
                OperationsClaimDesk.WarehouseOf(found.Shipment), found.Parcel is { } parcel ? new[] { parcel.Id } : Array.Empty<Guid>(), request.Kind,
                request.FoundOn ?? DateOnly.FromDateTime(utcNow.UtcDateTime), request.Description, request.CompanyOwn ? null : request.AmountClaimed, currency, false, access.User.Id,
                OperationsClaimDesk.Deadline(settings, found.Shipment, request.Kind), utcNow);
        }
        catch (DomainException exception)
        {
            return OpenOperationsClaimResponse.Failure(exception.Error);
        }

        claim.Keyed(request.CommandKey);
        _claims.Add(claim);
        _audit.Record(access.User.Id, "ops.claims.opened", nameof(OperationsClaim), claim.Id,
            after: new { number = claim.Number, shipment = claim.ShipmentId, kind = claim.Kind.ToString(), amount = claim.AmountClaimed, late = claim.Late });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? OpenOperationsClaimResponse.Success(claim.Id, claim.Number)
            : OpenOperationsClaimResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
