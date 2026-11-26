using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Receiving;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Charges;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Insurance;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;

namespace Vixly.Operations.Application.Claims;

// =========================================================
// FILE: OperationsClaimDesk.cs
//
// PURPOSE:
// What every claim step shares (Slice 5B step 2, design section 5): who sees a claim, the shipment it is about, the deadline,
// the cover Vixly finds, the responsibility it suggests and the claims it proposes.
//
// RESPONSIBILITIES:
// - A claim is seen by whoever handles claims at its warehouse (ops.claims.handle, given per warehouse)
// - Find the shipment by Vixly's tracking number, the shipment number or a parcel's number
// - The deadline: the company's days for the kind, from the delivery (damage, shortage) or the day the shipment was booked (loss, delay)
// - The cover: the shipment's certificate (insured) or the company's liability terms for its mode (not insured)
// - Suggest who was responsible from what Vixly knows (a parcel received damaged points to the carrier who brought it)
// - Propose the claims the company makes: under the customer's cover, under its operations policy, from the carrier
//
// IMPORTANT NOTES:
// - Suggestions only: the handler confirms the responsibility and adds or removes claims
// - The expected delivery date is not known to Vixly yet: a loss counts from the day the shipment was booked
// =========================================================
public sealed class OperationsClaimDesk
{
    private readonly OperationsReceivingScope _scope;

    private readonly IOperationsReceivingRepository _receiving;

    private readonly IOperationsInsuranceRepository _insurance;

    private readonly IOperationsLocationRepository _locations;

    public OperationsClaimDesk(OperationsReceivingScope scope, IOperationsReceivingRepository receiving, IOperationsInsuranceRepository insurance, IOperationsLocationRepository locations)
    {
        _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
        _insurance = insurance ?? throw new ArgumentNullException(nameof(insurance));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
    }

    // The warehouses where the person handles claims.
    public Task<IReadOnlyList<OperationsWarehouse>> WarehousesAsync(OperationsAccessView access, CancellationToken cancellationToken) =>
        _scope.WarehousesAsync(access, OperationsPermissions.ClaimsHandle, false, cancellationToken);

    // The claim's warehouse, when the person handles claims there; otherwise the claim does not exist for them.
    public async Task<OperationsWarehouse?> SeenAsync(OperationsAccessView access, OperationsClaim claim, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(claim);
        return await _locations.GetWarehouseAsync(claim.WarehouseId, cancellationToken) is { } warehouse && access.CoversWarehouse(OperationsPermissions.ClaimsHandle, warehouse.Id, warehouse.BranchId)
            ? warehouse
            : null;
    }

    public static Guid WarehouseOf(OperationsShipment shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        return shipment.DestinationWarehouseId ?? shipment.OriginWarehouseId;
    }

    // Vixly's tracking number, the shipment's number, or a parcel's number (then the claim is about that parcel).
    public async Task<(OperationsShipment Shipment, OperationsParcel? Parcel)?> FindAsync(string? number, CancellationToken cancellationToken)
    {
        string typed = (number ?? string.Empty).Trim();

        if (typed.Length == 0)
        {
            return null;
        }

        if (OperationsTrackingNumbers.Read(typed) is { } tracking && await _receiving.FindShipmentByTrackingNumberAsync(tracking, cancellationToken) is { } tracked)
        {
            return (tracked, null);
        }

        if (await _receiving.FindParcelByNumberAsync(typed.ToUpperInvariant(), cancellationToken) is { ShipmentId: { } shipmentId } parcel
            && await _receiving.GetShipmentAsync(shipmentId, cancellationToken) is { } its)
        {
            return (its, parcel);
        }

        return null;
    }

    public Task<IReadOnlyList<OperationsParcel>> ParcelsAsync(Guid shipmentId, CancellationToken cancellationToken) => _receiving.ListShipmentParcelsAsync(shipmentId, cancellationToken);

    public Task<OperationsShipment?> ShipmentAsync(Guid shipmentId, CancellationToken cancellationToken) => _receiving.GetShipmentAsync(shipmentId, cancellationToken);

    // The company's deadline to claim for this kind (none: no deadline).
    public static DateOnly? Deadline(OperationsTenantSettings? settings, OperationsShipment shipment, OperationsClaimKind kind)
    {
        ArgumentNullException.ThrowIfNull(shipment);

        if (settings?.ClaimDays(kind) is not { } days)
        {
            return null;
        }

        DateTimeOffset from = kind is OperationsClaimKind.Damage or OperationsClaimKind.Shortage
            ? shipment.DeliveredUtc ?? shipment.PickedUpUtc ?? shipment.BookedUtc ?? shipment.CreatedUtc
            : shipment.BookedUtc ?? shipment.CreatedUtc;
        return DateOnly.FromDateTime(from.UtcDateTime).AddDays(days);
    }

    // =====================================================
    // THE COVER VIXLY FINDS
    // =====================================================
    public async Task<OperationsClaimCover> CoverAsync(OperationsShipment shipment, IReadOnlyList<OperationsParcel> parcels, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        ArgumentNullException.ThrowIfNull(parcels);

        if (await _insurance.FindLatestCertificateAsync(shipment.Id, cancellationToken) is { IsLive: true } certificate)
        {
            OperationsInsurancePolicy? policy = certificate.PolicyId is { } policyId ? await _insurance.GetPolicyAsync(policyId, cancellationToken) : null;
            return new OperationsClaimCover(true, certificate.Number, certificate.DeclaredValue, certificate.Premium, policy?.Id, policy?.Name, policy?.NoticeDays, null, null);
        }

        OperationsTransportMode mode = OperationsTransportModes.Of(shipment.ServiceCode);
        OperationsLiabilityTerms? terms = await _insurance.FindLiabilityAsync(mode, cancellationToken);
        decimal? limit = terms is null ? null : parcels.Sum(parcel => terms.Limit(parcel.DeclaredValue ?? 0m, parcel.WeightKg));
        return new OperationsClaimCover(false, null, null, null, null, null, null, terms?.Basis, limit);
    }

    // =====================================================
    // SUGGESTIONS (the handler confirms)
    // =====================================================
    // A parcel received damaged points to the carrier who brought it; otherwise Vixly does not know.
    public static OperationsClaimResponsibility Suggest(IEnumerable<OperationsParcel> parcels) =>
        parcels.Any(parcel => parcel.ArrivedDamaged) ? OperationsClaimResponsibility.Transporter : OperationsClaimResponsibility.NotKnown;

    // The claims the company could make that the case does not hold yet, for the amount it paid or expects to pay.
    public async Task<IReadOnlyList<OperationsClaimProposal>> ProposeAsync(OperationsClaim claim, OperationsClaimCover cover, IReadOnlyList<OperationsParcel> parcels,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(claim);
        ArgumentNullException.ThrowIfNull(cover);
        ArgumentNullException.ThrowIfNull(parcels);

        if ((claim.SettledAmount ?? claim.Offered ?? claim.Reserve ?? claim.AmountClaimed) is not > 0 || claim.Status == OperationsClaimStatus.Closed)
        {
            return Array.Empty<OperationsClaimProposal>();
        }

        decimal amount = claim.SettledAmount ?? claim.Offered ?? claim.Reserve ?? claim.AmountClaimed!.Value;
        List<OperationsClaimProposal> proposals = new();

        // Insured: the insurer of the cover the customer bought.
        if (cover.Insured && cover.PolicyName is { } coverName)
        {
            proposals.Add(new OperationsClaimProposal(OperationsClaimRecoveryParty.CustomerCover, cover.PolicyId, coverName, amount, Notice(claim, cover.NoticeDays)));
        }

        // Our responsibility: the company's operations policy in force.
        if (claim.Responsibility is OperationsClaimResponsibility.OurWarehouse or OperationsClaimResponsibility.OurTeam)
        {
            DateOnly today = claim.FoundOn;
            OperationsInsurancePolicy? operations = (await _insurance.ListPoliciesAsync(cancellationToken)).FirstOrDefault(policy => !policy.IsArchived
                && policy.Scope == OperationsPolicyScope.CompanyOperations && (policy.StartsOn is null || policy.StartsOn <= today) && (policy.EndsOn is null || policy.EndsOn >= today));

            if (operations is not null)
            {
                proposals.Add(new OperationsClaimProposal(OperationsClaimRecoveryParty.OperationsPolicy, operations.Id, operations.Name, amount, Notice(claim, operations.NoticeDays)));
            }
        }

        // The carrier: the one that brought a parcel received damaged.
        if (claim.Responsibility == OperationsClaimResponsibility.Transporter && parcels.FirstOrDefault(parcel => parcel.ArrivedDamaged && !string.IsNullOrWhiteSpace(parcel.Carrier)) is { } damaged)
        {
            proposals.Add(new OperationsClaimProposal(OperationsClaimRecoveryParty.Transporter, null, damaged.Carrier!, amount, null));
        }

        return proposals.Where(proposal => !claim.Recoveries.Any(held => held.Party == proposal.Party && held.PolicyId == proposal.PolicyId
            && string.Equals(held.PartyName, proposal.PartyName, StringComparison.OrdinalIgnoreCase))).ToList();
    }

    private static DateOnly? Notice(OperationsClaim claim, int? noticeDays) => noticeDays is { } days ? claim.FoundOn.AddDays(days) : null;
}
