namespace Vixly.Operations.Application.UseCases.Legal.ExportOperationsPersonData;

// =========================================================
// FILE: ExportOperationsPersonDataRequest.cs
//
// PURPOSE:
// Gives one customer's data as a ZIP of CSV files, for a data request (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ExportOperationsPersonDataRequest
{
    public Guid RequestId { get; init; }

    public string? Language { get; init; }

    public string? CompanyName { get; init; }
}
