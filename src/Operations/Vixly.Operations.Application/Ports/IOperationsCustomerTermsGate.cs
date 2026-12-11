using Vixly.Operations.Application.CustomerTerms;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsCustomerTermsGate.cs
//
// PURPOSE:
// Whether a signed-in customer must accept the company's new terms before going on (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Say whether a session is held back, and what the customer is told
//
// IMPORTANT NOTES:
// - Cached briefly: a published version reaches every customer within a minute
// - Only terms that need acceptance hold a customer back
// =========================================================
public interface IOperationsCustomerTermsGate
{
    Task<bool> BlocksAsync(string? sessionToken, CancellationToken cancellationToken);

    Task<OperationsCustomerTermsStanding> StandingAsync(Guid customerId, CancellationToken cancellationToken);

    void Accepted(Guid customerId, Guid documentId);

    Task<OperationsCustomerTermsPublished> PublishedAsync(CancellationToken cancellationToken);
}
