namespace Vixly.Operations.Application.Insurance;

// =========================================================
// FILE: OperationsDeclarationRow.cs
//
// PURPOSE:
// One insured shipment on a declaration to the insurer (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry one row of the CSV and the PDF
//
// IMPORTANT NOTES:
// - Never the customer (design section 4)
// =========================================================
public sealed record OperationsDeclarationRow(string Certificate, string Shipment, DateOnly? BookedOn, string From, string To, string Mode, decimal DeclaredValue, decimal Premium,
    string CurrencyCode);
