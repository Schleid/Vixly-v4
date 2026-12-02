using Vixly.Operations.Application.Collections;
using Vixly.Operations.Domain.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.GetOperationsDoorPickupSettings;

// =========================================================
// FILE: GetOperationsDoorPickupSettingsResponse.cs
//
// PURPOSE:
// The result of: show Settings → Door pickup: whether it is offered and the pickup areas.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsDoorPickupSettingsResponse
{
    private GetOperationsDoorPickupSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public bool Offered { get; private init; }

    public IReadOnlyList<OperationsCollectionAreaView> Areas { get; private init; } = Array.Empty<OperationsCollectionAreaView>();

    public bool CanEdit { get; private init; }

    public string CurrencyCode { get; private init; } = string.Empty;

    // Owner, 2026-12-02: the driver collects the pickup fee at the door.
    public bool CashAtDoor { get; private init; }

    public static GetOperationsDoorPickupSettingsResponse Success(bool offered, IReadOnlyList<OperationsCollectionAreaView> areas, bool canEdit, string currencyCode, bool cashAtDoor = false)
    {
        return new GetOperationsDoorPickupSettingsResponse { Succeeded = true, Offered = offered, Areas = areas, CanEdit = canEdit, CurrencyCode = currencyCode, CashAtDoor = cashAtDoor };
    }

    public static GetOperationsDoorPickupSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsDoorPickupSettingsResponse { Error = error };
    }
}
