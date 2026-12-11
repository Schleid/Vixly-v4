using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.NotifyPlatformIncidentCompanies;

// =========================================================
// FILE: NotifyPlatformIncidentCompaniesResponse.cs
//
// PURPOSE:
// The result of: tells every affected company not yet told, with the text the legal team wrote (owner, 2026-12-03, DPA §8).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class NotifyPlatformIncidentCompaniesResponse
{
    private NotifyPlatformIncidentCompaniesResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public int Told { get; private init; }

    public static NotifyPlatformIncidentCompaniesResponse Success(int told)
    {
        return new NotifyPlatformIncidentCompaniesResponse { Succeeded = true, Told = told };
    }

    public static NotifyPlatformIncidentCompaniesResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new NotifyPlatformIncidentCompaniesResponse { Error = error };
    }
}
