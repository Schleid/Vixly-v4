using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformDataRequestStep;

// =========================================================
// FILE: AddPlatformDataRequestStepResponse.cs
//
// PURPOSE:
// The result of: adds a line to a data request: a note, forwarded to the company, answered, closed or reopened, with an optional file (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AddPlatformDataRequestStepResponse
{
    private AddPlatformDataRequestStepResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static AddPlatformDataRequestStepResponse Success()
    {
        return new AddPlatformDataRequestStepResponse { Succeeded = true };
    }

    public static AddPlatformDataRequestStepResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AddPlatformDataRequestStepResponse { Error = error };
    }
}
