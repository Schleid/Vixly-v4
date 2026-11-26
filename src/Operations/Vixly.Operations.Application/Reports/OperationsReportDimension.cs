namespace Vixly.Operations.Application.Reports;

// =========================================================
// FILE: OperationsReportDimension.cs
//
// PURPOSE:
// What a report’s rows are (Slice 11).
//
// RESPONSIBILITIES:
// - Name each value
//
// IMPORTANT NOTES:
// - Keys of their texts in OperationsText
// =========================================================
public enum OperationsReportDimension
{
    Period = 1,

    Service = 2,

    Route = 3,

    Customer = 4,

    Warehouse = 5,

    Method = 6,

    // Owner, 2026-11-07 (manager reports): one line per dispatch that arrived, and one line per driver.
    Dispatch = 7,

    Driver = 8
}
