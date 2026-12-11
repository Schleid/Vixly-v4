namespace Vixly.Operations.Domain.Locations;

// =========================================================
// FILE: OperationsAddressPointSource.cs
//
// PURPOSE:
// Who placed an address on the map (driver and customer apps design 2026-12-10, section 4.1).
//
// RESPONSIBILITIES:
// - Name each source
//
// IMPORTANT NOTES:
// - Stored as a number; never renumber
// =========================================================
public enum OperationsAddressPointSource
{
    MapService = 1,
    Staff = 2
}
