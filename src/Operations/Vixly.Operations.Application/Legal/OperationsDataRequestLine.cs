using Vixly.Operations.Domain.Legal;

namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsDataRequestLine.cs
//
// PURPOSE:
// One line of a person's data request record (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record OperationsDataRequestLine(Guid Id, OperationsDataRequestStep Step, string Note, DateTimeOffset CreatedUtc, string? ByName);
