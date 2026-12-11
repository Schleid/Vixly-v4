using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPlatformDataRequest;

// =========================================================
// FILE: GetPlatformDataRequestResponse.cs
//
// PURPOSE:
// The result of: opens one data request with its record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetPlatformDataRequestResponse
{
    private GetPlatformDataRequestResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public PlatformDataRequestItem? Request { get; private init; }

    public IReadOnlyList<PlatformComplianceEntryItem> Entries { get; private init; } = Array.Empty<PlatformComplianceEntryItem>();

    public DateOnly Today { get; private init; }

    public bool CanManage { get; private init; }

    public static GetPlatformDataRequestResponse Success(PlatformDataRequestItem request, IReadOnlyList<PlatformComplianceEntryItem> entries, DateOnly today, bool canManage)
    {
        return new GetPlatformDataRequestResponse { Succeeded = true, Request = request, Entries = entries, Today = today, CanManage = canManage };
    }

    public static GetPlatformDataRequestResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetPlatformDataRequestResponse { Error = error };
    }
}
