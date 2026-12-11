namespace Vixly.Operations.Application.Mail;

// =========================================================
// FILE: OperationsMailProblemNotice.cs
//
// PURPOSE:
// The outbox message telling the administrators that the company's mail server is not working (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the portal address the alert links to
//
// IMPORTANT NOTES:
// - See the design: legal tools and the company's own email (2026-12-03)
// =========================================================
public sealed record OperationsMailProblemNotice(string PortalSlug)
{
    public const string MessageType = "ops.mail.problem.v1";
}
