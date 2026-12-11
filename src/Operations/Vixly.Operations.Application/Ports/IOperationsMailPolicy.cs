namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsMailPolicy.cs
//
// PURPOSE:
// What the host allows for a company's own mail server (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Give the sender domains a company may not use
//
// IMPORTANT NOTES:
// - The refused domains come from the settings (OperationsMail:RefusedSenderDomains) plus the domain of Vixly's own sender
// =========================================================
public interface IOperationsMailPolicy
{
    IReadOnlyCollection<string> RefusedSenderDomains { get; }
}
