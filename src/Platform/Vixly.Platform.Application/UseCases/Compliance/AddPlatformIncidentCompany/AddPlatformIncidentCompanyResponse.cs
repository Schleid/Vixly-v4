using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentCompany;

// =========================================================
// FILE: AddPlatformIncidentCompanyResponse.cs
//
// PURPOSE:
// The result of: adds a company to those affected by an incident (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class AddPlatformIncidentCompanyResponse
{
    private AddPlatformIncidentCompanyResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static AddPlatformIncidentCompanyResponse Success()
    {
        return new AddPlatformIncidentCompanyResponse { Succeeded = true };
    }

    public static AddPlatformIncidentCompanyResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new AddPlatformIncidentCompanyResponse { Error = error };
    }
}
