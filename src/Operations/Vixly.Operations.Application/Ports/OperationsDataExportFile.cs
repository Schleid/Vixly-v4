namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsDataExportFile.cs
//
// PURPOSE:
// A written export (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the ZIP and what it holds
//
// IMPORTANT NOTES:
// - The ZIP is held in memory: data only, it stays small
// =========================================================
public sealed record OperationsDataExportFile(byte[] Zip, int Tables, long Rows);
