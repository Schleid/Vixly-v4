using Vixly.Operations.Application.Legal;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.GetOperationsRetention;

// =========================================================
// FILE: GetOperationsRetentionResponse.cs
//
// PURPOSE:
// The result of: reads the company's keeping periods and the last runs of the clean-up (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsRetentionResponse
{
    private GetOperationsRetentionResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsRetentionPeriods Periods { get; private init; } = new(null, null, null, null);

    public IReadOnlyList<OperationsRetentionRunRow> Runs { get; private init; } = Array.Empty<OperationsRetentionRunRow>();

    public int DriverPositionDays { get; private init; }

    public bool CanEdit { get; private init; }

    public static GetOperationsRetentionResponse Success(OperationsRetentionPeriods periods, IReadOnlyList<OperationsRetentionRunRow> runs, int driverPositionDays, bool canEdit)
    {
        return new GetOperationsRetentionResponse { Succeeded = true, Periods = periods, Runs = runs, DriverPositionDays = driverPositionDays, CanEdit = canEdit };
    }

    public static GetOperationsRetentionResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsRetentionResponse { Error = error };
    }
}
