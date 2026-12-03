using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Exports.StartOperationsDataExport;

// =========================================================
// FILE: StartOperationsDataExportResponse.cs
//
// PURPOSE:
// The Owner asks for an export of the company's data (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class StartOperationsDataExportResponse
{
    private StartOperationsDataExportResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static StartOperationsDataExportResponse Success() => new() { Succeeded = true };

    public static StartOperationsDataExportResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new StartOperationsDataExportResponse { Error = error };
    }
}
