namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformComplianceTenant.cs
//
// PURPOSE:
// A company found by its code, for the compliance records (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record PlatformComplianceTenant(Guid Id, string Name, string Code);
