namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsNotice.cs
//
// PURPOSE:
// The email telling one customer that new terms took effect (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry who, which version and the portal
//
// IMPORTANT NOTES:
// - Written to the outbox; the handler sends it
// =========================================================
public sealed record OperationsCustomerTermsNotice(Guid CustomerId, Guid DocumentId, string PortalSlug);
