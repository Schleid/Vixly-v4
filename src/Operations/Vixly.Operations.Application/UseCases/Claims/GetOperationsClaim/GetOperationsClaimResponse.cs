using Vixly.Operations.Application.Claims;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Insurance;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.GetOperationsClaim;

// =========================================================
// FILE: GetOperationsClaimResponse.cs
//
// PURPOSE:
// One claim case for its handler: the claim, what Vixly knows of the shipment and parcels, the cover found, the suggested responsibility and the claims Vixly proposes (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsClaimResponse
{
    private GetOperationsClaimResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsClaim? Claim { get; private init; }

    public OperationsShipment? Shipment { get; private init; }

    public IReadOnlyList<OperationsClaimParcel> Parcels { get; private init; } = Array.Empty<OperationsClaimParcel>();

    public OperationsClaimCover? Cover { get; private init; }

    public string? CustomerCode { get; private init; }

    public string? CustomerName { get; private init; }

    public IReadOnlyDictionary<Guid, string> People { get; private init; } = new Dictionary<Guid, string>();

    // The company's policies, for a recovery made under one.
    public IReadOnlyList<OperationsInsurancePolicy> Policies { get; private init; } = Array.Empty<OperationsInsurancePolicy>();

    public OperationsClaimResponsibility Suggested { get; private init; }

    public IReadOnlyList<OperationsClaimProposal> Proposals { get; private init; } = Array.Empty<OperationsClaimProposal>();

    public decimal? ApprovalLimit { get; private init; }

    public bool CanApprove { get; private init; }

    // The decided amount is above the approval amount (or none is set) and not approved yet.
    public bool NeedsApproval { get; private init; }

    public static GetOperationsClaimResponse Success(OperationsClaim claim, OperationsShipment shipment, IReadOnlyList<OperationsClaimParcel> parcels, OperationsClaimCover cover, string? customerCode, string? customerName,
        IReadOnlyDictionary<Guid, string> people, IReadOnlyList<OperationsInsurancePolicy> policies, OperationsClaimResponsibility suggested, IReadOnlyList<OperationsClaimProposal> proposals,
        decimal? approvalLimit, bool canApprove, bool needsApproval)
    {
        return new GetOperationsClaimResponse { Succeeded = true,
            Claim = claim, Shipment = shipment, Parcels = parcels, Cover = cover, CustomerCode = customerCode, CustomerName = customerName, People = people, Policies = policies,
            Suggested = suggested, Proposals = proposals, ApprovalLimit = approvalLimit, CanApprove = canApprove, NeedsApproval = needsApproval
        };
    }

    public static GetOperationsClaimResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsClaimResponse { Error = error };
    }
}
