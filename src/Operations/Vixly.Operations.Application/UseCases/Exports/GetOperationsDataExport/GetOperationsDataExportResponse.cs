using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Exports.GetOperationsDataExport;

// =========================================================
// FILE: GetOperationsDataExportResponse.cs
//
// PURPOSE:
// The Owner's page for exporting the company's data (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the outcome of the use case
//
// IMPORTANT NOTES:
// - A failure carries an Error, never text
// =========================================================
public sealed class GetOperationsDataExportResponse
{
    private GetOperationsDataExportResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Vixly.Operations.Domain.Exports.OperationsDataExport? Export { get; private init; }

    // Owner, 2026-11-27: Control's answer on the payment rule.
    public Vixly.Operations.Application.Ports.OperationsDataExportAllowance Allowance { get; private init; } = Vixly.Operations.Application.Ports.OperationsDataExportAllowance.Yes;

    public static GetOperationsDataExportResponse Success(Vixly.Operations.Domain.Exports.OperationsDataExport? export, Vixly.Operations.Application.Ports.OperationsDataExportAllowance allowance) =>
        new() { Succeeded = true, Export = export, Allowance = allowance };

    public static GetOperationsDataExportResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new GetOperationsDataExportResponse { Error = error };
    }
}
