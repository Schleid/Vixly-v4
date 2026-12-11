using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceFile;

// =========================================================
// FILE: GetPlatformComplianceFileResponse.cs
//
// PURPOSE:
// The result of: gives a file kept in a data request or incident record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPlatformComplianceFileResponse
{
    private GetPlatformComplianceFileResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public PlatformComplianceFile? File { get; private init; }

    public static GetPlatformComplianceFileResponse Success(PlatformComplianceFile file)
    {
        return new GetPlatformComplianceFileResponse { Succeeded = true, File = file };
    }

    public static GetPlatformComplianceFileResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPlatformComplianceFileResponse { Error = error };
    }
}
