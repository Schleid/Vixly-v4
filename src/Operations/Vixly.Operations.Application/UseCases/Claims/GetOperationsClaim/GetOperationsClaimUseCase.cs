using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Identity;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Insurance;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.GetOperationsClaim;

// =========================================================
// FILE: GetOperationsClaimUseCase.cs
//
// PURPOSE:
// One claim case for its handler: the claim, what Vixly knows of the shipment and parcels, the cover found, the suggested responsibility and the claims Vixly proposes (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The person handles claims at the claim's warehouse
// - The customer's name only for staff who may see customers (as on tickets); the code always
// =========================================================
public sealed class GetOperationsClaimUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsUserRepository _users;

    private readonly IOperationsInsuranceRepository _insurance;

    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsReceivingRepository _receiving;

    public GetOperationsClaimUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, IOperationsCustomerRepository customers, IOperationsUserRepository users, IOperationsInsuranceRepository insurance, IOperationsSettingsRepository settings, IOperationsReceivingRepository receiving)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _insurance = insurance ?? throw new ArgumentNullException(nameof(insurance));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
    }

    public async Task<GetOperationsClaimResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsClaimRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetOperationsClaimResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (await _claims.GetAsync(request.ClaimId, cancellationToken) is not { } claim || await _desk.SeenAsync(access, claim, cancellationToken) is null
            || await _desk.ShipmentAsync(claim.ShipmentId, cancellationToken) is not { } shipment)
        {
            return GetOperationsClaimResponse.Failure(OperationsClaimErrors.NotFound);
        }

        IReadOnlyList<OperationsParcel> parcels = await _desk.ParcelsAsync(shipment.Id, cancellationToken);
        List<OperationsClaimParcel> known = new();

        foreach (OperationsParcel parcel in parcels.Take(OperationsClaimLimits.MaxParcels))
        {
            known.Add(new OperationsClaimParcel(parcel.Id, parcel.Number, parcel.DeclaredContents, parcel.DeclaredValue, parcel.WeightKg, parcel.ArrivedDamaged,
                (await _receiving.ListPhotosAsync(parcel.Id, cancellationToken)).Count, claim.ParcelIds.Count == 0 || claim.ParcelIds.Contains(parcel.Id)));
        }

        IReadOnlyList<OperationsParcel> concerned = parcels.Where(parcel => claim.ParcelIds.Count == 0 || claim.ParcelIds.Contains(parcel.Id)).ToList();
        OperationsClaimCover cover = await _desk.CoverAsync(shipment, concerned, cancellationToken);
        OperationsCustomer? customer = claim.CustomerId is { } customerId ? await _customers.GetAsync(customerId, cancellationToken) : null;
        bool named = access.Has(OperationsPermissions.CustomersView) || access.Has(OperationsPermissions.CustomersLookup) || access.IsAdministrator;
        Dictionary<Guid, string> people = new();

        foreach (Guid userId in claim.Entries.Select(item => item.UserId).Append(claim.ApprovedByUserId).Append(claim.SettledByUserId).Append(claim.DecidedByUserId)
            .Where(item => item is not null).Select(item => item!.Value).Distinct())
        {
            if (await _users.GetAsync(userId, cancellationToken) is { } user)
            {
                people[userId] = user.FullName;
            }
        }

        decimal? limit = (await _settings.FindAsync(cancellationToken))?.ClaimApprovalLimit;
        bool needsApproval = claim.Status == OperationsClaimStatus.Decided && claim.Offered is > 0 && !(limit is { } amount && claim.Offered <= amount)
            && claim.ApprovedAmount is null;
        return GetOperationsClaimResponse.Success(claim, shipment, known, cover, customer?.Code, named ? customer?.FullName : null, people,
            (await _insurance.ListPoliciesAsync(cancellationToken)).Where(policy => !policy.IsArchived).ToList(), OperationsClaimDesk.Suggest(concerned),
            await _desk.ProposeAsync(claim, cover, concerned, cancellationToken), limit, access.HasTenantWide(OperationsPermissions.ClaimsApprove), needsApproval);
    }
}
