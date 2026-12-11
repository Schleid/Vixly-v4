using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop;

// =========================================================
// FILE: RecordOperationsPickupStopResponse.cs
//
// PURPOSE:
// The answer to a door pickup stop recorded.
//
// RESPONSIBILITIES:
// - Say whether it succeeded, with what or why not
//
// IMPORTANT NOTES:
// - Built only by its use case
// =========================================================
public sealed class RecordOperationsPickupStopResponse
{
    private RecordOperationsPickupStopResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static RecordOperationsPickupStopResponse Success()
    {
        return new RecordOperationsPickupStopResponse { Succeeded = true };
    }

    public static RecordOperationsPickupStopResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new RecordOperationsPickupStopResponse { Error = error };
    }
}
