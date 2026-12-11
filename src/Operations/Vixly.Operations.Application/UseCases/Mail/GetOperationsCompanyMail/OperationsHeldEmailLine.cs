namespace Vixly.Operations.Application.UseCases.Mail.GetOperationsCompanyMail;

// =========================================================
// FILE: OperationsHeldEmailLine.cs
//
// PURPOSE:
// One dropped email as Settings → Email lists it: what, to whom, when it was held, when it was dropped (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry one line of the list
//
// IMPORTANT NOTES:
// - See the design: legal tools and the company's own email (2026-12-03)
// =========================================================
public sealed record OperationsHeldEmailLine(string Kind, string ToAddress, string Subject, DateTimeOffset HeldUtc, DateTimeOffset? DroppedUtc);
