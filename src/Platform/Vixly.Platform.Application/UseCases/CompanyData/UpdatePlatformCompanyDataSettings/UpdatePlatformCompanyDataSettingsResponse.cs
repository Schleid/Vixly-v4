using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.CompanyData.UpdatePlatformCompanyDataSettings;

// =========================================================
// FILE: UpdatePlatformCompanyDataSettingsResponse.cs
//
// PURPOSE:
// Changes the company data settings in Control (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class UpdatePlatformCompanyDataSettingsResponse
{
    private UpdatePlatformCompanyDataSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public static UpdatePlatformCompanyDataSettingsResponse Success() => new() { Succeeded = true };

    public static UpdatePlatformCompanyDataSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new UpdatePlatformCompanyDataSettingsResponse { Error = error };
    }
}
