namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsStaffDocumentLine.cs
//
// PURPOSE:
// One person on the list of a staff notice or partner agreement version: who, and when they read or accepted it (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the row for the page
//
// IMPORTANT NOTES:
// - AcceptedUtc is null for someone still expected to read it
// =========================================================
public sealed record OperationsStaffDocumentLine(Guid UserId, string Name, string Email, DateTimeOffset? AcceptedUtc, string? Language, string? ClientIp);
