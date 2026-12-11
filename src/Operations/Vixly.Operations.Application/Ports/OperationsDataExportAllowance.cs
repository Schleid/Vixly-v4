namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsDataExportAllowance.cs
//
// PURPOSE:
// Control’s answer on the Owner’s export: allowed, what is overdue, or not answered (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the answer
//
// IMPORTANT NOTES:
// - Unavailable: Control could not be reached; the export waits
// =========================================================
public sealed record OperationsDataExportAllowance(bool Allowed, IReadOnlyList<OperationsDataExportOverdue> Overdue, bool Unavailable)
{
    public static OperationsDataExportAllowance Yes { get; } = new(true, Array.Empty<OperationsDataExportOverdue>(), false);

    public static OperationsDataExportAllowance NotAnswered { get; } = new(false, Array.Empty<OperationsDataExportOverdue>(), true);

    public string OverdueText => string.Join(", ", Overdue.Select(item => item.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " " + item.CurrencyCode));
}
