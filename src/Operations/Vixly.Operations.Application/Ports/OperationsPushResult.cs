namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsPushResult.cs
//
// PURPOSE:
// What happened to one push notification (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Name the three outcomes
//
// IMPORTANT NOTES:
// - Gone: the app was removed or its token replaced; the token is forgotten
// =========================================================
public enum OperationsPushResult
{
    Sent = 1,
    Gone = 2,
    Failed = 3
}
