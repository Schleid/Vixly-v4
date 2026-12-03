using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.CustomerTerms;

// =========================================================
// FILE: OperationsCustomerTermsAcceptanceLine.cs
//
// PURPOSE:
// One customer’s acceptance of a version of the terms, as Settings → Terms and privacy → Acceptances lists it (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Carry the customer, the version, when and how, the language, the address and browser, and whether a proof is kept
//
// IMPORTANT NOTES:
// - CustomerName is empty when the customer no longer exists
// - HasProof: a signature or a scan recorded at the counter before 4.0.297
// =========================================================
public sealed record OperationsCustomerTermsAcceptanceLine(Guid Id, Guid CustomerId, string CustomerName, string? CustomerCode, Guid DocumentId, string Version, string Language,
    string Sha256, OperationsCustomerTermsSource Source, DateTimeOffset AcceptedUtc, string? ClientIp, string? UserAgent, bool HasProof);
