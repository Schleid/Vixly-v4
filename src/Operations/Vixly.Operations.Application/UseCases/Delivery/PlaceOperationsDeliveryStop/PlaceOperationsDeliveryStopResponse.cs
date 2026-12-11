using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Delivery.PlaceOperationsDeliveryStop;

// =========================================================
// FILE: PlaceOperationsDeliveryStopResponse.cs
//
// PURPOSE:
// Puts a stop's address on the map by hand (driver and customer apps design 2026-12-10, section 4.1).
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class PlaceOperationsDeliveryStopResponse
{
    private PlaceOperationsDeliveryStopResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static PlaceOperationsDeliveryStopResponse Success() => new() { Succeeded = true };

    public static PlaceOperationsDeliveryStopResponse Failure(Error error) => new() { Error = error ?? throw new ArgumentNullException(nameof(error)) };
}
