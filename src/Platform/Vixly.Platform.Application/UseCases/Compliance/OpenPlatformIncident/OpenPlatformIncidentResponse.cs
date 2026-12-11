using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.OpenPlatformIncident;

// =========================================================
// FILE: OpenPlatformIncidentResponse.cs
//
// PURPOSE:
// The result of: opens a security incident record with its deadlines (owner, 2026-12-03, DPA §8).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class OpenPlatformIncidentResponse
{
    private OpenPlatformIncidentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid IncidentId { get; private init; }

    public static OpenPlatformIncidentResponse Success(Guid incidentId)
    {
        return new OpenPlatformIncidentResponse { Succeeded = true, IncidentId = incidentId };
    }

    public static OpenPlatformIncidentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new OpenPlatformIncidentResponse { Error = error };
    }
}
