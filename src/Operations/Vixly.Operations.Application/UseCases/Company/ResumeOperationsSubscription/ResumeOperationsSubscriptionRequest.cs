namespace Vixly.Operations.Application.UseCases.Company.ResumeOperationsSubscription;

// =========================================================
// FILE: ResumeOperationsSubscriptionRequest.cs
//
// PURPOSE:
// The company's Owner keeps the subscription after asking to cancel it (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ResumeOperationsSubscriptionRequest
{
    // The second factor (authenticator code, or the password when the company allows it).
    public string Code { get; init; } = string.Empty;
}
