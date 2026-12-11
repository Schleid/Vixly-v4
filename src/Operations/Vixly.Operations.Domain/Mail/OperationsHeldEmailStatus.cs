namespace Vixly.Operations.Domain.Mail;

// =========================================================
// FILE: OperationsHeldEmailStatus.cs
//
// PURPOSE:
// An email waiting for the company's mail server, sent once it works again, or dropped once too old (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the three states of a held email
//
// IMPORTANT NOTES:
// - See the design: legal tools and the company's own email (2026-12-03)
// =========================================================
public enum OperationsHeldEmailStatus
{
    Held = 1,
    Sent = 2,
    Dropped = 3
}
