using Vixly.Platform.Application.Queries;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.Legal.ExportPlatformTermsAcceptances;

// =========================================================
// FILE: ExportPlatformTermsAcceptancesResponse.cs
//
// PURPOSE:
// The result of: gives every acceptance matching the filters, for the CSV export (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ExportPlatformTermsAcceptancesResponse
{
    private ExportPlatformTermsAcceptancesResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public IReadOnlyList<PlatformAcceptanceRow> Rows { get; private init; } = Array.Empty<PlatformAcceptanceRow>();

    public static ExportPlatformTermsAcceptancesResponse Success(IReadOnlyList<PlatformAcceptanceRow> rows)
    {
        return new ExportPlatformTermsAcceptancesResponse { Succeeded = true, Rows = rows };
    }

    public static ExportPlatformTermsAcceptancesResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ExportPlatformTermsAcceptancesResponse { Error = error };
    }
}
