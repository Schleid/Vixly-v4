using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentEntry;

// =========================================================
// FILE: AddPlatformIncidentEntryResponse.cs
//
// PURPOSE:
// The result of: adds a line to an incident: a note, a decision, evidence (a file), closed or reopened (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AddPlatformIncidentEntryResponse
{
    private AddPlatformIncidentEntryResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static AddPlatformIncidentEntryResponse Success()
    {
        return new AddPlatformIncidentEntryResponse { Succeeded = true };
    }

    public static AddPlatformIncidentEntryResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AddPlatformIncidentEntryResponse { Error = error };
    }
}
