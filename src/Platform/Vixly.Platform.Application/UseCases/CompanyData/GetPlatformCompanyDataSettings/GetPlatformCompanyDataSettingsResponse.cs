using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.CompanyData.GetPlatformCompanyDataSettings;

// =========================================================
// FILE: GetPlatformCompanyDataSettingsResponse.cs
//
// PURPOSE:
// Company data settings in Control: the payment rule and the export window (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetPlatformCompanyDataSettingsResponse
{
    private GetPlatformCompanyDataSettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public PlatformCompanyDataSettings? Settings { get; private init; }

    public static GetPlatformCompanyDataSettingsResponse Success(PlatformCompanyDataSettings settings) => new() { Succeeded = true, Settings = settings };

    public static GetPlatformCompanyDataSettingsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetPlatformCompanyDataSettingsResponse { Error = error };
    }
}
